'use strict';

// Stage immutable image files and an unsigned manifest. No deployment or Unity source changes.
const fs = require('node:fs');
const path = require('node:path');
const {createHash, randomUUID} = require('node:crypto');

const resources = path.resolve(__dirname, '../unity_project/Assets/Resources');
const dedicated = {
    1: 'battle-pham-small-monster.png',
    2: 'VLK-PvE-map-02.png',
    3: 'VLK-Van-Son-PvE.png',
    4: 'battle-vlk-coast.png',
    5: 'VLK-PvE-map-05.png',
    6: 'VLK-PvE-map-06.png',
    7: 'VLK-PvE-map-07.png',
    8: 'VLK-PvE-map-08.png',
    9: 'VLK-PvE-map-09.png',
    10: 'VLK-PvE-map-10.png',
    11: 'VLK-PvE-map-11.png',
    12: 'VLK-PvE-map-12.png',
    13: 'VLK-PvE-map-13.png',
    14: 'VLK-PvE-map-14.png',
    15: 'VLK-PvE-map-15.png',
    16: 'VLK-PvE-map-16.png',
    17: 'VLK-PvE-map-17.png',
    18: 'VLK-PvE-map-18.png',
    19: 'VLK-PvE-map-19.png',
};
const signature = Buffer.from('89504e470d0a1a0a', 'hex');
const endsWithIend = Buffer.from('0000000049454e44ae426082', 'hex');

function ensureStageOutside(destination, protectedPaths) {
    // Resolve the closest existing ancestor before creating anything, including symlink paths.
    let existing = path.resolve(destination);
    const missing = [];
    while (!fs.existsSync(existing)) {
        missing.unshift(path.basename(existing));
        existing = path.dirname(existing);
    }
    const canonical = path.join(fs.realpathSync(existing), ...missing);
    for (const blocked of protectedPaths.map(p => fs.realpathSync(p))) {
        const rel = path.relative(blocked, canonical);
        if (rel === '' || (!path.isAbsolute(rel) && rel !== '..' && !rel.startsWith('..' + path.sep)))
            throw new Error('Choose a staging directory outside Unity Assets and the source directory.');
    }
    return canonical;
}

function pngEntry(source, province, filename) {
    const file = path.join(source, filename);
    const stat = fs.lstatSync(file);
    if (!stat.isFile() || stat.size < 45 || stat.size > 8 * 1024 * 1024) throw new Error('Unexpected image size or type: ' + filename);
    const data = fs.readFileSync(file);
    if (!data.subarray(0,8).equals(signature) || data.readUInt32BE(8) !== 13 ||
        data.toString('ascii',12,16) !== 'IHDR' || !data.subarray(-12).equals(endsWithIend))
        throw new Error('Not a complete PNG: ' + filename);
    const width = data.readUInt32BE(16), height = data.readUInt32BE(20);
    if (!width || !height || width > 4096 || height > 4096 || width * height > 8_388_608)
        throw new Error('Unsupported PNG dimensions: ' + filename);
    const id = 'vlk_hunt_map_' + province;
    const sha256 = createHash('sha256').update(data).digest('hex');
    return {entry:{id,file:id + '.' + sha256 + '.png',sha256,bytes:data.length,width,height},data};
}

function preparePvePack(destination, source = path.join(resources,'BattleMaps')) {
    const output = destination && ensureStageOutside(destination,[source,path.dirname(resources)]);
    const records = Object.entries(dedicated).map(([id,name]) => pngEntry(source,id,name));
    const manifest = {schema:1,kind:'pve-battle-painting',
        totalBytes:records.reduce((sum,r)=>sum+r.entry.bytes,0),assets:records.map(r=>r.entry)};
    if (output) {
        fs.mkdirSync(output,{recursive:true});
        for(const {entry,data} of records) {
            const filename = path.join(output,entry.file);
            try { fs.writeFileSync(filename,data,{flag:'wx'}); }
            catch (err) {
                if (err.code !== 'EEXIST' || !fs.lstatSync(filename).isFile() ||
                    !fs.readFileSync(filename).equals(data)) throw new Error('Stage already contains a different object: ' + entry.file);
            }
        }
        const temp = path.join(output,'.manifest-' + randomUUID());
        fs.writeFileSync(temp,JSON.stringify(manifest,null,2)+'\n',{flag:'wx'});
        try { fs.renameSync(temp,path.join(output,'manifest.json')); }
        finally { fs.rmSync(temp,{force:true}); }
    }
    return manifest;
}

if (require.main === module) console.log(JSON.stringify(preparePvePack(process.argv[2]),null,2));
module.exports = {preparePvePack};
