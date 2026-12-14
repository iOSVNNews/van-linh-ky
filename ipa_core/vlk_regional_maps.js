'use strict';

const { MAP_BY_ID } = require('./catalog');

// Regional scenery changes presentation only; existing battle rewards,
// collision rules, PvP participants and cave rotations retain their semantics.
const areas = Object.freeze({
 forest: ['Tịch Lâm','Rừng tùng', 'Sương mỏng', ['#283B32','#6A8060','#B48C56']],
 coast: ['Hải Châu','Bãi đá ven biển', 'Gió biển', ['#263F4C','#77949B','#C6A683']],
 highland: ['Vân Sơn','Đài núi phủ sương', 'Sương núi', ['#3C4C62','#8094AA','#C2BCC4']],
 stone: ['Xích Vân','Đèo đá đỏ','Bụi núi', ['#4B352C','#855D49','#BA8E60']],
 cloud: ['Thiên Vân','Mây trên bậc đá','Mây tĩnh', ['#27354C','#8192B3','#E0BE89']],
});
const zone = Object.freeze([
    '', 'forest','forest','highland','coast','highland','stone','stone','forest',
    'cloud','cloud','forest','cloud','highland','stone','coast','cloud','cloud','cloud','cloud',
]);
const modeNames=Object.freeze({pve_small_monster:'PvE Tiểu Yêu',pvp_duel:'PvP Quyết Đấu'});
function regionalBattleMap(provinceId,mode){
    if(!Object.hasOwn(modeNames,mode))return null;
    const i=/^map_([1-9]|1[0-9])$/.exec(provinceId??'');
    if(!i)return null;
    const kind=zone[Number(i[1])],pvp=mode==='pvp_duel',immortal=Number(i[1])>=9;
    const [name,terrain,weather,palette]=areas[kind];
    const provinceName=MAP_BY_ID.get(provinceId)?.provinceName || name;
    return { id:pvp?'vlk_duel_'+kind:'vlk_hunt_'+provinceId,
        name:pvp?'Lôi đài '+name:'Bãi săn '+provinceName,
        description:pvp?'Sân đấu đối xứng, tách khỏi bản đồ hành tẩu.':'Bãi giao chiến ngoài trời, tách khỏi đường hành tẩu.',
        terrain,layout:pvp?'symmetric_duel_field':'open_hunt_field',weather,palette:[...palette],
        visualThemeId:'vlk/'+(pvp?'pvp':'pve')+'/'+kind,
        isActive:true,modeId:mode,modeName:modeNames[mode],
        realmSetId:immortal?'tien_gioi':'pham_gioi',
        realmSetName:immortal?'Tiên Giới':'Phàm Giới' };
}
module.exports = { regionalBattleMap };
