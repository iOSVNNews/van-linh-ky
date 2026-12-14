'use strict';

const {test} = require('node:test');
const assert = require('node:assert/strict');
const fs = require('node:fs');
const os = require('node:os');
const path = require('node:path');
const {once} = require('node:events');
const {createServer} = require('node:http');
const {createHash, generateKeyPairSync} = require('node:crypto');
const {preparePvePack} = require('../scripts/vlk-pve-pack');
const {regionalBattleMap} = require('../ipa_core/vlk_regional_maps');
const {signManifest, readSignedManifest} = require('../ipa_core/vlk_manifest_signature');

test('all eleven real art files can be packaged, signed, and downloaded from a staged catalogue', async t => {
    const root = fs.mkdtempSync(path.join(os.tmpdir(),'vlk-pve-pack-'));
    t.after(()=>fs.rmSync(root,{recursive:true,force:true}));
    const stage = path.join(root,'assets');
    const manifest = preparePvePack(stage);
    assert.deepEqual(preparePvePack(stage),manifest);
    assert.equal(manifest.kind,'pve-battle-painting');
    assert.deepEqual(manifest.assets.map(a=>a.id),Array.from({length:11},(_,i)=>
        regionalBattleMap('map_'+(i+1),'pve_small_monster').id));
    assert.equal(new Set(manifest.assets.map(a=>a.sha256)).size,11);

    const {privateKey,publicKey} = generateKeyPairSync('ed25519');
    const priv = privateKey.export({type:'pkcs8',format:'pem'});
    const pub = publicKey.export({type:'spki',format:'pem'});
    const envelope = signManifest(fs.readFileSync(path.join(stage,'manifest.json')),priv);
    const names = new Set(manifest.assets.map(a=>a.file));
    const server = createServer((req,res) => {
        const name = req.url.slice(1);
        if (name === 'signed.json') {
            res.setHeader('Content-Type','application/json');
            return res.end(JSON.stringify(envelope));
        }
        if (!names.has(name)) { res.statusCode=404; return res.end(); }
        res.setHeader('Content-Type','image/png');
        fs.createReadStream(path.join(stage,name)).pipe(res);
    });
    server.listen(0,'127.0.0.1');
    t.after(()=>{ server.closeAllConnections(); server.close(); });
    await once(server,'listening');
    const base = 'http://127.0.0.1:'+server.address().port+'/';
    const signed = await fetch(base+'signed.json');
    assert.equal(signed.status,200);
    const verified = readSignedManifest(await signed.json(),pub);
    assert.deepEqual(verified,manifest);
    let bytes = 0;
    for (const asset of verified.assets) {
        const response = await fetch(base+asset.file);
        assert.equal(response.status,200);
        assert.equal(response.headers.get('content-type'),'image/png');
        const buffer = Buffer.from(await response.arrayBuffer());
        bytes += buffer.length;
        assert.equal(buffer.length,asset.bytes);
        assert.equal(createHash('sha256').update(buffer).digest('hex'),asset.sha256);
    }
    assert.equal(bytes,verified.totalBytes);
    assert.equal((await fetch(base+'missing.png')).status,404);
    const pinned = verified.assets[0];
    const damaged = path.join(stage,pinned.file);
    fs.writeFileSync(damaged,Buffer.from('damaged'));
    const response = await fetch(base+pinned.file);
    assert.notEqual(createHash('sha256').update(Buffer.from(await response.arrayBuffer())).digest('hex'),pinned.sha256);
    assert.throws(()=>preparePvePack(stage),/different object/);
});

test('staging cannot follow a directory symlink into Unity Assets', t => {
    const root = fs.mkdtempSync(path.join(os.tmpdir(),'vlk-pve-stage-'));
    t.after(()=>fs.rmSync(root,{recursive:true,force:true}));
    const assets = path.resolve(__dirname,'../unity_project/Assets');
    assert.throws(()=>preparePvePack(path.join(assets,'DoNotWrite')),/outside Unity Assets/);
    const link = path.join(root,'linked');
    fs.symlinkSync(assets,link,'junction');
    assert.throws(()=>preparePvePack(path.join(link,'DoNotWrite')),/outside Unity Assets/);
});
