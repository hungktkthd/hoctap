# TIẾN ĐỘ DỰ ÁN & HỒ SƠ BÀN GIAO CHO AI / CHATGPT KHÁC (EE7215 — HaUI)

> **Cập nhật lần cuối:** `21/12/2026`  
> **Kho GitHub công khai:** https://github.com/hungktkthd/hoctap (nhánh `main`)  
> **Cổng học liệu GitHub Pages:** https://hungktkthd.github.io/hoctap/  
> **Raw URL tệp này (gửi thẳng cho ChatGPT đọc):** https://raw.githubusercontent.com/hungktkthd/hoctap/main/TIEN_DO_VA_BAN_GIAO_AI.md  
> **Trạng thái hiện tại:** **HOÀN THÀNH 100% PHIÊN BẢN V8 — CHUYÊN SÂU 100% ĐỘNG CƠ KĐB 1 PHA + 36 HÌNH GỐC PHÓNG TO ULTRA-HD (MẪU HaUI `14 pt`, 63 TRANG, KHÔNG DÙNG PPT)** (`0 ERRORS, 0 WARNINGS` trên `ValidateDocx.cs` & `0 ERRORS` trên `verify_repo_integrity.ps1`).

---

## 1. PROMPT COPY-PASTE NHANH ĐỂ TIẾP TỤC TRÊN CHATGPT KHÁC

Bạn có thể copy nguyên đoạn khung bên dưới dán vào bất kỳ phiên ChatGPT / AI nào khác (hoặc tải tệp này lên kèm theo):

```text
Tôi đang hoàn thiện tiểu luận học phần Thạc sĩ ngành Kỹ thuật điện (mã ngành 8520201) — Trường Đại học Công nghiệp Hà Nội (HaUI), học phần EE7215 (Máy điện trong thiết bị tự động và điều khiển), GVHD: TS. Phí Hoàng Nhã, Nhóm 5: Nghiêm Đức Bình (2026700059) & Nguyễn Phi Hùng (2026700235).
Chủ đề: "Nghiên cứu chi tiết Động cơ không đồng bộ một pha (IM 1 pha)" — tập trung 100% vào động cơ chính, KHÔNG so sánh 8 loại động cơ, KHÔNG dùng bố cục PPT.

Toàn bộ mã nguồn, tiểu luận V8 (Word + PDF 63 trang chuẩn mẫu học phần HaUI 14 pt), Logo HaUI + 36 ảnh cắt đơn lẻ phóng to Ultra-HD (10,2–15,4 cm), tờ tóm tắt A4 2 mặt, mô phỏng MATLAB/Octave và phòng thí nghiệm HTML5 đã được đồng bộ tại:
- Repo GitHub: https://github.com/hungktkthd/hoctap
- Hồ sơ tiến độ đầy đủ: https://raw.githubusercontent.com/hungktkthd/hoctap/main/TIEN_DO_VA_BAN_GIAO_AI.md
- Bảng đối chiếu 36 hình phóng to & 31 công thức: https://raw.githubusercontent.com/hungktkthd/hoctap/main/EE7215_May_dien_trong_TBTD_va_DK/BAO_CAO_DOI_CHIEU_GIAO_TRINH.md
- Tóm tắt 31 công thức KaTeX: https://raw.githubusercontent.com/hungktkthd/hoctap/main/EE7215_May_dien_trong_TBTD_va_DK/CONG_THUC_TOM_TAT.md

YÊU CẦU CỨNG PHẢI TUÂN THỦ 100%:
1. Chỉ sử dụng 04 giáo trình gốc [1]–[4] (Vũ Gia Hanh 2006, Trần Vĩnh Thái 2008, Nguyễn Trọng Thắng 2006, EE4205 HUST). Tuyệt đối KHÔNG bịa số liệu hay công thức ngoài tài liệu.
2. Tập trung 100% vào Động cơ không đồng bộ một pha (IM 1 pha) và phần mở rộng trực tiếp sang ĐC chấp hành KĐB 2 pha; KHÔNG đưa nội dung so sánh 8 loại động cơ vào tiểu luận.
3. Mọi hình ảnh cắt từ giáo trình [1]–[3] phải tách đơn lẻ từng hình (KHÔNG ghép ngang nhiều hình nhỏ), cắt sát viền trắng ở độ phân giải 4K và nhúng khổ lớn (10,2–15,4 cm) trong Word để nhìn thật rõ mọi chữ/ký hiệu bên trong; KHÔNG tự vẽ lại sơ đồ.
4. Mọi công thức (31/31 OMML Cambria Math 14 pt) đều phải gắn mã tài liệu tham khảo [1]–[3] ngay cạnh số phương trình khớp danh mục TÀI LIỆU THAM KHẢO cuối bài.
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

### Danh mục 04 Tài liệu Gốc (đã kiểm chứng chính xác từng trang, không đưa file PDF gốc có bản quyền lên repo công khai)

| Mã | Trích dẫn chuẩn trong Tiểu luận | Tệp gốc trên máy cá nhân (`C:\Users\MCC\OneDrive\Máy tính\ppt\`) |
| :---: | :--- | :--- |
| **`[1]`** | Vũ Gia Hanh (Chủ biên), Trần Khánh Hà, Phan Tử Thụ và Nguyễn Văn Sáu, *Máy điện — Tập 1* (In lần thứ 6, có sửa chữa và bổ sung). Hà Nội: NXB Khoa học và Kỹ thuật, 2006. | `May-dien-T1.pdf` |
| **`[2]`** | Trần Vĩnh Thái, *Bài giảng Máy điện trong điều khiển tự động*. Bộ môn Thiết bị điện – Điện tử, Trường Đại học Bách khoa Hà Nội, 2008. | `[studocu.com] - Tổng hợp kiến thức về máy điện trong điều khiển tự động - DKTD.pdf` |
| **`[3]`** | Nguyễn Trọng Thắng, *Giáo trình Máy điện đặc biệt*. Bộ môn Cơ sở Kỹ thuật điện, Khoa Điện, Trường ĐH Sư phạm Kỹ thuật TP. HCM, 2006. | `may-dien_nguyen-trong-thang_giao-trinh-may-dien-dac-biet.pdf` |
| **`[4]`** | Trường Đại học Bách khoa Hà Nội, *Giáo trình EE4205 — Máy điện trong thiết bị tự động và điều khiển* (Tài liệu học phần lưu hành nội bộ). Hà Nội. | `[studocu.com] - Giao trình EE4205 - Máy Điện Trong Thiết Bị Tự Động và Điều Khiển.pdf` |

---

## 3. CÁC QUY TẮC CỨNG CỦA NGƯỜI DÙNG (USER DIRECTIVES)

1. **Chuyên sâu 100% Động cơ chính (IM 1 pha), bỏ so sánh 8 động cơ:** Toàn bộ 5 chương, Mở đầu và Kết luận chỉ tập trung vào **Động cơ không đồng bộ một pha (IM 1 pha)** (cùng mở rộng trực tiếp sang ĐC chấp hành KĐB 2 pha ở Mục 4.3.2 và vận hành ĐC 3 pha trên lưới 1 pha ở Mục 5.2; bổ sung Mục 5.3 về vận hành an toàn, bảo vệ và chẩn đoán sự cố IM 1 pha).
2. **Hình ảnh cắt nguyên bản Ultra-HD tách đơn lẻ phóng to hết khổ (`10,2 – 15,4 cm`):** Toàn bộ **36/36 hình vẽ** (`Hình 1.1` → `Hình 5.1`) được render lại ở độ phân giải 4K (`3800–4000 px`), tách đơn lẻ từng hình (xóa bỏ hoàn toàn các ảnh ghép ngang 2–5 ô nhỏ), tự động cắt sát viền trắng, tăng tương phản nét vẽ đen trên nền trắng sạch (tuyệt đối không tự vẽ lại) và nhúng kích thước lớn trong Word để nhìn rõ mọi ký hiệu bên trong (kịch bản lưu tại [`scripts/CropOriginalFigsV8.ps1`](./EE7215_May_dien_trong_TBTD_va_DK/scripts/CropOriginalFigsV8.ps1)).
3. **Chuẩn mẫu Tiểu luận học phần Thạc sĩ HaUI (`14 pt`, không dùng PPT):** 02 section Word đúng theo 02 tệp tiểu luận mẫu HaUI (Trang bìa `1` khung đôi `thinThickSmallGap` có Logo HaUI chính thức, lề `2,0/2,0/3,0/2,0 cm`, không đánh số; Thân bài đánh số liên tục `2–63` căn giữa đầu trang, lề `2,5/2,0/3,5/2,0 cm`), phông *Times New Roman* **`14 pt`**, giãn dòng `1,4 lines`, bảng nền trắng viền đen `0,5 pt`, viết liền mạch không phụ thuộc PPT.
4. **Công thức nguyên bản + gắn mã tài liệu tham khảo:** Toàn bộ **31/31 công thức OMML `14 pt`** (`(2.1) [1]` → `(4.16) [3]`) gắn mã `[1]`–`[3]` ngay cạnh số phương trình khớp danh mục `TÀI LIỆU THAM KHẢO` cuối bài.
5. **An toàn bản quyền kho GitHub công khai:** Tuyệt đối **không** commit 4 tệp PDF sách giáo trình gốc hay các tệp `.docx` bài mẫu của nhóm khác lên repo công khai `hungktkthd/hoctap`.

---

## 4. LỊCH SỬ TIẾN ĐỘ ĐÃ HOÀN THÀNH (V1 → V8)

| Giai đoạn | Nội dung hoàn thành | Trạng thái |
| :--- | :--- | :---: |
| **Giai đoạn 1–3 (V1–V5 & Học liệu số)** | Xây dựng engine OpenXML C# thuần, chuẩn hóa Slide 32 trang, 3 kịch bản MATLAB/Octave, Phòng thí nghiệm HTML5 offline, Kho 6 bài ôn thi Cao học, Tờ tóm tắt A4 2 mặt và Cổng GitHub Pages. | ✅ **XONG** |
| **Giai đoạn 4 (V6 — Hình gốc & mã `[1]`–`[4]`)** | Thay thế toàn bộ hình vẽ sang ảnh cắt nguyên bản giáo trình `[1]`–`[4]`, gắn mã trích dẫn cho 100% phương trình OMML. | ✅ **XONG** |
| **Giai đoạn 5 (V7 — Chuẩn form 2 mẫu HaUI `14 pt`, không PPT)** | Chuyển sang cấu trúc 2-section mẫu HaUI (01 trang bìa Logo HaUI + thân bài `14 pt` đánh số `2–N`), bỏ cấu trúc slide & phần phụ lục thừa, cập nhật mã học viên `2026700059` & `2026700235`. | ✅ **XONG** |
| **Giai đoạn 6 (V8 — Bỏ so sánh 8 ĐC, phóng to 36 hình đơn lẻ Ultra-HD)** | Loại bỏ hoàn toàn phần so sánh 8 loại động cơ; viết lại Chương 5 chuyên sâu 100% IM 1 pha (ứng dụng tải, chuyển đổi ĐC 3 pha sang 1 pha `≤ 1,7 kW`, vận hành – bảo vệ & bảng chẩn đoán 6 sự cố điển hình); render 24 trang sách gốc ở độ phân giải 4K (`3800–4000 px`), tách lẻ toàn bộ ảnh ghép thành **36 hình đơn phóng to `10,2–15,4 cm`** cắt sát viền trắng và khắc phục 12 lỗi cắt sát mép cũ; kéo gọn `DANH MỤC HÌNH ẢNH` trọn trong 1 trang `5`; kiểm tra trực quan đủ **63 trang PDF** (`diffs=0` trên `107/107` mốc), kiểm định `ValidateDocx.cs` đạt **`0 ERRORS, 0 WARNINGS`** (bắt buộc mọi hình `10,0–15,5 cm` và 0 nội dung 8 động cơ). | ✅ **XONG (`0 ERRORS`)** |

---

## 5. BẢN ĐỒ TOÀN BỘ TỆP TRONG KHO `hungktkthd/hoctap`

### A. Tệp cấp gốc kho (`hoctap/`)
- [`README.md`](./README.md) — Trang giới thiệu tổng quan kho học tập Cao học HaUI.
- [`index.html`](./index.html) — Cổng học liệu GitHub Pages trực tuyến ([https://hungktkthd.github.io/hoctap/](https://hungktkthd.github.io/hoctap/)).
- [`TIEN_DO_VA_BAN_GIAO_AI.md`](./TIEN_DO_VA_BAN_GIAO_AI.md) — Hồ sơ tiến độ & bàn giao cho AI/ChatGPT khác (tệp này).

### B. Tài liệu chính học phần (`EE7215_May_dien_trong_TBTD_va_DK/`)
- [`Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx`](./EE7215_May_dien_trong_TBTD_va_DK/Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx) — **Tiểu luận Word V8 mẫu HaUI `14 pt`** (`9,176.3 KB`, 63 trang, chuyên sâu 100% IM 1 pha, 01 bìa Logo HaUI, 36 hình đơn lẻ phóng to Ultra-HD `10,2–15,4 cm`, 31 công thức OMML gắn `[1]`–`[3]`, 8 bảng, `0 ERRORS, 0 WARNINGS`).
- [`Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf`](./EE7215_May_dien_trong_TBTD_va_DK/Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf) — **Bản PDF vector V8 chuẩn in A4** (`10,587.8 KB`, 63 trang: Bìa `1` không đánh số + Thân bài `2–63` căn giữa đầu trang, khớp `107/107` mốc Mục lục/Danh mục).
- [`Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx`](./EE7215_May_dien_trong_TBTD_va_DK/Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx) & [`.pdf`](./EE7215_May_dien_trong_TBTD_va_DK/Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf) — Bài thuyết trình 32 slide độc lập.
- [`To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf`](./EE7215_May_dien_trong_TBTD_va_DK/To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf) — **Tờ tóm tắt ôn thi in 2 mặt trên 1 tờ A4** (2 trang, đồng bộ V8).
- [`BAO_CAO_DOI_CHIEU_GIAO_TRINH.md`](./EE7215_May_dien_trong_TBTD_va_DK/BAO_CAO_DOI_CHIEU_GIAO_TRINH.md) — Ma trận đối chiếu chi tiết 36 hình phóng to & 31 công thức V8 tới từng trang `[1]`–`[3]`.
- [`CONG_THUC_TOM_TAT.md`](./EE7215_May_dien_trong_TBTD_va_DK/CONG_THUC_TOM_TAT.md) — Tổng hợp 31 công thức KaTeX IM 1 pha hiển thị trực tiếp trên GitHub.
- [`README.md`](./EE7215_May_dien_trong_TBTD_va_DK/README.md) — Trang mục lục chi tiết học phần EE7215.

### C. Thư mục thành phần (`EE7215_May_dien_trong_TBTD_va_DK/`)
- [`assets/`](./EE7215_May_dien_trong_TBTD_va_DK/assets/) — Đúng **37 tệp PNG**: `haui_logo.png` (Logo HaUI bìa) + **36 hình đơn lẻ phóng to Ultra-HD** (`fig1_01_overview_dktd.png` → `fig5_01_3ph_to_1ph.png`), **0 ảnh ghép nhỏ, 0 ảnh tự vẽ**.
- [`scripts/`](./EE7215_May_dien_trong_TBTD_va_DK/scripts/) — Trọn bộ mã nguồn tái lập 1-click trên Windows PowerShell 5.1 (.NET Framework C#):
  - `DocxOoxmlEngine.cs`, `ThesisContentPart1.cs`, `ThesisContentPart2.cs` (sinh `.docx` & `.html` V8)
  - `ValidateDocx.cs` (kiểm định 2-section HaUI `14 pt`, 37 ảnh tất cả `10,0–15,5 cm`, `31/31` công thức OMML gắn `[1]`–`[3]`, `0` tham chiếu PPT/GitHub/8 động cơ)
  - `build_and_validate.ps1` (1-click dựng lại `.docx` V8 và kiểm định `0 ERRORS, 0 WARNINGS`)
  - `build_thesis_v8.ps1` (quy trình 2 vòng hội tụ `diffs=0` + xuất PDF vector 63 trang)
  - `CropOriginalFigsV8.ps1` (render 4K 24 trang sách gốc + cắt sát viền trắng 36 hình đơn lẻ Ultra-HD)
  - `cheatsheet_ee7215.html` & `verify_repo_integrity.ps1`
- [`simulations/`](./EE7215_May_dien_trong_TBTD_va_DK/simulations/), [`interactive_lab/index.html`](./EE7215_May_dien_trong_TBTD_va_DK/interactive_lab/index.html) & [`study_notes/`](./EE7215_May_dien_trong_TBTD_va_DK/study_notes/) — Học liệu số bổ trợ ôn thi.

---

## 6. ĐỐI CHIẾU SHA-256 BÀN GIAO (DESKTOP ↔ GITHUB — V8)

Cả 5 tệp nhị phân bàn giao tại `C:\Users\MCC\OneDrive\Máy tính\ppt\` khớp byte-by-byte (`100% SHA-256`) với kho GitHub `hungktkthd/hoctap`:

| Tệp trên Desktop (`OneDrive\Máy tính\ppt\`) | Tệp tương ứng trên GitHub (`EE7215_...`) | Kích thước | SHA-256 (12 ký tự đầu) |
| :--- | :--- | :---: | :---: |
| `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx` | `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx` | `9,176.3 KB` | `068158A922B2` |
| `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf` | `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf` | `10,587.8 KB` | `9B8E61A425E4` |
| `nhóm 5_da_sua33.pptx` | `Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx` | `3,822.2 KB` | `7386367BDCBA` |
| `Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf` | `Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf` | `2,867.9 KB` | `B303B6FD450A` |
| `To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf` | `To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf` | `390.1 KB` | `F28083D41175` |

---

## 7. CÁCH TÁI LẬP & KIỂM ĐỊNH 1-CLICK (WINDOWS POWERSHELL 5.1)

```powershell
# 1. Dựng lại tệp Word .docx V8 (mẫu HaUI 14 pt, 36 hình phóng to) + kiểm định OpenXML (0 ERRORS)
powershell -ExecutionPolicy Bypass -File .\EE7215_May_dien_trong_TBTD_va_DK\scripts\build_and_validate.ps1

# 2. Dựng trọn bộ V8 DOCX + PDF vector 63 trang (tự động đo trang 2 vòng hội tụ diffs=0)
powershell -ExecutionPolicy Bypass -File .\EE7215_May_dien_trong_TBTD_va_DK\scripts\build_thesis_v8.ps1

# 3. Kiểm định toàn vẹn kho (liên kết Markdown, vệ sinh bản quyền, khớp SHA-256 với Desktop)
powershell -ExecutionPolicy Bypass -File .\EE7215_May_dien_trong_TBTD_va_DK\scripts\verify_repo_integrity.ps1
```
