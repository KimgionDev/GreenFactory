# Tiến độ Green Factory

**Đề tài:** Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory

Ngày 06/12/2026 đã cập nhật thiết kế v3.3. Ngày 09–10/12/2026 đã xây dựng, tối ưu Responsive Mobile (F12 Dọc & Ngang 16:9/20:9) và playtest thực tế bản **HTML5/Canvas Playable Prototype** (`prototype_web/`) với đầy đủ asset v3.2/v3.3 + sprite `2_1_normal_bale.png` đã sửa lại 6 frame nguyên vẹn không xé sẵn + bộ sprite Pixel Art mới cho **tường gạch nung đỏ liền mạch (`y=160` đúng phối cảnh), cửa sổ thoáng không song caro, toàn cảnh sông Cái Răng, đoàn 4 mẫu ghe xuồng chợ nổi chạy luân phiên 2 chiều, chân tường gạch sập, khớp 3D vát chéo 2 đầu băng chuyền & họng tối máy xả**, **Quái Vật Lục Bình Kết Rác (Cái Răng)** trồi lên từ dưới sông sau khi ghe dân bỏ chạy, **Đám Lục Bình Trồi Bít Kín Miệng Thùng (3 nấc `288×88` kèm che mép trước thùng)** và **5 Boss Concept vùng miền trên Bản đồ Việt Nam** (tổng 155 tài nguyên nạp sạch, 0 lỗi Console/404). Đã chốt đồng bộ sang `GreenFactory_Balance.xlsx` và toàn bộ tài liệu: tốc băng cơ bản `0,8×` (`15s / 17,5s`), nghỉ thường `16s` (nháy cảnh báo 3s cuối + tự động đóng panel hết nghỉ), nâng cấp `conveyor_control` (`70g / 110g`), huy hiệu SKU trên khối ép, và trận Boss `120s` xả đợt liên tục + lọt hố hồi `+2/+10 HP` + chiêu Lục Bình bít miệng thùng (vuốt Tay máy lên 3 lần để nhổ gốc) + Neutralizer Choáng `12s` + kiến trúc `IBossSkillStrategy`. Đơn giản hóa tab Kho còn 2 nút (`Ép Khối` + `Bán hết`) cho Hữu cơ/Tái chế và 1 nút `Xử lý hết` (tự rút gọn `K/N` theo vàng hiện có nếu thiếu tiền) cho Nguy hại; nâng cấp **Scene Bản đồ Việt Nam 34 tỉnh 2025 chuẩn xác HD (`1440×1954`) với Camera ~70° bay sát mặt đất mượt không răng cưa + Boss Standee dựng đứng (`2/3` bản đồ bay Nam → Bắc + `1/3` thông tin Boss)** và `Upward Touch Offset -50 px` chống ngón tay che rác trên mobile. Chưa xác nhận backend. Đã bắt đầu triển khai Unity tại [tuần 1](IMPLEMENTATION_PLAN.md): ngày 13–14/12/2026 hoàn tất cấu hình dự án, 4 scene và 7 assembly; đã build thử APK trên điện thoại Android thật (theo báo cáo chủ dự án). Theo dõi công việc từng ngày bằng checklist trong kế hoạch và nhật ký Tuần 1 bên dưới.

**Nguồn số liệu (12/12/2026):** `prototype_web/` chỉ là bản tham khảo để định hướng cảm giác chơi và bố cục, **không** dùng làm bằng chứng đo đạc. Các mốc `0,8×`, nghỉ `16s`, Boss `120s` và ngưỡng lãi `57/77` hiện là **giả thuyết cân bằng**, phải tái kiểm chứng trên Unity bằng `T10`, `T14` và `T23` (5.000 lượt) trước khi đưa vào báo cáo. Tài liệu thiết kế đóng băng từ 12/12/2026 theo [D5](DECISIONS.md) để bắt đầu Tuần 1; thay đổi sau đó phải thêm quyết định mới. Ngày `17/12/2026` đã bổ sung quyết định [D8](DECISIONS.md) và đồng bộ bộ tài liệu cho tính năng **Camera AI (Rác tự tạo)** ở chế độ Free Play (xếp lịch triển khai Tuần 11–13, giữ nguyên lõi `cai_rang_v3_3`, Ranked/Leaderboard và 7 `.asmdef`).

| Tuần | Mốc bàn giao | Trạng thái | Build, bằng chứng và lỗi còn mở |
|---|---|---|---|
| 1 | P0–1 • Nền dự án | Đang thực hiện (xong Ngày 1–2; Ngày 3–4 xong scene/asmdef) | Unity `6000.3.23f1` URP 2D; Android landscape, package `com.kimgiondev.greenfactory`, Min API 26, Target API tự động, IL2CPP/ARM64; DOTween + Newtonsoft 3.2.2; 4 scene đúng thứ tự Bootstrap → MainMenu → WorldMap → Level_CaiRang; 7 asmdef; commit `21211a4`, `dece8d3` trên `main`. Theo báo cáo: APK thử đã cài và chạy trên điện thoại Android thật (Development Build, LZ4). Còn mở: chưa in `persistentDataPath` (hoãn Tuần 7), `GF_VERBOSE` chưa đặt cho Editor/Standalone, chưa có `.cs` cho bootstrapper/log/ButtonFeedback, chưa chạy T01 và chưa đo Safe Area 16:9/20:9. Xem nhật ký Tuần 1 bên dưới. |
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

## Tuần 1 • Nhật ký thực hiện

### Ngày 1–2 • Cấu hình dự án Android

- **Unity/URP:** Xác nhận project Unity `6000.3.23f1` dùng URP 2D (`com.unity.render-pipelines.universal` 17.3.0), giữ nguyên `.meta` và GUID asset hiện có.
- **Android (theo `ProjectSettings.asset`):** `defaultScreenOrientation: 4` (Auto Rotation) nhưng tắt Portrait/Portrait Upside Down, chỉ bật Landscape Left/Right nên thực tế khóa ngang hai chiều; application ID `com.kimgiondev.greenfactory`; `AndroidMinSdkVersion: 26`; `AndroidTargetSdkVersion: 0` (tự chọn SDK mục tiêu cao nhất khi build); `scriptingBackend.Android: 1` (IL2CPP); `AndroidTargetArchitectures: 2` (ARM64). Chưa đo Safe Area `16:9`/`20:9` vì chưa có UI.
- **Package và DOTween (`Packages/manifest.json`):** URP 2D 17.3.0, Input System 1.20.2, Test Framework 1.6.0, Newtonsoft JSON `com.unity.nuget.newtonsoft-json` 3.2.2. DOTween nằm tại `Assets/Plugins/Demigiant/DOTween`, có `Modules/DOTween.Modules.asmdef`; đã bật các module Audio, Physics, Physics2D, Sprites, UI. Đã gỡ `com.unity.ide.visualstudio`; vẫn giữ `com.unity.ide.rider` 3.0.40.
- **Git và define:** `.gitignore` loại `/Library/`, `/Temp/`, `/Build/`, `/Builds/`, `*.apk`, log và thư mục IDE; không tìm thấy keystore/khóa ký hay file bí mật trong repo. Scripting Define Symbols hiện có `Android: GF_VERBOSE;DOTWEEN`, các nền tảng khác chỉ `DOTWEEN`. **Sai lệch D5:** `GF_VERBOSE` chưa được đặt cho Editor/Standalone như kế hoạch Tuần 1 và [CODING_STANDARDS](CODING_STANDARDS.md) yêu cầu; cần bổ sung trước khi viết/chạy test log.
- **Build thử:** Theo báo cáo chủ dự án, đã build Development Build + nén LZ4, cài và chạy thành công trên điện thoại Android thật. Artifact local còn lại tại `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/outputs/apk/release/launcher-release.apk` (applicationId `com.kimgiondev.greenfactory`, versionCode 1, versionName 1.0, minSdk 26). Hai tuỳ chọn Development Build và LZ4 là lựa chọn lúc build, không lưu trong `ProjectSettings.asset` nên không kiểm chứng lại được chỉ từ repo.
- **Sai lệch D6:** Đã đặt `Write Permission = Internal` theo báo cáo, nhưng **chưa chạy test tạm in `Application.persistentDataPath`**. Việc xác nhận đường dẫn `/data/data/<package>/files/` được hoãn sang phần `JsonCheckpointStore` ở Tuần 7; khi đó ghi đường dẫn thực tế vào PROGRESS (và thêm quyết định nếu khác giả định D6).
- **Commit:** `21211a4` (cấu hình Android, DOTween/Newtonsoft, scene Bootstrap) và `dece8d3` (4 scene, 7 asmdef) đã nằm trên `main` và đã push lên `origin/main`.

### Ngày 3–4 • Scene và assembly

- **Scene:** Đã tạo 4 scene trong `Assets/Scenes/`: `Bootstrap.unity`, `MainMenu.unity`, `WorldMap.unity`, `Level_CaiRang.unity`. `ProjectSettings/EditorBuildSettings.asset` bật cả 4 theo đúng thứ tự Bootstrap → MainMenu → WorldMap → Level_CaiRang. `SampleScene` đã xoá khỏi project.
- **Assembly:** Đủ 7 thư mục và 7 file `.asmdef` dưới `Assets/Scripts`: `GreenFactory.Domain`, `GreenFactory.Application`, `GreenFactory.Configuration`, `GreenFactory.Infrastructure`, `GreenFactory.Components`, `GreenFactory.Presentation`, `GreenFactory.Bootstrap`. `Domain` không tham chiếu assembly nào và đặt `noEngineReferences: true`; các tầng còn lại tham chiếu đúng chiều theo [UNITY_ARCHITECTURE](UNITY_ARCHITECTURE.md).
- **Tham chiếu gói ngoài bổ sung cho asmdef:** `Components` và `Presentation` tham chiếu thêm `DOTween.Modules`, `Unity.TextMeshPro`, `Unity.InputSystem`; `Bootstrap` tham chiếu thêm `DOTween.Modules` ngoài 6 module nội bộ. Các phụ thuộc này chưa được ghi thành quyết định riêng trong [DECISIONS](DECISIONS.md).
- **Chưa triển khai:** Trong `Assets/Scripts` chưa có file `.cs` nào, nên các mục `GameBootstrapper`, `AnimationBootstrapper`, `SceneRouter`, `GameLog`/`IGameLogger`/`NullLogger`, EditMode test `LogLine.Format` và `ButtonFeedback` của Ngày 3–4 vẫn còn mở. `Assets/Editor/BalanceImporter` cũng chưa được tạo (dự kiến Tuần 2).

### Ngày 5 • Tình trạng

- Đã có APK build thử và cài trên máy thật theo báo cáo, nhưng **chưa chạy ca `T01`** (vào/rời `Level_CaiRang` 2 lần), chưa kiểm tra nút `GF-29` trong Safe Area, chưa chụp ảnh/quay clip và chưa ghi tên máy, mã build, `persistentDataPath` vào PROGRESS. Mục Ngày 5 giữ trạng thái chưa hoàn tất.

Đã bổ sung [34 hiệu ứng](GAME_FEEL_SPEC.md) và [T16–T22](TEST_PLAN.md) vào kế hoạch. Chưa chạy ca kiểm thử trên thiết bị. Khi kiểm thử, ghi mã GF, preset, máy, độ trễ, tình trạng và bằng chứng vào dòng tuần tương ứng.
