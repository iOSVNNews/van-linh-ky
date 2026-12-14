'use strict';
// Prepare, do not deploy. Sources remain untouched until a real iPhone build
// proves the fallback and downloads work on both Wi-Fi and no network.
const fs = require('node:fs');
const path = require('node:path');
const { createHash } = require('node:crypto');
const terrain = {
    world_pham: 'world_pham_terrain.bytes',
    world_tien: 'world_tien_terrain.bytes',
};
function preparePack(source, destination) {
    if (destination) {
        const src = path.resolve(source), dst = path.resolve(destination);
        if (src === dst || dst.startsWith(src + path.sep)) throw new Error('Choose a directory outside Unity Resources.');
    }
    const data = Object.entries(terrain).map(([id, name]) => {
        const bytes = fs.readFileSync(path.join(source, name));
        if (bytes.length < 24 || !bytes.subarray(0,8).equals(Buffer.from([137,80,78,71,13,10,26,10])) ||
            bytes.toString('ascii',12,16) !== 'IHDR') throw new Error('Invalid PNG: ' + name);
        const sha256 = createHash('sha256').update(bytes).digest('hex');
        const out = id + '.' + sha256 + '.png';
        return { entry: {id, file:out, sha256, bytes:bytes.length, width:bytes.readUInt32BE(16), height:bytes.readUInt32BE(20)}, bytes };
    });
    const manifest = { schema:1, kind:'terrain-painting', totalBytes:data.reduce((sum,x)=>sum+x.entry.bytes,0),
        assets:data.map(x=>x.entry) };
    if (destination) {
        fs.mkdirSync(destination,{recursive:true});
        for (const {entry,bytes} of data) {
            const out=path.join(destination,entry.file);
            // A version-named object is immutable: never overwrite unknown bytes.
            try { fs.writeFileSync(out,bytes,{flag:'wx'}); }
            catch (e) { if (e.code!=='EEXIST' || !fs.readFileSync(out).equals(bytes)) throw e; }
        }
        const temp=path.join(destination,'manifest.json.tmp');
        fs.writeFileSync(temp,JSON.stringify(manifest,null,2)+'\n',{flag:'wx'});
        fs.renameSync(temp,path.join(destination,'manifest.json'));
    }
    return manifest;
}
if (require.main===module) {
    const out=process.argv[2];
    const source=path.resolve(__dirname,'../unity_project/Assets/Resources/World');
    console.log(JSON.stringify(preparePack(source,out),null,2));
}
module.exports={preparePack};
