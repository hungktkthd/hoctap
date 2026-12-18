# Bài 06: Ngân hàng 30 Câu hỏi Ôn tập & Phản biện Cao học — EE7215

> **Biên soạn:** Nhóm 5 (Nghiêm Đức Bình · Nguyễn Phi Hùng) — HaUI  
> **Chuẩn đối chiếu:** 100% đáp án trích xuất từ 04 tài liệu gốc `[1]`–`[4]` (gồm đủ 4 câu hỏi ôn tập chính thức Chương 21 `[1, tr. 326]`).

---

## Phần I. Cấu tạo và Đặc điểm Động cơ IM 1 pha (Câu 1–6)

**Câu 1 *(Câu hỏi chính thức GT [1, tr. 326])*:** Trình bày cấu tạo động cơ KĐB 1 pha và so sánh với động cơ 3 pha.  
> **Đáp án:** Gồm Stato lõi thép lá KTĐ dày `0,35 ÷ 0,5 mm`, hai dây quấn $W_A$ (`2/3` rãnh) và $W_B$ (`1/3` rãnh) lệch $90^\circ$ điện, rôto lồng sóc vát nghiêng rãnh `~1 bước răng`, khe hở đều `δ = 0,2 ÷ 1,0 mm` và phụ trợ mở máy ($C_k, C_{lv}, R_k$, CTLT hoặc vòng ngắn mạch $F$). Khác ĐC 3 pha đối xứng (3 pha lệch $120^\circ$), trên cùng kích thước ĐC 1 pha chỉ đạt `70%` lý thuyết và `40 ÷ 50%` công suất thực tế (trừ loại điện dung) `[1, tr. 226–228, 319]`.

**Câu 2:** Vì sao cuộn chính $W_A$ thường chiếm `2/3` số rãnh còn cuộn phụ $W_B$ chỉ chiếm `1/3` số rãnh Stato?  
> **Đáp án:** Ở các động cơ ngắt mạch phụ sau mở máy (pha điện trở, tụ khởi động), cuộn chính làm việc liên tục suốt thời gian vận hành nên cần `2/3` rãnh để tăng tiết diện đồng, giảm tổn hao $p_{\text{Cu1}}$ và tăng công suất hữu ích; cuộn phụ chỉ làm việc ngắn hạn vài giây lúc khởi động `[1, tr. 319]`, `[2, tr. 17]`.

**Câu 3:** Trong sơ đồ trải dây quấn đồng tâm 24 rãnh ($2p = 2$) `[2, tr. 17]`, góc bước rãnh $\alpha_{es}$ bằng bao nhiêu và hai cuộn $W_A, W_B$ lệch nhau mấy rãnh?  
> **Đáp án:** $\alpha_{es} = 2\pi p / N_s = 360^\circ \cdot 1 / 24 = 15^\circ$ điện; để lệch $90^\circ$ điện, trục cuộn phụ $W_B$ đặt lệch đúng `90° / 15° = 6 rãnh` so với cuộn chính $W_A$.

**Câu 4:** Tác dụng của việc vát nghiêng rãnh rôto lồng sóc khoảng 1 bước răng Stato?  
> **Đáp án:** Triệt tiêu các sóng điều hòa răng bậc cao (giảm mômen ký sinh gây lõm đặc tính cơ lúc mở máy), chống hiện tượng dính từ giữa răng Stato – Rôto và giảm tiếng ồn điện từ `[1, tr. 228, 251–252]`.

**Câu 5:** Tại sao khe hở không khí $\delta$ của động cơ KĐB 1 pha phải nhỏ (`0,2 ÷ 1,0 mm`) nhưng không được nhỏ tùy ý?  
> **Đáp án:** $\delta$ nhỏ làm giảm từ trở mạch từ chính → giảm dòng từ hóa không tải $I_0$ và tăng $\cos\varphi$. Không làm quá nhỏ để tránh cọ sát cơ khí khi ổ bi mòn/giãn nở nhiệt và hạn chế tổn hao phụ bề mặt răng `[1, tr. 228]`.

**Câu 6:** Công tắc ly tâm (CTLT) có nhiệm vụ gì và tác động ở tốc độ nào?  
> **Đáp án:** Đóng khi rôto đứng yên để cấp điện cho nhánh phụ mở máy; khi rôto đạt **`75 ÷ 80%` $n_1$**, lực ly tâm thắng lực lò xo mở tiếp điểm cắt cuộn phụ $W_B$ (hoặc tụ $C_k$) tránh quá nhiệt cháy dây `[1, tr. 319, 324]`.

---

## Phần II. Nguyên lý hoạt động & Thuyết Hai từ trường quay (Câu 7–13)

**Câu 7 *(Câu hỏi chính thức GT [1, tr. 326])*:** Trình bày nguyên lý làm việc của động cơ KĐB 1 pha.  
> **Đáp án:** Một cuộn dây 1 pha tạo từ trường đập mạch phân tích thành 2 từ trường quay ngược chiều $F_1, F_2$ cùng biên độ $\frac{1}{2} F_m$ và tốc độ $n_1$ (CT 11-4a). Tại $s=1$, $M_A(1) = M_B(1) \Rightarrow M_{\text{kđ}} = 0$ (không tự quay). Khi đẩy rôto quay (nhờ mạch phụ), $0 < s < 1$ nên $s_A = s$ nhỏ ($M_A$ lớn) còn $s_B = 2-s > 1$ ($M_B$ nhỏ, hãm) $\Rightarrow M = M_A - M_B > 0$ giúp máy tự duy trì quay `[1, tr. 169, 320–323]`.

**Câu 8:** Viết biểu thức phân tích Ferraris CT (11-4a) và tần số dòng rôto ứng với hai từ trường quay.  
> **Đáp án:** $F_m \sin\omega t \cos\alpha = \frac{1}{2} F_m \sin(\omega t - \alpha) + \frac{1}{2} F_m \sin(\omega t + \alpha)$; $f_{2A} = s f_1$ (nhỏ, `1 ÷ 2,5 Hz` lúc định mức) và $f_{2B} = (2 - s) f_1 \approx 2 f_1$ (`97,5 ÷ 99 Hz`) `[1, tr. 169, 320]`.

**Câu 9:** Nêu điều kiện để hệ dây quấn 2 pha tạo được từ trường quay tròn lý tưởng ($F_2 = 0$).  
> **Đáp án:** Hai sức từ động pha bằng nhau về biên độ ($I_A k_{dqA} W_A = I_B k_{dqB} W_B$) và thỏa mãn $\theta + \beta = 180^\circ$ (thực tế đặt vuông góc không gian $\theta = 90^\circ \Rightarrow$ lệch pha thời gian $\beta = 90^\circ$) `[1, tr. 171]`, `[2, tr. 18]`.

**Câu 10:** Từ hệ phương trình `[2, tr. 20]`, hãy chứng minh tụ điện là phần tử tối ưu để đạt từ trường quay tròn.  
> **Đáp án:** Từ phương trình $\alpha k^2 x_{A1} + \alpha x_C + k r_{A1} = 0$, vì $\alpha, k, r_{A1}, x_{A1} > 0$ nên $x_C = -k^2 x_{A1} - (k/\alpha) r_{A1} < 0$ luôn âm (dung kháng) → bắt buộc mắc nối tiếp tụ điện $C$ vào cuộn phụ.

**Câu 11:** Giải thích nguyên lý tạo chiều quay của động cơ vòng ngắn mạch (Hình 21-8 `[1, tr. 325]`).  
> **Đáp án:** Theo định luật Lenz, dòng cảm ứng $I_n$ trong vòng đồng $F$ làm từ thông tổng qua phần có vòng $\dot{\Phi}_f = \dot{\Phi}'_c + \dot{\Phi}_n$ trễ pha so với từ thông phần không vòng → cực từ dịch chuyển liên tục **từ phần cực không có vòng ngắn mạch sang phần cực có vòng ngắn mạch $F$**.

**Câu 12:** Tại sao từ trường elip trong động cơ IM 1 pha lại gây rung và ồn lớn hơn động cơ 3 pha?  
> **Đáp án:** Sự tương tác giữa thành phần từ trường thuận và nghịch (quay ngược chiều nhau với vận tốc tương đối $2\omega_1$) sinh ra mômen đập mạch tần số **$2 f_1 = 100\text{ Hz}$** (với lưới `50 Hz`), gây rung cơ học và tiếng ồn điện từ lớn hơn `[1, tr. 320–323]`.

**Câu 13:** Nguyên tắc đảo chiều quay động cơ IM 1 pha? Loại nào không đảo chiều bằng điện được?  
> **Đáp án:** Đảo 2 đầu dây cuộn phụ $W_B$ (hoặc cuộn chính $W_A$, không đảo cả hai); với loại có CTLT phải chờ dừng hẳn rồi mới đảo. Riêng **động cơ vòng ngắn mạch** không đảo chiều điện được vì chiều quay cố định về phía vòng đồng $F$ `[1, tr. 325]`.

---

## Phần III. Mở máy, Điều chỉnh tốc độ & Mạch điện thay thế (Câu 14–22)

**Câu 14 *(Câu hỏi chính thức GT [1, tr. 326])*:** Trình bày 5 phương pháp mở máy ĐC KĐB 1 pha và so sánh mômen mở máy.  
> **Đáp án:** (1) Pha điện trở $R_k$ (`150÷170%` $M_{\text{đm}}$, có CTLT); (2) Tụ khởi động CS (**`340÷350%`** $M_{\text{đm}}$ — lớn nhất, có CTLT); (3) Tụ thường trực PSC (`55÷60%` $M_{\text{đm}}$, không CTLT, chạy êm); (4) Tụ kép CSR (`190÷200%` $M_{\text{đm}}$, chất lượng tổng hợp cao nhất); (5) Vòng ngắn mạch (`30÷40%` $M_{\text{đm}}$ — nhỏ nhất, không CTLT) `[1, Hình 21-5, tr. 324–325]`, `[2, tr. 21–23]`.

**Câu 15 *(Câu hỏi chính thức GT [1, tr. 326])*:** Có thể dùng ĐC 3 pha chạy lưới 1 pha không? Công suất và mômen thay đổi ra sao?  
> **Đáp án:** Có thể (đấu 2 pha vào lưới 1 pha, pha thứ 3 qua tụ điện theo sơ đồ Hình 21-9 Y hoặc $\Delta$). Tuy nhiên công suất, mômen cực đại, khả năng quá tải và hiệu suất đều giảm rõ rệt, chi phí tụ cao → chỉ khuyến nghị áp dụng cho ĐC 3 pha có **$P_{\text{đm}} \le 1{,}7\text{ kW}$** `[1, tr. 325–326]`.

**Câu 16:** Tại sao phương pháp điều chỉnh tốc độ bằng giảm điện áp Stato $U_1 = x U_{\text{đm}}$ chỉ phù hợp với tải quạt gió?  
> **Đáp án:** Vì $M = x^2 M_{\text{đm}}$ và $n = n_1(1 - s/x^2)$ `[1, CT 19-10, tr. 297]`. Với ví dụ chuẩn ($M_{\max}/M_{\text{đm}} = 2, s_{\text{đm}} = 0{,}04 \Rightarrow s_m \approx 0{,}15$), tải mômen không đổi chỉ chỉnh được tối đa `≈ 15%` (đến $U_1 = 0{,}707\,U_{\text{đm}}$ là mất ổn định) và tổn hao trượt $p_{\text{Cu2}} = sP_{\text{đt}}$ tăng mạnh; còn tải quạt gió ($M_c \propto n^2$) giảm mômen cản nhanh khi giảm tốc nên giữ ổn định trên dải rộng hơn.

**Câu 17:** Khi cấp nguồn biến tần điều chỉnh tần số $f_1$ cho động cơ IM 1 pha, cần lưu ý giới hạn kỹ thuật gì?  
> **Đáp án:** Giữ $U'_1 / f'_1 = \text{const}$ với tải mômen không đổi (CT 19-7 `[1, tr. 294]`). Chỉ áp dụng cho loại tụ thường trực (PSC) hoặc bỏ tụ cấp nguồn 2 pha trực tiếp; **tuyệt đối không chạy tần số thấp với loại có CTLT** vì CTLT sẽ đóng lại làm cháy cuộn phụ $W_B$ và tụ $C_k$.

**Câu 18:** Dựa vào mạch thay thế Hình 21-4 `[1, tr. 322]`, chứng minh khi $0 < s < 1$ thì $\Phi_A > \Phi_B$.  
> **Đáp án:** Khi $s < 1$: $\dfrac{r'_2}{2-s} < \dfrac{r'_2}{s} \Rightarrow |Z'_{2B}| < |Z'_{2A}|$; do hai nhánh mắc nối tiếp cùng dòng $\dot{I}_1$ nên $E_{1A} > E_{1B} \Rightarrow \Phi_A > \Phi_B$, từ trường trở thành từ trường quay elip thuận `[1, tr. 323]`.

**Câu 19:** Chứng minh tổn hao đồng rôto ngược $p_{\text{Cu2},B}$ lớn hơn chính công suất điện từ $P_{\text{đt},B}$ đi vào nhánh ngược!  
> **Đáp án:** Vì $s_B = 2 - s > 1$ nên $p_{\text{Cu2},B} = (2 - s) P_{\text{đt},B} = P_{\text{đt},B} + (1 - s) P_{\text{đt},B} > P_{\text{đt},B}$. Phần phụ trội $(1-s)P_{\text{đt},B}$ chính là cơ năng từ trục rôto bị từ trường ngược hãm lại và biến thành nhiệt đốt nóng rôto `[1, tr. 246, 323]`.

**Câu 20:** Giải thích vì sao tăng $r'_2$ làm giảm $M_{\max}$ ở ĐC 1 pha nhưng KHÔNG làm giảm $M_{\max}$ ở ĐC 3 pha?  
> **Đáp án:** Ở ĐC 3 pha không có từ trường quay ngược nên $M_{\max}$ độc lập với $r'_2$. Ở ĐC 1 pha, tăng $r'_2$ đẩy $s_{Am}$ sang vùng trượt lớn hơn, nơi mômen hãm $M_B$ tăng lên rõ rệt nên hiệu $M = M_A - M_B$ bị kéo tụt mạnh (`Hình 21-3` `[1, tr. 321]`).

**Câu 21:** Nêu điều kiện làm việc ổn định tĩnh tại điểm cân bằng đặc tính cơ động cơ và tải.  
> **Đáp án:** $\dfrac{\mathrm{d}M}{\mathrm{d}s} > \dfrac{\mathrm{d}M_c}{\mathrm{d}s}$ (tương đương $\dfrac{\mathrm{d}M_c}{\mathrm{d}n} > \dfrac{\mathrm{d}M}{\mathrm{d}n}$), ứng với nhánh trên có hệ số trượt nhỏ $0 < s < s_m$ `[1, tr. 251]`.

**Câu 22:** Nêu các hệ số quy đổi rôto lồng sóc sang Stato theo `[1, tr. 242]`.  
> **Đáp án:** Coi $m_2 = Z_2, w_2 = 1/2, k_{dq2} = 1 \Rightarrow k_e = 2 w_1 k_{dq1}$, $k_i = \dfrac{2 m_1 w_1 k_{dq1}}{Z_2}$, $k = k_e k_i = \dfrac{4 m_1}{Z_2}(w_1 k_{dq1})^2$.

---

## Phần IV. Bảy loại Động cơ Điều khiển Khác trong EE7215 (Câu 23–30)

**Câu 23:** Làm thế nào để triệt tiêu hiện tượng tự chạy ở động cơ chấp hành KĐB 2 pha (AC ServoMotor)?  
> **Đáp án:** Chế tạo rôto điện trở rất lớn (thường dùng **rôto cốc rỗng** nhôm/đồng–nhôm) sao cho $s_m > 1$ (thực tế thiết kế **`s_m = 3 ÷ 4`**, ví dụ $s_m = 3{,}5$) để khi $U_{\text{đk}} = 0$, mômen tổng $M_\Sigma < 0$ trên toàn miền $0 < s < 1$ hãm dừng rôto ngay lập tức `[3, Hình 3.14–3.15, tr. 49–51]`.

**Câu 24:** Viết phương trình đặc tính tương đối của DC Servo kích từ độc lập điều khiển phần ứng và đặc điểm kết cấu rôto của nó.  
> **Đáp án:** $\nu = \alpha - m$ (tuyến tính hoàn toàn); rôto làm dạng **rôto rỗng không dẫn từ** hoặc **rôto hình đĩa mạch in** để giảm quán tính $J$ xuống cực tiểu `[4, tr. 47–48]`.

**Câu 25:** Tính góc bước $\alpha$ của động cơ bước 4 pha ($m = 4$), số đôi cực rôto $p = 5$, điều khiển đối xứng ($n_1 = 1$) bằng xung đơn cực ($n_2 = 1$) và bằng chế độ nửa bước ($n_1 = 2$).  
> **Đáp án:** Theo `[4, tr. 58]`: $\alpha = 360^\circ / (m n_1 n_2 p)$. Với $n_1 = 1$: $K = 4 \cdot 1 \cdot 1 \cdot 5 = 20 \Rightarrow \alpha = 18^\circ$. Chế độ nửa bước ($n_1 = 2$): $K = 40 \Rightarrow \alpha = 9^\circ$.

**Câu 26:** So sánh BLDC dạng SĐĐ hình thang và BLDC/PMSM dạng SĐĐ hình sin; viết biểu thức $E, T, n$ của BLDC.  
> **Đáp án:** Hình thang chuyển mạch 6 bước đơn giản, kinh tế nhưng có gợn sóng mômen; hình sin điều khiển FOC phức tạp hơn nhưng quay rất êm, phù hợp Servo. Biểu thức: $E = 2NlrB\omega$, $T = 4NrlBi$ `[2, sl. 71, 74]`, $n = 60 f_{\text{IC}}$ `[4, tr. 77]`.

**Câu 27:** Phân biệt kết cấu rôto SPM và IPM của động cơ đồng bộ PMSM `[2, slides 47–48]`.  
> **Đáp án:** SPM dán nam châm trên bề mặt trụ ($L_d \approx L_q$); IPM đặt nam châm chìm bên trong lõi thép ($L_d \neq L_q$), chịu lực ly tâm cao ở tốc độ lớn và tận dụng thêm mômen từ trở trục $d–q$.

**Câu 28:** Ưu điểm độc nhất về điện – từ của động cơ từ trở chuyển mạch (SRM) và nhược điểm chính của nó?  
> **Đáp án:** Các dây quấn pha **cách ly nhau về điện và từ** nên sự cố 1 pha không ảnh hưởng các pha còn lại; rôto không dây quấn/NCVC, tổn hao tập trung trên Stato dễ làm mát. Nhược điểm: gợn sóng mômen cao, ồn, bắt buộc có bộ chuyển mạch bán dẫn + cảm biến vị trí `[4, tr. 87–88]`.

**Câu 29:** Giải thích vì sao đặc tính $M = f(s)$ của động cơ từ trễ (Hysteresis) lại là đường thẳng phẳng và nêu hạn chế công suất của nó.  
> **Đáp án:** Do biên độ từ thông $\Phi_S, \Phi_R$ và góc chậm từ trễ $\theta$ của vật liệu từ cứng (Vicalloy) không phụ thuộc tốc độ quay nên mômen từ trễ $M = \text{const}$ dọc theo trục $s$ (`Hình 4.9d` `[3, tr. 61]`). Hạn chế: công suất chỉ bằng **`1/4`** ĐC cảm ứng cùng kích thước, $\cos\varphi = 0{,}3 \div 0{,}45$ `[4, tr. 90]`.

**Câu 30:** Điểm khác biệt lớn nhất về nguyên lý và cơ cấu truyền động giữa **ĐC Siêu âm**, **ĐC Giảm tốc DD** và **ĐC Tuyến tính** so với ĐC IM 1 pha?  
> **Đáp án:** **ĐC Siêu âm** không dùng từ trường/dây quấn mà dùng sóng đàn hồi gốm áp điện truyền lực ma sát; **ĐC DD** dùng đường kính lớn nhiều cực NCVC trục rỗng bỏ hộp số cơ khí; **ĐC Tuyến tính** trải phẳng Stato–Translator tạo lực đẩy thẳng trực tiếp bỏ vít me bi; còn **ĐC IM 1 pha** dùng rôto lồng sóc cảm ứng nối trực tiếp lưới 1 pha 220 V với chi phí kinh tế nhất `[1]–[4]`.
