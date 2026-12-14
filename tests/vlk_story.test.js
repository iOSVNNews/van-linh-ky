'use strict';
const test=require('node:test');
const assert=require('node:assert/strict');
const {mkdtempSync,rmSync,readFileSync}=require('node:fs');
const {tmpdir}=require('node:os');
const {join,resolve}=require('node:path');
const {once}=require('node:events');
const {setTimeout:wait}=require('node:timers/promises');
const {createIpaServer}=require('../ipa_server');
test('Hồng Hoang branches over the authenticated Unity API and persists three preparations in Hồi II and reaches two tested endings through all nine acts',async t=>{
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
    const titles=story+'/titles';
    let now=Date.UTC(2026,11,14,3);
    app.game.clock=()=>now;
    app.game.rng=()=>0.25;
    const sentByToken=new Map();
    async function call(route,body,token){
        if(token){
            // Keep this accelerated battle fixture below the real per-account HTTP limit.
            let hits=(sentByToken.get(token)||[]).filter(at=>Date.now()-at<10_000);
            if(hits.length>=56){
                await wait(Math.max(0,hits[0]+10_005-Date.now()));
                hits=hits.filter(at=>Date.now()-at<10_000);
            }
            hits.push(Date.now());
            sentByToken.set(token,hits);
        }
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
    assert.equal((await call(titles)).status,401);
    const a=await register('vanlan'),b=await register('duhoai');
    assert.equal((await call(story,null,a)).status,404);
    assert.equal((await call(titles,null,a)).status,404);
    assert.equal((await character('Vân Lan',a)).status,200);
    assert.equal((await character('Dư Hoài',b)).status,200);
    assert.equal((await call(titles,{title:'giu-den',revision:0},a)).status,409);
    assert.ok((await call(titles,null,a)).json.titles.every(t=>!t.earned));
    const player=Object.values(app.store.data.players).find(p=>p.name==='Vân Lan');
    assert.ok(player);
    const economy=()=>structuredClone({items:player.items,stones:player.stones,hp:player.hp,stamina:player.stamina,cd:player.cd,slots:player.slots,equip:player.equip,injuredUntil:player.injuredUntil});
    const existing=economy();
    const choose=(choice,revision,token=a)=>call(story,{choice,revision},token);
    assert.equal((await choose('keep',0)).status,409);
    assert.equal((await call(story,null,a)).json.portrait,'BaTan');
    const opening=(await choose('follow',0)).json;
    assert.equal(opening.scene,'ferry');
    assert.equal(opening.portrait,'TanMien');
    assert.equal(opening.openingKit.id,'go-set');
    assert.deepEqual(opening.openingKit.skillIcons,['vlk-sword-rain','vlk-lay-nuong']);
    assert.equal((await choose('borrow-robe',0)).status,409);
    assert.equal((await choose('follow',0)).status,409);
    assert.deepEqual((await call(story,null,a)).json.choices.map(c=>c.id),['rescue-keeper','fight-wolf']);
    assert.equal((await choose('read',1)).status,409);
    const started=await choose('fight-wolf',1);
    assert.equal(started.status,200,JSON.stringify(started.json));
    assert.equal(started.json.battle.storyEncounter,'hoi-1-wolf');
    assert.equal(started.json.battle.m.name,'U Lang');
    assert.equal(started.json.battle.openingKit.id,'go-set');
    assert.deepEqual(started.json.battle.skills.map(s=>s.id),['vlk-sword-rain','vlk-lay-nuong']);
    assert.equal(started.json.battle.skills[1].locked,false);
    assert.equal(started.json.battle.battleMap.id,'vlk_hunt_map_1');
    assert.equal((await choose('fight-wolf',1)).json.battle.id,started.json.battle.id);
    assert.equal((await choose('rescue-keeper',1)).status,409);
    const fight=(a,token)=>call('/api/battle/act',{a},token);
    const cast=(i,token)=>call('/api/battle/act',{a:'skill',i},token);
    const shield=await cast(1,a);
    assert.equal(shield.json.result.ok,true);
    assert.equal(shield.json.battle.p.shield,Math.round(shield.json.battle.p.maxHp*.18));
    const blocked=await cast(1,a);
    assert.equal(blocked.json.result.ok,false);
    assert.equal(blocked.json.battle.p.mp,shield.json.battle.p.mp);
    assert.equal((await cast(2,a)).json.result.ok,false);
    const hit=await cast(0,a);
    assert.equal(hit.json.result.ok,true);
    assert.ok(hit.json.result.dmg>0);
    assert.ok(hit.json.battle.m.hp<started.json.battle.m.hp);
    assert.equal((await fight('item',a)).json.result.ok,false);
    assert.equal((await fight('attack',b)).status,409);
    assert.equal((await fight('flee',a)).json.battle.result,'fled');
    assert.equal((await choose('read',1)).status,409);
    const retry=await choose('fight-wolf',1);
    assert.notEqual(retry.json.battle.id,started.json.battle.id);
    let battle=retry.json.battle;
    assert.ok(battle.skills.every(s=>s.readyAt===0));
    assert.equal(battle.p.shield,0);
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
    const robe=(await choose('borrow-robe',0,c)).json;
    assert.equal(robe.openingKit.id,'van-ti');
    assert.deepEqual(robe.openingKit.skillIcons,['vlk-bamboo-sweep','vlk-lay-nuong']);
    assert.match(robe.openingKit.gear,/\+4 thủ/);
    let other=(await choose('fight-wolf',1,c)).json.battle;
    assert.deepEqual(other.skills.map(s=>s.id),['vlk-bamboo-sweep','vlk-lay-nuong']);
    const sweep=await cast(0,c);
    assert.equal(sweep.json.result.ok,true);
    assert.ok(sweep.json.result.dmg>0);
    other=sweep.json.battle;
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
    const prepare=async(token,choice,state,prep)=> {
        const result=await choose(choice,state.revision,token);
        assert.equal(result.status,200);
        assert.equal(result.json.scene,'watch');
        assert.equal(result.json.preparation,prep);
        assert.equal((await choose('read-order',result.json.revision,token)).status,409);
        return result.json.revision;
    };
    const fightBird=async(token,rev)=>{
        const started=await choose('fight-bird',rev,token);
        assert.equal(started.status,200);
        assert.equal(started.json.battle.storyEncounter,'hoi-2-bird');
        assert.equal(started.json.battle.battleMap.id,'vlk_hunt_map_7');
        assert.equal(started.json.battle.m.name,'Xích Vũ Điểu');
        assert.equal(started.json.battle.openingKit,undefined);
        assert.ok(started.json.battle.skills.every(skill=>!skill.id?.startsWith('vlk-')));
        return started.json.battle;
    };
    const doWin=async(token,battle)=>{
        for(let i=0;i<70&&!battle.over;i++){
            now+=350;
            battle=(await fight('attack',token)).json.battle;
        }
        assert.equal(battle.result,'win');
    };
    const shadow=await prepare(a,'douse-lamps',pursuit,'shadow');
    const ward=await prepare(b,'brace-beam',witness,'ward');
    const wind=await prepare(c,'raise-sail',salt,'windbreak');
    let fightA=await fightBird(a,shadow);
    assert.equal((await fight('flee',a)).json.battle.result,'fled');
    assert.equal((await choose('read-order',shadow,a)).status,409);
    fightA=await fightBird(a,shadow);
    const warned=(await choose('read-order',shadow,a)); // old U Lang win cannot unlock the bird's clue
    assert.equal(warned.status,409);
    const gameA=[...app.game.battles.values()].find(x=>x.id===fightA.id);
    assert.equal(gameA.m.nextAttackAt-gameA.startAt,4500);
    await doWin(a,fightA);
    assert.equal((await choose('read-order',shadow,a)).status,409);
    let reportA=(await choose('read-order',shadow+1,a)).json;
    assert.equal(reportA.scene,'order');
    const lamps=(await choose('see-lamps',reportA.revision,a)).json;
    assert.equal(lamps.scene,'side-lamps');
    reportA=(await choose('leave-lamp-lit',lamps.revision,a)).json;
    assert.deepEqual(reportA.sideStories,['lamps']);
    assert.equal((await choose('see-lamps',reportA.revision,a)).status,409);
    const floodBank=(await choose('warn-village',reportA.revision,a)).json;
    assert.equal(floodBank.chapter,'hoi-3'); assert.equal(floodBank.orderChoice,'warn');

    const fightB=await fightBird(b,ward);
    assert.equal(fightB.p.shield,Math.round(fightB.p.maxHp*.2));
    await doWin(b,fightB);
    const reportB=(await choose('read-order',ward+1,b)).json;
    const floodGate=(await choose('tail-courier',reportB.revision,b)).json;
    assert.equal(floodGate.chapter,'hoi-3'); assert.equal(floodGate.orderChoice,'trace');
    assert.notEqual(floodGate.text,floodBank.text);

    const fightC=await fightBird(c,wind);
    assert.equal([...app.game.battles.values()].find(x=>x.id===fightC.id).m.atk,12);
    await doWin(c,fightC);
    assert.equal((await choose('read-order',wind+1,c)).json.scene,'order');

    const marked=(await choose('mark-bamboo',floodBank.revision,a)).json;
    const escorted=(await choose('hold-mooring',marked.revision,a)).json;
    assert.equal(escorted.floodCost,'courier-escaped');
    let notchA=(await choose('count-notches',escorted.revision,a)).json;
    assert.match(notchA.text,/mười ba vết/);
    const betel=(await choose('listen-man',notchA.revision,a)).json;
    assert.equal(betel.scene,'side-betel');
    notchA=(await choose('tie-betel',betel.revision,a)).json;
    assert.deepEqual(notchA.sideStories,['lamps','betel']);
    const forgeA=(await choose('divert-mill',notchA.revision,a)).json;
    assert.equal(forgeA.chapter,'hoi-4');
    assert.equal(forgeA.sluiceChoice,'save-homes');
    assert.equal((await choose('divert-homes',notchA.revision,a)).status,409);

    assert.equal((await choose('seize-bundle',floodGate.revision,b)).status,409);
    const gateBattle=(await choose('fight-sluice',floodGate.revision,b)).json.battle;
    assert.equal(gateBattle.storyEncounter,'hoi-3-sluice');
    assert.equal(gateBattle.battleMap.id,'vlk_hunt_map_4');
    assert.equal((await fight('flee',b)).json.battle.result,'fled');
    assert.equal((await choose('seize-bundle',floodGate.revision,b)).status,409);
    const retryGate=(await choose('fight-sluice',floodGate.revision,b)).json.battle;
    assert.notEqual(retryGate.id,gateBattle.id);
    await doWin(b,retryGate);
    const captured=(await choose('seize-bundle',floodGate.revision+1,b)).json;
    assert.equal(captured.floodProof,'courier-stake');
    assert.equal(captured.floodCost,'winter-rice-lost');
    const notchB=(await choose('count-notches',captured.revision,b)).json;
    assert.equal(notchB.scene,notchA.scene);
    assert.notEqual(notchB.text,notchA.text);
    const forgeB=(await choose('divert-homes',notchB.revision,b)).json;
    assert.equal(forgeB.chapter,'hoi-4');
    assert.equal(forgeB.sluiceChoice,'save-forge-road');

    const ashA=(await choose('cross-rope',forgeA.revision,a)).json;
    const ashB=(await choose('brace-road',forgeB.revision,b)).json;
    assert.equal(ashA.scene,'forge-bell');
    assert.equal(ashA.forgePreparation,'wet-hide');
    assert.equal(ashB.forgePreparation,'ore-cart');
    assert.match(ashA.text,/vớt ở bờ/);
    assert.match(ashB.text,/từng mang chiếc cọc/);
    assert.equal((await choose('keep-mold',ashA.revision,a)).status,409);
    assert.equal((await choose('save-mold',ashA.revision,a)).status,409);
    const forgeBattleA=(await choose('fight-ash',ashA.revision,a)).json.battle;
    assert.equal(forgeBattleA.storyEncounter,'hoi-4-ash');
    assert.equal(forgeBattleA.m.name,'Hầu Than');
    assert.equal(forgeBattleA.battleMap.id,'vlk_hunt_map_6');
    assert.equal(forgeBattleA.p.shield,Math.round(forgeBattleA.p.maxHp*.25));
    assert.equal((await fight('flee',a)).json.battle.result,'fled');
    assert.equal((await choose('save-mold',ashA.revision,a)).status,409);
    const forgeRetry=(await choose('fight-ash',ashA.revision,a)).json.battle;
    assert.notEqual(forgeRetry.id,forgeBattleA.id);
    await doWin(a,forgeRetry);
    assert.deepEqual(economy(),existing);
    assert.equal((await choose('save-mold',ashA.revision,a)).status,409);
    let priceA=(await choose('save-mold',ashA.revision+1,a)).json;
    const hammer=(await choose('read-iron-mark',priceA.revision,a)).json;
    assert.equal(hammer.scene,'side-hammer');
    priceA=(await choose('copy-hammer',hammer.revision,a)).json;
    assert.deepEqual(priceA.sideStories,['lamps','betel','hammer']);
    const hap=(await choose('melt-mold',priceA.revision,a)).json;
    assert.equal(hap.chapter,'hoi-5');
    assert.equal(hap.scene,'ash-witness');
    assert.equal(hap.forgeChoice,'save-hap');
    assert.equal((await choose('keep-mold',priceA.revision,a)).status,409);

    const forgeBattleB=(await choose('fight-ash',ashB.revision,b)).json.battle;
    const forgeGameB=app.game.battle([...app.game.battles.keys()].find(id=>app.game.battle(id).id===forgeBattleB.id));
    assert.equal(forgeGameB.m.nextAttackAt-forgeGameB.startAt,5000);
    assert.equal(forgeBattleB.p.shield,0);
    await doWin(b,forgeBattleB);
    const priceB=(await choose('save-mold',ashB.revision+1,b)).json;
    const mold=(await choose('keep-mold',priceB.revision,b)).json;
    assert.equal(mold.chapter,'hoi-5');
    assert.equal(mold.scene,'ash-mold');
    assert.equal(mold.forgeChoice,'save-mold');

    assert.equal((await choose('compare-mold',hap.revision,a)).status,409);
    assert.equal((await choose('call-hap',mold.revision,b)).status,409);
    assert.equal((await choose('open-ledger',hap.revision,a)).status,409);
    const testimony=(await choose('call-hap',hap.revision,a)).json;
    assert.match(testimony.text,/cùng một canh/);
    const imprint=(await choose('compare-mold',mold.revision,b)).json;
    assert.match(imprint.text,/Góc sứt ăn đúng/);
    const erasureA=(await choose('compare-two-receipts',testimony.revision,a)).json;
    const erasureB=(await choose('match-corner',imprint.revision,b)).json;
    assert.equal(erasureA.scene,'ash-erasure');
    assert.equal(erasureB.scene,erasureA.scene);
    const publicLedger=(await choose('open-ledger',erasureA.revision,a)).json;
    const smuggledLedger=(await choose('take-ledger',erasureB.revision,b)).json;
    assert.equal(publicLedger.chapter,'hoi-6');
    assert.equal(publicLedger.ledgerChoice,'public');
    assert.equal(smuggledLedger.chapter,'hoi-6');
    assert.equal(smuggledLedger.ledgerChoice,'smuggle');
    assert.notEqual(publicLedger.scene,smuggledLedger.scene);
    assert.equal((await choose('take-ledger',erasureA.revision,a)).status,409);

    async function crossOath(token,entrance,step,preparation){
        const enter=await choose(step,entrance.revision,token);
        assert.equal(enter.status,200,JSON.stringify(enter.json));
        const crossing=enter.json;
        assert.equal(crossing.scene,'oath-crossing');
        assert.equal(crossing.oathPreparation,preparation);
        assert.equal((await choose('read-oath',crossing.revision,token)).status,409);
        const start=async()=> {
            const result=await choose('fight-stone-drake',crossing.revision,token);
            assert.equal(result.status,200);
            assert.equal(result.json.battle.storyEncounter,'hoi-6-drake');
            assert.equal(result.json.battle.battleMap.id,'vlk_hunt_map_2');
            assert.equal(result.json.battle.m.name,'Giao Đá');
            return result.json.battle;
        };
        const first=await start();
        const serverBattle=[...app.game.battles.values()].find(b=>b.id===first.id);
        if(preparation==='ferry-ropes'){
            assert.equal(first.p.shield,Math.round(first.p.maxHp*.25));
            assert.equal(serverBattle.m.nextAttackAt-serverBattle.startAt,2000);
        } else {
            assert.equal(first.p.shield,0);
            assert.equal(serverBattle.m.nextAttackAt-serverBattle.startAt,5000);
        }
        assert.equal((await fight('flee',token)).json.battle.result,'fled');
        assert.equal((await choose('read-oath',crossing.revision,token)).status,409);
        const retry=await start();
        assert.notEqual(retry.id,first.id);
        await doWin(token,retry);
        assert.equal((await choose('read-oath',crossing.revision,token)).status,409);
        const slab=(await choose('read-oath',crossing.revision+1,token)).json;
        assert.equal(slab.scene,'oath-slab');
        assert.match(slab.text,preparation==='ferry-ropes'?/không thể so trực tiếp/:/mở sổ cạnh bia/);
        return slab;
    }
    const slabA=await crossOath(a,publicLedger,'gather-poling-crews','ferry-ropes');
    const slabB=await crossOath(b,smuggledLedger,'take-culvert','low-water');
    const witnessEnding=(await choose('hear-memory',slabA.revision,a)).json;
    const rubbingEnding=(await choose('take-rubbing',slabB.revision,b)).json;
    assert.equal(witnessEnding.chapter,'hoi-7');
    assert.equal(witnessEnding.oathChoice,'witness');
    assert.equal(rubbingEnding.chapter,'hoi-7');
    assert.equal(rubbingEnding.oathChoice,'rubbing');
    assert.equal((await choose('hear-memory',slabB.revision,b)).status,409);
    assert.deepEqual(economy(),existing);

    async function storyWin(token,scene,attack,proof,encounter,shield,delay){
        assert.equal((await choose(proof,scene.revision,token)).status,409);
        const r=await choose(attack,scene.revision,token);
        assert.equal(r.status,200,JSON.stringify(r.json));
        const b=r.json.battle;
        assert.equal(b.storyEncounter,encounter);
        assert.equal(b.battleMap.id,'vlk_hunt_map_4');
        assert.equal(b.p.shield,Math.round(b.p.maxHp*shield));
        const live=[...app.game.battles.values()].find(x=>x.id===b.id);
        assert.equal(live.m.nextAttackAt-live.startAt,2000+delay);
        await doWin(token,b);
        assert.equal((await choose(proof,scene.revision,token)).status,409);
        const revealed=await choose(proof,scene.revision+1,token);
        assert.equal(revealed.status,200,JSON.stringify(revealed.json));
        return revealed.json;
    }
    async function playFinal(token,branch,first,duChoice,last,shield,delay){
        const docket=(await choose(first,branch.revision,token)).json;
        assert.equal(docket.scene,'black-tide-docket');
        assert.match(docket.text,shield?/Mận đã nghe lời/:/bản chép riêng/);
        const pearls=await storyWin(token,docket,'fight-ink-drake','read-shoal','hoi-7-ink',shield,delay);
        assert.equal(pearls.scene,'black-tide-pearls');
        const vow=(await choose('meet-ferryman',pearls.revision,token)).json;
        assert.equal(vow.portrait,'DuHoai');
        const brother=(await choose('ask-about-brother',vow.revision,token)).json;
        const gate=(await choose(duChoice,brother.revision,token)).json;
        assert.equal(gate.chapter,'hoi-9');
        assert.equal((await choose(last,gate.revision,token)).status,409);
        const pact=await storyWin(token,gate,'fight-first-tide','enter-gate','hoi-9-first-tide',shield ? .30 : 0,delay?3500:0);
        assert.equal(pact.scene,'final-pact');
        const ending=(await choose(last,pact.revision,token)).json;
        assert.equal((await choose(last,pact.revision,token)).status,409);
        const chronicle=(await choose('read-epilogue',ending.revision,token)).json;
        assert.equal(chronicle.complete,true);
        if(token===a){
            assert.deepEqual(chronicle.choices.map(c=>c.id),['open-hidden-page']);
            const page=(await choose('open-hidden-page',chronicle.revision,token)).json;
            assert.equal(page.complete,true);
            assert.equal(page.scene,'secret-recess-seal');
            const closed=(await choose('close-hidden-page',page.revision,token)).json;
            assert.equal(closed.secretRead,true);
            assert.deepEqual(closed.choices,[]);
            assert.equal((await choose('open-hidden-page',closed.revision,token)).status,409);
            return closed;
        }
        assert.deepEqual(chronicle.choices,[]);
        assert.equal((await choose('open-hidden-page',chronicle.revision,token)).status,409);
        return chronicle;
    }
    const chronicleA=await playFinal(a,witnessEnding,'demand-transfer','take-testimony','keep-gate',.25,0);
    const chronicleB=await playFinal(b,rubbingEnding,'trace-duplicate','put-him-on-ferry','share-night',0,3000);
    assert.equal(chronicleA.ending,'seal');
    assert.equal(chronicleB.ending,'watch');
    assert.match(chronicleA.text,/Dư Hoài còn trong sổ/);
    assert.match(chronicleB.text,/chưa ký lời khai/);
    const earnedA=(await call(titles,null,a)).json;
    assert.deepEqual(earnedA.titles.filter(t=>t.earned).map(t=>t.id),['giu-deo','qua-ben','giu-khoa','giu-den']);
    assert.deepEqual((await call(titles,null,b)).json.titles.filter(t=>t.earned).map(t=>t.id),['giu-deo','lan-dau','chia-phien']);
    assert.equal((await call(titles,{title:'giu-den',revision:0},b)).status,409);
    const equipped=(await call(titles,{title:'giu-den',revision:earnedA.revision},a)).json;
    assert.equal(equipped.active.name,'Người Để Đèn');
    assert.equal((await call(titles,{title:null,revision:earnedA.revision},a)).status,409);
    const viewWithTitle=(await call(story,null,a)).json;
    assert.deepEqual(viewWithTitle,{...chronicleA,activeTitle:'Người Để Đèn'});
    assert.equal((await call(story,null,b)).json.activeTitle,undefined);
    assert.deepEqual(economy(),existing);

    const stopped=once(app.server,'close');
    app.close();await stopped;await start();
    const signedIn=(await call('/api/auth/account/login',{identity:'vanlan',password:pw})).json.accessToken;
    const restored=(await call(story,null,signedIn)).json;
    assert.deepEqual(restored,viewWithTitle);
    assert.equal((await call(titles,null,signedIn)).json.active.id,'giu-den');
    const removed=(await call(titles,{title:null,revision:equipped.revision},signedIn)).json;
    assert.equal(removed.active,null);
    assert.deepEqual((await call(story,null,signedIn)).json,chronicleA);
    const signedInB=(await call('/api/auth/account/login',{identity:'duhoai',password:pw})).json.accessToken;
    assert.deepEqual((await call(story,null,signedInB)).json,chronicleB);
    assert.equal(restored.floodProof,'bank-stake');assert.equal(restored.floodCost,'courier-escaped');
    assert.equal(restored.orderChoice,'warn');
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

test('six Hồi I–III histories preserve earned evidence and their costs after reloading',()=>{
    const {storyRoutes}=require('../ipa_core/vlk_story');
    const url='/api/v1/van-linh-ky/story';
    const user={id:'fixture'};
    for(const [route,evidence] of [['witness','witness'],['pursuit','bone'],['salt','bone']]){
        for(const orderChoice of ['warn','trace']){
            const store={data:{players:{fixture:{version:2,
                scene:orderChoice==='warn'?'flood-bank':'flood-gate',revision:9,route,evidence,orderChoice
            }}},flush(){}};
            let routes=storyRoutes(store,()=>true,{hasWon:()=>orderChoice==='trace'});
            const read=()=>routes['GET '+url]({user});
            const move=choice=>routes['POST '+url]({user,body:{choice,revision:read().revision}});
            if(orderChoice==='warn'){move('mark-bamboo');move('hold-mooring');}
            else move('seize-bundle'); // Engine victory is covered by the authenticated integration test.
            const clue=move('count-notches');
            assert.match(clue.text,/mười ba vết/);
            assert.match(clue.text,evidence==='witness'?/mười hai tiếng ông đã gõ/:/nhựa son/);
            const done=move(orderChoice==='warn'?'divert-mill':'divert-homes');
            const reloaded={data:JSON.parse(JSON.stringify(store.data)),flush(){}};
            routes=storyRoutes(reloaded,()=>true,{});
            assert.equal(read().route,route);
            assert.equal(read().evidence,evidence);
            assert.deepEqual(read(),done);
            assert.equal(done.floodCost,orderChoice==='warn'?'courier-escaped':'winter-rice-lost');
            assert.equal(done.chapter,'hoi-4');
        }
    }
});


test('both Gò Sắt outcomes can reach both Đình Tro decisions, without inventing absent evidence',()=>{
    const {storyRoutes}=require('../ipa_core/vlk_story');
    const url='/api/v1/van-linh-ky/story';
    const user={id:'fixture'};
    for(const [forgeChoice,scene,path] of [
        ['save-hap','ash-witness',['call-hap','compare-two-receipts']],
        ['save-mold','ash-mold',['compare-mold','match-corner']],
    ]) for(const [action,ledgerChoice] of [['open-ledger','public'],['take-ledger','smuggle']]){
        let store={data:{players:{fixture:{version:2,scene,revision:1,forgeChoice}}},flush(){}};
        let routes=storyRoutes(store,()=>true,{});
        const read=()=>routes['GET '+url]({user});
        const move=choice=>routes['POST '+url]({user,body:{choice,revision:read().revision}});
        assert.deepEqual(read().choices.map(c=>c.id),[path[0]]);
        assert.throws(()=>move(action),{status:409});
        for(const step of path)move(step);
        assert.match(read().text,/dòng thứ mười ba/);
        const done=move(action);
        assert.equal(done.ledgerChoice,ledgerChoice);
        assert.equal(done.forgeChoice,forgeChoice);
        store={data:structuredClone(store.data),flush(){}};
        routes=storyRoutes(store,()=>true,{});
        assert.deepEqual(read(),done);
    }
});


test('both Hồi VI ledger paths accept either ending and preserve inherited Gò Sắt choices',()=>{
    const {storyRoutes}=require('../ipa_core/vlk_story');
    const url='/api/v1/van-linh-ky/story';
    const user={id:'fixture'};
    for(const [ledgerChoice,initial,enter] of [
        ['public','oath-hearing','gather-poling-crews'],
        ['smuggle','oath-run','take-culvert'],
    ]) for(const [finish,choice] of [['hear-memory','witness'],['take-rubbing','rubbing']]){
        const store={data:{players:{fixture:{version:2,scene:initial,revision:8,
            forgeChoice:'save-mold',floodProof:'bank-stake',ledgerChoice}}},flush(){}};
        let won=false;
        const routes=storyRoutes(store,()=>true,{hasWon:(id,key)=>won&&key==='hoi-6-drake'});
        const read=()=>routes['GET '+url]({user});
        const move=choice=>routes['POST '+url]({user,body:{choice,revision:read().revision}});
        move(enter);
        assert.throws(()=>move('read-oath'),{status:409});
        won=true; // Actual encounter and win persistence are covered through HTTP above.
        move('read-oath');
        const result=move(finish);
        assert.equal(result.ledgerChoice,ledgerChoice);
        assert.equal(result.oathChoice,choice);
        assert.equal(result.forgeChoice,'save-mold');
        assert.equal(result.floodProof,'bank-stake');
    }
});


test('all twelve final story paths reach their terminal chronicle with the earlier costs intact',()=>{
    const {storyRoutes}=require('../ipa_core/vlk_story');
    const url='/api/v1/van-linh-ky/story';
    const user={id:'fixture'};
    for(const [oathChoice,entry,first] of [
        ['witness','black-tide-witness','demand-transfer'],
        ['rubbing','black-tide-rubbing','trace-duplicate'],
    ]) for(const [duChoice,duCommand] of [['testimony','take-testimony'],['ferry','put-him-on-ferry']])
        for(const [ending,endCommand] of [['release','release-names'],['seal','keep-gate'],['watch','share-night']]){
            const store={data:{players:{fixture:{version:2,scene:entry,revision:1,
                forgeChoice:'save-mold',orderChoice:'warn',sluiceChoice:'save-homes',route:'pursuit',oathChoice
            }}},flush(){}};
            const won=new Set();
            const routes=storyRoutes(store,()=>true,{hasWon:(id,key)=>won.has(key)});
            const read=()=>routes['GET '+url]({user});
            const move=choice=>routes['POST '+url]({user,body:{choice,revision:read().revision}});
            move(first);
            assert.throws(()=>move('read-shoal'),{status:409});
            won.add('hoi-7-ink');
            move('read-shoal'); move('meet-ferryman'); move('ask-about-brother'); move(duCommand);
            assert.throws(()=>move('enter-gate'),{status:409});
            won.add('hoi-9-first-tide');
            move('enter-gate');
            const selected=move(endCommand);
            if(ending==='seal')assert.match(selected.text,/Bà Tần gọi tên con/);
            const terminal=move('read-epilogue');
            assert.equal(terminal.chapter,'hoi-9');
            assert.equal(terminal.ending,ending);
            assert.equal(terminal.oathChoice,oathChoice);
            assert.equal(terminal.duChoice,duChoice);
            assert.equal(terminal.complete,true);
            assert.equal(terminal.forgeChoice,'save-mold');
            assert.match(terminal.text,/Hạp vẫn chờ/);
            assert.throws(()=>move(endCommand),{status:409});
        }
});
