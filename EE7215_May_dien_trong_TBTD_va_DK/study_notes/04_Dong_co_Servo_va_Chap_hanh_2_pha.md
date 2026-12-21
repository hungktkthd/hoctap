# Bài 04: Động cơ Servo (DC Servo & AC ServoMotor Chấp hành 2 pha)

> **Học phần:** EE7215 — Máy điện trong thiết bị tự động và điều khiển (Cao học Kỹ thuật Điện — HaUI)  
> **Nguồn giáo trình đối chiếu:** `[3]` Nguyễn Trọng Thắng (*Máy điện đặc biệt*, Ch. 3, tr. 49–50), `[4]` *EE4205* HUST (mục 2.3.1, tr. 47–56).

---

## 1. Năm yêu cầu tính năng bắt buộc của Động cơ Chấp hành (Servo) `[4, tr. 47]`

Động cơ chấp hành là thiết bị biến đổi tín hiệu điều khiển dưới dạng điện áp thành chuyển động cơ (tốc độ / góc quay) với 5 yêu cầu cốt lõi:
1. **Các đặc tính làm việc (cơ và điều chỉnh) phải tuyến tính.**
2. **Tác động nhanh:** Mômen quán tính rôto $J$ nhỏ, hằng số thời gian cơ điện nhỏ.
3. **Công suất điều khiển nhỏ** (dễ ghép nối mạch khuếch đại).
4. **Làm việc tin cậy**, kích thước và trọng lượng nhỏ.
5. **KHÔNG có hiện tượng tự chạy** khi không có hoặc khi cắt tín hiệu điều khiển ($U_{\text{đk}} = 0$).

---

## 2. Động cơ Servo Một chiều (DC Servo Motor) `[4, mục 2.3.1.2, tr. 47–48]`

### 2.1. Cấu tạo đặc trưng
- **Bản chất:** Động cơ một chiều kích từ độc lập.
- **Stato (Phần cảm):** 2 kiểu kích từ:
  - *Kích từ điện từ:* Cực từ ghép từ lá thép KTĐ, quấn dây kích từ cấp nguồn DC độc lập ($U_{\text{kt}} = \text{const}$).
  - *Kích từ từ điện (nam châm vĩnh cửu):* Cực từ là nam châm vĩnh cửu.
- **Rôto (Phần ứng — tối ưu quán tính cực nhỏ):**
  - *Rôto rỗng không dẫn từ* (giảm mạnh trọng lượng và quán tính $J$).
  - *Rôto hình đĩa* nối với dây quấn mạch in (hoặc dạng không tiếp xúc).

### 2.2. Phương trình đặc tính tuyến tính trong hệ đơn vị tương đối `[4, tr. 48]`
- Mômen điện từ:
  $$M = C_M \Phi_t I_{\text{ư}}$$
- Điều khiển phần ứng (thay đổi điện áp điều khiển $U_{\text{đk}}$ đặt vào phần ứng, giữ $\Phi_t = \text{const}$):
  - Hệ số tín hiệu: $\alpha = \dfrac{U_{\text{đk}}}{U_{\text{ư-đm}}}$
  - Tốc độ tương đối: $\nu = \dfrac{n}{n_0}$ ($n_0$: tốc độ không tải lý tưởng khi $M = 0, \alpha = 1$)
  - Mômen tương đối: $m = \dfrac{M}{M_{\text{kđ}}}$ ($M_{\text{kđ}}$: mômen khởi động khi $n = 0, \alpha = 1$)
  - **Phương trình đặc tính cơ & điều chỉnh tuyến tính tuyệt đối:**
    $$\nu = \alpha - m$$

---

## 3. Động cơ Chấp hành Không đồng bộ Hai pha (AC ServoMotor) `[3, tr. 49–50]`, `[4, tr. 51–56]`

![Kết cấu rôto cốc rỗng nguyên bản AC ServoMotor](../assets/fig5_02_ac_servo_struct.png)

![Đặc tính chống tự quay nguyên bản AC ServoMotor](../assets/fig5_07_ac_servo_curve.png)

### 3.1. Cấu tạo chống quán tính và tăng điện trở rôto `[3, Hình 3.14, tr. 49]`
- **Công suất đặc trưng:** Nhỏ, khoảng `0,1 ÷ 300 W`.
- **Stato:** Hai dây quấn đặt vuông góc $90^\circ$ điện trong không gian:
  - Cuộn kích thích $W_{\text{kt}}$ nối lưới xoay chiều cố định.
  - Cuộn điều khiển $W_{\text{đk}}$ nhận điện áp điều khiển $U_{\text{đk}}$.
- **Rôto cốc rỗng không từ tính:** Hình cốc mỏng bằng nhôm hoặc hợp kim đồng – nhôm có điện trở suất cao, quay giữa **Stato ngoài** và **lõi thép Stato trong cố định** → mômen quán tính $J$ cực bé và điện trở rôto $r'_2$ rất lớn!
- **Đánh đổi thiết kế:** Khe hở không khí kép lớn (`δ = 0,3 ÷ 1,4 mm`) làm dòng từ hóa $I_0$ tăng, $\cos\varphi$ và hiệu suất thấp hơn IM 1 pha động lực thông thường `[3, tr. 50]`.

### 3.2. Ba phương pháp điều khiển tốc độ & Điều kiện CHỐNG TỰ CHẠY `[3, Hình 3.15, tr. 50]`, `[4, tr. 51–56]`
- **Ba phương pháp điều khiển `[4, tr. 51–54]`:**
  - *Điều khiển biên độ* ($U_{\text{kt}} = \text{const},\, \beta = 90^\circ$, đổi $U_{\text{đk}}$): $\nu = \dfrac{2(\alpha_e - m)}{1 + \alpha_e^2}$ (đặc tính cơ tuyến tính nhưng cắt nhau; đặc tính điều chỉnh phi tuyến).
  - *Điều khiển pha* ($U_{\text{kt}}, U_{\text{đk}} = \text{const}$, đổi $\beta$): $\nu = \sin\beta - m$ (tuyến tính hoàn toàn nhưng bộ dịch pha phức tạp).
  - *Điều khiển hỗn hợp (biên – pha)* (mắc tụ mạch kích thích + điện trở $R$ mạch điều khiển): $\nu = \dfrac{2(\alpha_e\sin\beta - m)}{1 + \alpha_e^2}$ (sơ đồ rất đơn giản, hay gặp trong thực tế).
- **Điều kiện CHỐNG TỰ QUAY `[3, tr. 50]`, `[4, tr. 54–56]`:** Khi mất tín hiệu điều khiển ($U_{\text{đk}} = 0$), máy trở thành động cơ KĐB 1 pha chỉ còn cuộn kích thích $W_{\text{kt}}$. Nếu $r'_2$ nhỏ ($s_m = 0{,}2 \div 0{,}3 < 1$) → $M_{1\text{pha}} > 0$ nên rôto **tự tiếp tục quay**.
- **Giải pháp bắt buộc:** Chế tạo $r'_2$ lớn để đẩy độ trượt tới hạn lên vùng $s_m \ge 1$:
  $$s_m = \frac{r'_2}{x_1 + x'_2} \ge 1 \qquad (\text{thực tế chế tạo: } s_m = 2 \div 4 \text{ [4, tr. 56] hoặc } 3 \div 4 \text{ [3, tr. 50]})$$
  Khi đó, trong toàn miền $0 < s < 1$, mômen tổng một pha $M_{1\text{pha}} < 0$ → rôto **hãm dừng tức khắc**, đồng thời tuyến tính hóa đặc tính cơ $M(n)$! Ngoài ra cần tránh 4 sai sót công nghệ chế tạo (cách điện lá thép kém, ngắn mạch vòng dây Stato, đặt lệch góc $\ne 90^\circ$, khe hở/thành rôto không đều) `[4, tr. 56]`.

### 3.3. Động cơ Servo Công nghiệp Hiện đại (Vòng kín)
- Dùng thân máy **PMSM** hoặc **BLDC** (SĐĐ hình sin) rôto NCVC quán tính thấp kết hợp **cảm biến phản hồi vị trí/tốc độ độ phân giải cao (Encoder quang học hoặc Resolver)** gắn trực tiếp ở đuôi trục, điều khiển vòng kín vị trí – tốc độ – mômen (FOC) cho Robot công nghiệp và máy CNC `[2]`, `[4, tr. 78]`.
