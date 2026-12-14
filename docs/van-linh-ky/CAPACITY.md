# Sức tải và kênh theo bản đồ

## Hiện trạng thực tế
- 19 châu: 8 Phàm Giới, 11 Tiên Giới, 256 × 160 ô từng châu. Kích cỡ vùng ghép là 768 × 480 và 1024 × 480 ô. Có 65 thành, 65 mã cổ động và 26 biến thể hình nền chiến đấu. Những con số này không phải số server hoặc số kênh.
- PvP cũ là 1v1, tức 2 người/trận; bot tập luyện chỉ thay một người. Tông môn và Sát Phạt chưa có trận đông người trong bản đang xét. Xếp hạng có danh mục map, chưa có tuyến chọn bản đồ riêng lúc tạo trận.
- Săn quái/cổ động/boss thế giới hỗ trợ tối đa 5 người trong một tổ. Mỗi mã boss hoặc cổ động cũ khóa cho một tổ tại một thời điểm.
- Ngoại cảnh/thành chưa đồng bộ avatar người chơi liên tục với nhau. Không có số trần CCU đã xác minh trên AWS; giới hạn tốc độ request không phải giới hạn người/map.

## Mốc load test cục bộ
Thử loopback bằng dữ liệu tạo riêng. Mỗi mức chạy khoảng 4,3 giây, phối hợp người đánh PvE, người lấy trạng thái PvP và người di chuyển/đọc quái trên thế giới. Có kiểm tra đòn đánh PvE trả thành công thật. Không đo RTT đường mạng AWS, FPS iPhone hay tải PvP trong khi hai người đánh dồn kỹ năng.

| Tổng người mô phỏng | Đòn PvE thành công | p95 đòn PvE |
|---:|---:|---:|
| 16 | 17 | 60,8 ms |
| 32 | 33 | 104,6 ms |
| 64 | 65 | 131,9 ms |
| 128 | 139 | 675,3 ms |

Chọn **32 đồng thời toàn máy chủ staging** làm mốc thử đầu, không coi là trần AWS. Sau 15–30 phút thử có bản lưu đủ lớn, muốn lên 48 hoặc 64 phải kiểm tra lại. Mục tiêu p95 xử lý đòn phía server dưới 150 ms, RTT từ bên ngoài dưới 200 ms, p95 thời gian khung hình iPhone không vượt 33 ms khi nhắm 30 FPS. Ưu tiên giảm tính lại bảng xếp hạng trong stats, nén đồng bộ và ghi JSON nguyên khối trước khi tăng.

## Quy tắc chia kênh
Đề xuất thử 12 người/kênh ngoại cảnh, 16 người/kênh thành sau khi avatar thật đã đồng bộ. Phòng PvE giữ tối đa 5, PvP giữ đúng 2. Tất cả cùng chia sẻ quota toàn máy chủ; không nhân 12 với 19 để ra sức chứa. Kênh 2 chỉ tăng chỗ hiển thị/đi lại, không tăng CPU nếu vẫn cùng một tiến trình.

Bộ cấp chỗ thử của repo giữ cả tổ hoặc không giữ ai, không chuyển người đang chơi, gợi ý kênh khác khi kênh đã chọn đầy và thu hồi chỗ theo nhịp kết nối. Mới chạy cục bộ trong một tiến trình. Để nhiều server dùng chung, phải đưa thao tác giữ chỗ vào kho dữ liệu chung có tính nguyên tử, lấy thành viên tổ từ phiên xác thực và nối điểm vào/ra vùng của Unity. Chưa bật chuyển kênh trên server thật.
