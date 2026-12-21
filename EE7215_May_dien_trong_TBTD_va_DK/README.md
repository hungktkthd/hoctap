# EE7215 — Nghiên cứu chi tiết Động cơ không đồng bộ một pha (IM 1 pha)

> **Học phần:** Máy điện trong thiết bị tự động và điều khiển (`EE7215` — 03 tín chỉ)  
> **Chương trình:** Đào tạo trình độ Thạc sĩ — Ngành Kỹ thuật điện (`8520201`) — Trường Đại học Công nghiệp Hà Nội (HaUI)  
> **Nhóm thực hiện:** Nhóm 5 — Nghiêm Đức Bình (`2026700059`), Nguyễn Phi Hùng (`2026700235`)  
> **Giảng viên hướng dẫn:** TS. Phí Hoàng Nhã  

---

## 1. Tài liệu bàn giao chính thức & Học liệu đi kèm

| Tài liệu / Thư mục | Mô tả chi tiết | Trạng thái kiểm định |
|---|---|---|
| [**Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx**](./Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx) | Tiểu luận Thạc sĩ bản Word gốc chuẩn mẫu học phần HaUI **Phiên bản V7** (**52 trang A4**, 01 trang bìa khung đôi có Logo HaUI chính thức, phông *Times New Roman* **`14 pt`**, văn phong tiểu luận liền mạch không phụ thuộc PPT, **21 hình cắt nguyên bản từ giáo trình `[1]`–`[4]`**, **8 bảng nền trắng viền đen**, **34 công thức OMML `14 pt` gắn mã `[1]`–`[4]`**, Mục lục/Danh mục có trường `PAGEREF` sống) | `0 ERRORS, 0 WARNINGS` (`ValidateDocx.cs`) |
| [**Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf**](./Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf) | Bản PDF vector chuẩn in A4 đồng bộ chính xác 1-1: Trang bìa 1 (không đánh số) + Thân bài đánh số liên tục `2–52` căn giữa đầu trang khớp tuyệt đối `90/90` mốc Mục lục/Danh mục | 52 trang A4 đã kiểm tra trực quan |
| [**Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx**](./Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx) | Bài thuyết trình **32 slide** (tài liệu phụ trợ thuyết trình độc lập, không ảnh hưởng bố cục tiểu luận V7), tích hợp đủ **32 ghi chú thuyết trình (Speaker Notes)** | 32/32 slide & notes đã kiểm tra |
| [**Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf**](./Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf) | Bản PDF trình chiếu 32 trang xuất trực tiếp từ PowerPoint, thuận tiện trình chiếu nhanh & in phát tay bảo vệ | 32 trang chuẩn 16:9 |
| [**KICH_BAN_THUYET_TRINH_NHOM5.md**](./KICH_BAN_THUYET_TRINH_NHOM5.md) | Kịch bản phân vai thuyết trình 32 slide (`18–20 phút`, Nghiêm Đức Bình Slide 1–14 & Nguyễn Phi Hùng Slide 15–32) kèm 6 câu phản biện dự kiến | Đồng bộ 32/32 Speaker Notes |
| [**To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf**](./To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf) | **Tờ tóm tắt ôn thi & bảo vệ chuẩn in 2 mặt trên 01 tờ A4 (đúng 2 trang PDF)** — trọn bộ công thức IM 1 pha, 5 kiểu mở máy, ma trận 8 động cơ & 6 phản biện | 2 trang A4 đã kiểm tra trực quan |
| [**CONG_THUC_TOM_TAT.md**](./CONG_THUC_TOM_TAT.md) | Bảng tra nhanh **34 công thức LaTeX/KaTeX nguyên bản gắn mã `[1]`–`[4]`** & quy luật ghi nhớ 8 động cơ hiển thị trực tiếp trên GitHub | Đồng bộ 100% V7 |
| [**BAO_CAO_DOI_CHIEU_GIAO_TRINH.md**](./BAO_CAO_DOI_CHIEU_GIAO_TRINH.md) | Ma trận đối chiếu nguồn gốc từng công thức (`34/34`) và hình ảnh nguyên bản (`21/21`) với 04 giáo trình gốc `[1]`–`[4]` (chứng nhận không tự vẽ, không bịa số liệu) | 100% đối chiếu hai chiều |
| [**simulations/**](./simulations/) | **3 kịch bản MATLAB / GNU Octave** (`sim1` Ferraris & chống tự chạy $s_m=3{,}5$; `sim2` Mạch thay thế Hình 21-4 & giảm áp CT 19-10; `sim3` Điều kiện từ trường quay tròn $x_C<0$) | Tự kiểm chứng sai số $< 10^{-12}$ |
| [**interactive_lab/index.html**](./interactive_lab/index.html) | **Phòng thí nghiệm tương tác HTML5 chạy 100% offline** (4 mô-đun: Hoạt hình sóng Ferraris & quỹ tích STĐ, Thanh trượt $r'_2$/$U_1$, Đối chiếu SVG 8 động cơ, Trắc nghiệm 20 câu) | Không phụ thuộc mạng/CDN |
| [**study_notes/**](./study_notes/) | **Kho ghi chú ôn thi Cao học EE7215** gồm 6 bài chuyên sâu bao phủ trọn vẹn 8 loại động cơ + **Ngân hàng 30 câu hỏi ôn tập & đáp án** chuẩn `[1]`–`[4]` | 6/6 bài đầy đủ công thức KaTeX |
| [**TIEN_DO_VA_BAN_GIAO_AI.md**](../TIEN_DO_VA_BAN_GIAO_AI.md) | **Hồ sơ tiến độ & bàn giao toàn bộ dự án (V1→V7)** kèm Prompt mẫu dùng ngay cho phiên ChatGPT / AI khác | Đồng bộ 100% V7 |

---

## 2. Kho Ghi chú Ôn thi Cao học EE7215 (`study_notes/`)

1. [Bài 01 — Động cơ Không đồng bộ Một pha (IM 1 pha)](./study_notes/01_Dong_co_IM_1_pha.md)
2. [Bài 02 — Động cơ Bước (Stepper), Từ trở (SRM / SynRM) và Từ trễ (Hysteresis)](./study_notes/02_Dong_co_Buoc_va_Tu_tre.md)
3. [Bài 03 — Động cơ Không chổi than (BLDC) và Đồng bộ NCVC (PMSM)](./study_notes/03_Dong_co_BLDC_va_PMSM.md)
4. [Bài 04 — Động cơ Servo (DC Servo & AC ServoMotor Chấp hành 2 pha)](./study_notes/04_Dong_co_Servo_va_Chap_hanh_2_pha.md)
5. [Bài 05 — Động cơ Giảm tốc (DD), Siêu âm, Tuyến tính (LSRM) & Đối chiếu 8 Động cơ](./study_notes/05_Dong_co_DD_Sieu_am_va_Tuyen_tinh.md)
6. [Bài 06 — Ngân hàng 30 Câu hỏi Ôn tập & Phản biện Cao học EE7215](./study_notes/06_Ngan_hang_cau_hoi_on_tap_EE7215.md)

---

## 3. Cấu trúc nội dung Tiểu luận Thạc sĩ V7 (52 trang A4 — Mẫu học phần HaUI 14 pt)

- **Trang bìa (`1`, không đánh số) & Danh mục (`2–6`)**: 01 trang bìa khung đôi kèm Logo HaUI chính thức và mã học viên (`2026700059`, `2026700235`), Mục lục (`tr. 2–4`), Danh mục hình ảnh (`tr. 5`, `21 hình nguyên bản giáo trình`), Danh mục bảng biểu (`tr. 6`, `8 bảng`).
- **Mở đầu (`7–8`)**: Tính cấp thiết, mục tiêu – nhiệm vụ, đối tượng – phạm vi, phương pháp nghiên cứu và bố cục tiểu luận.
- **Chương 1 (`9–17`) — Tổng quan và cấu tạo động cơ IM 1 pha**: Đặc điểm năng lượng (`70%` lý thuyết / `40–50%` thực tế so với 3 pha), lõi thép KTĐ dày `0,5 mm`, hệ dây quấn 2 pha $W_A$ (`2/3` rãnh) – $W_B$ (`1/3` rãnh) lệch $90^\circ$ điện, sơ đồ trải đồng tâm 24 rãnh, rôto lồng sóc vát nghiêng, khe hở $\delta = 0{,}2 \div 1{,}0\text{ mm}$, phụ trợ mở máy (CTLT ngắt ở `75 ÷ 80%` $n_1$) và Stato cực lồi vòng đồng ngắn mạch $F$ (`Hình 1.1`–`Hình 1.6`).
- **Chương 2 (`18–26`) — Nguyên lý hoạt động và lý thuyết từ trường quay**: Tốc độ đồng bộ, thuyết hai từ trường quay Ferraris (CT 11-4a), điều kiện quay tròn hai pha, hệ phương trình chọn tụ điện chứng minh $x_C < 0$, đồ thị vectơ tụ điện & vòng ngắn mạch và chu trình 4 giai đoạn (`Hình 2.1`–`Hình 2.5`, CT `(2.1) [1]`–`(2.10) [1]`).
- **Chương 3 (`27–34`) — Đánh giá đặc tính, phương pháp mở máy và điều chỉnh tốc độ**: Ưu/nhược điểm, so sánh 5 phương pháp mở máy (`CS`, `CSR`, pha điện trở, `PSC`, vòng ngắn mạch — `Hình 3.1` & `Hình 3.2`), đảo chiều quay, 3 phương pháp điều chỉnh tốc độ ($f_1, p, U_1$), ví dụ định lượng chuẩn giáo trình CT (19-10) (`15%` với tải $M_{\text{đm}}$) và `Hình 3.3` (Biến tần Hình 19-13, Đặc tính giảm áp Hình 19-14 & Bộ điều áp Thyristor Hình 19-15; CT `(3.1) [1]`–`(3.5) [1]`).
- **Chương 4 (`35–43`) — Mô hình toán học, mạch điện thay thế và quan hệ năng lượng**: Hệ phương trình CT (21-3)–(21-8), quy đổi rôto lồng sóc, `Hình 4.1` (Mạch thay thế Hình 21-4 `[1]`), `Hình 4.2` (Thành phần đối xứng & sơ đồ thay thế 2 pha `[2, tr. 19]`), biểu thức Klôx, tiêu chuẩn ổn định tĩnh $\mathrm{d}M/\mathrm{d}s > \mathrm{d}M_c/\mathrm{d}s$, sóng điều hòa bậc cao, ảnh hưởng $r'_2$ lên $M_{\max}$ (`Hình 4.3`), giản đồ năng lượng (`Hình 4.4`) và điều kiện chống tự quay $s_m = 3 \div 4$ của AC ServoMotor (`Hình 4.5`; CT `(4.1) [1]`–`(4.16) [3]`).
- **Chương 5 (`44–49`) — Ứng dụng thực tiễn và so sánh cấu tạo tám loại động cơ chính**: Phân nhóm tải, các sơ đồ vận hành ĐC 3 pha trên lưới 1 pha ($\le 1{,}7\text{ kW}$, `Hình 5.1`), tổng hợp hình ảnh cấu tạo nguyên bản từ giáo trình (`Hình 5.2`), bảng đối chiếu chi tiết 8 động cơ chính và 3 phương trình đặc trưng Stepper/DC Servo/BLDC (`(5.1) [4]`–`(5.3) [2], [4]`).
- **Kết luận, Kiến nghị & Tài liệu tham khảo (`50–52`)**: Kết luận (`tr. 50`), Kiến nghị (`tr. 51`) và Danh mục 04 tài liệu tham khảo chuẩn `[1]`–`[4]` (`tr. 52`).

---

## 4. Hình ảnh Nguyên bản Giáo trình Tiêu biểu trong V7 (`assets/`)

### Điều chỉnh tốc độ bằng biến tần & thay đổi điện áp Stato (Hình 3.3 — nguyên bản Hình 19-13..19-15 `[1, tr. 296–297]`)
![Điều chỉnh tốc độ bằng biến tần và giảm áp Stato](./assets/fig3_3_speed_control.png)

### Phân tích thành phần đối xứng & sơ đồ thay thế hai pha Pha A – Pha B mang tụ $C$ (Hình 4.2 — nguyên bản `[2, tr. 19]`)
![Mô hình thành phần đối xứng 2 pha](./assets/fig4_2_two_phase_sym.png)

### Mạch điện thay thế ĐC KĐB 1 pha (Hình 4.1 — nguyên bản Hình 21-4 `[1, tr. 322]`)
![Mạch điện thay thế ĐC KĐB 1 pha](./assets/fig4_1_equiv_circuit.png)

### Tổng hợp hình ảnh cấu tạo nguyên bản các họ động cơ điều khiển (Hình 5.2 — nguyên bản `[2]`, `[3]`, `[4]`)
![Tổng hợp cấu tạo các họ động cơ chính](./assets/fig5_2_compare_motors_orig.png)

---

## 5. Nguồn tài liệu đối chiếu học thuật

1. **[1]** Vũ Gia Hanh (Chủ biên), Trần Khánh Hà, Phan Tử Thụ và Nguyễn Văn Sáu, *Máy điện — Tập 1* (In lần thứ 6, có sửa chữa và bổ sung). Hà Nội: Nhà xuất bản Khoa học và Kỹ thuật, 2006.
2. **[2]** Trần Vĩnh Thái, *Bài giảng Máy điện trong điều khiển tự động*. Bộ môn Thiết bị điện – Điện tử, Trường Đại học Bách khoa Hà Nội, 2008.
3. **[3]** Nguyễn Trọng Thắng, *Giáo trình Máy điện đặc biệt*. Bộ môn Cơ sở Kỹ thuật điện, Khoa Điện, Trường Đại học Sư phạm Kỹ thuật Thành phố Hồ Chí Minh, 2006.
4. **[4]** Trường Đại học Bách khoa Hà Nội, *Giáo trình EE4205 — Máy điện trong thiết bị tự động và điều khiển* (Tài liệu học phần lưu hành nội bộ). Hà Nội.

---

## 6. Mã nguồn tái lập tài liệu (`scripts/`)

Thư mục [`scripts/`](./scripts/) chứa toàn bộ mã nguồn C# (.NET Framework — không cần cài thêm thư viện ngoài) cùng kịch bản 1-click [`build_and_validate.ps1`](./scripts/build_and_validate.ps1) và [`build_thesis_v7.ps1`](./scripts/build_thesis_v7.ps1) dùng để:
- Nhúng Logo HaUI chính thức (`haui_logo.png`) và **21 hình ảnh trích cắt nguyên bản** độ phân giải cao từ 04 tài liệu gốc `[1]`–`[4]` trong thư mục [`assets/`](./assets/).
- Sinh tệp Word `.docx` chuẩn mẫu học phần HaUI `14 pt` kèm 34 công thức OMML gắn mã trích dẫn `[1]`–`[4]` và trường `PAGEREF` (`DocxOoxmlEngine.cs`, `ThesisContentPart1.cs`, `ThesisContentPart2.cs`).
- Xuất bản in PDF vector hợp nhất 52 trang (`@page :first` không đánh số bìa, thân bài đánh số `2–52` căn giữa đầu trang), kiểm định OpenXML đạt `0 ERRORS, 0 WARNINGS` (`ValidateDocx.cs`) và kiểm định toàn vẹn liên kết – bản quyền – SHA-256 kho lưu trữ ([`verify_repo_integrity.ps1`](./scripts/verify_repo_integrity.ps1)).
