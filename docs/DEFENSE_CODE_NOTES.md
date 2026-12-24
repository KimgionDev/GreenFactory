# Sổ tay giải thích code khi bảo vệ • Green Factory

Tài liệu tổng hợp các đoạn code trọng tâm theo từng tuần để đọc hiểu nhanh và trả lời câu hỏi hội đồng bảo vệ luận văn.

---

## Tuần 1 • Nền dự án, Logging, Bootstrap & UI Safe Area

### 1. Logging 0-GC ở Release & Pure Domain Formatter (`GameLog` & `LogLine`)

- **File tham chiếu:**
  - [GameLog.cs](../Assets/Scripts/Application/Logging/GameLog.cs#L12-L33)
  - [LogLine.cs](../Assets/Scripts/Domain/Logging/LogLine.cs#L6-L31)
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
  - [GameBootstrapper.cs](../Assets/Scripts/Bootstrap/GameBootstrapper.cs#L15-L90)
  - [AnimationBootstrapper.cs](../Assets/Scripts/Bootstrap/AnimationBootstrapper.cs#L9-L40)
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
  - [ButtonFeedback.cs](../Assets/Scripts/Presentation/GameFeel/ButtonFeedback.cs#L11-L100)
  - [SafeAreaFitter.cs](../Assets/Scripts/Presentation/UI/SafeAreaFitter.cs#L9-L67)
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
  - [BalanceExcelReader.cs](../Assets/Editor/BalanceImporter/BalanceExcelReader.cs#L14-L60)
  - [BalanceValidator.cs](../Assets/Editor/BalanceImporter/BalanceValidator.cs#L9-L50)
  - [BalanceImporter.cs](../Assets/Editor/BalanceImporter/BalanceImporter.cs#L13-L52)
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
  - [GameConfigAsset.cs](../Assets/Scripts/Configuration/ScriptableObjects/GameConfigAsset.cs) (`ToSnapshot`)
  - [LocalGameConfigProvider.cs](../Assets/Scripts/Configuration/Providers/LocalGameConfigProvider.cs#L12-L44)
  - [LocalTrashSpriteProvider.cs](../Assets/Scripts/Configuration/Providers/LocalTrashSpriteProvider.cs#L11-L70)
  - [ConfigProviderContractTests.cs](../Assets/Tests/EditMode/ConfigProviderContractTests.cs)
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

---

## Tuần 3 • PR 1 (Băng chuyền & Lõi mô phỏng)

### 6. Máy trạng thái xả đợt & chuẩn hóa tiến độ sinh kiện (`WaveStateMachine.cs`)

- **File tham chiếu:**
  - [WaveStateMachine.cs](../Assets/Scripts/Domain/Conveyor/WaveStateMachine.cs)
- **Cơ chế cốt lõi:**
  - FSM 3 pha rõ ràng: `NormalBurst → Drain → NormalRest` (và lặp lại), tách biệt hoàn toàn khỏi `MonoBehaviour`/Coroutine để chạy thuần C# trong `Domain`.
  - `_spawnIntervalProgress` được chuẩn hóa trong `[0..1)` thay vì đếm giây thô: khi người chơi nâng cấp `conveyor_control` làm đổi tốc độ băng chuyền ngay giữa đợt, tiến độ sinh kiện vẫn chuyển tiếp mượt mà không bị nhảy cóc hay trễ nhịp.
  - Khi `NormalRest` kết thúc, phần thời gian dư (`restOvershootSeconds`) được cộng dồn vào `_spawnIntervalProgress` ngay lúc `StartNormalBurst()`, đảm bảo tổng số kiện sinh ra không bị mất khi `deltaSeconds` lớn hơn phần nghỉ còn lại.
  - `ClampTrashSpawnProgress` giới hạn tiến độ sinh rác tối đa `<= 0.70`, đảm bảo thời gian tối thiểu để rác trôi tới hố đạt `>= 5.25s / 5.83s / 6.56s` tùy cấp tốc độ.
- **Câu hỏi hội đồng hay hỏi:**
  1. *Tại sao không đếm thời gian sinh kiện bằng giây thô mà phải chuẩn hóa `_spawnIntervalProgress` trong `[0..1)`?*
  2. *Phần `restOvershootSeconds` giải quyết vấn đề gì khi `NormalRest` kết thúc?*
- **Cách trả lời ngắn gọn, trúng ý:**
  1. Khi người chơi nâng cấp `conveyor_control` giữa đợt làm đổi `EffectiveSpawnIntervalSeconds`, tiến độ chuẩn hóa giúp nhịp sinh kiện chuyển tiếp mượt mà theo tỷ lệ đã đi qua mà không bị nhảy cóc hay trễ nhịp.
  2. Khi `deltaSeconds` của frame lớn hơn `RemainingRestSeconds`, phần thời gian dư (`restOvershootSeconds`) được cộng dồn vào `_spawnIntervalProgress` của pha `NormalBurst` mới, đảm bảo tổng số kiện sinh ra không bị thiếu hụt khi tích lũy theo nhiều frame.

---

### 7. Object Pool định danh theo tham chiếu & khóa Lease chống callback mồ côi (`ConveyorObjectPool<T>.cs`, `TrashPool.cs`, `BalePool.cs`)

- **File tham chiếu:**
  - [ConveyorObjectPool.cs](../Assets/Scripts/Components/Conveyor/ConveyorObjectPool.cs)
  - [TrashPool.cs](../Assets/Scripts/Components/Conveyor/TrashPool.cs)
  - [BalePool.cs](../Assets/Scripts/Components/Conveyor/BalePool.cs)
- **Cơ chế cốt lõi:**
  - Dùng `ReferenceEqualityComparer` và `_activeLeases` để cấp `LeaseId` mới mỗi lần `Rent()`.
  - `IsLeaseValid(item, leaseId)` chặn đứng mọi callback trễ (ví dụ DOTween `OnComplete` hoặc va chạm trễ) tác động lên object đã bị trả về pool hoặc đã được tái sử dụng cho lượt mới.
  - `Release()` có tính **idempotent** (trả nhiều lần không lỗi) và gọi `ResetForPool()` ngay trong `onBeforeReturn` để xóa sạch `ItemId`/`BaleId` và trạng thái cũ ngay khi thu hồi.
- **Câu hỏi hội đồng hay hỏi:**
  1. *Tại sao phải dùng `LeaseId` kết hợp `ReferenceEqualityComparer` trong `ConveyorObjectPool<T>`?*
  2. *Tại sao `Release()` phải idempotent và reset dữ liệu ngay trong `onBeforeReturn`?*
- **Cách trả lời ngắn gọn, trúng ý:**
  1. Một đối tượng vừa trả về pool có thể được `Rent()` lại ngay cho lượt mới; nếu callback trễ (như tween hoặc va chạm cũ) chỉ giữ tham chiếu object thì sẽ tác động nhầm vào lượt mới. `IsLeaseValid(item, leaseId)` chặn đứng callback mồ côi này.
  2. Để tránh lỗi double-release làm hỏng hàng đợi pool và đảm bảo mọi trường (`ItemId`, `BaleId`, `State`) được xóa sạch ngay khi thu hồi, không rò rỉ trạng thái cũ.

---

### 8. Khóa chủ sở hữu đơn & chuyển trạng thái chặt theo SDD (`TrashRuntimeItem.cs`, `BaleHealth.cs`)

- **File tham chiếu:**
  - [TrashRuntimeItem.cs](../Assets/Scripts/Domain/Conveyor/TrashRuntimeItem.cs)
  - [BaleHealth.cs](../Assets/Scripts/Domain/Conveyor/BaleHealth.cs)
- **Cơ chế cốt lõi:**
  - `TrashRuntimeItem` thực thi khóa chủ sở hữu đơn (`TrashOwner`: Player vs Worker) qua `TryClaim(...)`, ngăn tình huống người chơi và tay máy NPC cùng nhặt một món rác.
  - Chuyển trạng thái tuân thủ chặt SDD Phụ lục C: `TryFinalizeFallen()` chỉ cho phép từ `OnConveyor -> Fallen` (rác đang được giữ hoặc nhắm tới không thể rơi xuống hố); `TryFinalizeStored()` chỉ cho phép từ `HeldByPlayer | TargetedByWorker -> Stored`; `MarkWrongDrop()` bỏ qua nếu món rác đã ở trạng thái kết thúc (`Stored`/`Fallen`).
  - `BaleHealth` quản lý số lần chạm (`CurrentTaps / MaxTaps`) và trả về `BaleTapResult` kèm `BaleTapRejectReason` rõ ràng.
- **Câu hỏi hội đồng hay hỏi:**
  1. *Làm sao ngăn người chơi và tay máy NPC cùng nhặt một món rác trên băng chuyền?*
  2. *Tại sao `TryFinalizeFallen()` và `TryFinalizeStored()` phải kiểm tra chặt trạng thái nguồn?*
- **Cách trả lời ngắn gọn, trúng ý:**
  1. `TrashRuntimeItem.TryClaim(TrashOwner)` dùng khóa chủ sở hữu đơn: ai giành quyền trước thì `State` chuyển sang `HeldByPlayer` hoặc `TargetedByWorker`, bên còn lại bị từ chối ngay.
  2. Để tuân thủ đúng máy trạng thái SDD Phụ lục C: rác đang được giữ hoặc nhắm tới đã rời băng chuyền nên không thể rơi xuống hố (`OnConveyor -> Fallen`), và rác chưa từng được giữ/nhắm tới không thể tự động vào kho (`HeldByPlayer | TargetedByWorker -> Stored`).

---

### 9. Factory chỉ đọc qua Provider & Rollback khi lỗi giữa batch (`TrashFactory.cs`, `WeightedTrashSelector.cs`)

- **File tham chiếu:**
  - [TrashFactory.cs](../Assets/Scripts/Components/Conveyor/TrashFactory.cs)
  - [WeightedTrashSelector.cs](../Assets/Scripts/Domain/Conveyor/WeightedTrashSelector.cs)
- **Cơ chế cốt lõi:**
  - `TrashFactory` chỉ phụ thuộc `IGameConfigProvider` và `ITrashSpriteProvider` (tuân thủ D7 và hợp đồng `T24`), không đụng trực tiếp `ScriptableObject` hay `Resources.Load`.
  - Trong `SpawnBaleLoot`, vòng lặp thuê rác từ `TrashPool` được bọc `try / catch`: nếu có ngoại lệ ở giữa batch, toàn bộ `PooledTrashRecord` đã thuê trước đó được gọi `_trashPool.Release(...)` hoàn trả sạch sẽ trước khi `throw;` (đảm bảo `ActiveCount == 0`, không rò rỉ pool).
  - `WeightedTrashSelector` kiểm tra `totalWeight` phải hữu hạn và dương (`!double.IsNaN`, `!double.IsInfinity`, `> 0.0`) để chặn lỗi tràn số `1e308`.
- **Câu hỏi hội đồng hay hỏi:**
  1. *Nếu `SpawnBaleLoot` bị lỗi ở giữa vòng lặp sau khi đã thuê vài món rác từ `TrashPool` thì xử lý thế nào?*
  2. *Tại sao `TrashFactory` không đọc thẳng `GameConfigAsset` mà phải qua `IGameConfigProvider` và `ITrashSpriteProvider`?*
- **Cách trả lời ngắn gọn, trúng ý:**
  1. Vòng lặp được bọc `try / catch`: nếu có ngoại lệ ở bất kỳ phần tử nào, toàn bộ `PooledTrashRecord` đã thuê trước đó trong batch được trả lại `_trashPool.Release(...)` trước khi `throw;`, đảm bảo `ActiveCount == 0` và không rò rỉ pool.
  2. Để tuân thủ D7 và hợp đồng `T24`, giúp thay thế nguồn dữ liệu (Local, Remote OTA hoặc Camera AI) mà không cần sửa code gameplay.

---

### 10. Đồng hồ mô phỏng chính xác mili-giây (`SimulationClock.cs`)

- **File tham chiếu:**
  - [SimulationClock.cs](../Assets/Scripts/Application/Runtime/SimulationClock.cs)
- **Cơ chế cốt lõi:**
  - Lưu thời gian nội bộ bằng `private double _elapsedMs;` thay vì `_elapsedSeconds` để tránh sai số làm tròn IEEE-754 khi chuyển đổi qua lại `RestoreElapsedMs` ↔ `ElapsedMs` (ví dụ mốc `32768001 ms`).
  - Hỗ trợ `SetPaused(true)` đóng băng hoàn toàn `t=` theo đúng quy tắc D5.
- **Câu hỏi hội đồng hay hỏi:**
  1. *Tại sao `SimulationClock` lưu nội bộ `_elapsedMs` (`double`) thay vì `_elapsedSeconds`?*
- **Cách trả lời ngắn gọn, trúng ý:**
  1. Khi lưu và khôi phục `RestoreElapsedMs(savedElapsedMs)` (ví dụ `32768001 ms`), việc nhân/chia `1000.0` qua `_elapsedSeconds` có thể gây sai số làm tròn IEEE-754 lệch `1 ms`. Lưu trực tiếp `_elapsedMs` và cộng `1e-9` khi `Math.Floor` giúp giữ chính xác tuyệt đối mốc mili-giây.
