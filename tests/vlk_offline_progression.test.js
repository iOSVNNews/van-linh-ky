'use strict';

const test=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
const assets=path.resolve(__dirname,'../unity_project/Assets');
const core=(file)=>fs.readFileSync(path.join(assets,'Scripts/Core',file),'utf8');
const logic=core('VlkOfflineProgression.cs');
const main=core('PrototypeBootstrap.cs');
const world=core('PrototypeBootstrap.World.cs');
const systems=core('PrototypeBootstrap.Systems.cs');
const offline=require(path.join(assets,'Resources/OfflineState.json'));
const maps=require(path.join(assets,'Resources/MapCatalog.json')).maps;
const names=require(path.join(assets,'Resources/OfflineHuntCatalog.json')).realmNames;
const c=name=>Number(new RegExp('const int '+name+' = (\\d+)').exec(logic)[1]);
const clamp=(n,min,max)=>Math.min(max,Math.max(min,n));
const canEnter=(r,min,immortal)=>clamp(r,0,c('MaxRealm'))>=Math.max(0,min)&&(!immortal||r>=c('AscensionRealm'));
const advance=(r,x,enemy)=>{
    r=clamp(r,0,c('MaxRealm'));x=Math.max(0,x);
    if(r===c('MaxRealm'))return [r,x,0];
    const gained=c('BaseExperience')+clamp(enemy,0,c('MaxRealm'))*c('ExperiencePerRealm');
    x+=gained;
    while(r<c('MaxRealm')) {
        const threshold=c('BaseThreshold')+r*c('ThresholdPerRealm');
        if(x<threshold)break;
        x-=threshold;r++;
    }
    return [r,Math.min(x,2**31-1),gained];
};

test('existing offline XP curve reaches Bán Tiên and retains the old cap and balance',()=>{
    const gate=c('AscensionRealm');
    assert.equal(names[gate],'Bán Tiên');
    assert.equal(names.length,c('MaxRealm')+1);
    assert.match(main,/var names = offlineHuntCatalog\?\.realmNames;/);
    assert.deepEqual(advance(10,280,10),[11,0,570]);
    let realm=0,xp=0,wins=0;
    while(realm<gate && wins<100){[realm,xp]=advance(realm,xp,realm);wins++;}
    assert.equal(realm,gate);
    assert.equal(wins,21);
    assert.deepEqual(advance(65,2147483647,65),[65,2147483647,0]);
    assert.equal(advance(64,2147483647,65)[0],65);
    assert.match(logic,/long bank = \(long\)experience \+ gained/);
    assert.match(main,/VlkOfflineProgression\.Gain\(ref offlineProgress\.realmIndex, ref offlineProgress\.experience/);
});

test('old v1 save fixtures keep legitimate destinations; inaccessible towns fall back',()=>{
    const townFor=(id,realm)=>offline.allTowns.find(t=>
        t.id===id&&canEnter(realm,t.realmMin,maps.find(m=>m.id===t.mapId)?.ascensionRequired))??offline.town;
    assert.equal(townFor('tien_gioi_khoi_nguyen',10).id,offline.town.id);
    assert.equal(townFor('tien_gioi_khoi_nguyen',11).id,'tien_gioi_khoi_nguyen');
    assert.equal(townFor('map_10_town_1',11).id,offline.town.id);
    assert.equal(townFor('man_hoang_thien_dia',11).id,'man_hoang_thien_dia');
    assert.equal(townFor('missing_town',65).id,offline.town.id);
    assert.match(main,/OfflineProgressKey = "tutien\.offline\.progress\.v1"/);
    assert.match(main,/JsonUtility\.FromJson<OfflineProgressSave>\(saved\)/);
    assert.match(main,/!PlayerPrefs\.HasKey\(backupKey\)\) PlayerPrefs\.SetString\(backupKey, saved\)/);
    assert.match(main,/CanEnter\(offlineProgress\.realmIndex,\s*town\["realmMin"\]\.Int\(\), savedWorld == "world_tien"\)/);
});

test('offline gates use the paired endpoint and persist it instead of resetting position',()=>{
    assert.equal(maps.find(m=>m.id==='map_9').realmMin,c('AscensionRealm'));
    assert.match(world,/FindOfflineGate\(poi\.targetMapId, "province_gate", poi\.gateId\)/);
    assert.match(world,/gate\.kind == kind && gate\.regionId == mapId && gate\.gateId == gateId/);
    assert.match(world,/SetOfflineWorldDestination\(targetTown, mapId, tile\.x, tile\.y\)/);
    assert.match(world,/SetInt\("tt_offline_world_y", y\);\s*PlayerPrefs\.SetString\("tt_offline_world_mapId", mapId\);\s*PlayerPrefs\.SetInt\("tt_world_layout", WorldLayoutRev\);\s*SaveOfflineProgress\(\)/);
    assert.match(world,/if \(CanResumeOfflineTile\(data, cell\)\) return cell;/);
    assert.match(world,/client\.Post\("\/world\/ascension-gate"/);
    assert.match(systems,/if \(offlinePreview\) \{ Toast\("Ngoại tuyến tự lên cảnh giới/);
    assert.match(systems,/VlkOfflineProgression\.NextThreshold\(index\)/);
});
