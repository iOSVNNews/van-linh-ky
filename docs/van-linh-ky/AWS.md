# Vạn Linh Ký dùng lại máy chủ IPA hiện tại
Giữ code Node của repo Unity và hạ tầng hiện có. Không chạy lại script SSH, không đổi cấu hình proxy đang dùng và không thay thư mục save đang chạy để thử dữ liệu Vạn Linh Ký. Mẫu triển khai cũ chỉ ra dịch vụ `iosvn-ipa`, cổng nội bộ 8788 và URL reverse proxy `/ipa/api`. Trạng thái instance cần được xác nhận trong AWS hoặc log vận hành; URL công khai một mình không đủ để xác định instance còn sống.

## Thử trên máy hoặc instance thử riêng
Lệnh thử mặc định chỉ mở trên loopback và tạo bản lưu tạm riêng:
```sh
npm ci
npm run preview:vlk
```
API: `http://127.0.0.1:8791/api`; có thể đổi cổng bằng `VLK_PREVIEW_PORT`.
Đăng ký tài khoản thử (không dùng thông tin thật). Khi dừng bằng Ctrl+C
tiến độ của lần chạy bị xóa. Không đọc đường dẫn save hoặc cấu hình OAuth
của dịch vụ thật. Để kiểm tra trong container:
```sh
docker compose -f compose.vlk-preview.yml up --build
```
Dockerfile đóng gói catalog mẫu nhưng **không bật** cho image chạy bình
thường. Chỉ cấu hình thử nêu trên bật catalog và dùng vùng lưu tạm.
Có thể kiểm tra các endpoint `/health` và
`/api/v1/van-linh-ky/catalog` mà không đăng nhập.

## Trước khi đưa vào dịch vụ thật
- Kiểm tra health từ proxy và trực tiếp trong mạng AWS. Xác nhận sao lưu cả hai tệp `ipa_game_data.json` và `ipa_auth_data.json` và thử phục hồi trên một môi trường riêng.
- Giữ URL và bản lưu của bản cũ. Trước tiên chạy Vạn Linh Ký trên một tiến trình thử và thư mục dữ liệu riêng; chỉ chia sẻ tài khoản qua cơ chế xác thực đã kiểm thử, không trỏ thẳng hai tiến trình cùng ghi một bộ JSON.
- Sau khi Unity dùng API dữ liệu mới và đã kiểm thử thiết bị, mới đổi traffic theo lộ trình thử kín. Apple Sign-In chưa có trong máy chủ cũ; router có Google và Facebook để liên kết, không đồng nghĩa các cung cấp này đã được xác nhận trong môi trường thật.

Sổ truyện trên nhánh Unity thử nghiệm nằm trong **Tiện ích → Sổ truyện**. Khi máy chủ thử bật catalog, API `/api/v1/van-linh-ky/story` trả cảnh và lựa chọn của đúng nhân vật đã đăng nhập; mỗi thao tác mang phiên bản cảnh để tránh bấm lặp. Tiến độ nằm trong tệp `vlk_story_data.json` riêng, không sửa tệp bản lưu cũ hay cấp vật phẩm. Hồi I và II có trận U Lang và Xích Vũ Điểu; chưa kiểm thử giao diện trên iPhone. Bản Unity kết nối từ iPhone thật cần máy chủ thử riêng có HTTPS và đặt URL tương ứng lúc build; đừng trỏ bản thử vào máy chủ đang phục vụ người chơi.
