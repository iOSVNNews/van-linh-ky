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
