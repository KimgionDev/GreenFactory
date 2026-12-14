# Game Feel • Green Factory v3.3

**Đề tài:** Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory

Khi thả một món, người chơi cần nhận ra ngay ba kết quả khác nhau. Thùng nảy và số tồn tăng khi nhận đúng. Thùng lắc ngang và hiện mức phạt khi sai nhóm. Thùng đầy hiện chữ **Đầy** cùng sức chứa và trả món về băng. Chỉ trường hợp sai nhóm hiện số phạt tại thời điểm thả.

## Cách đọc và chỉnh thông số

**P1** là phản hồi cần có cho bản demo. **P2** làm sau khi P1 đạt trên điện thoại. Các trị số dưới đây là mốc thử ban đầu. Đo từ lúc nhận thao tác đến khung hình phản hồi đầu tiên, dưới 50 ms cho kéo thả và dưới 100 ms cho UI hoặc Game Feel. Một chuyển động có thể kéo dài hơn. Với giao dịch, nút phản hồi ngay khi chạm, phần thưởng chỉ hiện sau khi lệnh thành công.

Thời lượng dùng giây. Kích thước tính theo tỷ lệ so với sprite gốc. Khoảng cách UI dùng pixel ở độ phân giải tham chiếu của Canvas. Dùng DOTween trên phần hình con, Particle System cho bụi và tia, sprite sheet cho nhân vật. Các dấu hiệu chính luôn đọc được khi tắt âm thanh, rung máy và rung camera.

## 1. Từ kiện đến thùng

| ID | Mức | Khi nào và ở đâu | Cách làm và dấu hiệu đạt |
|---|---|---|---|
| GF-01 | P1 | Máy xả tạo kiện | Dịch miệng máy lùi 2 px rồi về trong 0,12 giây. Phát tiếng cơ khí một lần mỗi kiện. Kiện đi theo lịch xả kể cả khi hiệu ứng bị bỏ qua. |
| GF-02 | P1 | Cú đập đầu trúng kiện | DOScale tới (1,10 × 0,88) trong 0,05 rồi về gốc trong 0,10 với OutBack. Chớp trắng 0,05, bật 4 hạt bụi, đổi sprite nứt và rung máy nhẹ. Vết nứt còn tới khi vỡ. |
| GF-03 | P1 | Kiện vỡ | Phát tiếng vỡ, tung 6–8 mảnh trong 0,25. Sáu hình rác bật theo cung thấp 0,18 rồi đáp xuống làn phụ. Mỗi món nhận chạm ngay từ lúc sinh. Khi nhấc, hủy cung và bám ngón ngay. |
| GF-04 | P2 | Kiện lớn vỡ | Rung lớp hình nền tối đa 2 px trong 0,15, giảm dần. Bỏ rung khi đang kéo. HUD, vùng chạm và hố đứng yên. |
| GF-05 | P1 | Giành quyền giữ món thành công | Tạo vòng chạm mờ dần 0,15. DOScale món lên 115% trong 0,10 OutQuad, giữ bóng đổ và tâm thả ngay tại điểm chạm ngón tay, đồng thời nâng sprite món + đầu kẹp Tay máy lệch lên trên đầu ngón tay (`ΔY = -50 px` trên cảm ứng `touch`, `-10 px` trên chuột) để chống ngón tay che rác (Finger Occlusion) và bám kéo ngay (< 50 ms). Tay máy (`1_3_robot_arm_claw` + `1_4_arm_segment`) từ mép trên lao xuống chụp vào món trong 0,07 OutQuad, chạy khung kẹp 0→4 và phát `sfx_claw_grab`. |
| GF-06 | P2 | Kéo nhanh | Đầu kẹp và thân đốt tay máy bám theo vị trí món rác; món nghiêng theo vận tốc ngang, chặn ở ±8°. TrailRenderer dài 0,08 giây. Khi dừng, xoay về 0° trong 0,10 và xóa vệt khi trả pool. |
| GF-07 | P1 | Con trỏ vào hoặc rời vùng thùng | Sáng viền và hé nắp trong 0,08. Mọi thùng dùng cùng tín hiệu trước khi thả để người chơi tự phân loại. Tắt viền cũ ngay khi đổi đích. |
| GF-08 | P1 | Nhận đúng, còn chỗ | Đầu kẹp mở ngàm (khung 4→5) và thu tay máy lên mép trên trong 0,12 InQuad. Sau Stored, ảnh phụ thu vào miệng thùng trong 0,12. Thùng nảy 12% trong 0,20, phát 6 hạt và tiếng nhận. Nhãn tồn đổi đúng một lần, không hiện thưởng vàng. |
| GF-09 | P1 | Sai nhóm | Đầu kẹp mở ngàm và thu tay máy lên mép trên trong 0,12 InQuad. Lắc thùng ngang ±3 px trong 0,16, hiện dấu × và số phạt thực tế. Trả hình về băng trong 0,25 OutBack. Sửa đúng sau đó vẫn giữ cờ sai lần đầu của boss. |
| GF-10 | P1 | Đầy hoặc thả ngoài | Đầu kẹp mở ngàm và thu tay máy lên mép trên trong 0,12 InQuad (nếu Pause thì hủy tween kéo và thu tay máy ngay). Nếu đầy, hiện Đầy và tỷ lệ tồn. Nếu ngoài, chỉ trả hình về băng. Dùng cùng chuyển động trả như GF-09, bám vị trí đang chạy và cho phép nhấc lại ngay. |
| GF-11 | P1 | Tồn đổi hoặc nhấn giữ thùng | Từ 80% hiện tam giác vàng, 100% hiện nhãn Đầy. Nhấn giữ chạy vòng tiến độ theo thời gian nhận diện của input. Hủy khi rời vùng. Hạ cảnh báo khi dọn kho. |
| GF-12 | P1 | Món hoặc kiện nguyên chạm hố | Ảnh phụ xoay 90°, co về 0 trong 0,22 kèm bụi và tiếng rơi. Hiện mức phạt từ sự kiện, nảy biểu tượng vàng. Kiện nguyên chỉ sinh một thông báo. |

**Thử nhanh.** Thả sai, nhặt lại và thả đúng. Kiểm tra chỉ có một thông báo phạt, một lần tăng tồn và một kết quả cuối. Sau đó thử thả vào thùng đầy rồi để món rơi hố. Số phạt chỉ xuất hiện lúc rơi. Xem [D1–D3](DECISIONS.md).

## 2. Kho, phần thưởng và NPC

| ID | Mức | Sự kiện | Cách làm và dấu hiệu đạt |
|---|---|---|---|
| GF-13 | P1 | Giao đơn thành công | Đóng dấu Hoàn thành từ 130% về 100% trong 0,14. Thẻ trượt và mờ trong 0,18. Giữ ô trống tới kỳ bổ sung. Bấm lặp không phát thưởng lần hai. |
| GF-14 | P2 | Vàng từ đơn hàng | Bung 5–8 xu từ thẻ rồi bay theo cung về HUD trong 0,45 InQuad, dùng `CoinFlyController` chung với pool 24 xu và sprite `coin.png`. Biểu tượng nảy một lần khi nhóm xu tới. Tách xu sang lớp VFX trước khi thẻ biến mất. |
| GF-15 | P1 | Vàng, điểm hoặc sát thương thay đổi | TMP nổi 32 px và mờ trong 0,70. Thay chữ đơn vị bằng icon nhúng qua TMP Sprite Asset: `<sprite name="coin">` cho vàng (`Assets/Art/UI/Icons/coin.png`) và `<sprite name="eco">` cho điểm (`Assets/Art/UI/Icons/recycle_eco.png` hoặc icon cắt từ `Assets/Art/Sprites/UI/HUD/6_1_3_eco_score.png`), ví dụ `-2 <sprite name="coin">`, `+85 <sprite name="coin">`, `-10 <sprite name="eco">`. Sát thương và hồi máu Boss giữ dạng ngắn `-10 HP`, `-30 HP`, `+2 HP`. Bộ đếm vàng chạy tới số dư mới trong 0,25. Khi mở xác nhận mua, hiện ngay số dư thật. |
| GF-16 | P1 | Ép thành công | Gom ảnh đại diện nguyên liệu trong 0,15, đóng má ép 0,12, xả hơi và bật khối về ô đích 0,20. Hiện SKU thành phẩm, kể cả hazardous_mixed. |
| GF-17 | P1 | Chế, bán hoặc xử lý | Chế thành công làm sáng vật phẩm 0,25. Bán và xử lý hiện chênh lệch vàng có dấu. Riêng thao tác **Bán hết** ở tab Kho: bung 3–5 xu từ nút Bán hết bay theo cung về góc vàng trên HUD qua `CoinFlyController` (dùng chung pool 24 xu và sprite `coin.png` với GF-14). Nếu bị từ chối, làm nổi điều kiện thiếu trong 0,20 và giữ nguyên tồn hiển thị. |
| GF-18 | P1 | NPC tìm, nhặt và ném | Quay về đích, cúi nhặt, vung tay rồi ném. Phân bổ lần lượt 20%, 35%, 45% chu kỳ cấu hình. Nếu mất chỗ, hiện biểu tượng đầy rồi trả món. Quyết định nhập kho thuộc mô phỏng. |
| GF-19 | P2 | NPC nghỉ hoặc vừa mua | Chớp mắt và thở nhẹ ±2% theo vòng 1,6 giây. Khi mua, chạy vào trạm. Khi chọn được mục tiêu, dấu ! bật lên 0,15. Ngắt chuyển động nghỉ ngay khi có việc. |
| GF-20 | P1 | Nâng cấp thành công | Nảy mục tiêu 10% trong 0,20, hiện mũi tên và giá trị trước → sau. Cập nhật nút giá cấp kế hoặc nhãn Tối đa. |

**Ví dụ giao đơn.** Tại thời điểm nhận kết quả thành công, Presenter cập nhật tồn và bắt đầu đóng dấu. Sau 0,14 giây, lấy tọa độ thẻ để tạo xu rồi ẩn thẻ. Nếu đóng panel giữa chừng, HUD đọc số dư mới nhất. Hủy xu còn bay khi đổi scene. Không có callback nào cộng tiền.

**Dùng chung cho Bán hết (GF-17).** Cùng `CoinFlyController` và pool 24 xu. Với cả GF-14 và GF-17, số dư vàng cập nhật ngay khi UseCase chốt lệnh; xu bay chỉ là hiệu ứng hiển thị, không chờ xu tới HUD mới cộng tiền và không có callback nào cộng thêm.

## 3. Boss và kết quả

| ID | Mức | Sự kiện | Cách làm và dấu hiệu đạt |
|---|---|---|---|
| GF-21 | P1 | Checkpoint sau phí đã ghi (Diễn hoạt 3s mở màn Boss) | 0,0–0,9s: Rung chấn, bụi gạch bắn tung, tường gạch nung sập xuống chỉ còn chân tường vỡ `5_8_broken_brick_wall`, lộ toàn cảnh sông Hậu `5_6_cai_rang_river_panorama`. 0,4–1,9s: Đoàn ghe xuồng người dân bật dấu `!`, quay đầu rẽ sóng bỏ chạy khỏi khung hình. 1,8–3,0s: Mặt nước sủi bọt tung cột nước, Boss từ dưới sông trồi lên. Hiện 3, 2, 1 theo BossCountdown; nút vật phẩm vẫn chạm được. |
| GF-22 | P1 | Cập nhật kết quả từng kiện | Neo bộ đếm đúng trên từng kiện hoặc thẻ mang ID kiện. Tới 4/6 hiện dấu đạt. Chỉ hiện sát thương khi cả 6 món đã chốt. Kiện trượt hiện 0 sát thương. |
| GF-23 | P1 | Boss nhận sát thương / hồi máu | Khi kiện đạt >= 4/6, bắn đạn năng lượng xanh từ trạm nổ trúng Boss. Chớp sprite 0,05, rung riêng hình boss 0,15 và phát số sát thương thực. Thanh chính về HP mới ngay; thanh bóng chờ 0,12 rồi thu trong 0,40 OutQuad. Khi rác rơi hố (lúc không Choáng), hạt xanh bay từ hố về Boss kèm nhãn `+2 / +10 HP`. |
| GF-24 | P1 | Dùng vật phẩm hoặc nhổ rễ Lục Bình | Dùng Neutralizer: khóa nút ngay, phát sóng tròn mờ dần trong 0,35, quét đứt đám rễ lục bình bịt miệng thùng, gạch hủy kiện chưa xuất đợt hiện tại và hiện nhãn `⚡ CHOÁNG 12s`. Khi thùng bị Lục Bình bịt miệng: đám bọng lá & hoa trồi lấp kín miệng thùng; kéo giật Tay máy lên trên 3 lần chuyển lần lượt 3 frame `boss_hyacinth_bind` (0→1→2) có thành trước thùng che gốc rễ (front-lip occlusion) rồi bung mảnh lá mở thùng. |
| GF-25 | P1 | Còn 10 giây cuối | Đổi màu và thêm biểu tượng đồng hồ. Nảy 8% một lần mỗi giây nguyên khi đồng hồ chạy. Dừng lúc Pause hoặc khi đã chốt kết quả. |
| GF-26 | P1 | Thua lượt hoặc vàng âm | Thu hồi hiệu ứng trên băng, hiện lý do và hành động tương ứng. Phân biệt Quay lại đợt thường với Chơi lại màn. Hiện đúng số dư sau xử lý. |
| GF-27 | P1 | Thắng | Hiện banner, số sao và thời gian cùng lượt. Sao bật theo thứ tự, mỗi sao 0,25 OutBack. Chạm để hiện ngay kết quả cuối. Bỏ qua không gửi thêm kết quả. |
| GF-28 | P2 | Cảnh báo và ăn mừng | Đèn báo nhịp chậm khi vào boss. Khi thắng, hình boss tan thành mảnh trong 0,35 và confetti pixel rơi sau bảng kết quả tối đa 1,2 giây. |

Đồng hồ và thời điểm chốt do BossAttempt cung cấp. Dùng vật phẩm lúc đếm ngược phải cập nhật HP ngay cả khi thanh HP đang trượt vào. Tránh Hit Stop bằng Time.timeScale. Giữ vùng chơi và chữ số rõ khi có nhiều kiện cùng chốt.

## 4. Giao diện và môi trường

| ID | Mức | Sự kiện | Cách làm và dấu hiệu đạt |
|---|---|---|---|
| GF-29 | P1 | Nút, tab, toggle | Nhấn xuống 90% trong 0,08 InQuad, thả về gốc 0,15 OutBack. Hủy chạm cũng trả kích thước. Dịch chỉ báo tab và toggle trong 0,12. Nút khóa không phát tín hiệu thành công. |
| GF-30 | P1 | Popup, panel, chuyển cảnh | Popup mở từ 92% trong 0,25 OutBack, đóng trong 0,15 InQuad. Panel trượt kèm CanvasGroup.DOFade. Chặn chạm xuyên suốt lúc chuyển. Trong 3 giây cuối của pha nghỉ, huy hiệu thời gian nháy cam/đỏ cảnh báo; hết nghỉ hoặc bấm Bỏ qua nghỉ tự động đóng panel để lộ ngay băng chuyền. |
| GF-31 | P1 | Hướng dẫn, toast, chờ mạng | Hiện chữ bằng TMP.maxVisibleCharacters, thử 35 ký tự/giây, cho bỏ qua. Toast hiện 1,5 giây. Khi chờ mạng, dùng vòng tải và nhãn trạng thái, giữ lối chơi khách. |
| GF-32 | P2 | Bản đồ và thẻ cửa hàng | Trạm chọn được nảy ±3% theo chu kỳ 1,5 giây. Thẻ được chọn nâng 4 px trong 0,12. Dừng vòng lặp khi ẩn màn. |
| GF-33 | P1 | Dây chuyền vận hành | Đồng bộ cuộn bề mặt băng và bánh răng với vận tốc mô phỏng. Đèn báo đổi theo pha. Pause dừng hình chuyển động cùng vật thể. |
| GF-34 | P2 | Không gian ven sông & đoàn ghe chợ nổi | Tường gạch nung đỏ liền mạch (`5_2_factory_wall`) kèm cửa sổ thoáng không song caro (`5_4_window_frame_open`), phía ngoài có 4–5 ghe xuồng chợ nổi (`5_7_cai_rang_boats_sheet`) chèo luân phiên 2 chiều trên 2 làn xa/gần. Khi thắng Boss, ghe xuồng thong thả chèo trở lại trên mặt sông. |

## 5. Thiết lập trong Unity

1. Trong Assets/Data/GameFeel, tạo GameFeelConfig cho preset theo ID, CameraShakeConfig cho biên độ và thời gian, UIFeedbackConfig cho nút, panel và chữ. Inspector hiển thị duration, ease, scale, số hạt, prefab, mức rung, cooldown và mức ưu tiên. Đọc số dư, mức phạt và thời gian chơi từ trạng thái phiên.
2. Trong prefab tách gốc chứa collider khỏi con Visual. Gắn SpriteRenderer, neo hạt và bóng vào Visual. Tay máy (`RobotArmView`) dùng thanh ray (`robot_arm_rail`, Repeat ngang) và khớp trượt (`robot_arm_carriage`) neo dưới thanh HUD cùng đầu kẹp (`1_3_robot_arm_claw`) và thân đốt lặp/co giãn (`1_4_arm_segment`), tách hoàn toàn khỏi collider va chạm của món rác. Với UI tạo lớp VFX riêng có raycastTarget tắt. Đặt tâm nảy của thùng ở đáy và tâm nút ở giữa.
3. Đưa chữ, xu, vòng chạm, ảnh phụ và hạt dùng lặp vào pool ở Assets/Prefabs/VFX. Thử giới hạn đồng thời 12 nhãn, 24 xu và 8 cụm hạt. Khi hết chỗ, gộp nhãn cùng loại hoặc bỏ hạt phụ. Giữ trạng thái HUD chính xác.
4. Dùng AudioSource cho tiếng va chạm, nhận, sai, rơi và giao đơn theo nhóm SFX. Gộp tiếng cùng loại trong 60 ms. Rung máy nhẹ khi đập và mạnh hơn lúc dùng vật phẩm, cách nhau tối thiểu 100 ms. Tôn trọng tắt tiếng, tắt rung máy và tắt rung màn hình độc lập. Thiết bị thiếu rung vẫn có phản hồi hình ảnh.
5. Dùng một tween cho mỗi thuộc tính trên một đích. Khi đổi đích, hủy tween cũ và lấy giá trị hiện tại làm điểm bắt đầu. Khi trả pool, hủy sequence, xóa vệt, trả màu, scale và góc gốc, bỏ tham chiếu. Áp dụng [quy tắc DOTween](dotween_ai_coding_rules.md).
6. Khi Pause, đóng băng hiệu ứng thế giới. Chỉ UI cần thao tác lúc Pause dùng SetUpdate(true). Rời scene phải hủy mọi đăng ký và hiệu ứng của phiên cũ.

Xem [kiến trúc](UNITY_ARCHITECTURE.md), [mốc triển khai](IMPLEMENTATION_PLAN.md) và [ca T16–T22](TEST_PLAN.md).
