'use strict';
// Use offline with a deployment key, not in a public server startup script.
const {createHash,createPrivateKey,createPublicKey,sign,verify}=require('node:crypto');
const domain=Buffer.from('iOSVN:Van-Linh-Ky:content-manifest:v1\0','utf8');
const keyId=pub=>createHash('sha256').update(pub.export({type:'spki',format:'der'})).digest('hex');
const maxBytes=256*1024;
const decode=(encoded, limit)=>{
    if(typeof encoded!=='string'||encoded.length>Math.ceil(limit*4/3)||!/^[A-Za-z0-9_-]+$/.test(encoded))
        throw new Error('Invalid envelope encoding.');
    const raw=Buffer.from(encoded,'base64url');
    if(raw.length>limit||raw.toString('base64url')!==encoded)throw new Error('Invalid envelope bytes.');
    return raw;
};
function signManifest(bytes,key){
    if(!Buffer.isBuffer(bytes)||!bytes.length||bytes.length>maxBytes)throw new Error('Invalid manifest size.');
    const priv=createPrivateKey(key);
    if(priv.asymmetricKeyType!=='ed25519')throw new Error('Use an Ed25519 signing key.');
    const pub=createPublicKey(priv);
    JSON.parse(bytes.toString('utf8'));
    return {schema:1,keyId:keyId(pub),payload:bytes.toString('base64url'),
        signature:sign(null,Buffer.concat([domain,bytes]),priv).toString('base64url')};
}
function readSignedManifest(envelope,pinnedPublicKey){
    const pub=createPublicKey(pinnedPublicKey);
    if(!envelope||envelope.schema!==1||pub.asymmetricKeyType!=='ed25519'||envelope.keyId!==keyId(pub))
        throw new Error('Unknown manifest key or schema.');
    const bytes=decode(envelope.payload,maxBytes),sig=decode(envelope.signature,64);
    if(sig.length!==64||!verify(null,Buffer.concat([domain,bytes]),pub,sig))
        throw new Error('Manifest signature is invalid.');
    return JSON.parse(bytes.toString('utf8'));
}
module.exports={signManifest,readSignedManifest};
