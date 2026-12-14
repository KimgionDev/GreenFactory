# Giao diện Android

**Đề tài:** Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory

Bản APK Unity khóa cố định màn hình ngang (**Landscape**), neo HUD trong safe area và kiểm tra tỷ lệ **16:9** và **20:9** (không hỗ trợ xoay dọc trên APK; chế độ responsive Dọc/Ngang F12 chỉ phục vụ thử nghiệm trình duyệt ở bản web prototype). Chữ tiếng Việt đủ dấu, nhãn nhóm kèm biểu tượng. Dùng hình preview để tham khảo bố cục. Dữ liệu hiển thị theo SRS §3.1.

| Màn hình | Thao tác và phản hồi |
|---|---|
| Intro, tài khoản | Bỏ qua lưu cờ, chuyển đăng nhập. Hiện mật khẩu theo nút mắt, chỉ ghi nhớ tên. Khi chờ API vẫn chọn được Khách |
| Menu, bản đồ | Hiện tài khoản, Chơi, Cài đặt, Giới thiệu. **Scene Chọn Trạm** tách riêng toàn màn hình kiểu PvZ: **2/3 màn hình** là bản đồ hành chính **34 tỉnh/thành Việt Nam 2025 HD** (`map_vietnam_34_provinces_hd.png`, `1440×1954`) chiếu góc **camera ~70° bay sát mặt đất** (lọc mượt không răng cưa khi zoom cận cảnh, mặc định mở ở miền Nam cho người chơi vuốt/kéo bay dần từ Nam ra Bắc, dựng đứng các **Boss Standee** pixel art kèm bảng tên 6 thành phố + *QĐ. Hoàng Sa* & *QĐ. Trường Sa*, bỏ chú thích khóa/mở rườm rà), **1/3 màn hình** còn lại hiển thị gọn thông tin & kỹ năng Boss (`IBossSkillStrategy`). Xác nhận trước khi chơi lại |
| HUD | Vàng, điểm, đợt, thời gian nghỉ, sức chứa từng nhóm. Nhấn giữ thùng xem tồn. Cảnh báo 80%, báo đầy 100% |
| Kho | Tách món lẻ và khối (đính huy hiệu icon nguyên liệu nhỏ ở góc khối Hữu cơ/Tái chế để phân biệt rõ SKU). Hiện nguyên liệu, phí và tồn sau lệnh. Mỗi dòng Hữu cơ/Tái chế chỉ giữ 2 nút gọn: `Ép Khối` và `Bán hết`; mỗi dòng Nguy hại chỉ 1 nút `Xử lý hết` (tự chuyển thành xử lý tối đa `K/N` món theo vàng hiện có khi thiếu tiền xử lý cả lô). Báo thiếu chỗ hoặc thiếu tiền ngay cạnh nút |
| Đơn, shop | Ba ô đơn hiện hình thức, loại (kèm huy hiệu SKU trên đơn khối), lượng, thưởng. Hiện tiến độ đổi đơn. Shop hiển thị giá, cấp, nhóm NPC, giảm tốc băng và điều kiện bị khóa |
| Hết nghỉ | Nháy cam/đỏ cảnh báo trong 3 giây cuối; khi hết giờ nghỉ hoặc bấm Bỏ qua nghỉ thì tự động đóng panel quản lý đang mở để trả lại tầm nhìn sân khấu (nếu người chơi chủ động mở lại giữa đợt xả thì khóa nút giao dịch kèm lời nhắc) |
| Boss | Xác nhận phí và số dư, hiện đếm ngược và nút vật phẩm. Khi xả hiển thị HP, đồng hồ 120s, đợt kiện liên tục, lượng HP hồi và trạng thái Choáng/Gồng chiêu. Khi thùng bị rễ lục bình khóa, hiện mũi tên hướng dẫn vuốt Tay máy lên trên 3 lần để nhổ gốc. Nghỉ boss 6s chỉ cho bán, gửi xử lý và bỏ qua nghỉ |
| Pause, cài đặt | Che sân, tiếp tục chủ động. Âm lượng, tắt tiếng, rung, phiên bản và đăng xuất. Thoát boss báo mất lượt |
| Kết quả, hạng | Sao và thời gian cùng lượt, trạng thái gửi riêng. Có trạng thái tải, rỗng, lỗi và thử lại |
| Đồng bộ | So sánh vàng, đợt, hoàn thành, thời điểm của hai bản. Xác nhận lựa chọn trước khi thay bản lưu |

Hướng dẫn lần đầu theo ngữ cảnh, lần lượt đập kiện, kéo thả, đầy kho, giao đơn, phí và vật phẩm. Cho bỏ qua. Kiểm tra các panel bằng [kế hoạch test](TEST_PLAN.md).

## Phản hồi giao diện

Theo [Game Feel](GAME_FEEL_SPEC.md), gắn GF-07 đến GF-12 cho thùng và hố, GF-13 đến GF-20 cho giao dịch và NPC, GF-21 đến GF-28 cho boss và kết quả, GF-29 đến GF-32 cho điều hướng. Khi hết nghỉ, hiện lý do khóa ngay cả lúc panel đang chuyển động. Khi tắt rung hoặc âm thanh, vẫn thể hiện đúng, sai và đầy bằng biểu tượng và chữ.

Cài đặt có hai công tắc riêng cho rung màn hình và rung điện thoại. Lưu theo thiết bị và áp dụng ngay. Nếu máy thiếu hỗ trợ rung, vô hiệu công tắc thiết bị cùng lời giải thích.
