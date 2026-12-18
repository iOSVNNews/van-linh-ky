---
name: vlk-character-art
description: Vẽ, thiết kế và nhập nhân vật 2.5D cử động được cho game Vạn Linh Ký / Tu Tiên Giới (Unity), phong cách Việt cổ. Dùng khi nói về nhân vật, NPC, trang phục, tóc, mũ hoặc rig.
---

# Nhân vật 2.5D Việt cổ cho Vạn Linh Ký (VLK)

Nhân vật VLK là **các lớp bộ phận gắn xương** (rig), không phải tranh tĩnh. Mọi nhân vật phải cử động được (đứng, đi, chạy, đánh, niệm chú, bị thương, ngã) và nhìn giống nhau ở: màn tạo nhân vật, bản đồ, thành, hồ sơ, trận đánh. Đẹp tinh xảo như Quỷ Cốc Bát Hoang (QCBH) nhưng bản sắc **Việt cổ (Âu Lạc, Lý, Trần)**.

## Quy tắc cứng

- Không dùng tranh nguyên bức làm nhân vật chơi. Ảnh trong `Resources/VLKStory` chỉ là chân dung hội thoại.
- Không sao chép tài nguyên, mô hình hay trang phục của QCBH hoặc game khác. QCBH chỉ là chuẩn chất lượng.
- Không vẽ theo ngoại hình nguyên tác của nhân vật tiểu thuyết, dù NPC mang tên đó (Tiêu Viêm, Dương Quá...). Thiết kế gốc theo dữ liệu game: phái (`mon`), hệ (`he`), giới tính, cảnh giới, nghề.
- Mọi tệp lưu trên máy người dùng nằm ở ổ **E:**; sửa đè tệp cũ, không tạo bản trùng, dọn nháp sau khi xong.
- Người dùng nhìn kém (sau đột quỵ): làm trực tiếp, chạy lệnh giúp, hướng dẫn từng bước ngắn bằng tiếng Việt.

## Hệ thống hiện có (đã đọc mã, chưa chạy Unity)

- Rig: `Assets/Resources/Characters/Modular/m.json` và `f.json` (xương, lớp, sprite). Lớp: cape, hairB, tay, plate, cuff, skirt, thigh/shin/boot, torso, belt, ears, face, mark, eyes, brows, nose, mouth, beard, hairF, hat.
- Chỉ số kiểu (khóa `LookSpec`): `to` áo (6), `ha` tóc (10), `fa` mặt (4), `ey` (8), `br` (5), `no` (4), `mo` (5), `bd` râu (5), `ma` ấn ký (6), `hat` (6). Màu: `oc` áo, `tc` viền, `pc` quần, `sc` giày, `bc` đai, `hc` tóc, `sk` da, `ec` mắt, `hac` mũ, `mc` ấn ký.
- Vẽ xám, game nhuộm màu lúc chạy. Khung mẫu A-pose: `ArtSource/ModularTemplates/` (`head_*.png` 1024², `body_*.png` 1024×2048). Tạo lại bằng `tools/character_art/make_templates.py`.
- Nhập ảnh: `python unity_project/tools/character_art/import_painted.py` (đọc tệp theo tên: `outfit_N`, `hair_N`, `hat_N`...), rồi `build_atlas.py`.
- Người chơi, thành, hồ sơ, trận đều dùng `CultivatorFigure2D` (rig). Hình trận ngoại tuyến từng được ghi là chưa khớp trang phục, cần kiểm tra khi có Unity.
- NPC: bảng `DesignedNpcLooks` trong `Assets/Scripts/Core/HeroSprites.cs`, hàm `NpcLook(id, female)`. NPC chưa có trong bảng sẽ bị quay số ngẫu nhiên. Danh sách NPC: `ipa_core/catalog.js` (`WORLD_NPCS`, `DEMON_NPCS`).

## Quy trình thêm hoặc làm lại nhân vật

1. Xác định nhóm: hệ phái người chơi, NPC thành, phản diện, cốt truyện, hay boss. Boss quái dùng bộ 4 tư thế của `tools/repaint`, không dùng rig.
2. Soạn prompt theo `docs/CHARACTER_ART_PROMPTS.md`: PROMPT CHUNG + câu CULTURAL DIRECTION của Vòng 3 + mục bộ phận tương ứng. Mỗi lần chỉ một lớp, trên đúng khung mẫu, nền `#00FF00`, ảnh xám.
3. Người dùng chạy prompt ở Antigravity hoặc ChatGPT (phiên Claude thường không có công cụ tạo ảnh). Ảnh lưu vào `ArtSource\ModularParts\male\` hoặc `female\`, đúng tên tệp.
4. Chạy `import_painted.py`, `build_atlas.py`, nhập atlas vào Unity.
5. Nâng số lượng kiểu **chỉ sau khi ảnh có đủ**: `CultivatorFigure2D.cs` (`to`, `hat`, `ma`), `AvatarComposer.Counts`, mảng tên trong `PrototypeBootstrap.Creator.cs`.
6. Đổi chỉ số NPC trong `DesignedNpcLooks` sang kiểu mới.
7. Kiểm tra trong Unity (người dùng không có Mac/Xcode, nên dùng Editor trên Windows và GitHub Actions cho bản iOS): `iOSVN/Preview/Validate character motion` và `QcbhPreview.ReviewSkinnedCharacters` cho nam/nữ, từng kiểu áo, các trạng thái idle, walk, attack, cast, hurt, down.

## Quy tắc độ sáng của ảnh xám (0 đen, 100 trắng)

Vải chính 45–75, nếp gấp tối nhất 35; viền, lót cổ, gấu, đai 85–95 chỉ ở dải hẹp; quần và giày 15–35; da 90–100 vùng sáng, 65–80 vùng bóng; tóc 35–80; nét mực 5–20; thêu chỉ dùng tông 55–70.

## Từ vựng Việt cổ

Áo giao lĩnh, áo tứ thân, áo ngũ thân, áo cánh, yếm, váy đụp, khăn mỏ quạ, nón quai thao, khăn xếp, mũ lông chim Đông Sơn, mão Lý, mũ trụ Trần, xà cạp, hoa văn sao mặt trời và chim Lạc trên trống đồng, xăm thuồng luồng. Vải dệt tay: gai, tơ, bông nhuộm chàm hoặc nâu. Tránh long bào và mái chùa kiểu Trung Hoa, tránh kimono.

Bảng màu nhuộm: nâu non `#7a5230`, chàm `#2a3f66` / `#4f6f98`, đỏ son `#a8321e`, vàng nghệ `#d8a52a`, ngà `#ece4d0`, đồng thau `#b8894a`, xanh rêu `#5a6a3a`.

## Tám hệ phái và trang phục gợi ý

Kiếm tu: áo giao lĩnh ngang bắp chân, bao cổ tay da. Pháp tu: ngũ thân tay thụng, họa tiết sao trống đồng. Thể tu: áo cánh hở ngực, đai vải, yên vai da. Quyền tu: áo cánh bó, quấn tay. Đan sư: tứ thân (nữ), áo dài giản dị (nam), hồ lô. Luyện khí sư: áo nâu xắn tay, tạp dề da. Phù sư: giao lĩnh nhẹ, giấy dó cài đai. Ngự thú sư: áo cánh cổ lông, lông chim trên vai. Chi tiết từng tệp: `docs/CHARACTER_ART_PROMPTS.md`, mục Vòng 3.

## Tham chiếu QCBH (đã tra web, chưa đo thư mục game)
- Thủy mặc pha màu; chân dung lớn có bản tĩnh và bản động; hình nhỏ trong trận tách riêng.
- Tạo nhân vật 11 nhóm (mũ, tóc sau/trước, mày, mũi, đồ đeo lưng, phụ kiện mặt, y phục, dáng mặt, miệng, mắt). Y phục trên 80 kiểu, tóc trước 25.
- Khi có thư mục game, đo kích thước mảnh, số lớp, bảng màu trước khi sửa prompt.
- Nét vẽ yêu cầu (chốt 18/12): bút lông thủy mặc, nét đậm nhạt rõ, viền nâu mực, mảng màu phẳng loang nhẹ, bút khô ở tóc và mép vải. Khối prompt nằm trong `unity_project/docs/CHARACTER_ART_PROMPTS.md`, Vòng 3.
