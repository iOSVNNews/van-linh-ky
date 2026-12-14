'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const { once } = require('node:events');
const { createIpaServer } = require('../ipa_server');

test('existing IPA server can serve the optional versioned catalogue without touching legacy saves', async t=>{
    const dir=fs.mkdtempSync(path.join(os.tmpdir(),'vlk-catalog-'));
    const catalogFile=path.join(dir,'catalog.vi.json'), legacyDir=path.join(dir,'legacy'), previewDir=path.join(dir,'preview');
    const initial=require('../docs/van-linh-ky/catalog.vi.json');
    const config={port:0,host:'127.0.0.1',oauthEnv:{},logger:{log(){},error(){}},mailer:{isConfigured:()=>false,close(){}}};
    function publish(c){fs.writeFileSync(catalogFile+'.tmp',JSON.stringify(c));fs.renameSync(catalogFile+'.tmp',catalogFile);}
    publish(initial);
    const old=createIpaServer({...config,dataDir:legacyDir,vlkCatalogFile:''});
    const newer=createIpaServer({...config,dataDir:previewDir,vlkCatalogFile:catalogFile});
    t.after(()=>{old.close();newer.close();fs.rmSync(dir,{recursive:true,force:true});});
    await Promise.all([once(old.server,'listening'),once(newer.server,'listening')]);
    const get=(app,url)=>fetch('http://127.0.0.1:'+app.server.address().port+url);
    const endpoint='/api/v1/van-linh-ky/catalog';
    assert.equal((await get(old,endpoint)).status,401);
    assert.equal((await get(newer,'/api/state')).status,401);
    const before=await (await get(newer,endpoint)).json();
    assert.equal(before.mode,'reference');
    assert.deepEqual(before.catalog,initial);
    publish({...initial,items:{...initial.items,talon:{...initial.items.talon,cost:15}}});
    const r=await get(newer,endpoint);assert.equal(r.status,200);
    const newerCatalog=await r.json();
    assert.notEqual(newerCatalog.version,before.version);
    assert.equal(newerCatalog.catalog.items.talon.cost,15);
    assert.deepEqual(fs.readdirSync(legacyDir),[]);
    assert.deepEqual(fs.readdirSync(previewDir),[]);
    publish({...initial,serverSecret:'never-serve'});
    assert.equal((await get(newer,endpoint)).status,503);
    assert.equal((await get(newer,'/health')).status,200);
});
