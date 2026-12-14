'use strict';
const fs = require('node:fs');
const path = require('node:path');
const { createHash } = require('node:crypto');
const fields = ['schema', 'paths', 'realms', 'qiLimits', 'jadeLimits', 'lands', 'slots', 'items', 'quests'];
// This endpoint publishes reference data only. Do not use it to modify the
// existing Unity engine's rules or write to legacy player saves.
function openVanLinhCatalog(filename) {
    if (!filename) return null;
    if (!path.isAbsolute(filename) || path.basename(filename) !== 'catalog.vi.json') {
        throw new Error('IPA_VLK_CATALOG_FILE must name an absolute catalog.vi.json path.');
    }
    function read() {
        const fd = fs.openSync(filename, fs.constants.O_RDONLY | fs.constants.O_NOFOLLOW | fs.constants.O_NONBLOCK);
        try {
            const stat = fs.fstatSync(fd);
            if (!stat.isFile() || stat.size > 128*1024 || stat.size === 0) throw new Error('Invalid catalogue file.');
            const bytes = Buffer.alloc(stat.size);
            if (fs.readSync(fd, bytes, 0, stat.size, 0) !== stat.size) throw new Error('Incomplete catalogue file.');
            const obj = JSON.parse(bytes.toString('utf8'));
            if (!obj || obj.schema !== 1 || Object.keys(obj).some(k=>!fields.includes(k)) ||
                fields.some(k=>!Object.hasOwn(obj,k)) ||
                !Array.isArray(obj.lands) || !Array.isArray(obj.quests) || !Array.isArray(obj.realms) ||
                !obj.items || typeof obj.items !== 'object') throw new Error('Invalid catalogue schema.');
            return {
                ok: true, world: 'van-linh-ky', mode: 'reference',
                version: createHash('sha256').update(JSON.stringify(obj)).digest('hex'),
                catalog: obj,
            };
        } finally { fs.closeSync(fd); }
    }
    read(); // Fail at boot if explicitly configured with an invalid input.
    return read;
}
module.exports = { openVanLinhCatalog };
