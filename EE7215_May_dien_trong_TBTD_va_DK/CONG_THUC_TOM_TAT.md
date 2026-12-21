# Tổng hợp 34 Công thức Nguyên bản Gắn Mã `[1]`–`[4]` & Bảng tra nhanh Ôn tập — EE7215

> Tài liệu tra cứu nhanh (hiển thị toán học KaTeX trực tiếp trên GitHub) đồng bộ 100% với **Tiểu luận Thạc sĩ HaUI V7** (`52 trang`, mẫu học phần HaUI `14 pt`, `21 hình ảnh nguyên bản giáo trình`, `8 bảng`, `34 công thức OMML gắn mã [1]–[4]`), đối chiếu trực tiếp từ 04 giáo trình gốc `[1]`–`[4]`.

---

## Chương 2 — Nguyên lý hoạt động và Lý thuyết từ trường quay (`(2.1)` → `(2.10)`)

1. **(2.1) `[1]` — Tốc độ đồng bộ & tốc độ góc đồng bộ** `[1, tr. 238, 247]`:
   $$n_1 = \frac{60 f_1}{p} \quad (\text{vòng/phút}); \qquad \omega_1 = \frac{2\pi n_1}{60} = \frac{2\pi f_1}{p} \quad (\text{rad/s})$$
2. **(2.2) `[1]` — Hệ số trượt & tần số dòng điện rôto** `[1, tr. 238]`:
   $$s = \frac{n_1 - n}{n_1}; \qquad f_2 = s f_1 \quad (s_{\text{đm}} = 0{,}02 \div 0{,}05)$$
3. **(2.3) `[1]` — Phân tích sóng STĐ đập mạch (Thuyết hai từ trường quay Ferraris)** `[1, tr. 169, CT (11-4a)]`:
   $$F_m \sin\omega t \cos\alpha = \frac{1}{2} F_m \sin(\omega t - \alpha) + \frac{1}{2} F_m \sin(\omega t + \alpha) = F_1 + F_2$$
4. **(2.4) `[1]` — Biên độ STĐ pha sóng cơ bản** `[1, tr. 179, CT (11-32)]`:
   $$F_f = \frac{2\sqrt{2}}{\pi} \frac{w k_{dq1}}{p} I \approx 0{,}9 \frac{w k_{dq1}}{p} I$$
5. **(2.5) `[1]` — Hệ số trượt ứng với từ trường quay ngược (B)** `[1, tr. 320]`:
   $$s_B = \frac{-n_1 - n}{-n_1} = \frac{n_1 + n}{n_1} = 2 - s$$
6. **(2.6) `[1]` — Tần số dòng điện rôto thuận (A) và ngược (B)** `[1, tr. 320, CT (21-1), (21-2)]`:
   $$f_{2A} = s f_1; \qquad f_{2B} = (2 - s) f_1$$
7. **(2.7) `[2]` — Biên độ sóng thuận & sóng ngược của hệ dây quấn hai pha lệch không gian $\theta$ và thời gian $\beta$** `[2, tr. 18]`:
   $$F_1 = \frac{1}{2}\sqrt{F_{Am}^2 + F_{Bm}^2 - 2 F_{Am} F_{Bm}\cos(\theta + \beta)}, \qquad F_2 = \frac{1}{2}\sqrt{F_{Am}^2 + F_{Bm}^2 - 2 F_{Am} F_{Bm}\cos(\theta - \beta)}$$
8. **(2.8) `[1], [2]` — Điều kiện tạo từ trường quay tròn lý tưởng ($F_2 = 0$)** `[1, tr. 171]`, `[2, tr. 18]`:
   $$I_A k_{dqA} W_A = I_B k_{dqB} W_B \quad \text{và} \quad \theta = \beta = 90^\circ \;\; (\theta + \beta = 180^\circ)$$
9. **(2.9) `[2]` — Hệ phương trình chọn phần tử dịch pha $Z_C = r_C + jx_C$** `[2, tr. 20]`:
   $$\begin{cases} \alpha k^2 r_{A1} + \alpha r_C - k x_{A1} = 0 \\ \alpha k^2 x_{A1} + \alpha x_C + k r_{A1} = 0 \end{cases} \quad \left(k = \frac{w_A k_{dqA}}{w_B k_{dqB}},\; \alpha = \frac{U_A}{U_B}\right) \implies x_C < 0 \text{ (tụ điện } C \text{)}$$
10. **(2.10) `[1]` — Đồ thị vectơ từ thông động cơ vòng ngắn mạch** `[1, tr. 325, Hình 21-8]`:
    $$\dot{\Phi}_f = \dot{\Phi}'_c + \dot{\Phi}_n$$

---

## Chương 3 — Điều chỉnh tốc độ & Đặc tính 5 phương pháp mở máy (`(3.1)` → `(3.5)`)

1. **(3.1) `[1]` — Tốc độ quay động cơ không đồng bộ** `[1, tr. 294]`:
   $$n = n_1(1 - s) = \frac{60 f_1}{p}(1 - s)$$
2. **(3.2) `[1]` — Mômen cực đại theo điện áp và tần số** `[1, tr. 294, CT (19-5)]`:
   $$M_{\max} = C \frac{U_1^2}{f_1^2}$$
3. **(3.3) `[1]` — Quy luật điều chỉnh tần số giữ vững năng lực quá tải** `[1, tr. 294, CT (19-6), (19-7)]`:
   $$\frac{U'_1}{U_1} = \frac{f'_1}{f_1}\sqrt{\frac{M'}{M}} \xrightarrow{M = \text{const}} \frac{U'_1}{U_1} = \frac{f'_1}{f_1}$$
4. **(3.4) `[1]` — Quan hệ mômen khi giảm điện áp Stato ($U_1 = x U_{\text{đm}},\, 0 < x < 1$)** `[1, tr. 296]`:
   $$M = x^2 M_{\text{đm}}$$
5. **(3.5) `[1]` — Tốc độ quay khi giảm điện áp Stato** `[1, tr. 297, CT (19-10)]`:
   $$n = n_1\left(1 - \frac{s}{x^2}\right)$$
   *(Ví dụ chuẩn `[1, tr. 297]`: $M_{\max}/M_{\text{đm}} = 2$, $s_{\text{đm}} = 0{,}04 \Rightarrow s_m \approx 0{,}15$, $U_{1\min} = 0{,}707\,U_{\text{đm}} \Rightarrow$ dải chỉnh tải mômen không đổi chỉ `≈ 15%`, chỉ hợp tải quạt gió $M_c \propto n^2$.)*

| Phương pháp mở máy | Công tắc ly tâm (CTLT) | Mômen mở máy $M_{\text{kđ}}$ `[2, slides 41–45]` | Chất lượng xác lập |
|---|---|---|---|
| **1. Pha điện trở ($R_k$)** | Ngắt ở `75 ÷ 80%` $n_1$ | `≈ 150 ÷ 170%` $M_{\text{đm}}$ | Trung bình |
| **2. Tụ khởi động (CS)** | Ngắt ở `75 ÷ 80%` $n_1$ | **`≈ 340 ÷ 350%` $M_{\text{đm}}$** (lớn nhất) | Trung bình |
| **3. Tụ thường trực (PSC)** | **Không có CTLT** | `≈ 55 ÷ 60%` $M_{\text{đm}}$ | Cao, chạy êm, rất bền |
| **4. Tụ kép (CSR)** | Ngắt $C_k$ ở `75 ÷ 80%` $n_1$, giữ $C_{lv}$ | `≈ 190 ÷ 200%` $M_{\text{đm}}$ | **Cao nhất** ($\eta, \cos\varphi$) |
| **5. Vòng ngắn mạch ($F$)** | **Không có CTLT** | `≈ 30 ÷ 40%` $M_{\text{đm}}$ (thấp nhất) | Thấp, không đảo chiều |

---

## Chương 4 — Mô hình toán học, Mạch thay thế & Quan hệ năng lượng (`(4.1)` → `(4.16)`)

1. **(4.1) `[1]` — Phương trình cân bằng điện áp Stato** `[1, tr. 321, CT (21-3)]`:
   $$\dot{U}_1 = -\dot{E}_{1A} - \dot{E}_{1B} + \dot{I}_1(r_1 + jx_1)$$
2. **(4.2) `[1]` — Mạch từ hóa thuận – ngược** `[1, tr. 322, CT (21-4)]`:
   $$\dot{E}_{1A} = -\dot{I}_{0A} Z_m; \qquad \dot{E}_{1B} = -\dot{I}_{0B} Z_m \qquad (Z_m = r_m + jx_m)$$
3. **(4.3) `[1]` — Cân bằng s.đ.đ mạch rôto quy đổi** `[1, tr. 322, CT (21-5)]`:
   $$\dot{E}'_{2A} = \dot{I}'_{2A}\left(\frac{r'_2}{s} + jx'_2\right) = \dot{E}_{1A}; \qquad \dot{E}'_{2B} = \dot{I}'_{2B}\left(\frac{r'_2}{2 - s} + jx'_2\right) = \dot{E}_{1B}$$
4. **(4.4) `[1]` — Hệ số quy đổi rôto lồng sóc ($m_2 = Z_2,\, w_2 = 1/2,\, k_{dq2} = 1$)** `[1, tr. 242]`:
   $$k_e = 2 w_1 k_{dq1}; \qquad k_i = \frac{2 m_1 w_1 k_{dq1}}{Z_2}; \qquad k = k_e k_i = \frac{4 m_1}{Z_2}(w_1 k_{dq1})^2$$
5. **(4.5) `[1]` — Cân bằng sức từ động** `[1, tr. 322, CT (21-6)]`:
   $$\dot{I}_1 = \dot{I}_{0A} + (-\dot{I}'_{2A}); \qquad \dot{I}_1 = \dot{I}_{0B} + (-\dot{I}'_{2B})$$
6. **(4.6) `[1]` — Sức điện động hai nhánh theo dòng Stato** `[1, tr. 322, CT (21-7)]`:
   $$\dot{E}'_{2A} = \dot{E}_{1A} = \dot{I}_1 \frac{1}{1/Z_m + 1/Z'_{2A}}; \qquad \dot{E}'_{2B} = \dot{E}_{1B} = \dot{I}_1 \frac{1}{1/Z_m + 1/Z'_{2B}}$$
7. **(4.7) `[2]` — Phương pháp thành phần đối xứng hai pha** `[2, tr. 19, slides 37–38]`:
   $$\dot{I}_A = \dot{I}_{A1} + \dot{I}_{A2}; \qquad \dot{I}_B = \dot{I}_{B1} + \dot{I}_{B2}$$
8. **(4.8) `[1]` — Biểu thức mômen tổng** `[1, tr. 323, CT (21-8)]`:
   $$M = M_A + (-M_B) = \frac{1}{\omega_1}\left[I'^2_{2A}\frac{r'_2}{s} - I'^2_{2B}\frac{r'_2}{2 - s}\right]$$
9. **(4.9) `[1]` — Biểu thức Klôx (Kloss) & năng lực quá tải** `[1, tr. 250, CT (16-44)]`:
   $$\frac{M}{M_{\max}} = \frac{2}{\frac{s}{s_m} + \frac{s_m}{s}}; \qquad k_m = \frac{M_{\max}}{M_{\text{đm}}}$$
10. **(4.10)–(4.11) `[1]` — Đối chứng trạng thái đứng yên ($s=1$) và quay xác lập ($s<1$)** `[1, tr. 323]`:
    $$s = 1 \Rightarrow Z'_{2A} = Z'_{2B} \Rightarrow \Phi_A = \Phi_B \Rightarrow M = 0; \qquad s < 1 \Rightarrow |Z'_{2B}| < |Z'_{2A}| \Rightarrow \Phi_A > \Phi_B \Rightarrow M > 0$$
11. **(4.12)–(4.15) `[1]` — Cân bằng công suất & hiệu suất** `[1, tr. 242–246, CT (16-24)–(16-35)]`:
    $$P_{\text{đt}} = P_{\text{đt},A} + P_{\text{đt},B}; \qquad p_{\text{Cu2},A} = s P_{\text{đt},A}; \qquad p_{\text{Cu2},B} = (2 - s) P_{\text{đt},B}$$
    $$P_{\text{cơ}} = (1 - s)\left(P_{\text{đt},A} - P_{\text{đt},B}\right); \qquad P_2 = P_{\text{cơ}} - p_{\text{cơ}} - p_f; \qquad \eta = \frac{P_2}{P_1}\cdot 100\%$$
12. **(4.16) `[3]` — Điều kiện chống tự quay ở động cơ chấp hành KĐB 2 pha (AC ServoMotor)** `[3, tr. 49–50]`:
    $$s_m > 1 \quad (\text{thiết kế thực tế: } s_m = 3 \div 4,\; \delta = 0{,}3 \div 1{,}4\text{ mm},\; P = 0{,}1 \div 300\text{ W})$$

---

## Chương 5 — Ba Phương trình Đặc trưng Đối chiếu & Ghi nhớ Cấu tạo 8 Động cơ (`(5.1)` → `(5.3)`)

1. **(5.1) `[4]` — Góc bước cơ bản động cơ Bước (Stepper)** `[4, tr. 57–58]`, `[3, tr. 73]`:
   $$\alpha = \frac{360^\circ}{K}; \qquad K = m n_1 n_2 p$$
2. **(5.2) `[4]` — Đặc tính cơ tuyến tính động cơ DC Servo kích từ độc lập** `[4, tr. 47–48]`:
   $$\nu = \alpha - m$$
3. **(5.3) `[2], [4]` — Sức điện động, mômen và tốc độ động cơ BLDC** `[2, slides 59–74]`, `[4, tr. 77–78]`:
   $$E = 2 N l r B \omega; \qquad T = 4 N r l B i; \qquad n = 60 f_{\text{IC}}$$

- **Tương đồng cốt lõi**: `7/8` động cơ dùng nguyên lý điện từ trường (lõi thép KTĐ ghép lá mang dây quấn + phần động cách nhau khe hở không khí), trừ **ĐC Siêu âm** dùng gốm áp điện và đĩa ma sát ép sát.
- **Khác biệt nhanh nhất qua Rôto & Bộ phận đặc thù**:
  1. **ĐC Bước**: Rôto răng sắt từ / NCVC không dây quấn; chia góc bước theo `(5.1) [4]`, chạy vòng hở.
  2. **ĐC Servo**: Thân AC/DC (DC Servo theo `(5.2) [4]`) gắn **Encoder / Resolver** đuôi trục phản hồi vòng kín.
  3. **ĐC BLDC**: Rôto NCVC, bỏ chổi than–cổ góp, tích hợp **cảm biến Hall** + nghịch lưu điện tử theo `(5.3) [2], [4]`.
  4. **ĐC PMSM**: Rôto **NCVC gắn bề mặt (SPM) hoặc đặt chìm (IPM)**, dây quấn sin tối ưu điều khiển FOC.
  5. **ĐC IM 1 pha *(Trọng tâm)***: **Rôto lồng sóc** nhôm/đồng đúc vát nghiêng, 2 dây quấn $W_A, W_B$ lệch $90^\circ$ + **tụ $C_k/C_{lv}$ & CTLT** nối thẳng lưới 1 pha 220 V.
  6. **ĐC Giảm tốc (DD)**: Đường kính lớn, nhiều cực NCVC, trục rỗng **nối thẳng tải bỏ hộp số**.
  7. **ĐC Siêu âm**: **Không lõi thép & không dây quấn**; sóng uốn gốm áp điện truyền lực bằng ma sát.
  8. **ĐC Tuyến tính (LSRM / Linear)**: Cắt dọc & **trải phẳng** động cơ quay (Stator $S_1..S_9$ & Translator $T_1..T_6$ `[2, sl. 99–100]`), bỏ vít me bi/dây đai.
