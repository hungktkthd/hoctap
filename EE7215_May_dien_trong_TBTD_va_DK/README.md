# EE7215 — Nghiên cứu chi tiết Động cơ không đồng bộ một pha (IM 1 pha)

> **Học phần:** Máy điện trong thiết bị tự động và điều khiển (`EE7215` — 03 tín chỉ)  
> **Chương trình:** Đào tạo trình độ Thạc sĩ — Ngành Kỹ thuật điện (`8520201`) — Trường Đại học Công nghiệp Hà Nội (HaUI)  
> **Nhóm thực hiện:** Nhóm 5 — Nghiêm Đức Bình, Nguyễn Phi Hùng  
> **Giảng viên hướng dẫn:** TS. Phí Hoàng Nhã  

---

## 1. Tài liệu bàn giao chính thức

| Tài liệu | Mô tả chi tiết | Trạng thái kiểm định |
|---|---|---|
| [**Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx**](./Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx) | Tiểu luận Thạc sĩ bản Word gốc chuẩn HaUI (**60 trang A4**, 2 bìa khung đôi, Tóm tắt song ngữ Việt–Anh, **21 hình vẽ vector**, **8 bảng biểu**, **32 công thức OMML native**, Mục lục/Danh mục có trường `PAGEREF` sống, Phụ lục giải đáp ôn tập & phản biện) | `0 ERRORS, 0 WARNINGS` (`ValidateDocx.cs`) |
| [**Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf**](./Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf) | Bản PDF vector chuẩn in A4 đồng bộ chính xác số trang không đánh số (bìa), La Mã (`i–x`) và Ả Rập (`1–48`) khớp 100% Mục lục | 60 trang A4 đã kiểm tra trực quan |
| [**Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx**](./Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx) | Bài thuyết trình **32 slide** đồng bộ 100% ký hiệu *Times New Roman*, đã chuẩn hóa chiều mũi tên mạch thay thế Hình 21-4 (Slide 27) và bảng so sánh giải phẫu mã hóa màu 8 động cơ (Slide 31) | Đã đối chiếu giáo trình & xuất ảnh kiểm tra |
| [**CONG_THUC_TOM_TAT.md**](./CONG_THUC_TOM_TAT.md) | Bảng tóm tắt **32 công thức LaTeX/KaTeX** & sơ đồ ghi nhớ nhanh 8 động cơ hiển thị trực tiếp trên web/di động GitHub phục vụ ôn tập bảo vệ `EE7215` | Đồng bộ 100% với tiểu luận và 04 giáo trình gốc |

---

## 2. Cấu trúc nội dung tiểu luận (60 trang A4)

- **Phần đầu (`i–x`)**: Bìa chính & Phụ bìa HaUI, Lời cam đoan, Lời cảm ơn, Tóm tắt tiểu luận & Abstract song ngữ, Mục lục, Danh mục ký hiệu & chữ viết tắt, Danh mục bảng biểu, Danh mục hình vẽ.
- **Mở đầu (`1–2`)**: Tính cấp thiết, mục tiêu – nhiệm vụ, đối tượng – phạm vi, phương pháp nghiên cứu và bố cục.
- **Chương 1 (`3–12`) — Tổng quan và cấu tạo động cơ IM 1 pha**: Đặc điểm năng lượng (công suất vài W đến vài trăm W; 70% lý thuyết / 40–50% thực tế so với 3 pha), lõi thép KTĐ dày `0,5 mm`, hệ dây quấn 2 pha $W_A$ (`2/3` rãnh) – $W_B$ (`1/3` rãnh) lệch $90^\circ$ điện, sơ đồ trải đồng tâm 24 rãnh, rôto lồng sóc vát nghiêng, khe hở $\delta = 0{,}2 \div 1{,}0\text{ mm}$, bộ phận phụ trợ mở máy (CTLT ngắt ở `75 ÷ 80%` $n_1$) và Stato cực lồi vòng đồng ngắn mạch $F$ ôm `1/3` cực từ.
- **Chương 2 (`13–21`) — Nguyên lý hoạt động và lý thuyết từ trường quay**: Tốc độ đồng bộ, bảng tốc độ/tần số lưới `50 Hz`, thuyết hai từ trường quay Ferraris (CT 11-4a), điều kiện quay tròn hai pha, hệ phương trình chọn phần tử dịch pha chứng minh dung kháng tối ưu ($x_C < 0$), đồ thị vectơ tụ điện & vòng ngắn mạch và chu trình 4 giai đoạn.
- **Chương 3 (`22–28`) — Đánh giá đặc tính, phương pháp mở máy và điều chỉnh tốc độ**: Ưu/nhược điểm, so sánh 5 phương pháp mở máy (`CS`, `CSR`, pha điện trở, `PSC`, vòng ngắn mạch), nguyên tắc đảo chiều và 3 phương pháp điều chỉnh tốc độ ($f_1, p, U_1$).
- **Chương 4 (`29–37`) — Mô hình toán học, mạch điện thay thế và quan hệ năng lượng**: Đầy đủ hệ phương trình CT (21-3)–(21-8), hệ số quy đổi rôto lồng sóc, mở rộng thành phần đối xứng hai pha, biểu thức Klôx, ảnh hưởng điện trở rôto $r'_2$ lên $M_{\max}$ (Hình 21-3), giản đồ dòng năng lượng hai nhánh thuận – ngược và điều kiện chống tự quay ($s_m = 3 \div 4$) của động cơ chấp hành KĐB 2 pha (AC ServoMotor).
- **Chương 5 (`38–42`) — Ứng dụng thực tiễn và so sánh cấu tạo tám loại động cơ chính**: Phân nhóm tải, 4 sơ đồ chuyển đổi ĐC 3 pha sang lưới 1 pha ($\le 1{,}7\text{ kW}$, Hình 21-9), sơ đồ giải phẫu mã hóa màu và bảng đối chiếu chi tiết 8 động cơ chính (Bước, Servo, BLDC, PMSM, IM 1 pha, Giảm tốc DD, Siêu âm, Tuyến tính).
- **Kết luận, Tài liệu tham khảo & Phụ lục (`43–48`)**: Tổng kết kết quả, 3 kiến nghị kỹ thuật/nghiên cứu, 4 tài liệu tham khảo chuẩn IEEE và Phụ lục giải đáp đầy đủ 4 câu hỏi ôn tập Chương 21 + 6 câu hỏi phản biện bảo vệ học phần `EE7215`.

---

## 3. Minh họa trực quan tiêu biểu (chuẩn giáo trình)

### Mạch điện thay thế ĐC KĐB 1 pha (Hình 4.1 — đối chiếu Hình 21-4, `[1, tr. 322]`)
![Mạch điện thay thế ĐC KĐB 1 pha](./assets/fig4_1_equiv_circuit.png)

### Giản đồ dòng năng lượng hai nhánh thuận – ngược (Hình 4.3 — mở rộng Hình 16-7a, `[1, tr. 243]`)
![Giản đồ cân bằng công suất](./assets/fig4_3_energy_flow.png)

### So sánh cấu tạo giải phẫu 8 loại động cơ chính (Hình 5.2 & Slide 31)
![So sánh cấu tạo 8 động cơ chính](./assets/fig5_1_compare8_anatomy.png)

---

## 4. Nguồn tài liệu đối chiếu học thuật

1. **[1]** Vũ Gia Hanh (Chủ biên), Trần Khánh Hà, Phan Tử Thụ và Nguyễn Văn Sáu, *Máy điện — Tập 1* (In lần thứ 6, có sửa chữa và bổ sung). Hà Nội: Nhà xuất bản Khoa học và Kỹ thuật, 2006.
2. **[2]** Trần Vĩnh Thái, *Bài giảng Máy điện trong điều khiển tự động*. Bộ môn Thiết bị điện – Điện tử, Trường Đại học Bách khoa Hà Nội, 2008.
3. **[3]** Nguyễn Trọng Thắng, *Giáo trình Máy điện đặc biệt*. Bộ môn Cơ sở Kỹ thuật điện, Khoa Điện, Trường Đại học Sư phạm Kỹ thuật Thành phố Hồ Chí Minh, 2006.
4. **[4]** Trường Đại học Bách khoa Hà Nội, *Giáo trình EE4205 — Máy điện trong thiết bị tự động và điều khiển* (Tài liệu học phần lưu hành nội bộ). Hà Nội.

---

## 5. Mã nguồn tái lập tài liệu (`scripts/`)

Thư mục [`scripts/`](./scripts/) chứa toàn bộ mã nguồn C# (.NET Framework — không cần cài thêm thư viện ngoài) dùng để:
- Vẽ hệ thống 21 sơ đồ kỹ thuật chuẩn phông *Times New Roman* (`MathDraw.cs`, `GenDocxFigs.cs`, `GenExtraFigs.cs`).
- Sinh tệp Word `.docx` chuẩn OpenXML kèm công thức OMML và trường `PAGEREF` (`DocxOoxmlEngine.cs`, `ThesisContentPart1.cs`, `ThesisContentPart2.cs`).
- Ghép PDF vector giữ nguyên đánh số trang HaUI (`SimplePdfMerger.cs`) và kiểm định tự động (`ValidateDocx.cs`).
