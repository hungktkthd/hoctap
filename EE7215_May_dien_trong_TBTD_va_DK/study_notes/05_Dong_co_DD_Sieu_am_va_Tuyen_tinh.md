# Bài 05: Động cơ Giảm tốc Trực tiếp (DD), Động cơ Siêu âm, Động cơ Tuyến tính & Đối chiếu 8 Động cơ

> **Học phần:** EE7215 — Máy điện trong thiết bị tự động và điều khiển (Cao học Kỹ thuật Điện — HaUI)  
> **Nguồn giáo trình đối chiếu:** `[1]` Vũ Gia Hanh et al., `[2]` Trần Vĩnh Thái (*DKTD*, slides 99–100), `[3]` Nguyễn Trọng Thắng, `[4]` *EE4205* HUST (tr. 87, 91).

---

## 1. Động cơ Giảm tốc Truyền động Trực tiếp (Direct Drive — DD)

- **Ý tưởng cấu tạo:** Thay vì dùng động cơ tốc độ cao nối qua hộp giảm tốc bánh răng (gây độ rơ cơ khí — *backlash*, ma sát, ồn và cần bảo dưỡng), động cơ DD được thiết kế **đường kính rất lớn, thân ngắn, trục rỗng** và **số đôi cực $p$ rất lớn** với vành rôto gắn nhiều cặp nam châm vĩnh cửu mật độ cao.
- **Đặc thù vận hành:** Sinh mômen xoắn cực lớn trực tiếp ở tốc độ thấp ($n_1 = 60f/p$ nhỏ nhờ $p$ lớn), nối thẳng vào tải để **loại bỏ hoàn toàn hộp số cơ khí** và triệt tiêu sai số rơ răng.
- **Ứng dụng:** Bàn xoay chia độ máy CNC, dây chuyền sản xuất bán dẫn, khớp robot chính xác, máy giặt truyền động trực tiếp (Direct Drive).

---

## 2. Động cơ Siêu âm (Ultrasonic Motor — USM)

- **Khác biệt bản chất so với 7 động cơ còn lại:** Đây là loại động cơ **DUY NHẤT** trong 8 động cơ chính **KHÔNG sử dụng nguyên lý điện từ trường**, **không có dây quấn đồng và không có lõi thép kỹ thuật điện**!
- **Cấu tạo:**
  - **Stato:** Vòng đàn hồi kim loại dán các phần tử **gốm áp điện** (piezoelectric ceramic) được kích thích điện áp xoay chiều tần số siêu âm ($> 20\text{ kHz}$).
  - **Rôto:** Đĩa hoặc vòng có lớp vật liệu ma sát ép chặt tiếp xúc trực tiếp lên bề mặt Stato.
- **Nguyên lý:** Hiệu ứng áp điện ngược kích thích sóng uốn chạy dọc vòng đàn hồi Stato; các phần tử bề mặt dao động theo quỹ đạo elip truyền chuyển động quay cho rôto thông qua **lực ma sát tiếp xúc**.
- **Ưu thế & Ứng dụng:** Tự giữ vị trí khi mất điện (mômen giữ lớn nhờ lực ép ma sát), không nhiễu điện từ, chạy cực êm, phản ứng cực nhanh — ứng dụng trong vòng lấy nét ống kính máy ảnh DSLR/Mirrorless, thiết bị quang học và cơ cấu định vị vi mô.

---

## 3. Động cơ Tuyến tính (Linear Motor / LSRM) `[2, slides 99–100]`, `[4, tr. 87, 91]`

- **Bản chất cấu tạo:** Thu được bằng phép biến đổi hình học **cắt dọc theo đường sinh và trải phẳng** một động cơ quay (IM, PMSM hoặc SRM) thành kết cấu thẳng.
- **Cấu trúc LSRM (Linear Switched Reluctance Motor) chuẩn giáo trình `[2, slides 99–100]`, `[4, tr. 87]`:**
  - **Stator phẳng:** Dãy cực lồi thẳng $S_1, S_2, \dots, S_9$ mang các cuộn dây pha tập trung ($a, b, c$ hoặc $a, b, c, d$).
  - **Translator (Phần ứng chuyển động tịnh tiến):** Thanh răng sắt từ $T_1, T_2, \dots, T_6$ không dây quấn, không nam châm, dịch chuyển thẳng song song dải cực Stator cách nhau khe hở không khí.
- **Đặc thù & Ưu điểm:** Tạo trực tiếp lực đẩy dọc phương thẳng (tốc độ đồng bộ tịnh tiến $v_1 = 2\tau f$), **loại bỏ hoàn toàn khâu biến đổi quay–thẳng** (vít me bi, thanh răng–bánh răng, dây đai), đạt gia tốc và độ chính xác định vị cực cao trong bàn trượt CNC tốc độ cao, dây chuyền tự động và tàu đệm từ.

---

## 4. Tổng kết Đối chiếu Cấu tạo Giải phẫu 8 Loại Động cơ EE7215

*(Hình ảnh đối chiếu riêng trong kho ôn thi tổng hợp — xem bảng so sánh chi tiết bên trên từ các giáo trình `[1]`–`[4]`.)*

### Quy luật ghi nhớ nhanh cho bài thi Thạc sĩ
1. **Tương đồng cốt lõi (`7/8`):** Trừ Động cơ Siêu âm (áp điện – ma sát), cả `7/8` động cơ còn lại đều gồm **Stato (lõi lá thép KTĐ + dây quấn)** và **Rôto / Translator** ngăn cách bởi **khe hở không khí không tiếp xúc cơ khí**.
2. **Phân biệt nhanh nhất theo Rôto:**
   - **Lồng sóc cảm ứng:** Chỉ có **ĐC IM 1 pha** (trọng tâm tiểu luận Nhóm 5).
   - **Nam châm vĩnh cửu (NCVC):** **BLDC**, **PMSM** (SPM/IPM), **Servo AC**, **Giảm tốc DD** (vành nhiều cực).
   - **Răng sắt từ không dây quấn:** **ĐC Bước** (SR/VR/Hybrid) và **SRM / LSRM**.
   - **Vành từ cứng trơn không rãnh:** **ĐC Từ trễ (HTS)**.
   - **Đĩa ma sát áp điện:** **ĐC Siêu âm**.
3. **Phân biệt theo bộ phận đặc thù điều khiển:**
   - **Tụ $C_k/C_{lv}$ + CTLT:** ĐC IM 1 pha (đấu thẳng lưới 1 pha 220 V).
   - **Cảm biến Hall + IC chuyển mạch:** ĐC BLDC.
   - **Encoder / Resolver đuôi trục:** ĐC Servo vòng kín.
   - **Bỏ hộp số:** ĐC Giảm tốc DD.
   - **Bỏ vít me bi:** ĐC Tuyến tính.
