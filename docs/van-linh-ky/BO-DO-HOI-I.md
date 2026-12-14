# Đồ mượn ở bến đò Hồi I

Bà Tần cho nhân vật mới chọn một gói trước khi xuống bến. Sổ truyện ghi đồ và chiêu đã chọn. Chỉ trận U Lang dùng bộ đồ mượn; cứu người giữ mõ không bắt buộc phải đánh.

| Gói | Trang bị trong trận | Chiêu |
|---|---|---|
| Kiếm Gỗ Sét | +3 công | **Rẽ Mưa:** một nhát chém, 10 linh lực, hồi 6 giây |
| Áo Vân Ti | +4 thủ | **Quét Mạn:** hai đòn liên tiếp, 9 linh lực, hồi 7 giây |
| Cả hai | Không đổi đồ mặc ngoài trận | **Nương Mạn:** khiên thêm 18% máu tối đa, tổng tối đa 30%; 8 linh lực, hồi 10 giây |

Hiệu ứng Unity: một vệt chém kim, hai vệt nước lệch nhau, một vòng khiên đất. Chỉ phát hiệu ứng khi máy chủ nhận chiêu; chiêu phòng thủ không làm quái giật lùi. Dùng sprite và hiệu ứng nền đã có, chưa phải một bộ animation độc lập.

Không phát đồ vào túi, không dạy vĩnh viễn, không ghi hồi chiêu của trận mượn sang bản lưu nhân vật, không đổi PvP. Thoát và thử lại vẫn giữ gói đồ nhưng bắt đầu trận mới. Người đã qua Hồi I hoặc đang ở bến từ bản lưu cũ không phải lùi truyện để chọn lại. Cần xét lại sức mạnh, bố cục HUD và hiệu ứng trên iPhone.

## Hình đồ và chiêu

Năm icon gốc vẽ bằng vector: kiếm quấn chuôi chàm, áo vạt chéo, một vệt chém giữa mưa,
hai vệt sóng và mạn gỗ giữ bát. Cùng một icon được dùng trong Sổ truyện và nút chiêu,
không chọn hình theo từ khóa của tên hiện trên màn hình. Dựng lại từ
`docs/van-linh-ky/art/hoi-i-icons.svg` bằng Inkscape, xuất PNG 640 × 128 vào
`unity_project/Assets/Resources/VLKStory/StarterIcons.png`. Không đổi GUID khi dựng lại.
