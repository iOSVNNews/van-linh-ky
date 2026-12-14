'use strict';
const {test}=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
const {packEquipment}=require('../scripts/vlk-offline-equipment');
const assets=path.resolve(__dirname,'../unity_project/Assets');
const core=name=>fs.readFileSync(path.join(assets,'Scripts/Core',name),'utf8');
const snapshot=require(path.join(assets,'Resources/OfflineEquipment.json'));
const catalog=require(path.join(assets,'Resources/OfflineHuntCatalog.json'));
const gear=core('VlkOfflineEquipment.cs');
const ui=core('PrototypeBootstrap.OfflineGear.cs');
const boot=core('PrototypeBootstrap.cs');
const bag=core('PrototypeBootstrap.Systems.cs');

test('all 826 offline equipment definitions and all loot IDs have a valid slot',()=>{
    assert.deepEqual(snapshot,packEquipment());
    assert.equal(snapshot.items.length,826);
    const ids=new Map(snapshot.items.map(i=>[i.id,i]));
    assert.equal(ids.size,826);
    assert.deepEqual(new Set(snapshot.items.map(i=>i.slot)),new Set(['weapon','armor','acc','nhan_tru_do','vong','lo_dinh','phi_kiem']));
    assert.equal(ids.get('moc_kiem').slot,'weapon');
    assert.equal(ids.get('bo_y').slot,'armor');
    for(const def of snapshot.items)for(const k of ['realmMin','attack','defense','hp'])
        assert.ok(Number.isInteger(def[k])&&def[k]>=0,def.id+' '+k);
    for(const def of catalog.monsters)for(const drop of def.drops||[])
        if(drop.kind==='equip')assert.ok(ids.has(drop.id),drop.id);
});

test('offline bag saves slot references, checks ownership and does not transfer the item count',()=>{
    assert.match(boot,/OfflineProgressKey = "tutien\.offline\.progress\.v1"/);
    assert.match(boot,/public List<VlkWornItem> worn = new List<VlkWornItem>/);
    assert.match(boot,/freshSave && offlineProgress\.items\.Count == 0/);
    assert.match(gear,/realm >= item\.realmMin && owned\(item\.id\) > 0/);
    assert.match(gear,/worn\.RemoveAll\(row => row\?\.slot == item\.slot\);\s*if \(previous != id\) worn\.Add/);
    assert.match(gear,/!seen\.Add\(row\.slot\)/);
    assert.doesNotMatch(ui,/AddOfflineInventory\(|RemoveOfflineInventory\(/);
    assert.match(boot,/stack\.quantity == quantity && IsOfflineWearing\(itemId\)/);
    assert.match(ui,/SaveOfflineProgress\(\);\s*RebuildOfflineInventory\(offlineGearTab\)/);
    assert.match(ui,/ScrollColumn\(panel,8f,8\)/);
    assert.match(bag,/if \(offlinePreview\) \{ ShowOfflineInventory\(\); return; \}/);
    assert.match(bag,/Act\("\/equip", Body\("uid", uid\)/);
});

test('gear changes combat stats but cannot refill current HP when swapping',()=>{
    assert.match(boot,/rawDamage - armor \+ OfflineGearAttack\(\)/);
    assert.match(boot,/damage \+ UnityEngine\.Random\.Range\(0, 7\) - OfflineGearDefense\(\)/);
    assert.match(boot,/OfflineMaxHp.+\+ OfflineGearHp\(\)/);
    assert.match(ui,/offlineProgress\.hp = Mathf\.Clamp\(offlineProgress\.hp, 1, OfflinePlayerMaxHp\(\)\)/);
    assert.match(ui,/if \(!offlineGearCatalog\.Available\)/);
});
