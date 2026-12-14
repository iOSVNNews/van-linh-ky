# Vạn Linh Ký

Kho **bản thử trên iPhone**. Nhánh `main` là bản thử mới nhất, không phải bản phát hành chính thức. Mã trên nhánh và IPA tải được là hai việc khác nhau: IPA chỉ xuất hiện sau khi GitHub dựng thành công.

## Tải bản thử

1. Mở [GitHub Actions → Vạn Linh Ký QA IPA](https://github.com/iOSVNNews/van-linh-ky/actions/workflows/vlk-qa-ipa.yml) và đăng nhập GitHub nếu được hỏi.
2. Chọn lượt dựng **thành công** trên `main` hoặc `qa/ios`. Ở cuối trang, tải `VanLinhKy-QA-IPA-…` trong mục **Artifacts** rồi giải nén.
3. Ký `VanLinhKy-QA-unsigned.ipa` bằng chứng chỉ cá nhân của riêng bạn và cài lên iPhone. Sao lưu dữ liệu chơi trước nếu đang dùng bản thử khác.

Nếu không có Artifacts thì lượt đó chưa tạo IPA. [Lượt dựng QA từ Unity trên PC](https://github.com/iOSVNNews/van-linh-ky/actions/runs/49282767012) dùng project Xcode xuất từ đúng mã nguồn. Lượt này có thể dùng tên artifact `TuTienGioi-unsigned-ipa`. Nhánh thử lưu IPA trong **Actions**, không tự đăng Releases.

## Thử gì trong đợt này?

- **Tạo nhân vật:** `Gương mặt`, `Tóc` và `Trang phục` là các mục riêng. Đổi áo không đổi màu da, mắt hoặc tóc. Đã thử tạo mới, chỉnh sửa, lưu và vào lại bản đồ trong Unity. Hình nhân vật trong trận ngoại tuyến chưa đồng bộ theo trang phục.
- **Vào trận từ bản đồ:** Ở Vân Châu, chạm quái rồi chọn khiêu chiến. Đã thử nhân vật đi tới quái, vào trận, đánh vỡ vật cản, nhặt đan và trở lại bản đồ. Cảnh thác có lớp nước chuyển động riêng, nhân vật có bóng dưới chân.
- **Nhạc:** Phàm Giới giữ bản mềm đã duyệt. Tiên Giới dùng *Mặc Triều*, nhẹ và trầm hơn. Hiệu ứng kỹ năng không đổi. Đã kiểm tra vòng lặp và nhập âm thanh trong Unity.
- **Dữ liệu tải lần đầu:** Cần Internet để tải bộ 35 ảnh bản đồ và chiến trường (khoảng 148 MB) từ kho QA trên AWS trước khi vào chơi. Đã kiểm tra mã SHA-256 của từng file và tải tiếp khi gián đoạn. Chơi ngoại tuyến không cần đăng nhập game, nhưng vẫn cần tải đủ bộ ảnh lần đầu.

Các kết quả trên đến từ Unity và kiểm tra tải qua HTTPS. **Chưa xác nhận toàn bộ trên iPhone hoặc trong trận PvP thật.** Kho AWS chỉ chứa ảnh QA và danh sách tải, tách khỏi máy chủ và dữ liệu người chơi.

## Ảnh giao diện hiện tại

Ảnh preview **chụp trong Unity trên PC** từ mã bản thử hiện tại, không phải ảnh chụp trên iPhone.

![Màn hình đăng nhập Vạn Linh Ký](docs/qa/preview-login.png)

![Tạo nhân vật với mục Trang phục riêng](docs/qa/preview-creator-outfit.png)

![Tùy chỉnh đôi mắt trong mục Gương mặt](docs/qa/preview-creator-eyes.png)



## Báo lỗi

Gửi thiết bị, phiên bản iOS, link lượt Actions và các bước để gặp lại lỗi. Với lỗi hình ảnh hay âm thanh, ảnh chụp hoặc đoạn quay ngắn sẽ giúp kiểm tra nhanh hơn. Không gửi mật khẩu, mã xác minh hoặc khóa ký.
