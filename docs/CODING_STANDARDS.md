# Quy chuẩn C# và Unity

**Đề tài:** Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory

- PascalCase cho type, property, method và event. camelCase cho tham số, _camelCase cho field riêng. Tên thời gian ghi rõ Seconds hoặc Ms. Một kiểu công khai chính mỗi file.
- Tách luật nghiệp vụ khỏi MonoBehaviour. Dùng ID ổn định, đồng hồ và nguồn ngẫu nhiên có thể thay trong test. Dùng số nguyên cho vàng và điểm, làm tròn xuống một lần khi tính thưởng.
- Không đọc ScriptableObject hoặc `Resources` trực tiếp trong Components/Presentation. Lấy cấu hình qua `IGameConfigProvider`, ảnh qua `ITrashSpriteProvider`; `TrashTypeData` không giữ `Sprite`. `GetSprite` phải trả fallback khi thiếu ảnh/lỗi tải. Chỉ Configuration cài bản Local; Remote (OTA) nếu có nằm ở Infrastructure và được lắp tại Bootstrap.
- Kiểm tra điều kiện trước khi ghi, xử lý lệnh lặp theo ID. Trả mã lỗi nghiệp vụ cho Presenter dịch. Ghi log có requestId, loại lỗi, phiên bản. Loại token và mật khẩu khỏi log.
- Đăng ký và tháo event đối xứng. Khi trả pool, dừng tween, xóa chủ giữ và hủy callback cũ. Kiểm tra ID mới trước khi xử lý callback. Theo [quy tắc DOTween](dotween_ai_coding_rules.md).
- Tránh tìm object, LINQ và tạo collection trong Update. Dùng Profiler đo trước khi tối ưu. Giới hạn Singleton ở dịch vụ xuyên scene.
- Backend dùng DI theo request, EF Core migration và transaction cho snapshot cùng receipt. Truyền CancellationToken cho I/O. Tên test theo HànhVi_ĐiềuKiện_KếtQuả.

## Quy chuẩn ghi log chẩn đoán

Mục đích là tái hiện được lỗi từ log, không phải ghi lại mọi thứ đang chạy. Xem thêm [quyết định D5](DECISIONS.md).

### Ba nhóm

| Nhóm | Dùng cho | Mức | Có trong APK release |
| --- | --- | --- | --- |
| Audit | Sự kiện nghiệp vụ không thể đảo ngược: tiền, tài nguyên, pha, kết quả màn | `D` | Không |
| Cảnh báo / Lỗi | Lệnh bị từ chối, rollback, thiếu prefab, lỗi ghi/tải, mất mạng, xung đột revision | `W` / `E` | Có |
| Cấm log | Mỗi frame, mỗi lần va chạm, mỗi món rác di chuyển, token, mật khẩu, chuỗi kết nối | — | — |

Chỉ `D` mang `[Conditional("GF_VERBOSE")]`, bật ở Editor và Development Build. Bản release không định nghĩa `GF_VERBOSE`, nên lời gọi `D` bị trình biên dịch loại bỏ hoàn toàn cùng biểu thức tham số: không cấp phát chuỗi, 0 byte GC, 0 ảnh hưởng tốc độ.

`W` và `E` **không** conditional: vẫn biên dịch trong APK release để chẩn đoán trên máy thật ở Tuần 13–14. Hai mức này chỉ chạy trên nhánh lỗi hiếm nên chi phí không đáng kể. Khi cần đo bản gần release, tạo thêm build `QA` có define `GF_VERBOSE`, không đổi cấu hình release.

### Định dạng

Một dòng ASCII trên mỗi sự kiện, không xuống dòng, `tag` và `evt` không dấu và không khoảng trắng:

```
[GF][Inv] evt=press ok=true slot=2 trashId=org_leaf in=16 qty=1 cost=8 gold=240->232 rev=57 t=18342
[GF][Wave] evt=restStart idx=3 durMs=16000 skipped=false
[GF][Order] evt=deliver orderId=ord_3 itemForm=Block trashId=org_leaf qty=1 multiplier=1.0 reward=65 gold=232->297 refresh=1 t=41020
[GF][Boss] evt=verdict baleId=bl_07 correct=5/6 wrong=1 missed=0 dmg=10 hp=42->32
```

- `tag` cố định: `Boot`, `Wave`, `Drag`, `Inv`, `Order`, `Upg`, `Boss`, `Save`, `Res`, `Net`.
- `evt` dùng snake_case; giá trị có khoảng trắng phải bọc nháy kép.
- Ghi **sau khi** trạng thái đã commit và lưu checkpoint xong; ghi `before->after` trong cùng dòng thay vì hai dòng.
- `t=` là mili giây từ lúc **bắt đầu phiên chơi** (nạp xong màn), lấy từ **đúng một `IClock`** mà luật đang dùng; Pause đóng băng `t`. Khi tải lại checkpoint giữa màn, ghi `evt=resume source=primary|backup savedT=...` trước khi chạy tiếp để log của hai phiên vẫn đối chiếu được. Không dùng `Time.time` hay `Time.unscaledTime` cho log luật vì hai nguồn này lệch với đồng hồ đếm nghỉ và đồng hồ Boss.
- Cấm token, mật khẩu, chuỗi kết nối ([REQ-SEC-02](SRS.md)). Chỉ ghi `uid=` **rút gọn** kèm `mode=guest|account` khi cần truy vết; không ghi uuid đầy đủ và không ghi `uid` ở bản release.

### Nơi được gọi

| Tầng | Quy định |
| --- | --- |
| Domain | C# thuần, không tham chiếu `UnityEngine`, **không log**. UseCase/Strategy trả `Result`/`Reason` (`WrongCategory`, `BinFull`, `PhaseLocked`, `NotEnoughGold`...) để tầng trên ghi. Nhờ vậy `T23` (5.000 lượt) không cấp phát chuỗi. |
| Application | Ghi log giao dịch và lý do từ chối ngay sau khi commit. |
| Infrastructure | Ghi log lưu/tải checkpoint, mạng, xác thực. |
| Components / Presentation | Chỉ ghi biến cố do người chơi tạo (`Drag`, kỹ năng Boss) hoặc lỗi hiển thị; không ghi lặp lại việc Application đã ghi. |

Lối thoát duy nhất: nếu Domain thật sự không biểu diễn được bằng kết quả, tiêm `IGameLogger` và truyền `NullLogger` khi chạy `T23`. Interface chỉ nhận dữ liệu thô ở nhánh lỗi hiếm, không nhận chuỗi nội suy dựng tại chỗ, và không được gọi trong vòng lặp mô phỏng. Không dùng `GameLog` tĩnh trong Domain.

### Sự kiện bắt buộc

| Tag | Sự kiện | Trường tối thiểu |
| --- | --- | --- |
| `Boot` | Mở màn và resume | `build`, `cfg`, `seed`, `level`, `mode=guest\|account`, `uid` (rút gọn, nếu có) |
| `Wave` | Bắt đầu/kết thúc đợt, bắt đầu/kết thúc nghỉ, bỏ qua nghỉ, tự đóng panel | `idx`, `phase`, `durMs`, `skipped`; `evt=autoClosePanel` khi hết giờ |
| `Drag` | Phán quyết kéo thả **rác lẻ** (`TrashDragHandler`, `IBinProcessStrategy`) | `trashId`, `bin`, `result`, `reason` |
| `Inv` | Ép khối, bán hết, xử lý nguy hại | `slot`, `trashId`, `in`, `qty`, `cost`, `gold`, `rev` |
| `Order` | Sinh đơn, giao đơn, đổi đơn | `orderId`, `itemForm`, `trashId`, `qty`, `multiplier`, `reward`, `gold`, `refresh` |
| `Upg` | Mua nâng cấp | `upgradeId`, `lv`, `cost`, `gold` |
| `Boss` | Thu phí, `BossCountdown` 3000 ms, chốt kiện, kỹ năng, kết thúc | `attemptId`, `fee`, `timeLimitMs`, `correct`, `wrong`, `missed`, `dmg`, `hp`, `bind`, `stunMs`, `canceledBales` |
| `Save` | Ghi/tải checkpoint | `rev`, `phase`, `bytes`, `source` (primary/backup), `fallback` |
| `Res` | Kết quả màn | `stars`, `score`, `durationMs`, `bales`, `bossResult` |

`BaleVerdict` **chỉ** ghi kết quả chốt một kiện Boss sau khi đủ 6 món, kèm `correct=5/6 wrong=1 missed=0` và `dmg=10` khi `>= 4/6`. Chỉ ghi thêm một dòng `Drag` cho món bị sai thùng hoặc lọt hố; không ghi từng món đúng để tránh 216 dòng mỗi trận. Sự kiện `evt=bind progress=1/3` và `evt=neutralizer canceledBales=0 stunMs=12000` thuộc `Boss` vì là mốc kiểm chứng `T18`.

`DeliverOrderUseCase` chỉ ghi phần **cộng** `reward` và `gold=before->after`, cùng `orderId`, `itemForm=Loose|Block`, `trashId`, `qty`, `multiplier`. Không ghi `blockId` (khối trong `BlockSlot` gom theo SKU, không có ID riêng) và không ghi `netAfterPressFee`: mốc 57/77 chỉ là lãi ròng lý thuyết `65/85 − 8` để kiểm cân bằng ở Tuần 5, không phải trường log. Phí ép đã trừ và đã ghi trong `PressBlockUseCase` ở tag `Inv`.

### Không ghi

- Không ghi trong `Update`, trong callback tween, mỗi lần va chạm hoặc mỗi bước di chuyển của rác.
- Không ghi từng món rác lẻ lúc spawn; chỉ ghi tổng số đã spawn khi kết thúc đợt.
- Không ghi hai lần cho cùng một giao dịch (UseCase và Presenter).
- Không ghi toàn bộ `uuid` người chơi (dùng `uid` rút gọn), token, mật khẩu, chuỗi kết nối hoặc payload đầy đủ.

### Code mẫu

```csharp
// Domain: chỉ trả lý do, không log. Application ghi log từ Reason.
public readonly struct BinProcessResult
{
    public bool Accepted { get; init; }
    public string Reason { get; init; } // WrongCategory, BinFull, PhaseLocked, MissedThreshold...
}

// Application/Infrastructure/Components/Presentation dùng facade tĩnh.
// [Conditional] xóa cả lời gọi lẫn biểu thức tham số khi thiếu define GF_VERBOSE.
public static class GameLog
{
    [Conditional("GF_VERBOSE")]
    public static void D(string tag, string evt, string data = "")
        => Debug.Log(LogLine.Format(tag, evt, data));

    public static void W(string tag, string evt, string data = "")
        => Debug.LogWarning(LogLine.Format(tag, evt, data));

    public static void E(string tag, string evt, Exception error, string data = "")
        => Debug.LogError(LogLine.Format(tag, evt, data) + " err=" + error.GetType().Name);
}

// Lối thoát, chỉ khi Domain không thể trả Reason. T23 truyền NullLogger.
// Tham số là dữ liệu thô ở nhánh lỗi hiếm; không dựng chuỗi nội suy trong vòng lặp mô phỏng.
public interface IGameLogger
{
    void Warn(string tag, string evt, string data);
    void Error(string tag, string evt, string data, Exception error);
}

public sealed class NullLogger : IGameLogger
{
    public void Warn(string tag, string evt, string data) { }
    public void Error(string tag, string evt, string data, Exception error) { }
}
```

`LogLine.Format(tag, evt, data)` là hàm thuần, tách riêng để viết unit test cho định dạng: khi `[Conditional]` đã xóa lời gọi ở build release thì chỉ còn formatter là kiểm thử được.

Khi bật `GF_VERBOSE`, đặt `Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None)` (và `Warning`) để stack trace không làm nhiễu Profiler ở Tuần 13.

Trên thiết bị, `Logcat` có thể mất dòng khi buffer đầy: với Tuần 13–14, bật thêm vòng đệm ghi ra `Application.persistentDataPath`, giới hạn dung lượng và xoay vòng tệp.
