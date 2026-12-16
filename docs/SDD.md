# THIẾT KẾ PHẦN MỀM (SDD)

**Dự án: Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory**
**Phiên bản: 3.3 (bản cập nhật nội dung)**

**Được chuẩn bị bởi:**

- Nguyễn Ngọc Đức Phát - B2303840

**Giảng viên hướng dẫn:** [Chưa xác nhận]

**Trường CNTT&TT – Đại học Cần Thơ**
**Ngày rà soát:** 17/12/2026

---

## Mục Lục

1. Giới thiệu
2. Tổng quan hệ thống
3. Kiến trúc hệ thống
4. Thiết kế dữ liệu
5. Thiết kế theo chức năng (xác thực, gameplay, kho/đơn, boss, nâng cấp, đồng bộ, UI)
6. Các phụ lục (Use Case, tuần tự và trạng thái)

---

## Theo dõi phiên bản tài liệu

| Tên                  | Ngày       | Lý do thay đổi                                                                                                                      | Phiên bản |
| :------------------- | :--------- | :---------------------------------------------------------------------------------------------------------------------------------- | :-------- |
| Nguyễn Ngọc Đức Phát | [Ngày]     | Khởi tạo tài liệu                                                                                                                   | 1.0       |
| Nguyễn Ngọc Đức Phát | [Ngày]     | Cập nhật kiến trúc Backend + Repository Pattern + Design Patterns                                                                   | 1.1       |
| Nguyễn Ngọc Đức Phát | [Ngày]     | Nâng cấp công nghệ lên Unity 6 LTS, ASP.NET Core 10, SQL Server 2025. Tách bạch Tay máy & Lính tự động. Tích hợp n8n AI Workflow.   | 2.0       |
| Nguyễn Ngọc Đức Phát | [Ngày]     | Tích hợp mẫu thiết kế Procedural Animation (Code-Driven Tweening) với DOTween, mở rộng Object Pool cho UI Juice và cập nhật mã giả. | **2.1**   |
| Nguyễn Ngọc Đức Phát | 10/11/2026 | Đồng bộ phạm vi MVP, tiến trình, AFK, luật gameplay và thiết kế UI.                                                                 | **2.2**   |
| Nguyễn Ngọc Đức Phát | 17/11/2026 | Giữ cấu trúc; cập nhật gameplay và kiến trúc Render–Neon, cấu hình cai_rang_v3_2.                                                   | **3.2**   |
| Nguyễn Ngọc Đức Phát | 06/12/2026 | Chốt quy tắc chơi thử, kiến trúc Unity và kế hoạch kiểm thử. | **3.3** |
| Nguyễn Ngọc Đức Phát | 10/12/2026 | Đồng bộ cân bằng Playtest Web Prototype (nhịp 16s, 15s/17,5s, `conveyor_control`, `hyacinth_bin_bind`), đặt tên PascalCase cho CSDL (`User`, `UserSave`...) và biên `ValidationSummary`. | **3.3** |
| Nguyễn Ngọc Đức Phát | 15/12/2026 | Bổ sung Provider cấu hình/ảnh vật phẩm để chừa sẵn OTA; giữ nguyên luồng Excel → ScriptableObject và hợp đồng `cai_rang_v3_3` cho MVP. | **3.3** |
| Nguyễn Ngọc Đức Phát | 17/12/2026 | Bổ sung thiết kế Camera AI (Rác tự tạo): bảng `UserCustomTrash`, `UserAiDailyQuota`, luồng Backend 4 bước (Gemini, Cloudflare Workers AI, `SixLabors.ImageSharp` 4.0, Supabase Storage) và ERD theo D8. | **3.3** |

---

## 1. Giới thiệu

### 1.1 Mục đích

Tài liệu Thiết kế Phần mềm (SDD) này cung cấp bản mô tả kỹ thuật cho **Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory**. Mục tiêu chính là chuyển hóa yêu cầu SRS thành kiến trúc phân tầng Client–Server, dữ liệu PostgreSQL qua EF Core/Npgsql 10, các Design Patterns và luồng gameplay, kho, đơn hàng, boss, đồng bộ, xếp hạng. Đây là thiết kế đích; mô tả một lớp/API không có nghĩa đã triển khai.

### 1.2 Phạm vi

- **Sản phẩm:** Game Casual Management / Sorting (Quản lý & Phân loại), một người chơi.
- **Bản luận văn:** Một màn hoàn chỉnh Cái Răng, Cần Thơ, trong 15 tuần; Android APK đã ký phát hành demo miễn phí. Màn khác là mở rộng.
- **Client:** Unity 6, URP 2D, C#, ScriptableObject, DOTween và Particle System.
- **Backend:** ASP.NET Core 10 Web API, EF Core 10 và Npgsql 10, Docker trên Render.
- **Database:** PostgreSQL trên Neon, JSONB lưu snapshot/tóm tắt kết quả.
- **Authentication:** ASP.NET Core Identity với `IdentityUser<Guid>`, JWT access token và refresh token ngẫu nhiên chỉ lưu bản băm.
- **Phát hành:** itch.io phân phối APK, ảnh, video và hướng dẫn; không chạy API .NET.
- **Tùy chọn trong kỳ:** Mua vàng/vật phẩm bằng tiền thật nếu phần chính hoàn tất và còn thời gian. Trước tích hợp phải chốt xác minh giao dịch và quyền xếp hạng; chưa là chức năng bắt buộc.
- **Tùy chọn mở rộng OTA:** Cập nhật động TrashTypes (thông số) và ảnh 2D vật phẩm từ Admin/API nếu lõi xong sớm ở Tuần 11–13, hoặc để ở Hướng phát triển tương lai. MVP vẫn dùng Excel → ScriptableObject cục bộ, giữ hợp đồng `cai_rang_v3_3`; không thêm bảng DB Admin và không bắt buộc triển khai OTA.

### 1.3 Bảng chú giải thuật ngữ

| STT | Thuật ngữ            | Định nghĩa                                                   |
| :-- | :------------------- | :----------------------------------------------------------- |
| 1   | Bale                 | Kiện hỗn hợp trên băng, đập để sinh rác lẻ.                  |
| 2   | Drag & Drop          | Nhấn giữ, kéo và thả món rác vào thùng.                      |
| 3   | NPC Sorter           | NPC xử lý Organic hoặc Recyclable, bỏ qua đích đầy.          |
| 4   | Điểm màn             | Điểm chất lượng bị trừ bởi lỗi, dùng xác định sao khi thắng. |
| 5   | Burst / Rest         | Khoảng xả kiện / nghỉ tự động giữa đợt.                      |
| 6   | SKU / trashId        | Mã loại rác cụ thể, khác với nhóm rác.                       |
| 7   | Snapshot             | Trạng thái chơi có phiên bản, lưu cục bộ hoặc đám mây.       |
| 8   | JWT                  | Access token xác thực API có hạn ngắn.                       |
| 9   | EF Core / Npgsql     | ORM và provider PostgreSQL cho backend.                      |
| 10  | Repository           | Đóng gói truy vấn và thao tác lưu theo nghiệp vụ.            |
| 11  | Procedural Animation | Nội suy Scale, Position, Alpha bằng code/DOTween.            |
| 12  | Idempotency          | Cùng ID/nội dung trả kết quả cũ, không tạo tác dụng lần hai. |

### 1.4 Tài liệu tham khảo

- [1] Microsoft, [ASP.NET Core Identity](https://learn.microsoft.com/aspnet/core/security/authentication/identity), [EF Core](https://learn.microsoft.com/ef/core/).
- [2] Unity Technologies, [Unity Manual](https://docs.unity3d.com/Manual/).
- [3] [Npgsql 10](https://www.npgsql.org/efcore/release-notes/10.0.html).
- [4] [Render Docker](https://render.com/docs/docker), [Render Free](https://render.com/docs/free), [Neon](https://neon.com/docs/introduction).
- [5] Robert Nystrom, _Game Programming Patterns_ (Singleton, State, Object Pool, Observer, Component).
- [6] Martin Fowler, _Patterns of Enterprise Application Architecture_ (Repository, DI).
- [7] Demigiant, [DOTween](https://dotween.demigiant.com/documentation.php); [itch.io Creator FAQ](https://itch.io/docs/creators/faq).
- [8] [GDD](GDD.md), [SRS](SRS.md), [Excel](GreenFactory_Balance.xlsx), [PostgreSQL schema](schema.postgresql.sql).

### 1.5 Tổng quan về tài liệu

- **Phần 2:** Hệ thống và tác nhân.
- **Phần 3:** Kiến trúc mạng/phần mềm, thư mục, phân rã và mẫu thiết kế.
- **Phần 4:** Từ điển dữ liệu, hợp đồng Excel/Unity và ERD PostgreSQL.
- **Phần 5:** Xác thực, gameplay, kho/đơn, boss, nâng cấp, đồng bộ, UI.
- **Phần 6:** Use Case, tuần tự và trạng thái vật phẩm.

---

## 2. Tổng quan hệ thống

**Green Factory** dùng **ba tầng Client – Backend – Database**:

- **Unity Client:** Mô phỏng toàn bộ gameplay, kinh tế và kết quả trên thiết bị. Khách chơi/lưu cục bộ khi mạng gián đoạn, không gọi API cho từng món kéo thả.
- **ASP.NET Core 10:** Identity, token, snapshot tài khoản và kết quả thắng cho bảng hạng demo.
- **PostgreSQL Neon:** Identity, bản lưu có revision, biên nhận yêu cầu, phiên refresh, cấu hình kiểm tra và kết quả.
- **Render / itch.io:** Render chạy API Docker; itch.io phân phối APK. Hai nhiệm vụ độc lập.

**Tác nhân (Actor):**

- **Người chơi:** Bắt đầu hoặc tiếp tục chơi, phân loại rác, quản lý kho, giao đơn, mua/nâng cấp, đánh boss, điều chỉnh cài đặt và sử dụng tài khoản/bảng hạng.
- Chơi khách và đăng nhập là hai trạng thái của cùng vai trò Người chơi. Lưu và tải được hệ thống thực hiện tự động theo luồng chức năng.
- Phạm vi UCD bao trùm Unity, backend và cơ sở dữ liệu. Công cụ migration, cấu hình, log và phát hành thuộc vận hành phát triển, không tạo thêm vai trò người dùng trong UCD gameplay hiện tại.

---

## 3. Kiến trúc hệ thống

### 3.1 Thiết kế kiến trúc

#### 3.1.1 Kiến trúc mạng & Triển khai (Network & Deployment Architecture)

```mermaid
flowchart TD
    subgraph Client [Unity Android]
        UI[HUD - Kho - Đơn - Boss - DOTween]
        GP[Gameplay và giao dịch cục bộ]
        Config[Config Provider - Local]
        Save[Lưu cục bộ và hàng đợi]
        Net[API Client]
        UI <--> GP
        Config --> GP
        GP <--> Save
        Save <--> Net
    end
    subgraph Server [Render - Docker ASP.NET Core 10]
        API[Controllers]
        Auth[Identity và JWT]
        Sync[Save Service]
        Result[Result và Leaderboard Service]
        Repo[Repository - EF Core - Npgsql]
        API --> Auth
        API --> Sync
        API --> Result
        Auth --> Repo
        Sync --> Repo
        Result --> Repo
    end
    DB[(Neon PostgreSQL)]
    Itch[itch.io - APK đã ký]
    Itch -->|Tải và cài| Client
    Net <-->|HTTPS JSON| API
    Repo <-->|TLS| DB
    style Client fill:#e1f5fe,stroke:#01579b
    style Server fill:#e8f5e9,stroke:#1b5e20
    style DB fill:#fff3e0,stroke:#e65100
```

Trong MVP, `Config Provider - Local` đọc ScriptableObject do BalanceImporter sinh ra và trả `GameConfigSnapshot`; nhánh OTA tương lai chỉ thay provider tại Bootstrap, không đổi luồng gameplay.

**Triển khai dự kiến:** Dockerfile nhiều giai đoạn SDK/runtime .NET 10, context trong `backend/`. API nghe `PORT` trên mọi interface; liveness kiểm tra tiến trình, không truy vấn Neon. Kết nối Neon và khóa token dùng biến môi trường server. Không lưu dữ liệu bền vững trên filesystem container. Migration được kiểm tra và áp có kiểm soát.

Kiểm tra hạn mức miễn phí Render/Neon trước bảo vệ; tính đến khởi động nguội. UI cho retry và chơi khách. Nghiệm thu trên điện thoại ngoài mạng phát triển, lúc máy phát triển tắt; thử đăng nhập, ghi/đọc snapshot. APK đã ký cùng ảnh/video/hướng dẫn được đăng itch.io sau kiểm tra quyền tài nguyên. Tài liệu không thực hiện triển khai.

#### 3.1.2 Kiến trúc phần mềm (Backend ASP.NET Core 10)

Backend dùng Layered Architecture, Repository và Dependency Injection.

```mermaid
flowchart TD
    subgraph Controllers [Controllers Layer]
        C1[AuthController]
        C2[SaveController]
        C3[ResultsController]
        C4[LeaderboardController]
        C5[CustomTrashController]
    end
    subgraph Services [Services Layer]
        S1[AuthService - Identity]
        S2[SaveService]
        S3[ResultValidationService]
        S4[LeaderboardService]
        S5[CustomTrashService - Gemini / Cloudflare / ImageSharp / Supabase]
    end
    subgraph Repositories [Repositories Layer]
        R1[UserSessionRepository]
        R2[UserSaveRepository]
        R3[LevelResultRepository]
        R4[LevelConfigRepository]
        R5[UserCustomTrashRepository]
    end
    subgraph Data [Data Layer]
        D1[GreenFactoryDbContext]
        D2[Migrations và Fluent API]
    end
    DB[(PostgreSQL)]
    Storage[(Supabase Storage)]
    C1 --> S1 --> R1 --> D1
    C2 --> S2 --> R2 --> D1
    C3 --> S3 --> R3 --> D1
    S3 --> R4 --> D1
    C4 --> S4 --> R3
    C5 --> S5 --> R5 --> D1
    S5 --> Storage
    D2 --> D1 --> DB
```

**Thư mục:** Workspace ngày 06/12/2026 có Assets/Art và Assets/Audio. Xác minh hoặc tạo project Unity, scene và cấu hình ở tuần 1. Giữ vị trí Unity và tham chiếu asset. Các phần dự kiến bổ sung theo chức năng:

```text
GreenFactory/
├── Assets/
│   ├── Art/                 hiện có: Cutscenes, Sprites, UI
│   ├── Editor/              dự kiến bổ sung Excel Importer dùng ExcelDataReader
│   ├── Scenes/              dự kiến Bootstrap, MainMenu, WorldMap, Level_CaiRang
│   ├── Settings/            dự kiến
│   ├── Plugins/Demigiant/   dự kiến DOTween
│   ├── Audio/               hiện có BGM, SFX
│   ├── Prefabs/             dự kiến Trash, Machines, Workers, Bins, UI
│   ├── Data/                dự kiến cấu hình ScriptableObject
│   └── Scripts/             dự kiến
│       ├── Domain/
│       ├── Application/
│       ├── Configuration/
│       ├── Infrastructure/
│       ├── Components/
│       ├── Presentation/
│       └── Bootstrap/
├── Packages/                dự kiến
├── ProjectSettings/         dự kiến
├── backend/                 dự kiến, ngoài Assets
│   ├── Dockerfile
│   └── src/GreenFactory.Api/
│       ├── Controllers/
│       ├── Services/
│       ├── Repositories/
│       ├── Contracts/
│       ├── Options/
│       └── Data/            Entities, Configurations, Migrations
└── docs/                    tài liệu, Excel, schema tham chiếu
```

### 3.2 Mô tả sự phân rã

Hệ thống được phân rã thành 7 module:

1. **Xác thực/Khởi động:** Khách, đăng ký/đăng nhập, JWT/refresh/logout.
2. **Gameplay/Game Feel:** Burst, kiện, rác, NPC, thùng/hố và DOTween.
3. **Kho/Đơn:** Rác lẻ, khối, đơn ngẫu nhiên, ép, bán, xử lý, chế.
4. **Nâng cấp:** Dung lượng, ô khối, NPC/tốc độ, giảm tốc băng chuyền (conveyor_control).
5. **Boss/Tiến trình:** Phí mỗi lượt, sát thương, vật phẩm, sao và mở màn.
6. **Lưu/Đồng bộ:** Checkpoint, revision, ID yêu cầu, retry, xung đột.
7. **Menu/Xếp hạng:** Cài đặt, chọn màn, kết quả và bảng hạng.

### 3.3 Cơ sở thiết kế

- **Ba tầng, chơi trên thiết bị:** Mạng không nằm trên đường xử lý kéo thả. Server kiểm tra dữ liệu do Unity báo; bảng hạng demo không được mô tả là chống gian lận tuyệt đối.
- **Data-Driven Design:** Prefab chung, mã ổn định, phiên bản và trọng số. Dự kiến dùng `ExcelDataReader` để nhập bảng cân bằng `.xlsx` và giữ nguyên tiếng Việt Unicode. Đặt importer cùng thư viện trong `Assets/Editor/` và cấu hình DLL chỉ dùng trong Editor để không đưa vào APK. Khi khởi tạo importer, đăng ký `Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)` để hỗ trợ mã hóa theo bảng mã cũ.
- **Cấu hình qua Provider:** `GameConfigSnapshot` và `TrashTypeData` là dữ liệu bất biến trong Domain; `TrashTypeData` chỉ giữ `trashId`, không giữ `UnityEngine.Sprite`. Application định nghĩa `IGameConfigProvider`/`ITrashSpriteProvider`; Configuration cài bản Local từ ScriptableObject; Components/Presentation chỉ tiêu thụ interface. Cách này giữ MVP chạy offline nhưng chừa chỗ thay provider Remote cho OTA mà không sửa gameplay.
- **Mô phỏng cân bằng:** Dùng các lớp thuần trong Domain để chạy mô phỏng Monte Carlo trong Unity Test Runner EditMode, không phụ thuộc Scene hay giao diện.
- **Thống kê:** Mỗi lượt dùng seed xác định được ghi nhận; xuất CSV các chỉ số cân bằng để so sánh cấu hình qua nhiều lượt mô phỏng.
- **Giao dịch:** Unity cập nhật kho/vàng toàn bộ trước sự kiện UI; server cập nhật snapshot/receipt trong cùng transaction.
- **Thời gian:** Gameplay dùng nguồn đơn điệu, server dùng UTC/timestamptz. Nhịp xả đợt (burst) và đồng hồ boss độc lập; Pause dừng cả băng lẫn đồng hồ và che kín sân chơi. Trong nghỉ boss đồng hồ vẫn chạy. Sau khi giảm tốc băng cơ bản xuống 0,8×, chuẩn tốc độ di chuyển hết băng chuyền là 15s (kiện) và 17,5s (rác) (nhân thêm conveyorSpeedMultiplier khi nâng cấp conveyor_control; bỏ đồng hồ hết hạn độc lập khi đang giữ).

### 3.4 Các Mẫu thiết kế (Design Patterns) áp dụng

Unity v3.3 bổ sung Command cho giao dịch, MVP cho panel, DI thủ công qua GameBootstrapper, Adapter cho lưu và HTTP, Facade cho lệnh màn chơi. Xem [phụ thuộc giữa các assembly](UNITY_ARCHITECTURE.md).

Mỗi mẫu có trách nhiệm cụ thể; không biến mọi lớp thành một mẫu thiết kế riêng.

#### 3.4.1 Phía Client (Unity 6 LTS)

- **Singleton Pattern (Đối tượng duy nhất):**
  - _Mục đích:_ Giữ một thực thể hạ tầng cần tồn tại xuyên scene.
  - _Nơi áp dụng:_ AudioManager/bootstrap/pool dùng chung nếu cần. Trạng thái màn nằm trong đối tượng phiên, không dồn toàn bộ nghiệp vụ vào GameManager toàn cục.
- **State Machine Pattern (Máy trạng thái hữu hạn - FSM):**
  - _Mục đích:_ Kiểm soát chuyển trạng thái hợp lệ và quyền giữ món.
  - _Nơi áp dụng:_ Màn NormalBurst→NormalRest→NormalBurst/Boss; NPC Idle→Scanning→Picking→Throwing; món do Player/NPC giữ có thể vào kho hoặc trở về OnConveyor. Chỉ OnConveyor chuyển sang Fallen khi chạm hố. Boss và kiện có trạng thái chốt riêng.
- **Object Pool Pattern (Bể đối tượng):**
  - _Mục đích:_ Tái sử dụng đối tượng sinh liên tục, giảm cấp phát.
  - _Nơi áp dụng:_ TrashPool, BalePool, chữ bay/touch ripple. Trả pool dừng tween, hủy callback, xóa ID/chủ giữ; lấy lại gán ID mới trước kích hoạt.
- **Component Pattern (Kiến trúc Thành phần):**
  - _Mục đích:_ Tách logic, tương tác và hiển thị thành phần nhỏ.
  - _Nơi áp dụng:_ BaleHealth, ConveyorMover, BaleLootSpawner, TrashDragHandler. Kho/đơn/kết quả kiện là lớp C# độc lập để kiểm thử.
- **Observer Pattern (Người quan sát / C# Events):**
  - _Mục đích:_ UI đọc trạng thái đã chốt, không tự ghi gameplay.
  - _Nơi áp dụng:_ OnGoldChanged, OnInventoryChanged, OnOrderChanged, OnBossHealthChanged, OnScoreChanged; HUD/popup hủy đăng ký đúng vòng đời.
- **Factory Pattern (Nhà máy khởi tạo hướng dữ liệu):**
  - _Mục đích:_ Tạo món/kiện/đơn từ ID và cấu hình.
  - _Nơi áp dụng:_ TrashFactory lấy SKU/nhóm/thông số qua `IGameConfigProvider` và ảnh qua `ITrashSpriteProvider` rồi gán lên prefab; OrderFactory sinh template/SKU/lượng/thưởng từ snapshot rồi lưu nguyên bản. Mở lại panel không random lại đơn.
- **Strategy Pattern (Mẫu chiến lược):**
  - _Mục đích:_ Tách chính sách nhóm/hình thức hàng khỏi bộ điều phối.
  - _Nơi áp dụng:_ IBinProcessStrategy kiểm tra nhóm/chỗ. Organic và Recyclable lưu để bán/giao; Hazardous lưu để xử lý/chế. Nhận đúng không tự cộng vàng/năng lượng. Giao Loose/Block dùng chung kiểm tra giao dịch.
- **Procedural Animation (Code-Driven Tweening):**
  - _Mục đích:_ Phản hồi ngắn, dễ đọc bằng DOTween/Particle System.
  - _Nơi áp dụng:_ DOPunchScale nhận rác, DOShakePosition đập kiện, DOMoveY/DOFade chữ bay, thanhHP/panel. Tween chỉ diễn hoạt, không quyết định sát thương/thu phí/thời gian hạng. Sprite animation vẫn phù hợp nhân vật/băng.

#### 3.4.2 Phía Backend (ASP.NET Core 10)

- **Repository Pattern:**
  - _Mục đích:_ Đóng gói EF Core, khóa ghi, truy vấn và ranh giới transaction.
  - _Nơi áp dụng:_ UserSaveRepository, LevelResultRepository, UserSessionRepository; không bắt buộc generic repository chỉ bọc DbContext.
- **Dependency Injection (DI):**
  - _Mục đích:_ Tách phụ thuộc để kiểm thử, quản lý lifetime đúng request.
  - _Nơi áp dụng:_ Constructor injection controller/service/repository; DbContext scoped, Identity UserManager.
- **Options Pattern:**
  - _Mục đích:_ Tập trung cấu hình, kiểm tra tham số khi khởi động.
  - _Nơi áp dụng:_ JWT issuer/audience/lifetime, kết nối Neon, giới hạn payload; bí mật chỉ ở API, không trong APK/log.

Xem [đặc tả Game Feel](GAME_FEEL_SPEC.md) cho mã GF-01 đến GF-34 và [kiến trúc trình bày](UNITY_ARCHITECTURE.md) cho vòng đời hiệu ứng.

AnimationBootstrapper khởi tạo DOTween với sức chứa 2000 tweeners và 200 sequences theo [quy tắc DOTween của dự án](dotween_ai_coding_rules.md).

### 3.5 Cấu hình runtime và lớp Provider (chừa sẵn OTA)

MVP giữ nguyên luồng Excel → ScriptableObject → `GameConfigSnapshot` và hợp đồng `cai_rang_v3_3`. Domain sở hữu dữ liệu bất biến; `TrashTypeData` chỉ có `trashId` cùng thông số kinh tế/nhóm, **không** có `UnityEngine.Sprite`. Ảnh vật phẩm là mối quan tâm của tầng hiển thị, không được kéo `UnityEngine` vào Domain.

Application định nghĩa hai interface trung gian:

```csharp
public interface IGameConfigProvider
{
    Task<GameConfigSnapshot> LoadAsync(CancellationToken ct = default);
}

public interface ITrashSpriteProvider
{
    Sprite GetSprite(string trashId);
}
```

- **Configuration:** `LocalGameConfigProvider` đọc ScriptableObject, kiểm tra và chuyển thành `GameConfigSnapshot`; `LocalTrashSpriteProvider` tra ảnh theo `trashId`. ScriptableObject vẫn là nguồn gốc và là bản dự phòng offline.
- **Components/Presentation:** `TrashFactory`, HUD, Kho và Đơn hàng chỉ nhận `IGameConfigProvider`/`ITrashSpriteProvider`; không đọc trực tiếp ScriptableObject hoặc `Resources`.
- **An toàn hiển thị:** `GetSprite` luôn trả fallback sprite khi thiếu ảnh, lỗi tải hoặc `trashId` lạ. Không ném lỗi ra UI và không để vật phẩm mất hình.
- **Bootstrap:** lắp bản Local trong giai đoạn chính. Khi bật OTA sau này, chỉ thêm `RemoteConfigProvider`/`RemoteTrashSpriteProvider` ở Infrastructure (tải JSON/PNG có phiên bản, kiểm tra rồi cache tại `Application.persistentDataPath`) và đổi chỗ khởi tạo; code gameplay không đổi.
- **Assembly:** giữ nguyên 7 `.asmdef` hiện có; Remote provider dùng lại Application/Domain/Infrastructure, không tạo assembly mới.

### 3.6 Mở rộng tùy chọn: OTA cấu hình và ảnh vật phẩm

OTA **không thuộc phạm vi bắt buộc của MVP**. Chỉ triển khai ở Tuần 11–13 nếu lõi Tuần 1–10 đã ổn, hoặc ghi vào Hướng phát triển tương lai. Mục tiêu là thêm/sửa `TrashTypes` (thông số) và ảnh 2D từ Admin/API mà không phát hành APK mới.

- **Phạm vi tối thiểu nếu bật:** một gói cấu hình có `configVersion`, danh sách `TrashTypes` và manifest ảnh; client tải, kiểm tra khóa/kiểu/phiên bản, lưu cache và dùng ngay cho phiên mới. Không sửa checkpoint schema hay luật cân bằng.
- **Không thêm trong MVP:** bảng DB Admin, màn hình quản trị, endpoint OTA công khai hoặc luồng duyệt nội dung. Nếu triển khai thật, Admin/API nằm ngoài phạm vi đồ án và phải có quyết định riêng.
- **Tương thích:** gói OTA dùng cùng cấu trúc `GameConfigSnapshot`; nếu thiếu ảnh hoặc gói lỗi, giữ bản Local/fallback. Không đổi hợp đồng Excel `cai_rang_v3_3` của bản chính.
- **Kiểm thử:** dùng provider giả để xác nhận đổi Local → Remote không sửa code gameplay, fallback ảnh hoạt động và không rò rỉ file cache.

---

## 4. Thiết kế dữ liệu

### 4.1 Mô tả dữ liệu

Unity giữ cấu hình và trạng thái chơi. PostgreSQL giữ tài khoản, snapshot đám mây và kết quả. Excel và `schema.postgresql.sql` hiện đều dùng đồng bộ `cai_rang_v3_3`. Khi phát hành bản cấu hình mới sau này phải đăng ký giới hạn thẩm định tương ứng qua migration trước khi chấp nhận kết quả.

Trong client, ScriptableObject chỉ là nguồn dữ liệu gốc của MVP. `LocalGameConfigProvider` chuyển nó thành `GameConfigSnapshot` bất biến; gameplay và UI chỉ đọc snapshot/ảnh qua `IGameConfigProvider`/`ITrashSpriteProvider`. Vì vậy có thể thay bằng provider Remote cho OTA mà không sửa Domain, Components hay Presentation.

`schema.postgresql.sql` là script tham chiếu khởi tạo một lần **sau** migration Identity tạo `public."User"` với `"Id" uuid` từ `IdentityUser<Guid>`. Identity sở hữu bảng mật khẩu và các bảng Identity; script ứng dụng không tạo chúng. Khi xây backend chuyển đối tượng ứng dụng vào migration EF/Npgsql. `archive/schema.sql` là SQL Server lịch sử, không chạy trên Neon. Quy ước đặt tên PascalCase theo EF Core: tên bảng/cột trong DB khớp 1-1 với C# và ERD ([ERD.puml](ERD.puml)); SQL viết tay phải đặt tên trong dấu nháy kép (`"UserSave"`). Thời gian server dùng `timestamptz`/UTC, mặc định now().

### 4.2 Từ điển dữ liệu (Các Entity chính)

**1. Nhóm Identity (bảng `User`, entity `User : IdentityUser<Guid>` cấu hình `.ToTable("User")`):** Migration Identity quản lý các bảng, chỉ liệt kê phần tích hợp chính.

| Thuộc tính                    | Kiểu             | Ràng buộc        | Mô tả                                                      |
| :---------------------------- | :--------------- | :--------------- | :--------------------------------------------------------- |
| User.Id                | uuid             | PK               | Chủ dữ liệu game, lấy từ phiên xác thực.                   |
| UserName, NormalizedUserName  | Identity quản lý | Theo migration   | Tên đăng nhập và khóa tra cứu.                             |
| PasswordHash, SecurityStamp   | Identity quản lý | Không trả Client | Bảo mật mật khẩu do Identity xử lý.                        |
| Claims, Roles, Logins, Tokens | Identity quản lý | Theo migration   | Dùng chức năng cần cho ứng dụng, không tạo hệ USERS riêng. |

**2. Bảng `"Level"` (Entity `Level`):** Danh mục màn máy chủ.

| Thuộc tính  | Kiểu | Ràng buộc           | Mô tả           |
| :---------- | :--- | :------------------ | :-------------- |
| Id          | text | PK, dài 1–80        | Mã màn cai_rang. |
| DisplayName | text | NOT NULL, dài 1–120 | Tên tiếng Việt. |

**3. Bảng `"LevelConfig"` (Entity `LevelConfig`):** Giới hạn kết quả theo phiên bản.

| Thuộc tính    | Kiểu    | Ràng buộc                 | Mô tả                                |
| :------------ | :------ | :------------------------ | :----------------------------------- |
| LevelId       | text    | PK ghép, FK Level.Id      | Màn sở hữu.                          |
| ConfigVersion | text    | PK ghép, dài 1–80         | Phiên bản bất biến cho lượt đã chơi. |
| MaxDurationMs | integer | >0                        | Thời lượng boss tối đa.              |
| MaxScore      | integer | ≥0                        | Trần điểm.                           |
| OneStarMin    | integer | ≥0                        | Ngưỡng một sao.                      |
| TwoStarMin    | integer | ≥OneStarMin               | Ngưỡng hai sao.                      |
| ThreeStarMin  | integer | ≥TwoStarMin, ≤MaxScore    | Ngưỡng ba sao.                       |

Quy tắc kiện/vật phẩm đầy đủ do dịch vụ thẩm định triển khai theo phiên bản; bảng này không chứa toàn bộ cấu hình Excel.

**4. Bảng `"UserSave"` (Entity `UserSave`):** Một snapshot mỗi tài khoản.

| Thuộc tính    | Kiểu        | Ràng buộc                          | Mô tả                              |
| :------------ | :---------- | :--------------------------------- | :--------------------------------- |
| UserId        | uuid        | PK, FK User.Id, CASCADE DELETE     | Chủ sở hữu.                        |
| FormatVersion | integer     | >0                                 | Phiên bản định dạng checkpoint.    |
| Revision      | bigint      | >0                                 | Revision ghi, bản đầu là 1.        |
| Checkpoint    | jsonb       | Object, text≤131072 byte           | Trạng thái chơi, không chứa token. |
| UpdatedAt     | timestamptz | default now()                      | Thời điểm máy chủ cập nhật.        |

**5. Bảng `"SaveReceipt"` (Entity `SaveReceipt`):** Biên nhận retry.

| Thuộc tính  | Kiểu        | Ràng buộc                                 | Mô tả                          |
| :---------- | :---------- | :---------------------------------------- | :----------------------------- |
| UserId      | uuid        | PK ghép, FK UserSave.UserId, CASCADE DELETE | Tài khoản ghi.               |
| RequestId   | uuid        | PK ghép                                   | ID bền vững do Client tạo.     |
| PayloadHash | bytea       | Đúng 32 byte                              | SHA-256 của yêu cầu chuẩn hóa. |
| Revision    | bigint      | >0, UNIQUE(UserId, Revision)              | Revision đã ghi.               |
| CreatedAt   | timestamptz | default now()                             | Thời điểm nhận.                |

**6. Bảng `"LevelResult"` (Entity `LevelResult`):** Chỉ lưu thắng qua kiểm tra.

| Thuộc tính               | Kiểu        | Ràng buộc                               | Mô tả                                        |
| :----------------------- | :---------- | :-------------------------------------- | :------------------------------------------- |
| UserId                   | uuid        | PK ghép, FK User.Id, CASCADE DELETE     | Người chơi.                                  |
| AttemptId                | uuid        | PK ghép                                 | Lượt boss duy nhất.                          |
| LevelId, ConfigVersion   | text        | FK ghép LevelConfig                     | Cấu hình lúc chơi.                           |
| PayloadHash              | bytea       | Đúng 32 byte                            | Phát hiện ID trùng nhưng nội dung khác.      |
| Score                    | integer     | ≥0                                      | API đối chiếu trần cấu hình.                 |
| Stars                    | smallint    | 1–3                                     | API tính lại từ điểm.                        |
| DurationMs               | integer     | >0                                      | Từ vào boss tới thắng.                       |
| ValidationSummary        | jsonb       | Object, text≤16384 byte                 | Kiện xả/hủy/chốt, số đúng, item, sát thương. |
| IsRankEligible           | boolean     | default false                           | API quyết định chính sách hạng.              |
| ReceivedAt               | timestamptz | default now()                           | Thời điểm tiếp nhận.                         |

**7. Bảng `"UserSession"` (Entity `UserSession`):** Phiên refresh tài khoản.

| Thuộc tính | Kiểu        | Ràng buộc                      | Mô tả                         |
| :--------- | :---------- | :----------------------------- | :---------------------------- |
| Id         | uuid        | PK                             | ID phiên.                     |
| UserId     | uuid        | FK User.Id, CASCADE DELETE     | Chủ phiên.                    |
| TokenHash  | bytea       | UNIQUE, đúng 32 byte           | Chỉ lưu băm token ngẫu nhiên. |
| CreatedAt  | timestamptz | default now()                  | Lúc tạo.                      |
| ExpiresAt  | timestamptz | >CreatedAt                     | Hạn dùng.                     |
| RevokedAt  | timestamptz | NULL hoặc ≥CreatedAt           | Lúc thu hồi.                  |

Dọn định kỳ SaveReceipt theo CreatedAt quá 30 ngày. Dọn UserSession khi phiên đã hết hạn hoặc bị thu hồi quá 30 ngày, theo ExpiresAt hoặc RevokedAt.

**7a. Bảng `"UserCustomTrash"` (Entity `UserCustomTrash`):** Metadata rác tự tạo của từng tài khoản (tối đa 5 món/tài khoản, chỉ dùng cho chế độ Free Play).

| Thuộc tính  | Kiểu        | Ràng buộc                                                  | Mô tả                                                    |
| :---------- | :---------- | :--------------------------------------------------------- | :------------------------------------------------------- |
| Id          | uuid        | PK                                                         | Định danh rác tự tạo (`custom_<id>` khi ánh xạ sang client). |
| UserId      | uuid        | NOT NULL, FK User.Id, CASCADE DELETE                       | Chủ sở hữu; không chia sẻ giữa các tài khoản.            |
| DisplayName | text        | NOT NULL, dài 1–80                                         | Tên hiển thị tiếng Việt do Gemini trả về.                |
| Category    | text        | NOT NULL, CHECK IN (`'Organic'`, `'Recyclable'`, `'Hazardous'`) | Nhóm rác chuẩn `OrdinalCaseSensitive` theo `cai_rang_v3_3`. |
| ImageUrl    | text        | NOT NULL                                                   | Đường dẫn tải file PNG 32×32 trên Supabase Storage.      |
| StoragePath | text        | NOT NULL                                                   | Đường dẫn khóa đối tượng trên Supabase Storage (`{UserId}/{Id}.png`) để xóa đồng bộ. |
| CreatedAt   | timestamptz | NOT NULL, default now()                                    | Thời điểm tạo (UTC).                                     |

Chỉ mục `UserCustomTrash_UserId_CreatedAt` hỗ trợ đọc nhanh danh sách tối đa 5 món theo tài khoản. Dịch vụ khóa dòng `User` (hoặc transaction tuần tự hóa theo `UserId`) khi thêm mới để đảm bảo không vượt quá 5 bản ghi/tài khoản.

**7b. Bảng `"UserAiDailyQuota"` (Entity `UserAiDailyQuota`):** Đếm số lượt gọi AI chống spam theo tài khoản và ngày UTC (tối đa 10 lượt/ngày).

| Thuộc tính   | Kiểu        | Ràng buộc                            | Mô tả                                                     |
| :----------- | :---------- | :----------------------------------- | :-------------------------------------------------------- |
| UserId       | uuid        | PK ghép, FK User.Id, CASCADE DELETE  | Chủ tài khoản.                                            |
| UsageDateUtc | date        | PK ghép                              | Ngày UTC (`YYYY-MM-DD`).                                  |
| UsedCount    | integer     | NOT NULL, 0–10                       | Số lượt gọi AI đã tính trong ngày (không cộng khi `AI_BUSY`). |
| UpdatedAt    | timestamptz | NOT NULL, default now()              | Thời điểm cập nhật gần nhất.                              |

**8. View `"LevelLeaderboard"` và chỉ mục:** Chọn nguyên dòng tốt nhất mỗi `(LevelId, UserId)` trong IsRankEligible=true, theo sao giảm, DurationMs tăng, ReceivedAt tăng, AttemptId tăng. Sau đó đánh hạng mỗi màn theo sao giảm, DurationMs tăng, ReceivedAt tăng, UserId tăng. Trả LevelId, UserId, AttemptId, ConfigVersion, Stars, DurationMs, RankPosition. API lọc màn và ORDER BY RankPosition trước phân trang. Chỉ mục partial `LevelResult_BestEligible` hỗ trợ truy vấn; `UserSession_UserId` hỗ trợ tra phiên.

**9. Dữ liệu Unity và checkpoint:**

| Cấu trúc       | Trường chính                                                    | Quy tắc                                           |
| :------------- | :-------------------------------------------------------------- | :------------------------------------------------ |
| GameConfigSnapshot | configVersion, level, trashTypes, pools, waves, orders, upgrades, bosses | Bất biến theo phiên; `TrashTypeData` chỉ có `trashId` và thông số, không có `Sprite`. |
| LevelRuntime   | levelId,configVersion,gold,score,burstIndex,phase,phaseElapsed  | Phiên bản cấu hình khóa cho lượt.                 |
| InventoryState | looseByTrashId,blockSlots,binCapacities,neutralizerCount        | Tổng món theo nhóm, mỗi ô khối một SKU.           |
| OrderInstance  | instanceId,templateId,lines,multiplier,reward,status            | SKU/lượng/thưởng đã random được giữ nguyên.       |
| UpgradeState   | upgradeId,level,npcGroup,npcCycle,conveyorSpeedMultiplier       | Mỗi mức mua một lần, chu kỳ và hệ số tốc độ tuyệt đối. |
| BossAttempt    | attemptId,configVersion,paidFee,elapsed,HP,baleStates,usedItems | Thu phí một lần theo ID, chốt món/kiện chống lặp. |
| ProgressState  | unlockedLevels,completedLevels,checkpoint,pendingRequests       | Khách và mỗi tài khoản có vùng lưu riêng.         |

JSON Schema mẫu cho `checkpoint` ở ranh giới đợt hoặc sau giao dịch. Trường attemptId trong checkpoint trước trận đánh dấu lượt đã thu phí. Kiểm tra SKU, cấp nâng, sức chứa và giới hạn theo cấu hình ở tầng dịch vụ.

```json
{
  "$schema": "https://json-schema.org/draft/2020-12/schema",
  "title": "checkpoint",
  "type": "object",
  "required": [
    "levelId",
    "configVersion",
    "gold",
    "score",
    "burstIndex",
    "phase",
      "refreshProgress",
    "inventory",
    "orders",
    "upgrades",
    "unlockedLevels",
    "completedLevels"
  ],
  "properties": {
    "levelId": { "type": "string", "minLength": 1, "examples": ["cai_rang"] },
    "configVersion": {
      "type": "string",
      "minLength": 1,
      "examples": ["cai_rang_v3_3"]
    },
    "gold": { "type": "integer", "minimum": 0 },
    "score": { "type": "integer", "minimum": 0, "maximum": 1000 },
    "burstIndex": { "type": "integer", "minimum": 0 },
    "phase": { "type": "string", "minLength": 1 },
    "attemptId": { "type": "string", "format": "uuid" },
    "restRemainingMs": {"type":"integer","minimum":0},
    "refreshProgress": {"type":"integer","minimum":0,"maximum":3},
    "inventory": {
      "type": "object",
      "required": [
        "looseByTrashId",
        "blockSlots",
        "binCapacities",
        "neutralizerCount"
      ],
      "properties": {
        "looseByTrashId": { "$ref": "#/$defs/counts" },
        "blockSlots": { "type": "array" },
        "binCapacities": { "$ref": "#/$defs/counts" },
        "neutralizerCount": { "type": "integer", "minimum": 0 }
      }
    },
    "orders": {
      "type": "array",
      "items": {
        "type": "object",
        "required": [
          "instanceId",
          "templateId",
          "lines",
          "multiplier",
          "reward",
          "status"
        ]
      }
    },
    "upgrades": {
      "type": "array",
      "items": { "type": "object", "required": ["upgradeId", "level"], "properties": {"npcGroup": {"enum": ["Organic", "Recyclable"]}} }
    },
    "unlockedLevels": { "$ref": "#/$defs/levels" },
    "completedLevels": { "$ref": "#/$defs/levels" }
  },
  "$defs": {
    "counts": {
      "type": "object",
      "additionalProperties": { "type": "integer", "minimum": 0 }
    },
    "levels": {
      "type": "array",
      "uniqueItems": true,
      "items": { "type": "string" }
    }
  }
}
```

JSON Schema mẫu cho `ValidationSummary`. Mỗi phần tử `correctByClosedBale` là số món đúng ngay lần đầu của một kiện đã chốt. Vì Boss xả đợt liên tục không giới hạn 10 kiện (`totalBales = 0`), mảng không bị chặn trần cứng 10 phần tử mà đối chiếu tổng sát thương ròng (`số kiện >= 4/6 × 10 + usedItems × 30 - healedHp >= 80`). Với nhịp 4 kiện / (`8s` xả + `6s` nghỉ) = `14s`/đợt trong `120s`, tối đa chỉ xả khoảng `36` kiện; mức chặn cứng `spawnedBales <= 60` và `canceledBales <= 4` là ngưỡng dư an toàn và cần được đồng bộ kiểm tra trực tiếp trong `ResultValidationService` phía Backend C# (vì PostgreSQL ở [schema.postgresql.sql](schema.postgresql.sql) chỉ kiểm tra `jsonb_typeof` và kích thước `<= 16384 byte`).

```json
{
  "$schema": "https://json-schema.org/draft/2020-12/schema",
  "title": "ValidationSummary",
  "type": "object",
  "required": [
    "spawnedBales",
    "canceledBales",
    "correctByClosedBale",
    "usedItems",
    "healedHp",
    "damage"
  ],
  "properties": {
    "spawnedBales": { "type": "integer", "minimum": 0, "maximum": 60 },
    "canceledBales": { "type": "integer", "minimum": 0, "maximum": 4 },
    "correctByClosedBale": {
      "type": "array",
      "maxItems": 60,
      "items": { "type": "integer", "minimum": 0, "maximum": 6 }
    },
    "usedItems": { "type": "integer", "minimum": 0, "maximum": 1 },
    "healedHp": { "type": "integer", "minimum": 0 },
    "damage": { "type": "integer", "minimum": 0 }
  }
}
```

**10. Hợp đồng Excel `cai_rang_v3_3`:** 12 bảng dữ liệu và sheet ImportRules; không có sheet kịch bản. Header dòng 1, dữ liệu dòng 2; mã OrdinalCaseSensitive. Importer tương lai kiểm tra khóa/tham chiếu/enum, weight không âm và tổng weight mỗi pool dương, min≤max và đơn vị Seconds/Gold/Loose/Block trước khi tạo ScriptableObject.

| Sheet            | Header theo hợp đồng                                                                                                                                                                                                                                                                                                                              |
| :--------------- | :------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `Levels`         | `levelId`, `displayName`, `configVersion`, `initialGold`, `bossTargetGold`, `initialScore`, `organicCapacity`, `recyclableCapacity`, `hazardousCapacity`, `initialBlockSlots`, `waveId`, `bossId`, `orderBoardId`                                                                                                                                 |
| `TrashTypes`     | `trashId`, `displayName`, `category`, `scrapGoldPerItem`, `disposalGoldPerItem`, `blockSize`, `blocksPerSlot`                                                                                                                                                                                                                                     |
| `TrashPools`     | `poolId`, `trashId`, `weight`                                                                                                                                                                                                                                                                                                                     |
| `Waves`          | `waveId`, `balesPerBurst`, `burstDurationSeconds`, `restSeconds`, `trashPerBale`, `baleTapCount`, `baleLifetimeSeconds`, `trashLifetimeSeconds`, `trashPoolId`, `repeatForever`                                                                                                                                                                   |
| `OrderBoards`    | `orderBoardId`, `activeOrderCount`, `refreshEveryBursts`, `allowManualRefresh`, `manualRefreshGold`, `orderPoolId`                                                                                                                                                                                                                                |
| `OrderTemplates` | `orderId`, `displayName`, `weight`, `rewardMultiplierMin`, `rewardMultiplierMax`                                                                                                                                                                                                                                                                  |
| `OrderPools`     | `orderPoolId`, `orderId`                                                                                                                                                                                                                                                                                                                          |
| `OrderLines`     | `orderId`, `lineIndex`, `itemForm`, `category`, `quantityMin`, `quantityMax`, `goldPerUnit`                                                                                                                                                                                                                                                       |
| `Recipes`        | `recipeId`, `inputCategory`, `inputForm`, `inputQuantity`, `outputForm`, `outputQuantity`, `goldCost`                                                                                                                                                                                                                                             |
| `Upgrades`       | `upgradeId`, `category`, `targetLevel`, `goldCost`, `capacityAdded`, `blockSlotsAdded`, `workerCountAdded`, `workerCycleSeconds`, `conveyorSpeedMultiplier`                                                                                                                                                                                   |
| `Bosses`         | `bossId`, `hitPoints`, `totalBales`, `balesPerBurst`, `burstDurationSeconds`, `restSeconds`, `trashPerBale`, `correctItemsRequired`, `damagePerPassedBale`, `timeLimitSeconds`, `trashPoolId`, `baleTapCount`, `baleLifetimeSeconds`, `trashLifetimeSeconds`, `neutralizerDamage`, `neutralizerCancelBales`, `neutralizerCarryLimit`, `pitHealHp`, `pitBaleHealHp`, `neutralizerStunSeconds`, `skillId` |
| `Scoring`        | `levelId`, `wrongDropGoldPenalty`, `wrongDropScorePenalty`, `pitItemGoldPenalty`, `pitItemScorePenalty`, `unopenedBaleGoldPenalty`, `unopenedBaleScorePenalty`, `oneStarMinScore`, `twoStarMinScore`, `threeStarMinScore`                                                                                                                         |
| `ImportRules`    | `key`, `value`                                                                                                                                                                                                                                                                                                                                    |

Mỗi món rác chọn độc lập theo weight tương đối của pool; cùng pool hỗn hợp dùng cho thường/boss, không cố định nhóm trong kiện. Đơn chọn template theo weight và được phép lặp. Mỗi dòng chọn ngẫu nhiên một trashId cùng category, lượng nguyên trong min..max gồm hai đầu. Một multiplier chung cả đơn; thưởng=floor(tổng(quantity×goldPerUnit)×multiplier). Đơn đã sinh lưu trong snapshot, không random lại khi giao.

**11. Cấu hình runtime và OTA (tùy chọn):** `GameConfigSnapshot` là ảnh chụp bất biến của một `configVersion`, chứa `TrashTypes` và các bảng liên quan đã kiểm tra. `TrashTypeData` chỉ có `trashId`, tên hiển thị, nhóm, giá và kích thước khối; ảnh do `ITrashSpriteProvider` phân giải riêng. Bản Local lấy từ ScriptableObject. Nếu bật OTA, gói JSON/PNG dùng cùng cấu trúc snapshot, có manifest `trashId → tệp + hash`; client kiểm tra phiên bản/hash, cache tại `Application.persistentDataPath` và giữ bản Local làm dự phòng. Gói lỗi hoặc thiếu ảnh không được làm hỏng phiên đang chơi; `GetSprite` trả fallback. Thiết kế này không thêm bảng DB Admin, không đổi `schema.postgresql.sql` và không thay hợp đồng Excel `cai_rang_v3_3` của MVP.

### 4.3 Sơ đồ ERD (Cơ sở dữ liệu PostgreSQL)

```mermaid
erDiagram
    User ||--o{ UserSession : "tạo phiên"
    User ||--o| UserSave : "lưu tiến trình"
    UserSave ||--o{ SaveReceipt : "ghi biên nhận"
    User ||--o{ LevelResult : "nộp kết quả"
    User ||--o{ UserCustomTrash : "tạo tối đa 5 món"
    User ||--o{ UserAiDailyQuota : "đếm lượt AI theo ngày"
    Level ||--o{ LevelConfig : "có cấu hình"
    LevelConfig ||--o{ LevelResult : "thẩm định"

    User {
        uuid Id PK
        text UserName
        text PasswordHash
    }
    UserSession {
        uuid Id PK
        uuid UserId FK
        bytea TokenHash UK
        timestamptz CreatedAt
        timestamptz ExpiresAt
        timestamptz RevokedAt
    }
    UserSave {
        uuid UserId PK,FK
        int FormatVersion
        bigint Revision
        jsonb Checkpoint
        timestamptz UpdatedAt
    }
    SaveReceipt {
        uuid UserId PK,FK
        uuid RequestId PK
        bytea PayloadHash
        bigint Revision "UK cùng UserId"
        timestamptz CreatedAt
    }
    Level {
        text Id PK
        text DisplayName
    }
    LevelConfig {
        text LevelId PK,FK
        text ConfigVersion PK
        int MaxDurationMs
        int MaxScore
        int OneStarMin
        int TwoStarMin
        int ThreeStarMin
    }
    LevelResult {
        uuid UserId PK,FK
        uuid AttemptId PK
        text LevelId FK
        text ConfigVersion FK
        bytea PayloadHash
        int Score
        smallint Stars
        int DurationMs
        jsonb ValidationSummary
        boolean IsRankEligible
        timestamptz ReceivedAt
    }
    UserCustomTrash {
        uuid Id PK
        uuid UserId FK
        text DisplayName
        text Category
        text ImageUrl
        text StoragePath
        timestamptz CreatedAt
    }
    UserAiDailyQuota {
        uuid UserId PK,FK
        date UsageDateUtc PK
        int UsedCount
        timestamptz UpdatedAt
    }
```

Cơ sở dữ liệu dùng chuẩn đặt tên PascalCase theo EF Core; bảng `User` ánh xạ từ `IdentityUser<Guid>` của ASP.NET Core Identity (đổi tên từ `AspNetUsers`), khớp với [schema.postgresql.sql](schema.postgresql.sql) và [ERD.puml](ERD.puml).

---

## 5. Thiết kế theo chức năng

### 5.1 Chức năng Đăng nhập & Xác thực JWT

- Menu cho chơi khách ngay. Identity tạo/kiểm tra tài khoản; cấu hình lockout/rate limit hạn chế thử sai. Không dùng một bảng mật khẩu BCrypt song song.
- Đăng nhập cấp JWT hạn ngắn và refresh ngẫu nhiên. Server giữ băm/hạn/trạng thái thu hồi. UserId cho mọi thao tác lấy từ token đã xác thực, không tin userId tự gửi trong payload.
- Refresh cập nhật có điều kiện theo hash cũ, hạn và RevokedAt=NULL; xoay hash trong cùng transaction. Hai refresh cùng token không cùng thành công. Token bị thu hồi không tạo phiên mới.
- Logout thu hồi phiên bằng refresh token; retry token của phiên đã thu hồi vẫn thành công. Client xóa token; mất mạng báo chỉ logout trên thiết bị. Access token đã cấp hết hiệu lực theo hạn ngắn.
- Client tuần tự hóa refresh/logout: đánh dấu logout trước khi chờ refresh; nếu refresh vừa thành công dùng token mới để logout. Bỏ phản hồi refresh đến muộn sau logout/đổi tài khoản, không để callback khôi phục phiên cũ.
- Trên Android, chỉ giữ JWT access token trong RAM. Lưu refresh token trong tệp riêng tại `Application.persistentDataPath`, tách khỏi `checkpoint`. `PlayerPrefs` chỉ lưu âm lượng, rung, cờ bỏ qua intro và tên đăng nhập nếu người chơi bật ghi nhớ.

### 5.2 Chức năng Gameplay chính

**Bố cục.** Máy xả trái, hai băng song song cùng cao độ: làn sau chở kiện, làn trước chở rác lẻ. Hố có rào ở phải; NPC/ba thùng dưới băng. Art cũ dùng tham khảo bố cục.

1. **Đầu màn:** Nạp snapshot hoặc vàng 100/điểm 1000, khóa configVersion của lượt. Chế độ thường vô hạn cho tới vào boss hoặc thua.
2. **Nhịp xả:** 4 kiện mỗi đợt (khoảng xuất giãn tỉ lệ nghịch với hệ số tốc độ băng để kiện không chồng hình). Sau khi xả đủ 4 kiện, hệ thống chờ băng trống hoàn toàn (xử lý hết món và kiện cuối) mới bắt đầu đếm ngược 16 giây nghỉ (nháy cam/đỏ cảnh báo ở 3 giây cuối); có nút **Bỏ qua nghỉ**. Hết 16 giây nghỉ (hoặc bấm Bỏ qua nghỉ) sẽ khóa giao dịch mới, **tự động đóng các panel quản lý đang mở**, phát SFX xả đợt và tiếp tục đợt kế; giao dịch đã chốt giữ nguyên.
3. **Kiện/rác:** Mỗi kiện 6 món random độc lập từ pool, không dùng chuỗi cố định. Bộ thử: 2 tap/kiện; 15 giây (kiện) và 17,5 giây (rác) là chuẩn tốc độ cơ bản di chuyển hết chiều dài băng chuyền (nhân thêm `conveyorSpeedMultiplier` khi nâng cấp `conveyor_control`; bỏ đồng hồ hết hạn độc lập khi đang giữ). Sinh món ghi itemId và parentBaleId.
4. **Giữ món:** Tại điểm chạm, dùng `Physics2D.OverlapPointAll` với `LayerMask` rác, lọc món đang `OnConveyor` và chọn món có `SpriteRenderer.sortingOrder` cao nhất. Tăng tạm `sortingOrder` khi kéo và khôi phục khi kết thúc kéo. Đặt collider rộng khoảng 1,2 lần so với sprite 32×32 để dễ chạm trên Android. Player/NPC dùng cùng thao tác giành quyền từ OnConveyor, chỉ một chủ. Món đang `HeldByPlayer` hoặc `TargetedByWorker` rời băng nên không trôi. NPC xử lý Organic hoặc Recyclable đang được giao và bỏ qua đích đầy.
5. **Thả:** Đúng nhóm/còn chỗ tăng tồn trashId, chốt món và trả hình về pool. Thùng đầy hoặc thả ngoài trả về vị trí cũ trên băng không phạt ngay. Sai thùng phạt 2 vàng/10 điểm rồi trả về vị trí cũ trên băng. Trong trận boss, thả sai hoặc rơi hố đều **không** tính vào 4/6 món đúng (chỉ tính đúng khi thả đúng ngay lần đầu, dù sau đó có sửa lại).
6. **Hố:** Chỉ tính `Fallen` khi chạm hố cuối băng. Món chạm hố phạt 3 vàng/15 điểm đúng một lần. Kiện nguyên chạm hố phạt 18 vàng/90 điểm đúng một lần, không sinh callback 6 món để phạt thêm; boss chốt 0/6.
7. **Ưu tiên:** `Vàng < 0` kiểm tra trước thắng ở cùng bước cập nhật; reset sạch vàng, điểm, kho lẻ/khối, NPC, nâng cấp, đơn hàng và Neutralizer về trạng thái `Levels` ban đầu, giữ màn đã mở. DOTween không thay tốc độ băng hoặc thời gian hạng. Trong boss, DOTween diễn hoạt hình ảnh và HUD theo kết quả đã chốt. Không dùng Time.timeScale làm Hit Stop.

### 5.3 Chức năng Kho, Ép khối & Đơn hàng ngẫu nhiên

- Sức chứa đầu Organic24/Recyclable32/Hazardous20, tính tổng món theo nhóm. Hiển thị riêng rác lẻ và khối.
- Ép 16 món cùng trashId (nguy hại được trộn thành hazardous_mixed) +8 vàng → 1 khối theo công thức. Mỗi ô giữ một SKU, tối đa 8 khối. Thiếu nguyên liệu/ô phù hợp/vàng thì từ chối toàn bộ, không thu phí.
- Board 3 ô, mỗi đợt làm mới các ô trống; đơn chưa giao giữ. Đổi miễn phí một đơn sau mỗi 3 đợt thường, tích tối đa một lượt. SKU/lượng/thưởng được random và lưu theo mục 4.2. Giao đủ số lượng của dòng duy nhất trong đơn, trừ hàng/cộng thưởng/chốt instanceId cùng một lệnh. Bấm kép không nhận thêm.
- Organic Loose 4–8 giá 3/món, Recyclable Loose 4–8 giá 4/món; Block 1–2 giá 65 hữu cơ/85 tái chế, multiplier 1–1.2. Đây là khoảng sinh đơn, không phải danh sách đơn cố định từng đợt.
- Bán tháo Organic 1 vàng/món, Recyclable 2 vàng/món, kể cả lô dưới 16. Hazardous không bán; xử lý 2 vàng/món hoặc 32 vàng/khối 16 món. Một khối nguy hại +70 vàng → 1 neutralizer.
- Đơn/ép/chế/cửa hàng chỉ thao tác trong 16 giây NormalRest (đếm ngược sau khi băng trống hoàn toàn, nháy báo 3 giây cuối). Kiểm tra phase lúc thực thi, không chỉ lúc mở panel. Hết nghỉ (hoặc bấm Bỏ qua nghỉ) tự động đóng panel đang mở và khóa lệnh mới để người chơi thấy ngay băng chuyền.
- Mỗi lệnh kiểm tra phase, đủ vàng trả phí, tồn và sức chứa trước khi ghi toàn bộ. Giao dịch hợp lệ được phép đưa vàng về đúng `0` mà không reset màn; chỉ áp dụng luật đặt lại màn khi `Vàng < 0`. Sau khi chốt giao dịch và xử lý kết quả, phát sự kiện UI và lưu checkpoint. Kiểm thử đơn cùng mẫu khác ID, thiếu một dòng hàng, bấm lặp và đầy kho.

### 5.4 Chức năng Khiêu chiến Boss, Vật phẩm & Kết quả

- **Vào trận:** Chỉ nhận xác nhận khi còn ở NormalRest và vàng ≥ 300. Hiện phí 300, số dư sau phí và cảnh báo nếu kho gần đầy. Tạo attemptId, trừ phí đúng một lần và lưu checkpoint cục bộ sau phí trước khi chạy đồng hồ DurationMs. Đóng panel, cho dùng vật phẩm trong 3 giây đếm ngược rồi bắt đầu đồng hồ và xả kiện boss. Bấm lặp không tạo thêm lượt.
- **Chuyển pha:** Nếu hết nghỉ hoặc bấm Bỏ qua nghỉ trước khi xác nhận, vào đợt thường kế và kiểm tra lại pha trước khi thu phí.
- **Xả boss liên tục & Hồi máu:** Cấu hình `totalBales = 0` cho phép *Quái Vật Lục Bình Kết Rác* xả các đợt 4 kiện liên tục (chờ băng trống → nghỉ 6 giây → tự đóng panel và xả đợt mới) trong suốt 120 giây cho tới khi Boss về 0 HP. Khi không bị Choáng, rác lẻ chạm hố hồi `+2 HP` (`pitHealHp`), kiện nguyên chạm hố hồi `+10 HP` (`pitBaleHealHp`), không vượt 80 HP.
- **Sát thương & Phản đòn:** Mỗi kiện 6 món, chốt khi đủ kết quả cuối. Đúng ≥ 4 ngay lần đầu thì trạm bắn đạn năng lượng gây 10 damage; ≤ 3 gây 0. Hết HP thắng ngay.
- **Kỹ năng Boss (`IBossSkillStrategy`):** Ánh xạ qua `skillId`. Màn Cái Răng cài đặt `HyacinthBinBindSkillStrategy` (`hyacinth_bin_bind`): định kỳ báo hiệu 1,5s rồi phóng đám rễ lục bình khóa nắp 1 thùng rác (từ chối thả rác miễn phạt); người chơi chạm giữ đám lục bình và **kéo giật Tay máy ngược lên trên 3 lần** (`ΔY >= 32 px` ở độ phân giải tham chiếu) để nhổ đứt gốc mở thùng ngay. Các trạm Concept trên Bản đồ Việt Nam khai báo lớp Strategy tương ứng (*GhostNetTangle*, *RushHourOverdrive*, *CrabBinSwap*, *ArmoredSlagBale*, *InspectorDoublePenalty*) để đảm bảo nguyên lý Open/Closed.
- **Neutralizer:** Mang tối đa 1, gây 30 damage, quét đứt ngay rễ lục bình đang khóa thùng, hủy các kiện chưa xuất của đợt hiện tại và làm Boss **Choáng 12 giây** (`neutralizerStunSeconds`: tạm dừng `IBossSkillStrategy` và chặn hồi máu từ hố). Nếu kích hoạt trong pha đếm ngược 3 giây (`BossCountdown`, chưa bắt đầu xả đợt nào), giữ `canceledBales = 0` và vẫn xả đợt 1 bình thường khi đếm ngược xong.
- **Kho/NPC:** Boss dùng chung kho thật và các nâng cấp (gồm cả `conveyor_control`). Món NPC phân loại đúng ngay lần đầu được tính vào 4/6. Trong 6 giây nghỉ sau khi băng trống, đồng hồ 120 giây vẫn chạy. Chỉ cho Bán tháo, Gửi xử lý và Bỏ qua nghỉ. Đơn hàng, ép/chế, cửa hàng và đổi nhóm NPC bị khóa.
- **Thua/thắng:** Hạn 120 giây; còn HP mà `Vàng >= 0` thì không thua game: mất 300 vàng đã trả, giữ kho, vàng, vật phẩm còn lại, NPC/nâng cấp và điểm màn, quay về chế độ thường cày và chuẩn bị phí lần sau. Do Boss xả đợt liên tục (`totalBales = 0`) nên không có trạng thái hết kiện trước hạn. Chỉ khi `Vàng < 0` mới đặt lại màn. Pause che kín sân chơi, dừng băng và đồng hồ DurationMs. Nếu thoát hoặc ứng dụng bị kill giữa trận, lần mở lại tính thua lượt, trở về vòng thường từ checkpoint đã trừ 300 trước trận, không thu thêm phí.
- **Sao:** Điểm đầu 1000 (`initialScore` cấu hình theo màn), tính xuyên suốt cả màn và giảm theo Scoring, không farm điểm bằng chơi thường lâu hơn; chặn dưới 0. Thua boss quay về giữ nguyên điểm đã mất. Thắng: 0–699 một sao, 700–899 hai, 900–1000 ba.
- **Hạng:** Sao/thời gian cùng một lượt; chuẩn bị không tính thời gian. Mua tiền thật nếu thêm cần quyết định eligibility trước triển khai.

### 5.5 Chức năng Hệ thống Nâng cấp

- Upgrades ghi giá từng targetLevel, không dùng công thức giá mũ cũ. MứcN cần đangN−1; mua trùng mức không thu phí. Chỉ mua trong NormalRest và có đủ vàng trả giá. Mua hợp lệ đưa vàng về đúng 0 là hợp lệ và không reset màn (chỉ reset màn khi `Vàng < 0`).
- Dung lượng từng thùng +16: mức 1 giá 60, mức 2 giá 100; giữ nguyên tồn, chỉ tăng trần nhóm được chọn.
- Thêm 1 ô khối: mức 1 giá 80, mức 2 giá 120. Ô vẫn 8 khối cùng SKU; không tăng chỗ rác lẻ.
- Một NPC giá 100, chu kỳ 2.5 giây; speed mức 1 giá 80 →2 giây, mức 2 giá 120 → 1.6 giây. Đây là chu kỳ tuyệt đối, phải có NPC trước. Nhóm Organic/Recyclable đổi trong NormalRest, không nhận Hazardous.
- Giảm tốc độ băng chuyền (`conveyor_control`): mức 1 giá 70 → hệ số tốc độ `0.90` (Kiện 16,7s, Rác 19,4s); mức 2 giá 110 → hệ số tốc độ `0.80` (Kiện 18,75s, Rác 21,9s). Hệ số tuyệt đối áp dụng ngay lên cả bề mặt băng cuộn, vật thể đang trôi, đợt thường và trận Boss.
- NPC kiểm tra lại chỗ lúc thả; nếu người chơi vừa lấp thùng thì trả về băng, không cộng tồn/số đúng. Phí/cấp/hiệu lực ghi nguyên tử và checkpoint sau giao dịch.

### 5.6 Lưu ca, đồng bộ và giao dịch tài nguyên

- **Cục bộ:** Lưu formatVersion, configVersion, vàng, kho, NPC/cấp, đơn đã random và tiến trình. Lưu `checkpoint` và hàng đợi pending tại `Application.persistentDataPath`. Serialize bằng `Newtonsoft.Json` (`com.unity.nuget.newtonsoft-json`) để hỗ trợ trực tiếp `Dictionary<string, int>`. Ghi vào tệp tạm cùng thư mục rồi thay bản chính nguyên tử, giữ bản dự phòng `.bak`. Lưu tùy chọn thiết bị bằng `PlayerPrefs` và lưu refresh token riêng theo mục 5.1. Lưu sau giao dịch và ranh giới đợt; tiếp tục chính xác giữa đợt cần timer/RNG/vật thể tương ứng. Giữ checkpoint trước trận đã thu phí cùng attemptId cho đến khi chốt lượt. Khi mở lại mà lượt còn dang dở, chốt thua một lần theo mục 5.4. Trên Android đặt `Write Permission = Internal` để `Application.persistentDataPath` trỏ `/data/data/<package>/files/`; không ghi checkpoint ra external storage. Máy đã root vẫn đọc/sửa được file nên chấp nhận theo [D6](DECISIONS.md); chống gian lận xếp hạng nằm ở server (`PUT /me/save` và `ResultValidationService`).
- **Sở hữu:** Khách và mỗi tài khoản có vùng lưu riêng. Khi Khách đăng nhập vào tài khoản chưa có save, hỏi chuyển tiến trình Khách lên server với expectedRevision = 0 hoặc bắt đầu mới. Chỉ gửi kết quả của lượt thắng khi đã đăng nhập. Không gửi lại thành tích cũ của Khách. Pending request gắn tài khoản tạo, không gửi sang tài khoản khác.
- **Ghi snapshot:** Request gồm requestId, expectedRevision, formatVersion, checkpoint. SHA-256 trên nội dung chuẩn hóa gồm cả phiên bản gốc. Trong transaction khóa dòng Identity để tuần tự hóa lần tạo đầu và lần ghi sau. Tra SaveReceipt **trước** so revision: cùngID/cùnghash trả Revision cũ; khác hash 409. Chưa có save cần expectedRevision 0; có save dùng UPDATE điều kiện revision. Ghi snapshot/receipt cùng transaction. Hai thiết bị cùng revision chỉ một ghi được.
- **Xung đột:** Khi tài khoản đã có save hoặc PUT /api/v1/me/save trả 409, giữ bản cục bộ, gọi GET /api/v1/me/save và đối chiếu vàng, đợt hoặc trạng thái hoàn thành, thời điểm lưu. Chọn bản server thì thay tệp cục bộ qua tệp tạm, xóa hàng đợi cũ rồi bỏ dự phòng. Chọn bản cục bộ thì gửi PUT với requestId mới và expectedRevision = serverRevision, chỉ bỏ dự phòng sau HTTP 200. Không cộng dồn tài nguyên.
- **Kết quả:** Kiểm tra phiên bản chấp nhận, lượt thắng, điểm/thời gian, số kiện/món đúng/sát thương/item; tính lại sao. `ResultValidationService` bắt buộc áp dụng các ràng buộc biên của `ValidationSummary` (`0 <= spawnedBales <= 60`, `0 <= canceledBales <= 4`, `correctByClosedBale.Count <= 60`, `0 <= usedItems <= 1`) trước khi lưu vì SQL chỉ kiểm tra kích thước JSON `<= 16384 byte`. Unique(UserId,AttemptId), INSERT ON CONFLICT DO NOTHING rồi đọc hash để phân biệt retry với dữ liệu khác 409. ResultValidationService chấp nhận 0 < DurationMs ≤ MaxDurationMs + 1000 ms (dung sai +1000 ms). Với cấu hình 120 giây, 121000 ms là biên hợp lệ, 121001 ms bị từ chối. Đồng hồ trong game vẫn kết thúc ở 120 giây.
- **Hạng:** Chọn nguyên dòng eligible, sao giảm rồi duration tăng. 3 sao80s tốt hơn 2 sao60s; 3 sao75s thay 3 sao80s. Unity vẫn cung cấp mô phỏng, bảng hạng phục vụ demo.
- **Mạng:** Persist requestId/payload trước gửi; retry có giãn cách giữ ID/nội dung. Hết phiên đăng nhập lại đúng tài khoản. Snapshot và kết quả thành công độc lập, mỗi loại có trạng thái/biên nhận riêng. Không chặn chơi khách do API khởi động nguội.

DTO request/response của các endpoint ASP.NET Core 10 là C# `record` trong `Contracts/`, dùng cấu hình web mặc định của `System.Text.Json` (`camelCase`). API trả lỗi thống nhất bằng `ProblemDetails` (RFC 7807) với trường mở rộng `errorCode` để Unity ánh xạ sang thông báo tiếng Việt.

| Điểm giao tiếp dự kiến                   | Dữ liệu và kết quả chính                                |
| :--------------------------------------- | :------------------------------------------------------ |
| POST /api/v1/auth/register, /login       | Identity tạo/kiểm tra tài khoản, cấp access/refresh.    |
| POST /api/v1/auth/refresh                | Xoay token có điều kiện, token cũ không dùng lại.       |
| POST /api/v1/auth/logout                 | Thu hồi phiên; retry phiên đã thu hồi thành công.       |
| GET /api/v1/me/save                      | Snapshot và revision.                                   |
| PUT /api/v1/me/save                      | RequestID, expectedRevision, checkpoint; ghi nguyên tử. |
| POST /api/v1/levels/{levelId}/results    | AttemptId, configVersion, score, durationMs, tóm tắt.   |
| GET /api/v1/levels/{levelId}/leaderboard | Phân trang theo màn.                                    |
| GET /api/v1/me/custom-trash              | Danh sách tối đa 5 món rác tự tạo và lượt AI trong ngày. |
| POST /api/v1/me/custom-trash             | Ảnh JPG (`<= 2 MB`), chạy pipeline AI 4 bước, lưu DB/Storage. |
| DELETE /api/v1/me/custom-trash/{id}      | Xóa đồng thời bản ghi `UserCustomTrash` và file Supabase Storage. |

400 cho cấu trúc/ràng buộc sai,401 thiếu xác thực,409 xung đột revision/ID khác nội dung. Log ghi ID và loại lỗi, không password/token/chuỗi kết nối. Backend phải đăng ký v3_3 trước nhận kết quả tương ứng.

### 5.7 Menu, Cài đặt và Bản đồ

- MainMenu có Intro có thể bỏ qua, lựa chọn khách/đăng nhập, Menu. Phát xong/bỏ qua cùng ghi cờ thiết bị.
- Chọn màn Cái Răng; màn khác chỉ khi có nội dung hoặc nhãn Sắp ra mắt. Không coi có điểm trên bản đồ là đã triển khai.
- HUD vàng, điểm, đợt, nhịp nghỉ, sức chứa; boss thêm HP/giờ/đợt kiện liên tục/item. Kho phân biệt Loose/Block, đơn hiển thị SKU/lượng/thưởng đã sinh; shop hiện cấp/giá.
- UI 9-slice, TextMeshPro đủ dấu Việt. Âm lượng/rung lưu thiết bị, cập nhật ngay. Phase không hợp lệ khóa nút giao dịch và kiểm tra lại trong handler.
- Thắng hiện sao/thời gian, đánh dấu hoàn thành cục bộ; trạng thái gửi hạng riêng. Cutscene thắng đầu tiên thêm sau core loop, không chờ API.
- Lỗi mạng/xung đột giải thích bằng ngôn ngữ người chơi. Khi Pause, che kín sân chơi. Khôi phục sau khi ứng dụng bị đóng theo mục 5.4.

### 5.8 Chức năng Camera AI (Rác tự tạo) & Tích hợp Supabase Storage

- **Bảo mật khóa API:** Toàn bộ khóa API của **Gemini API**, **Cloudflare Workers AI** và **Supabase Storage** chỉ được nạp qua `Options Pattern` từ `dotnet user-secrets` (máy dev) hoặc `Environment Variables` (Render); tuyệt đối không lưu trong Unity Client/APK hay ghi vào log.
- **Kiểm tra trước khi gọi AI (`POST /api/v1/me/custom-trash`):** Lấy `UserId` từ Bearer JWT. Kiểm tra đầu vào `multipart/form-data`: từ chối file vượt quá `2 MB` (`400 INVALID_INPUT`). Truy vấn `"UserCustomTrash"` xác nhận tài khoản có `< 5` món (nếu đủ 5 trả `409 CUSTOM_TRASH_LIMIT_REACHED`) và truy vấn `"UserAiDailyQuota"` cho ngày UTC hiện tại xác nhận `UsedCount < 10` (nếu hết lượt trả `429 DAILY_LIMIT_REACHED`).
- **Luồng Backend 4 bước (trọn trong 1 API call):**
  1. **Bước 1 — Phân tích ảnh (Gemini API Free Tier):** Gọi `gemini-3.5-flash-lite` (dự phòng tuần tự `gemini-3.6-flash` và `gemini-3.8-flash` khi gặp HTTP `503`/`429` hoặc timeout). Dùng `responseSchema` ép trả về JSON chặt chẽ gồm `isTrash` (bool), `isSafe` (bool), `displayName` (string), `category` (enum `OrdinalCaseSensitive`: `Organic`, `Recyclable`, `Hazardous`) và `imagePrompt` (string). Nếu `isSafe = false` → dừng ngay, cộng 1 lượt vào `UserAiDailyQuota` và trả `400 UNSAFE_IMAGE`; nếu `isTrash = false` → dừng ngay, cộng 1 lượt và trả `400 NOT_TRASH`.
  2. **Bước 2 — Vẽ sprite 2D (Cloudflare Workers AI):** Gửi `imagePrompt` tới mô hình `flux-1-schnell` yêu cầu vẽ sprite phong cách pixel art vật phẩm đơn trên nền trắng.
  3. **Bước 3 — Xử lý ảnh tại Backend (`SixLabors.ImageSharp` 4.0):** Thực hiện tuần tự trên bộ nhớ: (a) thuật toán BFS loang từ 4 viền ảnh để xóa nền trắng và vùng bóng xám liền kề thành trong suốt; (b) Auto-Crop cắt gọn viền trong suốt thừa; (c) resize về đúng **32×32 px**; (d) nén Indexed PNG 8-bit bằng `HexadecatreeQuantizer` với `MaxColors = 32` và `Dither = null`.
  4. **Bước 4 — Lưu trữ (Supabase Storage & PostgreSQL Neon):** Upload file PNG lên bucket Supabase Storage theo đường dẫn `{UserId}/{Id}.png`; trong transaction PostgreSQL, chèn bản ghi vào `"UserCustomTrash"` (`Id`, `UserId`, `DisplayName`, `Category`, `ImageUrl`, `StoragePath`, `CreatedAt`) và tăng `"UserAiDailyQuota"."UsedCount"` thêm `1`. Trả HTTP `201` kèm đối tượng rác vừa tạo.
- **Chính sách lỗi dịch vụ AI:** Nếu cả chuỗi model Gemini hoặc Cloudflare Workers AI trả lỗi/quá tải/timeout, Backend trả `503 AI_BUSY` (`ProblemDetails`) và **không** cộng vào `"UserAiDailyQuota"."UsedCount"`.
- **Xóa đồng bộ (`DELETE /api/v1/me/custom-trash/{id}`):** Xác nhận bản ghi thuộc `UserId` đang đăng nhập; xóa đồng thời file tại `StoragePath` trên Supabase Storage và bản ghi trong `"UserCustomTrash"`, trả `204 No Content`.
- **Tách biệt Free Play & Ranked:** Rác tự tạo chỉ được nạp vào pool khi người chơi chọn **Free Play** (tỷ lệ 20% rác tự tạo / 80% rác mặc định nếu có 1–5 món, giữ nguyên tỷ lệ phân bổ 3 nhóm rác của màn và dùng chung cơ chế điểm/băng chuyền/kho/ép/bán/xử lý). Chế độ **Ranked** luôn bỏ qua danh sách rác tự tạo và không cho phép gửi kết quả Free Play lên bảng xếp hạng.

---

## 6. Các phụ lục (Sơ đồ Mermaid)

### Phụ lục A: Sơ đồ Use Case tổng quát

```mermaid
flowchart LR
    Player["👤 Người chơi"]

    subgraph GF["Green Factory — Unity, backend và dữ liệu"]
        Continue(["Bắt đầu / Tiếp tục chơi"])
        Account(["Quản lý tài khoản"])
        Sort(["Đập kiện và phân loại rác"])
        Inventory(["Quản lý kho rác"])
        Orders(["Giao đơn hàng"])
        Shop(["Mua và nâng cấp"])
        Boss(["Khiêu chiến boss"])
        Item(["Dùng vật phẩm vô hiệu hóa"])
        Settings(["Điều chỉnh cài đặt"])
        Rank(["Xem bảng xếp hạng"])

        AccountNote["«note»<br/>Đăng ký tài khoản<br/>Đăng nhập<br/>Đăng xuất"]
        ContinueNote["«note»<br/>Chọn trạm đã mở<br/>Tự tải tiến trình khi vào chơi<br/>Tự lưu ở các mốc đã quy định trong đặc tả"]
        InventoryNote["«note»<br/>Xem số lượng từng loại rác<br/>Ép theo công thức từng nhóm<br/>Bán tháo hàng tồn<br/>Trả phí xử lý rác nguy hại<br/>Chế vật phẩm vô hiệu hóa"]
        OrdersNote["«note»<br/>Xem đơn và nguyên liệu cần giao<br/>Chọn giao đơn đủ hàng<br/>Game trừ hàng, cộng vàng và tự lưu"]
        ShopNote["«note»<br/>Mua NPC phân loại<br/>Nâng tốc độ NPC<br/>Giảm tốc băng chuyền (conveyor_control)<br/>Nâng sức chứa từng thùng<br/>Mua thêm ô chứa khối"]
        SettingsNote["«note»<br/>Chỉnh âm lượng nhạc và hiệu ứng<br/>Bật / tắt tiếng và rung<br/>Áp dụng và lưu tùy chọn trên thiết bị"]
        BossNote["«note»<br/>Mỗi lần vào trận trả phí 300 vàng<br/>Chỉ cần Vàng >= 300 (có thể về đúng 0 vàng)<br/>Phân loại kiện để gây sát thương"]
        RankNote["«note»<br/>Xem hạng theo từng màn<br/>Ưu tiên số sao, rồi thời gian boss<br/>Chỉ tính lượt thắng khi đã đăng nhập"]

        Account -.- AccountNote
        Continue -.- ContinueNote
        Inventory -.- InventoryNote
        Orders -.- OrdersNote
        Shop -.- ShopNote
        Settings -.- SettingsNote
        Boss -.- BossNote
        Rank -.- RankNote
        Item -. "«extend»" .-> Boss
    end

    Player --- Continue
    Player --- Account
    Player --- Sort
    Player --- Inventory
    Player --- Orders
    Player --- Shop
    Player --- Boss
    Player --- Settings
    Player --- Rank

    classDef note fill:#fff8dc,stroke:#8a7954,color:#222,stroke-dasharray:4 3
    class AccountNote,ContinueNote,InventoryNote,OrdersNote,ShopNote,SettingsNote,BossNote,RankNote note
```

Phạm vi sơ đồ là toàn bộ Green Factory, gồm Unity, backend và cơ sở dữ liệu. Actor duy nhất là **Người chơi**; chơi khách hoặc đăng nhập là trạng thái sử dụng của cùng actor. Các đường nối liền thể hiện người chơi tham gia Use Case. Note nối nét đứt giải thích các thao tác trong Use Case.

Tự lưu, tự tải và đồng bộ tiến trình được mô tả trong luồng xử lý, yêu cầu lưu trữ và sơ đồ tuần tự. **Dùng vật phẩm vô hiệu hóa** mở rộng **Khiêu chiến boss** tại điểm mở rộng _trận đang diễn ra_, với điều kiện người chơi chọn dùng, còn vật phẩm và lượt boss chưa kết thúc. Đăng xuất yêu cầu đang có phiên đăng nhập; khả năng xem bảng hạng phụ thuộc kết nối dịch vụ.

### Phụ lục B1: Sơ đồ tuần tự giao đơn và lưu checkpoint

```mermaid
sequenceDiagram
    actor P as Người chơi
    participant UI as Panel đơn
    participant G as Bộ xử lý lệnh Unity
    participant I as Kho và vàng
    participant L as Lưu cục bộ
    P->>UI: Giao orderInstanceId
    UI->>G: DeliverOrder(instanceId)
    G->>G: Kiểm tra NormalRest và đơn chưa giao
    G->>I: Kiểm tra toàn bộ SKU, hình thức, lượng
    alt Không hợp lệ
        G-->>UI: Từ chối, không đổi kho và vàng
    else Hợp lệ
        G->>I: Trừ hàng và cộng thưởng
        G->>G: Chốt đơn đã giao
        G->>L: Snapshot qua tệp tạm
        G-->>UI: Phát sự kiện kho và vàng
    end
    P->>UI: Bấm lại cùng đơn
    UI->>G: DeliverOrder(instanceId)
    G-->>UI: Đã giao, không cộng lại
```

### Phụ lục B2: Sơ đồ tuần tự đồng bộ và gửi lại an toàn

```mermaid
sequenceDiagram
    participant U as Unity
    participant S as Save Service
    participant D as PostgreSQL
    U->>S: PUT save(requestId, expectedRevision, checkpoint)
    S->>S: Xác thực và chuẩn hóa hash
    S->>D: BEGIN và khóa dòng Identity
    S->>D: Tra receipt theo userId, requestId
    alt Có receipt cùng hash
        D-->>S: Revision cũ
        S->>D: COMMIT
        S-->>U: Trả revision cũ
    else Có receipt khác hash
        S->>D: ROLLBACK
        S-->>U: 409 tái sử dụng ID
    else Yêu cầu mới
        S->>D: Kiểm tra revision và ghi có điều kiện
        alt Revision không khớp
            S->>D: ROLLBACK
            S-->>U: 409 giữ bản cục bộ
        else Hợp lệ
            S->>D: INSERT receipt cùng transaction
            S->>D: COMMIT
            S-->>U: Revision mới
        end
    end
```

### Phụ lục C: Trạng thái vật phẩm trên băng phụ

```mermaid
stateDiagram-v2
    [*] --> OnConveyor
    OnConveyor --> HeldByPlayer: Player giữ món
    OnConveyor --> TargetedByWorker: NPC giữ nhóm hợp lệ
    HeldByPlayer --> OnConveyor: Ngoài hoặc sai thùng hoặc đầy (trả về vị trí cũ)
    TargetedByWorker --> OnConveyor: Thùng vừa đầy (trả về vị trí cũ)
    HeldByPlayer --> Stored: Đúng nhóm và còn chỗ
    TargetedByWorker --> Stored: Đúng nhóm và còn chỗ
    OnConveyor --> Fallen: Chạm hố cuối băng
    Stored --> [*]: Cộng kho và chốt đúng một lần
    Fallen --> [*]: Phạt và chốt mất một lần
```

Mỗi itemId chỉ có một trạng thái kết thúc. Món đang giữ rời băng nên không trôi và không có đồng hồ hết hạn độc lập; chỉ tính `Fallen` khi chạm hố. Thả sai có phạt nhưng chưa chốt món (và trong boss không tính vào 4/6 đúng). Callback tween/pool đến sau kết thúc không được cộng kho, phạt hoặc bộ đếm thêm lần nữa.


Xem [quy tắc biên v3.3](DECISIONS.md), [kiến trúc Unity](UNITY_ARCHITECTURE.md) và [kế hoạch triển khai](IMPLEMENTATION_PLAN.md).
