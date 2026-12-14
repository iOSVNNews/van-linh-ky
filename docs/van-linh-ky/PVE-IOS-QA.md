# Kiểm thử cảnh PvE ngoại tuyến trên iPhone

## Trước khi cài

- Build một IPA kiểm thử từ đúng bản sửa nền PvE, không lấy IPA phát hành cũ.
  Ghi mã commit, thiết bị và phiên bản iOS vào kết quả. Không cần cập nhật server.
- Kiểm ngay trong Unity Editor bằng menu **iOSVN → QA → Check offline PvE paintings**.
  Có thể gọi cùng phép kiểm trong batch mode bằng
  `-executeMethod IOSVN.TuTien.Editor.VlkOfflineArtSmoke.Run`. Thành công in
  `VLK_OFFLINE_ART_SMOKE_PASS`. Bước này kiểm tra đường nạp ảnh của client, không
  thay thế thử trên iPhone.

## Bốn ca trên thiết bị

| Ca | Thao tác | Kết quả cần thấy |
|---|---|---|
| Vào lại | Mở ngoại tuyến, đánh ở Thanh Châu, rút lui và mở lại trận ở cùng bãi ba lần. | Nền không biến mất, không lóe đen; nhân vật và nút đánh vẫn nhận thao tác. |
| Sang châu | Đến U Châu, đánh tại bến lau, rồi sang một bãi ở Lôi Châu hoặc Vân Châu. Dùng nhân vật kiểm thử đã mở khu vực nếu cần. | Nhìn thấy bến lau ở U Châu, bãi đất đỏ sau giông ở Lôi Châu hoặc ruộng bậc thang ở Vân Châu. Không giữ nhầm ảnh từ trận trước. |
| Cổ động | Vào một cổ động ngoại tuyến, rút lui rồi trở lại bãi ngoài trời. | Trong hang và ngoài bãi có hai nền khác nhau; thoát hang không làm mất cảnh ngoài trời. |
| Không mạng | Đóng app, bật chế độ máy bay, tắt Wi-Fi nếu vẫn bật, rồi mở lại và vào một trận ngoại tuyến. | Nền có sẵn trong app hiện mà không đợi kết nối. |

Nếu lỗi, ghi tên châu/bãi, đường vào trận và lần vào thứ mấy. Chụp hoặc ghi màn
hình từ trước thao tác đến khi nền hiện; ghi riêng việc chậm mở trận và chậm
hoạt ảnh khi đang đánh. Không ghi “đã thử trên iPhone” nếu mới chạy bộ kiểm Editor.
