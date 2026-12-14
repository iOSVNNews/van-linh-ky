'use strict';

const hasChronicle = state => state.scene.startsWith('chronicle-') || state.scene.startsWith('secret-recess-');
const titleDefs = [
    ['giu-deo','Người Giữ Đèo','Đánh lui Xích Vũ Điểu.',s=>s.birdWon===true],
    ['qua-ben','Người Dắt Đò','Đưa chuyến đò cuối Bãi Bồi qua sông.',s=>s.floodCost==='courier-escaped'],
    ['lan-dau','Người Lần Dấu','Chặn người giao lệnh tại Bãi Bồi.',s=>s.floodProof==='courier-stake'],
    ['goi-ten','Người Gọi Tên','Hoàn tất hậu truyện Nước có chỗ về.',s=>hasChronicle(s)&&s.ending==='release'],
    ['giu-khoa','Người Giữ Khóa','Hoàn tất hậu truyện Một bát cơm để nguội.',s=>hasChronicle(s)&&s.ending==='seal'],
    ['chia-phien','Người Chia Phiên','Hoàn tất hậu truyện Đêm đầu chia phiên.',s=>hasChronicle(s)&&s.ending==='watch'],
    ['giu-den','Người Để Đèn','Tìm đủ ba chuyện bên đường và đọc trang giấu.',s=>hasChronicle(s)&&s.secretRead===true&&s.sideStories?.length===3],
];

function viewTitles(state) {
    const titles=titleDefs.map(([id,name,requirement,earned])=>({id,name,requirement,
        earned:state.version===2&&Boolean(earned(state))}));
    const active=titles.find(t=>t.earned&&t.id===state.activeTitle)||null;
    return {ok:true,revision:state.titleRevision||0,active,titles};
}
module.exports={viewTitles};
