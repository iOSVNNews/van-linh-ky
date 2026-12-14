'use strict';

const test=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
const unity=path.resolve(__dirname,'../unity_project/Assets');
const core=name=>fs.readFileSync(path.join(unity,'Scripts/Core',name),'utf8');
const skills=require(path.join(unity,'Resources/OfflineHuntCatalog.json')).skills;
const slots=core('VlkOfflineSkillSlots.cs');
const ui=core('PrototypeBootstrap.OfflineSkills.cs');
const battle=core('PrototypeBootstrap.cs');
const systems=core('PrototypeBootstrap.Systems.cs');

test('the offline catalog has valid starting skills across all eight schools',()=>{
    assert.equal(skills.length,245);
    const schools=require(path.join(unity,'Resources/OfflineHuntCatalog.json')).classes.map(item=>item.id);
    assert.equal(schools.length,8);
    for (const school of schools){
        const available=skills.filter(skill=>skill.mon===school&&skill.realm===0&&!['escape','mana'].includes(skill.kind));
        assert.ok(available.length>=2,school);
    }
    assert.match(slots,/item\.mon == mon/);
    assert.match(slots,/item\.realm <= realm/);
    assert.match(slots,/item\.kind != "escape" && item\.kind != "mana"/);
});

test('old saves use legacy auto, while custom slots preserve exact positions including blanks',()=>{
    assert.match(slots,/Count = 5;/);
    assert.match(slots,/if \(preset == null\)[\s\S]*?available\.Count-Count/);
    assert.match(slots,/result\[i\] = available\.Find\(item=>item\.id==slots\[i\]\)/);
    assert.match(slots,/if \(i != index && current\[i\]\?\.id != id\) ids\[i\] = current\[i\]\?\.id/);
    assert.match(slots,/ids\[index\] = string\.IsNullOrEmpty\(id\) \? null : id/);
    assert.match(ui,/item\.mon == offlineProgress\.monClass/);
    assert.match(ui,/SaveOfflineProgress\(\);\s*OpenOfflineSkills\(\)/);
    assert.match(battle,/public List<VlkOfflineSkillPreset> skillPresets;/);
});

test('the offline menu and battle both honor the custom save without changing the online API',()=>{
    assert.match(systems,/if \(offlinePreview\) \{ OpenOfflineSkills\(\); return; \}/);
    assert.match(systems,/Act\("\/skill-slot"/);
    assert.match(battle,/offlineBattleSkills\.AddRange\(VlkOfflineSkillSlots\.Resolve\(AvailableOfflineSkills\(\),CurrentOfflinePreset\(\)\)\)/);
    assert.match(battle,/if \(candidate == null\) continue;/);
    assert.match(battle,/if \(equipped == null \|\| !offlineBattleSkills\.Contains\(equipped\)\) return;/);
    assert.match(battle,/var skill = i < offlineBattleSkills\.Count \? offlineBattleSkills\[i\] : null;/);
});
