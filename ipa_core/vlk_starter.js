'use strict';

// Loaned for the opening encounter only. Never add these to bags, training, or PvP.
const guard = Object.freeze({id:'vlk-lay-nuong',name:'Nương Mạn',icon:'◈',element:'tho',kind:'shield',
    rarity:'pt',realm:0,mp:8,cd:10,shield:.18,maxShield:.30});
const kits = new Map([
    ['go-set',Object.freeze({
        id:'go-set',name:'Gói Kiếm Gỗ Sét',gear:'Kiếm Gỗ Sét · +3 công',atk:3,def:0,
        skills:Object.freeze([Object.freeze({id:'vlk-sword-rain',name:'Rẽ Mưa',icon:'╱',element:'kim',
            kind:'atk',rarity:'pt',realm:0,mp:10,cd:6,power:1.50}),guard]),
    })],
    ['van-ti',Object.freeze({
        id:'van-ti',name:'Gói Áo Vân Ti',gear:'Áo Vân Ti · +4 thủ',atk:0,def:4,
        skills:Object.freeze([Object.freeze({id:'vlk-bamboo-sweep',name:'Quét Mạn',icon:'≈',element:'thuy',
            kind:'multi',rarity:'pt',realm:0,mp:9,cd:7,power:.68,hits:2}),guard]),
    })],
]);
function starterKit(id){return kits.get(id)||null;}
function starterView(kit){
    return kit?{id:kit.id,name:kit.name,gear:kit.gear,skills:kit.skills.map(s=>s.name),skillIcons:kit.skills.map(s=>s.id)}:null;
}
module.exports={starterKit,starterView};
