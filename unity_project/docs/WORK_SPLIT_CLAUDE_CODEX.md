# Chia việc Claude và Codex — nhân vật VLK 2.5D (18/12/2026)

Mục tiêu: mọi nhân vật từ màn tạo nhân vật tới trận đánh dùng cùng một rig 2.5D (`CultivatorFigure2D`), nét vẽ thủy mặc kiểu QCBH, chất Việt cổ. Chi tiết nghệ thuật nằm ở `unity_project/docs/CHARACTER_ART_PROMPTS.md` (Vòng 3).

## Quy tắc chung (cả hai)
- Không đẩy lên `main` (đẩy `unity_project/**` lên main sẽ kích hoạt build iOS). Mỗi bên làm trên nhánh riêng và mở PR.
- Mỗi bên chỉ sửa tệp của mình (bảng dưới) để không đụng nhau. Cần sửa tệp của bên kia thì ghi vào mục "Nhờ bên kia" cuối tệp này.
- Không sao chép nhân vật hay trang phục của game khác. Không vẽ ngoại hình canon của nhân vật tiểu thuyết.
- Chưa ai chạy được Unity: ghi rõ "chưa biên dịch" trong PR.

## Việc của Claude (nhánh `claude/...`)
| Việc | Tệp |
|---|---|
| Prompt vẽ Vòng 3 và khối nét QCBH | `docs/CHARACTER_ART_PROMPTS.md` |
| Bảng ngoại hình thiết kế sẵn 46 NPC và phản diện | `Assets/Scripts/Core/HeroSprites.cs`, `PrototypeBootstrap.City.cs` |
| Ngoại hình rig cho 3 nhân vật cốt truyện (đã thêm `story_tan_mien`, `story_ba_tan`, `story_du_hoai` vào bảng). Chân dung hội thoại giữ nguyên | `HeroSprites.cs` |
| Khi có ảnh: chạy `import_painted.py`, `build_atlas.py`, nâng số kiểu trong `CultivatorFigure2D.cs` (`to`, `hat`, `ma`), `AvatarComposer.Counts`, nhãn trong `PrototypeBootstrap.Creator.cs` | các tệp trên và `ArtSource` |
| Duyệt ảnh bạn gửi so với khối nét QCBH | — |

## Việc của Codex (nhánh `codex/...`)
| Việc | Tệp |
|---|---|
| 1. Hình trong trận đánh offline chưa khớp trang phục (README ghi chưa đồng bộ): tìm nguyên nhân, sửa để người chơi và đối thủ mặc đúng bộ `to`, `hat`, `ma`, màu | `Assets/Scripts/Core/BattleFx.cs` (khoảng dòng 1015–1060) |
| 2. Đối thủ PvP còn dùng `RandomLook` (`PrototypeBootstrap.Pvp.cs` dòng 79): lấy ngoại hình từ dữ liệu đối thủ nếu có, không thì giữ cách cũ | `PrototypeBootstrap.Pvp.cs` |
| 3. Viết `tools/check_npc_looks.py`: đọc `DesignedNpcLooks` và `ipa_core/catalog.js`, báo id `npc_*`/`demon_*` thiếu, trùng, chỉ số ngoài khoảng, màu hex sai | `tools/` |
| 4. Trong trận, kẻ địch (kể cả boss dạng người) hiện chỉ là ảnh tĩnh `MonsterView`, chỉ người chơi dùng rig `FighterView`. Với quái dạng người, cho dùng rig theo `HeroSprites.NpcLook(id, nữ)`; bảng NPC và 3 khóa `story_*` đã có sẵn | `PrototypeBootstrap.Battle.cs` (`BuildFighters`, dòng 347 trở đi) |
| 5. Kiểm tra có bản dựng `.github/workflows/build-ios.yml` chạy được cho PR để xem lỗi biên dịch | chỉ đọc |

## Nhờ bên kia
(để trống, ghi thêm ở đây)

## Đoạn dán cho Codex
```
Đọc AGENTS.md và unity_project/docs/WORK_SPLIT_CLAUDE_CODEX.md. Bạn là Codex. Chỉ làm 5 việc trong bảng "Việc của Codex",
trên nhánh codex/character-battle-sync, không đẩy lên main. Không sửa tệp thuộc phần Claude. Mở PR và ghi rõ chưa biên dịch.
```
