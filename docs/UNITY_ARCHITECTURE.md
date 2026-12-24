# Kiến trúc Unity 6 • Cái Răng

**Đề tài:** Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory

## Khởi động và vòng đời

Bootstrap.unity tạo GameBootstrapper một lần, nạp cấu hình đã kiểm tra, khởi tạo DOTween, kho lưu, phiên tài khoản và API. Cấu hình và ảnh vật phẩm đi qua `IGameConfigProvider`/`ITrashSpriteProvider`; bản Local đọc ScriptableObject trong MVP. Dùng constructor injection cho lớp C# và Initialize cho MonoBehaviour sau khi gắn tham chiếu Inspector. Chỉ giữ dịch vụ dùng xuyên scene ở gốc ứng dụng.

MainMenu → WorldMap → Level_CaiRang. Truyền account scope và levelId qua SceneRouter. LevelInstaller tạo LevelSession từ checkpoint hoặc Levels, tạo pool, liên kết presenter rồi mới bật input. Khi rời màn, khóa input, lưu mốc hợp lệ, tháo event, hủy tác vụ theo phiên và thu hồi pool. Hủy phản hồi đến muộn theo sessionId.

## Assembly và trách nhiệm

Mỗi thư mục dưới Assets/Scripts dùng namespace và asmdef GreenFactory.<Tên thư mục>. Mũi tên trong bảng phụ thuộc đi từ module sử dụng đến module được gọi.

| Thư mục | Tham chiếu nội bộ | Trách nhiệm |
|---|---|---|
| Domain | Không | LevelSession, WaveStateMachine, Inventory, OrderBoard, Worker, BossAttempt. C# thuần. Giữ `GameConfigSnapshot`/`TrashTypeData` bất biến; `TrashTypeData` chỉ có `trashId` và thông số, không chứa `UnityEngine.Sprite` |
| Application | Domain | Command, use case và các interface `IClock`, `ICheckpointStore`, `IGameApi`, `IRandomSource`, `IGameConfigProvider`, `ITrashSpriteProvider` |
| Configuration | Application, Domain | Chuyển ScriptableObject thành `GameConfigSnapshot` của Domain. Là bộ dữ liệu gốc và nguồn dự phòng offline; cài `LocalGameConfigProvider`/`LocalTrashSpriteProvider` |
| Infrastructure | Application, Domain | Adapter lưu JSON, HTTP, hàng đợi theo tài khoản và cache/nạp ảnh Camera AI (`Application.persistentDataPath`). Chỗ dự kiến đặt `RemoteConfigProvider`/`RemoteTrashSpriteProvider` nếu bật OTA |
| Components | Application, Domain | Pool, collider, input, chuyển động và hiển thị vật thể. Chỉ lấy dữ liệu/ảnh qua provider, không đọc trực tiếp ScriptableObject hay Resources |
| Presentation | Application, Domain | MVP cho HUD, kho, cửa hàng và hạng. View nhận input, Presenter đọc trạng thái qua sự kiện; chỉ lấy dữ liệu/ảnh qua provider |
| Bootstrap | Các module trên | Ghép phụ thuộc và quản lý scene. MVP lắp bản Local; khi bật OTA chỉ đổi chỗ khởi tạo sang provider Remote |

Phụ thuộc gói ngoài thực tế của 3 `.asmdef`: `Components` và `Presentation` tham chiếu thêm `DOTween.Modules`, `Unity.TextMeshPro`, `Unity.InputSystem`; `Bootstrap` tham chiếu thêm `DOTween.Modules` (giữ `Domain` `noEngineReferences: true`).

Assets/Editor/BalanceImporter chỉ chạy Editor. Kiểm tra 12 bảng theo SDD §4.2 trước khi ghi asset. ImportRules là hướng dẫn. Các quy tắc mới chưa có cột số riêng dùng GameplayRules.asset theo phiên bản, gồm ngưỡng cảnh báo, giới hạn điểm sinh, đếm ngược và chu kỳ đổi đơn. Tránh sao chép giá trị đã có cột Excel.

## Cấu hình, ảnh vật phẩm và cửa OTA

MVP dùng luồng Excel → ScriptableObject → `GameConfigSnapshot` và giữ nguyên hợp đồng `cai_rang_v3_3`. OTA (cập nhật động TrashTypes và ảnh 2D từ Admin/API) là phần mở rộng tùy chọn ở Tuần 11–13 nếu hoàn thành lõi sớm, hoặc đưa vào Hướng phát triển tương lai; **không** thuộc phạm vi bắt buộc và **không** thêm bảng DB Admin.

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

- `GameBootstrapper` lắp `LocalGameConfigProvider` và `LocalTrashSpriteProvider` trong giai đoạn chính. Hai lớp Local nằm ở Configuration, đọc ScriptableObject, chuyển sang `GameConfigSnapshot` bất biến và giữ ScriptableObject làm nguồn dự phòng offline.
- `TrashFactory`, HUD, Kho và Đơn hàng chỉ nhận dữ liệu qua `IGameConfigProvider`, ảnh qua `ITrashSpriteProvider`; không đọc trực tiếp ScriptableObject hoặc `Resources`.
- `ITrashSpriteProvider.GetSprite(trashId)` luôn trả về ảnh mặc định dự phòng (fallback sprite) khi thiếu ảnh, lỗi tải hoặc `trashId` không tồn tại. Fallback do provider giữ, không nằm trong Domain.
- Khi bật OTA sau này, chỉ thêm `RemoteConfigProvider` và `RemoteTrashSpriteProvider` trong Infrastructure: tải JSON/PNG có phiên bản, kiểm tra hợp lệ rồi cache tại `Application.persistentDataPath`. Sau đó đổi chỗ khởi tạo tại Bootstrap; code gameplay, 7 `.asmdef` và `GameConfigSnapshot` không đổi.
- OTA chỉ là kênh phân phối snapshot cùng cấu trúc; không thay hợp đồng Excel `cai_rang_v3_3`, không thêm endpoint/bảng Admin vào MVP và không bắt buộc triển khai trong 15 tuần.

## Tích hợp Camera AI (Rác tự tạo) qua Infrastructure

Theo [D8](DECISIONS.md), Camera AI dùng lại đúng hợp đồng `ITrashSpriteProvider` và kiến trúc 7 `.asmdef` hiện có — **không** thêm assembly mới và **không** đưa `UnityEngine.Sprite` vào `Domain`:

- **Domain & Application:** `Domain` giữ nguyên C# thuần (`noEngineReferences: true`), chỉ nhận metadata bất biến của rác tự tạo (`id`, `displayName`, `category` thuộc `Organic`/`Recyclable`/`Hazardous`). `Application` định nghĩa interface dịch vụ/lưu cache (`ICustomTrashService`, `ICustomTrashCacheStore`) bên cạnh `ITrashSpriteProvider.GetSprite(string trashId)`.
- **Infrastructure — Nạp & cache sprite cục bộ:**
  - `CustomTrashCacheStore` lưu bản sao file PNG 32×32 và tệp metadata JSON theo `userId` trong `Application.persistentDataPath` (Internal storage theo [D6](DECISIONS.md)).
  - `CompositeTrashSpriteProvider` (nằm trong `Infrastructure`, bọc `LocalTrashSpriteProvider`) tra ảnh mặc định từ `LocalTrashSpriteProvider` và ảnh rác tự tạo từ cache cục bộ bằng `Texture2D.LoadImage` với `FilterMode.Point` và `PPU = 32` (`Sprite.Create(..., pixelsPerUnit: 32f)`). Nếu file PNG thiếu hoặc hỏng, vẫn trả fallback sprite chuẩn để không làm gián đoạn Free Play.
  - Adapter chọn ảnh bọc `NativeCamera` (Camera trực tiếp) và `NativeGallery` (Thư viện), tự nén ảnh về JPG tối đa `512 px` trước khi gửi `POST /api/v1/me/custom-trash`.
- **Bootstrap & Tách biệt chế độ:** `GameBootstrapper` lắp `CompositeTrashSpriteProvider` cho `ITrashSpriteProvider`; `TrashFactory`, HUD, Kho và Đơn hàng giữ nguyên không phải sửa code hiển thị. Khi vào **Free Play**, phiên chơi nạp danh sách rác tự tạo từ cache (tỷ lệ 20% rác tự tạo / 80% rác mặc định khi có 1–5 món, giữ nguyên tỷ lệ 3 nhóm); khi vào **Ranked**, phiên chơi bỏ qua hoàn toàn rác tự tạo.
- **Ngoại tuyến:** Khi mất mạng, `CompositeTrashSpriteProvider` và `CustomTrashCacheStore` vẫn đọc PNG + metadata từ `Application.persistentDataPath` để người chơi vào Free Play bình thường; tầng Presentation khóa nút **Camera AI** và **Xóa** kèm thông báo *"Cần kết nối mạng"*.

## Luồng lệnh

PressPanel → InventoryPresenter → PressBlockUseCase.Execute(command) → kiểm tra phase, ID, tồn, phí, ô → tạo trạng thái mới → ghi checkpoint → công bố trạng thái và sự kiện → HUD. Lỗi ghi giữ trạng thái trước lệnh và cho thử lại. Tuần tự hóa thao tác trên cùng phiên. Facade của màn chỉ chuyển tiếp lệnh.

NormalBurst → Drain → NormalRest → NormalBurst hoặc BossCountdown → vòng lặp BossBurst → BossDrain → BossRest liên tục cho tới khi Boss về 0 HP hoặc hết 120 giây. Pause ghi nhớ pha gốc. Kết quả theo [D3](DECISIONS.md).

## Game Feel trong Presentation

Đặt module tại Assets/Scripts/Presentation/GameFeel. GameBootstrapper khởi tạo AnimationBootstrapper một lần. LevelInstaller cấp GameFeelService theo phiên, truyền preset và các adapter đã cấu hình. Presenter phát phản hồi cục bộ khi nhấn, còn phản hồi kết quả lấy từ sự kiện đã chốt theo [đặc tả](GAME_FEEL_SPEC.md).

| Nguồn | Thành phần nhận | Trách nhiệm |
|---|---|---|
| Input và Presenter | ButtonFeedback, PanelTransition | Nhấn, hủy, đóng mở, khóa chạm |
| Kéo thả (`TrashDragHandler`) | RobotArmView | Lao đầu kẹp (`1_3_robot_arm_claw`) + thân đốt (`1_4_arm_segment`) từ mép trên xuống bám món đang giữ, mở ngàm và thu về khi thả hoặc Pause |
| Sự kiện kiện và thùng | HitFlashController, ParticleEffectPool | Tra cứu Visual theo ID, phát hạt tại vị trí đã chụp trước khi thu hồi |
| Thay đổi tồn và vàng | FloatingTextController, CoinFlyController | Hiển thị chênh lệch đúng một lần theo ID giao dịch, đọc số dư mới nhất |
| BossAttempt | HealthBarAnimator, CameraShakeController | Đọc HP và thời gian thật, giới hạn rung lớp hình |
| Tín hiệu cần rung | HapticService qua interface | Kiểm tra thiết bị, tùy chọn và khoảng cách giữa lần rung |

Tách tín hiệu hình ảnh khỏi lệnh nghiệp vụ. Nếu một giao dịch phát nhiều event, chỉ sự kiện thay đổi số dư sinh chữ vàng. Khi tải checkpoint chỉ vẽ trạng thái hiện tại. Hủy đăng ký trước khi trả pool. Callback phải khớp sessionId và ID lần thuê object. Lỗi hoặc thiếu prefab VFX vẫn cho Presenter cập nhật chữ và số.
