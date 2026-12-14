'use strict';
const test=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
const resources=path.resolve(__dirname,'../unity_project/Assets/Resources');
const code=fs.readFileSync(path.join(resources,'../Scripts/Core/VlkOfflineBossArt.cs'),'utf8');
const combat=fs.readFileSync(path.join(resources,'../Scripts/Core/PrototypeBootstrap.cs'),'utf8');

test('both custom silhouettes are RGBA sprites and are reachable in existing offline hunts',()=>{
    const map=JSON.parse(fs.readFileSync(path.join(resources,'MapCatalog.json')));
    const catalog=JSON.parse(fs.readFileSync(path.join(resources,'OfflineHuntCatalog.json')));
    for(const [image,species,provinces] of [
        ['GiaoDa','thanh_y_thuy_giao',['map_4']],
        ['HauThan','thach_hau',['map_2','map_3']],
    ]){
        assert.ok(catalog.monsters.some(m=>m.id===species));
        const selection=code.split('\n').find(row=>row.includes('monsterId == "'+species+'"'));
        const match=[...selection.matchAll(/provinceId == "(map_\d+)"/g)].map(x=>x[1]);
        assert.deepEqual(match,provinces);
        for(const id of provinces)assert.ok(map.towns.some(t=>t.mapId===id&&t.monsterPool?.includes(species)),id);
        const file=path.join(resources,'VLKStory',image+'.png');
        const png=fs.readFileSync(file);
        assert.equal(png.toString('hex',0,8),'89504e470d0a1a0a');
        assert.equal(png[25],6); // RGBA, required for the silhouette over any terrain.
        const meta=fs.readFileSync(file+'.meta','utf8');
        assert.match(meta,/spriteMode: 1/);
        assert.match(meta,/textureType: 8/);
    }
});

test('pose cues react to the existing offline clock without owning damage or leaving a stuck warning',()=>{
    assert.match(code,/if \(cave\) return Kind.None/);
    assert.match(code,/const float WindupSeconds = \.34f/);
    assert.match(code,/1f \+ \(stone \? -\.19f : \.14f\) \* charge/);
    assert.match(code,/primary\.color = secondary\.color = Color\.clear/);
    assert.doesNotMatch(code,/HP|AttackDamage|StartCoroutine/i);
    assert.match(combat,/offlineBossArt\.Show\(Time\.time, offlineNextEnemyAttackTime - Time\.time/);
    assert.match(combat,/offlineBossArt\?\.Release\(Time\.time\);\s*offlineNextEnemyAttackTime = Time\.time \+ 1\.15f;/);
    assert.equal((combat.match(/offlineBossArt\?\.Clear\(\)/g)||[]).length,2);
});
