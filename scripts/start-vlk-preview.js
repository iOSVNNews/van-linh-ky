'use strict';

const { mkdtempSync, rmSync } = require('node:fs');
const { tmpdir } = require('node:os');
const { join, resolve } = require('node:path');
const { createIpaServer } = require('../ipa_server');

const host = '127.0.0.1';
const port = Number(process.env.VLK_PREVIEW_PORT || 8791);
if (!Number.isInteger(port) || port < 1 || port > 65535) {
    console.error('VLK_PREVIEW_PORT phải từ 1 đến 65535.');
    process.exit(2);
}
const dataDir = mkdtempSync(join(tmpdir(), 'van-linh-ky-preview-'));
let stopped = false;
function removeData() {
    rmSync(dataDir, { recursive:true, force:true });
}
let app;
try {
    app = createIpaServer({
        host, port, dataDir, oauthEnv:{},
        mailer:{ isConfigured:()=>false, close(){} },
        vlkCatalogFile:resolve(__dirname, '../docs/van-linh-ky/catalog.vi.json'),
    });
} catch (error) {
    removeData();
    throw error;
}
app.server.once('listening', () => console.log(
    `Vạn Linh Ký thử nghiệm: http://${host}:${port}/api (dữ liệu tạm, không dùng save thật)`));
app.server.once('error', () => {
    if (stopped) return;
    stopped = true;
    try { app.close(); } finally {
        removeData();
        process.exitCode = 1;
    }
});
function stop() {
    if (stopped) return;
    stopped = true;
    app.server.once('close', removeData);
    app.close();
}
process.once('SIGINT', stop);
process.once('SIGTERM', stop);
