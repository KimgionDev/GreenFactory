# Tiến độ Green Factory

**Đề tài:** Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory

Ngày 06/12/2026 đã cập nhật thiết kế v3.3. Ngày 09–10/12/2026 đã xây dựng, tối ưu Responsive Mobile (F12 Dọc & Ngang 16:9/20:9) và playtest thực tế bản **HTML5/Canvas Playable Prototype** (`prototype_web/`) với đầy đủ asset v3.2/v3.3 + sprite `2_1_normal_bale.png` đã sửa lại 6 frame nguyên vẹn không xé sẵn + bộ sprite Pixel Art mới cho **tường gạch nung đỏ liền mạch (`y=160` đúng phối cảnh), cửa sổ thoáng không song caro, toàn cảnh sông Cái Răng, đoàn 4 mẫu ghe xuồng chợ nổi chạy luân phiên 2 chiều, chân tường gạch sập, khớp 3D vát chéo 2 đầu băng chuyền & họng tối máy xả**, **Quái Vật Lục Bình Kết Rác (Cái Răng)** trồi lên từ dưới sông sau khi ghe dân bỏ chạy, **Đám Lục Bình Trồi Bít Kín Miệng Thùng (3 nấc `288×88` kèm che mép trước thùng)** và **5 Boss Concept vùng miền trên Bản đồ Việt Nam** (tổng 155 tài nguyên nạp sạch, 0 lỗi Console/404). Đã chốt đồng bộ sang `GreenFactory_Balance.xlsx` và toàn bộ tài liệu: tốc băng cơ bản `0,8×` (`15s / 17,5s`), nghỉ thường `16s` (nháy cảnh báo 3s cuối + tự động đóng panel hết nghỉ), nâng cấp `conveyor_control` (`70g / 110g`), huy hiệu SKU trên khối ép, và trận Boss `120s` xả đợt liên tục + lọt hố hồi `+2/+10 HP` + chiêu Lục Bình bít miệng thùng (vuốt Tay máy lên 3 lần để nhổ gốc) + Neutralizer Choáng `12s` + kiến trúc `IBossSkillStrategy`. Đơn giản hóa tab Kho còn 2 nút (`Ép Khối` + `Bán hết`) cho Hữu cơ/Tái chế và 1 nút `Xử lý hết` (tự rút gọn `K/N` theo vàng hiện có nếu thiếu tiền) cho Nguy hại; nâng cấp **Scene Bản đồ Việt Nam 34 tỉnh 2025 chuẩn xác HD (`1440×1954`) với Camera ~70° bay sát mặt đất mượt không răng cưa + Boss Standee dựng đứng (`2/3` bản đồ bay Nam → Bắc + `1/3` thông tin Boss)** và `Upward Touch Offset -50 px` chống ngón tay che rác trên mobile. Chưa xác nhận backend. Đã bắt đầu triển khai Unity tại [tuần 1](IMPLEMENTATION_PLAN.md): ngày 13–14/12/2026 hoàn tất cấu hình dự án, 4 scene và 7 assembly; đã build thử APK trên điện thoại Android thật (theo báo cáo chủ dự án). Theo dõi công việc từng ngày bằng checklist trong kế hoạch và nhật ký từng tuần bên dưới.

**Nguồn số liệu (12/12/2026):** `prototype_web/` chỉ là bản tham khảo để định hướng cảm giác chơi và bố cục, **không** dùng làm bằng chứng đo đạc. Các mốc `0,8×`, nghỉ `16s`, Boss `120s` và ngưỡng lãi `57/77` hiện là **giả thuyết cân bằng**, phải tái kiểm chứng trên Unity bằng `T10`, `T14` và `T23` (5.000 lượt) trước khi đưa vào báo cáo. Tài liệu thiết kế đóng băng từ 12/12/2026 theo [D5](DECISIONS.md) để bắt đầu Tuần 1; thay đổi sau đó phải thêm quyết định mới. Ngày `17/12/2026` đã bổ sung quyết định [D8](DECISIONS.md) và đồng bộ bộ tài liệu cho tính năng **Camera AI (Rác tự tạo)** ở chế độ Free Play (xếp lịch triển khai Tuần 11–13, giữ nguyên lõi `cai_rang_v3_3`, Ranked/Leaderboard và 7 `.asmdef`).

| Tuần | Mốc bàn giao | Trạng thái | Build, bằng chứng và lỗi còn mở |
|---|---|---|---|
| 1 | P0–1 • Nền dự án | Hoàn tất | Unity `6000.3.23f1` URP 2D; `GF_VERBOSE;DOTWEEN` cho cả Android & Standalone (Editor); 4 scene + 7 asmdef (đã bổ sung `GreenFactory.Application` vào `GreenFactory.Configuration.asmdef`); hoàn tất code Tuần 1 (Domain/Application/Configuration/Presentation/Bootstrap); **8/8** EditMode tests pass xanh (`0.027s`, 0 lỗi/cảnh báo); build APK Development Build (LZ4) chạy đạt `T01` trên **OPPO Reno7 5G** (20:9 đục lỗ, Safe Area đạt, nút `GF-29` nảy chuẩn). Còn mở: in `Application.persistentDataPath` hoãn sang Tuần 7 (`JsonCheckpointStore`). |
| 2 | P2 • Cấu hình | Hoàn tất | PR 1 (`14450e6`, PR #17) + PR 2 (`4205d43`, PR #18, `feat/week2-config-wiring`): 4 DLL Editor-only trong `Assets/Editor/Plugins/`, `BalanceImporter`/`BalanceValidator` (12 bảng), `GameConfigSnapshot` bất biến, 6 asset trong `Assets/Data/` (kèm 9 sprite `Trash` + fallback `fruit_peel.png` và 3 preset `GameFeel`), **20/20** EditMode tests pass xanh (`T02`, `T24`, khớp 100% `schema.postgresql.sql` ↔ Excel), đã tạo `docs/DEFENSE_CODE_NOTES.md`. |
| 3 | P3–4 • Băng chuyền | Đang thực hiện (PR 1 hoàn tất) | PR 1 (`feat/week3-conveyor-logic`, PR #19, `Refs #3`): `WaveStateMachine`, `BaleHealth`, `TrashRuntimeItem`, `WeightedTrashSelector`, `IClock`/`SimulationClock`, `IRandomSource`/`SeededRandomSource`, `ConveyorObjectPool<T>`, `TrashPool`, `BalePool`, `TrashFactory`; **44/44** EditMode tests pass xanh (`0.412s`, phủ logic Domain cho `T03`, `T04`, cùng `D5`, hợp đồng `T24`; test thiết bị `T03` & kéo 2 ngón/Pause `T04` thuộc PR 2, tranh chấp NPC thuộc Tuần 6); đã xử lý 5 góp ý CodeRabbit. Còn mở: PR 2 (Ngày 3–5: scene 2 băng chuyền, hố, 3 thùng, `TrashDragHandler`, `RobotArmView`, `HUDPresenter`, `GF-01→12`, `GF-33`, test thiết bị thật). |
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
- **Android (theo `ProjectSettings.asset`):** `defaultScreenOrientation: 4` (Auto Rotation) nhưng tắt Portrait/Portrait Upside Down, chỉ bật Landscape Left/Right nên thực tế khóa ngang hai chiều; application ID `com.kimgiondev.greenfactory`; `AndroidMinSdkVersion: 26`; `AndroidTargetSdkVersion: 0` (tự chọn SDK mục tiêu cao nhất khi build); `scriptingBackend.Android: 1` (IL2CPP); `AndroidTargetArchitectures: 2` (ARM64). Safe Area đã được đo và xác nhận ở Ngày 5 trên OPPO Reno7 5G (20:9) và Unity Simulator.
- **Package và DOTween (`Packages/manifest.json`):** URP 2D 17.3.0, Input System 1.20.2, Test Framework 1.6.0, Newtonsoft JSON `com.unity.nuget.newtonsoft-json` 3.2.2. DOTween nằm tại `Assets/Plugins/Demigiant/DOTween`, có `Modules/DOTween.Modules.asmdef`; đã bật các module Audio, Physics, Physics2D, Sprites, UI. Đã gỡ `com.unity.ide.visualstudio`; vẫn giữ `com.unity.ide.rider` 3.0.40.
- **Git và define:** `.gitignore` loại `/Library/`, `/Temp/`, `/Build/`, `/Builds/`, `*.apk`, log và thư mục IDE; không tìm thấy keystore/khóa ký hay file bí mật trong repo. Ngày `17/12/2026` đã khắc phục sai lệch D5: bổ sung `GF_VERBOSE;DOTWEEN` cho `Standalone` (Editor) trong `ProjectSettings/ProjectSettings.asset`, giữ nguyên `Android: GF_VERBOSE;DOTWEEN`.
- **Build thử:** Theo báo cáo chủ dự án, đã build Development Build + nén LZ4, cài và chạy thành công trên điện thoại Android thật. Artifact local còn lại tại `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/outputs/apk/release/launcher-release.apk` (applicationId `com.kimgiondev.greenfactory`, versionCode 1, versionName 1.0, minSdk 26). Hai tuỳ chọn Development Build và LZ4 là lựa chọn lúc build, không lưu trong `ProjectSettings.asset` nên không kiểm chứng lại được chỉ từ repo.
- **Sai lệch D6:** Đã đặt `Write Permission = Internal` theo báo cáo, nhưng **chưa chạy test tạm in `Application.persistentDataPath`**. Việc xác nhận đường dẫn `/data/data/<package>/files/` được hoãn sang phần `JsonCheckpointStore` ở Tuần 7; khi đó ghi đường dẫn thực tế vào PROGRESS (và thêm quyết định nếu khác giả định D6).
- **Commit:** `21211a4` (cấu hình Android, DOTween/Newtonsoft, scene Bootstrap) và `dece8d3` (4 scene, 7 asmdef) đã nằm trên `main` và đã push lên `origin/main`.

### Ngày 3–4 • Scene và assembly

- **Scene:** Đã tạo 4 scene trong `Assets/Scenes/`: `Bootstrap.unity`, `MainMenu.unity`, `WorldMap.unity`, `Level_CaiRang.unity`. `ProjectSettings/EditorBuildSettings.asset` bật cả 4 theo đúng thứ tự Bootstrap → MainMenu → WorldMap → Level_CaiRang. `SampleScene` đã xoá khỏi project.
- **Assembly:** Đủ 7 thư mục và 7 file `.asmdef` dưới `Assets/Scripts`: `GreenFactory.Domain`, `GreenFactory.Application`, `GreenFactory.Configuration`, `GreenFactory.Infrastructure`, `GreenFactory.Components`, `GreenFactory.Presentation`, `GreenFactory.Bootstrap`. `Domain` không tham chiếu assembly nào và đặt `noEngineReferences: true`; các tầng còn lại tham chiếu đúng chiều theo [UNITY_ARCHITECTURE](UNITY_ARCHITECTURE.md).
- **Tham chiếu gói ngoài bổ sung cho asmdef:** `Components` và `Presentation` tham chiếu thêm `DOTween.Modules`, `Unity.TextMeshPro`, `Unity.InputSystem`; `Bootstrap` tham chiếu thêm `DOTween.Modules` ngoài 6 module nội bộ. Các phụ thuộc này đã được ghi nhận tại quyết định [D9](DECISIONS.md).
- **Triển khai code & EditMode tests (17/12/2026):**
  - Đã bổ sung tham chiếu `GreenFactory.Application` vào `Assets/Scripts/Configuration/GreenFactory.Configuration.asmdef` (đủ `Domain` + `Application` đúng theo [UNITY_ARCHITECTURE](UNITY_ARCHITECTURE.md)).
  - **Domain (`noEngineReferences: true`):** `TrashCategory`, `TrashTypeData`, `GameConfigSnapshot`, `LogLine`, `IGameLogger`, `NullLogger`.
  - **Application:** `IGameConfigProvider`, `ITrashSpriteProvider`, `GameLog` (`[Conditional("GF_VERBOSE")]` cho `D`, giữ `W`/`E`, `ConfigureStackTraceForVerbose`), `AccountMode`, `AccountScope`, `SceneRouteContext`, `ISceneRouter`.
  - **Configuration:** `TrashSpriteCatalogAsset`, `LocalGameConfigProvider`, `LocalTrashSpriteProvider` (fallback runtime 1×1).
  - **Presentation:** `ButtonFeedback` (`GF-29`), `SafeAreaFitter`.
  - **Bootstrap:** `AnimationBootstrapper` (`DOTween.Init` 2000/200 + reset static khi tắt Domain Reload), `SceneRouter`, `GameBootstrapper` (`DontDestroyOnLoad` singleton), `SceneNavigationButton`.
  - **EditMode Tests (`Assets/Tests/EditMode`):** `GreenFactory.Tests.EditMode.asmdef`, `LogLineTests` (4 tests), `LocalTrashSpriteProviderTests` (4 tests) — chạy trên Unity Test Runner **8/8 pass xanh (`0.027s`)**, 0 lỗi/cảnh báo Console.

### Ngày 5 • Kiểm chứng thiết bị thật (`T01`)

- Đã gắn `GameBootstrapper` vào `Bootstrap.unity`, UI khung `SafeArea` + `ButtonFeedback` + `SceneNavigationButton` vào `MainMenu.unity` và `Level_CaiRang.unity` (có `EventSystem`).
- Đã build APK Development Build (LZ4) và chạy thực tế trên **OPPO Reno7 5G** (màn hình tràn viền 20:9 có camera đục lỗ) cùng kiểm tra Simulator: đạt ca `T01` (vào/rời `Level_CaiRang` 2 vòng, chỉ 1 `GameBootstrapper` và 1 `[DOTween]` trong `DontDestroyOnLoad`, không nhân event hay mất liên kết asset, nút `GF-29` nảy chuẩn và nằm gọn trong Safe Area né lỗ camera).
- Việc in `Application.persistentDataPath` vẫn giữ ghi chú hoãn sang Tuần 7 (`JsonCheckpointStore`).

## Tuần 2 • Nhật ký thực hiện

- **Ngày 1–2 (PR 1, đã merge vào `main` tại `14450e6`):** Cài 4 DLL Editor-only (`ExcelDataReader`, `ExcelDataReader.DataSet`, `System.Text.Encoding.CodePages`, `System.Runtime.CompilerServices.Unsafe` 6.0.0.0) vào `Assets/Editor/Plugins/`. Tạo `GreenFactory.Editor.BalanceImporter` với `BalanceExcelReader`, `BalanceValidator`, `BalanceImporter` và 12 lớp Row kiểm định khóa/kiểu/miền giá trị theo `SDD.md` §4.2.
- **Ngày 3–4 (PR 2, `4205d43`, PR #18, `feat/week2-config-wiring`):** Mở rộng `GameConfigSnapshot` bất biến trong `Domain` đủ 12 bảng + `GameplayRulesData` (`noEngineReferences: true`, không `Sprite`). Sinh đủ 6 asset trong `Assets/Data/`: `GameConfig.asset`, `GameplayRules.asset`, `TrashSpriteCatalog.asset` (9 sprite `Assets/Art/Sprites/Trash/{trashId}.png` + fallback `fruit_peel.png`) và `Assets/Data/GameFeel/` (`GameFeelConfig.asset`, `CameraShakeConfig.asset`, `UIFeedbackConfig.asset`). Nối `LocalGameConfigProvider` & `GameBootstrapper`. Tạo `docs/DEFENSE_CODE_NOTES.md`.
- **Ngày 5 (Kiểm thử `T02`, `T24`):** Unity Test Runner EditMode đạt **20/20 pass xanh** (`BalanceImporterTests` 8, `ConfigProviderContractTests` 4, `LocalTrashSpriteProviderTests` 4, `LogLineTests` 4), xác nhận không ghi đè asset tốt khi Excel lỗi (`T02`), hoán đổi provider độc lập (`T24`) và khớp 100% `docs/schema.postgresql.sql` ↔ `docs/GreenFactory_Balance.xlsx`. Lưu ý: `TrashFactory`/HUD/Kho/Đơn hàng và prefab Visual tách collider sẽ tiếp tục triển khai ở Tuần 3–5.

## Tuần 3 • Nhật ký thực hiện

- **Ngày 1–2 (PR 1, `feat/week3-conveyor-logic`, PR #19, `Refs #3`):**
  - **Domain (`Assets/Scripts/Domain/Conveyor/`):** `WavePhase`, `WaveTickResult`, `WaveStateMachine`, `BaleState`, `BaleTapRejectReason`, `BaleTapResult`, `BaleHealth`, `TrashLifecycleState`, `TrashOwner`, `TrashRuntimeItem`, `WeightedTrashSelector` (0 tham chiếu `UnityEngine`/`GameLog`).
  - **Application (`Assets/Scripts/Application/Runtime/`):** `IClock`, `SimulationClock`, `IRandomSource`, `SeededRandomSource`.
  - **Components (`Assets/Scripts/Components/Conveyor/`):** `ConveyorObjectPool<T>`, `PooledTrashRecord`, `TrashPool`, `BalePool`, `TrashFactory` (chỉ đọc qua `IGameConfigProvider`/`ITrashSpriteProvider`, 0 `ScriptableObject`/`Resources`).
  - **EditMode Tests (`Assets/Tests/EditMode/`):** bổ sung `GreenFactory.Components` vào `GreenFactory.Tests.EditMode.asmdef`; thêm `WaveStateMachineTests`, `BaleHealthTests`, `TrashOwnershipAndPoolTests`, `TrashFactoryTests`, `SimulationClockTests`. Unity Test Runner EditMode đạt **44/44 pass xanh (`0.412s`, 0 lỗi/cảnh báo)**, phủ logic Domain cho `T03`, `T04` cùng `D5` và hợp đồng `T24` (phần playtest `T03` trên máy thật và kéo 2 ngón/Pause `T04` thuộc PR 2; tranh chấp NPC thuộc Tuần 6).
  - **CodeRabbit PR #19 (5 góp ý đã xử lý):** (1) `SimulationClock` lưu nội bộ `_elapsedMs` (`double`) tránh sai số 1 ms khi `RestoreElapsedMs`; (2) `TrashFactory.SpawnBaleLoot` bọc `try/catch` trả lại toàn bộ record đã thuê nếu lỗi giữa batch; (3) `TrashRuntimeItem.TryFinalizeStored` chỉ nhận từ `HeldByPlayer`/`TargetedByWorker` theo SDD Phụ lục C; (4) `WaveStateMachine` cộng dồn `restOvershootSeconds` vào `_spawnIntervalProgress` khi hết `NormalRest`; (5) `WeightedTrashSelector` chặn `totalWeight` không hữu hạn (`NaN`/`Infinity`).

Đã bổ sung [34 hiệu ứng](GAME_FEEL_SPEC.md) và [T16–T22](TEST_PLAN.md) vào kế hoạch. Đã chạy kiểm chứng T01 và GF-29 trên OPPO Reno7 5G; các ca T16–T22 chưa chạy trên thiết bị. Khi kiểm thử, ghi mã GF, preset, máy, độ trễ, tình trạng và bằng chứng vào dòng tuần tương ứng.
