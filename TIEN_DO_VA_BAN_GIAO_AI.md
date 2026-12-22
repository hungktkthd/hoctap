# TIẾN ĐỘ DỰ ÁN & HỒ SƠ BÀN GIAO CHO AI / CHATGPT KHÁC (EE7215 — HaUI)

> **Cập nhật lần cuối:** `22/12/2026`  
> **Kho GitHub công khai:** https://github.com/hungktkthd/hoctap (nhánh `main`)  
> **Cổng học liệu GitHub Pages:** https://hungktkthd.github.io/hoctap/  
> **Raw URL tệp này (gửi thẳng cho ChatGPT đọc):** https://raw.githubusercontent.com/hungktkthd/hoctap/main/TIEN_DO_VA_BAN_GIAO_AI.md  
> **Trạng thái hiện tại:** **HOÀN THÀNH 100% PHIÊN BẢN V12 — ĐÚNG 52 TRANG (100% THUẦN ĐỘNG CƠ IM 1 PHA, BÌA → MỞ ĐẦU → MỤC LỤC → DMHA → DMBB, GỘP ỨNG DỤNG VÀO CHƯƠNG 4.4, CHƯƠNG 5 KẾT LUẬN & KIẾN NGHỊ, 35 HÌNH ZERO-CLIP & LÀM NÉT 4K, 30 CÔNG THỨC OMML, 7 BẢNG)** (`0 ERRORS, 0 WARNINGS` trên `ValidateDocx.cs` & `0 ERRORS` trên `verify_repo_integrity.ps1`).

---

## 1. PROMPT COPY-PASTE NHANH ĐỂ TIẾP TỤC TRÊN CHATGPT KHÁC

Bạn có thể copy nguyên đoạn khung bên dưới dán vào bất kỳ phiên ChatGPT / AI nào khác (hoặc tải tệp này lên kèm theo):

```text
Tôi đang hoàn thiện tiểu luận học phần Thạc sĩ ngành Kỹ thuật điện (mã ngành 8520201) — Trường Đại học Công nghiệp Hà Nội (HaUI), học phần EE7215 (Máy điện trong thiết bị tự động và điều khiển), GVHD: TS. Phí Hoàng Nhã, Nhóm 5: Nghiêm Đức Bình (2026700059) & Nguyễn Phi Hùng (2026700235).
Chủ đề: "Nghiên cứu chi tiết Động cơ không đồng bộ một pha (IM 1 pha)" — tập trung 100% vào động cơ chính và mở rộng trực tiếp sang động cơ chấp hành KĐB 2 pha, KHÔNG so sánh 8 loại động cơ, KHÔNG dùng bố cục PPT.

Toàn bộ mã nguồn, tiểu luận V9 (Word + PDF 63 trang chuẩn mẫu học phần HaUI 14 pt, đã kiểm toán pháp y 100% đối chiếu từng trang 04 giáo trình gốc), Logo HaUI + 41 ảnh cắt đơn lẻ phóng to Ultra-HD (10,2–15,4 cm), tờ tóm tắt A4 2 mặt, mô phỏng MATLAB/Octave và phòng thí nghiệm HTML5 đã được đồng bộ tại:
- Repo GitHub: https://github.com/hungktkthd/hoctap
- Hồ sơ tiến độ đầy đủ: https://raw.githubusercontent.com/hungktkthd/hoctap/main/TIEN_DO_VA_BAN_GIAO_AI.md
- Bảng đối chiếu 41 hình phóng to & 35 công thức: https://raw.githubusercontent.com/hungktkthd/hoctap/main/EE7215_May_dien_trong_TBTD_va_DK/BAO_CAO_DOI_CHIEU_GIAO_TRINH.md
- Tóm tắt 35 công thức KaTeX: https://raw.githubusercontent.com/hungktkthd/hoctap/main/EE7215_May_dien_trong_TBTD_va_DK/CONG_THUC_TOM_TAT.md

YÊU CẦU CỨNG PHẢI TUÂN THỦ 100%:
1. Chỉ sử dụng 04 giáo trình gốc [1]–[4] (Vũ Gia Hanh 2006, Trần Vĩnh Thái 2008, Nguyễn Trọng Thắng 2006, EE4205 HUST). Tuyệt đối KHÔNG bịa số liệu, KHÔNG thêm ví dụ/công thức ngoài 04 tài liệu này.
2. Tập trung 100% vào Động cơ không đồng bộ một pha (IM 1 pha) và phần mở rộng trực tiếp sang ĐC chấp hành KĐB 2 pha (Chương 5); KHÔNG đưa nội dung so sánh 8 loại động cơ vào tiểu luận.
3. Mọi hình ảnh cắt từ giáo trình [1]–[4] phải tách đơn lẻ từng hình (KHÔNG ghép ngang nhiều hình nhỏ), cắt sát viền trắng ở độ phân giải 4K không mất ký hiệu/nhãn và nhúng khổ lớn (10,2–15,4 cm) trong Word; KHÔNG tự vẽ lại sơ đồ.
4. Mọi công thức (35/35 OMML Cambria Math 14 pt) đều phải đúng tuyệt đối từng dấu toán học (nhất là (2.7) [2]: +2 F_A F_B cos(θ∓β)) và gắn mã tài liệu tham khảo [1]–[4] ngay cạnh số phương trình khớp danh mục TÀI LIỆU THAM KHẢO cuối bài.
5. Tuân thủ mẫu tiểu luận học phần Thạc sĩ HaUI: 01 trang bìa khung đôi thinThickSmallGap kèm Logo HaUI (lề 2,0/2,0/3,0/2,0 cm, không đánh số); thân bài lề 2,5/2,0/3,5/2,0 cm, Times New Roman 14 pt, giãn dòng 1,4 lines, bảng nền trắng viền đen 0,5 pt, đánh số trang 2–63 căn giữa đầu trang, viết văn phong tiểu luận liền mạch không phụ thuộc PPT.

Hãy đọc kỹ trạng thái hiện tại ở tài liệu bàn giao trên và hỗ trợ tôi yêu cầu tiếp theo: [...]
```

---

## 2. THÔNG TIN HỌC PHẦN & 04 TÀI LIỆU THAM KHẢO CHÍNH THỨC `[1]`–`[4]`

- **Trường:** Trường Đại học Công nghiệp Hà Nội (HaUI) — Khoa Điện (Trường Điện – Điện tử)
- **Chương trình:** Đào tạo trình độ Thạc sĩ — Ngành Kỹ thuật điện (Mã ngành `8520201`)
- **Học phần:** Máy điện trong thiết bị tự động và điều khiển (`EE7215` — 03 tín chỉ)
- **Giảng viên hướng dẫn:** **TS. Phí Hoàng Nhã**
- **Nhóm thực hiện:** **Nhóm 5** — **Nghiêm Đức Bình** (`2026700059`), **Nguyễn Phi Hùng** (`2026700235`)

### Danh mục 04 Tài liệu Gốc (đã kiểm chứng trực quan từng trang, không đưa file PDF gốc có bản quyền lên repo công khai)

| Mã | Trích dẫn chuẩn trong Tiểu luận | Tệp gốc trên máy cá nhân (`C:\Users\MCC\OneDrive\Máy tính\ppt\`) |
| :---: | :--- | :--- |
| **`[1]`** | Vũ Gia Hanh (Chủ biên), Trần Khánh Hà, Phan Tử Thụ và Nguyễn Văn Sáu, *Máy điện — Tập 1* (In lần thứ 6, có sửa chữa và bổ sung). Hà Nội: NXB Khoa học và Kỹ thuật, 2006. | `May-dien-T1.pdf` |
| **`[2]`** | Trần Vĩnh Thái, *Bài giảng Máy điện trong điều khiển tự động*. Bộ môn Thiết bị điện – Điện tử, Trường Đại học Bách khoa Hà Nội, 2008. | `[studocu.com] - Tổng hợp kiến thức về máy điện trong điều khiển tự động - DKTD.pdf` |
| **`[3]`** | Nguyễn Trọng Thắng, *Giáo trình Máy điện đặc biệt*. Bộ môn Cơ sở Kỹ thuật điện, Khoa Điện, Trường ĐH Sư phạm Kỹ thuật TP. HCM, 2006. | `may-dien_nguyen-trong-thang_giao-trinh-may-dien-dac-biet.pdf` |
| **`[4]`** | Trường Đại học Bách khoa Hà Nội, *Giáo trình EE4205 — Máy điện trong thiết bị tự động và điều khiển* (Tài liệu học phần lưu hành nội bộ). Hà Nội. | `[studocu.com] - Giao trình EE4205 - Máy Điện Trong Thiết Bị Tự Động và Điều Khiển.pdf` |

---

## 3. CÁC QUY TẮC CỨNG CỦA NGƯỜI DÙNG (USER DIRECTIVES)

1. **Tuyệt đối trung thực 100% nguyên bản từ 04 tài liệu gốc `[1]`–`[4]` (Zero-Fabrication):** Mọi phương trình, thông số, định mức, ví dụ thiết bị, hình ảnh và bảng biểu đều phải trích trực tiếp từ `[1]`–`[4]`; tuyệt đối không bịa số liệu hay đưa nội dung ngoài tài liệu.
2. **Chuyên sâu 100% Động cơ chính (IM 1 pha) & mở rộng trực tiếp ĐC chấp hành KĐB 2 pha, bỏ so sánh 8 động cơ:** Chương 1–4 trình bày chuyên sâu Động cơ IM 1 pha; Chương 5 trình bày ứng dụng thực tiễn IM 1 pha, chuyển đổi ĐC 3 pha sang 1 pha (`≤ 1,7 kW`) và mở rộng sang ĐC chấp hành KĐB 2 pha (`[3, tr. 49–50]`, `[4, tr. 51–56]`).
3. **Hình ảnh cắt nguyên bản Ultra-HD tách đơn lẻ phóng to hết khổ (`10,2 – 15,4 cm`), không khuyết nhãn, làm nét bảo toàn nội dung gốc:** Toàn bộ **41/41 hình vẽ** (`Hình 1.1` → `Hình 5.7`) được kiểm tra trên khung ngữ cảnh mở rộng `+6,5%` của trang sách gốc, xử lý làm nét 4 chế độ (`mono_scan` khử watermark xanh cyan `[3]` + khử bụi scan 1–2 px, `pale_line_slide` làm đậm nét xám mờ `[2]`, `color_diagram`/`thin_color_diagram` tăng tương phản giữ nguyên màu gốc, `photo` làm rõ ảnh chụp) mà không vẽ lại hay thay đổi bất kỳ ký hiệu gốc nào ([`scripts/CropOriginalFigsV10.ps1`](./EE7215_May_dien_trong_TBTD_va_DK/scripts/CropOriginalFigsV10.ps1)).
4. **Chuẩn mẫu Tiểu luận học phần Thạc sĩ HaUI (`14 pt`, không dùng PPT):** 02 section Word đúng theo 02 tệp tiểu luận mẫu HaUI (Trang bìa `1` khung đôi `thinThickSmallGap` có Logo HaUI chính thức, lề `2,0/2,0/3,0/2,0 cm`, không đánh số; Thân bài đánh số liên tục `2–63` căn giữa đầu trang, lề `2,5/2,0/3,5/2,0 cm`), phông *Times New Roman* **`14 pt`**, giãn dòng `1,4 lines`, bảng nền trắng viền đen `0,5 pt`.
5. **Công thức nguyên bản + gắn mã tài liệu tham khảo:** Toàn bộ **35/35 công thức OMML `14 pt`** (`(2.1) [1]` → `(5.5) [3], [4]`) gắn mã `[1]`–`[4]` ngay cạnh số phương trình khớp danh mục `TÀI LIỆU THAM KHẢO` cuối bài.
6. **An toàn bản quyền kho GitHub công khai:** Tuyệt đối **không** commit 4 tệp PDF sách giáo trình gốc hay các tệp `.docx` bài mẫu của nhóm khác lên repo công khai `hungktkthd/hoctap`.

---

## 4. LỊCH SỬ TIẾN ĐỘ ĐÃ HOÀN THÀNH (V1 → V9)

| Giai đoạn | Nội dung hoàn thành | Trạng thái |
| :--- | :--- | :---: |
| **Giai đoạn 1–3 (V1–V5 & Học liệu số)** | Xây dựng engine OpenXML C# thuần, chuẩn hóa Slide 32 trang, 3 kịch bản MATLAB/Octave, Phòng thí nghiệm HTML5 offline, Kho 6 bài ôn thi Cao học, Tờ tóm tắt A4 2 mặt và Cổng GitHub Pages. | ✅ **XONG** |
| **Giai đoạn 4–5 (V6–V7 — Hình gốc & mẫu HaUI `14 pt`)** | Chuyển sang ảnh cắt nguyên bản gắn mã `[1]`–`[4]`, tái thiết kế chuẩn 2-section mẫu tiểu luận HaUI `14 pt` (01 bìa Logo HaUI + thân bài không phụ thuộc PPT), mã học viên `2026700059` & `2026700235`. | ✅ **XONG** |
| **Giai đoạn 6 (V8 — Bỏ so sánh 8 ĐC, tách đơn lẻ phóng to 4K)** | Loại bỏ hoàn toàn phần so sánh 8 động cơ, tách đơn lẻ toàn bộ ảnh ghép thành hình khổ lớn `10,2–15,4 cm`. | ✅ **XONG** |
| **Giai đoạn 7 (V9 — Kiểm toán Pháp y 100% Công thức, Hình ảnh & Lời văn)** | Đọc đối chiếu trực tiếp >65 trang gốc `[1]`–`[4]`: sửa lỗi ngược dấu `(2.7) [2]`, sửa `Φ_c − Φ'_c` (`2.4.1`), sửa trang `CT (16-35)` (`tr. 247`), khớp `(4.15)` với `CT (16-25)–(16-26)`, bổ sung `CT (19-8)–(19-9)`, thanh lọc 100% nội dung ngoài giáo trình và tái cấu trúc Chương 5.2 nguyên bản từ `[3, tr. 49–50]` & `[4, tr. 51–56]` (bổ sung `(5.1)`–`(5.5)` và 5 hình mới). | ✅ **XONG** |
| **Giai đoạn 8 (V10 — Rà soát Khung Mở Rộng Zero-Clip & Làm Nét 4 Chế Độ)** | Dựng 5 bảng đối chiếu khung mở rộng `+6,5%` cho cả 41 hình trên trang sách gốc, khắc phục 13 hình cắt thiếu chi tiết và áp dụng làm nét 4 chế độ giữ nguyên 100% nội dung gốc. | ✅ **XONG** |
| **Giai đoạn 9 (V11 — Tinh gọn Mở đầu, Chuẩn hóa trích dẫn `[1]`–`[4]`, Chương riêng Kết luận)** | Rút gọn `MỞ ĐẦU` 1 trang không dùng tiêu đề phụ `Lý do chọn đề tài`, bỏ toàn bộ số trang `tr. ...` chỉ giữ `[1]`–`[4]`, tách Kết luận và Kiến nghị thành chương riêng. | ✅ **XONG** |
| **Giai đoạn 10 (V12 — Đổi thứ tự Mở đầu, Thuần 100% IM 1 pha, Đúng 52 trang)** | Thực hiện trọn vẹn 3 yêu cầu tinh gọn: **(1)** Đổi thứ tự phần đầu thành **Trang bìa (1) → Mở đầu (2) → Mục lục (3–4) → Danh mục hình ảnh (5) → Danh mục bảng biểu (6)**; **(2)** Bỏ hoàn toàn phần mở rộng ĐC chấp hành KĐB 2 pha ở Chương 5, gộp toàn bộ mục **Ứng dụng thực tiễn & chuyển đổi ĐC 3 pha sang 1 pha** vào **Mục 4.4 của Chương 4** (`Bảng 4.2`, `Hình 4.6`) và đánh lại **`CHƯƠNG 5. KẾT LUẬN VÀ KIẾN NGHỊ`** (`5.1. Kết luận`, `5.2. Kiến nghị` dạng 4 gạch đầu dòng gọn đẹp); **(3)** Rút gọn tự nhiên về **đúng 52 trang** (`35 hình gốc Zero-Clip & làm nét 4K`, `30 công thức OMML`, `7 bảng`, `diffs=0` trên `100/100` mốc, **`0 ERRORS, 0 WARNINGS`**). | ✅ **XONG (`0 ERRORS`)** |

---

## 5. BẢN ĐỒ TOÀN BỘ TỆP TRONG KHO `hungktkthd/hoctap`

### A. Tệp cấp gốc kho (`hoctap/`)
- [`README.md`](./README.md) — Trang giới thiệu tổng quan kho học tập Cao học HaUI.
- [`index.html`](./index.html) — Cổng học liệu GitHub Pages trực tuyến ([https://hungktkthd.github.io/hoctap/](https://hungktkthd.github.io/hoctap/)).
- [`TIEN_DO_VA_BAN_GIAO_AI.md`](./TIEN_DO_VA_BAN_GIAO_AI.md) — Hồ sơ tiến độ & bàn giao cho AI/ChatGPT khác (tệp này).

### B. Tài liệu chính học phần (`EE7215_May_dien_trong_TBTD_va_DK/`)
- [`Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx`](./EE7215_May_dien_trong_TBTD_va_DK/Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx) — **Tiểu luận Word V12 mẫu HaUI `14 pt`** (`13,927.4 KB`, **đúng 52 trang**, 100% thuần Động cơ IM 1 pha, thứ tự **Bìa → Mở đầu → Mục lục → DMHA → DMBB**, 5 chương gồm `4.4` Ứng dụng & `CHƯƠNG 5. KẾT LUẬN VÀ KIẾN NGHỊ`, 35 hình đơn lẻ cắt chuẩn Zero-Clip & làm nét 4K, 30 công thức OMML gắn `[1]`–`[4]`, 7 bảng, `0 ERRORS, 0 WARNINGS`).
- [`Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf`](./EE7215_May_dien_trong_TBTD_va_DK/Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf) — **Bản PDF vector V12 chuẩn in A4** (`16,061.7 KB`, **52 trang**: Bìa `1` không đánh số + Thân bài `2–52` căn giữa đầu trang, khớp `100/100` mốc Mục lục/Danh mục).
- [`Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx`](./EE7215_May_dien_trong_TBTD_va_DK/Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx) & [`.pdf`](./EE7215_May_dien_trong_TBTD_va_DK/Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf) — Bài thuyết trình 32 slide độc lập.
- [`To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf`](./EE7215_May_dien_trong_TBTD_va_DK/To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf) — **Tờ tóm tắt ôn thi in 2 mặt trên 1 tờ A4** (2 trang, đồng bộ V9).
- [`BAO_CAO_DOI_CHIEU_GIAO_TRINH.md`](./EE7215_May_dien_trong_TBTD_va_DK/BAO_CAO_DOI_CHIEU_GIAO_TRINH.md) — Ma trận đối chiếu chi tiết 41 hình phóng to & 35 công thức V9 tới từng trang `[1]`–`[4]`.
- [`CONG_THUC_TOM_TAT.md`](./EE7215_May_dien_trong_TBTD_va_DK/CONG_THUC_TOM_TAT.md) — Tổng hợp 35 công thức KaTeX chuẩn xác 100% hiển thị trực tiếp trên GitHub.
- [`README.md`](./EE7215_May_dien_trong_TBTD_va_DK/README.md) — Trang mục lục chi tiết học phần EE7215.

### C. Thư mục thành phần (`EE7215_May_dien_trong_TBTD_va_DK/`)
- [`assets/`](./EE7215_May_dien_trong_TBTD_va_DK/assets/) — Đúng **42 tệp PNG**: `haui_logo.png` (Logo HaUI bìa) + **41 hình đơn lẻ phóng to Ultra-HD** (`fig1_01_overview_dktd.png` → `fig5_07_ac_servo_curve.png`), **0 ảnh ghép nhỏ, 0 ảnh tự vẽ, 0 lỗi cắt khuyết nhãn**.
- [`scripts/`](./EE7215_May_dien_trong_TBTD_va_DK/scripts/) — Trọn bộ mã nguồn tái lập 1-click trên Windows PowerShell 5.1 (.NET Framework C#):
  - `DocxOoxmlEngine.cs`, `ThesisContentPart1.cs`, `ThesisContentPart2.cs` (sinh `.docx` & `.html` V9)
  - `ValidateDocx.cs` (kiểm định 2-section HaUI `14 pt`, 42 ảnh tất cả `10,0–15,5 cm`, `35/35` công thức OMML gắn `[1]`–`[4]`, `0` tham chiếu PPT/GitHub/8 động cơ)
  - `build_and_validate.ps1` (1-click dựng lại `.docx` V12 và kiểm định `0 ERRORS, 0 WARNINGS`)
  - `build_thesis_v12.ps1` (quy trình 2 vòng hội tụ `diffs=0` + xuất PDF vector 52 trang)
  - `CropOriginalFigsV10.ps1` (render 4K 27 trang sách gốc `[1]`–`[4]` + cắt chuẩn Zero-Clip & làm nét 4 chế độ 41 hình đơn lẻ Ultra-HD)
  - `cheatsheet_ee7215.html` & `verify_repo_integrity.ps1`
- [`simulations/`](./EE7215_May_dien_trong_TBTD_va_DK/simulations/), [`interactive_lab/index.html`](./EE7215_May_dien_trong_TBTD_va_DK/interactive_lab/index.html) & [`study_notes/`](./EE7215_May_dien_trong_TBTD_va_DK/study_notes/) — Học liệu số bổ trợ ôn thi.

---

## 6. ĐỐI CHIẾU SHA-256 BÀN GIAO (DESKTOP ↔ GITHUB — V12)

Cả 5 tệp nhị phân bàn giao tại `C:\Users\MCC\OneDrive\Máy tính\ppt\` khớp byte-by-byte (`100% SHA-256`) với kho GitHub `hungktkthd/hoctap`:

| Tệp trên Desktop (`OneDrive\Máy tính\ppt\`) | Tệp tương ứng trên GitHub (`EE7215_...`) | Kích thước | SHA-256 (12 ký tự đầu) |
| :--- | :--- | :---: | :---: |
| `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx` | `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx` | `13,927.4 KB` | `A12A155198A4` |
| `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf` | `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf` | `16,061.7 KB` | `9383CF07615D` |
| `nhóm 5_da_sua33.pptx` | `Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx` | `3,822.3 KB` | `7386367BDCBA` |
| `Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf` | `Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf` | `2,867.9 KB` | `B303B6FD450A` |
| `To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf` | `To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf` | `395.4 KB` | `27C6093CF7F6` |

---

## 7. CÁCH TÁI LẬP & KIỂM ĐỊNH 1-CLICK (WINDOWS POWERSHELL 5.1)

```powershell
# 1. Dựng lại tệp Word .docx V12 (52 trang, 100% IM 1 pha, 35 hình Zero-Clip & làm nét, 30 CT OMML) + kiểm định OpenXML (0 ERRORS)
powershell -ExecutionPolicy Bypass -File .\EE7215_May_dien_trong_TBTD_va_DK\scripts\build_and_validate.ps1

# 2. Dựng trọn bộ V12 DOCX + PDF vector 52 trang (tự động đo trang 2 vòng hội tụ diffs=0)
powershell -ExecutionPolicy Bypass -File .\EE7215_May_dien_trong_TBTD_va_DK\scripts\build_thesis_v12.ps1

# 3. Kiểm định toàn vẹn kho (liên kết Markdown, vệ sinh bản quyền, khớp SHA-256 với Desktop)
powershell -ExecutionPolicy Bypass -File .\EE7215_May_dien_trong_TBTD_va_DK\scripts\verify_repo_integrity.ps1
```
