# Sổ tay giải thích code khi bảo vệ • Green Factory (Tuần 1–2)

Tài liệu tổng hợp các đoạn code trọng tâm từ Tuần 1 đến Tuần 2 để đọc hiểu nhanh và trả lời câu hỏi hội đồng bảo vệ luận văn.

---

## Tuần 1 • Nền dự án, Logging, Bootstrap & UI Safe Area

### 1. Logging 0-GC ở Release & Pure Domain Formatter (`GameLog` & `LogLine`)

- **File tham chiếu:**
  - [GameLog.cs](file:///d:/DHCT/LuanVanTotNghiep/GreenFactory/Assets/Scripts/Application/Logging/GameLog.cs#L12-L33)
  - [LogLine.cs](file:///d:/DHCT/LuanVanTotNghiep/GreenFactory/Assets/Scripts/Domain/Logging/LogLine.cs#L6-L31)
- **Cơ chế cốt lõi:**
  - `GameLog.D(...)` và `GameLog.ConfigureStackTraceForVerbose()` gắn `[Conditional("GF_VERBOSE")]`: khi build Release không định nghĩa `GF_VERBOSE`, trình biên dịch C# **loại bỏ hoàn toàn lời gọi** tại call-site (0-GC, không cấp phát chuỗi).
  - `GameLog.W(...)` và `GameLog.E(...)` **không** gắn `[Conditional]` nên vẫn giữ lại trong bản Release để ghi nhận cảnh báo và lỗi thực tế.
  - `ConfigureStackTraceForVerbose()` đặt `StackTraceLogType.None` cho `LogType.Log` và `LogType.Warning` khi bật `GF_VERBOSE` để tránh nặng Logcat trên Android.
  - `LogLine.Format(tag, evt, data)` nằm ở tầng `Domain` (`noEngineReferences: true`), làm sạch xuống dòng (`\r\n`, `\r`, `\n`) thành 1 dòng ASCII duy nhất `[GF][tag] evt=...` — dễ viết EditMode unit test (`LogLineTests`) mà không cần khởi tạo Unity Engine.
- **Câu hỏi hội đồng hay hỏi:**
  1. *Tại sao không dùng `if (isDebug) Debug.Log(...)` mà lại dùng `[Conditional("GF_VERBOSE")]`?*
  2. *Tại sao tách `LogLine.Format` xuống tầng `Domain`?*
- **Cách trả lời ngắn gọn, trúng ý:**
  1. Nếu dùng `if (isDebug)`, các phép nối chuỗi / boxing ở tham số truyền vào vẫn được thực thi và tạo rác bộ nhớ (GC) trên mobile. `[Conditional("GF_VERBOSE")]` giúp compiler xóa sạch cả lời gọi lẫn biểu thức tham số trong bản Release.
  2. Để tách biệt logic định dạng chuỗi thuần C# khỏi `UnityEngine.Debug`, giúp test tự động nhanh trong EditMode và giữ đúng nguyên tắc `Domain` không phụ thuộc engine.

---

### 2. Singleton `DontDestroyOnLoad` & Khởi tạo DOTween an toàn (`GameBootstrapper` & `AnimationBootstrapper`)

- **File tham chiếu:**
  - [GameBootstrapper.cs](file:///d:/DHCT/LuanVanTotNghiep/GreenFactory/Assets/Scripts/Bootstrap/GameBootstrapper.cs#L15-L90)
  - [AnimationBootstrapper.cs](file:///d:/DHCT/LuanVanTotNghiep/GreenFactory/Assets/Scripts/Bootstrap/AnimationBootstrapper.cs#L9-L40)
- **Cơ chế cốt lõi:**
  - `GameBootstrapper.Awake()` kiểm tra `if (Instance != null && Instance != this) { Destroy(gameObject); return; }`, sau đó gán `Instance = this` và `DontDestroyOnLoad(gameObject)` để đảm bảo chỉ có **1 instance duy nhất** tồn tại xuyên suốt khi chuyển scene (đã kiểm chứng bằng `T01` trên OPPO Reno7 5G).
  - `OnDestroy()` hủy và giải phóng `CancellationTokenSource` (`_cts.Cancel(); _cts.Dispose();`) để tránh rò rỉ task bất đồng bộ khi thoát.
  - `AnimationBootstrapper.Initialize()` gọi `DOTween.Init(recycleAllByDefault: true, useSafeMode: true, logBehaviour: LogBehaviour.ErrorsOnly).SetCapacity(2000, 200)` một lần duy nhất nhờ cờ `_isInitialized`.
  - `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` reset `_isInitialized = false` khi bật **Enter Play Mode Settings (tắt Domain Reload)** trong Unity Editor.
- **Câu hỏi hội đồng hay hỏi:**
  1. *Nếu người chơi quay lại scene `Bootstrap` hoặc load lại scene, làm sao tránh nhân đôi `GameBootstrapper` và `[DOTween]`?*
  2. *Tại sao cần `SubsystemRegistration` trong `AnimationBootstrapper`?*
- **Cách trả lời ngắn gọn, trúng ý:**
  1. `GameBootstrapper` dùng mẫu Singleton tự hủy bản sao trong `Awake()` trước khi gọi `DontDestroyOnLoad`, và `AnimationBootstrapper` chặn khởi tạo lại qua cờ `_isInitialized`.
  2. Khi tắt Domain Reload trong Unity Editor để vào Play Mode nhanh, biến `static` không tự reset. `SubsystemRegistration` đảm bảo `_isInitialized` được đưa về `false` mỗi lần Play, tránh bỏ qua `DOTween.Init`.

---

### 3. Game Feel nút bấm `GF-29` & Safe Area 0-GC (`ButtonFeedback` & `SafeAreaFitter`)

- **File tham chiếu:**
  - [ButtonFeedback.cs](file:///d:/DHCT/LuanVanTotNghiep/GreenFactory/Assets/Scripts/Presentation/GameFeel/ButtonFeedback.cs#L11-L100)
  - [SafeAreaFitter.cs](file:///d:/DHCT/LuanVanTotNghiep/GreenFactory/Assets/Scripts/Presentation/UI/SafeAreaFitter.cs#L9-L67)
- **Cơ chế cốt lõi:**
  - `ButtonFeedback` thực thi chuẩn `GF-29`: nhấn (`OnPointerDown`) thu nhỏ về `0.9f` trong `0.08s` (`Ease.InQuad`); thả/hủy/rời nút (`OnPointerUp` / `OnPointerExit` / `OnCancel`) trả về `_originalScale` trong `0.15s` (`Ease.OutBack`).
  - Tween gắn `.SetUpdate(true)` (chạy cả khi `Time.timeScale == 0` lúc Pause), `.SetLink(gameObject)` (tự hủy tween nếu GameObject bị Destroy) và `.OnKill(() => _scaleTween = null)`. `OnDisable()` cũng kill tween và trả scale gốc ngay.
  - `SafeAreaFitter.ApplyIfChanged()` lưu cache `_lastSafeArea`, `_lastWidth`, `_lastHeight`, `_lastOrientation`. Trong `Update()`, nếu thông số màn hình không đổi thì `return` ngay → **0-GC mỗi frame**, chỉ tính lại `anchorMin`/`anchorMax` khi xoay màn hình hoặc đổi độ phân giải (né camera đục lỗ 20:9).
- **Câu hỏi hội đồng hay hỏi:**
  1. *Tại sao `ButtonFeedback` phải gọi `.SetUpdate(true)` và `.SetLink(gameObject)`?*
  2. *Gọi `SafeAreaFitter` trong `Update()` có gây tốn hiệu năng / sinh rác bộ nhớ (GC) không?*
- **Cách trả lời ngắn gọn, trúng ý:**
  1. `.SetUpdate(true)` giúp nút trong menu Pause vẫn nảy bình thường khi game đang dừng (`timeScale = 0`). `.SetLink(gameObject)` ngăn lỗi MissingReferenceException khi panel bị hủy giữa lúc tween đang chạy.
  2. Không sinh GC vì không cấp phát object mới; hàm kiểm tra 4 biến struct/int cache trước, chỉ tính `Vector2` và gán anchor khi `Screen.safeArea` hoặc kích thước màn hình thực sự thay đổi.

---

## Tuần 2 • Pipeline Excel → ScriptableObject & Contract Provider

### 4. Nhập & kiểm định dữ liệu cân bằng từ Excel (`BalanceExcelReader`, `BalanceValidator`, `BalanceImporter`)

- **File tham chiếu:**
  - [BalanceExcelReader.cs](file:///d:/DHCT/LuanVanTotNghiep/GreenFactory/Assets/Editor/BalanceImporter/BalanceExcelReader.cs#L14-L60)
  - [BalanceValidator.cs](file:///d:/DHCT/LuanVanTotNghiep/GreenFactory/Assets/Editor/BalanceImporter/BalanceValidator.cs#L9-L50)
  - [BalanceImporter.cs](file:///d:/DHCT/LuanVanTotNghiep/GreenFactory/Assets/Editor/BalanceImporter/BalanceImporter.cs#L13-L52)
- **Cơ chế cốt lõi:**
  - Đặt trong `Assets/Editor/BalanceImporter` (`includePlatforms: ["Editor"]`) cùng các DLL `ExcelDataReader` trong `Assets/Editor/Plugins/` → **tuyệt đối không đóng gói vào APK**, chỉ chạy trên Unity Editor.
  - `BalanceExcelReader` đăng ký `CodePagesEncodingProvider.Instance` 1 lần, mở file với `FileShare.ReadWrite` (đọc được ngay cả khi đang mở Excel), kiểm tra đủ 12 sheet & đúng tên header dòng 1 (`StringComparer.Ordinal`), lưu `RowNumber` gốc (1-indexed) và parse số theo `CultureInfo.InvariantCulture`.
  - `BalanceValidator` kiểm tra toàn bộ ràng buộc: trùng khóa đơn/ghép trên 12 bảng, khóa ngoại (`Levels → Waves/Bosses/OrderBoards/Scoring`, `TrashPools → TrashTypes`, `OrderPools → OrderTemplates → OrderLines`), enum hợp lệ, `weight >= 0` & tổng `weight` mỗi pool `> 0`, `min <= max`, và miền giá trị (`conveyorSpeedMultiplier` trong `(0, 1]`).
  - `BalanceImporter.ImportToAsset(...)` chỉ ghi đè `GameConfigAsset` khi `result.IsSuccess == true`; nếu có bất kỳ lỗi nào thì báo `[SheetName:row N]` và **giữ nguyên asset tốt hiện có** (đáp ứng `T02`).
- **Câu hỏi hội đồng hay hỏi:**
  1. *Tại sao không đọc trực tiếp file `.xlsx` lúc runtime trên điện thoại?*
  2. *Nếu file Excel bị nhập sai (ví dụ `weight < 0` hoặc thiếu pool), hệ thống xử lý thế nào?*
- **Cách trả lời ngắn gọn, trúng ý:**
  1. Đọc `.xlsx` runtime cần kéo `ExcelDataReader` + `System.Data` + `CodePages` vào APK làm tăng dung lượng, tốn CPU/GC khi khởi động và khó kiểm soát lỗi. Chuyển sang `ScriptableObject` lúc Editor giúp runtime đọc tức thì và an toàn.
  2. `BalanceValidator` chặn ngay ở bước kiểm định, báo chính xác tên sheet, số dòng và cột lỗi ra Console, đồng thời không ghi đè `Assets/Data/GameConfig.asset` để tránh làm hỏng bản cấu hình đang chạy tốt.

---

### 5. Tách Domain thuần, Provider bất biến & Đối chiếu SQL (`GameConfigAsset`, `LocalGameConfigProvider`, `LocalTrashSpriteProvider`, `ConfigProviderContractTests`)

- **File tham chiếu:**
  - `Assets/Scripts/Configuration/ScriptableObjects/GameConfigAsset.cs` (`ToSnapshot`)
  - [LocalGameConfigProvider.cs](file:///d:/DHCT/LuanVanTotNghiep/GreenFactory/Assets/Scripts/Configuration/Providers/LocalGameConfigProvider.cs#L12-L44)
  - [LocalTrashSpriteProvider.cs](file:///d:/DHCT/LuanVanTotNghiep/GreenFactory/Assets/Scripts/Configuration/Providers/LocalTrashSpriteProvider.cs#L11-L70)
  - `Assets/Tests/EditMode/ConfigProviderContractTests.cs`
- **Cơ chế cốt lõi:**
  - Tầng `Domain` (`GameConfigSnapshot`, `TrashTypeData`, ...) giữ `noEngineReferences: true`, chỉ lưu `trashId` dạng `string`, **không** chứa `UnityEngine.Sprite`.
  - `GameConfigAsset.ToSnapshot(GameplayRulesAsset)` chuyển đổi dữ liệu ScriptableObject thành `GameConfigSnapshot` bất biến (`IReadOnlyList` / `IReadOnlyDictionary`, tra cứu `StringComparer.Ordinal`).
  - `LocalGameConfigProvider` và `LocalTrashSpriteProvider` cài đặt interface ở `Application` (`IGameConfigProvider`, `ITrashSpriteProvider`). Nhờ tách interface, sau này có thể thay bằng `RemoteGameConfigProvider` (OTA) hoặc `CompositeTrashSpriteProvider` (Camera AI — D8) mà **không cần sửa** logic gameplay tiêu thụ (`T24`).
  - `LocalTrashSpriteProvider.GetFallbackSprite()` đảm bảo **không bao giờ trả về `null`**: ưu tiên `_configuredFallback` trong catalog, nếu thiếu thì tự tạo texture `1×1` runtime (`HideFlags.HideAndDontSave`).
  - `ConfigProviderContractTests` tự động đối chiếu thông số `cai_rang_v3_3` (`LevelId = 'cai_rang'`, `MaxDurationMs = 120000`, `MaxScore = 1000`, mốc sao `0/700/900`) giữa `docs/schema.postgresql.sql` và `docs/GreenFactory_Balance.xlsx`.
- **Câu hỏi hội đồng hay hỏi:**
  1. *Tại sao không cho `GameConfigSnapshot` giữ luôn `Sprite` để tiện dùng?*
  2. *Làm sao đảm bảo thông số cân bằng trên client (Excel/Unity) khớp với Backend (PostgreSQL)?*
- **Cách trả lời ngắn gọn, trúng ý:**
  1. Để giữ tầng `Domain` thuần C# không phụ thuộc `UnityEngine`, có thể chạy unit test độc lập và dễ mở rộng sang nguồn ảnh động (như Camera AI lưu cache ở `Infrastructure`) qua `ITrashSpriteProvider`.
  2. Có EditMode test (`ConfigProviderContractTests`) đọc trực tiếp cả `schema.postgresql.sql` và `GreenFactory_Balance.xlsx` để kiểm tra chéo 100% các mốc điểm, thời gian và `configVersion` mỗi lần chạy test.
