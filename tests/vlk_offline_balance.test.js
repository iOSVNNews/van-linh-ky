'use strict';
const {test}=require('node:test');
const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');
const unity=path.resolve(__dirname,'../unity_project/Assets');
const monsters=require(path.join(unity,'Resources/OfflineHuntCatalog.json')).monsters;
const towns=require(path.join(unity,'Resources/OfflineState.json')).allTowns;
const source=fs.readFileSync(path.join(unity,'Scripts/Core/VlkOfflineBalance.cs'),'utf8');
const boot=fs.readFileSync(path.join(unity,'Scripts/Core/PrototypeBootstrap.cs'),'utf8');
const value=name=>{
    const found=new RegExp('const (?:int|float) '+name+' = ([.\\d]+)f?;').exec(source);
    assert.ok(found,name);
    return Number(found[1]);
};
const clamp=(v,min,max)=>Math.min(max,Math.max(min,v));
const strike=r=>value('BaseStrike')+value('StrikePerRealm')*clamp(r,0,65);
const round=n=>n%1===.5 && Math.floor(n)%2===0 ? Math.floor(n) : Math.round(n);
const armorAt=(m,newMode)=>clamp(Math.floor(m.def/value('DefenseDivisor')),0,newMode?
    Math.min(value('LegacyMaxArmor'),Math.floor(strike(m.realm)*value('ArmorBudget'))):value('LegacyMaxArmor'));
const health=(m,newMode)=>clamp(round(Math.max(value('MinHealth'),m.hp*value('HealthScale'))*(m.worldBoss?2:1)),
    value('MinHealth'),newMode?Math.min(value('LegacyMaxHealth'),strike(m.realm)*value(m.worldBoss?'BossHealthBudget':'RegularHealthBudget')):value('LegacyMaxHealth'));
const hit=(m,attacker,newMode)=>Math.max(18,strike(attacker)-armorAt(m,newMode));
const count=(m,newMode)=>Math.ceil(health(m,newMode)/hit(m,m.realm,newMode));
const reward=realm=>value('BaseStones')+value('StonesPerRealm')*clamp(realm,0,65);

test('offline cap removes late tier padding without reducing opening hunts',()=>{
    assert.match(boot,/VlkOfflineBalance\.MonsterHealth\(monster\?\.realm/);
    assert.match(boot,/VlkOfflineBalance\.MonsterArmor\(activeOfflineMonster\.realm, activeOfflineMonster\.def\)/);
    assert.equal(monsters.length,279);
    const common=monsters.filter(m=>!m.worldBoss);
    assert.equal(Math.max(...common.map(m=>count(m,false))),147);
    for (const m of monsters) {
        assert.ok(count(m,true)<= (m.worldBoss?17:9),m.name);
        assert.ok(count(m,true)<=count(m,false),m.name);
        if (m.realm<=5&&!m.worldBoss) assert.equal(count(m,true),count(m,false),m.name);
        assert.ok(hit(m,m.realm+5,true)>=hit(m,m.realm,true),m.name);
    }
});

test('offline town fees and per-win income are already within four same-tier wins',()=>{
    assert.equal(towns.length,65);
    assert.match(boot,/var earnedStones = VlkOfflineBalance\.RewardStones\(activeOfflineMonster\.realm\)/);
    assert.match(boot,/offlineProgress\.stones \+= earnedStones/);
    assert.match(boot,/\+\{earnedStones:N0\} linh thạch/);
    const journeys=towns.map(t=>Math.ceil(t.teleportCost/reward(t.realmMin)));
    assert.equal(Math.max(...journeys),4);
    assert.equal(Math.min(...journeys),1);
});

test('a three-skill opener comparison stays separate from device combat',()=>{
    // This ignores movement and cooldowns: a best-case attack count, not seconds.
    const mixed=(m,newMode)=>{
        const skill=Math.max(18,round((88+15*m.realm)*1.6)-armorAt(m,newMode));
        const hp=health(m,newMode);
        return hp<=3*skill ? Math.ceil(hp/skill) : 3+Math.ceil((hp-3*skill)/hit(m,m.realm,newMode));
    };
    const median=xs=>xs.sort((a,b)=>a-b)[Math.floor(xs.length/2)];
    const sameRealm=(r,mode)=>median(monsters.filter(m=>m.realm===r&&!m.worldBoss).map(m=>mixed(m,mode)));
    assert.equal(sameRealm(0,false),sameRealm(0,true));
    assert.equal(sameRealm(35,false),87);
    assert.equal(sameRealm(35,true),3);
    assert.match(boot,/skill \? 88 \+ offlineProgress\.realmIndex \* 15/);
});
