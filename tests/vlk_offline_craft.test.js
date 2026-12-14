'use strict';

const test=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
const unity=path.resolve(__dirname,'../unity_project/Assets');
const core=(name)=>fs.readFileSync(path.join(unity,'Scripts/Core',name),'utf8');
const cfg=require(path.join(unity,'Resources/OfflineHuntCatalog.json'));
const map=require(path.join(unity,'Resources/MapCatalog.json'));
const gear=require(path.join(unity,'Resources/OfflineEquipment.json'));
const rules=core('VlkOfflineCraft.cs');
const client=core('PrototypeBootstrap.OfflineCraft.cs');
const ui=core('PrototypeBootstrap.Systems.cs');
const recipes=[...rules.matchAll(/new Recipe\("([a-z0-9_]+)",(\d+),(\d+),(\d+),([^\n]+)/g)].map(
  ([,id,qty,stones,realm,parts])=>({id,qty:+qty,stones:+stones,realm:+realm,materials:[...parts.matchAll(/\("([a-z0-9_]+)",(\d+)\)/g)].map(([,id,n])=>[id,+n])})
);
const items=new Map(cfg.items.map(i=>[i.id,i]));

test('all six recipes use real starter loot, cost no more than one starter win in stones, and respect equip gates',()=>{
    assert.equal(recipes.length,6);
    const starter=new Set(map.towns.filter(t=>t.mapId==='map_1'&&t.realmMin===0).flatMap(t=>t.monsterPool));
    const ingredients=new Set(cfg.monsters.filter(m=>starter.has(m.id)&&m.realm<=1).flatMap(m=>m.drops.map(d=>d.id)));
    for(const r of recipes){
        assert.ok(items.has(r.id),r.id);
        assert.ok(r.qty>0&&r.stones>0&&r.stones<=300,r.id);
        if(items.get(r.id).kind==='equip'){
            const def=gear.items.find(e=>e.id===r.id);
            assert.ok(def&&r.realm===def.realmMin,r.id);
        }
        assert.equal(r.materials.length,2);
        assert.equal(new Set(r.materials.map(([id])=>id)).size,r.materials.length);
        for(const [id,n] of r.materials){
            assert.notEqual(id,r.id);
            assert.equal(items.get(id)?.kind,'mat');
            assert.ok(ingredients.has(id)&&n>0,id);
        }
    }
    assert.equal(recipes.filter(r=>items.get(r.id).kind==='cons').length,2);
});

test('crafting fails without mutating inventory and only offline routes use the local plan',()=>{
    assert.match(rules,/realm < recipe\.Realm/);
    assert.match(rules,/stones < recipe\.Stones/);
    assert.match(rules,/if \(count < material\.Count\)/);
    assert.match(rules,/int\.MaxValue - recipe\.Quantity/);
    assert.match(rules,/why = Check\(recipe,realm,stones,owned\);\s*if \(why != null\) return false/);
    assert.match(client,/if \(!VlkOfflineCraft\.TryPlan/);
    assert.match(client,/offlineProgress\.items = updated;\s*offlineProgress\.stones -= recipe\.Stones;\s*SaveOfflineProgress\(\)/);
    assert.doesNotMatch(client,/\bAct\(|\bFetch\(/);
    assert.match(ui,/if \(offlinePreview\) \{ OpenOfflineCraft\(\); return; \}/);
    assert.match(ui,/Fetch\("\/crafting"/);
});
