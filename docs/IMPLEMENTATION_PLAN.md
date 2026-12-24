# Green Factory • Kế hoạch triển khai 15 tuần

**Đề tài:** Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory

Một người phát triển với AI hỗ trợ. Mục tiêu là một màn Cái Răng chơi được offline, có tài khoản, lưu cloud, xếp hạng, APK Android đã ký và hồ sơ bảo vệ.

Đọc [SRS](SRS.md), [SDD](SDD.md), [quyết định](DECISIONS.md) và [kiến trúc](UNITY_ARCHITECTURE.md). Dùng [API](API_CONTRACT.md), [UI](UI_SPEC.md) và [test](TEST_PLAN.md) làm tiêu chí bàn giao. Thứ tự thực hiện theo tuần. Đưa lưu cục bộ lên trước boss để thử thu phí và phục hồi ngay khi tích hợp.

Mỗi tuần dự kiến 5 ngày. Hai ngày đầu viết ca thử và logic, hai ngày tiếp theo tích hợp, ngày cuối chạy test, đọc code và ghi bằng chứng. Áp dụng nguyên tắc **code ổn định trước, viết báo cáo sau**: ở ngày 5 hằng tuần chỉ cần chụp ảnh màn hình / quay clip ngắn, ghi số đo và lỗi vào [tiến độ](PROGRESS.md) (và ghi thay đổi thiết kế vào [quyết định](DECISIONS.md)) để làm nguyên liệu sẵn, chưa viết quyển báo cáo vội cho tới khi đóng băng code ở Tuần 14. AI phụ trách code và test có thể tự chạy. Người thực hiện kiểm tra Inspector, thiết bị và giải thích luồng xử lý. Đánh dấu từng bước sau khi kiểm chứng, cập nhật [tiến độ](PROGRESS.md). Từ tuần 2 kế thừa đầu ra tuần trước. Backend có thể bắt đầu khi đã chốt DTO và phiên bản cấu hình.

Áp dụng [đặc tả Game Feel](GAME_FEEL_SPEC.md) theo từng tuần. Ưu tiên P1, đánh giá P2 sau khi đo trên thiết bị.

## Tuần 1 • P0–1 • Nền dự án

- [x] Ngày 1–2 • Kiểm kê Assets và giữ nguyên `.meta` (không làm gãy GUID). Xác nhận hoặc tạo project Unity 6 URP 2D (`6000.3.23f1`) tại gốc repo. — Đã xác nhận Unity `6000.3.23f1` URP 2D, giữ `.meta`/GUID.
  - [x] Cấu hình Android: khóa màn hình ngang (`Landscape`), kiểm tra Safe Area ở tỷ lệ `16:9` và `20:9`, đặt `Player Settings → Android → Other Settings → Write Permission = Internal` theo [D6](DECISIONS.md), chốt Package Name và Minimum/Target API. — Landscape hai chiều (tắt Portrait), package `com.kimgiondev.greenfactory`, Min API 26, Target API tự động (`0`), IL2CPP/ARM64, Write Permission Internal theo báo cáo. Safe Area đã được đo và xác nhận ở Ngày 5 trên **OPPO Reno7 5G** (20:9) và Unity Simulator.
  - [x] Cấu hình Git (loại bỏ bí mật và khóa ký khỏi repo) và khai báo Scripting Define Symbol `GF_VERBOSE` cho Editor và Development Build theo [D5](DECISIONS.md). — `.gitignore` đã loại `Library`, build, `*.apk`, log; repo không có khóa ký/bí mật. Đã bổ sung `GF_VERBOSE;DOTWEEN` cho `Standalone` (Editor), giữ nguyên `Android: GF_VERBOSE;DOTWEEN`.
  - [x] Cài package theo SRS và SDD: URP 2D, Input System, Test Runner, `com.unity.nuget.newtonsoft-json`, và DOTween (giải nén vào `Assets/Plugins/Demigiant`, chạy Setup DOTween). — URP 17.3.0, Input System 1.20.2, Test Framework 1.6.0, Newtonsoft JSON 3.2.2; DOTween tại `Assets/Plugins/Demigiant/DOTween` có `Modules/DOTween.Modules.asmdef`, bật Audio/Physics/Physics2D/Sprites/UI; đã gỡ `com.unity.ide.visualstudio`.
  - [ ] Build nhanh bản thử lên điện thoại Android thật, in và ghi lại `Application.persistentDataPath` để xác nhận đường dẫn `/data/data/<package>/files/`. — Đã build/cài trên máy thật theo báo cáo (Development Build + LZ4); **chưa in `Application.persistentDataPath`**, hoãn xác nhận đường dẫn sang Tuần 7 (`JsonCheckpointStore`) theo ghi chú D6 trong [PROGRESS](PROGRESS.md).
- [x] Ngày 3–4 • Tạo 4 scene: `Bootstrap.unity`, `MainMenu.unity`, `WorldMap.unity` và `Level_CaiRang.unity`. — Đủ 4 scene trong `Assets/Scenes/`, thứ tự build Bootstrap → MainMenu → WorldMap → Level_CaiRang; đã xoá `SampleScene`.
  - [x] Tạo đủ 7 `.asmdef` dưới `Assets/Scripts` đúng chiều phụ thuộc trong [UNITY_ARCHITECTURE](UNITY_ARCHITECTURE.md): `Domain`, `Application`, `Configuration`, `Infrastructure`, `Components`, `Presentation`, `Bootstrap`. — Đúng 7 thư mục/asmdef; `Domain` không tham chiếu và `noEngineReferences: true`. Tham chiếu gói ngoài bổ sung: `Components`/`Presentation` dùng thêm `DOTween.Modules`, `Unity.TextMeshPro`, `Unity.InputSystem`; `Bootstrap` dùng thêm `DOTween.Modules`.
  - [x] Khai báo `GameConfigSnapshot`/`TrashTypeData` bất biến trong Domain (chỉ `trashId`, không `Sprite`), `IGameConfigProvider`/`ITrashSpriteProvider` trong Application và bản Local (`LocalGameConfigProvider`/`LocalTrashSpriteProvider`) trong Configuration; Bootstrap lắp bản Local, `GetSprite` luôn có fallback. — Đã bổ sung tham chiếu `GreenFactory.Application` vào `GreenFactory.Configuration.asmdef`, triển khai đầy đủ Domain/Application/Configuration (fallback runtime 1×1).
  - [x] Viết `GameBootstrapper`, `AnimationBootstrapper` (khởi tạo `DOTween.Init` với `recycleAllByDefault: true`, `useSafeMode: true`, capacity `2000` tweeners / `200` sequences) và `SceneRouter` truyền account scope + `levelId`. — Đã triển khai `AnimationBootstrapper` (kèm reset static khi tắt Domain Reload), `SceneRouter`, `GameBootstrapper` (`DontDestroyOnLoad` singleton), `SceneNavigationButton`.
  - [x] Dựng khung log theo [D5](DECISIONS.md) và [CODING_STANDARDS](CODING_STANDARDS.md): `GameLog` (`[Conditional("GF_VERBOSE")]` cho `D`, giữ `W`/`E` trong release, đặt `StackTraceLogType.None` khi bật `GF_VERBOSE`), `IGameLogger`/`NullLogger`, và viết EditMode unit test cho `LogLine.Format`. — Đã triển khai `LogLine`, `IGameLogger`, `NullLogger`, `GameLog` và `Assets/Tests/EditMode` (`LogLineTests` 4 tests, `LocalTrashSpriteProviderTests` 4 tests): **8/8 pass xanh (0.027s)**, 0 lỗi/cảnh báo Console.
  - [x] Viết `ButtonFeedback` thử nút chuẩn `GF-29` (nhấn 90% trong `0,08s` InQuad, thả về gốc `0,15s` OutBack, hủy chạm trả kích thước, nối `.SetLink(gameObject)`). — Đã triển khai `ButtonFeedback` (GF-29) và `SafeAreaFitter` trong `Presentation`.
- [x] Ngày 5 • Build và cài APK khung lên điện thoại Android thật, chạy ca `T01` (vào và rời `Level_CaiRang` 2 lần, xác nhận 1 bootstrap, không nhân event, không mất liên kết asset, nút `GF-29` nằm trong Safe Area). Chụp ảnh/quay clip ngắn, ghi tên máy, mã build và đường dẫn `persistentDataPath` vào [PROGRESS](PROGRESS.md). — Đã gắn `GameBootstrapper` vào `Bootstrap.unity`, UI khung `SafeArea` + `ButtonFeedback` + `SceneNavigationButton` vào `MainMenu.unity` và `Level_CaiRang.unity`; build APK Development Build (LZ4) và chạy đạt ca `T01` trên **OPPO Reno7 5G** (20:9 đục lỗ) + kiểm tra Simulator. Việc in `Application.persistentDataPath` tiếp tục hoãn sang Tuần 7 (`JsonCheckpointStore`).

## Tuần 2 • P2 • Cấu hình

- [x] Ngày 1–2 • Viết BalanceImporter và BalanceValidator trong Assets/Editor, dùng ExcelDataReader chỉ cho Editor. — Đã cài 4 DLL Editor-only trong `Assets/Editor/Plugins/`, tạo `GreenFactory.Editor.BalanceImporter` (`BalanceExcelReader`, `BalanceValidator`, `BalanceImporter`, 12 lớp Row) và hợp nhất PR 1 vào `main` (`14450e6`).
- [x] Ngày 3–4 • Sinh GameConfig và GameplayRules trong Assets/Data. Liên kết 9 sprite theo mã và kiểm tra cấu hình SQL. Tạo preset Game Feel và nối BalanceImporter → ScriptableObject → `GameConfigSnapshot`; thử fallback sprite. — Đã sinh đủ `GameConfig.asset`, `GameplayRules.asset`, `TrashSpriteCatalog.asset` (9 sprite `Assets/Art/Sprites/Trash/{trashId}.png` + fallback `fruit_peel.png`), và 3 preset `Assets/Data/GameFeel/`; nối `LocalGameConfigProvider` & `GameBootstrapper` trả `GameConfigSnapshot` bất biến 12 bảng và kiểm tra khớp `schema.postgresql.sql`.
- [x] Ngày 5 • Import trên bản sao có lỗi rồi so dữ liệu. T02. Kiểm tra provider trả snapshot và fallback ảnh (T24). — Unity Test Runner EditMode **20/20 pass xanh** (`BalanceImporterTests` 8, `ConfigProviderContractTests` 4, `LocalTrashSpriteProviderTests` 4, `LogLineTests` 4), phủ `T02`, `T24` và đối chiếu khớp 100% `docs/schema.postgresql.sql` ↔ `docs/GreenFactory_Balance.xlsx`; đã tạo `docs/DEFENSE_CODE_NOTES.md`.

## Tuần 3 • P3–4 • Băng chuyền

- [x] Ngày 1–2 • Viết WaveStateMachine, BaleHealth, TrashFactory, TrashPool và BalePool. — Đã hoàn tất PR 1 (`feat/week3-conveyor-logic`, PR #19, `Refs #3`) gồm Domain/Conveyor, Application/Runtime và Components/Conveyor; Unity Test Runner EditMode đạt **44/44 pass xanh (`0.412s`)**, phủ `T03`, `T04`, `D5`, `T24` và xử lý đủ 5 góp ý CodeRabbit.
- [ ] Ngày 3–4 • Dựng hai băng, hố, ba thùng, TrashDragHandler, RobotArmView (`1_3_robot_arm_claw`, `1_4_arm_segment`, `sfx_claw_grab`) và HUDPresenter. Gắn collider, layer và prefab (Visual tách collider). Kiểm tra `HUDPresenter` và các component băng chuyền chỉ đọc qua `IGameConfigProvider`/`ITrashSpriteProvider` (`TrashFactory` đã kiểm chứng ở Ngày 1–2). Gắn GF-01–12 và GF-33, thử T16, T22.
- [ ] Ngày 5 • Chơi một đợt trên điện thoại, ghi video và seed. T03–04.

## Tuần 4 • P5 • Kho

- [ ] Ngày 1–2 • Tạo Inventory, BlockSlot, PressBlockUseCase và lệnh bán, xử lý, chế.
- [ ] Ngày 3–4 • Gắn InventoryPresenter, bảng chi phí và kiểm tra giới hạn theo phase. Kiểm tra Kho chỉ đọc cấu hình qua `IGameConfigProvider`/`ITrashSpriteProvider`. Tạo ICheckpointStore giả để thử lỗi. Gắn GF-15–17 và thử lỗi giao dịch theo T17. Tạo TMP Sprite Asset nhúng `<sprite name="coin">` (`coin.png`) và `<sprite name="eco">` cho `GF-15`; dựng `CoinFlyController` (pool 24 xu, `coin.png`) cho nút **Bán hết** (`GF-17`), cộng tiền ngay khi UseCase chốt.
- [ ] Ngày 5 • So tồn trước và sau từng lệnh. T05.

## Tuần 5 • P5 • Đơn hàng

- [ ] Ngày 1–2 • Tạo OrderFactory, OrderBoard và DeliverOrderUseCase. Lưu ID, thưởng và bộ đếm.
- [ ] Ngày 3–4 • Dựng panel ba ô, đổi đơn, khóa khi hết nghỉ. Kiểm tra Đơn hàng chỉ đọc cấu hình qua `IGameConfigProvider`/`ITrashSpriteProvider`. Kiểm tra thưởng sau phí ở hệ số 1 là 57 và 77. Gắn GF-13–15, thử đóng panel theo T17.
- [ ] Ngày 5 • Giao và đổi khi sát mốc hết nghỉ; chạy thử mô phỏng Monte Carlo cân bằng, kiểm tra định dạng CSV. T06, T23 (chạy thử).

## Tuần 6 • P6 • NPC và nâng cấp

- [ ] Ngày 1–2 • Viết WorkerStateMachine, TargetSelector, PurchaseUpgradeUseCase.
- [ ] Ngày 3–4 • Gắn NPC, shop, chọn nhóm, nâng tốc độ NPC, giảm tốc độ băng chuyền (`conveyor_control`) và dung lượng kho. Dùng chung thao tác giành quyền với người chơi. Gắn GF-18–20 và hoàn tất T17.
- [ ] Ngày 5 • Thử tranh món, đầy kho, bấm mua kép. T04, T07.

## Tuần 7 • P8 • Lưu cục bộ

- [ ] Ngày 1–2 • Tạo CheckpointDto, JsonCheckpointStore, file tạm và bản dự phòng theo tài khoản. Dùng `Newtonsoft.Json` để serialize `Dictionary<string, int>`, lưu trong `Application.persistentDataPath` (Internal) và tách tệp refresh token riêng khỏi `checkpoint`.
- [ ] Ngày 3–4 • Thay store giả, nối lưu đầu đợt và sau giao dịch. Gắn menu tiếp tục và Pause. Nối công tắc rung, Pause và thu hồi hiệu ứng theo T20–21.
- [ ] Ngày 5 • Ngắt ghi, tải lại và so kho, đơn, NPC. T08.

## Tuần 8 • P7 • Boss

- [ ] Ngày 1–2 • Viết BossAttempt, BaleVerdict và BossClock. Lưu phí trước đếm ngược.
- [ ] Ngày 3–4 • Gắn xác nhận, HUD boss, vật phẩm, xử lý đợt cuối và thoát ứng dụng. Khi dùng Neutralizer trong `BossCountdown`, giữ `canceledBales = 0` (trừ 30 HP + Choáng 12s) và vẫn xả đợt 1 bình thường. Gắn GF-21–25 và thử T18 khi đếm ngược.
- [ ] Ngày 5 • Thử toàn bộ tình huống thu phí và hủy kiện. T09.

## Tuần 9 • P7–8 • Hoàn thành offline

- [ ] Ngày 1–2 • Tạo ResultEvaluator, tính sao, reset và giữ lịch sử. Nối map, kết quả, cài đặt.
- [ ] Ngày 3–4 • Chơi từ đầu đến thắng. Ghi số đợt đạt 300 vàng, điểm vào boss, tỷ lệ mua NPC, nâng cấp và đạt ba sao. Gắn GF-26–27, GF-29–30 và hoàn tất T18.
- [ ] Ngày 5 • Đo kiểm chứng mốc nghỉ 16 giây và hệ số tốc độ băng trên điện thoại Android; chạy đầy đủ mô phỏng Monte Carlo 5.000 lượt, xuất CSV và ghi quyết định cân bằng. T10, T14, T23.

## Tuần 10 • P9 • API và Identity

- [ ] Ngày 1–2 • Tạo backend/src/GreenFactory.Api và backend/tests/GreenFactory.Tests. Migration Identity GUID rồi schema ứng dụng.
- [ ] Ngày 3–4 • Viết AuthController, AuthService, UserSessionRepository, JwtOptions. Cấu hình Docker, health và môi trường thử.
- [ ] Ngày 5 • Chạy migration trên DB trống và thử phiên đồng thời. T11.

## Tuần 11 • P9 • Cloud và hạng

- [ ] Ngày 1–2 • Tạo SaveService, ResultValidationService, repository và controller theo API_CONTRACT.
- [ ] Ngày 3–4 • Nối UnityWebRequest, outbox, chọn bản lưu, đăng nhập khách và bảng hạng. Thử môi trường Render và Neon. Gắn trạng thái chờ và toast GF-31, thử mất mạng.
- [ ] Ngày 5 • Ngắt mạng trước và sau ghi, thử hai thiết bị. T12–13.

## Tuần 12 • P10 • Trải nghiệm

- [ ] Ngày 1–2 • Đối chiếu asset, hoàn thiện HUD, font, tutorial, intro bỏ qua và menu.
- [ ] Ngày 3–4 • Gắn hiệu ứng theo DOTween, kiểm tra pool, trạng thái khóa, rung và cài đặt âm lượng. Hoàn thiện GF-31, thử P2 gồm GF-04, 06, 14, 19, 28, 32, 34 khi P1 đạt. Chạy T19–20.
- [ ] Ngày 5 • Chơi lần đầu và lần thứ hai ở hai tỷ lệ màn hình. T14.

## Tuần 13 • P10 • Tối ưu

- [ ] Ngày 1–2 • Đo Profiler trên thiết bị thật, tìm GC và callback còn lại. Bật vòng đệm ghi log ra `Application.persistentDataPath` (giới hạn dung lượng, xoay vòng tệp) tránh mất dòng Logcat trên máy thật; dùng build `QA` có `GF_VERBOSE` khi đo gần release.
- [ ] Ngày 3–4 • Sửa theo số đo, đo lại cùng seed. Thử mạng ngoài, API nguội và lỗi đồng bộ. Đo T21–22 trước và sau tối ưu.
- [ ] Ngày 5 • Lưu bảng đo và danh sách lỗi theo mức độ. T15.

## Giai đoạn bổ sung • Camera AI (Rác tự tạo) • Tuần 11–13

Triển khai theo [D8](DECISIONS.md) **sau khi hoàn tất lõi offline (Tuần 1–9) và Backend cơ bản (Tuần 10–11)** để không ảnh hưởng tiến độ lõi Cái Răng, chế độ Ranked, thông số `cai_rang_v3_3` và cấu trúc 7 `.asmdef`. **Mốc cắt rủi ro:** nếu hết Tuần 11 lõi Backend và Cloud chưa chạy ổn định, chuyển Camera AI sang Hướng phát triển tương lai (tương tự OTA) để bảo vệ tiến độ viết báo cáo Tuần 14–15:

- [ ] Tuần 11 (cuối tuần) • Backend dữ liệu & cấu hình: bổ sung migration EF Core cho bảng `"UserCustomTrash"` và `"UserAiDailyQuota"` (PascalCase); cấu hình API Key Gemini, Cloudflare Workers AI, Supabase Storage qua `dotnet user-secrets` (dev) và `Environment Variables` (Render).
- [ ] Tuần 12 • Backend pipeline 4 bước & API: triển khai `CustomTrashController` (`GET/POST /api/v1/me/custom-trash`, `DELETE /api/v1/me/custom-trash/{id}`), `CustomTrashService` (kiểm tra `<= 2 MB`, `< 5` món, `< 10` lượt/ngày; Gemini `gemini-3.5-flash-lite` + fallback `gemini-3.6-flash`/`gemini-3.8-flash` với `responseSchema`; Cloudflare `flux-1-schnell`; `SixLabors.ImageSharp` 4.0 BFS xóa nền → Auto-Crop → 32×32 → Indexed PNG 8-bit `HexadecatreeQuantizer`, `MaxColors = 32`, `Dither = null`; upload/xóa đồng bộ Supabase Storage) và mã lỗi `NOT_TRASH`, `UNSAFE_IMAGE`, `CUSTOM_TRASH_LIMIT_REACHED`, `DAILY_LIMIT_REACHED`, `AI_BUSY`. Chạy test Backend `T26–T29`.
- [ ] Tuần 13 • Unity Client, UI Free Play & ngoại tuyến: tích hợp `NativeCamera`/`NativeGallery` (nén JPG `<= 512 px`), `CustomTrashCacheStore` (`Application.persistentDataPath`) và `CompositeTrashSpriteProvider` (`Texture2D.LoadImage`, `FilterMode.Point`, PPU 32) tại `Infrastructure` qua `ITrashSpriteProvider`; dựng danh sách 5 ô, trạng thái chờ AI, popup **Xong / Xóa**, tách hẳn Free Play (20%/80%) khỏi Ranked và khóa nút khi offline (*"Cần kết nối mạng"*). Chạy kiểm thử hồi quy `T25`, `T29`, `T30`.

## Tuần 14 • P11 • Bản ứng viên

- [ ] Ngày 1–2 • Đóng phiên bản (`code freeze`), kiểm tra quyền tài nguyên, ký APK, cài sạch và chạy hồi quy T01–T24 (+ T25–T30 nếu triển khai Camera AI); xử lý lỗi chặn (nếu có) và ghi mã build cùng kết quả thử độc lập.
- [ ] Ngày 3 • Chuẩn bị hướng dẫn, ảnh, video demo thật và bản nháp itch.io (chỉ phát hành khi chủ dự án yêu cầu); tổng hợp đủ bảng số đo (`T15`, `T21`, `T22`).
- [ ] Ngày 4–5 • Kéo template `CTU-Thesis-Template` (Typst), xuất các sơ đồ Mermaid/StarUML sang ảnh nét cao và viết xong **Chương 1 (Tổng quan & Khảo sát liên quan)** + **Chương 2 (Cơ sở lý thuyết & Mô hình hóa)**.

## Tuần 15 • P11 • Dự phòng và bảo vệ

- [ ] Ngày 1–2 • Biên tập **Chương Phân tích (`SRS`)**, **Chương Thiết kế (`SDD`, `UNITY_ARCHITECTURE`, `API_CONTRACT`, `schema.postgresql.sql`)**, **Chương Thực nghiệm & Kết quả** (ảnh APK thật + số đo + `T01–T24`, `+ T25–T30 nếu triển khai Camera AI`) và Kết luận; gửi GVHD góp ý.
- [ ] Ngày 3–4 • Chỉnh sửa quyển báo cáo theo góp ý của GVHD, đối chiếu SRS và kiểm tra format PDF; làm slide và diễn tập demo offline lẫn online.
- [ ] Ngày 5 • Lưu bản báo cáo cuối, APK và toàn bộ bằng chứng bảo vệ, dành thời gian dự phòng.

## Mở rộng tùy chọn • OTA (không tính vào MVP)

Chỉ làm sau khi lõi Tuần 1–10 đạt, dự kiến Tuần 11–13 nếu còn thời gian hoặc ghi vào Hướng phát triển tương lai. Không thêm bảng DB Admin, không đổi hợp đồng `cai_rang_v3_3`, không sửa 7 `.asmdef`.

- [ ] Viết `RemoteConfigProvider`/`RemoteTrashSpriteProvider` trong Infrastructure: tải JSON/PNG có phiên bản, kiểm tra hash, cache tại `Application.persistentDataPath`, giữ bản Local làm dự phòng.
- [ ] Đổi lắp ráp tại Bootstrap sang provider Remote; giữ nguyên `IGameConfigProvider`/`ITrashSpriteProvider` và code gameplay.
- [ ] Thử gói lỗi, thiếu ảnh, mất mạng; xác nhận `GetSprite` trả fallback và phiên đang chơi không hỏng.
