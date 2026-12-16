# Game Design Document (GDD)

**Đề tài:** Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory

**Tác giả:** Nguyễn Ngọc Đức Phát — B2303840  
**Đơn vị:** Trường CNTT&TT – Đại học Cần Thơ  
**Phiên bản 3.3** · Rà soát 17/12/2026

## 1. Tổng quan

Green Factory là game 2D một người chơi trên Android, kết hợp thao tác phân loại rác với quản lý kho và trạm. Người chơi trực tiếp đập kiện, kéo thả từng món và quyết định giữ, bán hay xử lý hàng để tích vàng, nâng cấp và đánh boss.

Bản luận văn do một người thực hiện trong 15 tuần. Phạm vi là **một màn hoàn chỉnh tại trạm ven chợ nổi Cái Răng, Cần Thơ**, từ đợt đầu đến kết quả boss và ba sao. Các trạm khác là ý tưởng mở rộng. Bản demo dự kiến phát hành miễn phí dưới dạng APK Android đã ký trên itch.io, kèm ảnh và video. Cập nhật động TrashTypes/ảnh vật phẩm qua OTA không thuộc MVP; nếu triển khai chỉ là mở rộng kỹ thuật, không đổi vòng chơi.

Người chơi là kỹ sư trưởng kiêm công nhân tại trạm. Intro ngắn có thể bỏ qua, đi từ lá rụng trên vỉa hè, lon nước trong khu dân cư và pin ở điểm thu gom trường học đến cảnh bật dây chuyền. Cảnh hoàn thành lần đầu có thể cho thấy khu phố quanh trạm sạch hơn. Hai cảnh là hạng mục hoàn thiện sau vòng chơi chính.

## 2. Vòng chơi

1. **Xử lý đợt rác.** Đập kiện hỗn hợp trên băng chuyền, kéo thả rác lẻ vào đúng thùng. NPC hỗ trợ sau khi được mua. Sau pha xả 4 kiện trong 8 giây (giãn khoảng xuất theo tốc độ băng), hệ thống chờ băng trống hoàn toàn (xử lý hết món và kiện cuối) rồi mới bắt đầu đếm ngược 16 giây nghỉ.
2. **Chuẩn bị giữa các đợt.** Kiểm kho, giao đơn, ép khối, bán tháo, gửi rác nguy hại đi xử lý, chế vật phẩm hoặc nâng cấp (có nút **Bỏ qua nghỉ**). Trong **3 giây cuối** của pha nghỉ, huy hiệu thời gian nháy cam/đỏ cảnh báo. Khi hết 16 giây hoặc bấm Bỏ qua nghỉ, game khóa giao dịch mới, **tự động đóng các panel quản lý đang mở**, phát SFX và xả đợt tiếp theo để trả lại trọn tầm nhìn sân khấu.
3. **Khiêu chiến boss.** Khi đủ phí vào trận (`Vàng >= 300`, cho phép về đúng `0` vàng sau phí), người chơi chủ động bấm đánh boss trong pha nghỉ hoặc tiếp tục chuẩn bị trước khi vào trận.
4. **Đánh boss (*Quái Vật Lục Bình Kết Rác*).** Boss xả các đợt kiện liên tục trong 120 giây (không giới hạn 10 kiện). Phân loại đạt `>= 4/6` món đúng để bắn đạn năng lượng gây sát thương, vuốt giật Tay máy lên trên 3 lần để nhổ rễ lục bình khóa thùng, ngăn rác lọt hố hồi máu cho Boss và dùng Thiết bị Vô hiệu hóa gây sát thương lớn + làm Choáng Boss.
5. **Nhận kết quả.** Thắng boss thì hoàn thành màn. Điểm quyết định số sao. Xếp hạng theo số sao giảm dần rồi theo thời gian khiêu chiến tăng dần.

## 3. Băng chuyền và kho

| Nhóm | Ví dụ vật phẩm | Thùng |
| --- | --- | --- |
| Hữu cơ | Vỏ trái cây, thức ăn thừa, lá cây | Xanh lá |
| Tái chế | Chai nhựa, lon, bìa carton | Xanh dương |
| Nguy hại | Pin cũ, bóng đèn vỡ, chai hóa chất | Đỏ |

- Thả đúng vào thùng còn chỗ thì giữ rác trong kho. Sức chứa rác lẻ của mỗi thùng tính bằng tổng số món thuộc nhóm đó. Ví dụ 12 chai, 7 lon và 5 bìa carton chiếm 24 chỗ tái chế. Nhấn giữ thùng để xem số lượng theo loại.
- Kiện và rác lẻ mất lần lượt 15 và 17,5 giây để đi hết băng ở tốc độ cơ bản (có thể nâng cấp giảm tốc băng chuyền còn 90% và 80%). Món đang được người chơi hoặc NPC giữ thì ngừng trôi. Thả ngoài hoặc vào thùng đầy trả món về vị trí cũ; NPC bỏ qua món nếu thùng đầy. Chỉ chốt rơi khi chạm hố. Nếu món về sau rơi hố thì áp một lần phạt rơi hố.
- Phân loại sai trừ 2 vàng và 10 điểm màn rồi trả món về vị trí cũ trên băng phụ; rơi hố trừ 3 vàng và 15 điểm một lần (kiện nguyên rơi hố trừ 18 vàng và 90 điểm). Trong trận boss, món thả sai hoặc rơi hố đều **không** tính vào 4/6 món đúng (chỉ tính đúng khi thả đúng ngay lần đầu, dù sau đó có sửa lại).
- Sức chứa rác lẻ và sức chứa khối hiển thị riêng. Công thức đang thử dùng **16 món cùng mã (nguy hại được trộn) + phí ép → 1 khối**. Một ô chứa tối đa **8 khối**, tương đương 128 món đã ép theo công thức mẫu. Ép thành công giải phóng 16 chỗ rác lẻ. Mua thêm ô khối tăng chỗ chứa khối tương ứng.

## 4. Đầu ra, cửa hàng và NPC

- **Đơn hàng giữa các đợt.** Đơn hàng hiển thị sẵn trên bảng (mỗi đơn gồm 1 dòng yêu cầu theo loại/khối và số lượng cụ thể, ví dụ 6 chai nhựa, 1 khối chai nhựa hoặc 6 phần vỏ trái cây). Giao đủ hàng để nhận vàng.
- **Bán tháo.** Giao lô rác lẻ dư với giá thấp để dọn chỗ, kể cả lô chưa đủ 16 món. Giữ hàng có thể đem lại giá tốt hơn nếu gặp đúng đơn.
- **Nguy hại.** Trả phí gửi xử lý để dọn kho hoặc dùng 1 khối nguy hại và trả 70 vàng để tạo vật phẩm vô hiệu hóa.
- **NPC.** Mua bằng vàng và nâng cấp tốc độ làm việc. Phương án thử đầu tiên là một NPC phụ trách hữu cơ hoặc tái chế, đổi nhóm giữa các đợt. Có thể xem xét mua thêm NPC sau khi đã cân tốc độ một NPC.
- **Nâng kho và băng chuyền.** Dùng vàng tăng sức chứa một thùng, mua thêm ô khối hoặc giảm tốc độ băng chuyền.
- **Mua bằng tiền thật.** Tùy chọn nếu hoàn thiện các phần chính và còn thời gian trong kỳ. Có thể cân nhắc bán vàng hoặc vật phẩm vô hiệu hóa. Quyền tham gia xếp hạng của lượt dùng hàng mua vẫn là quyết định mở.

## 5. Trận boss và kết quả

| Quy tắc | Cấu hình mẫu để thử |
| --- | --- |
| Vào trận | Trong 16 giây nghỉ thường, người chơi có ít nhất 300 vàng có thể chọn khiêu chiến. Hộp thoại hiển thị phí 300 vàng, số dư sau phí và cảnh báo nếu kho gần đầy. Xác nhận thì game thu phí một lần, lưu tiến trình, đóng các bảng quản lý, đếm ngược 3 giây cho dùng vật phẩm rồi bắt đầu đồng hồ 120 giây. |
| Kiện boss | Xả đợt liên tục (`totalBales = 0`, tối đa 4 kiện/đợt, nghỉ 6s giữa các đợt), mỗi kiện bung 6 món. Theo dõi kết quả riêng của từng kiện. |
| Chốt kiện | Sau khi cả 6 món đã được xử lý hoặc rơi hố. Từ 4 món đúng ngay lần đầu thì trạm bắn đạn năng lượng gây **10 sát thương**, từ 3 món đúng trở xuống gây 0. |
| Máu boss | 80 HP (*Quái Vật Lục Bình Kết Rác*). Boss hết máu thì thắng ngay. |
| Kỹ năng độc quyền Boss Cái Răng | **Rễ Lục Bình Quấn Thùng (`hyacinth_bin_bind`):** Định kỳ báo hiệu 1,5s rồi phóng đám lục bình khóa cứng nắp 1 trong 3 thùng (thùng bị khóa từ chối nhận rác, trả về băng miễn phạt). Người chơi chạm giữ đám lục bình và **vuốt giật Tay máy ngược lên trên 3 lần** để nhổ đứt gốc mở thùng ngay. |
| Vật phẩm vô hiệu hóa | Gây **30 sát thương**, quét đứt ngay rễ lục bình đang khóa thùng, hủy các kiện chưa xuất của đợt hiện tại và làm Boss **Choáng 12 giây** (ngừng tung chiêu & ngừng hồi máu). |
| Rơi hố (Hồi máu Boss) | Ngoài phạt Vàng/Điểm và giảm số món đúng của kiện, khi Boss không bị Choáng thì mỗi món rác rơi hố làm Boss hút sinh khối **hồi `+2 HP`** (`pitHealHp = 2`), kiện nguyên rơi hố **hồi `+10 HP`** (`pitBaleHealHp = 10`, không vượt 80 HP). |
| Hết giờ khi boss còn máu | Nếu `Vàng >= 0`: thua lần khiêu chiến (không thua game), mất phí đã trả, giữ NPC và nâng cấp, quay về vòng thường của màn để cày lại. Điểm màn (mẫu 1000) tính xuyên suốt và giữ nguyên phần điểm đã mất. |
| Vàng âm (`Vàng < 0`) | Chơi lại từ đầu màn hiện tại: reset sạch vàng, điểm, kho lẻ/khối, NPC, nâng cấp, đơn hàng và Neutralizer về trạng thái `Levels` ban đầu; chỉ giữ các màn đã mở. |

Thắng mở màn tiếp theo nếu nội dung đó đã được triển khai. Trong demo, đánh dấu Cái Răng hoàn thành và hiển thị kết quả. Mỗi màn có ngưỡng điểm ba sao riêng. Bảng xếp hạng lấy số sao và thời gian từ **cùng một lượt thắng**. Thời gian chuẩn bị trước khi vào boss nằm ngoài đồng hồ xếp hạng. Chỉ lượt thắng khi đã đăng nhập mới được gửi lên bảng hạng.

### 5.1 Chế độ Free Play & Camera AI (Rác tự tạo)

Theo quyết định [D8](DECISIONS.md), bên cạnh chế độ **Ranked** (dùng thuần bộ rác mặc định `cai_rang_v3_3` và tính điểm bảng xếp hạng), trò chơi bổ sung chế độ **Free Play** tích hợp **Camera AI (Rác tự tạo)** để tăng tính trải nghiệm giáo dục môi trường mà không làm sai lệch tính công bằng xếp hạng:

- **Tách biệt hoàn toàn khỏi Ranked & điểm vào tại `WorldMap`:** Rác tự tạo **chỉ** xuất hiện trong chế độ **Free Play**, tách hẳn khỏi **Ranked** và **không** được tính vào bảng xếp hạng. Không đặt nút Free Play đứng lẻ ngoài `MainMenu`; người chơi chuyển đổi **Ranked / Free Play** ngay trong cột **1/3 màn hình** của **Scene Chọn Trạm (`WorldMap`)** (dưới phần thông tin & kỹ năng Boss của trạm đang chọn) và mở kho quản lý 5 món **Camera AI** khi chọn Free Play.
- **3 nhóm rác chuẩn (`category`):** Khóa cứng theo `cai_rang_v3_3` (phân biệt hoa/thường): `Organic` (Hữu cơ), `Recyclable` (Tái chế), `Hazardous` (Nguy hại). Người chơi không được tự sửa `category` hay chỉnh sửa ảnh thủ công.
- **Tỷ lệ xuất hiện trong Free Play:** Khi tài khoản có từ **1–5 món** rác tự tạo, tỷ lệ sinh rác là **20% rác tự tạo / 80% rác mặc định**, vẫn giữ nguyên tỷ lệ phân bổ 3 nhóm rác của màn. Rác tự tạo dùng chung điểm số, tốc độ băng chuyền và toàn bộ cơ chế kho/ép/bán/xử lý với rác mặc định cùng nhóm.
- **Giới hạn & quản lý:** Tối đa **5 món/tài khoản** (`UserCustomTrash`, gắn theo tài khoản và dùng chung cho chế độ Free Play của mọi trạm đã mở khóa, không chia sẻ giữa các tài khoản) và giới hạn chống spam **10 lượt gọi AI/tài khoản/ngày**. Khi đã đủ 5 món, nút thêm mới bị khóa và yêu cầu người chơi xóa bớt 1 món cũ.
- **Trải nghiệm chụp & ngoại tuyến:** Hỗ trợ chụp trực tiếp từ Camera hoặc chọn ảnh từ Thư viện; sau khi AI phân loại và chuyển sang sprite pixel art 32×32, popup kết quả hiển thị sprite, tên (`displayName`), nhóm (`category`) cùng hai nút **Xong** và **Xóa**. Sprite và metadata được cache cục bộ để khi mất mạng người chơi vẫn vào Free Play với các món đã tạo (khóa nút Camera AI và Xóa kèm thông báo *"Cần kết nối mạng"*).

## 6. Giao diện, hình ảnh và âm thanh

- Cảnh pixel art 2D nhìn chếch 3/4, nhà xưởng ven sông với tường gạch nung đỏ liền mạch, thép sẫm và nền xi măng. Bố cục hai làn băng chuyền song song chui khít từ họng máy xả tới gờ vàng-đen của hố xử lý, làn sàn phía trước thu gọn vừa đủ cho NPC đi ngang phân loại. Cửa sổ lớn không song chắn caro để thấy rõ đoàn ghe xuồng chợ nổi Cái Răng qua lại luân phiên 2 chiều. Khi khiêu chiến Boss (3 giây mở màn), tường gạch nung đổ sập lộ toàn cảnh sông Hậu, các ghe xuồng người dân giật mình chèo bỏ chạy rồi Quái Vật Lục Bình Kết Rác mới từ dưới mặt sông trồi lên. Ba thùng dùng cả màu, nhãn và hình nhận diện.
- HUD ưu tiên vàng, điểm, đợt và sức chứa. Khi đánh boss, thêm máu boss, đồng hồ, tiến độ kiện và nút vật phẩm. Giữa đợt có bảng kho, đơn hàng và cửa hàng. Màn kết quả cho thấy sao và thời gian khiêu chiến.
- NPC chibi mặc áo bà ba hoặc đồ bảo hộ phù hợp bối cảnh miền Tây. Sprite rác tham chiếu 32×32, PNG nền trong suốt, Point Filter, PPU 32. Với đối tượng có sprite sheet, 6 frame ở 8–12 FPS là mốc tham khảo. Kiểm tra phông pixel hiển thị đủ dấu tiếng Việt.
- Dùng DOTween và Particle System cho nảy nhẹ khi đập kiện, phản hồi nhận rác hoặc thùng đầy, rung khi boss nhận sát thương, số sát thương nổi và thanh máu. Giữ hiệu ứng ngắn để người chơi đọc được trạng thái băng. Tùy chọn âm lượng và rung lưu trên thiết bị.
- Nhạc nền chiptune nhẹ. Âm thanh đập kiện, kẹp, nhận rác, thả sai, rơi hố, giao hàng, nhận sát thương và thắng/thua cần phân biệt được.
- [Art hiện có](../Assets/Art) · [Rác và kiện](green_factory_dot_1_preview.png) · [Bố cục tham khảo](green_factory_dot_2_preview.png) · [Biểu tượng](green_factory_dot_3_preview.png). HUD theo [đặc tả UI](UI_SPEC.md).

### 6.1 Phản hồi khi chơi

Khi đập kiện, vết nứt cho biết còn cần đập tiếp. Khi thả, thùng nảy nếu nhận đúng, lắc ngang khi sai và báo Đầy nếu hết chỗ. Đơn thành công có dấu xác nhận, boss nhận sát thương có số nổi và thanh máu trễ. Ưu tiên tín hiệu thao tác từ bản chơi thử đầu tiên. Xem [đặc tả Game Feel](GAME_FEEL_SPEC.md) cho từng hành động và mức ưu tiên.

## 7. Cân bằng và quyết định mở

| Mục | Cần thử hoặc quyết định |
| --- | --- |
| Đợt và kinh tế | Tinh chỉnh trọng số pool và tốc độ băng sau playtest. Giá cơ sở mỗi khối hữu cơ/tái chế là 65/85 vàng. Trừ 8 vàng ép còn 57/77, so với 48/64 khi giao đơn 16 món lẻ ở hệ số 1. |
| Kho | Boss dùng chung kho thật và các nâng cấp (gồm cả nâng cấp giảm tốc băng chuyền). Món NPC phân loại đúng ngay lần đầu được tính vào 4/6. Trong 6 giây nghỉ sau khi băng trống, đồng hồ 120 giây vẫn chạy. Chỉ cho Bán tháo, Gửi xử lý và Bỏ qua nghỉ. Đơn hàng, ép/chế, cửa hàng và đổi nhóm NPC bị khóa. |
| Điểm | Điểm bắt đầu ở 1000 và tính xuyên suốt. Thua boss giữ nguyên điểm sau các lần phạt. Có thể chủ động chơi lại màn để săn ba sao. |
| Phân loại boss | Trong trận boss, thả sai hoặc rơi hố đều **không** tính vào 4/6 món đúng (chỉ tính đúng khi thả đúng ngay lần đầu, dù sau đó sửa lại). Kiện nguyên rơi hố chốt 0/6 và phạt 18 vàng/90 điểm. |
| Điều kiện trận | Pause che kín sân chơi, dừng băng và đồng hồ DurationMs. Nếu thoát hoặc ứng dụng bị kill giữa trận, lần mở lại tính thua lượt, trở về vòng thường từ checkpoint đã trừ 300 trước trận, không thu thêm phí. Rung/nảy bằng DOTween, không dùng Time.timeScale để tạo Hit Stop trong boss. |

Boss xả các đợt kiện liên tục cho đến khi về 0 HP hoặc hết 120 giây. Các trạm mở rộng trên Bản đồ Việt Nam được thiết kế theo **Strategy Pattern (`IBossSkillStrategy`)**, mỗi Boss vùng miền sở hữu ngoại hình và 1 kỹ năng độc quyền không trùng lặp:
- **Cái Răng, Cần Thơ (Màn 1 — Chơi thật):** *Quái Vật Lục Bình Kết Rác* — **Rễ Lục Bình Quấn Thùng** *(vuốt giật Tay máy lên trên 3 lần để nhổ gốc)*.
- **Phú Quốc (Concept):** *Tàu Kéo Lưới Ma* — **Quăng Lưới Nhựa** *(trói dính cụm rác lẻ trên băng phụ)*.
- **TP. Hồ Chí Minh (Concept):** *Xe Ép Rác Giờ Cao Điểm* — **Kẹt Xe Giờ Cao Điểm** *(tăng tốc băng `+40%`, cắt ngắn nghỉ xuống 3s)*.
- **Đà Nẵng (Concept):** *Cua Máy Cảng Biển* — **Càng Cua Tráo Thùng** *(nhấc đổi vị trí 2 thùng rác trong 8s)*.
- **Quảng Ninh (Concept):** *Gầu Ngoạm Xỉ Than* — **Kiện Bọc Đai Thép** *(kiện gia cố đòi đập 3–4 nhịp)*.
- **Hà Nội (Concept — Trùm Cuối):** *Tổ Hợp Lò Đốt Cổ Điển* — **Còi Thanh Tra Phạt Gấp Đôi** *(sai thùng/rơi hố phạt `×2` Vàng & Điểm trong 8s)* + **Xả Áp Tổng Hợp**.

## 8. Lộ trình 15 tuần

| Tuần | Mục tiêu |
| --- | --- |
| 1–3 | Prototype băng, đập kiện, kéo thả, ba thùng, HUD và đợt đầu. |
| 4–6 | Kho, ép, đơn hàng, bán tháo, xử lý nguy hại, chế đồ, cửa hàng và NPC. |
| 7–9 | Boss, sao, chơi lại, lưu cục bộ và cân vòng chơi Cái Răng. |
| 10–11 | Tài khoản, lưu đám mây và xếp hạng. Chuẩn bị API Docker trên Render và PostgreSQL trên Neon. |
| 12–13 | Thay asset tạm, tích hợp Camera AI (Free Play) và cache ngoại tuyến sau khi xong lõi + Backend cơ bản, tinh chỉnh âm thanh và hiệu ứng đã tích hợp, hướng dẫn và kiểm thử kết nối gián đoạn. |
| 14–15 | Kiểm thử Android, ký APK, chuẩn bị trang itch.io và video, hoàn thiện báo cáo và kịch bản bảo vệ. |

[Đặc tả yêu cầu (SRS)](SRS.md) · [Thiết kế phần mềm (SDD)](SDD.md)


Xem [quy tắc biên v3.3](DECISIONS.md), [kiến trúc Unity](UNITY_ARCHITECTURE.md) và [kế hoạch triển khai](IMPLEMENTATION_PLAN.md).
