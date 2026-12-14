'use strict';
const fs=require('node:fs');
const {signManifest,readSignedManifest}=require('../ipa_core/vlk_manifest_signature');
const [manifest,keyFile,pinnedPub,out]=process.argv.slice(2);
if(![manifest,keyFile,pinnedPub,out].every(Boolean)) {
    console.error('Usage: node scripts/sign-vlk-manifest.js manifest.json PRIVATE_KEY_FILE PINNED_PUBLIC_KEY_FILE signed.json');
    process.exitCode=2;
} else {
    const signed=signManifest(fs.readFileSync(manifest),fs.readFileSync(keyFile));
    readSignedManifest(signed,fs.readFileSync(pinnedPub));
    fs.writeFileSync(out,JSON.stringify(signed,null,2)+'\n',{flag:'wx',mode:0o644});
}
