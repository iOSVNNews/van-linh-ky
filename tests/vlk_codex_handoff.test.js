'use strict';
const test=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs');
const os=require('node:os');
const path=require('node:path');
const {once}=require('node:events');
const {createIpaServer}=require('../ipa_server');

test('integration preserves Codex U Lang progress from the pre-versioned story save',async t=>{
    const dataDir=fs.mkdtempSync(path.join(os.tmpdir(),'vlk-codex-handoff-'));
    let server;
    const start=async()=>{
        server=createIpaServer({host:'127.0.0.1',port:0,dataDir,oauthEnv:{},
            logger:{log(){},warn(){},error(){}},mailer:{isConfigured:()=>false,close(){}},
            vlkCatalogFile:path.resolve(__dirname,'../docs/van-linh-ky/catalog.vi.json')});
        await once(server.server,'listening');
    };
    const stop=async()=>{
        if(!server?.server.listening)return;
        const closed=once(server.server,'close');
        server.close();
        await closed;
    };
    t.after(async()=>{await stop();fs.rmSync(dataDir,{recursive:true,force:true});});
    await start();
    async function call(route,body,token){
        const r=await fetch('http://127.0.0.1:'+server.server.address().port+route,{
            method:body?'POST':'GET',headers:{'Content-Type':'application/json',...(token?{Authorization:'Bearer '+token}:{})},
            ...(body?{body:JSON.stringify(body)}:{})
        });
        return {status:r.status,data:await r.json()};
    }
    assert.equal((await call('/health')).status,200);
    const signup=await call('/api/auth/account/register',{identity:'merge_fixture',password:'Isolated-Merge-Only'});
    assert.equal(signup.status,201);
    const token=signup.data.accessToken;
    const made=await call('/api/register',{name:'Tần Hải',gender:'nam',he:'kim',mon:'kiem',
        appearance:'bach_van',talents:['dao_the','kiem_tam','tu_linh']},token);
    assert.equal(made.status,200);
    const [[uid,player]]=Object.entries(server.store.data.players);
    const playerAssets=()=>structuredClone({stones:player.stones,items:player.items,slots:player.slots,hp:player.hp});
    const before=playerAssets();
    await stop();
    const file=path.join(dataDir,'vlk_story_data.json');
    // Pre-versioned format emitted by the deployed Codex branch after winning Hồi I.
    const old={scene:'ferry',revision:8,clue:false,wolfWon:true};
    fs.writeFileSync(file,JSON.stringify({version:1,players:{[uid]:old}}),{flag:'wx'});
    await start();
    const route='/api/v1/van-linh-ky/story';
    assert.equal((await call(route)).status,401);
    const loaded=await call(route,null,token);
    assert.equal(loaded.status,200);
    assert.equal(loaded.data.scene,'ferry');
    assert.equal(loaded.data.revision,8);
    assert.deepEqual(loaded.data.choices.map(c=>c.id),['read']);
    assert.deepEqual(JSON.parse(fs.readFileSync(file)).players[uid],old);
    const moved=await call(route,{choice:'read',revision:8},token);
    assert.equal(moved.status,200);
    assert.equal(moved.data.scene,'tablet');
    assert.equal(moved.data.revision,9);
    assert.deepEqual(JSON.parse(fs.readFileSync(file)).players[uid],{...old,scene:'tablet',revision:9});
    const restored=server.store.data.players[uid];
    assert.deepEqual({stones:restored.stones,items:restored.items,slots:restored.slots,hp:restored.hp},before);
});
