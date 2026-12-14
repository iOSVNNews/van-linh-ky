# Cảnh giới và cổng ngoại tuyến

Giữ công thức XP hiện có, cổng Tiên Giới mở khi tới **Bán Tiên** (chỉ số 11).
Mô phỏng mỗi trận thắng một quái ngang cảnh giới, từ 0 XP, cần 21 trận để tới
Bán Tiên. Đây là đếm trận theo dữ liệu, không phải một lần chơi thật hay thời
gian cày. Tên cảnh giới lấy theo danh sách đầy đủ; mức 12 là Đăng Tiên, không
hiện nhầm Tiên Đế do dùng tên mức cao nhất của vùng. Phần Nhân vật hiển thị
XP ngoại tuyến đang có và mức cần đạt; nút Đột phá/Phi thăng không gọi server
khi đang chơi ngoại tuyến. Luật và nghi thức online giữ nguyên.

Cổng châu chuyển đến đúng đầu cổng phía bên kia, không dùng tọa độ phía vừa
rời. Cổng Phi Thăng đi giữa đầu cổng Man Châu và đầu cổng Tiên Giới. Sau khi
qua cổng, vị trí được lưu ngay, kể cả nếu chưa bước thêm bước nào.

## Kiểm trên IPA thử

Chuẩn bị hồ sơ thử ở ba mốc: Độ Kiếp (10), Bán Tiên (11) và mức tối đa.
Không dùng save của người chơi đang dùng bản chính. Đối chiếu:

1. Ở Độ Kiếp, nút Phi thăng nhắc đạt Bán Tiên; không bị đưa sang Tiên Giới.
2. Lên Bán Tiên, đi qua cổng và đóng app ngay. Mở lại phải đứng ở bờ Tiên Giới.
   Quay qua cổng về Man Châu và lặp lại. Đi qua một cặp cổng châu thường để
   kiểm tra điểm xuất hiện hai phía.
3. Mở save v1 có túi đồ, linh thạch và thành hợp lệ: giữ số liệu và điểm đến.
   Với bản sao thử có điểm đến vượt cảnh giới, chỉ điểm xuất hiện về nơi hợp
   lệ; không xóa đồ hay tiến độ. Nếu chuỗi save không đọc được, giữ bản
   hỏng đầu tiên riêng trước khi khởi tạo lại.
4. Ở cảnh giới tối đa, thắng trận không làm XP tràn số hay hạ cảnh giới.

Các ca tính toán và cấu trúc dữ liệu tự động không thay thế kiểm trên iPhone.
