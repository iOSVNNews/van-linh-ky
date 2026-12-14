'use strict';
const test=require('node:test');
const assert=require('node:assert/strict');
const {plan,rows}=require('../scripts/vlk-balance-draft');
test('draft economy has 20 ordered tiers, expenses scaled to reachable income, and separate combat targets',()=>{
    const p=rows();assert.equal(p.length,20);
    assert.throws(()=>plan(0));assert.throws(()=>plan(21));assert.throws(()=>plan(1.5));
    for(const [i,r] of p.entries()){
        assert.equal(r.realm,i+1);
        if(i)assert.ok(r.incomePerReferenceWin>=p[i-1].incomePerReferenceWin);
        assert.ok(r.halfHealthHeal<r.incomePerReferenceWin);
        assert.ok(r.normalTeleport.max<=r.incomePerReferenceWin*1.25+10);
        assert.ok(r.allEquippedRepairBudgetPerReferenceWin<=r.incomePerReferenceWin*.18);
        assert.equal(r.grossPer20Wins,r.incomePerReferenceWin*20);
        assert.ok(r.targetPvESeconds.regular[1]<r.targetPvESeconds.elite[0]);
        assert.ok(r.targetPvESeconds.elite[1]<r.targetPvESeconds.boss[0]);
    }
});
