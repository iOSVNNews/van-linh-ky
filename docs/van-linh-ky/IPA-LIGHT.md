# Gói IPA nhẹ, giữ chất lượng hình

Nhánh Unity vẫn nhúng ảnh trong Resources. Đo trên tệp nguồn: hai tranh địa hình lớn là 70.234.998 byte. Đây là kích cỡ tệp đầu vào, không phải số byte chắc chắn giảm được trong IPA. Chưa bỏ tài nguyên nhúng, chưa có IPA mới để so kích thước.

- `node scripts/vlk-asset-pack.js` in danh mục ảnh đầy đủ; `node scripts/vlk-asset-pack.js /thumuc/stage` chuẩn bị hai PNG nguyên gốc, đặt tên theo SHA-256, và manifest. Không tạo AWS hoặc tải tệp lên AWS. Không đóng lại ảnh hay thay pixel.
- Giữ code, UI, sprite thiết yếu, dữ liệu va chạm và bản đồ dự phòng để vẫn mở game khi mạng yếu. Phiên bản Unity sau sẽ lấy tranh HD, nhạc và phim theo vùng cần, kiểm tra kích thước và SHA-256, rồi lưu đệm có hạn mức. Khi tải hỏng, dùng bản đồ dự phòng có sẵn thay vì kẹt màn hình.
- Chỉ loại tệp khỏi Resources sau khi bản Unity thực tế đã thử tải thành công, phát hiện file lỗi, khởi động offline và sử dụng bản đồ dự phòng. Đo hai IPA cùng preset Xcode, cùng phiên bản và cùng loại ký; không so dung lượng cây repo với IPA.
- Tiến độ chính lưu ở server. Ghép mã phiên bản nội dung với backend, không cho app tự tính phần thưởng hay tải mã thực thi từ danh mục.
