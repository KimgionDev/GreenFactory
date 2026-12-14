# Tiến độ Green Factory

**Đề tài:** Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory

Ngày 06/12/2026 đã cập nhật thiết kế v3.3. Ngày 09–10/12/2026 đã xây dựng, tối ưu Responsive Mobile (F12 Dọc & Ngang 16:9/20:9) và playtest thực tế bản **HTML5/Canvas Playable Prototype** (`prototype_web/`) với đầy đủ asset v3.2/v3.3 + sprite `2_1_normal_bale.png` đã sửa lại 6 frame nguyên vẹn không xé sẵn + bộ sprite Pixel Art mới cho **tường gạch nung đỏ liền mạch (`y=160` đúng phối cảnh), cửa sổ thoáng không song caro, toàn cảnh sông Cái Răng, đoàn 4 mẫu ghe xuồng chợ nổi chạy luân phiên 2 chiều, chân tường gạch sập, khớp 3D vát chéo 2 đầu băng chuyền & họng tối máy xả**, **Quái Vật Lục Bình Kết Rác (Cái Răng)** trồi lên từ dưới sông sau khi ghe dân bỏ chạy, **Đám Lục Bình Trồi Bít Kín Miệng Thùng (3 nấc `288×88` kèm che mép trước thùng)** và **5 Boss Concept vùng miền trên Bản đồ Việt Nam** (tổng 155 tài nguyên nạp sạch, 0 lỗi Console/404). Đã chốt đồng bộ sang `GreenFactory_Balance.xlsx` và toàn bộ tài liệu: tốc băng cơ bản `0,8×` (`15s / 17,5s`), nghỉ thường `16s` (nháy cảnh báo 3s cuối + tự động đóng panel hết nghỉ), nâng cấp `conveyor_control` (`70g / 110g`), huy hiệu SKU trên khối ép, và trận Boss `120s` xả đợt liên tục + lọt hố hồi `+2/+10 HP` + chiêu Lục Bình bít miệng thùng (vuốt Tay máy lên 3 lần để nhổ gốc) + Neutralizer Choáng `12s` + kiến trúc `IBossSkillStrategy`. Đơn giản hóa tab Kho còn 2 nút (`Ép Khối` + `Bán hết`) cho Hữu cơ/Tái chế và 1 nút `Xử lý hết` (tự rút gọn `K/N` theo vàng hiện có nếu thiếu tiền) cho Nguy hại; nâng cấp **Scene Bản đồ Việt Nam 34 tỉnh 2025 chuẩn xác HD (`1440×1954`) với Camera ~70° bay sát mặt đất mượt không răng cưa + Boss Standee dựng đứng (`2/3` bản đồ bay Nam → Bắc + `1/3` thông tin Boss)** và `Upward Touch Offset -50 px` chống ngón tay che rác trên mobile. Chưa xác nhận build Unity hoặc backend. Bắt đầu triển khai Unity tại [tuần 1](IMPLEMENTATION_PLAN.md). Theo dõi công việc từng ngày bằng checklist trong kế hoạch.

**Nguồn số liệu (12/12/2026):** `prototype_web/` chỉ là bản tham khảo để định hướng cảm giác chơi và bố cục, **không** dùng làm bằng chứng đo đạc. Các mốc `0,8×`, nghỉ `16s`, Boss `120s` và ngưỡng lãi `57/77` hiện là **giả thuyết cân bằng**, phải tái kiểm chứng trên Unity bằng `T10`, `T14` và `T23` (5.000 lượt) trước khi đưa vào báo cáo. Tài liệu thiết kế đóng băng từ 12/12/2026 theo [D5](DECISIONS.md) để bắt đầu Tuần 1; thay đổi sau đó phải thêm quyết định mới.

| Tuần | Mốc bàn giao | Trạng thái | Build, bằng chứng và lỗi còn mở |
|---|---|---|---|
| 1 | P0–1 • Nền dự án | Chưa thực hiện | — |
| 2 | P2 • Cấu hình | Chưa thực hiện | — |
| 3 | P3–4 • Băng chuyền | Chưa thực hiện | — |
| 4 | P5 • Kho | Chưa thực hiện | — |
| 5 | P5 • Đơn hàng | Chưa thực hiện | — |
| 6 | P6 • NPC và nâng cấp | Chưa thực hiện | — |
| 7 | P8 • Lưu cục bộ | Chưa thực hiện | — |
| 8 | P7 • Boss | Chưa thực hiện | — |
| 9 | P7–8 • Hoàn thành offline | Chưa thực hiện | — |
| 10 | P9 • API và Identity | Chưa thực hiện | — |
| 11 | P9 • Cloud và hạng | Chưa thực hiện | — |
| 12 | P10 • Trải nghiệm | Chưa thực hiện | — |
| 13 | P10 • Tối ưu | Chưa thực hiện | — |
| 14 | P11 • Bản ứng viên | Chưa thực hiện | — |
| 15 | P11 • Dự phòng và bảo vệ | Chưa thực hiện | — |

Đã bổ sung [34 hiệu ứng](GAME_FEEL_SPEC.md) và [T16–T22](TEST_PLAN.md) vào kế hoạch. Chưa chạy trên thiết bị. Khi kiểm thử, ghi mã GF, preset, máy, độ trễ, tình trạng và bằng chứng vào dòng tuần tương ứng.
