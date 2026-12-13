# Green Factory v3.2 — Asset manifest

## 1. Tài nguyên v3.2

Kiểm kê theo bộ art đã bàn giao và file thực tế trong workspace. Trạng thái gắn tài nguyên vào scene/prefab còn chờ kiểm tra trong Unity Editor.

**Import ảnh Unity.** Texture Type = Sprite (2D and UI), PPU = 32, Filter Mode = Point, Compression = None, NPOT Scale = None, tắt mipmap. Dùng Clamp mặc định và Repeat cho các dòng có nhãn Repeat. Cắt sheet Multiple theo lưới kích thước khung trong bảng. Giữ Max Size đủ lớn cho ảnh gốc. [Unity Sprite import settings](https://docs.unity3d.com/cn/2022.3/Manual/texture-type-sprite.html)

**9-slice.** Đọc cột theo thứ tự trái / dưới / phải / trên, đơn vị px trên từng sprite. Giá trị ở file mới có metadata là cấu hình bàn giao. Các giá trị còn lại là khuyến nghị theo hình học ảnh gốc. Dấu — dùng cho sprite co giãn đều hoặc hiển thị theo kích thước gốc. [Unity Sprite Editor](https://docs.unity3d.com/cn/2022.2/Manual/sprite-editor-use.html)

**Import âm thanh Unity.** BGM stereo Vorbis 44,1 kHz, Preserve Sample Rate, Load Type = Streaming, bật Loop trên AudioSource. SFX mono PCM 16-bit 44,1 kHz, Preserve Sample Rate, Load Type = Decompress On Load, Compression Format = PCM, tắt Loop. Phát sfx_wave_start theo sự kiện bắt đầu xả, kể cả khi panel còn mở. [Unity Audio Clip](https://docs.unity3d.com/kr/2018.3/Manual/class-AudioClip.html)

### Cutscene

| Đường dẫn | Kích thước px | Frame | Import Unity | 9-slice px | Ghi chú |
|---|---:|---:|---|---|---|
| [Assets/Art/Cutscenes/cutscene_win_cai_rang.png](Cutscenes/cutscene_win_cai_rang.png) | 1664×936 | 1 | Single | — | Cảnh thắng lần đầu. Dải đáy 20% cho thoại Typewriter. Max Size ≥ 2048. |
| [Assets/Art/Cutscenes/GreenFactory_Intro_VietNam.gif](Cutscenes/GreenFactory_Intro_VietNam.gif) | 800×450 | 128 khung GIF | Chuỗi khung | — | Giữ GIF nguồn. Nếu cần AnimationClip, dùng các khung ảnh được trích từ GIF. |
| [Assets/Art/Cutscenes/GreenFactory_Login_Dusk.gif](Cutscenes/GreenFactory_Login_Dusk.gif) | 1200×675 | 10 khung GIF | Chuỗi khung | — | Giữ GIF nguồn. Nếu cần AnimationClip, dùng các khung ảnh được trích từ GIF. |
| [Assets/Art/Cutscenes/Sân phân loại rác buổi sớm.png](Cutscenes/S%C3%A2n%20ph%C3%A2n%20lo%E1%BA%A1i%20r%C3%A1c%20bu%E1%BB%95i%20s%E1%BB%9Bm.png) | 1672×941 | 1 | Single | — | — |

### Kiện, thùng và rác

| Đường dẫn | Kích thước px | Frame | Import Unity | 9-slice px | Ghi chú |
|---|---:|---:|---|---|---|
| [Assets/Art/Sprites/Bales/2_1_normal_bale.png](Sprites/Bales/2_1_normal_bale.png) | 288×48 | 6 × 48×48 | Multiple | — | Kiện hỗn hợp thường ở trạng thái nguyên vẹn (6 frame rung nhẹ theo băng chuyền, không xé nứt trước khi bấm). |
| [Assets/Art/Sprites/Bales/2_1_normal_bale_cracked.png](Sprites/Bales/2_1_normal_bale_cracked.png) | 288×48 | 6 × 48×48 | Multiple | — | — |
| [Assets/Art/Sprites/Bales/2_3_hazard_bale.png](Sprites/Bales/2_3_hazard_bale.png) | 288×48 | 6 × 48×48 | Multiple | — | — |
| [Assets/Art/Sprites/Bales/2_4_boss_bale_cracked.png](Sprites/Bales/2_4_boss_bale_cracked.png) | 336×56 | 6 × 56×56 | Multiple | — | — |
| [Assets/Art/Sprites/Bales/2_4_boss_bale_intact.png](Sprites/Bales/2_4_boss_bale_intact.png) | 336×56 | 6 × 56×56 | Multiple | — | — |
| [Assets/Art/Sprites/Bins/4_1_organic_bin.png](Sprites/Bins/4_1_organic_bin.png) | 576×72 | 6 × 96×72 | Multiple | — | — |
| [Assets/Art/Sprites/Bins/4_2_recyclable_bin.png](Sprites/Bins/4_2_recyclable_bin.png) | 576×72 | 6 × 96×72 | Multiple | — | — |
| [Assets/Art/Sprites/Bins/4_3_hazardous_bin.png](Sprites/Bins/4_3_hazardous_bin.png) | 576×72 | 6 × 96×72 | Multiple | — | — |
| [Assets/Art/Sprites/Trash/block_hazardous.png](Sprites/Trash/block_hazardous.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/Sprites/Trash/block_organic.png](Sprites/Trash/block_organic.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/Sprites/Trash/block_recyclable.png](Sprites/Trash/block_recyclable.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/Sprites/Trash/broken_bulb.png](Sprites/Trash/broken_bulb.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/Sprites/Trash/cardboard.png](Sprites/Trash/cardboard.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/Sprites/Trash/chemical_bottle.png](Sprites/Trash/chemical_bottle.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/Sprites/Trash/drink_can.png](Sprites/Trash/drink_can.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/Sprites/Trash/food_scraps.png](Sprites/Trash/food_scraps.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/Sprites/Trash/fruit_peel.png](Sprites/Trash/fruit_peel.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/Sprites/Trash/leaves.png](Sprites/Trash/leaves.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/Sprites/Trash/plastic_bottle.png](Sprites/Trash/plastic_bottle.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/Sprites/Trash/used_battery.png](Sprites/Trash/used_battery.png) | 32×32 | 1 | Single | — | — |

### Boss, NPC và nhân vật

| Đường dẫn | Kích thước px | Frame | Import Unity | 9-slice px | Ghi chú |
|---|---:|---:|---|---|---|
| [Assets/Art/Sprites/Boss/boss_cai_rang_defeated.png](Sprites/Boss/boss_cai_rang_defeated.png) | 128×128 | 1 | Single | — | Quái Vật Lục Bình Kết Rác sau khi được thanh lọc sạch rác, nở hoa sen & lục bình. |
| [Assets/Art/Sprites/Boss/boss_cai_rang_hit.png](Sprites/Boss/boss_cai_rang_hit.png) | 128×128 | 1 | Single | — | Quái Vật Lục Bình Kết Rác nhăn mặt trúng đòn. |
| [Assets/Art/Sprites/Boss/boss_cai_rang_idle_sheet.png](Sprites/Boss/boss_cai_rang_idle_sheet.png) | 768×128 | 6 × 128×128 | Multiple | — | Quái Vật Lục Bình Kết Rác dập dềnh trên sông Cần Thơ, phát lặp 8–10 FPS (đề xuất 9 FPS). |
| [Assets/Art/Sprites/Boss/boss_cai_rang_portrait.png](Sprites/Boss/boss_cai_rang_portrait.png) | 48×48 | 1 | Single | — | Chân dung Quái Vật Lục Bình Kết Rác. |
| [Assets/Art/Sprites/Boss/boss_hyacinth_bind.png](Sprites/Boss/boss_hyacinth_bind.png) | 288×88 | 3 × 96×88 | Multiple | — | 3 giai đoạn đám lục bình trồi từ trong lòng thùng bịt kín miệng thùng (0: bọng lá & hoa trồi bít miệng thùng, 1: kéo lên lộ rễ căng, 2: kéo giãn 2/3 sắp bật gốc; mặt trước thùng từ `y>=15` đè lên gốc rễ để rễ mọc từ trong họng thùng ra). |
| [Assets/Art/Sprites/Boss/item_neutralizer.png](Sprites/Boss/item_neutralizer.png) | 48×48 | 1 | Single | — | Thiết bị Vô hiệu hóa (-30 HP, quét đứt rễ khóa thùng & làm choáng Boss 12s). |
| [Assets/Art/Sprites/Boss/Concept/boss_phu_quoc.png](Sprites/Boss/Concept/boss_phu_quoc.png) | 128×128 | 1 | Single | — | Concept Boss Phú Quốc: Tàu Kéo Lưới Ma. |
| [Assets/Art/Sprites/Boss/Concept/boss_phu_quoc_portrait.png](Sprites/Boss/Concept/boss_phu_quoc_portrait.png) | 48×48 | 1 | Single | — | Chân dung Concept Boss Phú Quốc. |
| [Assets/Art/Sprites/Boss/Concept/boss_hcm.png](Sprites/Boss/Concept/boss_hcm.png) | 128×128 | 1 | Single | — | Concept Boss TP.HCM: Xe Ép Rác Giờ Cao Điểm. |
| [Assets/Art/Sprites/Boss/Concept/boss_hcm_portrait.png](Sprites/Boss/Concept/boss_hcm_portrait.png) | 48×48 | 1 | Single | — | Chân dung Concept Boss TP.HCM. |
| [Assets/Art/Sprites/Boss/Concept/boss_da_nang.png](Sprites/Boss/Concept/boss_da_nang.png) | 128×128 | 1 | Single | — | Concept Boss Đà Nẵng: Cua Máy Cảng Biển. |
| [Assets/Art/Sprites/Boss/Concept/boss_da_nang_portrait.png](Sprites/Boss/Concept/boss_da_nang_portrait.png) | 48×48 | 1 | Single | — | Chân dung Concept Boss Đà Nẵng. |
| [Assets/Art/Sprites/Boss/Concept/boss_quang_ninh.png](Sprites/Boss/Concept/boss_quang_ninh.png) | 128×128 | 1 | Single | — | Concept Boss Quảng Ninh: Gầu Ngoạm Xỉ Than. |
| [Assets/Art/Sprites/Boss/Concept/boss_quang_ninh_portrait.png](Sprites/Boss/Concept/boss_quang_ninh_portrait.png) | 48×48 | 1 | Single | — | Chân dung Concept Boss Quảng Ninh. |
| [Assets/Art/Sprites/Boss/Concept/boss_ha_noi.png](Sprites/Boss/Concept/boss_ha_noi.png) | 128×128 | 1 | Single | — | Concept Trùm Cuối Hà Nội: Tổ Hợp Lò Đốt Cổ Điển. |
| [Assets/Art/Sprites/Boss/Concept/boss_ha_noi_portrait.png](Sprites/Boss/Concept/boss_ha_noi_portrait.png) | 48×48 | 1 | Single | — | Chân dung Concept Trùm Cuối Hà Nội. |
| [Assets/Art/Sprites/Characters/1_1_advisor_portrait.png](Sprites/Characters/1_1_advisor_portrait.png) | 384×64 | 6 × 64×64 | Multiple | — | — |
| [Assets/Art/Sprites/Characters/1_2_npc_sorter.png](Sprites/Characters/1_2_npc_sorter.png) | 1152×64 | 24 × 48×64 | Multiple | — | Sheet hiện hữu gồm 24 tư thế, gồm khung thao tác. |
| [Assets/Art/Sprites/Characters/1_3_robot_arm_claw.png](Sprites/Characters/1_3_robot_arm_claw.png) | 192×32 | 6 × 32×32 | Multiple | — | — |
| [Assets/Art/Sprites/Characters/1_4_arm_segment.png](Sprites/Characters/1_4_arm_segment.png) | 96×32 | 6 × 16×32 | Multiple | — | — |
| [Assets/Art/Sprites/Characters/badge_npc_organic.png](Sprites/Characters/badge_npc_organic.png) | 24×24 | 1 | Single | — | — |
| [Assets/Art/Sprites/Characters/badge_npc_recyclable.png](Sprites/Characters/badge_npc_recyclable.png) | 24×24 | 1 | Single | — | — |

### Băng chuyền, máy móc và môi trường

| Đường dẫn | Kích thước px | Frame | Import Unity | 9-slice px | Ghi chú |
|---|---:|---:|---|---|---|
| [Assets/Art/Sprites/Conveyors/2_4_main_conveyor.png](Sprites/Conveyors/2_4_main_conveyor.png) | 192×32 | 1 | Single | — | Dùng nguyên dải băng ngang. |
| [Assets/Art/Sprites/Conveyors/2_5_sub_conveyor.png](Sprites/Conveyors/2_5_sub_conveyor.png) | 192×32 | 1 | Single | — | Dùng nguyên dải băng ngang. |
| [Assets/Art/Sprites/Environment/5_1_factory_floor.png](Sprites/Environment/5_1_factory_floor.png) | 32×32 | 1 | Single | — | Repeat. Sàn xi măng nhà xưởng. |
| [Assets/Art/Sprites/Environment/5_2_factory_wall.png](Sprites/Environment/5_2_factory_wall.png) | 32×32 | 1 | Single | — | Repeat. Tường gạch nung đỏ liền mạch (không có khung ống lưới). |
| [Assets/Art/Sprites/Environment/5_3_can_tho_window.png](Sprites/Environment/5_3_can_tho_window.png) | 1344×80 | 6 × 224×80 | Multiple | — | Cửa sổ lớn nhìn ra sông Cần Thơ (đã bỏ khung song caro chắn tầm nhìn). |
| [Assets/Art/Sprites/Environment/5_4_window_frame_open.png](Sprites/Environment/5_4_window_frame_open.png) | 224×80 | 1 | Single | — | Khung viền thép cửa sổ rỗng lòng để chiếu trực tiếp nền sông & đoàn ghe xuồng chạy thực. |
| [Assets/Art/Sprites/Environment/5_5_wall_sign.png](Sprites/Environment/5_5_wall_sign.png) | 224×56 | 1 | Single | — | Bảng tên trạm Phân loại rác Cái Răng - Cần Thơ. |
| [Assets/Art/Sprites/Environment/5_6_cai_rang_river_panorama.png](Sprites/Environment/5_6_cai_rang_river_panorama.png) | 640×192 | 1 | Single | — | Toàn cảnh sông Hậu & Chợ nổi Cái Răng lộ ra toàn màn hình khi tường nhà máy sập lúc đánh Boss. |
| [Assets/Art/Sprites/Environment/5_7_cai_rang_boats_sheet.png](Sprites/Environment/5_7_cai_rang_boats_sheet.png) | 384×52 | 4 × 96×52 | Multiple | — | 4 mẫu ghe xuồng chợ nổi Cái Răng (0: ghe cây bẹo trái cây, 1: xuồng bún/cà phê dù đỏ vàng, 2: ghe mui tre dừa/bí đỏ, 3: xuồng hoa & rau chợ sớm). |
| [Assets/Art/Sprites/Environment/5_8_broken_brick_wall.png](Sprites/Environment/5_8_broken_brick_wall.png) | 640×32 | 1 | Single | — | Chân tường gạch nung vỡ nham nhở còn lại sát sau băng chuyền chính khi tường sập vào trận Boss. |
| [Assets/Art/Sprites/Machines/2_6_disposal_pit.png](Sprites/Machines/2_6_disposal_pit.png) | 864×112 | 6 × 144×112 | Multiple | — | — |
| [Assets/Art/Sprites/Machines/2_7_waste_dispenser_machine.png](Sprites/Machines/2_7_waste_dispenser_machine.png) | 768×144 | 6 × 128×144 | Multiple | — | — |

### HUD và bảng nâng cấp

| Đường dẫn | Kích thước px | Frame | Import Unity | 9-slice px | Ghi chú |
|---|---:|---:|---|---|---|
| [Assets/Art/Sprites/UI/HUD/6_1_12_hud_frame.png](Sprites/UI/HUD/6_1_12_hud_frame.png) | 640×32 | 1 | Single | 10/8/10/8 | — |
| [Assets/Art/Sprites/UI/HUD/6_1_13_pause_button.png](Sprites/UI/HUD/6_1_13_pause_button.png) | 64×32 | 2 × 32×32 | Multiple | — | — |
| [Assets/Art/Sprites/UI/HUD/6_1_14_upgrade_button.png](Sprites/UI/HUD/6_1_14_upgrade_button.png) | 64×32 | 2 × 32×32 | Multiple | — | — |
| [Assets/Art/Sprites/UI/HUD/6_1_14_upgrade_button_badge.png](Sprites/UI/HUD/6_1_14_upgrade_button_badge.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/Sprites/UI/HUD/6_1_1_gold_icon.png](Sprites/UI/HUD/6_1_1_gold_icon.png) | 96×16 | 6 × 16×16 | Multiple | — | — |
| [Assets/Art/Sprites/UI/HUD/6_1_3_eco_score.png](Sprites/UI/HUD/6_1_3_eco_score.png) | 96×16 | 6 × 16×16 | Multiple | — | — |
| [Assets/Art/Sprites/UI/HUD/6_1_4_delayed_bar_border.png](Sprites/UI/HUD/6_1_4_delayed_bar_border.png) | 120×16 | 1 | Single | 16/6/17/6 | Căn RectTransform và pivot chung với hai lớp fill. |
| [Assets/Art/Sprites/UI/HUD/6_1_4_delayed_bar_damage_ghost.png](Sprites/UI/HUD/6_1_4_delayed_bar_damage_ghost.png) | 120×16 | 1 | Single | 16/6/17/6 | Lớp HP trễ, đặt dưới fill đỏ. |
| [Assets/Art/Sprites/UI/HUD/6_1_4_delayed_bar_fill_gold.png](Sprites/UI/HUD/6_1_4_delayed_bar_fill_gold.png) | 120×16 | 1 | Single | 16/6/17/6 | — |
| [Assets/Art/Sprites/UI/HUD/6_1_4_delayed_bar_fill_green.png](Sprites/UI/HUD/6_1_4_delayed_bar_fill_green.png) | 120×16 | 1 | Single | 16/6/17/6 | — |
| [Assets/Art/Sprites/UI/HUD/6_1_6_emergency_nl.png](Sprites/UI/HUD/6_1_6_emergency_nl.png) | 288×48 | 6 × 48×48 | Multiple | — | Nguồn HUD Neutralizer cũ. Đối chiếu prefab với item_neutralizer.png trước khi chuyển vào _Legacy. |
| [Assets/Art/Sprites/UI/HUD/6_1_7_bomb_timer.png](Sprites/UI/HUD/6_1_7_bomb_timer.png) | 32×32 | 1 | Single | — | Nguồn vòng timer cũ. Đối chiếu prefab với icon_clock.png trước khi chuyển vào _Legacy. |
| [Assets/Art/Sprites/UI/HUD/6_1_9_tutorial_hand.png](Sprites/UI/HUD/6_1_9_tutorial_hand.png) | 192×32 | 6 × 32×32 | Multiple | — | — |
| [Assets/Art/Sprites/UI/HUD/boss_hp_bar_fill_red.png](Sprites/UI/HUD/boss_hp_bar_fill_red.png) | 120×16 | 1 | Single | 16/6/17/6 | Đặt trên lớp Damage Ghost, cắt theo tiến độ; giữ chung cấu trúc 10 đốt với fill xanh. |
| [Assets/Art/Sprites/UI/HUD/pause_boss_overlay.png](Sprites/UI/HUD/pause_boss_overlay.png) | 64×64 | 1 | Single | — | Repeat. Alpha 240/255 (94,1%). Dùng nền đục phía dưới hoặc ẩn lớp băng chuyền khi Pause. |
| [Assets/Art/Sprites/UI/Icons/6_2_2_sorter_worker.png](Sprites/UI/Icons/6_2_2_sorter_worker.png) | 32×32 | 1 | Single | — | Dùng lại cho npc_worker. |
| [Assets/Art/Sprites/UI/Icons/6_2_3_conveyor_control.png](Sprites/UI/Icons/6_2_3_conveyor_control.png) | 32×32 | 1 | Single | — | Dùng lại cho conveyor_control (nâng cấp giảm tốc độ băng chuyền). |
| [Assets/Art/Sprites/UI/Icons/upg_block_slots.png](Sprites/UI/Icons/upg_block_slots.png) | 48×48 | 1 | Single | — | — |
| [Assets/Art/Sprites/UI/Icons/upg_hazardous_capacity.png](Sprites/UI/Icons/upg_hazardous_capacity.png) | 48×48 | 1 | Single | — | — |
| [Assets/Art/Sprites/UI/Icons/upg_npc_speed.png](Sprites/UI/Icons/upg_npc_speed.png) | 48×48 | 1 | Single | — | — |
| [Assets/Art/Sprites/UI/Icons/upg_organic_capacity.png](Sprites/UI/Icons/upg_organic_capacity.png) | 48×48 | 1 | Single | — | — |
| [Assets/Art/Sprites/UI/Icons/upg_recyclable_capacity.png](Sprites/UI/Icons/upg_recyclable_capacity.png) | 48×48 | 1 | Single | — | — |
| [Assets/Art/Sprites/UI/UpgradePanel/6_3_1_upgrade_panel_frame.png](Sprites/UI/UpgradePanel/6_3_1_upgrade_panel_frame.png) | 448×256 | 1 | Single | 16/13/14/60 | — |
| [Assets/Art/Sprites/UI/UpgradePanel/6_3_2_tab_button.png](Sprites/UI/UpgradePanel/6_3_2_tab_button.png) | 160×20 | 2 × 80×20 | Multiple | 9/7/9/7 | — |
| [Assets/Art/Sprites/UI/UpgradePanel/6_3_3_upgrade_card.png](Sprites/UI/UpgradePanel/6_3_3_upgrade_card.png) | 200×44 | 1 | Single | 9/7/9/7 | — |
| [Assets/Art/Sprites/UI/UpgradePanel/6_3_4_buy_button.png](Sprites/UI/UpgradePanel/6_3_4_buy_button.png) | 192×24 | 3 × 64×24 | Multiple | 7/7/7/7 | — |
| [Assets/Art/Sprites/UI/UpgradePanel/6_3_5_close_button.png](Sprites/UI/UpgradePanel/6_3_5_close_button.png) | 48×24 | 2 × 24×24 | Multiple | — | — |

### UI chung, menu và bản đồ

| Đường dẫn | Kích thước px | Frame | Import Unity | 9-slice px | Ghi chú |
|---|---:|---:|---|---|---|
| [Assets/Art/UI/Common/button_danger.png](UI/Common/button_danger.png) | 144×24 | 3 × 48×24 | Multiple | 7/7/7/7 | — |
| [Assets/Art/UI/Common/button_disabled.png](UI/Common/button_disabled.png) | 144×24 | 3 × 48×24 | Multiple | 7/7/7/7 | Với nút khóa tĩnh, dùng sprite thứ ba (button_disabled_2). |
| [Assets/Art/UI/Common/button_primary.png](UI/Common/button_primary.png) | 144×24 | 3 × 48×24 | Multiple | 7/7/7/7 | — |
| [Assets/Art/UI/Common/button_secondary.png](UI/Common/button_secondary.png) | 144×24 | 3 × 48×24 | Multiple | 7/7/7/7 | — |
| [Assets/Art/UI/Common/button_square.png](UI/Common/button_square.png) | 72×24 | 3 × 24×24 | Multiple | 7/7/7/7 | — |
| [Assets/Art/UI/Common/checkbox_off.png](UI/Common/checkbox_off.png) | 14×14 | 1 | Single | — | — |
| [Assets/Art/UI/Common/checkbox_on.png](UI/Common/checkbox_on.png) | 14×14 | 1 | Single | — | — |
| [Assets/Art/UI/Common/chip_frame.png](UI/Common/chip_frame.png) | 64×20 | 1 | Single | 6/5/6/5 | — |
| [Assets/Art/UI/Common/divider_h.png](UI/Common/divider_h.png) | 32×2 | 1 | Single | — | — |
| [Assets/Art/UI/Common/divider_v.png](UI/Common/divider_v.png) | 2×32 | 1 | Single | — | — |
| [Assets/Art/UI/Common/header_plate.png](UI/Common/header_plate.png) | 64×16 | 1 | Single | 6/5/6/5 | — |
| [Assets/Art/UI/Common/input_field.png](UI/Common/input_field.png) | 192×20 | 3 × 64×20 | Multiple | 6/5/6/5 | — |
| [Assets/Art/UI/Common/panel_frame_large.png](UI/Common/panel_frame_large.png) | 96×96 | 1 | Single | 12/12/12/12 | — |
| [Assets/Art/UI/Common/panel_frame_small.png](UI/Common/panel_frame_small.png) | 64×64 | 1 | Single | 12/12/12/12 | — |
| [Assets/Art/UI/Common/section_frame.png](UI/Common/section_frame.png) | 64×48 | 1 | Single | 12/12/12/12 | — |
| [Assets/Art/UI/Common/slider_knob.png](UI/Common/slider_knob.png) | 12×12 | 1 | Single | — | — |
| [Assets/Art/UI/Common/slider_track_bg.png](UI/Common/slider_track_bg.png) | 32×8 | 1 | Single | 4/2/4/2 | — |
| [Assets/Art/UI/Common/slider_track_fill.png](UI/Common/slider_track_fill.png) | 32×8 | 1 | Single | 4/2/4/2 | — |
| [Assets/Art/UI/Common/title_plate.png](UI/Common/title_plate.png) | 96×24 | 1 | Single | 6/5/6/5 | — |
| [Assets/Art/UI/Common/toggle_knob.png](UI/Common/toggle_knob.png) | 10×10 | 1 | Single | — | — |
| [Assets/Art/UI/Common/toggle_track_off.png](UI/Common/toggle_track_off.png) | 32×14 | 1 | Single | — | — |
| [Assets/Art/UI/Common/toggle_track_on.png](UI/Common/toggle_track_on.png) | 32×14 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/arrow_left.png](UI/Icons/arrow_left.png) | 16×16 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/check_mark.png](UI/Icons/check_mark.png) | 16×16 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/coin.png](UI/Icons/coin.png) | 16×16 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/eye_closed.png](UI/Icons/eye_closed.png) | 16×16 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/eye_open.png](UI/Icons/eye_open.png) | 16×16 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/gear.png](UI/Icons/gear.png) | 16×16 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/icon_boss.png](UI/Icons/icon_boss.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/icon_clock.png](UI/Icons/icon_clock.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/icon_cloud_sync.png](UI/Icons/icon_cloud_sync.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/icon_dispose.png](UI/Icons/icon_dispose.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/icon_guest.png](UI/Icons/icon_guest.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/icon_inventory.png](UI/Icons/icon_inventory.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/icon_orders.png](UI/Icons/icon_orders.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/icon_press.png](UI/Icons/icon_press.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/icon_scrap.png](UI/Icons/icon_scrap.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/icon_skip_rest.png](UI/Icons/icon_skip_rest.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/icon_warning_full.png](UI/Icons/icon_warning_full.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/lock.png](UI/Icons/lock.png) | 16×16 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/minus.png](UI/Icons/minus.png) | 16×16 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/plus.png](UI/Icons/plus.png) | 16×16 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/recycle_eco.png](UI/Icons/recycle_eco.png) | 16×16 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/speaker_muted.png](UI/Icons/speaker_muted.png) | 16×16 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/speaker_on.png](UI/Icons/speaker_on.png) | 16×16 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/star_empty.png](UI/Icons/star_empty.png) | 16×16 | 1 | Single | — | — |
| [Assets/Art/UI/Icons/star_filled.png](UI/Icons/star_filled.png) | 16×16 | 1 | Single | — | — |
| [Assets/Art/UI/Map/map_base_vietnam.png](UI/Map/map_base_vietnam.png) | 384×256 | 1 | Single | — | — |
| [Assets/Art/UI/Map/map_vietnam_2d_provinces.png](UI/Map/map_vietnam_2d_provinces.png) | 640×1138 | 1 | Single | — | Bản đồ 2D phẳng phân chia ranh giới các tỉnh Việt Nam (không đồi núi rườm rà), dùng dưới Camera 2.5D nghiêng ~54° bay từ Nam ra Bắc. |
| [Assets/Art/UI/Map/map_vietnam_25d_vertical.png](UI/Map/map_vietnam_25d_vertical.png) | 640×1138 | 1 | Single | — | Bản đồ 2.5D minh họa địa hình nổi dự phòng. |
| [Assets/Art/UI/Map/map_frame.png](UI/Map/map_frame.png) | 96×96 | 1 | Single | 12/12/12/12 | — |
| [Assets/Art/UI/Map/map_label_tag.png](UI/Map/map_label_tag.png) | 48×14 | 1 | Single | 6/5/6/5 | — |
| [Assets/Art/UI/Map/map_node_locked.png](UI/Map/map_node_locked.png) | 16×16 | 1 | Single | — | — |
| [Assets/Art/UI/Map/map_node_selected_ring.png](UI/Map/map_node_selected_ring.png) | 24×24 | 1 | Single | — | — |
| [Assets/Art/UI/Map/map_node_unlocked.png](UI/Map/map_node_unlocked.png) | 64×16 | 4 × 16×16 | Multiple | — | — |
| [Assets/Art/UI/Map/preview_can_tho_bridge.png](UI/Map/preview_can_tho_bridge.png) | 176×80 | 1 | Single | — | — |
| [Assets/Art/UI/Map/route_dot.png](UI/Map/route_dot.png) | 4×4 | 1 | Single | — | — |
| [Assets/Art/UI/Map/thumbnail_frame.png](UI/Map/thumbnail_frame.png) | 48×32 | 1 | Single | 6/6/6/6 | — |
| [Assets/Art/UI/Menu/account_chip_frame.png](UI/Menu/account_chip_frame.png) | 96×24 | 1 | Single | 6/5/6/5 | — |
| [Assets/Art/UI/Menu/avatar_default.png](UI/Menu/avatar_default.png) | 32×32 | 1 | Single | — | — |
| [Assets/Art/UI/Menu/avatar_frame.png](UI/Menu/avatar_frame.png) | 40×40 | 1 | Single | — | — |

### Ảnh tham chiếu và ảnh duyệt

| Đường dẫn | Kích thước px | Frame | Import Unity | 9-slice px | Ghi chú |
|---|---:|---:|---|---|---|
| [Assets/Art/Sprites/Gameplay_Template/ChonManChoi.png](Sprites/Gameplay_Template/ChonManChoi.png) | 774×383 | 1 | Tham chiếu | — | Ảnh tham chiếu bố cục hoặc ảnh duyệt. |
| [Assets/Art/Sprites/Gameplay_Template/DangNhapDangKy.png](Sprites/Gameplay_Template/DangNhapDangKy.png) | 342×363 | 1 | Tham chiếu | — | Ảnh tham chiếu bố cục hoặc ảnh duyệt. |
| [Assets/Art/Sprites/Gameplay_Template/PanelMainMenu, 2026.png](Sprites/Gameplay_Template/PanelMainMenu%2C%202026.png) | 722×973 | 1 | Tham chiếu | — | Ảnh tham chiếu bố cục hoặc ảnh duyệt. |
| [Assets/Art/Sprites/Gameplay_Template/PanelSetting_MainMenu.png](Sprites/Gameplay_Template/PanelSetting_MainMenu.png) | 557×390 | 1 | Tham chiếu | — | Ảnh tham chiếu bố cục hoặc ảnh duyệt. |
| [Assets/Art/Sprites/Gameplay_Template/Trạm phân loại rác ven sông.png](Sprites/Gameplay_Template/Tr%E1%BA%A1m%20ph%C3%A2n%20lo%E1%BA%A1i%20r%C3%A1c%20ven%20s%C3%B4ng.png) | 1671×941 | 1 | Tham chiếu | — | Ảnh tham chiếu bố cục hoặc ảnh duyệt. |
| [gf_ref.png](../../gf_ref.png) | 1152×760 | 1 | Tham chiếu | — | Ảnh tham chiếu bố cục hoặc ảnh duyệt. |
| [docs/green_factory_dot_1_preview.png](../../docs/green_factory_dot_1_preview.png) | 1248×938 | 1 | Tham chiếu | — | Ảnh tham chiếu bố cục hoặc ảnh duyệt. |
| [docs/green_factory_dot_2_preview.png](../../docs/green_factory_dot_2_preview.png) | 1671×941 | 1 | Tham chiếu | — | Ảnh tham chiếu bố cục hoặc ảnh duyệt. |
| [docs/green_factory_dot_3_preview.png](../../docs/green_factory_dot_3_preview.png) | 1248×1034 | 1 | Tham chiếu | — | Ảnh tham chiếu bố cục hoặc ảnh duyệt. |

### BGM và SFX

| Đường dẫn | Định dạng | Kênh | Thời lượng | BPM / Loop | Sự kiện hoặc ngữ cảnh |
|---|---|---|---:|---|---|
| [Assets/Audio/BGM/bgm_boss.ogg](../Audio/BGM/bgm_boss.ogg) | Ogg Vorbis, 44,1 kHz | Stereo | 48.000 s | 140 BPM, lặp toàn clip | Đấu Boss. Bass dồn, giữ khoảng âm lượng cho SFX. |
| [Assets/Audio/BGM/bgm_gameplay.ogg](../Audio/BGM/bgm_gameplay.ogg) | Ogg Vorbis, 44,1 kHz | Stereo | 65.085 s | 118 BPM, lặp toàn clip | Phân loại. Nhịp đều và giai điệu sáng. |
| [Assets/Audio/BGM/bgm_menu.ogg](../Audio/BGM/bgm_menu.ogg) | Ogg Vorbis, 44,1 kHz | Stereo | 50.526 s | 95 BPM, lặp toàn clip | Menu. Ngũ cung, âm vuông mềm và bass triangle. |
| [Assets/Audio/SFX/sfx_bale_break.wav](../Audio/SFX/sfx_bale_break.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 0.28 s | Một lần | Dây đứt, kiện bung và rác văng. |
| [Assets/Audio/SFX/sfx_bale_tap.wav](../Audio/SFX/sfx_bale_tap.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 0.12 s | Một lần | Gõ kiện chắc tay. |
| [Assets/Audio/SFX/sfx_bin_correct.wav](../Audio/SFX/sfx_bin_correct.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 0.18 s | Một lần | Ding cao khi phân loại đúng. |
| [Assets/Audio/SFX/sfx_bin_full.wav](../Audio/SFX/sfx_bin_full.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 0.22 s | Một lần | Hai tiếng cộc trầm khi thùng đầy. |
| [Assets/Audio/SFX/sfx_bin_wrong.wav](../Audio/SFX/sfx_bin_wrong.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 0.25 s | Một lần | Hai nốt buzz tụt xuống khi phân loại sai. |
| [Assets/Audio/SFX/sfx_boss_hit.wav](../Audio/SFX/sfx_boss_hit.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 0.30 s | Một lần | Va kim loại và chớp điện. |
| [Assets/Audio/SFX/sfx_claw_grab.wav](../Audio/SFX/sfx_claw_grab.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 0.10 s | Một lần | Kẹp cơ khí chốt gọn. |
| [Assets/Audio/SFX/sfx_craft_neutralizer.wav](../Audio/SFX/sfx_craft_neutralizer.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 0.45 s | Một lần | Nạp điện tăng cao độ, chốt cuối. |
| [Assets/Audio/SFX/sfx_lose.wav](../Audio/SFX/sfx_lose.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 1.50 s | Một lần | Bốn nốt đi xuống. |
| [Assets/Audio/SFX/sfx_order_deliver.wav](../Audio/SFX/sfx_order_deliver.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 0.35 s | Một lần | Ba tiếng xu lên cao khi giao đơn. |
| [Assets/Audio/SFX/sfx_pit_fall.wav](../Audio/SFX/sfx_pit_fall.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 0.35 s | Một lần | Trượt cao độ và chạm đáy hố. |
| [Assets/Audio/SFX/sfx_press_block.wav](../Audio/SFX/sfx_press_block.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 0.40 s | Một lần | Tiếng xì và va ép. |
| [Assets/Audio/SFX/sfx_ui_click.wav](../Audio/SFX/sfx_ui_click.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 0.08 s | Một lần | Click gỗ và đồng. |
| [Assets/Audio/SFX/sfx_use_neutralizer.wav](../Audio/SFX/sfx_use_neutralizer.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 0.55 s | Một lần | Xung trung hòa với đuôi vọng. |
| [Assets/Audio/SFX/sfx_wave_start.wav](../Audio/SFX/sfx_wave_start.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 0.45 s | Một lần | Hai hồi còi khi đợt mới bắt đầu. |
| [Assets/Audio/SFX/sfx_win.wav](../Audio/SFX/sfx_win.wav) | WAV PCM 16-bit, 44,1 kHz | Mono | 2.50 s | Một lần | Fanfare thắng màn. |

### Bổ sung v3.3 (code-drawn)

Bộ 24 tài nguyên bổ sung cho [GAME_FEEL_SPEC.md](../../docs/GAME_FEEL_SPEC.md) (14 VFX dùng chung + 8 UI Feedback + 2 bộ phận Tay máy), vẽ trực tiếp bằng code pixel art (`code-drawn, no image model`) theo chuẩn PPU = 32, Filter Mode = Point.

| Đường dẫn | Kích thước px | Frame | Import Unity | 9-slice px | Ghi chú |
|---|---:|---:|---|---|---|
| [Assets/Art/Sprites/Characters/robot_arm_rail.png](Sprites/Characters/robot_arm_rail.png) | 32×16 | 1 | Single | — | Repeat ngang. Thanh ray thép gắn dưới mép thanh HUD cho tay máy trượt. |
| [Assets/Art/Sprites/Characters/robot_arm_carriage.png](Sprites/Characters/robot_arm_carriage.png) | 64×24 | 2 × 32×24 | Multiple | — | Khớp trượt tay máy trên thanh ray (frame 0 chờ đèn xanh, frame 1 kẹp đèn vàng), nối xuống `1_4_arm_segment`. |
| [Assets/Art/Sprites/VFX/Common/vfx_pixel.png](Sprites/VFX/Common/vfx_pixel.png) | 4×4 | 1 | Single | — | Hạt pixel cơ bản, nhuộm màu qua Particle System. |
| [Assets/Art/Sprites/VFX/Common/vfx_sparkle.png](Sprites/VFX/Common/vfx_sparkle.png) | 16×16 | 1 | Single | — | Tia sao 4 cánh lấp lánh, nhuộm màu theo ngữ cảnh. |
| [Assets/Art/Sprites/VFX/Common/vfx_shadow.png](Sprites/VFX/Common/vfx_shadow.png) | 32×16 | 1 | Single | — | Bóng đổ khi nhấc hoặc bật rác. |
| [Assets/Art/Sprites/VFX/Common/vfx_glow.png](Sprites/VFX/Common/vfx_glow.png) | 64×64 | 1 | Single | — | Hào quang tròn phân tầng cho vật phẩm và nâng cấp. |
| [Assets/Art/Sprites/VFX/Common/vfx_ring.png](Sprites/VFX/Common/vfx_ring.png) | 64×64 | 1 | Single | — | Vòng tròn lan tỏa điểm chạm. |
| [Assets/Art/Sprites/VFX/Common/vfx_speed_line.png](Sprites/VFX/Common/vfx_speed_line.png) | 32×8 | 1 | Single | — | Vệt chuyển động khi kéo nhanh. |
| [Assets/Art/Sprites/VFX/Impact/vfx_impact.png](Sprites/VFX/Impact/vfx_impact.png) | 32×32 | 1 | Single | — | Tia va chạm khi đập kiện. |
| [Assets/Art/Sprites/VFX/Impact/vfx_dust_sheet.png](Sprites/VFX/Impact/vfx_dust_sheet.png) | 192×32 | 6 × 32×32 | Multiple | — | Chuỗi bụi va chạm 6 frame. |
| [Assets/Art/Sprites/VFX/Impact/vfx_debris_sheet.png](Sprites/VFX/Impact/vfx_debris_sheet.png) | 64×16 | 4 × 16×16 | Multiple | — | 4 mẫu mảnh vỡ kiện (bìa, nhựa, dây, thiếc). |
| [Assets/Art/Sprites/VFX/Environment/vfx_smoke_sheet.png](Sprites/VFX/Environment/vfx_smoke_sheet.png) | 192×32 | 6 × 32×32 | Multiple | — | Khói bốc lên tại hố xử lý. |
| [Assets/Art/Sprites/VFX/Environment/vfx_steam_sheet.png](Sprites/VFX/Environment/vfx_steam_sheet.png) | 192×32 | 6 × 32×32 | Multiple | — | Hơi nước máy ép và ống dẫn. |
| [Assets/Art/Sprites/VFX/Reward/vfx_star_burst.png](Sprites/VFX/Reward/vfx_star_burst.png) | 32×32 | 1 | Single | — | Tia nổ sao 8 cánh khi nhận thưởng. |
| [Assets/Art/Sprites/VFX/Reward/vfx_confetti.png](Sprites/VFX/Reward/vfx_confetti.png) | 8×8 | 1 | Single | — | Mảnh pháo giấy chiến thắng, nhuộm màu qua Particle System. |
| [Assets/Art/Sprites/VFX/Boss/vfx_shockwave.png](Sprites/VFX/Boss/vfx_shockwave.png) | 128×128 | 1 | Single | — | Sóng xung kích khi dùng vật phẩm vô hiệu hóa Boss. |
| [Assets/Art/UI/Feedback/stamp_completed.png](UI/Feedback/stamp_completed.png) | 80×32 | 1 | Single | — | Dấu mộc hoàn thành đơn hàng. |
| [Assets/Art/UI/Feedback/icon_wrong.png](UI/Feedback/icon_wrong.png) | 32×32 | 1 | Single | — | Biểu tượng dấu × khi phân loại sai. |
| [Assets/Art/UI/Feedback/icon_exclamation.png](UI/Feedback/icon_exclamation.png) | 24×24 | 1 | Single | — | Biểu tượng `!` khi NPC phát hiện mục tiêu. |
| [Assets/Art/UI/Feedback/icon_upgrade_arrow.png](UI/Feedback/icon_upgrade_arrow.png) | 32×32 | 1 | Single | — | Mũi tên xanh-vàng khi nâng cấp thành công. |
| [Assets/Art/UI/Feedback/banner_boss_warning.png](UI/Feedback/banner_boss_warning.png) | 240×44 | 1 | Single | 26/8/26/8 | Khung banner cảnh báo Boss trống lòng để đặt TextMeshPro. |
| [Assets/Art/UI/Feedback/banner_victory.png](UI/Feedback/banner_victory.png) | 240×44 | 1 | Single | 26/8/26/8 | Khung banner chiến thắng trống lòng để đặt TextMeshPro. |
| [Assets/Art/UI/Feedback/banner_defeat.png](UI/Feedback/banner_defeat.png) | 240×44 | 1 | Single | 26/8/26/8 | Khung banner thất bại trống lòng để đặt TextMeshPro. |
| [Assets/Art/UI/Feedback/banner_wave_start.png](UI/Feedback/banner_wave_start.png) | 240×44 | 1 | Single | 26/8/26/8 | Khung banner bắt đầu đợt trống lòng để đặt TextMeshPro. |

### Bổ sung v3.4 (Bản đồ 34 tỉnh 2025 HD)

| Đường dẫn | Kích thước px | Frame | Import Unity | 9-slice px | Ghi chú |
|---|---:|---:|---|---|---|
| [Assets/Art/UI/Map/map_vietnam_34_provinces_hd.png](UI/Map/map_vietnam_34_provinces_hd.png) | 1440×1954 | 1 | Single (Bilinear) | — | Bản đồ hành chính 34 tỉnh/thành Việt Nam 2025 trích xuất sạch từ bản đồ chuẩn, dùng cho chiếu Mode-7 camera ~70° bay sát mặt đất không răng cưa. |

## 2. Tài nguyên di sản v2.2

Các file dưới đây nằm ngoài bộ art sử dụng cho v3.2 theo Style Bible và có thể chuyển sang _Legacy khi dọn repo. Giữ 6_2_2_sorter_worker.png cho npc_worker và 6_2_3_conveyor_control.png cho conveyor_control. Hai file HUD cũ có ghi chú đối chiếu ở phần 1 giữ nguyên vị trí cho tới khi kiểm tra prefab.

| Đường dẫn hiện tại | Kích thước px | Frame | Lý do đưa vào danh sách |
|---|---:|---:|---|
| [Assets/Art/Sprites/Bales/2_2_treasure_bale.png](Sprites/Bales/2_2_treasure_bale.png) | 288×48 | 6 × 48×48 | Kiện quà v2.2. Vòng chơi v3.2 dùng kiện phân loại và kiện Boss. |
| [Assets/Art/Sprites/UI/HUD/6_1_2_energy_icon.png](Sprites/UI/HUD/6_1_2_energy_icon.png) | 96×16 | 6 × 16×16 | HUD năng lượng v2.2. HUD v3.2 ưu tiên vàng, điểm, đợt và sức chứa. |
| [Assets/Art/Sprites/UI/HUD/6_1_5_news_ticker.png](Sprites/UI/HUD/6_1_5_news_ticker.png) | 480×24 | 6 × 80×24 | Dải tin HUD v2.2. Layout v3.2 dùng thông tin đợt và Boss. |
| [Assets/Art/Sprites/UI/HUD/6_1_8_ai_badge.png](Sprites/UI/HUD/6_1_8_ai_badge.png) | 192×16 | 6 × 32×16 | Huy hiệu AI v2.2. V3.2 dùng huy hiệu nhóm rác cho NPC. |
| [Assets/Art/Sprites/UI/Icons/6_2_1_crusher_power.png](Sprites/UI/Icons/6_2_1_crusher_power.png) | 32×32 | 1 | Icon nâng lực nghiền v2.2. Bàn ép v3.2 dùng icon_press.png. |
| [Assets/Art/Sprites/UI/Icons/6_2_4_energy_save.png](Sprites/UI/Icons/6_2_4_energy_save.png) | 32×32 | 1 | Icon tiết kiệm năng lượng v2.2. |
| [Assets/Art/Sprites/UI/Icons/6_2_5_energy_capacity.png](Sprites/UI/Icons/6_2_5_energy_capacity.png) | 32×32 | 1 | Icon tăng dung lượng năng lượng v2.2. |
| [Assets/Art/Sprites/UI/Icons/6_2_6_recycle_value.png](Sprites/UI/Icons/6_2_6_recycle_value.png) | 32×32 | 1 | Icon tăng giá trị tái chế của bộ nâng cấp v2.2. |
| [Assets/Art/Sprites/UI/Icons/6_2_7_afk_efficiency.png](Sprites/UI/Icons/6_2_7_afk_efficiency.png) | 32×32 | 1 | Icon tăng hiệu suất AFK của bộ nâng cấp v2.2. |
