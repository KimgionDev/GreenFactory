# Kế hoạch kiểm thử Cái Răng

**Đề tài:** Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory

Chạy logic bằng Unity Test Runner EditMode với seed và đồng hồ giả. PlayMode kiểm tra scene và prefab. Backend chạy dotnet test với PostgreSQL thử nghiệm tách biệt. Ghi build, thiết bị, seed, bước tái hiện, mong đợi, thực tế và bằng chứng vào PROGRESS.

| Mã | Ca thử | Kết quả cần đạt |
|---|---|---|
| T01 | Build sạch, vào và rời màn hai lần | Một bootstrap, không nhân event hoặc mất liên kết asset |
| T02 | Import bảng hợp lệ, sau đó thử ID trùng, thiếu pool, weight âm | Cấu hình hợp lệ được tạo. Lỗi ghi rõ sheet và dòng, giữ bản tốt |
| T03 | Xả 4 kiện giãn theo tốc băng, giữ món qua cuối pha xả, đập sát hố | Đợi băng trống mới nghỉ 16 giây. Rác mới còn ít nhất 5,25 giây ở tốc cơ bản |
| T04 | Hai ngón, NPC tranh chỗ cuối, Pause khi kéo, callback sau trả pool | Một chủ và một kết quả, không vượt kho hoặc trừ lặp |
| T05 | Ép 15 rồi 16 chai, trộn chai và lon, ép 6 pin + 5 đèn + 5 chai hóa chất | Chỉ 16 chai hoặc hỗn hợp nguy hại hợp lệ. Mỗi lần thành công trừ 8 vàng |
| T06 | Tạo 100 bảng theo seed, đổi sau 2/3 đợt, tải lại, bấm giao kép | Bảng mới có đơn lẻ, không trùng. Chỉ đổi khi đủ, chỉ nhận một thưởng |
| T07 | Mua tốc độ trước NPC, mua NPC, thay nhóm, nâng `conveyor_control` cấp 1–2, thử mức đầy 19/24 và 20/24 | Chặn mua sai thứ tự, chọn đúng món gần hố, hệ số tốc độ băng hạ đúng 0,90 rồi 0,80. Cảnh báo từ 20/24 |
| T08 | Tắt app giữa đợt, giữa nghỉ, lỗi ghi hoặc hỏng file chính | Phục hồi mốc hợp lệ, không nhân tồn hay tiến độ đổi |
| T09 | Chạy B01–B08 trong SRS §4.8, thử Boss phóng rễ khóa thùng, vuốt Tay máy lên 3 lần nhổ rễ, dùng Neutralizer gây Choáng 12s, để rác rơi hố hồi +2/+10 HP | Nhổ đủ 3 lần mở thùng ngay; Neutralizer trừ 30 HP, quét rễ & chặn hồi máu 12s; xả đợt liên tục không kẹt ở kiện thứ 10 |
| T10 | Đòn cuối ở 120000 và 120001 ms, đồng thời vàng âm, hết giờ còn rác | Đúng hạn được thắng nếu vàng không âm. Quá hạn thua, vàng âm reset, dọn băng miễn phạt |
| T11 | Hai refresh song song, logout khi refresh, đổi tài khoản, đọc chéo save | Một refresh thắng, phiên cũ không hồi sinh, dữ liệu cách ly |
| T12 | Hai thiết bị cùng revision, gửi lại khi mất ACK, tái dùng ID khác nội dung | Một ghi thành công, retry nhận receipt, phân biệt hai lỗi 409 |
| T13 | Kết quả 121000/121001 ms với dữ liệu còn lại hợp lệ, retry và phân trang | API nhận biên đầu, từ chối biên sau, hạng lấy nguyên lượt tốt nhất |
| T14 | Cài APK sạch, mất mạng, nền/tiếp tục, chơi lại sau thắng | Khách chơi hết màn, giữ thành tích, nút và chữ trong safe area |
| T15 | Đo 10 đợt và boss trên Android, API warm và cold qua mạng ngoài khi tắt máy dev | Đối chiếu SRS §5.1, ghi FPS, RAM, GC, độ trễ và p95. Tách cold start |

## Kiểm thử [Game Feel](GAME_FEEL_SPEC.md)

Chạy P1 trên bản demo, ghi P2 chưa triển khai là chưa áp dụng. Dùng cùng seed và lịch input khi so sánh.

| Mã | Thao tác | Kết quả cần đạt |
|---|---|---|
| T16 | Đập hai lần, nhấc ngay khi rác bung, thả sai rồi sửa đúng, thử đầy rồi rơi | GF-01 đến GF-12 phân biệt đúng, sai, đầy. Một lần phạt mỗi sự kiện, không mất input hoặc tính lại điểm đúng boss. |
| T17 | Giao kép, đóng panel khi xu bay, mua tiếp, ép lỗi, NPC tranh chỗ | GF-13 đến GF-20 hiện đúng số dư cuối, không nhân thưởng, không báo thành công khi lệnh bị từ chối. |
| T18 | Dùng vật phẩm lúc đếm ngược (`BossCountdown`), chốt hai kiện sát nhau, Pause giây cuối và bỏ qua sao | GF-21 đến GF-28 khớp HP, số kiện và thời gian; dùng Neutralizer lúc `BossCountdown` giữ `canceledBales = 0`, trừ 30 HP, Choáng 12s và vẫn xả đợt 1 bình thường. So với lượt tắt VFX, kết quả giống nhau. |
| T19 | Đổi tab liên tục, kiểm tra 3s cuối nháy báo rồi tự đóng panel khi hết nghỉ / Bỏ qua nghỉ, xuống nền và đổi scene | Panel tự đóng đúng mốc hết nghỉ, mở lại giữa đợt thì khóa lệnh kèm lý do, UI Pause bấm được. |
| T20 | Tắt từng loại rung và SFX, mở lại app, thử trên máy thiếu rung | Cài đặt độc lập được lưu. Đọc được kết quả thả bằng hình và chữ. |
| T21 | Trả object khi tween đang chạy rồi lấy lại ngay, làm đầy pool, lặp 10 đợt và boss | Không còn callback cũ, bóng, vệt hoặc scale sai. Theo dõi số tween, GC, FPS và RAM theo T15. |
| T22 | Ghi thời điểm input và khung hình phản hồi đầu, đối chiếu bằng video tốc độ cao nếu có | Báo thiết bị, tần số quét, số mẫu và độ trễ. Kéo dưới 50 ms, UI dưới 100 ms. Đánh dấu chưa xác minh nếu độ phân giải đo không đủ. |
| T23 | Chạy mô phỏng Monte Carlo cân bằng bằng các lớp Domain trong Unity Test Runner EditMode với 5.000 lượt và seed xác định | Xuất CSV thống kê từng lượt và tổng hợp các chỉ số cân bằng; cùng cấu hình và seed cho kết quả có thể tái lập. |
| T24 | Nạp snapshot qua `IGameConfigProvider`; gọi `ITrashSpriteProvider` với `trashId` thiếu/ảnh lỗi; đổi provider Local sang provider giả | Gameplay không đọc trực tiếp ScriptableObject/`Resources`; luôn trả fallback sprite; đổi provider tại Bootstrap không sửa code gameplay. |
| T25 | Camera AI: tạo rác tự tạo thuộc đủ 3 nhóm (`Organic`, `Recyclable`, `Hazardous`) qua `NativeCamera`/`NativeGallery`; chạy Free Play và Ranked | Phân loại đúng 3 nhóm chuẩn (`OrdinalCaseSensitive`), sprite 32×32 Indexed PNG (`FilterMode.Point`, PPU 32); Free Play xuất hiện ~20% rác tự tạo / 80% mặc định và giữ tỷ lệ 3 nhóm; Ranked không xuất hiện rác tự tạo và Free Play không gửi bảng xếp hạng. |
| T26 | Camera AI: gửi ảnh không phải rác, ảnh nhạy cảm/không an toàn, và gửi trực tiếp file > 2 MB tới `POST /me/custom-trash` | Unity nén ảnh <= 512px JPG trước khi gửi; Backend dừng sớm và trả `400 NOT_TRASH`, `400 UNSAFE_IMAGE`, `400 INVALID_INPUT`; không upload Supabase Storage và không ghi `UserCustomTrash`. |
| T27 | Camera AI: tạo đủ 5 món rồi thử thêm món thứ 6; gọi AI đủ 10 lượt/ngày (UTC) rồi thử lượt thứ 11 | Đủ 5 món trả `409 CUSTOM_TRASH_LIMIT_REACHED` và UI khóa nút thêm mới (yêu cầu xóa bớt 1 món); hết 10 lượt/ngày trả `429 DAILY_LIMIT_REACHED`. |
| T28 | Camera AI: giả lập lỗi/quá tải (`503`/`429`/timeout) cho Gemini (`3.5-flash-lite` → `3.6-flash` → `3.8-flash`) và Cloudflare Workers AI (`flux-1-schnell`) | Khi fallback còn sống thì tạo thành công; khi toàn bộ chuỗi AI lỗi/quá tải trả `503 AI_BUSY` và **không** trừ vào hạn mức 10 lượt/ngày (`UserAiDailyQuota.UsedCount` giữ nguyên). |
| T29 | Camera AI: xóa rác tự tạo qua `DELETE /me/custom-trash/{id}` từ popup kết quả (nút **Xóa**) và từ danh sách 5 ô | Xóa đồng thời bản ghi trong PostgreSQL (`UserCustomTrash`), file PNG tại `StoragePath` trên Supabase Storage và cache cục bộ; mở khóa lại nút thêm mới nếu đang ở 5/5. |
| T30 | Camera AI ngoại tuyến: ngắt mạng sau khi đã cache rác tự tạo tại `Application.persistentDataPath`, mở danh sách Camera AI và vào Free Play | Vẫn vào Free Play bình thường với các món rác tự tạo đã cache qua `ITrashSpriteProvider`; khóa nút **Camera AI** và nút **Xóa** kèm thông báo *"Cần kết nối mạng"*. |

Trước phát hành, chạy lại toàn bộ ca trên bản ứng viên. Chặn phát hành khi còn lỗi mất save, nhân tài nguyên, sai kết quả, lộ phiên hoặc không cài được. Ghi riêng các mục tiêu hiệu năng chưa đạt và điều kiện đo. T24 kiểm tra hợp đồng Provider của MVP; OTA thật (nếu bật) chỉ thay provider giả bằng Remote, không nằm trong tiêu chí nghiệm thu bắt buộc.
