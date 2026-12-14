'use strict';
const test=require('node:test');
const assert=require('node:assert/strict');
const {mkdtempSync,rmSync,readFileSync}=require('node:fs');
const {tmpdir}=require('node:os');
const {join,resolve}=require('node:path');
const {once}=require('node:events');
const {createIpaServer}=require('../ipa_server');
test('Hồng Hoang branches over the authenticated Unity API and persists three entrances to Hồi II',async t=>{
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
    let now=Date.UTC(2026,11,14,3);
    app.game.clock=()=>now;
    app.game.rng=()=>0.25;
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
    const player=Object.values(app.store.data.players).find(p=>p.name==='Vân Lan');
    assert.ok(player);
    const economy=()=>structuredClone({items:player.items,stones:player.stones,hp:player.hp,stamina:player.stamina,cd:player.cd,injuredUntil:player.injuredUntil});
    const existing=economy();
    const choose=(choice,revision,token=a)=>call(story,{choice,revision},token);
    assert.equal((await choose('keep',0)).status,409);
    assert.equal((await choose('follow',0)).json.scene,'ferry');
    assert.equal((await choose('follow',0)).status,409);
    assert.deepEqual((await call(story,null,a)).json.choices.map(c=>c.id),['rescue-keeper','fight-wolf']);
    assert.equal((await choose('read',1)).status,409);
    const started=await choose('fight-wolf',1);
    assert.equal(started.status,200,JSON.stringify(started.json));
    assert.equal(started.json.battle.storyEncounter,'hoi-1-wolf');
    assert.equal(started.json.battle.m.name,'U Lang');
    assert.equal(started.json.battle.battleMap.id,'vlk_hunt_map_1');
    assert.equal((await choose('fight-wolf',1)).json.battle.id,started.json.battle.id);
    assert.equal((await choose('rescue-keeper',1)).status,409);
    const fight=(a,token)=>call('/api/battle/act',{a},token);
    assert.equal((await fight('item',a)).json.result.ok,false);
    assert.equal((await fight('attack',b)).status,409);
    assert.equal((await fight('flee',a)).json.battle.result,'fled');
    assert.equal((await choose('read',1)).status,409);
    const retry=await choose('fight-wolf',1);
    assert.notEqual(retry.json.battle.id,started.json.battle.id);
    let battle=retry.json.battle;
    for(let i=0;i<40&&!battle.over;i++){
        now+=350;
        battle=(await fight('attack',a)).json.battle;
    }
    assert.equal(battle.result,'win');
    assert.match(readFileSync(join(dataDir,'vlk_story_data.json'),'utf8'),/"wolfWon"\s*:\s*true/);
    assert.deepEqual(economy(),existing);
    assert.equal((await choose('read',1)).status,409);
    const read=await call(story,null,a);
    assert.equal(read.json.revision,2);
    assert.equal((await choose('rescue-keeper',2)).status,409);
    const bone=(await choose('read',2)).json;
    assert.equal(bone.scene,'bone'); assert.equal(bone.evidence,'bone');
    assert.equal((await choose('return',3)).json.scene,'flood');
    assert.equal((await choose('keep',3)).status,409);
    const pursuit=(await choose('climb',4)).json;
    assert.equal(pursuit.chapter,'hoi-2'); assert.equal(pursuit.route,'pursuit');
    assert.equal((await call(story,null,b)).json.scene,'inn');
    assert.equal((await choose('follow',0,b)).status,200);
    assert.equal((await choose('read',1,b)).status,409);
    assert.equal((await choose('rescue-keeper',1,b)).json.evidence,'witness');
    assert.equal((await choose('fight-wolf',2,b)).status,409);
    assert.equal((await choose('test-ferryman',2,b)).json.scene,'testimony');
    const witness=(await choose('cross-together',3,b)).json;
    assert.equal(witness.chapter,'hoi-2'); assert.equal(witness.route,'witness');
    assert.equal(witness.scene,'ridge'); assert.equal(witness.evidence,'witness');

    const c=await register('nho_muoi');
    assert.equal((await character('Nhỏ Muối',c)).status,200);
    await choose('follow',0,c);
    let other=(await choose('fight-wolf',1,c)).json.battle;
    for(let i=0;i<40&&!other.over;i++){
        now+=350;
        other=(await fight('attack',c)).json.battle;
    }
    assert.equal(other.result,'win');
    assert.equal((await choose('read',2,c)).json.scene,'bone');
    assert.equal((await choose('keep',3,c)).json.scene,'salt-path');
    const salt=(await choose('take-salt-road',4,c)).json;
    assert.equal(salt.chapter,'hoi-2'); assert.equal(salt.route,'salt');
    assert.notEqual(pursuit.text,salt.text);
    assert.notEqual(salt.text,witness.text);

    const stopped=once(app.server,'close');
    app.close();await stopped;await start();
    const signedIn=(await call('/api/auth/account/login',{identity:'vanlan',password:pw})).json.accessToken;
    const restored=(await call(story,null,signedIn)).json;
    assert.equal(restored.scene,'pursuit');assert.equal(restored.revision,5);assert.equal(restored.chapter,'hoi-2');
    assert.equal(restored.route,'pursuit');assert.equal(restored.evidence,'bone');
});

test('legacy Hồi I save keeps its scene, revision and original clue',()=>{
    const {storyRoutes}=require('../ipa_core/vlk_story');
    const key='/api/v1/van-linh-ky/story';
    const store={data:{players:{legacy:{scene:'kept',revision:3,clue:false}}},flush(){}};
    const routes=storyRoutes(store,()=>true,{});
    const current=routes['GET '+key]({user:{id:'legacy'}});
    assert.equal(current.scene,'kept');
    assert.equal(current.revision,3);
    assert.equal(current.chapter,'hoi-1');
    assert.deepEqual(current.choices.map(c=>c.id),['inspect-bowl']);
    const next=routes['POST '+key]({user:{id:'legacy'},body:{choice:'inspect-bowl',revision:3}});
    assert.equal(next.revision,4);
    assert.match(next.text,/Dư Hoài, người khách/);
});
