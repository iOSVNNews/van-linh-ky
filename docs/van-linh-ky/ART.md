# Đồng bộ mỹ thuật Vạn Linh Ký

Bước đầu thay tranh nền giao đấu bầy quái ở rừng Phàm Giới bằng tranh Tịch Lâm gốc: rừng tùng, núi đá vôi, am đá lợp ngói và khoảng đất đủ thoáng để nhìn kỹ năng. Điểm chạm, camera, đi lại, chiều rộng vùng giao đấu và sprite quái do gameplay hiện tại quản lý; không thay dữ liệu địa hình thế giới. Giữ nguyên đường dẫn asset và Unity GUID. Luồng này mới áp dụng cho nền rừng PvE đã chọn, không áp dụng cho tất cả bản đồ hoặc chế độ offline riêng.

Nút tiện ích dùng nền sơn mờ xanh chàm, viền đồng và chữ sáng lớn hơn. Nút tấn công màu son, né màu ngọc; vẫn giữ icon, hành vi chạm, vị trí, thời gian hồi và màu cảnh báo của quái. Không dùng viền phẩm cấp để thay thế tên món hoặc biểu tượng.

## Mẫu cho đợt vẽ sau
- **U Lang:** thân gầy chân dài, mõm xám, một dải vằn như vỏ tùng dọc lưng. Phải đọc được dáng hạ vai trước khi vồ dù tắt hiệu ứng. Chạy cùng bộ animation cho hình đứng, chuẩn bị, vồ, trúng đòn và ngã.
- **Xích Vũ Điểu:** đuôi hai nhánh và viền lông son; cánh đủ lớn để thể hiện hướng gió trước khi lao, không dùng chung dáng sói.
- **Huyền Giáp:** mai đen như gốm nung, vết nứt xanh mờ. Khi mở mai, thay silhouette chứ không chỉ đổi độ sáng.
- **Trang bị:** một hình chính rõ từ xa; Kiếm Gỗ Sét có chuôi quấn vải chàm; Xích Vũ Kiếm có mũi son; Huyền Ngọc Ấn có dấu khắc cháy cạnh. Viền chỉ gợi phẩm cấp, tooltip phải đọc được cả khi không phân biệt màu.
- **Vật phẩm:** giữ nền và hướng đổ bóng chung, dùng hình chai, túi và viên ấn dễ phân biệt; không dùng icon kiểu thẻ cùng một nền sáng.

Tranh nền mới do dot (OpenAI) dựng cho iOSVN. Nguồn tranh khác và ảnh có sẵn ở bản cũ chưa thay đổi. Chưa qua kiểm tra Unity hay iPhone thật; cần kiểm tra độ rõ của nhân vật nhỏ, đòn đỏ trên nền đất, nút bấm và tốc độ trên thiết bị trước phát hành.

## Khung và độ rộng bản chơi thử
[Quỷ Cốc Bát Hoang chính thức](https://store.steampowered.com/app/1468810/_Tale_of_Immortal/?l=english) làm mốc chất tranh và cách đặt nhân vật trong cảnh ngang. Nguồn này là trò chơi đơn, không cung cấp kích thước PvP chính thức để đối chiếu. Cảnh Lôi đài mới là sân lát sen đối xứng; nền PvE Tịch Lâm lệch cảnh quan với am đá bên trái. Ảnh dùng crop theo tỷ lệ màn hình và không kéo dãn.

Hai sân chiến đấu thử có khung logic **1,35 lần chiều ngang và 1,18 lần chiều cao vùng nhìn**. Camera đi theo trong giới hạn cảnh, HUD không dời. Đây là tham số của Vạn Linh Ký, không phải số đo của game tham chiếu. Tầm đánh, giá vật phẩm và xử lý kết quả trên máy chủ không được thay từ bản chỉnh khung này. PvP vẫn theo triển khai cũ: vị trí đối thủ trong cảnh chưa được đồng bộ trực tiếp giữa hai máy. Chưa kiểm tra thời gian chạy ngang, điểm sinh hai phía, rìa map, né đòn hoặc độ mượt trên iPhone.

Bản đồ hành tẩu giữ 19 châu 256 × 160 ô/châu, không sửa dữ liệu va chạm. Bảng thực đo có thể tạo lại bằng `node scripts/vlk-map-audit.js`.

## Nền theo khu vực
Trên máy chủ thử có bật catalog Vạn Linh Ký, 19 châu được xếp thành 5 nhóm cảnh cho bãi săn PvE và lôi đài PvP: Tịch Lâm, Hải Châu, Vân Sơn, Xích Vân và Thiên Vân. Server khóa lựa chọn cho hết trận; hai đấu thủ nhận cùng một map dù ai hỏi trạng thái trước. Boss/cổ động tiếp tục chọn theo chế độ của chúng, không bị cuốn vào chọn sân theo châu. Tranh mới riêng Hải Châu có bến gỗ ven núi đá vôi. Vân Sơn dùng hai tranh mới riêng: bãi săn bên ruộng bậc thang lúc bình minh và sân đấu lát đá chạm sen trên núi lúc chạng vạng. Xích Vân và Thiên Vân vẫn tận dụng tranh có sẵn; đây là 10 biến thể theo chế độ, không phải 10 ảnh vẽ mới hay 10 lưới va chạm khác nhau.
