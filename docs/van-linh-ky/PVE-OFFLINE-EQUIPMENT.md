# Túi đồ và trang bị ngoại tuyến

Hai tab **Túi đồ** và **Đang mặc** mở từ Tiện ích → Hành trang; danh sách cuộn
không cắt sau bảy món. Trang bị có bảy loại ô từ dữ liệu hiện có: vũ khí, áo
giáp, phụ kiện, nhẫn trữ đồ, vòng, lô đỉnh và phi kiếm. Phải có món trong túi
và đủ cảnh giới mới mặc được. Khi đổi hoặc tháo, số lượng không thay đổi:
món đang mặc vẫn nằm trong tổng số đồ sở hữu, mỗi ô chỉ giữ một tham chiếu.
Nhặt đồ sau trận vẫn cộng vào cùng túi. Không đổi danh mục online, không gọi
API khi mở hoặc dùng túi ngoại tuyến.

Save v1 giữ nguyên tên và trường cũ, thêm danh sách ô đang mặc; save chưa có
danh sách này bắt đầu với các ô trống. Khi mở lại, chỉ giữ tham chiếu đúng ô,
đủ cảnh giới và còn sở hữu. Nếu thiếu danh mục trong bản cài, không xóa danh
sách đã lưu. Mặc hoặc tháo có hiệu lực với công, thủ và khí huyết; khoá trần
chỉ số theo cảnh giới để tránh đưa số liệu gốc rất lớn vào PvE ngoại tuyến.
Đổi đồ không hồi đầy máu.

Trong Unity: **iOSVN → QA → Check offline equipment save** dùng dữ liệu thử
trong bộ nhớ, không sửa PlayerPrefs. Trên iPhone thử nhặt đồ, mở danh sách
hơn bảy món, mặc hai vũ khí liên tiếp, thoát hẳn app, mở lại và tháo vũ khí.
Kiểm số lượng hai món không đổi trong cả vòng; kiểm thêm món chưa đủ cảnh
giới và đồ đã mặc khi đang mất mạng. Không dùng hồ sơ chơi thật để chạy phép thử.
