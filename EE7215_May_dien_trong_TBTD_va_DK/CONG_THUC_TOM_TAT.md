# Tổng hợp 33 Công thức cốt lõi & Bảng tra nhanh Ôn tập — EE7215

> Tài liệu tra cứu nhanh (hiển thị toán học KaTeX trực tiếp trên GitHub) đồng bộ 100% với **Tiểu luận Thạc sĩ HaUI V5** (`64 trang`, `23 hình vẽ`, `8 bảng`, `33 công thức OMML`) và **Slide Nhóm 5**, đối chiếu trực tiếp từ 04 giáo trình gốc `[1]`–`[4]`.

---

## Chương 2 — Nguyên lý hoạt động và Lý thuyết từ trường quay

1. **Tốc độ đồng bộ & tốc độ góc đồng bộ** `[1, tr. 238, 247]`:
   $$n_1 = \frac{60 f_1}{p} \quad (\text{vòng/phút}); \qquad \omega_1 = \frac{2\pi n_1}{60} = \frac{2\pi f_1}{p} \quad (\text{rad/s})$$
2. **Hệ số trượt & tần số dòng điện rôto** `[1, tr. 238]`:
   $$s = \frac{n_1 - n}{n_1}; \qquad f_2 = s f_1 \quad (s_{\text{đm}} = 0{,}02 \div 0{,}05)$$
3. **Phân tích sóng STĐ đập mạch (Thuyết hai từ trường quay Ferraris)** `[1, tr. 169, CT (11-4a)]`:
   $$F_m \sin\omega t \cos\alpha = \frac{1}{2} F_m \sin(\omega t - \alpha) + \frac{1}{2} F_m \sin(\omega t + \alpha) = F_1 + F_2$$
4. **Biên độ STĐ pha sóng cơ bản** `[1, tr. 179, CT (11-32)]`:
   $$F_f = \frac{2\sqrt{2}}{\pi} \frac{w k_{dq1}}{p} I \approx 0{,}9 \frac{w k_{dq1}}{p} I$$
5. **Hệ số trượt & tần số rôto ứng với hai từ trường quay thuận (A) và ngược (B)** `[1, tr. 320, CT (21-1), (21-2)]`:
   $$s_B = 2 - s; \qquad f_{2A} = s f_1; \qquad f_{2B} = (2 - s) f_1$$
6. **Biên độ sóng thuận & sóng ngược của hệ dây quấn hai pha lệch không gian $\theta$ và thời gian $\beta$** `[2, tr. 18]`:
   $$F_1 = \frac{1}{2}\sqrt{F_{Am}^2 + F_{Bm}^2 - 2 F_{Am} F_{Bm}\cos(\theta + \beta)}, \qquad F_2 = \frac{1}{2}\sqrt{F_{Am}^2 + F_{Bm}^2 - 2 F_{Am} F_{Bm}\cos(\theta - \beta)}$$
7. **Điều kiện tạo từ trường quay tròn lý tưởng ($F_2 = 0$)** `[1, tr. 171]`, `[2, tr. 18]`:
   $$I_A k_{dqA} W_A = I_B k_{dqB} W_B \quad \text{và} \quad \theta = \beta = 90^\circ \;\; (\theta + \beta = 180^\circ)$$
8. **Hệ phương trình chọn phần tử dịch pha $Z_C = r_C + jx_C$** `[2, tr. 20]`:
   $$\begin{cases} \alpha k^2 r_{A1} + \alpha r_C - k x_{A1} = 0 \\ \alpha k^2 x_{A1} + \alpha x_C + k r_{A1} = 0 \end{cases} \quad \left(k = \frac{w_A k_{dqA}}{w_B k_{dqB}},\; \alpha = \frac{U_A}{U_B}\right) \implies x_C < 0 \text{ (tụ điện } C \text{)}$$
9. **Đồ thị vectơ từ thông động cơ vòng ngắn mạch** `[1, tr. 325, Hình 21-8]`:
   $$\dot{\Phi}_f = \dot{\Phi}'_c + \dot{\Phi}_n$$
10. **Phương trình động lực học quay rôto**:
    $$J \frac{\mathrm{d}\omega}{\mathrm{d}t} = M - M_c$$

---

## Chương 3 — Điều chỉnh tốc độ & Đặc tính 5 phương pháp mở máy

1. **Tốc độ quay động cơ không đồng bộ** `[1, tr. 294]`:
   $$n = n_1(1 - s) = \frac{60 f_1}{p}(1 - s)$$
2. **Quy luật điều chỉnh tần số giữ vững năng lực quá tải** `[1, tr. 294, CT (19-5)–(19-7)]`:
   $$M_{\max} = C \frac{U_1^2}{f_1^2}; \qquad \frac{U'_1}{U_1} = \frac{f'_1}{f_1}\sqrt{\frac{M'}{M}} \xrightarrow{M = \text{const}} \frac{U'_1}{U_1} = \frac{f'_1}{f_1}$$
3. **Điều chỉnh tốc độ bằng giảm điện áp lưới ($U_1 = x U_{\text{đm}},\, 0 < x < 1$)** `[1, tr. 296–297, CT (19-10)]`:
   $$M = x^2 M_{\text{đm}}; \qquad n = n_1\left(1 - \frac{s}{x^2}\right)$$
   *(Ví dụ chuẩn `[1, tr. 297]`: $M_{\max}/M_{\text{đm}} = 2$, $s_{\text{đm}} = 0{,}04 \Rightarrow s_m \approx 0{,}15$, $U_{1\min} = 0{,}707\,U_{\text{đm}} \Rightarrow$ dải chỉnh tải mômen không đổi chỉ `≈ 15%`, chỉ hợp tải quạt gió $M_c \propto n^2$.)*

| Phương pháp mở máy | Công tắc ly tâm (CTLT) | Mômen mở máy $M_{\text{kđ}}$ `[2, slides 41–45]` | Chất lượng xác lập |
|---|---|---|---|
| **1. Pha điện trở ($R_k$)** | Ngắt ở `75 ÷ 80%` $n_1$ | `≈ 150 ÷ 170%` $M_{\text{đm}}$ | Trung bình |
| **2. Tụ khởi động (CS)** | Ngắt ở `75 ÷ 80%` $n_1$ | **`≈ 340 ÷ 350%` $M_{\text{đm}}$** (lớn nhất) | Trung bình |
| **3. Tụ thường trực (PSC)** | **Không có CTLT** | `≈ 55 ÷ 60%` $M_{\text{đm}}$ | Cao, chạy êm, rất bền |
| **4. Tụ kép (CSR)** | Ngắt $C_k$ ở `75 ÷ 80%` $n_1$, giữ $C_{lv}$ | `≈ 190 ÷ 200%` $M_{\text{đm}}$ | **Cao nhất** ($\eta, \cos\varphi$) |
| **5. Vòng ngắn mạch ($F$)** | **Không có CTLT** | `≈ 30 ÷ 40%` $M_{\text{đm}}$ (thấp nhất) | Thấp, không đảo chiều |

---

## Chương 4 — Mô hình toán học, Mạch thay thế & Quan hệ năng lượng

1. **Cân bằng điện áp Stato & mạch từ hóa** `[1, tr. 321–322, CT (21-3), (21-4)]`:
   $$\dot{U}_1 = -\dot{E}_{1A} - \dot{E}_{1B} + \dot{I}_1(r_1 + jx_1); \qquad \dot{E}_{1A} = -\dot{I}_{0A} Z_m; \quad \dot{E}_{1B} = -\dot{I}_{0B} Z_m \quad (Z_m = r_m + jx_m)$$
2. **Cân bằng s.đ.đ mạch rôto & cân bằng STĐ** `[1, tr. 322, CT (21-5), (21-6)]`:
   $$\dot{E}'_{2A} = \dot{I}'_{2A}\left(\frac{r'_2}{s} + jx'_2\right) = \dot{E}_{1A}, \qquad \dot{E}'_{2B} = \dot{I}'_{2B}\left(\frac{r'_2}{2 - s} + jx'_2\right) = \dot{E}_{1B}$$
   $$\dot{I}_1 = \dot{I}_{0A} + (-\dot{I}'_{2A}) = \dot{I}_{0B} + (-\dot{I}'_{2B})$$
3. **Hệ số quy đổi rôto lồng sóc ($m_2 = Z_2,\, w_2 = 1/2,\, k_{dq2} = 1$)** `[1, tr. 242]`:
   $$k_e = 2 w_1 k_{dq1}; \qquad k_i = \frac{2 m_1 w_1 k_{dq1}}{Z_2}; \qquad k = k_e k_i = \frac{4 m_1}{Z_2}(w_1 k_{dq1})^2$$
4. **Sức điện động hai nhánh & tổng trở vào tương đương** `[1, tr. 322, CT (21-7)]`:
   $$\dot{E}_{1A} = \dot{I}_1 \frac{1}{1/Z_m + 1/Z'_{2A}}, \qquad \dot{E}_{1B} = \dot{I}_1 \frac{1}{1/Z_m + 1/Z'_{2B}}$$
   $$Z_{\text{vào}}(s) = (r_1 + jx_1) + \frac{Z_m Z'_{2A}}{Z_m + Z'_{2A}} + \frac{Z_m Z'_{2B}}{Z_m + Z'_{2B}}$$
5. **Biểu thức mômen tổng, biểu thức Klôx (Kloss) & điều kiện ổn định tĩnh** `[1, tr. 250–251, 323, CT (16-44), (21-8)]`:
   $$M = M_A + (-M_B) = \frac{1}{\omega_1}\left[I'^2_{2A}\frac{r'_2}{s} - I'^2_{2B}\frac{r'_2}{2 - s}\right]; \qquad \frac{M}{M_{\max}} = \frac{2}{\frac{s}{s_m} + \frac{s_m}{s}}; \qquad \frac{\mathrm{d}M}{\mathrm{d}s} > \frac{\mathrm{d}M_c}{\mathrm{d}s}$$
6. **Cân bằng công suất & hiệu suất** `[1, tr. 242–246]`:
   $$P_{\text{đt}} = P_{\text{đt},A} + P_{\text{đt},B}; \qquad p_{\text{Cu2},A} = s P_{\text{đt},A}; \qquad p_{\text{Cu2},B} = (2 - s) P_{\text{đt},B}$$
   $$P_{\text{cơ}} = (1 - s)\left(P_{\text{đt},A} - P_{\text{đt},B}\right); \qquad P_2 = P_{\text{cơ}} - p_{\text{cơ}} - p_f; \qquad \eta = \frac{P_2}{P_1}\cdot 100\%$$
7. **Điều kiện chống tự quay ở động cơ chấp hành KĐB 2 pha (AC ServoMotor)** `[3, tr. 49–50]`:
   $$s_m > 1 \quad (\text{thiết kế thực tế: } s_m = 3 \div 4,\; \delta = 0{,}3 \div 1{,}4\text{ mm},\; P = 0{,}1 \div 300\text{ W})$$

---

## Chương 5 — Ghi nhớ nhanh cấu tạo 8 loại động cơ chính

- **Tương đồng cốt lõi**: `7/8` động cơ dùng nguyên lý điện từ trường (lõi thép KTĐ ghép lá mang dây quấn + phần động cách nhau khe hở không khí), trừ **ĐC Siêu âm** dùng gốm áp điện và đĩa ma sát ép sát.
- **Khác biệt nhanh nhất qua Rôto & Bộ phận đặc thù**:
  1. **ĐC Bước**: Rôto răng sắt từ / NCVC không dây quấn; chia góc bước $\alpha = 360^\circ / K$ với $K = m n_1 n_2 p$ `[4, tr. 58]`, chạy vòng hở.
  2. **ĐC Servo**: Thân AC/DC (DC Servo tuyến tính $\nu = \alpha - m$ `[4, tr. 48]`) gắn **Encoder / Resolver** đuôi trục phản hồi vòng kín.
  3. **ĐC BLDC**: Rôto NCVC, bỏ chổi than–cổ góp, tích hợp **cảm biến Hall** + nghịch lưu điện tử ($E = 2NlrB\omega$, $T = 4NrlBi$ `[2, sl. 71–74]`, $n = 60 f_{\text{IC}}$ `[4, tr. 77]`).
  4. **ĐC PMSM**: Rôto **NCVC gắn bề mặt (SPM) hoặc đặt chìm (IPM)**, dây quấn sin tối ưu điều khiển FOC.
  5. **ĐC IM 1 pha *(Trọng tâm)***: **Rôto lồng sóc** nhôm/đồng đúc vát nghiêng, 2 dây quấn $W_A, W_B$ lệch $90^\circ$ + **tụ $C_k/C_{lv}$ & CTLT** nối thẳng lưới 1 pha 220 V.
  6. **ĐC Giảm tốc (DD)**: Đường kính lớn, nhiều cực NCVC, trục rỗng **nối thẳng tải bỏ hộp số**.
  7. **ĐC Siêu âm**: **Không lõi thép & không dây quấn**; sóng uốn gốm áp điện truyền lực bằng ma sát.
  8. **ĐC Tuyến tính (LSRM / Linear)**: Cắt dọc & **trải phẳng** động cơ quay (Stator $S_1..S_9$ & Translator $T_1..T_6$ `[2, sl. 99–100]`), bỏ vít me bi/dây đai.
- **Hai kết cấu rôto bổ trợ không dây quấn, không NCVC trong `[2]`–`[4]`**: **ĐC Từ trở chuyển mạch (SRM 6/4, 8/6)** có các pha cách ly điện – từ độc lập `[4, tr. 88]` và **ĐC Từ trễ (Hysteresis — HTS)** rôto vành hợp kim từ cứng trơn không răng rãnh (Vicalloy) cho đặc tính $M = \text{const}$ chạy êm không tiếng ồn (`cosφ = 0,3 ÷ 0,45`) `[3, tr. 61; 4, tr. 89–90]`.
