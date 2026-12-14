'use strict';
// In-memory reference implementation for one game process. An HTTP handler
// must derive members from authenticated party state, never from a client list.
// Multiple servers need one atomic reservation store; do not deploy this map
// in parallel processes as if it were a distributed gate.
function createChannelAdmission(definitions,{now=Date.now,ttlMs=45_000}={}){
    if(!Number.isSafeInteger(ttlMs)||ttlMs<1)throw new TypeError('Invalid lease time.');
    const channels=new Map();
    const places=new Map();
    for(const d of definitions){
        if(typeof d.id!=='string'||typeof d.area!=='string'||channels.has(d.id)||
           !Number.isSafeInteger(d.capacity)||d.capacity<1)throw new TypeError('Bad channel setup.');
        channels.set(d.id,{id:d.id,area:d.area,capacity:d.capacity});
    }
    function sweep(t){
        for(const [member,p] of places)if(p.until<=t)places.delete(member);
    }
    function count(id){
        let n=0;
        for(const p of places.values())if(p.channel===id)n++;
        return n;
    }
    function list(area){
        sweep(now());
        return [...channels.values()].filter(x=>x.area===area).map(c=>{
            const occupied=count(c.id);
            return {id:c.id,capacity:c.capacity,occupied,open:c.capacity-occupied};
        });
    }
    function join(area,verifiedMembers,preferred){
        if(!Array.isArray(verifiedMembers)||!verifiedMembers.length||
           verifiedMembers.some(x=>typeof x!=='string'||x.length<1||x.length>160)||
           new Set(verifiedMembers).size!==verifiedMembers.length)throw new TypeError('Invalid verified members.');
        const t=now();sweep(t);
        const choices=[...channels.values()].filter(c=>c.area===area);
        if(preferred!==undefined&&!choices.some(c=>c.id===preferred))return {ok:false,reason:'unknown_channel'};
        // Idempotent: a party already on the same channel stays until it
        // explicitly leaves; new arrivals never move existing members.
        const active=verifiedMembers.map(m=>places.get(m)?.channel);
        if(active.some(Boolean)){
            if(active[0]&&active.every(c=>c===active[0])&&channels.get(active[0]).area===area&&
               (!preferred||active[0]===preferred))return {ok:true,channel:active[0]};
            return {ok:false,reason:'already_joined'};
        }
        const offer=choices.find(c=>count(c.id)+verifiedMembers.length<=c.capacity);
        const selected=preferred?choices.find(c=>c.id===preferred):offer;
        if(!selected||count(selected.id)+verifiedMembers.length>selected.capacity)
            return {ok:false,reason:choices.length?'full':'unknown_area',suggested:offer?.id??null};
        for(const m of verifiedMembers)places.set(m,{channel:selected.id,until:t+ttlMs});
        return {ok:true,channel:selected.id};
    }
    function heartbeat(member,channel){
        const t=now();sweep(t);
        const p=places.get(member);
        if(!p||p.channel!==channel)return false;
        p.until=t+ttlMs;return true;
    }
    function leave(member,channel){
        sweep(now());
        if(places.get(member)?.channel!==channel)return false;
        return places.delete(member);
    }
    return {list,join,heartbeat,leave};
}
module.exports={createChannelAdmission};
