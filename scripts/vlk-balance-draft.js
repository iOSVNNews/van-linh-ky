'use strict';
// Planning only: not used by Game. Proposed tuning must be validated through
// each sect/build with real combat inputs, real rewards, and real-device play.
const winAnchors = [[1,680],[3,890],[6,1190],[11,1710],[16,2390],[20,2900]];
function stoneIncome(realm){
    if(!Number.isInteger(realm)||realm<1||realm>20)throw new RangeError('Expected draft realm 1–20.');
    for(let i=1;i<winAnchors.length;i++){
        const [to,max]=winAnchors[i], [from,min]=winAnchors[i-1];
        if(realm<=to)return Math.round((min+(max-min)*(realm-from)/(to-from))/10)*10;
    }
}
function plan(realm){
    const income=stoneIncome(realm);
    const round=v=>Math.ceil(v/10)*10;
    const regularTTK=[12,18], eliteTTK=[30,50], bossTTK=[85,120], duelTTK=[25,40];
    return {realm,incomePerReferenceWin:income,grossPer20Wins:income*20,
        halfHealthHeal:round(income*.8),normalTeleport:{min:round(income*.45),max:round(income*1.25)},
        allEquippedRepairBudgetPerReferenceWin:Math.floor(income*.18),
        craftCommonFee:round(income*6),majorBreakthroughFee:round(income*(12+realm)),
        targetPvESeconds:{regular:regularTTK,elite:eliteTTK,boss:bossTTK},targetEqualGearDuelSeconds:duelTTK};
}
const rows=()=>Array.from({length:20},(_,i)=>plan(i+1));
if(require.main===module)console.log(JSON.stringify(rows(),null,2));
module.exports={plan,rows};
