# Bài 01: Động cơ Không đồng bộ Một pha (Single-Phase Induction Motor — IM 1 pha)

> **Học phần:** EE7215 — Máy điện trong thiết bị tự động và điều khiển (Cao học Kỹ thuật Điện — HaUI)  
> **Nguồn giáo trình đối chiếu:** `[1]` Vũ Gia Hanh et al. (*Máy điện T1*, Ch. 11, 16, 19, 21), `[2]` Trần Vĩnh Thái (*DKTD*, Ch. 1–2), `[3]` Nguyễn Trọng Thắng (*Máy điện đặc biệt*), `[4]` *EE4205* HUST.

---

## 1. Cấu tạo cốt lõi (Bản chất máy điện 2 pha bất đối xứng)

![Cấu tạo tổng thể động cơ IM 1 pha](../assets/fig1_01_overview_dktd.png)

- **Lõi thép Stato:** Ghép từ lá thép kỹ thuật điện (KTĐ) dày `0,5 mm` phủ sơn cách điện để giảm tổn hao dòng xoáy Foucault và từ trễ (`D_ngoài < 990 mm` dùng tấm tròn nguyên) `[1, tr. 226]`.
- **Dây quấn Stato 2 pha lệch $90^\circ$ điện:**
  - **Cuộn chính ($W_A$ — làm việc):** Sơ đồ 24 rãnh ($2p=2$) chiếm `16/24` (`2/3`) số rãnh Stato, nối lưới liên tục `[2, tr. 17]`.
  - **Cuộn phụ ($W_B$ — mở máy):** Chiếm `8/24` (`1/3`) số rãnh Stato, đặt lệch $90^\circ$ điện so với $W_A$ (góc bước rãnh $\alpha_{es} = 2\pi/24 = 15^\circ$, lệch trục đúng `6 rãnh` `[2, tr. 17]`).
- **Rôto lồng sóc:** Thanh dẫn nhôm đúc hoặc đồng nối tắt 2 đầu bằng 2 vành ngắn mạch; máy cỡ nhỏ làm **rãnh chéo một bước răng** để làm yếu sóng điều hòa răng, trừ khử mômen phụ và giảm tạp âm `[1, tr. 227–228, 253–254]`.
- **Khe hở không khí ($\delta$):** Đồng đều và rất nhỏ `δ = 0,2 ÷ 1,0 mm` `[1, tr. 228]` giúp giảm từ trở mạch từ, giảm dòng từ hóa $I_0$ và nâng cao $\cos\varphi$.
- **So sánh mật độ công suất với ĐC 3 pha cùng kích thước `[1, tr. 319]`:** Đạt tối đa `70%` về lý thuyết và `40 ÷ 50%` trong thực tế (trừ loại điện dung).

---

## 2. Nguyên lý hoạt động & Thuyết hai từ trường quay (Ferraris)

![Đặc tính mômen nguyên bản Hình 21-2](../assets/fig2_03_torque_split.png)

1. **Phân tích STĐ đập mạch `[1, CT (11-4a), tr. 169]`:**
   $$F(\alpha, t) = F_m \sin\omega t \cos\alpha = \frac{1}{2} F_m \sin(\omega t - \alpha) + \frac{1}{2} F_m \sin(\omega t + \alpha) = F_1 + F_2$$
2. **Hệ số trượt và tần số rôto hai nhánh `[1, CT (21-1)–(21-2), tr. 320]`:**
   $$s_A = s = \frac{n_1 - n}{n_1}, \qquad s_B = 2 - s, \qquad f_{2A} = s f_1, \qquad f_{2B} = (2 - s) f_1$$
3. **Tại sao không tự khởi động?** Khi $n = 0$ ($s = 1$), $s_A = s_B = 1 \Rightarrow M_A(1) = M_B(1) \Rightarrow M = M_A - M_B = 0$.
4. **Biên độ sóng thuận/ngược & Điều kiện tạo từ trường quay tròn lý tưởng (`F_2 = 0`) `[1, tr. 171]`, `[2, tr. 18–20]`:**
   $$F_1 = \frac{1}{2}\sqrt{F_A^2 + F_B^2 + 2 F_A F_B \cos(\theta - \beta)}, \qquad F_2 = \frac{1}{2}\sqrt{F_A^2 + F_B^2 + 2 F_A F_B \cos(\theta + \beta)}$$
   $$F_2 = 0 \iff I_A k_{dqA} W_A = I_B k_{dqB} W_B \quad \text{và} \quad \theta + \beta = 180^\circ \; (\theta = \beta = 90^\circ)$$
   Hệ phương trình chọn phần tử dịch pha $Z_C = r_C + jx_C$ `[2, tr. 20, slide 39]`:
   $$\begin{cases} \alpha k^2 r_{A1} + \alpha r_C - k x_{A1} = 0 \\ \alpha k^2 x_{A1} + \alpha x_C + k r_{A1} = 0 \end{cases} \implies x_C = -k^2 x_{A1} - \frac{k}{\alpha} r_{A1} < 0 \quad (\text{bắt buộc dùng tụ điện } C)$$

---

## 3. Năm phương pháp mở máy & Điều chỉnh tốc độ

| Loại động cơ IM 1 pha | Công tắc ly tâm (CTLT) | Mômen mở máy $M_{\text{kđ}}$ `[2, tr. 21–23]` | Đặc điểm & Ứng dụng |
| :--- | :--- | :--- | :--- |
| **1. Pha điện trở ($R_k$)** | Ngắt ở `75 ÷ 80%` $n_1$ | `≈ 150 ÷ 170%` $M_{\text{đm}}$ | Kết cấu đơn giản, không dùng tụ; xác lập chạy dây quấn chính `[1, tr. 324]` |
| **2. Tụ khởi động (CS)** | Ngắt ở `75 ÷ 80%` $n_1$ | **`≈ 340 ÷ 350%` $M_{\text{đm}}$** | Mômen mở máy lớn nhất nhờ lệch pha gần $90^\circ$; tải mở máy nặng `[1, tr. 324]` |
| **3. Tụ thường trực (PSC)** | **Không CTLT** | `≈ 55 ÷ 60%` $M_{\text{đm}}$ | Từ trường gần tròn, $\eta$ & $\cos\varphi$ cao, độ tin cậy cơ khí cao; quạt gió `[1, tr. 324]` |
| **4. Tụ kép (CSR)** | Ngắt $C_k$, giữ $C_{lv}$ | `≈ 190 ÷ 200%` $M_{\text{đm}}$ (đỉnh `240%`) | **Chất lượng tổng hợp cao nhất** ($M_{\text{kđ}}$ lớn + $\eta, \cos\varphi$ cao); tủ lạnh, tải nặng `[1, tr. 324]` |
| **5. Vòng ngắn mạch ($F$)** | **Không CTLT** | `≈ 35 ÷ 40%` $M_{\text{đm}}$ | Đơn giản nhất, tổn hao vòng $F$ lớn, không đảo chiều điện được; tải không tải/nhẹ `[1, tr. 325]` |

- **Điều chỉnh tốc độ bằng điện áp Stato `[1, Hình 19-14 & 19-15, CT (19-10), tr. 297]`:**
  $$M = x^2 M_{\text{đm}}, \qquad n = n_1\left(1 - \frac{s}{x^2}\right) \quad \left(x = \frac{U_1}{U_{\text{đm}}}\right)$$
  Với ví dụ chuẩn giáo trình ($M_{\max}/M_{\text{đm}} = 2$, $s_{\text{đm}} = 0{,}04 \Rightarrow s_m \approx 0{,}15$, $U_{1\min} = 0{,}707\,U_{\text{đm}}$), dải chỉnh cho tải mômen không đổi chỉ đạt `≈ 15%` → chỉ phù hợp tải quạt gió ($M_c \propto n^2$).

---

## 4. Mạch điện thay thế Hình 21-4, Ảnh hưởng $r'_2$ & Chuyển đổi ĐC 3 pha sang 1 pha

![Mạch điện thay thế Hình 21-4](../assets/fig4_01_equiv_circuit.png)

- **Biểu thức mômen và bảo toàn công suất `[1, CT (21-3)–(21-8), tr. 321–323]`:**
  $$M = \frac{1}{\omega_1}\left[I'^2_{2A}\frac{r'_2}{s} - I'^2_{2B}\frac{r'_2}{2 - s}\right], \qquad P_{\text{cơ}} = (1 - s)\left(P_{\text{đt},A} - P_{\text{đt},B}\right)$$
  $$p_{\text{Cu2},A} = s P_{\text{đt},A}, \qquad p_{\text{Cu2},B} = (2 - s) P_{\text{đt},B} > P_{\text{đt},B}$$
- **Ảnh hưởng của $r'_2$ `[1, Hình 21-3, tr. 321]`:** Khác với ĐC 3 pha (tăng $r'_2$ không đổi $M_{\max}$), ở ĐC 1 pha tăng $r'_2$ làm dịch $s_{Am}$ sang vùng trượt lớn nơi mômen hãm $M_B$ tăng mạnh → **$M_{\max}$ tổng giảm rõ rệt**.
- **Đấu ĐC 3 pha sang lưới 1 pha `[1, Hình 21-9, tr. 325–326]`:** Nối tụ cho pha thứ 3 (kiểu Y hoặc $\Delta$), chỉ khuyến nghị cho máy có **$P_{\text{đm}} \le 1{,}7\text{ kW}$**.

> 🔗 **Thực hành ngay:** Chạy [`sim1_two_revolving_field.m`](../simulations/sim1_two_revolving_field.m), [`sim2_equivalent_circuit_pu.m`](../simulations/sim2_equivalent_circuit_pu.m) hoặc mở [Phòng thí nghiệm tương tác HTML5](../interactive_lab/index.html).
