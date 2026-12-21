# Tổng hợp 35 Công thức Nguyên bản Gắn Mã `[1]`–`[4]` — Động cơ IM 1 pha & Chấp hành 2 pha (EE7215)

> Tài liệu tra cứu nhanh (hiển thị toán học KaTeX trực tiếp trên GitHub) đồng bộ 100% với **Tiểu luận Thạc sĩ HaUI V9** (`63 trang`, mẫu học phần HaUI `14 pt`, rà soát pháp y 100% nguyên bản không bịa số liệu, `41 hình ảnh đơn lẻ phóng to Ultra-HD`, `8 bảng`, `35 công thức OMML gắn mã [1]–[4]`), đối chiếu từng ký tự trực tiếp với 04 giáo trình gốc `[1]`–`[4]`.

---

## Chương 2 — Nguyên lý hoạt động và Lý thuyết từ trường quay (`(2.1)` → `(2.10)`)

1. **(2.1) `[1]` — Tốc độ đồng bộ & tốc độ góc đồng bộ** `[1, tr. 233, 246–247]`:
   $$n_1 = \frac{60 f_1}{p} \quad (\text{vòng/phút}); \qquad \omega_1 = \frac{2\pi n_1}{60} = \frac{2\pi f_1}{p} \quad (\text{rad/s})$$
2. **(2.2) `[1]` — Hệ số trượt & tần số dòng điện rôto** `[1, tr. 238, CT (16-15)]`:
   $$s = \frac{n_1 - n}{n_1}; \qquad f_2 = s f_1 \quad (s_{\text{đm}} = 0{,}02 \div 0{,}05)$$
3. **(2.3) `[1]` — Phân tích sóng STĐ đập mạch (Thuyết hai từ trường quay)** `[1, tr. 169, CT (11-4a)]`:
   $$F_m \sin\omega t \cos\alpha = \frac{1}{2} F_m \sin(\omega t - \alpha) + \frac{1}{2} F_m \sin(\omega t + \alpha) = F_1 + F_2$$
4. **(2.4) `[1]` — Biên độ STĐ pha sóng cơ bản** `[1, tr. 179, CT (11-32)]`:
   $$F_f = \frac{2\sqrt{2}}{\pi} \frac{w k_{dq1}}{p} I = 0{,}9 \frac{w k_{dq1}}{p} I$$
5. **(2.5) `[1]` — Hệ số trượt ứng với từ trường quay ngược (B)** `[1, tr. 320]`:
   $$s_B = \frac{-n_1 - n}{-n_1} = \frac{n_1 + n}{n_1} = 2 - s$$
6. **(2.6) `[1]` — Tần số dòng điện rôto thuận (A) và ngược (B)** `[1, tr. 320, CT (21-1), (21-2)]`:
   $$f_{2A} = s f_1; \qquad f_{2B} = (2 - s) f_1$$
7. **(2.7) `[2]` — Biên độ sóng thuận & sóng ngược của hệ dây quấn hai pha lệch góc không gian $\theta$ và thời gian $\beta$** `[2, tr. 18, slide 35]` *(đã hiệu đính chuẩn dấu `+` và góc $(\theta-\beta) / (\theta+\beta)$ đúng 100% nguyên bản slide 35)*:
   $$\begin{cases} F_1 = \dfrac{1}{2}\sqrt{F_A^2 + F_B^2 + 2 F_A F_B \cos(\theta - \beta)} \\[8pt] F_2 = \dfrac{1}{2}\sqrt{F_A^2 + F_B^2 + 2 F_A F_B \cos(\theta + \beta)} \end{cases}$$
8. **(2.8) `[1], [2]` — Điều kiện tạo từ trường quay tròn lý tưởng ($F_2 = 0 \Leftrightarrow F_A = F_B,\; \cos(\theta+\beta)=-1$)** `[1, tr. 171]`, `[2, tr. 18]`:
   $$\begin{cases} F_A = F_B \iff I_A k_{dqA} W_A = I_B k_{dqB} W_B \\ \theta + \beta = 180^\circ \;\; (\text{với } \theta = 90^\circ \Rightarrow \beta = 90^\circ;\; F = F_A) \end{cases}$$
9. **(2.9) `[2]` — Hệ phương trình chọn phần tử dịch pha $Z_C = r_C + jx_C$** `[2, tr. 20, slide 39]`:
   $$\begin{cases} \alpha k^2 r_{A1} + \alpha r_C - k x_{A1} = 0 \\ \alpha k^2 x_{A1} + \alpha x_C + k r_{A1} = 0 \end{cases} \quad \left(k = \frac{w_A k_{dqA}}{w_B k_{dqB}},\; \alpha = \frac{U_A}{U_B}\right) \implies x_C = -k^2 x_{A1} - \frac{k}{\alpha} r_{A1} < 0 \text{ (tụ điện } C \text{)}$$
10. **(2.10) `[1]` — Quan hệ véctơ từ thông động cơ vòng ngắn mạch** `[1, tr. 325, Hình 21-8]`:
    $$\dot{\Phi}_f = \dot{\Phi}'_c + \dot{\Phi}_n \qquad (\text{phần cực không có vòng } F \text{ có } \Phi_c - \Phi'_c \text{ đi qua})$$

---

## Chương 3 — Điều chỉnh tốc độ & Đặc tính 5 phương pháp mở máy (`(3.1)` → `(3.5)`)

1. **(3.1) `[1]` — Tốc độ quay động cơ không đồng bộ** `[1, tr. 291, 294]`:
   $$n = n_1(1 - s) = \frac{60 f_1}{p}(1 - s)$$
2. **(3.2) `[1]` — Mômen cực đại theo điện áp và tần số** `[1, tr. 294, CT (19-5)]`:
   $$M_{\max} = C \frac{U_1^2}{f_1^2}$$
3. **(3.3) `[1]` — Quy luật điều chỉnh tần số giữ vững năng lực quá tải** `[1, tr. 294–295, CT (19-6)–(19-9)]`:
   $$\frac{U'_1}{U_1} = \frac{f'_1}{f_1}\sqrt{\frac{M'}{M}} \;\;;\quad M = \text{const}: \frac{U'_1}{U_1} = \frac{f'_1}{f_1} \;\; \text{[CT (19-7)]}$$
   *(Tải $P_{\text{cơ}} = \text{const}$: $U'_1/U_1 = (f'_1/f_1)^{1/2}$ [CT (19-8)]; tải $M \propto n^2$ như quạt gió: $U'_1/U_1 = (f'_1/f_1)^2$ [CT (19-9)].)*
4. **(3.4) `[1]` — Quan hệ mômen khi giảm điện áp Stato ($U_1 = x U_{\text{đm}},\, 0 < x < 1$)** `[1, tr. 296]`:
   $$M = x^2 M_{\text{đm}}$$
5. **(3.5) `[1]` — Tốc độ quay khi giảm điện áp Stato** `[1, tr. 297, CT (19-10)]`:
   $$n = n_1\left(1 - \frac{s}{x^2}\right)$$
   *(Ví dụ chuẩn `[1, tr. 297]`: $M_{\max}/M_{\text{đm}} = 2$, $s_{\text{đm}} = 0{,}04 \Rightarrow s_m = 0{,}15$, $U_{1\min} = 0{,}707\,U_{\text{đm}} \Rightarrow$ dải chỉnh tải $M_c = M_{\text{đm}}$ tối đa `15%`, chỉ hợp tải quạt gió.)*

| Phương pháp mở máy | Bộ ngắt ly tâm (CTLT) | Mômen mở máy $M_{\text{kđ}}$ `[2, tr. 21–23]` | Đặc điểm xác lập `[1, tr. 324–325]` |
|---|---|---|---|
| **1. Điện trở mở máy ($R_k$)** | Cắt ở `75 ÷ 80%` $n_1$ | `≈ 150 ÷ 170%` $M_{\text{đm}}$ | Kết cấu đơn giản, không tụ; chạy dây quấn chính |
| **2. Tụ điện mở máy ($C_k$)** | Cắt ở `75 ÷ 80%` $n_1$ | **`≈ 340 ÷ 350%` $M_{\text{đm}}$** (lớn nhất) | Lệch pha gần $90^\circ$; chạy dây quấn chính |
| **3. Tụ điện làm việc ($C_{lv}$)** | **Không dùng CTLT** | `≈ 55 ÷ 60%` $M_{\text{đm}}$ | Từ trường gần tròn, $\eta$ và $\cos\varphi$ cao |
| **4. Tụ kép ($C_k // C_{lv}$)** | Cắt $C_k$ ở `75 ÷ 80%` $n_1$, giữ $C_{lv}$ | `≈ 190 ÷ 200%` $M_{\text{đm}}$ (đỉnh `240%`) | Kết hợp đồng thời $M_{\text{kđ}}$ lớn và $\eta, \cos\varphi$ cao |
| **5. Vòng ngắn mạch ($F$)** | **Không dùng CTLT** | `≈ 35 ÷ 40%` $M_{\text{đm}}$ (thấp nhất) | Cực đơn giản, tổn hao vòng $F$ lớn, không đảo chiều |

---

## Chương 4 — Mô hình toán học, Mạch thay thế & Quan hệ năng lượng (`(4.1)` → `(4.15)`)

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
11. **(4.12)–(4.15) `[1]` — Cân bằng công suất, tổn hao đồng rôto & hiệu suất** `[1, tr. 243, 247, 323, CT (16-24)–(16-26), (16-35)]`:
    $$P_{\text{đt}} = P_{\text{đt},A} + P_{\text{đt},B}; \qquad p_{\text{Cu2},A} = s P_{\text{đt},A} = I'^2_{2A} r'_2; \qquad p_{\text{Cu2},B} = (2 - s) P_{\text{đt},B} = I'^2_{2B} r'_2$$
    $$P_{\text{cơ}} = (1 - s)\left(P_{\text{đt},A} - P_{\text{đt},B}\right); \qquad P_2 = P_{\text{cơ}} - (p_{\text{cơ}} + p_f); \qquad \eta = \frac{P_2}{P_1} = 1 - \frac{\Sigma p}{P_1}$$

---

## Chương 5 — Mở rộng sang Động cơ chấp hành không đồng bộ hai pha (`(5.1)` → `(5.5)`)

1. **(5.1) `[4]` — Biểu thức mômen điện từ động cơ chấp hành KĐB hai pha** `[4, tr. 51]`:
   $$M = M_{2\text{pha}} = C_M I_{\text{kt}} I_{\text{đk}} \sin\beta \sin\theta \implies M = C I_{\text{đk}} \sin\beta \quad (\theta = \pi/2,\; I_{\text{kt}} = \text{const})$$
2. **(5.2) `[4]` — Phương trình đặc tính khi điều khiển biên độ** ($U_{\text{kt}} = \text{const},\, \beta = 90^\circ$) `[4, tr. 53]`:
   $$\nu = \frac{2(\alpha_e - m)}{1 + \alpha_e^2}$$
3. **(5.3) `[4]` — Phương trình đặc tính khi điều khiển pha** ($U_{\text{kt}} = \text{const},\, U_{\text{đk}} = \text{const}$) `[4, tr. 53]`:
   $$\nu = \sin\beta - m$$
4. **(5.4) `[4]` — Phương trình đặc tính khi điều khiển hỗn hợp biên – pha** `[4, tr. 54]`:
   $$\nu = \frac{2(\alpha_e \sin\beta - m)}{1 + \alpha_e^2}$$
5. **(5.5) `[3], [4]` — Điều kiện chống tự quay của động cơ chấp hành KĐB hai pha** `[3, tr. 50]`, `[4, tr. 55–56]`:
   $$s_m = \frac{r'_2}{x_1 + x'_2} \ge 1 \qquad (\text{thực tế chế tạo: } s_m = 2 \div 4 \text{ [4, tr. 56]} \text{ hoặc } 3 \div 4 \text{ [3, tr. 50]})$$

---

*(Toàn bộ 35 phương trình trên tương ứng chính xác 1-1 với Chương 2, Chương 3, Chương 4 và Chương 5 trong Tiểu luận Thạc sĩ HaUI V9.)*
