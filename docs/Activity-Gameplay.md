# Sơ đồ Activity toàn màn Cái Răng

**Đề tài:** Xây dựng trò chơi di động 2D quản lý nhà máy phân loại rác thải tích hợp đồng bộ tiến trình và xếp hạng trực tuyến - Green Factory

Đọc từ trên xuống. Các số liệu ép khối, sát thương và số kiện đồng bộ theo [GDD v3.3](GDD.md) và [GreenFactory_Balance.xlsx](GreenFactory_Balance.xlsx). Mũi tên nét đứt chỉ quy tắc áp dụng xuyên suốt hoặc nhánh xử lý đặc biệt.

```mermaid
flowchart TD
    Start((Bắt đầu)) --> Intro["Intro có thể bỏ qua, nếu đã triển khai"] --> Init["Bắt đầu màn Cái Răng"]
    subgraph Wave["1 · Trong đợt rác"]
        Init --> W["Băng chuyền đưa kiện hỗn hợp tới"]
        W --> Hit["Đập kiện để bung rác lẻ"]
        Hit --> Sort["Xử lý từng món trên băng"]
        Sort --> Actor{"Ai xử lý?"}
        Actor -->|Người chơi| Drag["Kéo món về thùng"]
        Drag --> Match{"Đúng nhóm?"}
        Match -->|Sai| Wrong["Trừ 2 vàng và 10 điểm"] --> Back
        Match -->|Đúng| Space{"Thùng còn chỗ?"}
        Space -->|Có| Stock["Nhập kho rác lẻ theo loại món"]
        Space -->|Đầy| Back["Món tiếp tục chạy ở vị trí cũ trên băng"]
        Drag -->|Thả ngoài thùng| Back
        Actor -->|NPC đã mua| NPC{"Đúng nhóm phụ trách và thùng còn chỗ?"}
        NPC -->|Có| Stock
        NPC -->|Không| Back
        Actor -->|Chưa ai xử lý| Back
        Back --> Edge{"Đã chạm hố?"}
        Edge -->|Chưa| Sort
        Edge -->|Rồi| Pit["Trừ 3 vàng và 15 điểm một lần (Fallen)"]
        Pit --> More{"Pha xả 4 kiện trong 8 giây đã kết thúc?"}
        Stock --> More
        More -->|Chưa| Next["Tiếp tục với món hoặc kiện trên băng"]
        Next --> Sort
        Next --> Hit
    end
    More -->|Rồi| Clear["Chờ băng trống hoàn toàn (xử lý hết món và kiện cuối)"] --> Prep
    subgraph Between["2 · Chuẩn bị giữa các đợt (16 giây nghỉ)"]
        Prep["Đếm ngược 16s nghỉ · xem vàng, điểm, kho và đơn sẵn có"] --> Pick{"Làm gì tiếp?"}
        Pick -->|Đủ 3 đợt thường| Swap["Đổi miễn phí một đơn, đặt lại bộ đếm"] --> Pick
        Pick -->|Đơn hàng| Order["Giao đơn có sẵn đủ loại và lượng để lấy vàng"]
        Pick -->|Dọn kho nhanh| Sell["Bán tháo lô rác lẻ dư với giá thấp"]
        Pick -->|Ép khối| Press["16 món cùng mã (nguy hại được trộn) + phí → 1 khối, giải phóng 16 chỗ lẻ"]
        Pick -->|Kho nguy hại| Hazard["Trả phí gửi xử lý hoặc dùng 1 khối nguy hại + phí chế vật phẩm"]
        Pick -->|Nâng trạm| Upgrade["Tăng sức chứa thùng, mua ô khối, giảm tốc băng chuyền, mua hoặc tăng tốc NPC"]
        Pick -->|Phân công| Assign["Đổi NPC sang hữu cơ hoặc tái chế"]
        Order & Sell & Press & Hazard & Upgrade & Assign --> Pick
        Pick -->|Hết 16s hoặc bấm Bỏ qua nghỉ (sau 3s nháy báo)| NextWave["Tự động đóng panel, khóa giao dịch mới, phát SFX"] --> W
        Pick -->|Khiêu chiến Boss| CanBoss{"Vàng >= 300?"}
        CanBoss -->|Chưa| Pick
        CanBoss -->|Rồi| Enter{"Xem phí 300, số dư sau phí, cảnh báo kho gần đầy. Xác nhận?"}
        Enter -->|Chuẩn bị tiếp| Pick
    end
    Enter -->|Vào trận| Pay
    subgraph Boss["3 · Boss Cái Răng · Quái Vật Lục Bình Kết Rác (80 HP, xả đợt liên tục 120s)"]
        Pay["Kiểm tra lại NormalRest và đủ phí, tạo attemptId, trừ 300, lưu checkpoint, đóng panel, đếm ngược 3s cho dùng vật phẩm rồi chạy đồng hồ 120s"] --> Live{"Trận đang diễn ra"}
        Live -->|Kết thúc pha xả 4 kiện và băng trống| BR["Nghỉ 6s, đồng hồ boss vẫn chạy. Chỉ bán tháo hoặc gửi xử lý từ kho chung"]
        BR -->|Hết 6s hoặc Bỏ qua nghỉ| Resume["Tự đóng panel, khóa giao dịch, phát SFX và xả đợt kiện Boss tiếp"] --> Live
        BR -->|Hết giờ| Lose
        Live -->|Pause| Pause["Che kín sân, dừng băng và đồng hồ"] -->|Tiếp tục| Live
        Live -->|Thoát hoặc kill app| Recover["Mở lại từ checkpoint sau phí, tính thua lượt"] --> W
        Live -->|Định kỳ Boss tung chiêu| Bind["Phóng Rễ Lục Bình khóa nắp 1 thùng rác"] --> Pull["Người chơi kéo giật Tay máy lên trên 3 lần để nhổ gốc mở thùng"] --> Live
        Live -->|Có kiện| Crate["Xả kiện lớn lên băng"]
        Crate --> Smash["Đập kiện, xử lý 6 món vào kho thật. Rác lẻ chạm hố làm Boss hồi +2 HP (khi không Choáng)"]
        Smash --> Close{"Cả 6 món đã xử lý hoặc rơi hố?"}
        Close -->|Chưa| Smash
        Close -->|Rồi| Count{"Ít nhất 4 món đúng ngay lần đầu, kể cả NPC?"}
        Count -->|Có| Damage["Trạm bắn đạn năng lượng gây 10 sát thương"]
        Count -->|Không| Zero["Gây 0 sát thương"]
        Crate -.->|Kiện nguyên chạm hố| Lost["Chốt 0/6 một lần, trừ 18 vàng/90 điểm & Boss hồi +10 HP"] --> Zero
        Live -->|Chủ động dùng Thiết bị Vô hiệu hóa| Item["Gây 30 sát thương, quét đứt rễ khóa thùng, hủy kiện chưa xuất đợt hiện tại & Choáng 12s"]
        Item --> Keep["Trong 12s Choáng: Boss ngừng tung chiêu và ngừng hồi máu"]
        Damage & Zero & Keep --> HP{"Boss còn máu?"}
        HP -->|Có| Live
        Live -->|Hết giờ và boss còn máu (Vàng >= 0)| Lose["Thua lượt, mất 300 phí, giữ kho, vàng, vật phẩm còn lại, NPC/nâng cấp và điểm màn"] --> W
    end
    HP -->|Hết máu · thắng ngay| Result["Hoàn thành Cái Răng, đổi điểm màn thành số sao"]
    Result -->|Thắng khi đã đăng nhập| Rank["Xếp sao giảm dần, cùng sao thì thời gian đánh boss ngắn hơn đứng trước"]
    Result -->|Chơi Khách, chỉ lưu cục bộ| Finish
    Rank --> Finish((Kết thúc))
    Rule["Mỗi khi vàng thay đổi trong màn"] -.->|Vàng < 0| Reset["Reset sạch vàng, điểm, kho, NPC, nâng cấp, đơn, Neutralizer về Levels; giữ màn mở"] --> Init
```


Xem [quy tắc biên v3.3](DECISIONS.md), [kiến trúc Unity](UNITY_ARCHITECTURE.md) và [kế hoạch triển khai](IMPLEMENTATION_PLAN.md).
