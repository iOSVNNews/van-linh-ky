'use strict';
const {test}=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
const root=path.resolve(__dirname,'../unity_project/Assets/Scripts/Core');
const controller=fs.readFileSync(path.join(root,'VlkOfflineBattleInput.cs'),'utf8');
const game=fs.readFileSync(path.join(root,'PrototypeBootstrap.cs'),'utf8');

test('both automatic movement and automatic attack require explicit offline auto mode',()=>{
    assert.match(controller,/Auto = false;/);
    assert.match(controller,/CanAutomate\(float now\) => Auto && !HasHeld && now >= manualUntil/);
    assert.match(game,/var input = manual \? offlineBattleInput\.Direction : Vector2\.zero;/);
    assert.match(game,/if \(!manual && canAutomate\)/);
    assert.match(game,/if \(canAutomate && distance < 250f && now >= offlineNextPlayerAttackTime\)/);
    assert.match(game,/"AttackSword".+\(\) => OfflineBattleAction\(false\)/);
    assert.match(game,/offlineBattleInput\.Reset\(\);\s*offlineAutoButton = Button\("Tự đánh: Tắt"/);
});

test('a release affects only the matching pointer, and pausing clears held directions',()=>{
    assert.match(controller,/held\[pointerId\] = direction;/);
    assert.match(controller,/if \(!held\.TryGetValue\(pointerId, out var current\) \|\| current != direction\) return;/);
    assert.match(controller,/held\.Remove\(pointerId\);\s*manualUntil = now \+ ManualGraceSeconds;/);
    assert.match(game,/Bind\(EventTriggerType\.PointerDown, id => offlineBattleInput\.Press/);
    assert.match(game,/Bind\(EventTriggerType\.PointerUp, id => offlineBattleInput\.Release/);
    assert.match(game,/Bind\(EventTriggerType\.PointerExit, id => offlineBattleInput\.Release/);
    assert.match(game,/if \(!focused && offlineBattleRoot != null\) offlineBattleInput\.ClearDirections/);
    assert.match(game,/if \(paused && offlineBattleRoot != null\) offlineBattleInput\.ClearDirections/);
});
