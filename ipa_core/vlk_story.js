'use strict';
const {starterKit,starterView}=require('./vlk_starter');
const {viewTitles}=require('./vlk_titles');
const chapter = 'hoi-1';
const portraits={'Tần Miên':'TanMien','Bà Tần':'BaTan','Dư Hoài':'DuHoai'};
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
        text:'Nền đất trở mình. Bà Tần chụp bát cơm thứ hai trước khi nó rơi xuống khe, rồi ngồi thừ ra, không nhớ mình vừa cứu bát cơm cho ai. Ngoài hiên, Tần Miên gọi mẹ. Bà quay lại: “Con nhà ai mà đứng ngoài mưa?” Sau lưng cô, mặt sông nổi lên một hàng vảy lớn bằng mái nhà. Bà Tần gạt tấm chiếu, đưa bạn chọn thanh kiếm gỗ sét đánh nhanh hoặc chiếc áo dày chống đòn, rồi chỉ lối xuống bến.',
        actions:[{id:'follow',label:'Mượn Kiếm Gỗ Sét',to:'ferry',starter:'go-set'},
            {id:'borrow-robe',label:'Mượn Áo Vân Ti',to:'ferry',starter:'van-ti'}]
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
        text:'Bà Tần gọi tên con trước khi bạn đọc hết nét cuối. Mảnh xương nứt. Tần Miên nhặt lấy phần mang dấu son. Bãi đò rùng mình, nước quật đổ lều canh. Dư Hoài đã vượt sang bờ kia; ông hét rằng hai mẹ con đánh thức rồng để hại cả làng. Bà Tần nắm tay con kéo lên lối núi. Lần này bà nhất quyết không buông.',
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
        actions:[{id:'brace-beam',label:'Chống xà, che cho người giữ mõ',to:'watch',prep:'ward'}]
    },
    pursuit:{
        chapter:'hoi-2',speaker:'Nguyệt',title:'Đèo không tiếng vọng · Bị truy đuổi',
        text:'Toán săn tới trạm trước hai mẹ con. Chúng gọi Tần Miên là kẻ phá khế. Nguyệt không cho ai mở cửa, nhưng lách qua khe ván đưa bạn một tấm lệnh đã đóng dấu. Lệnh truy đuổi được đóng từ trước giờ hạ thủy.',
        actions:[{id:'douse-lamps',label:'Tắt đèn, dẫn toán săn đi lạc',to:'watch',prep:'shadow'}]
    },
    salt:{
        chapter:'hoi-2',speaker:'Nguyệt',title:'Đèo không tiếng vọng · Lối muối',
        text:'Nguyệt tìm thấy các bạn dưới sàn lán cân muối. Chị đặt mảnh xương bên một tấm lệnh có dấu tay đen giống hệt. Lệnh ấy yêu cầu khóa đường đèo trước giờ hạ thủy. Chị hỏi ai đã báo cho Dư Hoài biết con đò nào sẽ rời làng đêm nay.',
        actions:[{id:'raise-sail',label:'Căng buồm muối cản gió quật',to:'watch',prep:'windbreak'}]
    },
    watch:{
        chapter:'hoi-2',speaker:'Nguyệt',title:'Giữ trạm đến rạng sáng',
        text:'Tiếng chân của toán săn mất hẳn. Nguyệt ngẩng đầu: trên mái, một con chim lông đỏ đang rút dần từng chiếc đinh giữ ngói. Dưới sân còn người chưa kịp qua hẻm đá. Chị cầm cuộn lệnh chạy xuống, bảo bạn giữ sân đủ lâu cho người cuối cùng đi khỏi.',
        actions:[{id:'fight-bird',label:'Chặn Xích Vũ Điểu'},{id:'read-order',label:'Xem lệnh đóng đèo',to:'order'}]
    },
    order:{
        chapter:'hoi-2',speaker:'Kỷ Xích',title:'Con dấu dưới lớp sáp',
        text:'Nguyệt hơ tấm lệnh trên ngọn đèn. Lớp sáp chảy để lộ dấu khác bên dưới: dấu của người giữ cống Bãi Bồi. Kỷ Xích nói ông dùng nó để mở một lối thoát cho dân. Nhưng giờ ghi trên tấm lệnh lại sớm hơn con nước. Nếu đem bản sao xuống làng, họ có thể rời đi trước khi cống mở. Nếu giữ nguyên niêm rồi lần theo người giao lệnh, bạn có cơ hội gặp kẻ đã đặt giờ.',
        actions:[{id:'warn-village',label:'Gửi bản sao xuống Bãi Bồi',to:'flood-bank',orderChoice:'warn'},
            {id:'tail-courier',label:'Giữ niêm, theo người giao lệnh',to:'flood-gate',orderChoice:'trace'},
            {id:'see-lamps',label:'Hỏi Nguyệt về đèn thứ ba',to:'side-lamps',side:'lamps'}]
    },
    'side-lamps':{
        chapter:'hoi-2',speaker:'Nguyệt',title:'Chuyện bên đường · Ngọn đèn thứ ba',
        text:'Trạm chỉ cấp hai ngọn đèn. Nguyệt đặt thêm chiếc thứ ba dưới sàn cho những người không có tên trong sổ qua đèo. Có lần chị đếm đủ số trên giấy rồi đóng cửa, để một đứa trẻ ngủ ngoài mưa. Chị vẫn nhớ đôi guốc nhỏ ở cửa, chứ không bao giờ biết tên đứa trẻ đó. Dưới đáy đèn có khắc một nét ngắn: “Đợi”.',
        actions:[{id:'leave-lamp-lit',label:'Để đèn sáng cho người tới sau',to:'order',sideDone:'lamps'}]
    },
    'flood-bank':{
        chapter:'hoi-3',speaker:'Mận',title:'Sông dâng ngang cửa · Bến làng',
        text:'Mận đã kéo hai thuyền lên trước cửa đình nhờ bản sao đến kịp. Tần Miên nhúng một nhánh củi xuống nước: nó văng về giữa dòng, không trôi xuôi. Cô chỉ lên gò tre có đường cọc đi sát mép. Bên kia sông, kẻ giao lệnh đang tìm lối trốn.',
        actions:[{id:'mark-bamboo',label:'Đánh dấu lối gò tre',to:'flood-escort'}]
    },
    'flood-escort':{
        chapter:'hoi-3',speaker:'Tần Miên',title:'Chuyến đò thứ hai',
        text:'Tần Miên đứng ở cọc cuối, đón từng người. Mận nhất quyết đợi ông cụ nhà cạnh kho. Bạn phải ghì dây cho chuyến đò quay lại; bên kia, kẻ giao lệnh đã dắt ngựa lên dốc. Bạn không thể cùng lúc giữ dây và đuổi hắn.',
        actions:[{id:'hold-mooring',label:'Giữ dây đưa chuyến cuối qua',to:'flood-found',floodCost:'courier-escaped',floodProof:'bank-stake'}]
    },
    'flood-found':{
        chapter:'hoi-3',speaker:'Mận',title:'Cọc trắng ở mép bờ',
        text:'Chuyến cuối lên bờ đủ người. Khi Mận thu dây, một cọc xương bật lên từ bùn, có vết gọt còn mới. Bên kia, kẻ giao lệnh đã đi mất. Tần Miên lau bùn ở đầu cọc rồi đưa nó cho bạn.',
        actions:[{id:'count-notches',label:'Đếm vết khắc trên cọc',to:'flood-accuse'}]
    },
    'flood-gate':{
        chapter:'hoi-3',speaker:'Lẫm',title:'Sông dâng ngang cửa · Sau cống',
        text:'Tần Miên nhận ra người giao lệnh nhờ sợi dây muối buộc ở cổ tay. Hắn đưa chìa cho Lẫm qua chấn song, rồi thả thú giữ cống để chặn đường bạn. Tần Miên đi men sau kè để cắt đường lui. Bên kia bờ, lửa trong kho lúa tắt phụt dưới nước.',
        actions:[{id:'fight-sluice',label:'Chặn thú giữ cống'},{id:'seize-bundle',label:'Chặn người giao lệnh',to:'flood-seized',floodCost:'winter-rice-lost',floodProof:'courier-stake'}]
    },
    'flood-seized':{
        chapter:'hoi-3',speaker:'Tần Miên',title:'Bọc vải có buộc dây muối',
        text:'Tần Miên bắt kịp kẻ giao lệnh ở cuối kè. Hắn bóp rơi bọc vải; bên trong là chìa dự phòng và một cọc xương đã khắc vạch. Khi hai người quay lại, kho lúa mùa đông chỉ còn thấy được sống mái.',
        actions:[{id:'count-notches',label:'Đếm vết khắc trên cọc',to:'flood-accuse'}]
    },
    'flood-accuse':{
        chapter:'hoi-3',speaker:'Lẫm',title:'Cọc thứ mười ba',
        text:'Cọc có mười ba vết. Tờ lệnh và lời Dư Hoài chỉ nói mười hai. Lẫm bảo vết cuối là vết người thợ trượt tay. Nhưng nó sâu hơn cả mười hai vết kia, và có lớp nhựa son khô ở đáy. Cọc chứng minh có điều bị giấu, chưa chứng minh ai đã sửa khế. Dưới chân, nước đã dâng ngang then cống.',
        actions:[{id:'divert-mill',label:'Mở nhánh lò để cứu nhà dân',to:'forge-homes',sluiceChoice:'save-homes'},
            {id:'divert-homes',label:'Giữ đường lò, dồn nước qua xóm',to:'forge-road',sluiceChoice:'save-forge-road'},
            {id:'listen-man',label:'Nghe Mận kể về gói trầu',to:'side-betel',side:'betel'}]
    },
    'side-betel':{
        chapter:'hoi-3',speaker:'Mận',title:'Chuyện bên đường · Miếng trầu để phần',
        text:'Mận mở gói lá trong túi, hai miếng trầu têm liền nhau. Người ở Bãi Bồi bảo hai anh em từng hóa thành cau và đá vì không chịu nói với nhau một câu cho ra lẽ. Trước đêm khế, Mận vẫn để một miếng cho người chị. Giờ cô kể mình chỉ nhớ đã hứa để phần, không nhớ từng có chị. Trầu rát đầu lưỡi. Cô bảo vị ấy đủ để biết lời hứa của mình vẫn còn, dù chưa biết phải đợi ai.',
        actions:[{id:'tie-betel',label:'Buộc gói trầu lại để khỏi ướt',to:'flood-accuse',sideDone:'betel'}]
    },
    'forge-homes':{
        chapter:'hoi-4',speaker:'Cát',title:'Lò rèn không tắt · Cầu gãy',
        text:'Nước rút khỏi nhà dân, nhưng cuốn mất cầu lò và xe chở quặng. Bà Cát đứng ở bờ bên kia, thả sợi dây xuống. Bà chỉ xin bạn đưa sang trước một thứ: cái cọc xương.',
        actions:[{id:'cross-rope',label:'Theo dây sang lò',to:'forge-bell',forgePrep:'wet-hide'}]
    },
    'forge-road':{
        chapter:'hoi-4',speaker:'Cát',title:'Lò rèn không tắt · Nhà trôi',
        text:'Đường Gò Sắt còn nguyên. Khi bạn qua cầu, Mận đang dùng than ghi tên từng nhà bị cuốn trên tấm ván cạnh lò. Bà Cát nhìn cái cọc trong tay bạn, rồi đem tấm ván lại đặt cạnh nó.',
        actions:[{id:'brace-road',label:'Kê xe chở quặng chặn cửa lò',to:'forge-bell',forgePrep:'ore-cart'}]
    },
    'forge-bell':{
        chapter:'hoi-4',speaker:'Cát',title:'Tiếng chuông không người đánh',
        text:'Cát áp đầu cọc vào khuôn chuông. Miệng khuôn và vết thứ mười ba cùng sứt ở một góc. Hạp đem ra giấy giao chuông, ký nhận ngay trước giờ hạ thủy. Cát chỉ dòng số lò: “Dấu khuôn là của tôi. Phiếu giao cho ai thì phải xem sổ ở Đình Tro.” Bên ngoài, lính gác gọi Hạp là kẻ đúc chuông giả. Chúng giật xích, thả Hầu Than vào lò để đập nốt cái khuôn.',
        actions:[{id:'fight-ash',label:'Chặn Hầu Than'},{id:'save-mold',label:'Đưa Hạp và khuôn chuông khỏi lò',to:'forge-price'}]
    },
    'forge-price':{
        chapter:'hoi-4',speaker:'Hạp',title:'Một người hoặc một chứng cứ',
        text:'Hạp chỉ tấm thẻ tre mang tên mình treo ở chấn song. Binh lính biết hiệu mặt và tên ghi trên thẻ, chứ chưa biết mặt anh. Cát có thể nấu chảy tang vật để đánh lạc hướng chúng đủ lâu cho Hạp ra bằng máng tro, nhưng cái dấu sứt cũng sẽ mất. Nếu mang khuôn nguyên vẹn ra cửa trước, Hạp sẽ nhận việc xuất lò để lính ngừng lục. “Bà đừng bảo họ bắt nhầm người,” anh nói. “Chữ ký trên phiếu đúng là của con.”',
        actions:[{id:'melt-mold',label:'Nấu chảy khuôn, đưa Hạp qua máng tro',to:'ash-witness',forgeChoice:'save-hap'},
            {id:'keep-mold',label:'Giữ khuôn, để Hạp ra nhận chữ ký',to:'ash-mold',forgeChoice:'save-mold'},
            {id:'read-iron-mark',label:'Xem dấu riêng trên búa của Cát',to:'side-hammer',side:'hammer'}]
    },
    'side-hammer':{
        chapter:'hoi-4',speaker:'Cát',title:'Chuyện bên đường · Búa khắc hai người',
        text:'Dưới cán búa, hai dấu thợ chen chung một chỗ. Dấu lớn của Cát; dấu nhỏ bà bảo là của một người học việc mà từ lâu không ai quay lại nhận. Hạp đặt bàn tay mình bên dấu nhỏ: không vừa. “Con có thể giữ nó giúp bà,” anh nói. Cát lắc đầu: “Giữ hộ thì được. Đừng khắc tên con đè lên.” Bà dùng than chép lại cả hai dấu lên vách lò.',
        actions:[{id:'copy-hammer',label:'Chừa một khoảng trống cạnh dấu búa',to:'forge-price',sideDone:'hammer'}]
    },
    'ash-witness':{
        chapter:'hoi-5',speaker:'Hạp',title:'Sổ Đình Tro · Người giao chuông',
        text:'Hạp thoát ra, mặt lấm tro. Anh đọc cho Tần Miên chép tên người đã lĩnh chuông: Dư Hoài. “Tôi chép theo thẻ tre. Người đưa thẻ không nói một câu.” Vật chứng đã chảy thành đồng lẫn xỉ; lời Hạp chỉ cho bạn biết phải tra tên nào trong sổ.',
        actions:[{id:'call-hap',label:'Đưa Hạp ra đối chất',to:'ash-testimony'}]
    },
    'ash-mold':{
        chapter:'hoi-5',speaker:'Cát',title:'Sổ Đình Tro · Khuôn chuông',
        text:'Hạp quỳ xuống ở cửa trước, hai tay chìa bản giao chuông. Cát quay mặt đi khi nghe xích đóng. Bà trao cho bạn khuôn còn nguyên dấu sứt: nó có thể đối chiếu với bản lưu ở đình, nhưng chỉ Hạp biết người nhận đã đưa thẻ gì.',
        actions:[{id:'compare-mold',label:'Đối dấu với bản lưu ở đình',to:'ash-imprint'}]
    },
    'ash-testimony':{
        chapter:'hoi-5',speaker:'Tần Miên',title:'Hai người cùng một tên',
        text:'Quan coi sổ bảo Hạp chỉ thấy cái thẻ, rồi đẩy sổ về phía bạn. Tần Miên không hỏi ai đã cầm thẻ. Cô hỏi tại sao một người tên Dư Hoài đã lĩnh chuông ở Gò Sắt và cũng ký nhận đò ở Bãi Bồi vào cùng một canh. Quan nói người ghi sổ chép nhầm. “Cả hai tờ đều có dấu ngón cái của ông,” cô đáp.',
        actions:[{id:'compare-two-receipts',label:'Đặt hai tờ biên nhận cạnh nhau',to:'ash-erasure'}]
    },
    'ash-imprint':{
        chapter:'hoi-5',speaker:'Cát',title:'Lời khai trong một vết sứt',
        text:'Quan coi sổ chỉ vào ngày lĩnh chuông, bảo hôm ấy lò của Cát đã nguội. Cát đặt cái khuôn lên bàn. Góc sứt ăn đúng vào dấu trên biên nhận, cả chỗ bọt kim loại để lại một chấm bằng hạt kê. “Vậy tờ này đóng ở đâu?” Bà không gọi tên Hạp. Bên ngoài, có tiếng người kéo xích đi qua sân.',
        actions:[{id:'match-corner',label:'Giữ bản đóng dấu trước mặt cả đình',to:'ash-erasure'}]
    },
    'ash-erasure':{
        chapter:'hoi-5',speaker:'Quan coi sổ',title:'Dòng thứ mười ba dưới ngọn đèn',
        text:'Quan chụp cây đèn định đổ lên sổ. Tần Miên kéo sổ khỏi tay ông; ánh lửa rọi ngang giấy làm hiện đường dao ở dòng thứ mười ba. Dòng tên đã bị cạo, nhưng cột bên cạnh còn hai chữ “người giữ”. Quan nói: “Mười hai người bị đem thế. Người thứ mười ba là người giữ lời thề.” Cô hỏi tại sao phải cạo tên người ấy. Ông đáp: “Vì ngày đó người ấy đã xin được quên.”',
        actions:[{id:'open-ledger',label:'Đọc sai phạm trước dân, giữ sổ ở đình',to:'oath-hearing',ledgerChoice:'public'},
            {id:'take-ledger',label:'Đưa sổ ra cửa sau trước khi lính tới',to:'oath-run',ledgerChoice:'smuggle'}]
    },
    'oath-hearing':{
        chapter:'hoi-6',speaker:'Mận',title:'Lời thề dưới lòng sông · Sân đình',
        text:'Mận đọc lớn hai chữ còn lại. Dân giữ được cuốn sổ, nhưng quan lén dúi mảnh giấy vào tay tên lính đứng gần cửa: trạm thượng nguồn đã biết các bạn sẽ tới. Trước thềm, bà Tần hỏi Tần Miên có thể đưa bà đi gặp người thứ mười ba không.',
        actions:[{id:'gather-poling-crews',label:'Nhờ Mận và các nhà chèo đò mở lối',to:'oath-crossing',oathPrep:'ferry-ropes'}]
    },
    'oath-run':{
        chapter:'hoi-6',speaker:'Tần Miên',title:'Lời thề dưới lòng sông · Cửa sau',
        text:'Bạn ôm sổ lội qua mương khi bọn lính còn vây sân trước. Tới bờ bên kia, chuông đình đổ dồn. Quan đã báo rằng bạn đánh cắp bằng chứng rồi bỏ chạy. Không ai trong đình kịp đọc dòng bị cạo; trạm thượng nguồn chưa biết bạn đi đâu.',
        actions:[{id:'take-culvert',label:'Luồn theo mương, giấu sổ dưới khoang',to:'oath-crossing',oathPrep:'low-water'}]
    },
    'oath-crossing':{
        chapter:'hoi-6',speaker:'Tần Miên',title:'Lời thề dưới lòng sông · Qua cửa đá',
        text:'Dưới trạm là một bến không có dấu chân người, chỉ có rãnh nước do vật gì quẫy đầu vào đá. Cỗ xích giữ cửa vừa tụt khỏi then. Giao Đá trồi lên giữa lạch; Tần Miên chỉ vào một tấm bia chìm, bảo bạn giữ lối đủ lâu để cô lau bùn trên mặt chữ.',
        actions:[{id:'fight-stone-drake',label:'Chặn Giao Đá'},{id:'read-oath',label:'Đọc mặt bia Tần Miên vừa lau',to:'oath-slab'}]
    },
    'oath-slab':{
        chapter:'hoi-6',speaker:'Bà Tần',title:'Một lời thề được nói hai lần',
        text:'Mặt bia không còn tên, chỉ còn lời thề: “Nếu phải chọn, cứ để tôi là người không được gọi về.” Bạn biết câu ấy kết thúc ở đâu trước khi cô lau hết bùn. Bà Tần đặt bát cơm thứ hai xuống bậc đá. Bà bảo từng nghe Dư Hoài bảo một người nhắc lại đúng câu này sau khi đã buộc đò; bà nhìn rõ mặt người ấy, nhưng giờ không thể nói người đó là ai. “Tự bước xuống đò thì có phải tự nguyện không?” bà hỏi.',
        actions:[{id:'hear-memory',label:'Đưa bà Tần ra cổng để làm chứng',to:'black-tide-witness',oathChoice:'witness'},
            {id:'take-rubbing',label:'Dập bia rồi giấu bà Tần khỏi lính',to:'black-tide-rubbing',oathChoice:'rubbing'}]
    },
    'black-tide-witness':{
        chapter:'hoi-7',speaker:'Bà Tần',title:'Triều Đen · Người dám nhớ',
        text:'Bà Tần tự bước ra trước cửa trạm. Lính không cho bà đi tiếp, nhưng cả những người đang đợi đò đều nghe bà kể chuyện dây buộc. Khi bị hỏi có nhớ tên người trên đò không, bà nói: “Không. Nhưng tôi nhớ người ra lệnh không cho cởi dây.”',
        actions:[{id:'demand-transfer',label:'Đòi đọc lệnh chuyển bà Tần',to:'black-tide-docket',tidePrep:'gate-chain'}]
    },
    'black-tide-rubbing':{
        chapter:'hoi-7',speaker:'Tần Miên',title:'Triều Đen · Một mặt giấy ướt',
        text:'Dấu chữ đã in lên giấy, nhưng nước dâng làm tấm bia chìm mất. Bà Tần theo lối mương về trước. Tần Miên không ngăn mẹ đi, chỉ đứng nhìn đến khi mất bóng. “Họ sẽ bảo mình tự khắc câu này,” cô nói, “và lần này mẹ không ở đây để cãi.”',
        actions:[{id:'trace-duplicate',label:'Mang bản dập đối chiếu dưới cầu',to:'black-tide-docket',tidePrep:'driftwood'}]
    },
    'black-tide-docket':{
        chapter:'hoi-7',speaker:'Nguyệt',title:'Danh sách những người chưa chết',
        text:'Một tờ điểm danh của trạm có sẵn tên mười hai gia đình mới, bên dưới là những ô để điền giờ nước rút. Nguyệt nhận ra dấu cùng loại trên lệnh đóng đèo. Chị lật mặt sau: tờ giấy đã được dùng làm mẫu nhiều lần. “Họ không sửa cái khế cũ. Họ định dùng nó lần nữa.” Ở chân cầu, lính bỏ chạy khi con Mặc Giao cuốn thuyền giữ lệnh vào giữa dòng.',
        actions:[{id:'fight-ink-drake',label:'Giữ cầu, chặn Mặc Giao'},{id:'read-shoal',label:'Theo Nguyệt ra bãi cọc cũ',to:'black-tide-pearls'}]
    },
    'black-tide-pearls':{
        chapter:'hoi-7',speaker:'Nguyệt',title:'Cọc thứ mười ba không giữ người chết',
        text:'Mười hai cọc thấp quay đầu về phía nước. Cọc cao nhất quay về làng. Nó không ghi người hiến mạng; nó ghi người đã nhận trách nhiệm đưa dân qua sông. Khi Nguyệt luồn dây sai qua lỗ cọc, bạn sửa nút bằng một động tác không kịp nghĩ. Phần dây nát trên cọc cũ buộc đúng cách ấy. Tần Miên nhìn tay bạn: “Dư Hoài đã từng ở đầu bên kia sợi dây này.”',
        actions:[{id:'meet-ferryman',label:'Tìm Dư Hoài ở Bến Không Đèn',to:'ferryman-vow'}]
    },
    'ferryman-vow':{
        chapter:'hoi-8',speaker:'Dư Hoài',title:'Bến Không Đèn · Người ở đầu dây',
        text:'Dư Hoài để đao ở bậc cuối rồi gọi bạn bằng một cái tên chưa ai dùng từ đầu chuyến đi. Từ trong áo, ông lấy nửa cuộn dây, cạnh nút cũng có lỗ xỏ như chiếc cọc cao. Khi nghe Nguyệt nói bạn biết nút ấy, ông mở phần cuống thẻ giữ nhà mình, nơi tên cũ chưa bị cạo. Người mất tên trên cọc đã tự đề nghị ở lại để giữ cửa nước. Người ở đầu kia đã hứa chỉ buộc đò, nhưng Dư Hoài buộc cả người cầm dây. “Ta sợ ngươi đổi ý. Ta đã chọn thay ngươi.” Ông vẫn nhớ cái nút, như bà Tần vẫn nhớ đặt bát thứ hai. Còn người đã thắt nó là ai, mãi hôm nay ông mới dám nói.',
        actions:[{id:'ask-about-brother',label:'Hỏi về người anh ông đã giết',to:'ferryman-brother'}]
    },
    'ferryman-brother':{
        chapter:'hoi-8',speaker:'Dư Hoài',title:'Người đã quay thuyền',
        text:'Người anh kết nghĩa năm ấy không bỏ chạy. Anh cắt dây và quay thuyền lại, đưa bạn qua một nhánh cạn. Từ đó dân làng vẫn gặp bạn, nhưng không gắn được bạn với cái tên trên thẻ. Đêm ở bến đầu tiên, anh mang mảnh xương của Tần Miên đi để thử trả lại tên cho cô. Dư Hoài chém anh vì sợ nước dâng và sợ chuyện buộc dây bị lộ. “Nỗi sợ đầu không làm nỗi sợ sau thành đúng,” Tần Miên nói. Dư Hoài không đáp.',
        actions:[{id:'take-testimony',label:'Đòi ông ký lời khai trước khi qua cửa nước',to:'first-gate',duChoice:'testimony'},
            {id:'put-him-on-ferry',label:'Bắt ông chèo chuyến cuối cho dân',to:'first-gate',duChoice:'ferry'}]
    },
    'first-gate':{
        chapter:'hoi-9',speaker:'Tần Miên',title:'Rồng Dưới Đất · Cửa nước đầu tiên',
        text:'Núi tách ra; cái đầu rồng dưới chân làng ngẩng lên, trên sừng còn móc mười hai sợi dây mục. Tần Miên xiết dây mới lên cột, không buộc vào người. Dòng nước vẫn có thể đổi đường nếu thắng được con triều đầu. Cô nhìn bạn: “Lần này, ai bước xuống sẽ tự bước. Ai đổi ý vẫn được quay đầu.”',
        actions:[{id:'fight-first-tide',label:'Giữ cửa nước trước Rồng Dưới Đất'},{id:'enter-gate',label:'Sang bậc đá đặt khế',to:'final-pact'}]
    },
    'final-pact':{
        chapter:'hoi-9',speaker:'Tần Miên',title:'Cái giá để được gọi tên',
        text:'Dưới chân Bia có những ổ khóa nhỏ rải thành vòng, từng ổ mang vết tay khác nhau. Cát từng bảo khóa lớn của lò được đúc sau, từ nhiều khóa nhỏ nấu lại. Khế cũ bị đổi một lần thì vẫn có thể đổi lần nữa. Trên bậc đá còn ba lối. Giữ khóa thì nước nằm yên, nhưng những tên chưa về vẫn bị giữ. Mở một lần cho những tên còn thiếu thì nước trở về lòng sông cũ, nhận luôn nhà dựng trên bãi. Tách khóa thành nhiều phần thì không cần người thứ mười ba nữa, nhưng mỗi mùa nước các làng phải cùng nhau giữ một đêm, bắt đầu bằng chính đêm nay. Không chữ nào trên khế nói tất cả sẽ được tha.',
        actions:[{id:'release-names',label:'Trả các tên còn lại, bỏ bãi cũ',to:'ending-water',ending:'release'},
            {id:'keep-gate',label:'Khóa cửa và cấm lập danh sách mới',to:'ending-seal',ending:'seal'},
            {id:'share-night',label:'Chia khóa cho các làng cùng giữ',to:'ending-watch',ending:'watch'}]
    },
    'ending-water':{
        chapter:'hoi-9',speaker:'Bà Tần',title:'Kết · Nước có chỗ về',
        text:'Trước khi trở lại lòng cũ, nước đi ngang hiên nhà bà Tần. Bà đứng trên gò gọi tên Tần Miên. Những người mất tên được nhớ lại, người đã chết vẫn không trở về. Mận đặt bát cơm lên một phiến đá còn khô; từ đó nhìn xuống, chỉ thấy đầu cây duối nhô trên mặt sông. Sáng sau, đoàn người đi tìm đất để dựng nhà.',
        actions:[{id:'read-epilogue',label:'Đọc những dòng cuối của sổ',to:'chronicle-water'}]
    },
    'ending-seal':{
        chapter:'hoi-9',speaker:'Tần Miên',title:'Kết · Một bát cơm để nguội',
        text:'Bạn giữ khóa ở cửa nước và hủy tờ danh sách mới. Người trên bờ giữ được nhà; mười hai tên trước vẫn không ai gọi về. Tần Miên ngồi ăn bên mẹ, như một người qua đường được mời cơm. Khi bà Tần hỏi cô mai có ghé không, cô nói có. Lời hứa ấy không ghi vào khế.',
        actions:[{id:'read-epilogue',label:'Đọc những dòng cuối của sổ',to:'chronicle-seal'}]
    },
    'ending-watch':{
        chapter:'hoi-9',speaker:'Mận',title:'Kết · Đêm đầu chia phiên',
        text:'Mận trao một phần khóa cho từng làng, mỗi phần phải có hai người chịu trách nhiệm. Đêm đầu có làng cử đủ người, có làng không ai tới; cả đoàn phải đứng nước lạnh đến sáng. Tên của những người mất vẫn chỉ về từng cái một, mỗi khi một phần khóa chịu được một mùa. Trên hiên, bà Tần chưa gọi được tên con, nhưng để phần cơm cháy trong chiếc bát Tần Miên đang cầm.',
        actions:[{id:'read-epilogue',label:'Đọc những dòng cuối của sổ',to:'chronicle-watch'}]
    },
    'chronicle-water':{
        chapter:'hoi-9',speaker:'Sổ truyện',title:'Hết tuyến chính · Nước có chỗ về',
        text:'Làng mới dựng bên triền đất đỏ. Cái bát bị mẻ được đặt giữa hai phiến đá, ở nơi trẻ con có thể uống nước khi lên gò.',
        actions:[]
    },
    'chronicle-seal':{
        chapter:'hoi-9',speaker:'Sổ truyện',title:'Hết tuyến chính · Một bát cơm để nguội',
        text:'Trạm có hai chìa, một chìa giao cho dân giữ. Ngày giỗ, sổ mở đúng trang cũ. Dưới cột ghi tên, vẫn là những dòng trắng.',
        actions:[]
    },
    'chronicle-watch':{
        chapter:'hoi-9',speaker:'Sổ truyện',title:'Hết tuyến chính · Đêm đầu chia phiên',
        text:'Bên bến đặt một mõ tre. Hễ nhà nào nghe một tiếng, nhà ấy đánh lại một tiếng, cho tới khi người cuối cùng biết đến lượt mình.',
        actions:[]
    }
};
for(const key of ['water','seal','watch']){
    const chronicle='chronicle-'+key;
    const recess='secret-recess-'+key;
    hongHoang[chronicle].actions.push({id:'open-hidden-page',label:'Lật trang không ghi tên',to:recess,hidden:true});
    hongHoang[recess]={
        chapter:'hoi-9',speaker:'Sổ truyện',title:'Trang giấu · Người đến sau',
        text:'Ở bìa sau có ba nét nhỏ, đặt cạnh một dấu tay chàm: đèn để lại, trầu để phần, dấu búa không khắc đè. Không có lời tiên tri hay kho báu. Chỉ có một hàng chữ: “Ngày ta không biết người trước mặt là ai, xin cứ hỏi người ấy có cần vào tránh mưa không.” Dưới hàng ấy, bạn chừa trống một dòng.',
        actions:[{id:'close-hidden-page',label:'Gấp trang lại',to:chronicle,secretDone:true}]
    };
}

const stateKit=state=>state.version===2?state.starter||null:null;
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
    const battles={
        ferry:{key:'hoi-1-wolf',flag:'wolfWon',action:'fight-wolf'},
        watch:{key:'hoi-2-bird',flag:'birdWon',action:'fight-bird',unlocks:'read-order'},
        'flood-gate':{key:'hoi-3-sluice',flag:'sluiceWon',action:'fight-sluice',unlocks:'seize-bundle'},
        'forge-bell':{key:'hoi-4-ash',flag:'ashWon',action:'fight-ash',unlocks:'save-mold',prepField:'forgePrep'},
        'oath-crossing':{key:'hoi-6-drake',flag:'drakeWon',action:'fight-stone-drake',unlocks:'read-oath',prepField:'oathPrep'},
        'black-tide-docket':{key:'hoi-7-ink',flag:'inkWon',action:'fight-ink-drake',unlocks:'read-shoal',prepField:'tidePrep'},
        'first-gate':{key:'hoi-9-first-tide',flag:'tideWon',action:'fight-first-tide',unlocks:'enter-gate',prepField:'duChoice'},
    };
    function recordWin(id,key){
        const state=load({id}),battle=battles[state.scene];
        if(battle?.key===key&&!state[battle.flag])
            save(id,{...state,[battle.flag]:true,revision:state.revision+1});
    }
    function loadProgress(user){
        const state=load(user);
        const battle=battles[state.scene];
        if(battle&&!state[battle.flag]&&encounter.hasWon(user.id,battle.key)) {
            recordWin(user.id,battle.key);
            return load(user);
        }
        return state;
    }
    function available(state){
        const battle=battles[state.scene];
        return scenesFor(state)[state.scene].actions.filter(a=>
            !(a.side&&state.sideStories?.includes(a.side))&&
            !(a.hidden&&(state.secretRead||state.sideStories?.length!==3))&&
            !(a.id==='inspect-bowl'&&state.clue)&&
            !(['fight-wolf','rescue-keeper'].includes(a.id)&&state.wolfWon)&&
            !(a.id==='read'&&!state.wolfWon)&&
            !(a.id===battle?.action&&state[battle.flag])&&
            !(a.id===battle?.unlocks&&!state[battle.flag]));
    }
    function finalDetails(state){
        switch(state.scene){
        case 'black-tide-docket':
            return state.oathChoice==='witness'
                ? ' Mận đã nghe lời bà Tần và làm chứng cho bạn trên cầu. Lính giao sợi xích gác cầu cho chị trước khi rút.'
                : ' Nguyệt đã tìm thấy bản chép riêng ghi cùng lời thề. Chị thả khúc gỗ dẫn dòng về chân cầu để giữ thuyền; bản dập không tự nói ai đã viết lời thề.';
        case 'first-gate':
            return state.duChoice==='testimony'
                ? ' Lời khai có chữ ký của Dư Hoài đã giao cho người giữ bờ. Những nhà chèo đò tin lời ấy, đem dây tới giữ cột cho bạn.'
                : ' Dư Hoài chèo chuyến cuối mà không có lính giữ mái. Ông lùa đoàn thuyền qua trước, kéo một đoạn xích để làm chậm trận nước đầu.';
        case 'chronicle-water':
        case 'chronicle-seal':
        case 'chronicle-watch':
            return '\n\n' + (state.route==='pursuit'
                ? 'Bà Tần đã nhận lại tên con từ đêm bãi đò; điều ấy không bị khế mới lấy đi. '
                : '')+(state.orderChoice==='warn'
                ? 'Mận vẫn ghi tên kẻ giao lệnh bỏ trốn vào sổ đò.'
                : 'Mạn kho lúa cũ còn vạch nước của đêm người giao lệnh bị bắt.')
              +' '+(state.sluiceChoice==='save-homes'
                ? 'Cầu Gò Sắt đã gãy và chưa có gỗ thay.'
                : 'Đường lò còn đó; những gia đình mất nhà chưa về lại xóm.')
              +' '+(state.forgeChoice==='save-hap'
                ? 'Hạp thoát, nhưng vật chứng ở Gò Sắt đã chảy thành đồng vụn.'
                : 'Khuôn còn nguyên dưới khóa của Cát. Hạp vẫn chờ người ở đình xét lại vụ án.')
              +' '+(state.oathChoice==='witness'
                ? 'Lời bà Tần được những người ở trạm nhắc lại.'
                : 'Bản dập bia còn một góc lem nước, được Tần Miên giữ lại.')
              +' '+(state.duChoice==='testimony'
                ? 'Lời khai của Dư Hoài còn trong sổ, không ai xé đi.'
                : 'Dư Hoài đã đưa dân qua chuyến cuối; ông vẫn chưa ký lời khai.');
        default: return '';
        }
    }
    function view(state){
        const s=scenesFor(state)[state.scene];
        const activeTitle=viewTitles(state).active;
        const proofText=state.scene==='flood-accuse'
            ? (state.floodProof==='courier-stake'
                ? ' Tần Miên kéo người giao lệnh ra khỏi bóng kè: hắn không chối được cái cọc là của mình.'
                : ' Mận kể chính tay mình kéo cọc từ bờ lên. Lẫm bảo cô không thể biết ai đã cắm nó.')
              +(state.evidence==='witness'
                ? ' Người giữ mõ đối chiếu từng vạch với mười hai tiếng ông đã gõ.'
                : ' Tần Miên áp phần xương còn dấu son vào đầu cọc: cả hai dùng cùng thứ nhựa son.')
            : state.scene==='forge-bell'
                ? (state.floodProof==='courier-stake'
                    ? ' Kẻ giao lệnh từng mang chiếc cọc; cái khuôn chưa chứng minh hắn đặt lệnh.'
                    : ' Chiếc cọc vớt ở bờ nay có nguồn gốc, nhưng chưa biết ai cắm nó.')
                  +(state.forgePrep==='wet-hide'
                    ? ' Cát phủ lên vai bạn tấm da ướt cần để vượt qua cửa lò.'
                    : ' Xe quặng giữ cửa hẹp lại, Hầu Than phải vòng qua dãy bễ.')
                : state.scene==='oath-crossing'
                    ? (state.ledgerChoice==='public'
                        ? ' Lính trạm đã kéo xích. Mận và các nhà chèo đò giăng dây để bạn khỏi bị hất vào đá.'
                        : ' Lính chưa thấy bạn qua mương. Bạn chặn một đầu xích khi Giao Đá còn mắc dưới lạch.')
                    : state.scene==='oath-slab'
                        ? (state.ledgerChoice==='public'
                            ? ' Ở đình, người ta giữ cuốn sổ; bạn không thể so trực tiếp nét khắc với dòng bị cạo.'
                            : ' Bạn mở sổ cạnh bia. Dòng bị cạo và lời thề để trống cùng độ dài, nhưng không có tên nào để đối chiếu.')
                        : '';
        const text=state.scene==='ending-seal'&&state.route==='pursuit'
            ? 'Bạn giữ khóa ở cửa nước và hủy tờ danh sách mới. Những cái tên chưa trở về vẫn bị giữ lại. Tần Miên ngồi ăn bên mẹ, lần này không phải như một người qua đường. Bà Tần gọi tên con trước khi mời cơm; đêm ở bãi đò đã trả lại tên ấy. Hai mẹ con vẫn để một bát trống cho những người chưa được gọi.'
            : state.scene==='ending-watch'&&state.route==='pursuit'
                ? 'Mận trao một phần khóa cho từng làng, mỗi phần phải có hai người chịu trách nhiệm. Đêm đầu có làng cử đủ người, có làng không ai tới; cả đoàn phải đứng nước lạnh đến sáng. Tên của những người mất sẽ trở lại từng cái một, mỗi khi giữ được một mùa nước. Trên hiên, bà Tần gọi con lại, đặt cho cô phần cơm cháy rồi quay sang để thêm một bát cho nhà kế bên.'
                : s.text;
        return {ok:true,chapter:s.chapter||chapter,scene:state.scene,revision:state.revision,title:s.title,speaker:s.speaker,
            ...(portraits[s.speaker]?{portrait:portraits[s.speaker]}:{}),
            ...(activeTitle?{activeTitle:activeTitle.name}:{}),
            ...(state.scene==='ferry'&&state.starter?{openingKit:starterView(starterKit(state.starter))}:{}),
            ...(state.evidence?{evidence:state.evidence}:{}),...(state.route?{route:state.route}:{}),
            ...(state.prep?{preparation:state.prep}:{}),...(state.orderChoice?{orderChoice:state.orderChoice}:{}),
            ...(state.floodProof?{floodProof:state.floodProof,floodCost:state.floodCost}:{}),
            ...(state.sluiceChoice?{sluiceChoice:state.sluiceChoice}:{}),
            ...(state.forgePrep?{forgePreparation:state.forgePrep}:{}),
            ...(state.forgeChoice?{forgeChoice:state.forgeChoice}:{}),
            ...(state.ledgerChoice?{ledgerChoice:state.ledgerChoice}:{}),
            ...(state.oathPrep?{oathPreparation:state.oathPrep}:{}),
            ...(state.oathChoice?{oathChoice:state.oathChoice}:{}),
            ...(state.tidePrep?{tidePreparation:state.tidePrep}:{}),
            ...(state.duChoice?{duChoice:state.duChoice}:{}),
            ...(state.ending?{ending:state.ending}:{}),
            ...(state.sideStories?.length?{sideStories:[...state.sideStories]}:{}),
            ...(state.secretRead?{secretRead:true}:{}),
            ...(state.scene.startsWith('chronicle-')||state.scene.startsWith('secret-recess-')?{complete:true}:{}),
            text:state.clue?text+'\n\nDưới lớp men rạn có nét khắc: “Dư Hoài, người khách bên kia bàn.”':state.scene==='ferry'&&state.wolfWon?text+(state.version===2?' U Lang đã buông mảnh xương.':' U Lang lùi vào rừng, để lộ chiếc thẻ.'):text+proofText+finalDetails(state),
            choices:available(state).map(({id,label})=>({id,label}))};
    }
    return {
        ['GET '+key+'/titles']:({user})=>viewTitles(loadProgress(user)),
        ['POST '+key+'/titles']:({user,body})=>{
            const state=loadProgress(user);
            const current=viewTitles(state);
            if(!body||!Number.isSafeInteger(body.revision)||body.revision!==current.revision)
                fail('Đạo hiệu đã đổi. Mở lại để xem.');
            const id=body.title;
            if(id!==null&&(typeof id!=='string'||!current.titles.some(t=>t.earned&&t.id===id)))
                fail('Bạn chưa đạt đạo hiệu này.');
            if(id===(current.active?.id??null))return current;
            const next={...state,activeTitle:id,titleRevision:current.revision+1};
            save(user.id,next);
            return viewTitles(next);
        },
        ['GET '+key]:({user})=>view(loadProgress(user)),
        ['POST '+key]:({user,body})=>{
            const now=loadProgress(user);
            if(!body||!Number.isSafeInteger(body.revision)||body.revision!==now.revision)fail('Cảnh đã đổi. Mở lại để đọc tiếp.');
            const action=available(now).find(a=>a.id===body.choice);
            if(!action)fail('Không thể chọn việc này lúc này.');
            const battle=battles[now.scene];
            if(action.id===battle?.action)
                return {...view(now),battle:encounter.start(user.id,battle.key,now[battle.prepField||'prep'],()=>recordWin(user.id,battle.key),battle.key==='hoi-1-wolf'?stateKit(now):null)};
            if(action.id==='rescue-keeper'&&encounter.isActive(user.id))
                fail('Hãy rút khỏi trận U Lang trước khi cứu người giữ mõ.');
            const next={...now,scene:action.to,revision:now.revision+1,
                ...(action.id==='inspect-bowl'?{clue:true}:{}),
                ...(action.starter?{starter:action.starter}:{}),
                ...(action.evidence?{evidence:action.evidence}:{}),
                ...(action.route?{route:action.route}:{}),
                ...(action.prep?{prep:action.prep}:{}),
                ...(action.orderChoice?{orderChoice:action.orderChoice}:{}),
                ...(action.floodProof?{floodProof:action.floodProof,floodCost:action.floodCost}:{}),
                ...(action.sluiceChoice?{sluiceChoice:action.sluiceChoice}:{}),
                ...(action.forgePrep?{forgePrep:action.forgePrep}:{}),
                ...(action.forgeChoice?{forgeChoice:action.forgeChoice}:{}),
                ...(action.ledgerChoice?{ledgerChoice:action.ledgerChoice}:{}),
                ...(action.oathPrep?{oathPrep:action.oathPrep}:{}),
                ...(action.oathChoice?{oathChoice:action.oathChoice}:{}),
                ...(action.tidePrep?{tidePrep:action.tidePrep}:{}),
                ...(action.duChoice?{duChoice:action.duChoice}:{}),
                ...(action.ending?{ending:action.ending}:{}),
                ...(action.sideDone?{sideStories:[...new Set([...(now.sideStories||[]),action.sideDone])]}:{}),
                ...(action.secretDone?{secretRead:true}:{})};
            save(user.id,next);
            return view(next);
        },
    };
}
module.exports={storyRoutes};
