# Bài 03: Động cơ Không chổi than (BLDC) và Động cơ Đồng bộ Nam châm vĩnh cửu (PMSM)

> **Học phần:** EE7215 — Máy điện trong thiết bị tự động và điều khiển (Cao học Kỹ thuật Điện — HaUI)  
> **Nguồn giáo trình đối chiếu:** `[2]` Trần Vĩnh Thái (*DKTD*, slides 47–74), `[4]` *EE4205* HUST (mục 2.3.3, tr. 77–78).

---

## 1. Động cơ Một chiều Không chổi than (BLDC Motor)

### 1.1. Bản chất cấu tạo `[2, slides 59–68]`
- Về bản chất, **BLDC = Động cơ xoay chiều nam châm vĩnh cửu + Bộ chuyển mạch điện tử (IC công suất) + Cảm biến vị trí rôto (Hall / Encoder)**.
- **Stato:** Lõi thép lá KTĐ đặt dây quấn nhiều pha (thường 3 pha) ở phần tĩnh → tản nhiệt dễ dàng hơn động cơ DC có chổi than.
- **Rôto:** Gắn **nam châm vĩnh cửu (NCVC)**, không có cổ góp – chổi than → loại bỏ tia lửa điện, giảm quán tính quay, tuổi thọ cao và ít bảo trì.

### 1.2. Phân loại theo dạng Sức điện động (SĐĐ) cảm ứng `[2, slides 67–68]`
| Tiêu chí | BLDC dạng SĐĐ hình thang (Trapezoidal) | BLDC / PMSM dạng SĐĐ hình sin (Sinusoidal) |
| :--- | :--- | :--- |
| **Chuyển mạch** | 6 bước rời rạc theo cảm biến Hall (cấp 2 pha dẫn/lần) | Điều biến PWM hình sin liên tục (FOC) |
| **Gợn sóng mômen** | Có gợn sóng tại các thời điểm chuyển mạch | **Rất nhỏ**, quay cực êm ở tốc độ thấp |
| **Độ phức tạp & Ứng dụng** | Đơn giản, kinh tế — quạt, kéo tải công suất, xe điện nhỏ | Yêu cầu cảm biến phân giải cao — Servo chính xác |

### 1.3. Hệ phương trình cơ bản `[2, slides 71, 74]`, `[4, tr. 77]`
- **Sức điện động phản ứng:**
  $$E = 2 N l r B \omega$$
- **Mômen điện từ:**
  $$T = \frac{4 N}{\pi} B r l (\pi i) = 4 N r l B i$$
- **Tốc độ quay theo tần số chuyển mạch của IC công suất `[4, tr. 77]`:**
  $$n = \omega_m \frac{60}{2\pi} = 60 f_{\text{IC}} \quad (\text{vòng/phút})$$
  *(Thay đổi tần số xung phát ra từ IC công suất sẽ thay đổi trực tiếp tốc độ động cơ.)*

### 1.4. So sánh BLDC với DC có chổi than & Xu hướng HVAC `[2, sl. 59–60]`, `[4, tr. 77–78]`
- **Ưu thế vượt trội:** Hiệu suất cao, mật độ công suất lớn, đặc tính nhiệt tốt (cuộn dây ở Stato), dải tốc độ rộng, không phát sinh tia lửa cổ góp.
- **Hạn chế:** Chi phí đầu tư ban đầu và độ phức tạp bộ điều khiển điện tử cao hơn DC chổi than và IM 1 pha.
- **Xu hướng ngành điện lạnh – HVAC `[4, tr. 78]`:** Trong khi động cơ vòng ngắn mạch (cực xẻ) và động cơ tụ thường trực (PSC) từng chiếm ưu thế tuyệt đối trong quạt gió, hiện nay các hệ thống HVAC hiện đại đang chuyển dịch mạnh sang **động cơ BLDC tích hợp vi xử lý** nhằm giảm đáng kể điện năng tiêu thụ, kiểm soát linh hoạt luồng khí, hỗ trợ truyền thông và vận hành êm hơn.

---

## 2. Động cơ Đồng bộ Nam châm vĩnh cửu (PMSM)

### 2.1. Phân loại kết cấu Rôto PMSM `[2, slides 47–48]`
1. **Rôto cực lồi cổ điển** (ví dụ $2p = 2$): Cấu trúc cực từ lồi mang nam châm kích từ.
2. **Rôto nam châm gắn bề mặt (SPM — Surface-mounted PM):** Các phiến NCVC dán trực tiếp lên bề mặt ngoài lõi trụ rôto (ví dụ $2p = 8$); điện cảm trục dọc và ngang gần bằng nhau ($L_d \approx L_q$), chế tạo đơn giản, cần đai bọc giữ NCVC ở tốc độ cao.
3. **Rôto nam châm đặt chìm trong lõi thép (IPM — Interior PM):** Các khối NCVC chôn sâu bên trong lõi lá thép rôto (ví dụ $2p = 4$); chịu lực ly tâm xuất sắc ở tốc độ rất cao và tạo sự bất đối xứng từ trở giữa trục $d$ và trục $q$ ($L_d \neq L_q$), sinh thêm **thành phần mômen từ trở** bên cạnh mômen nam châm!

### 2.2. Hai chiến lược điều khiển PMSM `[2, slides 55–56]`
- **Điều khiển vòng hở $V/f$:** Giữ tỷ số điện áp/tần số không đổi để điều chỉnh tốc độ đồng bộ $n = n_1 = 60f/p$; cấu trúc đơn giản nhưng đáp ứng động hạn chế, dễ mất đồng bộ khi tải biến thiên đột ngột.
- **Điều khiển tựa theo từ thông rôto (FOC — Vector Control trên hệ trục $d–q$):** Biến đổi dòng 3 pha $(i_a, i_b, i_c)$ qua phép biến đổi Clarke/Park sang hệ trục tọa độ quay gắn với rôto $(i_d, i_q)$ nhờ cảm biến vị trí rôto; tách độc lập điều khiển từ thông ($i_d$) và điều khiển mômen ($i_q$), đạt chất lượng động lực học tương đương (và vượt trội về mật độ công suất so với) động cơ DC kích từ độc lập.
