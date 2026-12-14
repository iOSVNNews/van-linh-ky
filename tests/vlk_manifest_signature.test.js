'use strict';
const test=require('node:test');
const assert=require('node:assert/strict');
const {generateKeyPairSync}=require('node:crypto');
const {signManifest,readSignedManifest}=require('../ipa_core/vlk_manifest_signature');
const keys=()=>{
    const pair=generateKeyPairSync('ed25519');
    return {priv:pair.privateKey.export({type:'pkcs8',format:'pem'}),pub:pair.publicKey.export({type:'spki',format:'pem'})};
};
test('content manifest accepts the pinned key and rejects modification or another signer',()=>{
    const original=Buffer.from(JSON.stringify({schema:1,assets:[{sha256:'a'.repeat(64),bytes:15}]}));
    const a=keys(),b=keys(),sealed=signManifest(original,a.priv);
    assert.deepEqual(readSignedManifest(sealed,a.pub),JSON.parse(original));
    assert.throws(()=>readSignedManifest({...sealed,payload:Buffer.from('{"schema":1,"assets":[]}').toString('base64url')},a.pub),/signature/);
    assert.throws(()=>readSignedManifest(signManifest(original,b.priv),a.pub),/key/);
    assert.throws(()=>readSignedManifest({...sealed,signature:sealed.signature+'='},a.pub),/encoding/);
});
