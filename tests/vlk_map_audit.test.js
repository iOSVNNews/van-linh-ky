'use strict';
const test=require('node:test');
const assert=require('node:assert/strict');
const {auditMaps}=require('../scripts/vlk-map-audit');
test('audits the actual 19 province files and collision dimensions',()=>{
    const rows=auditMaps();
    assert.deepEqual(rows.map(x=>x.id),Array.from({length:19},(_,i)=>i+1));
    assert.equal(rows.filter(x=>x.realm==='Phàm Giới').length,8);
    for(const r of rows){
        assert.equal(r.width,256);assert.equal(r.height,160);
        assert.ok(r.walkableTiles>0&&r.walkableTiles<r.width*r.height);
        assert.ok(r.towns>0&&r.huntZones>0);
    }
});
