'use strict';
// Derive a compact client-only snapshot. No backend edits or calls.
const fs = require('node:fs');
const path = require('node:path');
const {EQUIP_BY_ID} = require('../ipa_core/catalog');
const resource = path.resolve(__dirname,'../unity_project/Assets/Resources/OfflineEquipment.json');
const source = require('../unity_project/Assets/Resources/OfflineHuntCatalog.json');
function packEquipment() {
    return {items:source.items.filter(item=>item.kind==='equip').map(({id})=>{
        const item=EQUIP_BY_ID.get(id);
        if(!item)throw new Error('Equipment has no slot in the local source catalog: '+id);
        return {id,slot:item.slot,realmMin:Math.max(0,item.realmMin||0),
            attack:Math.max(0,item.stats?.atk||0),defense:Math.max(0,item.stats?.def||0),hp:Math.max(0,item.stats?.hp||0)};
    })};
}
if(require.main===module){
    const text='{"items":[\n'+packEquipment().items.map(e=>JSON.stringify(e)).join(',\n')+'\n]}\n';
    if(process.argv[2]==='--check'){
        if(fs.readFileSync(resource,'utf8')!==text)throw new Error('OfflineEquipment.json needs regeneration.');
    }else fs.writeFileSync(resource,text);
}
module.exports={packEquipment};
