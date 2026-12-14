'use strict';
const test=require('node:test');
const assert=require('node:assert/strict');
const {createChannelAdmission}=require('../ipa_core/vlk_channels');
test('full channel suggests another one, keeps existing players, and admits a whole party or none',()=>{
    const a=createChannelAdmission([{id:'forest-1',area:'forest',capacity:3},
        {id:'forest-2',area:'forest',capacity:3},{id:'town-1',area:'town',capacity:4}]);
    assert.deepEqual(a.join('forest',['u1','u2']),{ok:true,channel:'forest-1'});
    assert.deepEqual(a.join('forest',['u3','u4'],'forest-1'),
        {ok:false,reason:'full',suggested:'forest-2'});
    assert.deepEqual(a.list('forest').map(v=>v.occupied),[2,0]);
    assert.deepEqual(a.join('forest',['u3','u4']),{ok:true,channel:'forest-2'});
    assert.deepEqual(a.join('forest',['a','b']),{ok:false,reason:'full',suggested:null});
    assert.deepEqual(a.join('forest',['u1','u2']),{ok:true,channel:'forest-1'});
    assert.deepEqual(a.join('town',['u2']),{ok:false,reason:'already_joined'});
    assert.deepEqual(a.list('forest').map(v=>v.occupied),[2,2]);
});
test('leases reserve the last slot, claimant heartbeat extends it, and empty slots reopen',async()=>{
    let current=0;
    const a=createChannelAdmission([{id:'r1',area:'river',capacity:1}],{now:()=>current,ttlMs:10});
    const [first,second]=await Promise.all(['p1','p2'].map(p=>Promise.resolve().then(()=>a.join('river',[p]))));
    assert.equal(first.ok,true);assert.equal(second.ok,false);
    current=8;assert.equal(a.heartbeat('p1','r1'),true);
    current=11;assert.equal(a.list('river')[0].open,0);
    current=18;assert.equal(a.heartbeat('p1','r1'),false);
    assert.equal(a.join('river',['p2']).ok,true);
    assert.equal(a.leave('p1','r1'),false);
    assert.equal(a.leave('p2','r1'),true);
    assert.equal(a.list('river')[0].open,1);
    assert.throws(()=>a.join('river',['p2','p2']));
});
