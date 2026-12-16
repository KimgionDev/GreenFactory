# ĐẶC TẢ YÊU CẦU PHẦN MỀM (SRS)

# Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory

**Phiên bản 3.3 (bản rà soát)**

**Được chuẩn bị bởi:**
- Nguyễn Ngọc Đức Phát - B2303840

**Giảng viên hướng dẫn:** [Chưa xác nhận]

**Trường CNTT&TT – Đại học Cần Thơ**
**Ngày rà soát:** 17/12/2026

---

## Mục Lục

1. Giới thiệu
   1.1 Mục tiêu
   1.2 Phạm vi sản phẩm
   1.3 Bảng chú giải thuật ngữ
   1.4 Tài liệu tham khảo
   1.5 Bố cục tài liệu
2. Mô tả tổng quan
   2.1 Bối cảnh của sản phẩm
   2.2 Các chức năng của sản phẩm
   2.3 Đặc điểm người sử dụng
   2.4 Môi trường vận hành
   2.5 Các ràng buộc về thực thi và thiết kế
   2.6 Các giả định và phụ thuộc
3. Các yêu cầu giao tiếp bên ngoài
   3.1 Giao diện người sử dụng
   3.2 Giao tiếp phần cứng
   3.3 Giao tiếp phần mềm
   3.4 Giao tiếp truyền thông tin
4. Các tính năng của hệ thống
   4.1 Xác thực người dùng
   4.2 Gameplay - Đập kiện rác hỗn hợp ngẫu nhiên
   4.3 Gameplay - Kéo thả bằng Tay máy & Lính phân loại tự động
   4.4 Quản lý tài nguyên, kho và ép khối
   4.5 Hệ thống Nâng cấp
   4.6 Bản đồ và Mở khóa tỉnh
   4.7 Đơn hàng ngẫu nhiên & Xử lý hàng tồn
   4.8 Khiêu chiến Boss, số sao và xếp hạng
   4.9 Cutscene & Hướng dẫn
   4.10 Lưu và tải tiến trình tự động
   4.11 Menu và Cài đặt
   4.12 Camera AI (Rác tự tạo) & Chế độ Free Play
5. Các yêu cầu phi chức năng
   5.1 Yêu cầu thực thi
   5.2 Yêu cầu an toàn
   5.3 Yêu cầu bảo mật
   5.4 Các đặc điểm chất lượng phần mềm
   5.5 Các quy tắc nghiệp vụ
6. Các yêu cầu khác
   6.1 Yêu cầu về cơ sở dữ liệu và lưu trữ
   6.2 Yêu cầu về văn hóa - ngôn ngữ
   6.3 Yêu cầu về pháp lý và bản quyền
   6.4 Mục tiêu tái sử dụng và mở rộng
   Phụ lục A: Các mô hình phân tích
   Phụ lục B: TBD - Danh sách sẽ được xác định

---

## Theo dõi phiên bản tài liệu

| Tên                  | Ngày   | Lý do thay đổi                                                                                                                                             | Phiên bản |
|:---------------------|:-------|:-----------------------------------------------------------------------------------------------------------------------------------------------------------|:----------|
| Nguyễn Ngọc Đức Phát | [Ngày] | Khởi tạo tài liệu                                                                                                                                          | 1.0       |
| Nguyễn Ngọc Đức Phát | [Ngày] | Reboot gameplay sang Nhà máy phân loại. Nâng cấp công nghệ lên Unity 6 LTS, ASP.NET Core 10, SQL Server 2025, tích hợp n8n AI Pipeline, Gemini API.        | 2.0       |
| Nguyễn Ngọc Đức Phát | [Ngày] | **Bổ sung hệ thống phản hồi Game Feel (thông qua thư viện DOTween cho UI Juice & Procedural Animation), cập nhật REQ-UI-03, REQ-PERF-02, ngoại lệ Bom nổ.** | **2.1**   |
| Nguyễn Ngọc Đức Phát | 10/11/2026 | Đồng bộ phạm vi MVP, tiến trình, AFK, luật gameplay và thiết kế UI. | **2.2** |
| Nguyễn Ngọc Đức Phát | 17/11/2026 | Giữ bố cục gốc, cập nhật vòng chơi ngẫu nhiên, kho, đơn, boss, lưu/xếp hạng và Render–Neon theo cai_rang_v3_2. | **3.2** |
| Nguyễn Ngọc Đức Phát | 06/12/2026 | Chốt quy tắc chơi thử, kiến trúc Unity và kế hoạch kiểm thử. | **3.3** |
| Nguyễn Ngọc Đức Phát | 09/12/2026 | Hiệu chỉnh cân bằng sau Playtest Web Prototype: tốc băng 0,8× (15s/17,5s), nghỉ thường 16s, hạn Boss 120s, thêm nâng cấp `conveyor_control`. | **3.3** |
| Nguyễn Ngọc Đức Phát | 17/12/2026 | Bổ sung đặc tả tính năng Camera AI (Rác tự tạo) trong chế độ Free Play, quyền Android Camera/Photo Picker, bảo mật API Key Backend và hành vi ngoại tuyến theo D8. | **3.3** |

Các phiên bản trước ghi lịch sử thay đổi. Yêu cầu hiện hành theo phiên bản 3.3 dưới đây.

---

## 1. Giới thiệu

### 1.1 Mục tiêu
Tài liệu Đặc tả Yêu cầu Phần mềm (SRS) này mô tả chi tiết các yêu cầu chức năng và phi chức năng của trò chơi **"Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory"**. Mục tiêu của tài liệu nhằm:
- Cung cấp cơ sở thống nhất về yêu cầu, phạm vi và luật chơi cốt lõi giữa sinh viên thực hiện, giảng viên hướng dẫn và hội đồng đánh giá đồ án tốt nghiệp.
- Làm đầu vào cho kiến trúc Client-Server, dữ liệu PostgreSQL, logic Unity 6 kèm Game Feel bằng DOTween và Backend ASP.NET Core 10.
- Đảm bảo nhất quán từ đập kiện hỗn hợp ngẫu nhiên, phân loại, kho và đơn hàng đến nâng cấp, boss, số sao và lưu kết quả.

### 1.2 Phạm vi sản phẩm
**Green Factory** là game 2D Quản lý & Phân loại (Management / Sorting) kết hợp thao tác Arcade. Người chơi vừa trực tiếp đập kiện, kéo thả rác, vừa quản lý kho và trạm. Client phát triển bằng **Unity 6 LTS**, bản demo mục tiêu là **APK Android đã ký**.
- **Mục đích:** Phục vụ đồ án tốt nghiệp ngành Kỹ thuật phần mềm, giáo dục môi trường qua quản lý hàng tồn và đầu ra của các nhóm rác.
- **Phạm vi tính năng:** Đợt hỗn hợp ngẫu nhiên lặp liên tục, kho lẻ/khối, đơn ngẫu nhiên, ép, bán tháo, gửi xử lý, chế, NPC, nâng cấp, boss, sao, lưu khách và dịch vụ tài khoản/lưu cloud/xếp hạng.
- **Phạm vi đồ án:** Một người trong 15 tuần, một màn hoàn chỉnh Cái Răng, Cần Thơ từ đầu đến kết quả boss. Trạm khác là concept.
- **Tính năng tùy chọn trong kỳ:** Mua vàng/vật phẩm bằng tiền thật có thể cân nhắc khi phần chính xong và còn thời gian; quyền dùng hàng mua trong lượt tính hạng cần chốt trước tích hợp.
- **Phát hành dự kiến:** APK miễn phí trên itch.io, kèm hướng dẫn, ảnh và video; API Docker trên Render, PostgreSQL trên Neon.

### 1.3 Bảng chú giải thuật ngữ
| STT | Thuật ngữ / Từ viết tắt | Định nghĩa / Giải thích |
|:----|:------------------------|:-----------------------|
| 1 | Burst (Đợt) | Nhóm kiện xả trong một khoảng thời gian, nghỉ rồi lặp trong vòng thường. |
| 2 | Pool và trọng số | Danh mục ứng viên với trọng số tương đối để chọn ngẫu nhiên. |
| 3 | Kho rác lẻ | Số đếm theo loại, sức chứa theo tổng món trong nhóm thùng. |
| 4 | Khối | Giữ mã nguyên liệu với hữu cơ/tái chế, nguy hại dùng hazardous_mixed. |
| 5 | Bale | Kiện hỗn hợp trên băng chính, khi vỡ sinh rác lẻ. |
| 6 | NPC Sorter | Lính phân loại hữu cơ hoặc tái chế theo chu kỳ. |
| 7 | JWT | Access token xác thực API, kết hợp refresh token. |
| 8 | EF Core 10 | ORM của Microsoft cho .NET 10. |
| 9 | Repository Pattern | Tổ chức truy cập dữ liệu theo nghiệp vụ. |
| 10 | Lượt khiêu chiến | Một lần trả phí boss, có ID/thời gian/kết quả riêng. |
| 11 | DOTween | Thư viện chuyển động và phản hồi UI/Game Feel trong Unity. |
| 12 | Checkpoint / revision | Bản lưu và số phiên bản kiểm tra xung đột đồng bộ. |

### 1.4 Tài liệu tham khảo
- [Game Design Document (GDD)](GDD.md) và [Software Design Document (SDD)](SDD.md).
- [Bảng cân bằng cai_rang_v3_3](GreenFactory_Balance.xlsx), 12 bảng dữ liệu và quy tắc định dạng.
- [Schema PostgreSQL tham chiếu](schema.postgresql.sql).
- [Quy tắc DOTween của dự án](dotween_ai_coding_rules.md) quy định AnimationBootstrapper với 2000 tweeners và 200 sequences.

### 1.5 Bố cục tài liệu
- **Phần 1 - Giới thiệu:** Mục tiêu, phạm vi, thuật ngữ, tài liệu tham khảo.
- **Phần 2 - Mô tả tổng quan:** Bối cảnh, chức năng, môi trường vận hành, ràng buộc.
- **Phần 3 - Giao tiếp bên ngoài:** Giao diện người dùng, phần cứng, phần mềm, truyền thông.
- **Phần 4 - Các tính năng của hệ thống:** Đặc tả chi tiết từng tính năng và bảng thông số.
- **Phần 5 - Yêu cầu phi chức năng:** Hiệu năng, an toàn, bảo mật, chất lượng, quy tắc nghiệp vụ.
- **Phần 6 - Các yêu cầu khác:** Cơ sở dữ liệu, văn hóa, pháp lý và Phụ lục sơ đồ phân tích.

---

## 2. Mô tả tổng quan

### 2.1 Bối cảnh của sản phẩm
Green Factory là trò chơi 2D theo kiến trúc Client-Server. Người chơi vận hành trạm Cái Răng, chọn giữ hàng cho đơn tốt, ép khối hoặc dọn kho để nhận rác tiếp.

Hệ thống gồm bốn thành phần chính:
- **Unity 6 LTS Client:** Gameplay, ngẫu nhiên, vàng, điểm, kho, NPC, boss và lưu cục bộ; DOTween/Particle System cho phản hồi.
- **ASP.NET Core 10 Backend trên Render:** API HTTPS dự kiến cho tài khoản, lưu cloud và hạng, chạy Docker.
- **PostgreSQL trên Neon:** Tài khoản, checkpoint, receipt và kết quả thắng đã được API kiểm tra.
- **itch.io:** Trang demo và phân phối APK Android cùng tư liệu.

### 2.2 Các chức năng của sản phẩm
- **Xác thực:** Đăng ký, đăng nhập, đăng xuất, làm mới phiên.
- **Gameplay & Game Feel:** Đập kiện hỗn hợp, kéo rác vào ba thùng, phối hợp NPC và DOTween.
- **Kho và tài nguyên:** Đếm rác theo loại, sức chứa theo nhóm, ép và cất khối.
- **Đơn hàng và đầu ra:** Mẫu, SKU và số lượng ngẫu nhiên; bán tháo, xử lý nguy hại, chế vật phẩm.
- **Nâng cấp:** Sức chứa từng thùng, ô khối, tốc độ băng chuyền, NPC và chu kỳ.
- **Boss và tiến trình:** Phí từng lượt, kết quả theo kiện, vật phẩm, sao và hạng.
- **Tiện ích:** Cutscene, tutorial, lưu khách, đồng bộ, menu/cài đặt.

### 2.3 Đặc điểm người sử dụng
| Nhóm người dùng | Vai trò trong hệ thống | Đặc điểm và yêu cầu chính |
|:----------------|:-----------------------|:--------------------------|
| **Người chơi (Player)** | Vận hành, phân loại và quản lý kho. | Giải trí/học hỏi, kỹ năng cơ bản, cần cảm ứng trực quan và chơi khách. |
| **Giảng viên / HĐ chấm** | Đánh giá đồ án tốt nghiệp. | Quan tâm SOLID, Design Patterns, .NET 10, PostgreSQL và vòng chơi ổn định. |
| **Quản trị viên (Admin)** | Quản lý cấu hình/dịch vụ. | Dùng công cụ quản trị môi trường triển khai, cơ sở dữ liệu và log. |

*Trong đồ án, công cụ vận hành dịch vụ dành cho người phát triển. UI người chơi tập trung vào trạm và tài khoản.* UCD tổng quan dùng một actor Người chơi; giảng viên là bên đánh giá, còn công việc quản trị dịch vụ được mô tả trong phần vận hành.

### 2.4 Môi trường vận hành
- **Máy chủ:** ASP.NET Core 10 trong Docker trên Render, API HTTPS và EF Core 10/Npgsql.
- **CSDL:** PostgreSQL trên Neon, kết nối TLS và bí mật phía API.
- **Client:** Unity 6 (phiên bản mục tiêu 6000.3.23f1), URP 2D, Android, Input System, UnityWebRequest/bất đồng bộ và DOTween. Chuột hỗ trợ kiểm thử Editor.
- **Phân phối:** APK đã ký qua itch.io; kiểm tra Android tối thiểu trên thiết bị mục tiêu.
- **Điều kiện dịch vụ:** Gói miễn phí có hạn mức/khởi động nguội. Khách vẫn chơi khi dịch vụ chờ phản hồi. Đây là môi trường đích dự kiến triển khai.

### 2.5 Các ràng buộc về thực thi và thiết kế
- **Nền tảng:** C# Unity 6 và ASP.NET Core 10.
- **CSDL:** EF Core 10/Npgsql, migration PostgreSQL, Repository, DI và Options theo SDD.
- **Prefab hướng dữ liệu:** ID, nhóm, Sprite và prefab dùng chung; workbook là nguồn thông số, công cụ nhập sẽ xây khi triển khai. Gameplay/UI đọc cấu hình và ảnh qua `IGameConfigProvider`/`ITrashSpriteProvider`; ScriptableObject chỉ là nguồn Local của MVP, không bị đọc trực tiếp trong Components/Presentation.
- **Mẫu thiết kế:** FSM, Component, Pool, Observer, Factory, Strategy; Singleton giới hạn cho hạ tầng dùng chung.
- **Giao diện:** Pixel Art, phông đủ dấu và DOTween.
- **Bảo mật:** Identity băm mật khẩu, access token ngắn hạn, refresh ngẫu nhiên lưu hash.
- **Hiệu năng:** Mục tiêu đo ở 5.1.

### 2.6 Các giả định và phụ thuộc
- **Giả định:** Gameplay và lưu khách cục bộ; Internet dùng cho tài khoản, đồng bộ và hạng.
- **Cấu hình thử:** cai_rang_v3_3 có Levels, TrashTypes, TrashPools, Waves, OrderBoards, OrderTemplates, OrderPools, OrderLines, Recipes, Upgrades, Bosses, Scoring, ImportRules. Giá trị có trạng thái Playtest.
- **OTA:** Cập nhật động TrashTypes/ảnh 2D từ Admin/API là mở rộng tùy chọn Tuần 11–13 hoặc Hướng phát triển tương lai; không thuộc MVP, không thêm bảng DB Admin và không thay hợp đồng `cai_rang_v3_3`.
- **Phụ thuộc:** Unity 6, DOTween, .NET 10 SDK, EF Core/Npgsql và tài khoản dịch vụ khi triển khai.
- **Demo:** Sau triển khai cần truy cập từ ngoài mạng phát triển khi máy phát triển tắt.

---

## 3. Các yêu cầu giao tiếp bên ngoài

### 3.1 Giao diện người sử dụng
**Yêu cầu chung về giao diện:**
- **REQ-UI-01:** Pixel Art 2D Top-down 3/4 thống nhất, rác tham chiếu 32x32.
- **REQ-UI-02:** HUD vàng, điểm, đợt và sức chứa; boss thêm máu, đồng hồ, tiến độ kiện và vật phẩm; Observer cập nhật sau giao dịch.
- **REQ-UI-03 (Game Feel & Juice):** Phản hồi thị giác mục tiêu dưới 0,1 giây bằng DOTween/Particle System:
  - **Rung/nảy trong boss:** Dùng DOTween để phản hồi khi kiện vỡ hoặc boss nhận sát thương. Không dùng Time.timeScale cho Hit Stop.
  - **Squash & Stretch:** Thùng nảy khi nhận rác.
  - **Delayed Bar:** Bóng trễ thanh máu boss.
  - **Floating Text:** Thay đổi vàng, điểm và sát thương.
  - **Typewriter:** Chữ hướng dẫn/thoại có thể bỏ qua.
- **REQ-UI-07:** Các hiệu ứng P1 trong [đặc tả Game Feel](GAME_FEEL_SPEC.md) là tiêu chí demo. Đo độ trễ tới khung hình phản hồi đầu tiên. Kiểm tra kéo thả dưới 50 ms và phản hồi UI dưới 100 ms theo REQ-PERF-01.
- **REQ-UI-08:** Tắt rung camera, rung thiết bị và âm thanh độc lập. Luật chơi, vùng chạm, thời gian và kết quả giữ nguyên khi tắt hiệu ứng phụ. Kiểm thử theo [T16–T22](TEST_PLAN.md).
- **REQ-UI-04:** Nhấn giữ/kéo/thả trên cảm ứng và chuột kiểm thử.
- **REQ-UI-05:** Rác lẻ và ô khối hiển thị riêng, nhãn/hình cùng màu thùng.
- **REQ-UI-06:** Nút boss thể hiện phí từng lượt, vàng hiện có và còn lại sau phí.

**Các màn hình giao diện chính:**
- **Đăng nhập/đăng ký:** Hiện/ẩn mật khẩu, ghi nhớ tên, chơi khách.
- **Menu và cài đặt:** REQ-MENU-01, REQ-SET-01 đến 04.
- **Bản đồ:** Cái Răng chơi được, trạm concept có trạng thái phù hợp.
- **Gameplay:** Máy xả trái; hai băng song song cùng cao độ, kiện làn sau/rác làn trước, hố có rào bên phải; NPC giữa băng phụ và thùng.
- **Kho, đơn, cửa hàng:** Mở trong NormalRest, báo thời gian còn lại (nháy cam cảnh báo trong 3 giây cuối) và có nút **Bỏ qua nghỉ**; hết nghỉ hoặc bấm Bỏ qua nghỉ tự động đóng panel, khóa giao dịch mới và xả đợt tiếp.
- **Boss/kết quả:** Máu, đồng hồ, vật phẩm, sao và thời gian lượt thắng.
- **Lưu/hạng:** Đang đồng bộ, lỗi, xung đột và trạng thái cục bộ.

### 3.2 Giao tiếp phần cứng
- **REQ-HW-01:** Chuột và Esc cho kiểm thử Editor/PC.
- **REQ-HW-02:** Cảm ứng Android hỗ trợ kéo và tap, kiểm soát chủ giữ để hai đầu vào không lấy cùng món.
- **REQ-HW-03:** Loa/tai nghe BGM/SFX, rung theo thiết bị và cài đặt.
- **REQ-HW-04:** Camera và Thư viện ảnh Android cho tính năng Camera AI: xin quyền runtime `CAMERA` khi dùng `NativeCamera` và sử dụng Android Photo Picker / quyền đọc ảnh tương ứng khi dùng `NativeGallery`. Nếu người chơi từ chối quyền, hiển thị lý do rõ ràng và không làm gián đoạn gameplay chính.

### 3.3 Giao tiếp phần mềm
- **REQ-SW-01:** Unity 6 URP 2D, UnityWebRequest/bất đồng bộ và DOTween.
- **REQ-SW-02:** ASP.NET Core 10, EF Core 10/Npgsql và PostgreSQL Neon.
- **REQ-SW-03:** Dockerfile dự kiến trong backend/ cùng repo, Render build và chạy API.
- **REQ-SW-04:** JSON/DTO có phiên bản; kiểm tra ID/tham chiếu/kiểu/phạm vi cấu hình trước dùng.

### 3.4 Giao tiếp truyền thông tin
- **REQ-COM-01:** HTTPS Client–API; chỉ API giữ bí mật PostgreSQL.
- **REQ-COM-02:** GET/POST/PUT theo SDD, xác thực tài khoản.
- **REQ-COM-03:** Lưu/kết quả có ID ổn định; cùng ID/nội dung trả kết quả cũ, khác nội dung báo xung đột.
- **REQ-COM-04:** Báo mất mạng/khởi động nguội, retry giãn cách và giữ cục bộ; phân biệt lỗi xác thực.

---

## 4. Các tính năng của hệ thống

### 4.1 Xác thực người dùng
| Thuộc tính | Mô tả |
|:-----------|:------|
| **Tên tính năng** | Xác thực người dùng (Đăng ký / Đăng nhập / Đăng xuất) |
| **Mức độ cần thiết** | Cao (Must) |
| **Tác nhân** | Người chơi |
| **Mô tả** | Tài khoản dùng lưu cloud và gửi kết quả hạng. |
| **Điều kiện tiên quyết** | Mạng cho API, khách chơi cục bộ được. |
| **Luồng sự kiện** | 1. Nhập thông tin.<br>2. Gọi đăng ký/đăng nhập.<br>3. API xác thực/cấp phiên.<br>4. Đọc bản lưu, mở menu. |
| **Luồng thay thế** | [A1] Chơi khách vùng lưu riêng.<br>[A2] Đổi tài khoản chuyển vùng lưu tương ứng. |
| **Ngoại lệ** | Sai thông tin báo lỗi; mạng/khởi động nguội báo trạng thái và cho chơi khách. |
| **Các yêu cầu chức năng** | REQ-AUTH-01: Identity băm mật khẩu.<br>REQ-AUTH-02: Access ngắn hạn, refresh ngẫu nhiên lưu hash và thay khi làm mới.<br>REQ-AUTH-03: Logout trực tuyến thu hồi refresh, xóa token thiết bị; offline báo chỉ đăng xuất cục bộ.<br>REQ-AUTH-04: Tuần tự refresh/logout, bỏ phản hồi muộn sau logout/đổi tài khoản. |

**Nghiệm thu:** Sai/đúng thông tin, mất mạng, refresh sau thu hồi và hai tài khoản có dữ liệu riêng.

### 4.2 Gameplay - Đập kiện rác hỗn hợp ngẫu nhiên
| Thuộc tính | Mô tả |
|:-----------|:------|
| **Tên tính năng** | Đập kiện rác hỗn hợp trên băng chính |
| **Mức độ cần thiết** | Cao (Must) |
| **Tác nhân** | Người chơi, hệ thống sinh kiện |
| **Mô tả** | Kiện bung các món được lấy độc lập ngẫu nhiên theo trọng số pool. |
| **Điều kiện tiên quyết** | Trong màn, `Vàng >= 0`, chưa thắng. |
| **Luồng sự kiện** | 1. Xả 4 kiện theo pha xả.<br>2. Mẫu đập 2 lần bung 6 món.<br>3. Lấy từng món từ mixed_cai_rang.<br>4. Chờ băng trống hoàn toàn (xử lý hết món/kiện cuối) rồi mới đếm ngược 16 giây nghỉ (có nút Bỏ qua nghỉ) trước khi tự lặp. |
| **Luồng thay thế** | Kiện nguyên chạm hố chịu phạt Scoring; có thể xác nhận boss trong nghỉ nếu đủ phí (`Vàng >= 300`). |
| **Ngoại lệ** | Kiện đã bung/chạm hố bỏ thao tác lặp; chuyển pha ngăn xả thừa. |
| **Các yêu cầu chức năng** | REQ-GACHA-01: Kiện trái sang phải, ID riêng.<br>REQ-GACHA-02: Thường và boss lấy từng món độc lập theo trọng số, cho phép trùng loại.<br>REQ-GACHA-03: Rung/vỡ/SFX.<br>REQ-GACHA-04: Nháy cảnh báo 3 giây cuối của pha nghỉ; khi hết 16 giây nghỉ (hoặc bấm Bỏ qua nghỉ), khóa giao dịch mới, tự động đóng các panel quản lý đang mở, phát SFX và tự lặp đến chuyển pha/thắng/`Vàng < 0`.<br>REQ-GACHA-05: Pool hợp lệ, trọng số không âm và tổng dương. |

**Chi tiết 9 loại rác cơ bản và trọng số thử:**

| Nhóm rác | Mã / Tên | Trọng số | Thùng | Đầu ra |
|:---------|:---------|:---------|:------|:-------|
| Hữu cơ | fruit_peel / Vỏ trái cây | 25 | Xanh lá | Đơn, ép, bán |
| Hữu cơ | food_scraps / Thức ăn thừa | 10 | Xanh lá | Đơn, ép, bán |
| Hữu cơ | leaves / Lá cây | 10 | Xanh lá | Đơn, ép, bán |
| Tái chế | plastic_bottle / Chai nhựa | 25 | Xanh dương | Đơn, ép, bán |
| Tái chế | drink_can / Lon nước | 10 | Xanh dương | Đơn, ép, bán |
| Tái chế | cardboard / Bìa carton | 10 | Xanh dương | Đơn, ép, bán |
| Nguy hại | used_battery / Pin cũ | 4 | Đỏ | Trả phí xử lý hoặc ép/chế |
| Nguy hại | broken_bulb / Bóng đèn vỡ | 3 | Đỏ | Trả phí xử lý hoặc ép/chế |
| Nguy hại | chemical_bottle / Chai hóa chất | 3 | Đỏ | Trả phí xử lý hoặc ép/chế |

**Thông số nhịp:** Xuất 4 kiện cách đều nhau (giãn theo hệ số tốc độ băng để kiện không chồng hình). Thông số 15 giây (kiện) và 17,5 giây (rác) là chuẩn tốc độ cơ bản di chuyển hết chiều dài băng chuyền. Sau khi xả đủ 4 kiện, hệ thống chờ băng trống hoàn toàn (xử lý hết món và kiện cuối) mới bắt đầu đếm ngược 16 giây nghỉ (nháy cảnh báo 3 giây cuối); có nút **Bỏ qua nghỉ**. Hết 16 giây nghỉ hoặc bấm Bỏ qua nghỉ sẽ khóa giao dịch mới, tự động đóng panel đang mở, phát SFX và xả đợt tiếp.

**Nghiệm thu:** Chu kỳ đúng, mỗi kiện bung một lần/6 món; nhiều seed sinh hợp lệ và tần suất theo weight. Thành phần từng kiện thường/boss không cố định.

### 4.3 Gameplay - Kéo thả bằng Tay máy & Lính phân loại tự động
| Thuộc tính | Mô tả |
|:-----------|:------|
| **Tên tính năng** | Phân loại rác (Tay máy thủ công & Lính tự động) |
| **Mức độ cần thiết** | Cao (Must) |
| **Tác nhân** | Người chơi, NPC |
| **Mô tả** | Kéo rác băng phụ tới ba thùng, NPC hỗ trợ nhóm phụ trách. |
| **Điều kiện tiên quyết** | Món còn trên băng và chưa bị giữ/kết thúc. |
| **Luồng sự kiện** | 1. Giữ món.<br>2. Đầu kẹp theo ngón tay.<br>3. Thả thùng.<br>4. Kiểm tra chung đúng đích/còn chỗ rồi tăng kho. |
| **Luồng thay thế** | NPC nhặt hữu cơ/tái chế theo chu kỳ; chạm hố cuối băng (Fallen) phạt một lần và ghi kết quả cuối. |
| **Ngoại lệ** | Món ở HeldByPlayer hoặc TargetedByWorker rời băng nên không trôi và không có đồng hồ hết hạn độc lập. Sai thùng phạt rồi trả về vị trí cũ trên băng; ngoài thùng/đầy thùng trả về vị trí cũ trên băng và NPC bỏ qua. Chỉ tính `Fallen` khi chạm hố. |
| **Các yêu cầu chức năng** | REQ-SORT-01: Tay máy theo kéo thả.<br>REQ-SORT-02: Chọn món trên cùng khi chồng.<br>REQ-SORT-03: NPC chỉ OnConveyor chưa giữ, Organic/Recyclable.<br>REQ-SORT-04: Một chủ giữ/một kết quả cuối.<br>REQ-SORT-05: Kiểm tra lại chỗ khi NPC thả. |

**Nghiệm thu:** Tranh chỗ cuối không vượt kho. Thùng đầy không trừ vàng/điểm; món về sau rơi hố phạt đúng một lần.

### 4.4 Quản lý tài nguyên, kho và ép khối
| Thuộc tính | Mô tả |
|:-----------|:------|
| **Tên tính năng** | Quản lý vàng, điểm, rác lẻ và khối |
| **Mức độ cần thiết** | Cao (Must) |
| **Tác nhân** | Người chơi, hệ thống |
| **Mô tả** | Rác đúng giữ trong kho, ép theo công thức giải phóng chỗ lẻ. |
| **Điều kiện tiên quyết** | Ép trong NormalRest, đủ nguyên liệu/phí/chỗ khối. |
| **Luồng sự kiện** | 1. Nhấn giữ thùng mở kho.<br>2. Chọn 16 món cùng mã hoặc 16 món nguy hại bất kỳ.<br>3. Thu mẫu 8 vàng.<br>4. Giảm 16 món, tăng 1 khối theo công thức. |
| **Luồng thay thế** | Dọn kho qua đầu ra mục 4.7. |
| **Ngoại lệ** | Thiếu điều kiện giữ nguyên giao dịch. |
| **Các yêu cầu chức năng** | REQ-RES-01: Tổng món thùng là tổng các loại cùng nhóm.<br>REQ-RES-02: Hiển thị riêng dung lượng lẻ/khối.<br>REQ-RES-03: Mẫu 16 cùng mã hoặc 16 nguy hại/khối, 8 khối cùng trashId/ô.<br>REQ-RES-04: Nguyên liệu/phí/sản phẩm cập nhật nguyên tử.<br>REQ-RES-05: Mẫu đầu màn 100 vàng/1000 điểm, điểm sàn 0. |

| Hạng mục | Giá trị thử cai_rang_v3_3 | Đơn vị |
|:---------|:------------------------|:-------|
| Thùng hữu cơ / tái chế / nguy hại | 24 / 32 / 20 | Món lẻ |
| Ô khối ban đầu | 1 | Ô |
| Sức chứa ô | 8 | Khối cùng loại |
| Ép khối | 16 món và 8 vàng | 1 khối |

**Nghiệm thu:** 12 chai + 7 lon + 5 bìa = 24 chỗ. Ép 16 chai giảm đúng chỗ và tăng khối. Chỉ trộn trong nhóm nguy hại; lệnh lặp không nhân sản phẩm.

### 4.5 Hệ thống Nâng cấp
| Thuộc tính | Mô tả |
|:-----------|:------|
| **Tên tính năng** | Mua nâng cấp nhà máy & Lính phân loại |
| **Mức độ cần thiết** | Cao (Must) |
| **Tác nhân** | Người chơi |
| **Mô tả** | Tăng sức chứa từng thùng, mua ô khối/NPC/tốc độ NPC hoặc giảm tốc độ băng chuyền. |
| **Điều kiện tiên quyết** | NormalRest, đủ vàng, có cấp trước và còn cấp đích. |
| **Luồng sự kiện** | 1. Mở menu.<br>2. Chọn hạng mục/giá.<br>3. Xác nhận.<br>4. Trừ vàng/tăng cấp một lần và áp ngay cục bộ. |
| **Luồng thay thế** | Đổi nhóm NPC Organic/Recyclable trong NormalRest. |
| **Ngoại lệ** | Thiếu tiền/cấp trước giữ nguyên; chi hợp lệ được phép đưa vàng về đúng 0 (chỉ reset màn khi `Vàng < 0`). |
| **Các yêu cầu chức năng** | REQ-UPG-01: Theo Upgrades.<br>REQ-UPG-02: Giá theo cấp đích, mỗi cấp một lần.<br>REQ-UPG-03: Vàng/cấp cập nhật nguyên tử và lưu.<br>REQ-UPG-04: Tốc độ NPC thay chu kỳ tuyệt đối; giảm tốc băng chuyền thay hệ số nhân vận tốc tuyệt đối (`conveyorSpeedMultiplier`). |

**Bảng chi tiết Nâng cấp đồng bộ toàn hệ thống:**

| STT | Mã Nâng cấp | Tên Nâng cấp | Cấp đích | Hiệu quả | Giá (Vàng) |
|:----|:------------|:------------|:---------|:---------|:-----------|
| 1 | organic_capacity | Hữu cơ | 1 / 2 | +16 món/cấp | 60 / 100 |
| 2 | recyclable_capacity | Tái chế | 1 / 2 | +16 món/cấp | 60 / 100 |
| 3 | hazardous_capacity | Nguy hại | 1 / 2 | +16 món/cấp | 60 / 100 |
| 4 | block_slots | Ô khối | 1 / 2 | +1 ô/cấp | 80 / 120 |
| 5 | npc_worker | Lính phân loại | 1 | +1 NPC, chu kỳ 2,5 giây | 100 |
| 6 | npc_speed | Tốc độ Lính | 1 / 2 | Chu kỳ 2,0 / 1,6 giây | 80 / 120 |
| 7 | conveyor_control | Giảm tốc băng chuyền | 1 / 2 | Hệ số tốc độ 0,90 / 0,80 (Kiện 16,7 / 18,75s; Rác 19,4 / 21,9s) | 70 / 110 |

**Nghiệm thu:** Nâng đúng nhóm thùng; mua tốc độ trước NPC bị từ chối; bấm kép chỉ lên một cấp. Hệ số giảm tốc băng chuyền áp dụng ngay cho cả vật thể đang trên băng, đợt thường và trận boss. NPC giữ cấp tốc độ trong trận boss và món đúng ngay lần đầu tính vào kiện nguồn.

### 4.6 Bản đồ và Mở khóa tỉnh
| Thuộc tính | Mô tả |
|:-----------|:------|
| **Tên tính năng** | Bản đồ và chọn trạm |
| **Mức độ cần thiết** | Cao (Must) |
| **Tác nhân** | Người chơi |
| **Mô tả** | Bản đồ Việt Nam Pixel Art chọn trạm trung chuyển. |
| **Điều kiện tiên quyết** | Mở từ menu. |
| **Luồng sự kiện** | Chọn Cái Răng xem thông tin và chơi; thắng đánh dấu hoàn thành, mở màn tiếp khi đã có nội dung. |
| **Luồng thay thế** | Chọn concept xem thông tin mở rộng. |
| **Ngoại lệ** | Màn chưa có nội dung có nhãn trạng thái phù hợp. |
| **Các yêu cầu chức năng** | REQ-MAP-01: ID/tên/trạng thái màn.<br>REQ-MAP-02: Cái Răng mở sẵn, hoàn chỉnh MVP.<br>REQ-MAP-03: Khi vàng âm, giữ màn đã mở. |

**Nghiệm thu:** Cờ hoàn thành tồn tại sau về menu; đặt lại màn vẫn giữ danh sách mở.

### 4.7 Đơn hàng ngẫu nhiên & Xử lý hàng tồn
| Thuộc tính | Mô tả |
|:-----------|:------|
| **Tên tính năng** | Đơn hàng, bán tháo, xử lý nguy hại và chế vật phẩm |
| **Mức độ cần thiết** | Cao (Must) |
| **Tác nhân** | Người chơi, hệ thống tạo đơn |
| **Mô tả** | Ngẫu nhiên mẫu theo trọng số, SKU và số lượng; đầu ra tạo vàng/dọn kho. |
| **Điều kiện tiên quyết** | Giao đơn và chế đồ trong NormalRest. Trong nghỉ boss chỉ được bán tháo hoặc gửi xử lý. |
| **Luồng sự kiện** | 1. Mốc làm mới tạo đơn ô trống.<br>2. Chọn mẫu theo weight, mỗi dòng chọn trashId cùng category và số lượng nguyên trong khoảng.<br>3. Giao đủ hàng.<br>4. Trừ hàng/cộng vàng một lần, để trống đến mốc kế. |
| **Luồng thay thế** | Bán tháo hữu cơ/tái chế; trả phí xử lý nguy hại; một khối nguy hại + 70 vàng chế 1 vật phẩm. |
| **Ngoại lệ** | Đơn chưa giao giữ nguyên khi làm mới; thiếu hàng/phí/chỗ sản phẩm giữ nguyên giao dịch. |
| **Các yêu cầu chức năng** | REQ-ORDER-01: Pool/template theo weight, cho phép lặp mẫu.<br>REQ-ORDER-02: SKU cùng nhóm, quantityMin..quantityMax gồm hai đầu.<br>REQ-ORDER-03: floor(tổng quantity × goldPerUnit × một multiplier cả đơn).<br>REQ-ORDER-04: Giao một lần theo ID.<br>REQ-ORDER-05: Nguy hại gửi xử lý, không bán tháo.<br>REQ-ORDER-06: Ép/chế kiểm tra đủ theo công thức, phí và sức chứa. |

| Mẫu đơn | Trọng số | Dạng / Nhóm | Lượng mỗi dòng | Giá cơ sở đơn vị |
|:--------|:---------|:------------|:---------------|:----------------|
| organic_small | 30 | Loose / Organic | 4–8 | 3 vàng |
| recyclable_small | 40 | Loose / Recyclable | 4–8 | 4 vàng |
| recyclable_block | 20 | Block / Recyclable | 1–2 | 85 vàng |
| organic_block | 10 | Block / Organic | 1–2 | 65 vàng |

Giá cơ sở sau khi trừ 8 vàng ép là 57 vàng/khối hữu cơ và 77 vàng/khối tái chế. Với hệ số thưởng 1, giao cùng 16 món dạng lẻ lần lượt được 48 và 64 vàng.

**Thông số thử:** 3 ô, đổi miễn phí 1 đơn sau 3 đợt thường, làm mới ô trống mỗi 1 đợt, multiplier 1,0–1,2; hữu cơ bán 1 vàng/món, tái chế 2; nguy hại xử lý 2 vàng/món hoặc blockSize lần phí với khối.

**Nghiệm thu:** Hàng cùng nhóm khác SKU không thay hàng yêu cầu. Đơn cũ giữ, đơn đã giao không thưởng lại. Seed thay mẫu/SKU/lượng. Bán được lô dưới 16; chế đủ/thiếu nguyên liệu đúng giao dịch.

### 4.8 Khiêu chiến Boss, số sao và xếp hạng
| Thuộc tính | Mô tả |
|:-----------|:------|
| **Tên tính năng** | Khiêu chiến Boss, số sao và xếp hạng |
| **Mức độ cần thiết** | Cao (Must) |
| **Tác nhân** | Người chơi, hệ thống boss, API kết quả |
| **Mô tả** | Trả phí mỗi lượt, phân loại theo kiện để hạ boss và nhận sao/hạng. |
| **Điều kiện tiên quyết** | Trong nghỉ, đủ phí (`Vàng >= bossTargetGold`, mẫu 300; được phép về đúng 0 vàng sau phí). |
| **Luồng sự kiện** | Chỉ nhận xác nhận khi còn ở NormalRest và vàng ≥ 300. Hiện phí 300, số dư sau phí và cảnh báo nếu kho gần đầy. Tạo attemptId, trừ phí đúng một lần và lưu checkpoint cục bộ sau phí trước khi chạy đồng hồ DurationMs. Đóng panel, cho dùng vật phẩm trong 3 giây đếm ngược rồi bắt đầu đồng hồ và xả kiện boss. Chốt kết quả từng kiện, lưu và hiển thị kết quả trận. |
| **Luồng thay thế** | Dùng vật phẩm gây sát thương/hủy kiện chưa xả; tiếp tục chuẩn bị nếu chưa muốn vào. |
| **Ngoại lệ** | Hết giờ còn máu mà `Vàng >= 0` thì không thua game: quay vòng thường, giữ NPC/nâng cấp/điểm màn và mất phí đã đóng; chỉ đặt lại màn khi `Vàng < 0`. |
| **Các yêu cầu chức năng** | REQ-BOSS-01 đến REQ-BOSS-10 dưới đây. |

- **REQ-BOSS-01:** Chỉ nhận xác nhận khi còn ở NormalRest và vàng ≥ 300. Hiện phí 300, số dư sau phí và cảnh báo nếu kho gần đầy. Tạo attemptId, trừ phí đúng một lần và lưu checkpoint cục bộ sau phí trước khi chạy đồng hồ DurationMs. Đóng panel, cho dùng vật phẩm trong 3 giây đếm ngược rồi bắt đầu đồng hồ và xả kiện boss. Bấm kép chỉ tạo một lượt.
- **REQ-BOSS-02:** Mẫu **80 HP** (*Quái Vật Lục Bình Kết Rác*), xả đợt liên tục không giới hạn tổng số kiện (`totalBales = 0`), mỗi kiện **6 món hỗn hợp ngẫu nhiên** theo pool. Đợt tối đa 4 kiện (giãn khoảng xuất theo hệ số tốc độ băng), chờ băng trống rồi nghỉ 6 giây (nháy cảnh báo 3s cuối, có nút Bỏ qua nghỉ, hết nghỉ tự đóng panel và xả đợt tiếp). Hạn 120 giây. Boss dùng chung kho thật và các nâng cấp (gồm cả `conveyor_control`). Món NPC phân loại đúng ngay lần đầu được tính vào 4/6. Trong 6 giây nghỉ sau khi băng trống, đồng hồ 120 giây vẫn chạy; chỉ cho Bán tháo, Gửi xử lý và Bỏ qua nghỉ.
- **REQ-BOSS-03:** ID kiện/món riêng, chốt một lần khi đủ 6 kết quả cuối. **4/6 đúng → trạm bắn đạn năng lượng gây 10 sát thương**, 3 trở xuống → 0. **Thả sai hoặc rơi hố đều không tính vào 4/6 món đúng** (chỉ tính đúng khi thả đúng ngay lần đầu, dù sau đó sửa lại). Kiện nguyên rơi hố chốt 0/6.
- **REQ-BOSS-04:** Vật phẩm Vô hiệu hóa **gây 30 sát thương**, quét đứt ngay rễ lục bình đang khóa thùng, hủy các kiện chưa xuất của đợt hiện tại và làm Boss **Choáng 12 giây** (ngừng tung chiêu & ngừng hồi máu khi lọt hố); mang mẫu tối đa 1.
- **REQ-BOSS-05:** Kỹ năng Boss thiết kế theo `IBossSkillStrategy`. Màn Cái Răng dùng **`hyacinth_bin_bind` (Rễ Lục Bình Quấn Thùng)**: định kỳ báo hiệu 1,5s rồi khóa nắp 1 thùng rác (thả vào trả về băng miễn phạt); người chơi chạm giữ đám lục bình và **vuốt giật Tay máy ngược lên trên 3 lần** để nhổ gốc mở khóa ngay. Các trạm Concept trên Bản đồ Việt Nam hiển thị hồ sơ kỹ năng riêng (*Phú Quốc — Tàu Kéo Lưới Ma*, *TP.HCM — Xe Ép Rác Giờ Cao Điểm*, *Đà Nẵng — Cua Máy Cảng Biển*, *Quảng Ninh — Gầu Ngoạm Xỉ Than*, *Hà Nội — Tổ Hợp Lò Đốt Cổ Điển*).
- **REQ-BOSS-06:** Hết máu boss thắng ngay. Hết giờ còn máu mà `Vàng >= 0` thì không thua game: quay vòng thường, giữ kho, vàng, vật phẩm còn lại, NPC/nâng cấp và điểm màn; thử lại trả đủ phí mỗi lượt. Chỉ khi `Vàng < 0` mới đặt lại màn và giữ màn mở.
- **REQ-BOSS-07:** Thắng cấp sao theo điểm màn; mẫu 0/700/900 cho 1/2/3 sao. Điểm màn (`initialScore = 1000`) tính xuyên suốt cả màn; thua boss quay về giữ nguyên điểm đã mất. Hạng từng màn sao giảm dần, thời gian khiêu chiến tăng dần.
- **REQ-BOSS-08:** Sao/thời gian từ cùng lượt thắng, ID lượt ngăn lặp; thời gian trước vào boss nằm ngoài đồng hồ hạng.
- **REQ-BOSS-09:** API kiểm tra tài khoản, cấu hình, giới hạn điểm/thời gian, kiện/vật phẩm; prototype dùng dữ liệu gameplay Unity gửi.
- **REQ-BOSS-10:** Khi không bị Choáng, rác lẻ rơi hố làm Boss hồi **`+2 HP`** (`pitHealHp = 2`), kiện nguyên rơi hố hồi **`+10 HP`** (`pitBaleHealHp = 10`), tối đa không vượt `hitPoints` (80 HP).

**Nghiệm thu boss và hạng:**

| Ca | Đầu vào / Thao tác | Kết quả mong đợi |
|:---|:------------------|:----------------|
| B01 | Vào với 299 rồi 300 vàng | Từ chối rồi thu 300 một lần, còn 0, bắt đầu giờ. |
| B02 | Đúng 4/6 rồi 3/6 | 10 rồi 0 sát thương, chốt một lần. |
| B03 | Món hai kiện xen kẽ | Đếm riêng kiện nguồn. |
| B04 | Vật phẩm Vô hiệu hóa khi thùng đang bị lục bình khóa | Trừ 30 HP, quét đứt rễ khóa thùng, hủy kiện chưa xuất đợt hiện tại và Choáng 12s (lọt hố lúc choáng không hồi máu). |
| B05 | Hết giờ `Vàng >= 0` | Quay thường, giữ NPC/nâng cấp/điểm màn, không thu thêm lúc thua. |
| B06 | `Vàng < 0` | Reset sạch vàng, điểm, kho, NPC, nâng cấp, đơn, Neutralizer về `Levels`; giữ màn mở. |
| B07 | A 3 sao/80 giây, B 2 sao/60 giây | Chọn nguyên cặp A. |
| B08 | Thêm 3 sao/75 giây, retry ID | Chọn cặp mới, không nhân kết quả. |

### 4.9 Cutscene & Hướng dẫn
| Thuộc tính | Mô tả |
|:-----------|:------|
| **Tên tính năng** | Cutscene và Tutorial tân thủ |
| **Mức độ cần thiết** | Trung bình (Should) |
| **Tác nhân** | Người chơi |
| **Mô tả** | Phát hoạt cảnh mở đầu/kết màn và hướng dẫn thao tác lần đầu. |
| **Điều kiện tiên quyết** | Lần đầu trên thiết bị hoặc lần đầu thắng. |
| **Luồng sự kiện** | Intro nguồn rác và trạm vận hành; xem/bỏ qua vào menu; tutorial tap, kéo, kho và khoảng nghỉ. |
| **Luồng thay thế** | Skip intro, tiếp tục menu đăng nhập/chơi khách. |
| **Ngoại lệ** | Phản hồi hướng dẫn không cản xử lý giao dịch đã chốt. |
| **Các yêu cầu chức năng** | REQ-CUT-01: Skip và ghi nhận theo thiết bị.<br>REQ-CUT-02: Thắng lần đầu có thể phát trạm phân loại/khu phố sạch hơn.<br>REQ-CUT-03: Hướng dẫn đầy kho, đơn, phí boss từng lượt và vật phẩm. |

### 4.10 Lưu và tải tiến trình tự động
| Thuộc tính | Mô tả |
|:-----------|:------|
| **Tên tính năng** | Lưu cục bộ và đồng bộ tiến trình |
| **Mức độ cần thiết** | Cao (Must) |
| **Tác nhân** | Người chơi, Client, API |
| **Mô tả** | Giữ checkpoint theo khách/tài khoản, đồng bộ có revision và receipt. |
| **Điều kiện tiên quyết** | Lưu cục bộ luôn có; cloud cần tài khoản/mạng. |
| **Luồng sự kiện** | Ghi checkpoint ở ranh giới đợt/sau giao dịch/kết quả, gửi bản có revision gốc và ID ổn định. |
| **Luồng thay thế** | Offline giữ cục bộ/hàng đợi, kết nối lại retry đúng tài khoản. |
| **Ngoại lệ** | Xung đột giữ các bản và cho chọn theo chính sách; không tự cộng tài nguyên. |
| **Các yêu cầu chức năng** | REQ-SAVE-01 đến REQ-SAVE-06 dưới đây. |

- **REQ-SAVE-01:** Màn mới theo Levels, mẫu 100 vàng/1000 điểm/kho và nâng cấp ban đầu; khách và tài khoản lưu riêng.
- **REQ-SAVE-02:** Tệp tạm thay bản chính, có dự phòng/phiên bản định dạng; khôi phục boss gián đoạn theo REQ-SET-04.
- **REQ-SAVE-03:** Khi Khách đăng nhập vào tài khoản chưa có save, hỏi chuyển tiến trình Khách lên server với expectedRevision = 0 hoặc bắt đầu mới. Chỉ gửi kết quả của lượt thắng khi đã đăng nhập. Không gửi lại thành tích cũ của Khách. Khách offline chơi đến kết quả; tài khoản giữ bản cục bộ/hàng đợi khi mất mạng.
- **REQ-SAVE-04:** Hai thiết bị sửa cùng revision một ghi được, một xung đột. Retry cùng ID/nội dung trả receipt trước kiểm tra revision.
- **REQ-SAVE-05:** Khi tài khoản đã có save hoặc PUT /api/v1/me/save trả 409, giữ bản cục bộ, gọi GET /api/v1/me/save và đối chiếu vàng, đợt hoặc trạng thái hoàn thành, thời điểm lưu. Chọn bản server thì thay tệp cục bộ qua tệp tạm, xóa hàng đợi cũ rồi bỏ dự phòng. Chọn bản cục bộ thì gửi PUT với requestId mới và expectedRevision = serverRevision, chỉ bỏ dự phòng sau HTTP 200. Không cộng dồn tài nguyên.
- **REQ-SAVE-06:** Gửi kết quả và checkpoint có trạng thái riêng; retry không nhân kết quả.

**Nghiệm thu:** Offline/khởi động lại, ngắt trước/sau xác nhận, retry, xung đột hai thiết bị và truy cập bản của tài khoản khác.

### 4.11 Menu và Cài đặt
| Thuộc tính | Mô tả |
|:-----------|:------|
| **Tên tính năng** | Menu và Cài đặt |
| **Mức độ cần thiết** | Cao (Must) |
| **Tác nhân** | Người chơi |
| **Mô tả** | Điều hướng, cài âm thanh/rung và phiên tài khoản. |
| **Điều kiện tiên quyết** | Mở menu/panel. |
| **Luồng sự kiện** | Mở panel, thay tùy chọn áp ngay và lưu thiết bị, đóng về màn trước. |
| **Luồng thay thế** | Đăng xuất hoặc xác nhận rời màn. |
| **Ngoại lệ** | Rung theo khả năng máy; boss gián đoạn theo REQ-SET-04. |
| **Các yêu cầu chức năng** | REQ-MENU-01 và REQ-SET-01 đến REQ-SET-04 dưới đây. |

- **REQ-MENU-01:** Chip tài khoản/khách, bánh răng, Chơi, Cài đặt, Giới thiệu; Chơi mở bản đồ, bánh răng/Cài đặt cùng panel.
- **REQ-SET-01:** Âm lượng BGM/SFX, tắt tiếng, rung màn hình/điện thoại, tài khoản, phiên bản, Logout, Đóng.
- **REQ-SET-02:** Áp ngay và giữ tùy chọn khi mở lại; logout về đăng nhập/chơi khách.
- **REQ-SET-03:** Icon mắt hiện/ẩn; Ghi nhớ chỉ lưu tên; khôi phục mật khẩu ngoài MVP.
- **REQ-SET-04:** Pause che kín sân chơi, dừng băng và đồng hồ DurationMs. Nếu thoát hoặc ứng dụng bị kill giữa trận, lần mở lại tính thua lượt, trở về vòng thường từ checkpoint đã trừ 300 trước trận, không thu thêm phí.

### 4.12 Camera AI (Rác tự tạo) & Chế độ Free Play
| Thuộc tính | Mô tả |
|:-----------|:------|
| **Tên tính năng** | Camera AI (Rác tự tạo) & Chế độ Free Play |
| **Mức độ cần thiết** | Trung bình (Should — triển khai Tuần 11–13 sau lõi offline và Backend cơ bản) |
| **Tác nhân** | Người chơi (đã đăng nhập), Backend ASP.NET Core 10, Dịch vụ AI (Gemini, Cloudflare) & Supabase Storage |
| **Mô tả** | Cho phép người chơi chụp ảnh rác thật hoặc chọn từ thư viện để Backend dùng AI phân loại vào 3 nhóm chuẩn, vẽ lại thành sprite pixel art 32×32 và đưa vào chế độ Free Play. |
| **Điều kiện tiên quyết** | Đã đăng nhập tài khoản (Bearer JWT), có kết nối mạng khi tạo/xóa, dưới 5 món rác tự tạo và còn lượt AI trong ngày (`< 10`). |
| **Luồng sự kiện** | 1. Mở giao diện quản lý Camera AI (danh sách tối đa 5 ô).<br>2. Chọn **Chụp ảnh** (`NativeCamera`) hoặc **Chọn từ thư viện** (`NativeGallery`).<br>3. Unity nén ảnh về JPG tối đa `512 px` rồi gửi `POST /api/v1/me/custom-trash`.<br>4. Backend kiểm tra ảnh `<= 2 MB`, số món `< 5`, lượt AI `< 10/ngày`; chạy pipeline 4 bước (Gemini phân tích JSON → Cloudflare `flux-1-schnell` vẽ pixel art nền trắng → `SixLabors.ImageSharp` 4.0 xóa nền BFS, Auto-Crop, 32×32, Indexed PNG 8-bit → upload Supabase Storage & lưu DB `UserCustomTrash`).<br>5. Client hiện popup kết quả (sprite 32×32, `displayName`, `category`) với 2 nút **Xong** và **Xóa**, đồng thời cache PNG + metadata tại `Application.persistentDataPath`.<br>6. Khi vào **Free Play**, hệ thống trộn 20% rác tự tạo / 80% rác mặc định (nếu tài khoản có 1–5 món). |
| **Luồng thay thế** | [A1] Xóa rác tự tạo từ popup kết quả hoặc danh sách 5 ô qua `DELETE /api/v1/me/custom-trash/{id}` (xóa đồng thời DB, Supabase Storage và cache cục bộ).<br>[A2] Ngoại tuyến: vẫn chơi Free Play bằng rác đã cache cục bộ; khóa nút **Camera AI** và **Xóa** kèm thông báo *"Cần kết nối mạng"*. |
| **Ngoại lệ** | Ảnh không phải rác (`NOT_TRASH`), ảnh không an toàn (`UNSAFE_IMAGE`), vượt quá 2 MB, đủ 5 món (`CUSTOM_TRASH_LIMIT_REACHED`), hết 10 lượt/ngày (`DAILY_LIMIT_REACHED`), hoặc dịch vụ AI quá tải (`AI_BUSY` — không trừ lượt). |
| **Các yêu cầu chức năng** | REQ-AI-01 đến REQ-AI-07 dưới đây. |

- **REQ-AI-01 (Tách biệt chế độ):** Rác tự tạo chỉ chạy trong chế độ **Free Play**, tách hẳn khỏi **Ranked** và không tính vào bảng xếp hạng.
- **REQ-AI-02 (Nhóm rác & cân bằng):** Khóa cứng 3 nhóm `category` (`OrdinalCaseSensitive`) theo `cai_rang_v3_3`: `Organic`, `Recyclable`, `Hazardous`. Trong Free Play, khi tài khoản có `1–5` món rác tự tạo, tỷ lệ xuất hiện là **20% rác tự tạo / 80% rác mặc định**, giữ nguyên tỷ lệ phân bổ 3 nhóm rác của màn và dùng chung điểm số, tốc độ băng chuyền, kho/ép/bán/xử lý với rác mặc định cùng nhóm.
- **REQ-AI-03 (Giới hạn số lượng & chống spam):** Tối đa **5 món/tài khoản** (đủ 5 món khóa nút thêm mới, yêu cầu xóa bớt 1 món cũ) và tối đa **10 lượt gọi AI/tài khoản/ngày**. Kiểm tra ảnh `<= 2 MB`, số món và hạn mức ngày tại Backend trước khi gọi AI. Khi gặp lỗi/quá tải AI (`AI_BUSY`), **không** trừ vào hạn mức 10 lượt/ngày.
- **REQ-AI-04 (Nguồn ảnh & tiền xử lý Client):** Hỗ trợ Camera trực tiếp (`NativeCamera`) và Thư viện (`NativeGallery`); Unity tự nén ảnh về JPG tối đa `512 px` trước khi gửi.
- **REQ-AI-05 (Xác nhận & ngoài phạm vi):** Popup kết quả hiển thị sprite 32×32 (`Texture2D.LoadImage`, `FilterMode.Point`, PPU = 32), `displayName`, `category` kèm 2 nút **Xong** và **Xóa**. Không cho người chơi tự sửa `category`, không chỉnh ảnh thủ công và không chia sẻ rác tự tạo giữa các tài khoản.
- **REQ-AI-06 (Xóa đồng bộ):** `DELETE /api/v1/me/custom-trash/{id}` xóa đồng thời bản ghi `UserCustomTrash` trong PostgreSQL và file PNG tương ứng trên Supabase Storage.
- **REQ-AI-07 (Cache & ngoại tuyến):** Lưu bản sao PNG và metadata tại `Application.persistentDataPath` theo tài khoản. Khi mất mạng, người chơi vẫn vào Free Play với các món đã cache; khóa nút **Camera AI** và nút **Xóa** kèm thông báo *"Cần kết nối mạng"*.

---

## 5. Các yêu cầu phi chức năng

### 5.1 Yêu cầu thực thi
- **REQ-PERF-01:** Mục tiêu phản hồi kéo thả <50 ms, UI/Game Feel <0,1 giây; API warm p95 <2 giây trên môi trường ghi nhận. Đo cold start riêng và báo trạng thái.
- **REQ-PERF-02:** Mục tiêu 60 FPS Android/PC kiểm thử, Pool cho kiện/rác/chữ bay, DOTween cho phản hồi; ghi máy, số vật thể, GC và spike thời gian khung.
- **REQ-PERF-03:** Mục tiêu RAM <500 MB Android. Đo nhiều đợt, phát hiện callback/tween/rác còn sau trả pool.
- **REQ-PERF-04:** Sau triển khai, thử mạng ngoài khi máy phát triển tắt, cả API nguội/đã chạy và khách cục bộ.

### 5.2 Yêu cầu an toàn
- **REQ-SAF-01:** Mất mạng/retry không hỏng lưu; thử ngắt trước/sau xác nhận.
- **REQ-SAF-02:** Thả ngoài ba thùng trả về băng phụ.
- **REQ-SAF-03:** Ép/chế/giao/bán/xử lý/mua/vào boss kiểm tra trước rồi cập nhật toàn bộ một lần; lỗi giữ nguyên.
- **REQ-SAF-04:** Nháy cảnh báo 3 giây cuối của pha nghỉ; hết nghỉ (hoặc bấm Bỏ qua nghỉ) khóa thao tác quản lý mới, tự động đóng các panel quản lý đang mở và phát SFX xả đợt.

### 5.3 Yêu cầu bảo mật
- **REQ-SEC-01:** JWT, Identity băm mật khẩu, refresh hash/hạn/thu hồi.
- **REQ-SEC-02:** Bí mật PostgreSQL/phiên chỉ API, loại khỏi APK/cấu hình công khai/log.
- **REQ-SEC-03:** Unity REST HTTPS, API kiểm tra chủ checkpoint/kết quả.
- **REQ-SEC-04:** Giới hạn request nhạy cảm, JSON, phân trang và phạm vi dữ liệu.
- **REQ-SEC-05:** Prototype tin gameplay Client sau kiểm tra cơ bản; hàng mua thật tham gia hạng cần chốt nếu tích hợp.
- **REQ-SEC-06 (Bảo mật khóa API Camera AI):** Toàn bộ khóa API của dịch vụ bên thứ ba (**Gemini API**, **Cloudflare Workers AI**, **Supabase Storage**) chỉ lưu tại Backend ASP.NET Core 10 (`dotnet user-secrets` trên máy cá nhân, `Environment Variables` trên Render); tuyệt đối không nhúng vào Unity Client, APK, mã nguồn công khai hay log.

### 5.4 Các đặc điểm chất lượng phần mềm
- **REQ-QUA-01 (Tính dễ bảo trì):** SOLID, Controller–Service–Repository ở Backend, Design Patterns Unity theo SDD.
- **REQ-QUA-02 (Tính mở rộng):** Levels/bảng liên quan, Prefab dùng chung/ID ổn định. Cấu hình/ảnh vật phẩm đi qua `IGameConfigProvider`/`ITrashSpriteProvider` để có thể thay Local bằng Remote cho OTA mà không sửa gameplay.
- **REQ-QUA-03:** Phiên bản cấu hình/checkpoint, nâng bản dữ liệu cũ hoặc báo lỗi rõ.
- **REQ-QUA-04:** Tiếng Việt đủ dấu, trạng thái/giá/lỗi rõ, nhãn đi cùng màu.

### 5.5 Các quy tắc nghiệp vụ

- **REQ-BR-11** Áp dụng [quy tắc biên v3.3](DECISIONS.md) cho kéo thả, NPC, Pause, khôi phục, ưu tiên kết quả và chơi lại.
- **REQ-ORDER-07** Bảng mới có ít nhất một đơn lẻ. Cấm trùng hình thức, mã hàng và lượng. Lưu tiến độ đổi đơn qua checkpoint.
- **REQ-BOSS-11** Đếm ngược 3 giây sau khi lưu phí, cho dùng vật phẩm. Đồng hồ xếp hạng bắt đầu khi xả kiện đầu tiên.
- **REQ-BR-01:** `Vàng < 0` mới đặt lại đầu màn (reset sạch vàng, điểm, kho lẻ/khối, NPC, nâng cấp, đơn hàng và Neutralizer về trạng thái `Levels` ban đầu), giữ màn đã mở.
- **REQ-BR-02:** Sai thùng phạt 2 vàng/10 điểm và trả về vị trí cũ trên băng. Trong trận boss, thả sai hoặc rơi hố đều không tính vào 4/6 món đúng (chỉ tính đúng khi thả đúng ngay lần đầu, dù sau đó sửa lại).
- **REQ-BR-03:** Đầy thùng từ chối không phạt sai, về sau chạm hố phạt một lần.
- **REQ-BR-04:** NPC Organic/Recyclable, đổi trong NormalRest. NPC hoạt động trong boss và món đúng ngay lần đầu tính vào 4/6.
- **REQ-BR-05:** Món chạm hố mẫu 3 vàng/15 điểm (chỉ tính Fallen khi chạm hố); kiện nguyên chạm hố phạt 18 vàng/90 điểm và boss 0/6.
- **REQ-BR-06:** Thắng khi boss hết máu; phí mẫu 300 mỗi lượt, chỉ vào khi `Vàng >= 300` (được phép về đúng 0 vàng sau phí). Chi tiêu/giao dịch hợp lệ về đúng 0 vàng là hợp lệ, chỉ áp REQ-BR-01 khi `Vàng < 0`.
- **REQ-BR-07:** Thường 4 kiện/đợt → chờ băng trống hoàn toàn → nghỉ 16 giây (nháy cảnh báo 3s cuối, có nút Bỏ qua nghỉ) → hết nghỉ tự động đóng panel, khóa giao dịch mới, phát SFX và tự lặp; boss xả đợt liên tục (nghỉ 6 giây giữa các đợt), hạn 120 giây.
- **REQ-BR-08:** Đủ kết quả 6 món chốt, ≥4 đúng gây 10; callback lặp bỏ qua.
- **REQ-BR-09:** Điểm sàn0, đầu màn mẫu1000; chỉ thắng cấp sao/xét hạng.
- **REQ-BR-10:** Thông số Playtest, thành phần đợt ngẫu nhiên theo pool.

---

## 6. Các yêu cầu khác

### 6.1 Yêu cầu về cơ sở dữ liệu và lưu trữ
- **REQ-DB-01:** PostgreSQL Neon lưu Identity/checkpoint JSONB giới hạn/receipt/kết quả, gameplay cục bộ ở máy.
- **REQ-DB-02:** EF Core10/Npgsql/migration, schema tham chiếu cần Identity ID UUID. Đặt tên PascalCase theo EF Core, bảng `User` ánh xạ từ `IdentityUser<Guid>`.
- **REQ-DB-03:** UTC máy chủ, thời lượng integer mili giây và phiên bản cấu hình.
- **REQ-DB-04:** Unique tài khoản/ID request hoặc lượt, save/receipt cùng giao dịch, hash phát hiện ID khác payload.
- **REQ-DB-05:** Hạng nguyên dòng tốt nhất từng tài khoản/màn, sao DESC/time ASC, khóa phụ ổn định.

### 6.2 Yêu cầu về văn hóa - ngôn ngữ
- **REQ-CUL-01:** Tiếng Việt, hình/thoại phù hợp Cái Răng và miền Tây.
- **REQ-CUL-02:** Phông đủ dấu, thùng rõ nhãn, hướng xử lý đúng nhóm.

### 6.3 Yêu cầu về pháp lý và bản quyền
- **REQ-LEG-01:** Giấy phép Unity/DOTween/thư viện/tài nguyên hình và âm thanh.
- **REQ-LEG-02:** Ký APK, cài Android sạch, kiểm quyền tài nguyên trước itch.io.
- **REQ-LEG-03:** Nếu kịp tích hợp tiền thật, xác định nhà cung cấp/quyền hàng/chính sách hạng trước phát hành.

### 6.4 Mục tiêu tái sử dụng và mở rộng
- **REQ-REU-01:** Tay máy/NPC dùng chung kiểm tra đích/chỗ; Strategy Pattern cho xử lý đầu ra kho và kỹ năng đặc trưng của từng Boss vùng miền (`IBossSkillStrategy`).
- **REQ-REU-02:** Module tương lai Waves/Inventory/Orders/Shop/Boss/Progress/Network/UI; Unity giữ gốc repo.
- **REQ-REU-03:** ID màn liên kết pool rác/đơn/boss/sao cho mở rộng.
- **REQ-REU-04:** `TrashTypeData` bất biến chỉ giữ `trashId` và thông số, không giữ `Sprite`; `ITrashSpriteProvider.GetSprite` luôn trả fallback khi thiếu ảnh/lỗi tải. OTA dùng lại provider, không đổi 7 assembly hay code gameplay.

---

## Phụ lục A: Các mô hình phân tích

### A.1 Sơ đồ Use Case tổng quát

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

Tự lưu, tự tải và đồng bộ tiến trình được mô tả trong luồng xử lý, yêu cầu lưu trữ và sơ đồ tuần tự. **Dùng vật phẩm vô hiệu hóa** mở rộng **Khiêu chiến boss** tại điểm mở rộng *trận đang diễn ra*, với điều kiện người chơi chọn dùng, còn vật phẩm và lượt boss chưa kết thúc. Đăng xuất yêu cầu đang có phiên đăng nhập; khả năng xem bảng hạng phụ thuộc kết nối dịch vụ.

### A.2 Sơ đồ Kiến trúc mạng & Dịch vụ đám mây

```mermaid
flowchart TD
    subgraph Client [Unity 6 LTS Client - Android]
        UI[HUD / Menu / Kho / DOTween]
        GP[Waves / Orders / Boss / NPC]
        Local[Lưu khách hoặc tài khoản cục bộ]
        Net[API Client - HTTPS/JSON]
        UI <--> GP
        GP --> Local
        Local <--> Net
    end
    subgraph Server [Render - ASP.NET Core 10 trong Docker]
        API[Controllers]
        Auth[Identity / JWT / Refresh]
        Sync[Checkpoint / Receipt]
        Rank[Kết quả / Hạng]
        Repo[Repository / EF Core10 / Npgsql]
        API --> Auth
        API --> Sync
        API --> Rank
        Auth --> Repo
        Sync --> Repo
        Rank --> Repo
    end
    DB[(Neon - PostgreSQL)]
    Page[itch.io - Trang demo / APK]
    Page -->|Tải và cài| Client
    Net <-->|HTTPS / JSON| API
    Repo <-->|TLS| DB
```

### A.3 Sơ đồ Core Loop (Vòng lặp Gameplay chuẩn hóa)

```mermaid
flowchart TD
    Start[Khởi tạo / Tải màn] --> Spawn[Xả 4 kiện trong 8 giây]
    Spawn --> Sort[Đập / Phân loại / Chờ băng trống]
    Sort --> Gold{Vàng >= 0?}
    Gold -->|Không| Reset[Reset sạch về Levels, giữ màn đã mở]
    Reset --> Start
    Gold -->|Có| Rest[Nghỉ 16s hoặc Bỏ qua nghỉ: kho / đơn / ép / chế / nâng]
    Rest --> Challenge{Đủ 300 vàng và xác nhận trả phí?}
    Challenge -->|Chưa| Spawn
    Challenge -->|Có, Vàng >= 300| Boss["Đếm ngược 3s rồi Boss xả liên tục trong 120s (totalBales = 0), không giới hạn 10 kiện"]
    Boss --> Result{Kết quả lượt}
    Result -->|Boss hết HP| Win[Sao / Lưu / Hoàn thành]
    Result -->|Hết giờ, Vàng >= 0| Spawn
    Result -->|Vàng < 0| Reset
```

### A.4 Sơ đồ ERD (PostgreSQL)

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

## Phụ lục B: TBD - Danh sách sẽ được xác định

| STT | Mục | Lý do TBD |
|:----|:----|:----------|
| 1 | Thời gian bảo vệ đồ án chính thức | Chờ lịch từ Khoa CNPM - Trường CNTT&TT. |
| 2 | Thông số Playtest | Tinh chỉnh trọng số pool và tốc độ băng thực tế sau khi có bản chơi thử. |
| 3 | Hồi máu boss khi rơi hố | Đã chốt ở v3.3 (SRS §4.8, GDD, DECISIONS, Excel): pitHealHp = 2, pitBaleHealHp = 10 (không vượt HP tối đa; ngừng hồi máu khi Boss bị Choáng). |
| 4 | Tiền thật và tính hạng | Xem xét sau phần chính nếu còn thời gian trong kỳ. |
| 5 | Ma trận Android và hiệu năng | Chốt thiết bị/phiên bản và xác nhận các mục tiêu đo sau prototype. |


Xem [quy tắc biên v3.3](DECISIONS.md), [kiến trúc Unity](UNITY_ARCHITECTURE.md) và [kế hoạch triển khai](IMPLEMENTATION_PLAN.md).
