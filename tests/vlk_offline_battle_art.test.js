'use strict';

const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const {createHash} = require('node:crypto');
const {preparePvePack} = require('../scripts/vlk-pve-pack');
const unity = path.resolve(__dirname,'../unity_project/Assets');

test('offline client registry resolves the same nineteen real paintings as the optional pack', () => {
    const file = path.join(unity,'Scripts/Core/VlkOfflineBattleArt.cs');
    const source = fs.readFileSync(file,'utf8');
    const list = /ProvinceResources\s*=\s*\{([^}]+)\}/.exec(source)?.[1];
    assert.ok(list);
    const resources = [...list.matchAll(/"([A-Za-z0-9-]+)"/g)].map(match=>match[1]);
    const manifest = preparePvePack();
    assert.equal(resources.length,19);
    for (const [i, resource] of resources.entries()) {
        const map = manifest.assets[i];
        assert.equal(map.id,'vlk_hunt_map_'+(i+1));
        const localFile = path.join(unity,'Resources/BattleMaps',resource+'.png');
        assert.equal(createHash('sha256').update(fs.readFileSync(localFile)).digest('hex'),map.sha256);
    }
    assert.match(source,/if \(cave\) return "battle-pham-boss-cave"/);
    assert.ok(fs.existsSync(path.join(unity,'Resources/BattleMaps/battle-pham-boss-cave.png')));
});

test('offline encounter hooks give the art local region and only destroy the generated fallback', () => {
    const source = fs.readFileSync(path.join(unity,'Scripts/Core/PrototypeBootstrap.cs'),'utf8');
    assert.match(source,/StartOfflineBattleWithMonster\(monster, loc, provinceId, point\?\.kind == WorldPointKind\.Dungeon\)/);
    assert.match(source,/worldData\.RegionAt\(tile\.x, tile\.y\)\?\.id;/);
    assert.match(source,/StartOfflineBattleWithMonster\(monster, locName, provinceId \?\? worldMapId \?\? offlineHuntCatalog\?\.sourceMapId\)/);
    assert.match(source,/offlineBattleTexture = importedGround == null \? BuildOfflineBattleGround\(activeOfflineMonster\) : null;/);
    assert.match(source,/\.texture = importedGround \?\? offlineBattleTexture;/);
    assert.match(source,/Destroy\(offlineBattleTexture\)/);
    assert.doesNotMatch(source,/Destroy\(importedGround\)/);
});
