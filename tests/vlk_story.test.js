'use strict';
const test=require('node:test');
const assert=require('node:assert/strict');
const {mkdtempSync,rmSync,readFileSync}=require('node:fs');
const {tmpdir}=require('node:os');
const {join,resolve}=require('node:path');
const {once}=require('node:events');
const {createIpaServer}=require('../ipa_server');
test('Hồi I reads and branches through the authenticated Unity API, persists, and does not award legacy resources',async t=>{
    const dataDir=mkdtempSync(join(tmpdir(),'vlk-story-'));
    let app;
    const start=async()=>{
        app=createIpaServer({port:0,dataDir,oauthEnv:{},host:'127.0.0.1',
            logger:{log(){},warn(){},error(){}},mailer:{isConfigured:()=>false,close(){}},
            vlkCatalogFile:resolve(__dirname,'../docs/van-linh-ky/catalog.vi.json')});
        await once(app.server,'listening');
    };
    t.after(()=>{if(app?.server.listening)app.close();rmSync(dataDir,{recursive:true,force:true});});
    await start();
    const story='/api/v1/van-linh-ky/story',pw='Story-Fixture-Only-2026';
    async function call(route,body,token){
        const r=await fetch('http://127.0.0.1:'+app.server.address().port+route,{
            method:body?'POST':'GET',
            headers:{'Content-Type':'application/json',...(token?{Authorization:'Bearer '+token}:{})},
            ...(body?{body:JSON.stringify(body)}:{})});
        return {status:r.status,json:await r.json()};
    }
    const register=async who=>(await call('/api/auth/account/register',{identity:who,password:pw})).json.accessToken;
    const character=(name,token)=>call('/api/register',{name,gender:'nam',he:'kim',mon:'kiem',
        appearance:'bach_van',talents:['dao_the','kiem_tam','tu_linh']},token);
    assert.equal((await call(story)).status,401);
    const a=await register('vanlan'),b=await register('duhoai');
    assert.equal((await call(story,null,a)).status,404);
    assert.equal((await character('Vân Lan',a)).status,200);
    assert.equal((await character('Dư Hoài',b)).status,200);
    app.store.flush();
    const existing=readFileSync(join(dataDir,'ipa_game_data.json'));
    const choose=(choice,revision,token=a)=>call(story,{choice,revision},token);
    assert.equal((await choose('keep',0)).status,409);
    assert.equal((await choose('follow',0)).json.scene,'ferry');
    assert.equal((await choose('follow',0)).status,409);
    assert.equal((await choose('read',1)).json.scene,'tablet');
    assert.equal((await choose('return',2)).json.scene,'returned');
    assert.equal((await choose('keep',2)).status,409);
    assert.equal((await choose('inspect-bowl',3)).json.choices.length,0);
    assert.equal((await choose('inspect-bowl',4)).status,409);
    assert.equal((await call(story,null,b)).json.scene,'inn');
    assert.equal((await choose('follow',0,b)).status,200);
    assert.equal((await choose('read',1,b)).status,200);
    assert.equal((await choose('keep',2,b)).json.scene,'kept');
    assert.deepEqual(readFileSync(join(dataDir,'ipa_game_data.json')),existing);
    const stopped=once(app.server,'close');
    app.close();await stopped;await start();
    const signedIn=(await call('/api/auth/account/login',{identity:'vanlan',password:pw})).json.accessToken;
    const restored=(await call(story,null,signedIn)).json;
    assert.equal(restored.scene,'returned');assert.equal(restored.revision,4);assert.match(restored.text,/Dư Hoài/);
});
