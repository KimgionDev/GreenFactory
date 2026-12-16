# Hợp đồng API v1 dự kiến

**Đề tài:** Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory

HTTPS, JSON camelCase, đường dẫn gốc /api/v1. DTO dạng record trong backend/src/GreenFactory.Api/Contracts. UUID cho requestId và attemptId. Thời điểm UTC ISO 8601. Dùng Bearer JWT cho save và results, lấy tài khoản từ token. Bảng hạng đọc công khai, chỉ trả tên hiển thị.

| Method và đường dẫn | Đầu vào | Phản hồi thành công |
|---|---|---|
| POST /auth/register | userName, password | 201 với userName, sau đó đăng nhập |
| POST /auth/login | userName, password | 200 với accessToken, refreshToken, expiresAt, userId |
| POST /auth/refresh | refreshToken | 200 cùng dạng login, xoay token |
| POST /auth/logout | refreshToken | 204 kể cả gửi lại phiên đã thu hồi |
| GET /me/save | Bearer | 200 với revision, formatVersion, checkpoint, updatedAt hoặc 404 SAVE_NOT_FOUND |
| PUT /me/save | requestId, expectedRevision, formatVersion, checkpoint | 200 với savedRevision |
| POST /levels/{levelId}/results | attemptId, configVersion, score, durationMs, validationSummary | 200 với attemptId, stars, isRankEligible |
| GET /levels/{levelId}/leaderboard | page, pageSize | 200 với page, pageSize, hasNext, items gồm rankPosition, displayName, stars, durationMs |
| GET /me/custom-trash | Bearer | 200 với items (tối đa 5 món gồm id, displayName, category, imageUrl, createdAt), dailyQuotaUsed, dailyQuotaRemaining, dailyQuotaLimit (10) |
| POST /me/custom-trash | Bearer, multipart/form-data (ảnh JPG <= 2 MB) | 201 với đối tượng rác tự tạo vừa lưu: id, displayName, category, imageUrl, createdAt |
| DELETE /me/custom-trash/{id} | Bearer, path id (UUID) | 204 sau khi xóa đồng thời bản ghi PostgreSQL (`UserCustomTrash`) và file PNG trên Supabase Storage |

## Giá trị ban đầu để kiểm thử

Tên 3–24 ký tự chữ Latin không dấu, số hoặc gạch dưới, so trùng không phân biệt hoa thường. Mật khẩu 10–128 ký tự, cho phép khoảng trắng. Đồng bộ cấu hình Identity với các điều kiện này. Access 15 phút, refresh 14 ngày. Trang từ 1, mặc định 20 dòng, tối đa 50. Timeout 15 giây. Kiểm tra lại sau khi đo cold start.

## Lỗi và gửi lại

ProblemDetails kèm errorCode. 400 INVALID_INPUT, INVALID_RESULT hoặc CONFIG_UNSUPPORTED. 401 SESSION_EXPIRED hoặc INVALID_CREDENTIALS. 409 USERNAME_TAKEN, REVISION_CONFLICT hoặc ID_REUSED. 429 RATE_LIMITED theo Retry-After. Chỉ mở chọn bản lưu khi có xung đột revision. Với ID_REUSED giữ payload để kiểm tra.

### Mã lỗi bổ sung cho Camera AI (`/me/custom-trash`, cập nhật 17/12/2026)

Các endpoint `/me/custom-trash` yêu cầu Bearer JWT, lấy `UserId` từ token và trả `category` theo chuẩn `OrdinalCaseSensitive` (`Organic`, `Recyclable`, `Hazardous`). Riêng `POST /me/custom-trash` thực hiện trọn 1 API call (phân tích Gemini → vẽ Cloudflare Workers AI → xử lý 32×32 `SixLabors.ImageSharp` 4.0 → upload Supabase Storage → lưu PostgreSQL) nên client đặt timeout riêng (30–45 giây) và không tự retry ngầm để tránh nhân lượt gọi AI.

| HTTP | `errorCode` trong `ProblemDetails` | Ý nghĩa và chính sách hạn mức |
|---|---|---|
| 400 | `NOT_TRASH` | Ảnh gửi lên không phải rác thải (`isTrash = false`). |
| 400 | `UNSAFE_IMAGE` | Ảnh không an toàn hoặc chứa nội dung nhạy cảm (`isSafe = false`). |
| 409 | `CUSTOM_TRASH_LIMIT_REACHED` | Tài khoản đã đạt tối đa 5 món rác tự tạo; cần xóa bớt trước khi thêm. |
| 429 | `DAILY_LIMIT_REACHED` | Tài khoản đã dùng hết hạn mức 10 lượt gọi AI trong ngày (UTC). |
| 503 | `AI_BUSY` | Lỗi hoặc quá tải từ Gemini API / Cloudflare Workers AI — **không** trừ vào hạn mức 10 lượt/ngày. |

Khi mất mạng, timeout hoặc 5xx, GET và lệnh có ID chống lặp thử lại sau 2, 5, 15 giây rồi giữ hàng đợi. Gửi tuần tự theo tài khoản, giữ nguyên ID và nội dung. Refresh thất lạc phản hồi yêu cầu đăng nhập lại. Kết quả và snapshot có biên nhận riêng. Áp dụng kiểm tra hash, khóa và dung sai trong [SDD §5.6](SDD.md).

Checkpoint dùng schema SDD, bổ sung restRemainingMs trong NormalRest, npcGroup khi đã mua và refreshProgress. blockSlots chỉ chứa ô đã dùng. Kiểm tra SKU, sức chứa và quan hệ cấp nâng ở dịch vụ. Với save cũ thiếu bộ đếm, mặc định 0. Nếu thiếu cấu hình tương thích, giữ bản gốc và báo CONFIG_UNSUPPORTED.

## OTA cấu hình và ảnh vật phẩm

OTA không thuộc hợp đồng API v1 của MVP. Nếu bật ở Tuần 11–13 hoặc sau này, client tải một gói cấu hình/ảnh có phiên bản từ nguồn Admin/API riêng, kiểm tra hash và cache cục bộ; không thêm endpoint bắt buộc, bảng DB Admin hoặc thay đổi các endpoint trong bảng trên. Gói lỗi hoặc thiếu ảnh phải giữ bản Local/fallback, không làm hỏng phiên đang chơi.
