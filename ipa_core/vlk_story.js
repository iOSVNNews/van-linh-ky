'use strict';
const chapter = 'hoi-1';
const scenes = {
    inn: {
        speaker:'Bà Tần', title:'Bát cơm thứ hai',
        text:'Bà Tần dọn hai bát cơm, gạt miếng cơm cháy sang bát bên kia. “Chắc tay tôi quen,” bà nói. “Nhưng từ khi nào thì tôi chịu.” Ngoài bếp, một bóng sói tha thứ gì qua hàng phên.',
        actions:[{id:'follow',label:'Lần theo dấu chân',to:'ferry'}]
    },
    ferry: {
        speaker:'Dư Hoài', title:'Dấu chân ướt',
        text:'Dư Hoài đếm những dấu nước trên cầu. “Dấu chân chạy vào rừng, nước lại nhỏ ngược ra bến. Nó tha thứ gì ướt đi, chứ không quay đầu.” Giữa những rễ tùng, một sợi chỉ chàm mắc vào chiếc thẻ gỗ.',
        actions:[{id:'read',label:'Nhìn kỹ chiếc thẻ',to:'tablet'}]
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
const base=()=>({scene:'inn',revision:0,clue:false});
const fail=(message,status=409)=>{throw Object.assign(new Error(message),{status});};

function storyRoutes(store,requirePlayer) {
    const key='/api/v1/van-linh-ky/story';
    function load(user){
        if(!requirePlayer(user.id))fail('Tạo nhân vật trước khi mở sổ truyện.',404);
        return Object.hasOwn(store.data.players,user.id)?store.data.players[user.id]:base();
    }
    function view(state){
        const s=scenes[state.scene];
        return {ok:true,chapter,scene:state.scene,revision:state.revision,title:s.title,speaker:s.speaker,
            text:state.clue?s.text+'\n\nDưới lớp men rạn có nét khắc: “Dư Hoài, người khách bên kia bàn.”':s.text,
            choices:s.actions.filter(a=>!(a.id==='inspect-bowl'&&state.clue)).map(({id,label})=>({id,label}))};
    }
    return {
        ['GET '+key]:({user})=>view(load(user)),
        ['POST '+key]:({user,body})=>{
            const now=load(user);
            if(!body||!Number.isSafeInteger(body.revision)||body.revision!==now.revision)fail('Cảnh đã đổi. Mở lại để đọc tiếp.');
            const action=scenes[now.scene].actions.find(a=>a.id===body.choice);
            if(!action||(action.id==='inspect-bowl'&&now.clue))fail('Không thể chọn việc này lúc này.');
            const next={scene:action.to,revision:now.revision+1,clue:now.clue||action.id==='inspect-bowl'};
            const previous=Object.hasOwn(store.data.players,user.id);
            store.data.players[user.id]=next;
            try{store.flush();}
            catch(e){if(previous)store.data.players[user.id]=now;else delete store.data.players[user.id];throw e;}
            return view(next);
        },
    };
}
module.exports={storyRoutes};
