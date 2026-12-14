# Vùng khám phá và bãi săn Vạn Linh Ký

Bản đồ hành tẩu hiện có **19 châu**: 8 Phàm Giới, 11 Tiên Giới. Dữ liệu Unity có 65 làng/thành, 65 bãi săn, 65 điểm vào cổ động, 19 cổng và 323 mốc địa hình. Đây là kiểm kê điểm trên bản đồ, không phải số bí cảnh hay boss mới đã chơi thử. Giữ nguyên tọa độ, điều kiện qua châu, dữ liệu lưu và luật đi lại.

Mỗi châu có một mã tranh bãi săn PvE riêng; một châu có nhiều bãi săn có thể chia sẻ nền ở đợt đầu. Cổ động, boss và lôi đài giữ luồng chọn cảnh riêng. Tranh là lớp hình nền, không tạo hàng rào hay sửa địa hình chiến đấu. Thiếu tranh riêng thì dùng nền theo nhóm, không chặn vào trận.

| Châu hiện tại | Tranh bãi săn gốc (đã có hoặc dự kiến) |
|---|---|
| Thanh Châu | Rừng Tịch Lâm, am gạch giữa đồi tùng · đã có |
| U Châu | Bãi bồi mờ sương, bến đò thấp bên bờ lau · đã có |
| Vân Châu | Ruộng bậc thang Vân Sơn lúc bình minh · đã có |
| Hải Châu | Bến gỗ ven núi đá vôi · đã có |
| Lôi Châu | Bãi đất đỏ sau giông, cỏ rạp và chớp xa · đã có |
| Viêm Châu | Gò Sắt, lò than và nền đá bazan đen · đã có |
| Cương Châu | Đèo đá son Xích Vân · đã có |
| Man Châu | Bãi rừng ẩm, dương xỉ và rễ nổi hai bên · đã có |
| Cửu Thiên Tiên Giới | Đài đá Thiên Vân trên biển mây · đã có |
| Thiên Ngoại Tiên Vực | Đầm trời đêm phản chiếu sao · đã có |
| Thánh Linh Đại Lục | Bờ sen cổ, sân màu đất nung · đã có |
| Đạo Nguyên Thiên | Bãi trúc thưa bên thềm đá mài · đã có |
| Chí Tôn Thần Giới | Thềm núi xám, cột chạm rồng Việt ở rìa · đã có |
| Hỗn Độn Cổ Giới | Lòng chảo bụi tím, đá xếp nghiêng ở xa · đã có |
| Bản Nguyên Hải | Bãi vỏ sò sáng và vệt thủy triều phía xa · đã có |
| Vạn Đạo Thần Vực | Ngã ba đường đá, chuông gió bằng đồng · đã có |
| Thời Không Trường Hà | Bờ sông cổ, những phiến đá vạch bóng nắng · đã có |
| Siêu Thoát Thiên | Rặng thông trên cao, vách đá trắng lạnh · đã có |
| Sáng Thế Thần Quốc | Bình nguyên đỏ nhạt, tường đất và mái ngói nhìn từ xa · đã có |

Ưu tiên tạo độ khác nhau bằng địa hình kể chuyện, đường chân trời, vật liệu và màu, không chỉ đổi tông. Khi thêm nền Unity, đặt ảnh gốc và metadata ở `Assets/Resources/BattleMaps/VLK-PvE-map-NN.png`. Ba nền gốc đầu tiên giữ đường dẫn đã dùng trước đó. Cơ chế tải gói tranh ngoài IPA chưa triển khai; đợt đầu chỉ đưa tranh đang dùng vào nhánh làm việc.

U Châu dùng tranh bến lau trong trận Giao Đá. Viêm Châu dùng tranh lò Gò Sắt trong trận Hầu Than. Hai ảnh 1672 × 941 dùng đúng mã vùng PvE đã có; không đổi bản đồ hành tẩu, va chạm hay tải PvP. Chưa kiểm khi chạy Unity trên iPhone.

Lôi Châu và Man Châu hoàn tất nhóm 8 châu Phàm Giới có tranh bãi săn riêng. Tổng cộng 15/19 châu có tranh bãi săn riêng. Các châu còn lại vẫn dùng nền theo nhóm.

## Gói tranh tải riêng (thử trên máy phát triển)

`node scripts/vlk-pve-pack.js /duong/dan/staging` tách 19 tranh thành các tệp
PNG mang tên theo SHA-256, kèm `manifest.json` ánh xạ từ mã trận về đúng ảnh.
Có thể chạy không kèm đường dẫn để chỉ xem danh mục và tổng dung lượng.
Dùng `scripts/sign-vlk-manifest.js` để ký danh mục bằng khóa bên ngoài repo;
kiểm thử chỉ dùng khóa dùng một lần trong bộ nhớ, không cần tài khoản AWS.

Đợt này chỉ chuẩn bị và thử tải qua HTTP cục bộ. Unity vẫn dùng ảnh đóng sẵn,
nên mất mạng không làm thay đổi cách chọn nền. Chỉ bỏ ảnh khỏi bản iOS sau khi
đã kiểm tải bằng HTTPS, xác thực chữ ký/hash, bộ nhớ đệm và nền dự phòng trên
iPhone. Con số trong danh mục là dung lượng PNG tải xuống, không phải dung
lượng đã giảm được của IPA.

## Cách dùng trong chế độ ngoại tuyến

Trận bãi săn lấy tranh theo châu của điểm săn. Khi gặp quái đi lại trên bản đồ
lớn, vị trí của quái được ưu tiên hơn thành trấn cuối cùng người chơi ghé.
Cổ động dùng nền hang riêng. Nếu không nhận ra mã châu hoặc không có tranh,
game vẫn tạo nền pixel cũ. Khi rời trận, chỉ nền pixel tạo tại chỗ bị hủy,
không hủy ảnh nhập sẵn dùng ở trận sau. Không thay đổi API hay luật đánh online.
