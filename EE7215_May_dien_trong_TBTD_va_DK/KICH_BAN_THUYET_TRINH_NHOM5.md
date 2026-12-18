# Kịch Bản Thuyết Trình & Phân Vai Bảo Vệ Chuyên Đề — Nhóm 5 (EE7215)

> **Đề tài:** Nghiên cứu chi tiết Động cơ không đồng bộ một pha (IM 1 pha) & So sánh cấu tạo 8 loại động cơ chính  
> **Học phần:** Máy điện trong thiết bị tự động và điều khiển (`EE7215`) — Cao học Kỹ thuật Điện (HaUI)  
> **Giảng viên hướng dẫn:** TS. Phí Hoàng Nhã  
> **Tổng thời lượng chuẩn:** `18 – 20 phút` (`32 slide`, đồng bộ 100% với Speaker Notes trong [`Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx`](./Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx))

---

## Phân công trình bày tổng thể

| Thành viên Nhóm 5 | Phạm vi Slide | Phần nội dung phụ trách | Thời lượng dự kiến |
| :--- | :---: | :--- | :---: |
| **Nghiêm Đức Bình** | `Slide 01 – 14` | Mở đầu · Phần 01 (Khái niệm) · **Phần 02 Trọng tâm: Cấu tạo chi tiết ĐC IM 1 pha** | `~8 phút 30 giây` |
| **Nguyễn Phi Hùng** | `Slide 15 – 32` | **Phần 03 Trọng tâm: Nguyên lý & Ferraris** · Phần 04 (Ưu/Nhược) · Phần 05 (Mở máy & Điều tốc) · Phần 06 (Mô hình toán Hình 21-4) · Phần 07 (Ứng dụng & **So sánh cấu tạo 8 động cơ**) | `~10 phút 30 giây` |

---

## Bảng điều phối chi tiết 32 Slide (Cue Sheet)

| Slide | Người nói | Thời gian | Ý chính cần nhấn mạnh trước Hội đồng / Giảng viên | Tham chiếu chuẩn |
| :---: | :--- | :---: | :--- | :--- |
| **01** | Nghiêm Đức Bình | `0:30` | Giới thiệu Nhóm 5, tên đề tài và cam kết đối chiếu 100% giáo trình `[1]`–`[4]` | `[1]`–`[4]` |
| **02** | Nghiêm Đức Bình | `0:30` | Nêu bố cục 7 phần, nhấn mạnh 2 trọng tâm (Cấu tạo + Nguyên lý) và trang tổng kết 8 động cơ | — |
| **03–04** | Nghiêm Đức Bình | `1:05` | 4 từ khóa: lưới `220 V / 50 Hz`, từ trường đập mạch, $M_{\text{kđ}} = 0$, bản chất 2 pha bất đối xứng; công suất `70%` lý thuyết / `40–50%` thực tế | `[1, tr. 319]` |
| **05–06** | Nghiêm Đức Bình | `1:05` | Mặt cắt tổng thể 9 bộ phận chia 3 khối: Stato, Rôto lồng sóc & khe hở $\delta$, Phụ trợ mở máy | `[1, tr. 226–228]` |
| **07** | Nghiêm Đức Bình | `0:45` | Lá thép KTĐ `0,35–0,5 mm` giảm Foucault & từ trễ; rãnh nửa kín; vỏ gang/nhôm tản nhiệt | `[1, tr. 226]` |
| **08–09** | Nghiêm Đức Bình | `1:45` | $W_A$ chiếm `2/3` rãnh, $W_B$ chiếm `1/3` rãnh lệch $90^\circ$ điện; sơ đồ 24 rãnh ($2p=2, \alpha_{es}=15^\circ$, lệch 6 rãnh) | `[2, tr. 16–17]` |
| **10** | Nghiêm Đức Bình | `0:50` | Rôto lồng sóc nhôm đúc, không cổ góp/chổi than; vát nghiêng rãnh `~1 bước răng` giảm hài răng & chống dính từ | `[1, tr. 228, 319]` |
| **11** | Nghiêm Đức Bình | `0:45` | Khe hở $\delta = 0{,}2 \div 1{,}0\text{ mm}$: nhỏ để giảm $I_0$ và tăng $\cos\varphi$, nhưng giới hạn bởi dung sai ổ bi | `[1, tr. 228]` |
| **12–13** | Nghiêm Đức Bình | `1:40` | 3 nhóm phụ trợ ($C_k/C_{lv}$, CTLT ngắt ở `75–80%` $n_1$, $R_k$); cấu tạo Stato cực lồi + vòng đồng $F$ ôm `1/3` cực | `[1, tr. 324–327]` |
| **14** | Nghiêm Đức Bình | `0:40` | Ảnh thực tế Stato–Rôto + Bảng tổng hợp cấu tạo → **Chuyển mic cho Nguyễn Phi Hùng** | `[2, tr. 12–13]` |
| **15–16** | Nguyễn Phi Hùng | `1:05` | Cơ chế 4 bước Faraday–Lorentz ($n_1 = 60f_1/p \to e_2 \to i_2 \to F_{\text{đt}} \to 0 < n < n_1$) | `[1, tr. 238]` |
| **17** | Nguyễn Phi Hùng | `1:05` | **Slide trọng tâm:** Ferraris CT (11-4a) phân tách 2 sóng ngược chiều $\frac{1}{2} F_m$; chứng minh $M(1)=0$ và $M = M_A - M_B > 0$ khi $0 < s < 1$ | `[1, tr. 169, 320]` |
| **18** | Nguyễn Phi Hùng | `0:55` | Điều kiện quay tròn ($F_A = F_B, \theta = \beta = 90^\circ$); hệ `[2, tr. 20]` chứng minh bắt buộc $x_C < 0$ (tụ điện); từ trường elip gây rung `2f = 100 Hz` | `[1, tr. 171]`, `[2, tr. 18–20]` |
| **19–20** | Nguyễn Phi Hùng | `1:35` | Quy luật Lenz ở vòng đồng $F$ ($\dot{\Phi}_f = \dot{\Phi}'_c + \dot{\Phi}_n$ kéo quay từ phần không vòng sang vòng $F$); chu trình khởi động 4 giai đoạn | `[1, tr. 325, 327]` |
| **21–22** | Nguyễn Phi Hùng | `0:55` | Tổng hợp ưu/nhược điểm (trực tiếp 1 pha, bền, rẻ vs không tự mở máy, `40–50%` công suất, đập mạch `100 Hz`) | `[1, tr. 319–323]` |
| **23–24** | Nguyễn Phi Hùng | `1:10` | So sánh trực diện 5 kiểu mở máy: CS mạnh nhất (`340–350%`), CSR toàn diện nhất, PSC êm bền bỏ CTLT, vòng ngắn mạch rẻ nhất | `[1, Hình 21-5]`, `[2, tr. 21–23]` |
| **25** | Nguyễn Phi Hùng | `0:50` | Điều tốc qua $U_1$ (`≈ 15%` với tải $M_{\text{đm}}$ — chỉ hợp tải quạt), $p$ (nhảy cấp), $f_1$ ($U_1/f_1 = \text{const}$, tránh CTLT); đảo chiều quay | `[1, tr. 291–297]` |
| **26–27** | Nguyễn Phi Hùng | `1:15` | Mạch thay thế Hình 21-4 & hệ PT (21-3)–(21-7); giải thích định lượng $s=1 \Rightarrow E_{1A}=E_{1B}$ và $s<1 \Rightarrow E_{1A}>E_{1B}$ | `[1, tr. 321–323]` |
| **28** | Nguyễn Phi Hùng | `0:55` | Mômen tổng CT (21-8) và dòng năng lượng; nhấn mạnh $p_{\text{Cu2},B} = (2-s)P_{\text{đt},B} > P_{\text{đt},B}$ (nhánh ngược hãm & đốt nóng rôto) | `[1, tr. 246, 323]` |
| **29–30** | Nguyễn Phi Hùng | `0:55` | 4 nhóm ứng dụng thực tiễn + nhắc xu hướng HVAC chuyển dịch sang BLDC tích hợp vi xử lý | `[1]`, `[4, tr. 78]` |
| **31** | Nguyễn Phi Hùng | `1:15` | **Trang tổng kết 8 động cơ:** 3 nhóm kiến trúc (Lồng sóc / NCVC–Răng từ–Cảm biến / Đặc biệt), `7/8` dùng điện từ trừ Siêu âm dùng áp điện | `[1]`–`[4]` |
| **32** | Cả nhóm | `0:20` | Cảm ơn TS. Phí Hoàng Nhã & lớp, sẵn sàng trả lời câu hỏi phản biện | — |

---

## 6 Câu hỏi Phản biện Dự kiến (Ôn nhanh trước giờ lên bục)

1. **Tại sao bắt buộc dùng tụ điện để đạt từ trường quay tròn?** → Từ hệ `[2, tr. 20]`, $x_C = -k^2 x_{A1} - (k/\alpha) r_{A1} < 0$ luôn âm (dung kháng).
2. **Tại sao tăng $r'_2$ làm giảm $M_{\max}$ ở ĐC 1 pha nhưng không làm giảm ở ĐC 3 pha?** → Ở 1 pha, dịch $s_{Am}$ sang trượt lớn kéo theo mômen hãm $M_B$ tăng mạnh nên hiệu $M_A - M_B$ giảm (`Hình 21-3` `[1, tr. 321]`).
3. **AC ServoMotor 2 pha chống tự chạy bằng cách nào?** → Rôto cốc rỗng điện trở lớn đẩy $s_m = 3 \div 4 > 1$, khiến $M_\Sigma < 0$ trên toàn miền $0 < s < 1$ khi $U_{\text{đk}} = 0$ (`Hình 3.15` `[3, tr. 50]`).
4. **Vì sao không chạy biến tần tần số thấp với động cơ CS/CSR?** → Khi $n < 75\% n_1$, công tắc ly tâm CTLT đóng lại cấp điện liên tục cho cuộn phụ $W_B$ và tụ $C_k$ gây quá nhiệt cháy dây.
5. **Điều chỉnh điện áp Stato có nhược điểm gì?** → Do $M = x^2 M_{\text{đm}}$ và $n = n_1(1 - s/x^2)$, với tải $M_{\text{đm}}$ dải chỉnh chỉ đạt `≈ 15%` (đến $0{,}707\,U_{\text{đm}}$ là mất ổn định) và tổn hao trượt lớn, chỉ hợp tải quạt gió (`[1, tr. 297]`).
6. **Khi nào dùng ĐC 3 pha chạy lưới 1 pha?** → Đấu tụ cho pha thứ 3 (Hình 21-9), nhưng công suất và quá tải suy giảm, chỉ khuyến nghị với **$P_{\text{đm}} \le 1{,}7\text{ kW}$** (`[1, tr. 326]`).
