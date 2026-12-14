# Vạn Linh Ký dùng lại máy chủ IPA hiện tại
Giữ code Node của repo Unity và hạ tầng hiện có. Không chạy lại script SSH, không đổi cấu hình proxy đang dùng và không thay thư mục save đang chạy để thử dữ liệu Vạn Linh Ký. Mẫu triển khai cũ chỉ ra dịch vụ `iosvn-ipa`, cổng nội bộ 8788 và URL reverse proxy `/ipa/api`. Trạng thái instance cần được xác nhận trong AWS hoặc log vận hành; URL công khai một mình không đủ để xác định instance còn sống.

## Thử trên máy hoặc instance thử riêng
`npm ci && npm test` kiểm tra cả API máy chủ cũ và cập nhật dữ liệu. Để chạy thử, dùng thư mục hoàn toàn mới và khác port; không dùng file môi trường của dịch vụ hiện tại:
```sh
staging="$(mktemp -d)"
IPA_PORT=8791 IPA_HOST=127.0.0.1 IPA_DATA_DIR="$staging" \
IPA_VLK_CATALOG_FILE="$PWD/docs/van-linh-ky/catalog.vi.json" node ipa_server.js
```
Trong terminal khác, gọi `http://127.0.0.1:8791/api/v1/van-linh-ky/catalog`. Đây là dữ liệu tham chiếu, chưa thay luật của Unity. Đường dẫn không mở khi biến môi trường không được đặt. Chỉ dùng tệp JSON công khai được duyệt, thay tệp nguyên tử bằng rename, không ghi đè dở dang. Thay JSON tương thích đổi mã phiên bản ngay, không phải dựng lại IPA hay khởi động lại API. Khi cần quay lại thì thay bằng bản JSON trước đó.

## Trước khi đưa vào dịch vụ thật
- Kiểm tra health từ proxy và trực tiếp trong mạng AWS. Xác nhận sao lưu cả hai tệp `ipa_game_data.json` và `ipa_auth_data.json` và thử phục hồi trên một môi trường riêng.
- Giữ URL và bản lưu của bản cũ. Trước tiên chạy Vạn Linh Ký trên một tiến trình thử và thư mục dữ liệu riêng; chỉ chia sẻ tài khoản qua cơ chế xác thực đã kiểm thử, không trỏ thẳng hai tiến trình cùng ghi một bộ JSON.
- Sau khi Unity dùng API dữ liệu mới và đã kiểm thử thiết bị, mới đổi traffic theo lộ trình thử kín. Apple Sign-In chưa có trong máy chủ cũ; router có Google và Facebook để liên kết, không đồng nghĩa các cung cấp này đã được xác nhận trong môi trường thật.

Sổ truyện trên nhánh Unity thử nghiệm nằm trong **Tiện ích → Sổ truyện**. Khi máy chủ thử bật catalog, API `/api/v1/van-linh-ky/story` trả cảnh và lựa chọn của đúng nhân vật đã đăng nhập; mỗi thao tác mang phiên bản cảnh để tránh bấm lặp. Tiến độ nằm trong tệp `vlk_story_data.json` riêng, không sửa tệp bản lưu cũ hay cấp vật phẩm. Hiện có đoạn thoại mở đầu và hai hướng chọn thẻ; chưa nối trận U Lang vào chuỗi nhiệm vụ và chưa kiểm thử giao diện trên iPhone.
