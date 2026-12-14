'use strict';
const chapter = 'hoi-1';
const legacyScenes = {
    inn: {
        speaker:'Bà Tần', title:'Bát cơm thứ hai',
        text:'Bà Tần dọn hai bát cơm, gạt miếng cơm cháy sang bát bên kia. “Chắc tay tôi quen,” bà nói. “Nhưng từ khi nào thì tôi chịu.” Ngoài bếp, một bóng sói tha thứ gì qua hàng phên.',
        actions:[{id:'follow',label:'Lần theo dấu chân',to:'ferry'}]
    },
    ferry: {
        speaker:'Dư Hoài', title:'Dấu chân ướt',
        text:'Dư Hoài đếm những dấu nước trên cầu. “Dấu chân chạy vào rừng, nước lại nhỏ ngược ra bến. Nó tha thứ gì ướt đi, chứ không quay đầu.” Giữa những rễ tùng, một sợi chỉ chàm mắc vào chiếc thẻ gỗ.',
        actions:[{id:'fight-wolf',label:'Đối mặt U Lang'},{id:'read',label:'Nhìn kỹ chiếc thẻ',to:'tablet'}]
    },
    tablet: {
        speaker:'Tần Miên', title:'Thẻ dưới rễ tùng',
        text:'Trên thẻ khắc tên Tần Miên. Tiếng cô vọng ra qua kẽ gỗ: “Mẹ vẫn chừa cơm cho tôi à? Nếu mẹ gọi đúng tên, người giữ sổ sẽ biết thẻ đã bị lấy.” Qua bờ bên kia, đèn nhà bà Tần vừa sáng.',
        actions:[{id:'return',label:'Đọc tên ở hiên nhà',to:'returned'},{id:'keep',label:'Giữ kín chiếc thẻ',to:'kept'}]
    },
    returned: {
        speaker:'Bà Tần',title:'Tên trở về',
        text:'Bà Tần nhớ tên con gái và chuyện Tần Miên hay cắn phải hạt sạn. Đến sáng, một người lạ mang dấu son tới hỏi bà từng có mấy người con. Bà tự ra mở cửa, giữ bát cơm thứ hai lại sau lưng.',
        actions:[{id:'inspect-bowl',label:'Xem đáy bát',to:'returned'}]
    },
    kept: {
        speaker:'Tần Miên',title:'Sau cây duối',
        text:'Bạn giấu chiếc thẻ dưới tay áo. Bà Tần vẫn dọn cơm như mọi tối. Tần Miên bảo bạn nhìn sau cây duối: người giữ sổ sẽ đứng ở đó, nơi ánh từ quán không tới. Bà dọn bát nhưng quên cất đôi đũa.',
        actions:[{id:'inspect-bowl',label:'Xem đáy bát',to:'kept'}]
    }
};
const hongHoang = {
    inn:{
        speaker:'Bà Tần',title:'Bát cơm trên lưng rồng',
        text:'Nền đất trở mình. Bà Tần chụp bát cơm thứ hai trước khi nó rơi xuống khe, rồi ngồi thừ ra, không nhớ mình vừa cứu bát cơm cho ai. Ngoài hiên, Tần Miên gọi mẹ. Bà quay lại: “Con nhà ai mà đứng ngoài mưa?” Sau lưng cô, mặt sông nổi lên một hàng vảy lớn bằng mái nhà.',
        actions:[{id:'follow',label:'Đưa hai người ra bến',to:'ferry'}]
    },
    ferry:{
        speaker:'Tần Miên',title:'Nhát đao trên đò',
        text:'Dư Hoài chém người anh kết nghĩa ngay trên đò. Ông giơ sợi dây có buộc mảnh xương, bảo người chết đã bán tên cả làng. U Lang giật lấy mảnh xương rồi phóng lên triền núi. Người giữ mõ vừa định cãi thì sàn đò vỡ; ông treo một tay ngoài mạn. Nước đã nuốt bậc đá đầu tiên.',
        actions:[{id:'rescue-keeper',label:'Kéo người giữ mõ lên',to:'keeper',evidence:'witness'},
            {id:'fight-wolf',label:'Đuổi theo U Lang'},{id:'read',label:'Đọc mảnh xương',to:'bone',evidence:'bone'}]
    },
    keeper:{
        speaker:'Người giữ mõ',title:'Mười hai tiếng mõ',
        text:'Ông ho đến khi nói được: “Ta gõ mười hai tiếng. Người xướng tên là Dư Hoài.” Đó là mười hai người bị đem thế cho cả làng. Tần Miên đưa ông vào khoang, kéo tấm chiếu trùm qua đầu gối ông. “Chờ hắn tự nói mình chưa từng gặp tôi.”',
        actions:[{id:'test-ferryman',label:'Đối chất trước dân làng',to:'testimony'}]
    },
    testimony:{
        speaker:'Tần Miên',title:'Tên tôi đứng thứ mấy?',
        text:'Dư Hoài quả quyết không biết cô. Tần Miên hỏi: “Vậy sao bác biết tên tôi đứng thứ mười hai?” Ông đáp “Thứ chín” trước khi kịp im. Dưới tấm chiếu, người giữ mõ nói vọng ra rằng ông có thể đọc lại cả mười hai tên. Dân làng giật mái chèo khỏi tay Dư Hoài. Mãi khi con đò rời bến, bà Tần mới hỏi ai đang cầm bát cơm của mình.',
        actions:[{id:'cross-together',label:'Đưa nhân chứng qua đèo',to:'ridge',route:'witness'}]
    },
    bone:{
        speaker:'Tần Miên',title:'Mảnh xương bỏng tay',
        text:'U Lang buông mảnh xương. Một mặt khắc tên Tần Miên. Mặt kia còn dấu tay dính nhựa đen của Dư Hoài. “Anh bác ấy cướp lại cho tôi,” cô nói. “Anh ấy chết vì chuyện đó.” Bà Tần đã sang đò mà vẫn gọi cô là người dưng. Bạn có thể phá khế để bà nhớ, hoặc giấu mảnh xương đi tìm người biết đọc dấu tay.',
        actions:[{id:'return',label:'Gọi tên Tần Miên',to:'flood'},
            {id:'keep',label:'Giấu xương, theo Tần Miên',to:'salt-path'}]
    },
    flood:{
        speaker:'Bà Tần',title:'Đêm nước xô qua núi',
        text:'Bà Tần gọi tên con trước khi bạn đọc hết nét cuối. Mảnh xương nứt. Bãi đò rùng mình, nước quật đổ lều canh. Dư Hoài đã vượt sang bờ kia; ông hét rằng hai mẹ con đánh thức rồng để hại cả làng. Bà Tần nắm tay con kéo lên lối núi. Lần này bà nhất quyết không buông.',
        actions:[{id:'climb',label:'Lên đèo trước toán săn',to:'pursuit',route:'pursuit'}]
    },
    'salt-path':{
        speaker:'Tần Miên',title:'Lời nói dối mua một đêm',
        text:'Tần Miên dặn bạn đưa cho Dư Hoài một mẩu xương trắng nhặt dưới gầm đò. Ông tưởng thẻ đã trôi mất tên, cho người lục cả hai bến. Bà Tần nhờ cô đưa bát cơm sang cho con gái bà. Tần Miên nhận bát, không sửa lời mẹ. Cô dẫn bạn men theo lối gùi muối, nơi dấu chân sẽ mất sau triều.',
        actions:[{id:'take-salt-road',label:'Men theo lối gùi muối',to:'salt',route:'salt'}]
    },
    ridge:{
        chapter:'hoi-2',speaker:'Nguyệt',title:'Đèo không tiếng vọng · Nhân chứng',
        text:'Nguyệt nhận ra nhịp mõ trước khi nhìn thấy đoàn người. Chị cho ông giữ mõ vào lán, rồi tắt đèn ngoài cửa. Ở bàn bên, người dẫn đường của Dư Hoài đã ghi tên ông vào danh sách người chết. Nguyệt vừa thấy danh sách được mang tới trước khi con đò cập bến.',
        actions:[]
    },
    pursuit:{
        chapter:'hoi-2',speaker:'Nguyệt',title:'Đèo không tiếng vọng · Bị truy đuổi',
        text:'Toán săn tới trạm trước hai mẹ con. Chúng gọi Tần Miên là kẻ phá khế. Nguyệt không cho ai mở cửa, nhưng lách qua khe ván đưa bạn một tấm lệnh đã đóng dấu. Lệnh truy đuổi được đóng từ trước giờ hạ thủy.',
        actions:[]
    },
    salt:{
        chapter:'hoi-2',speaker:'Nguyệt',title:'Đèo không tiếng vọng · Lối muối',
        text:'Nguyệt tìm thấy các bạn dưới sàn lán cân muối. Chị đặt mảnh xương bên một tấm lệnh có dấu tay đen giống hệt. Lệnh ấy yêu cầu khóa đường đèo trước giờ hạ thủy. Chị hỏi ai đã báo cho Dư Hoài biết con đò nào sẽ rời làng đêm nay.',
        actions:[]
    }
};

const base=()=>({version:2,scene:'inn',revision:0});
const scenesFor=state=>state.version===2?hongHoang:legacyScenes;
const fail=(message,status=409)=>{throw Object.assign(new Error(message),{status});};

function storyRoutes(store,requirePlayer,encounter) {
    const key='/api/v1/van-linh-ky/story';
    function load(user){
        if(!requirePlayer(user.id))fail('Tạo nhân vật trước khi mở sổ truyện.',404);
        return Object.hasOwn(store.data.players,user.id)?store.data.players[user.id]:base();
    }
    function save(id, state){
        const previous=Object.hasOwn(store.data.players,id);
        const old=store.data.players[id];
        store.data.players[id]=state;
        try{store.flush();}
        catch(e){if(previous)store.data.players[id]=old;else delete store.data.players[id];throw e;}
    }
    function recordWin(id){
        const state=load({id});
        if(state.scene==='ferry'&&!state.wolfWon)
            save(id,{...state,wolfWon:true,revision:state.revision+1});
    }
    function loadProgress(user){
        const state=load(user);
        if(state.scene==='ferry'&&!state.wolfWon&&encounter.hasWon(user.id)) {
            recordWin(user.id);
            return load(user);
        }
        return state;
    }
    function available(state){
        return scenesFor(state)[state.scene].actions.filter(a=>
            !(a.id==='inspect-bowl'&&state.clue)&&
            !(['fight-wolf','rescue-keeper'].includes(a.id)&&state.wolfWon)&&
            !(a.id==='read'&&!state.wolfWon));
    }
    function view(state){
        const s=scenesFor(state)[state.scene];
        return {ok:true,chapter:s.chapter||chapter,scene:state.scene,revision:state.revision,title:s.title,speaker:s.speaker,
            ...(state.evidence?{evidence:state.evidence}:{}),...(state.route?{route:state.route}:{}),
            text:state.clue?s.text+'\n\nDưới lớp men rạn có nét khắc: “Dư Hoài, người khách bên kia bàn.”':state.scene==='ferry'&&state.wolfWon?s.text+(state.version===2?' U Lang đã buông mảnh xương.':' U Lang lùi vào rừng, để lộ chiếc thẻ.'):s.text,
            choices:available(state).map(({id,label})=>({id,label}))};
    }
    return {
        ['GET '+key]:({user})=>view(loadProgress(user)),
        ['POST '+key]:({user,body})=>{
            const now=loadProgress(user);
            if(!body||!Number.isSafeInteger(body.revision)||body.revision!==now.revision)fail('Cảnh đã đổi. Mở lại để đọc tiếp.');
            const action=available(now).find(a=>a.id===body.choice);
            if(!action)fail('Không thể chọn việc này lúc này.');
            if(action.id==='fight-wolf')
                return {...view(now),battle:encounter.start(user.id,()=>recordWin(user.id))};
            if(action.id==='rescue-keeper'&&encounter.isActive(user.id))
                fail('Hãy rút khỏi trận U Lang trước khi cứu người giữ mõ.');
            const next={...now,scene:action.to,revision:now.revision+1,
                ...(action.id==='inspect-bowl'?{clue:true}:{}),
                ...(action.evidence?{evidence:action.evidence}:{}),
                ...(action.route?{route:action.route}:{})};
            save(user.id,next);
            return view(next);
        },
    };
}
module.exports={storyRoutes};
