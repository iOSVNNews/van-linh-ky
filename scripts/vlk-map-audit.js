'use strict';
const fs=require('node:fs');
const path=require('node:path');
const world=path.resolve(__dirname,'../unity_project/Assets/Resources/World');
function auditMaps(folder=world){
    return fs.readdirSync(folder)
        .map(file=>({file,id:/^map_(\d+)\.json$/.exec(file)?.[1]}))
        .filter(entry=>entry.id)
        .sort((a,b)=>Number(a.id)-Number(b.id))
        .map(({file,id})=>{
            const m=JSON.parse(fs.readFileSync(path.join(folder,file),'utf8'));
            const cells=m.w*m.h;
            if(!Number.isSafeInteger(cells)||cells<=0||cells>1000000)throw Error('Invalid map area: '+file);
            const blocks=Buffer.from(m.block,'base64');
            if(blocks.length<Math.ceil(cells/8))throw Error('Invalid collision grid: '+file);
            let free=0;
            for(let i=0;i<cells;i++)if((blocks[i>>3]&(1<<(i&7)))===0)free++;
            return {id:Number(id),name:m.name,realm:Number(id)<9?'Phàm Giới':'Tiên Giới',
                width:m.w,height:m.h,walkableTiles:free,towns:m.towns.length,huntZones:m.zones.length};
        });
}
if(require.main===module)console.log(JSON.stringify(auditMaps(),null,2));
module.exports={auditMaps};
