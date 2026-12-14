'use strict';
const test=require('node:test');
const assert=require('node:assert/strict');
const {regionalBattleMap}=require('../ipa_core/vlk_regional_maps');
test('all 19 province hunts have stable art slots; duels retain five regions',()=>{
    for(const mode of ['pvp_duel','pve_small_monster']){
        const seen=new Set();
        for(let i=1;i<=19;i++){
            const map=regionalBattleMap('map_'+i,mode);
            assert.ok(map,i);
            assert.equal(map.modeId,mode);
            if (mode === 'pve_small_monster') assert.equal(map.id, 'vlk_hunt_map_'+i);
            seen.add(map.id);
        }
        assert.equal(seen.size,mode==='pvp_duel'?5:19);
    }
    assert.equal(regionalBattleMap('map_4','pvp_duel').visualThemeId,'vlk/pvp/coast');
    assert.equal(regionalBattleMap('map_7','pve_small_monster').visualThemeId,'vlk/pve/stone');
    assert.equal(regionalBattleMap('map_1','pve_small_monster').name,'Bãi săn Thanh Châu');
    assert.equal(regionalBattleMap('map_12','pve_ancient_cave'),null);
    assert.equal(regionalBattleMap('map_999','pvp_duel'),null);
    const first=regionalBattleMap('map_4','pvp_duel');
    first.palette[0]='invalid';
    assert.notEqual(regionalBattleMap('map_4','pvp_duel').palette[0],'invalid');
});

test('a live synthetic PvE world fight retains its regional scene on later polls',async t=>{
    const fs=require('node:fs'),path=require('node:path'),os=require('node:os');
    const {once}=require('node:events'),{createIpaServer}=require('../ipa_server');
    const C=require('../ipa_core/catalog');
    const dataDir=fs.mkdtempSync(path.join(os.tmpdir(),'vlk-region-'));
    const app=createIpaServer({host:'127.0.0.1',port:0,dataDir,oauthEnv:{},logger:{log(){},error(){}},
        mailer:{isConfigured:()=>false,close(){}},
        vlkCatalogFile:path.resolve(__dirname,'../docs/van-linh-ky/catalog.vi.json')});
    t.after(()=>{app.close();fs.rmSync(dataDir,{recursive:true,force:true});});
    await once(app.server,'listening');
    const host='http://127.0.0.1:'+app.server.address().port;
    async function call(route,body,token){
        const res=await fetch(host+route,{method:body?'POST':'GET',
            headers:{'Content-Type':'application/json',...(token?{Authorization:'Bearer '+token}:{})},
            ...(body?{body:JSON.stringify(body)}:{})});
        return {status:res.status,value:await res.json()};
    }
    const signup=await call('/api/auth/account/register',{identity:'region_fixture',password:'Fixture-Region-Only'});
    assert.equal(signup.status,201);
    const token=signup.value.accessToken;
    const created=await call('/api/register',{gender:'nam',mon:'kiem',he:'kim',name:'Hải Sơn',
        appearance:'bach_van',talents:['dao_the','kiem_tam','tu_linh']},token);
    assert.equal(created.status,200);
    const monster=[...C.MONSTER_BY_ID.values()].find(def=>def.small&&(def.realm||0)===0);
    const hunt=await call('/api/hunt',{monsterId:monster.id},token);
    assert.equal(hunt.status,200,JSON.stringify(hunt.value));
    const first=await call('/api/battle/current',null,token);
    assert.equal(first.status,200);
    assert.match(first.value.battle.battleMap.id,/^vlk_hunt_map_([1-9]|1[0-9])$/);
    assert.match(first.value.battle.battleMap.visualThemeId,/^vlk\/pve\//);
    const second=await call('/api/battle/current',null,token);
    assert.deepEqual(second.value.battle.battleMap,first.value.battle.battleMap);
});

test('new province paintings use separate full-width art assets for their existing PvE slots',()=>{
    const fs=require('node:fs'),path=require('node:path');
    const root=path.resolve(__dirname,'../unity_project/Assets/Resources/BattleMaps');
    const sig=Buffer.from([137,80,78,71,13,10,26,10]);
    const hashes=new Set();
    const guids=new Set();
    const provinces = [[2,'U Châu'],[5,'Lôi Châu'],[6,'Viêm Châu'],[8,'Man Châu'],[10,'Thiên Ngoại Tiên Vực'],[11,'Thánh Linh Đại Lục'],[12,"Đạo Nguyên Thiên"],[13,"Chí Tôn Thần Giới"],[14,"Hỗn Độn Cổ Giới"],[15,"Bản Nguyên Hải"],[16,"Vạn Đạo Thần Vực"],[17,"Thời Không Trường Hà"],[18,"Siêu Thoát Thiên"],[19,"Sáng Thế Thần Quốc"]];
    for(const [province,name] of provinces){
        const slot=regionalBattleMap('map_'+province,'pve_small_monster');
        const asset=path.join(root,'VLK-PvE-map-'+String(province).padStart(2,'0')+'.png');
        const png=fs.readFileSync(asset);
        assert.deepEqual(png.subarray(0,8),sig);
        assert.equal(png.toString('ascii',12,16),'IHDR');
        assert.equal(png.readUInt32BE(16),1672);
        assert.equal(png.readUInt32BE(20),941);
        assert.ok(png.length < 3_600_000);
        assert.equal(slot.id,'vlk_hunt_map_'+province);
        assert.equal(slot.name,'Bãi săn '+name);
        const guid=/^guid: ([0-9a-f]{32})$/m.exec(fs.readFileSync(asset+'.meta','utf8'))?.[1];
        assert.ok(guid);
        guids.add(guid);
        hashes.add(require('node:crypto').createHash('sha256').update(png).digest('hex'));
    }
    assert.equal(guids.size,provinces.length);
    assert.equal(hashes.size,provinces.length);
});
