# TIẾN ĐỘ DỰ ÁN & HỒ SƠ BÀN GIAO CHO AI / CHATGPT KHÁC (EE7215 — HaUI)

> **Cập nhật lần cuối:** `21/12/2026`  
> **Kho GitHub công khai:** https://github.com/hungktkthd/hoctap (nhánh `main`)  
> **Cổng học liệu GitHub Pages:** https://hungktkthd.github.io/hoctap/  
> **Raw URL tệp này (gửi thẳng cho ChatGPT đọc):** https://raw.githubusercontent.com/hungktkthd/hoctap/main/TIEN_DO_VA_BAN_GIAO_AI.md  
> **Trạng thái hiện tại:** **HOÀN THÀNH 100% PHIÊN BẢN V7 — MẪU TIỂU LUẬN HỌC PHẦN THẠC SĨ HaUI (`14 pt`, 52 trang, không phụ thuộc PPT)** (`0 ERRORS, 0 WARNINGS` trên `ValidateDocx.cs` & `0 ERRORS` trên `verify_repo_integrity.ps1`).

---

## 1. PROMPT COPY-PASTE NHANH ĐỂ TIẾP TỤC TRÊN CHATGPT KHÁC

Bạn có thể copy nguyên đoạn khung bên dưới dán vào bất kỳ phiên ChatGPT / AI nào khác (hoặc tải tệp này lên kèm theo):

```text
Tôi đang hoàn thiện tiểu luận học phần Thạc sĩ ngành Kỹ thuật điện (mã ngành 8520201) — Trường Đại học Công nghiệp Hà Nội (HaUI), học phần EE7215 (Máy điện trong thiết bị tự động và điều khiển), GVHD: TS. Phí Hoàng Nhã, Nhóm 5: Nghiêm Đức Bình (2026700059) & Nguyễn Phi Hùng (2026700235).
Chủ đề: "Nghiên cứu chi tiết Động cơ không đồng bộ một pha (IM 1 pha) & So sánh cấu tạo 8 loại động cơ chính".

Toàn bộ mã nguồn, tiểu luận V7 (Word + PDF 52 trang chuẩn mẫu học phần HaUI 14 pt), Logo HaUI + 21 ảnh cắt nguyên bản giáo trình, tờ tóm tắt A4 2 mặt, mô phỏng MATLAB/Octave, phòng thí nghiệm HTML5 và 6 bài ôn thi đã được đồng bộ tại:
- Repo GitHub: https://github.com/hungktkthd/hoctap
- Hồ sơ tiến độ đầy đủ: https://raw.githubusercontent.com/hungktkthd/hoctap/main/TIEN_DO_VA_BAN_GIAO_AI.md
- Bảng đối chiếu 21 hình & 34 công thức: https://raw.githubusercontent.com/hungktkthd/hoctap/main/EE7215_May_dien_trong_TBTD_va_DK/BAO_CAO_DOI_CHIEU_GIAO_TRINH.md
- Tóm tắt 34 công thức KaTeX: https://raw.githubusercontent.com/hungktkthd/hoctap/main/EE7215_May_dien_trong_TBTD_va_DK/CONG_THUC_TOM_TAT.md

YÊU CẦU CỨNG PHẢI TUÂN THỦ 100%:
1. Chỉ sử dụng 04 giáo trình gốc [1]–[4] (Vũ Gia Hanh 2006, Trần Vĩnh Thái 2008, Nguyễn Trọng Thắng 2006, EE4205 HUST). Tuyệt đối KHÔNG bịa số liệu hay công thức ngoài tài liệu.
2. Trong tiểu luận: mọi hình ảnh và công thức chỉ lấy nguyên bản từ giáo trình [1]–[4] (trừ Logo HaUI chính thức trên trang bìa), KHÔNG tự vẽ lại sơ đồ.
3. Mọi công thức đều phải gắn mã số tài liệu tham khảo [1]–[4] ngay cạnh số phương trình khớp danh mục TÀI LIỆU THAM KHẢO ở cuối tiểu luận (ví dụ: (2.1) [1], (4.16) [3], (5.3) [2], [4]).
4. Tuân thủ tuyệt đối mẫu tiểu luận học phần Thạc sĩ HaUI (V7): 01 trang bìa khung đôi thinThickSmallGap kèm Logo HaUI (lề 2,0/2,0/3,0/2,0 cm, không đánh số); thân bài lề 2,5/2,0/3,5/2,0 cm, Times New Roman 14 pt, giãn dòng 1,4 lines, công thức OMML Cambria Math 14 pt, bảng nền trắng viền đen 0,5 pt, đánh số trang Ả Rập liên tục 2–52 căn giữa đầu trang, viết liền mạch chuẩn văn phong tiểu luận (KHÔNG dùng cấu trúc hay nhắc tới PPT/Slide/GitHub).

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

1. **Chuẩn mẫu Tiểu luận học phần Thạc sĩ HaUI (`V7`, không dùng PPT):** Trình bày đúng theo 02 tệp tiểu luận mẫu thực tế của HaUI — 02 section Word (Trang bìa `1` khung đôi `thinThickSmallGap` kèm Logo HaUI chính thức, lề `2,0 / 2,0 / 3,0 / 2,0 cm`, không đánh số trang; Thân bài đánh số liên tục `2–52` căn giữa đầu trang, lề `2,5 / 2,0 / 3,5 / 2,0 cm`), phông *Times New Roman* **`14 pt`**, giãn dòng `1,4 lines`, bảng nền trắng viền đen `0,5 pt`, chú thích `Bảng X.Y:` / `Hình X.Y:` đậm nghiêng căn giữa, bố cục gọn chuẩn `Bìa → Mục lục → Danh mục hình ảnh → Danh mục bảng biểu → Mở đầu → Chương 1..5 → Kết luận và kiến nghị → Tài liệu tham khảo`, viết liền mạch văn phong tiểu luận (tuyệt đối không dùng bố cục slide hay nhắc tới PPT/Slide/GitHub/Phụ lục).
2. **Hình ảnh nguyên bản 100% trong Tiểu luận:** Toàn bộ **21/21 hình vẽ** (`Hình 1.1` → `Hình 5.2`) trong Tiểu luận V7 được trích cắt độ phân giải cao trực tiếp từ 04 PDF gốc `[1]`–`[4]` (kèm `haui_logo.png` chính thức trên bìa; kịch bản cắt tọa độ lưu tại [`scripts/CropOriginalFigsV6.ps1`](./EE7215_May_dien_trong_TBTD_va_DK/scripts/CropOriginalFigsV6.ps1)) — **0 hình tự vẽ lại**.
3. **Công thức nguyên bản + gắn mã tài liệu tham khảo:** Toàn bộ **34/34 công thức OMML `14 pt`** (`(2.1) [1]` → `(5.3) [2], [4]`) đều là công thức nguyên bản từ `[1]`–`[4]` và **gắn trực tiếp số `[1]`–`[4]`** ngay bên cạnh số thứ tự phương trình, khớp 100% danh mục `TÀI LIỆU THAM KHẢO` cuối tiểu luận.
4. **An toàn bản quyền kho GitHub công khai:** Tuyệt đối **không** commit 4 tệp PDF sách giáo trình gốc hay các tệp `.docx` bài mẫu của nhóm khác lên repo công khai `hungktkthd/hoctap`.

---

## 4. LỊCH SỬ TIẾN ĐỘ ĐÃ HOÀN THÀNH (V1 → V7)

| Giai đoạn | Nội dung hoàn thành | Trạng thái |
| :--- | :--- | :---: |
| **Giai đoạn 1 — Chuẩn hóa Slide PPTX (32 slide)** | Sửa toàn bộ công thức/ký hiệu phông *Times New Roman* khớp 4 giáo trình, bổ sung Slide 31 so sánh cấu tạo 8 động cơ chính, viết đủ 32/32 Speaker Notes và xuất PDF 32 trang (giữ riêng làm tài liệu thuyết trình độc lập). | ✅ **XONG** |
| **Giai đoạn 2 — Tiểu luận Thạc sĩ HaUI V1–V5** | Xây dựng bộ sinh OpenXML C# thuần không phụ thuộc thư viện ngoài (`DocxOoxmlEngine.cs`, `ThesisContentPart1.cs`, `ThesisContentPart2.cs`, `ValidateDocx.cs`), công thức OMML native và cơ chế đo trang tự động 2 vòng hội tụ. | ✅ **XONG** |
| **Giai đoạn 3 — Học liệu số bổ trợ EE7215** | Xây dựng **3 kịch bản mô phỏng MATLAB/Octave** (`sim1..3.m`, sai số `< 10⁻¹²`), **Phòng thí nghiệm tương tác HTML5 offline** (`interactive_lab/index.html`), **Kho 6 bài ôn thi Cao học** (`study_notes/01..06` + 30 câu hỏi/đáp án), **Tờ tóm tắt in 2 mặt A4** và **Cổng GitHub Pages**. | ✅ **XONG** |
| **Giai đoạn 4 — Tiểu luận V6 (Hình nguyên bản & mã `[1]`–`[4]`)** | Trích cắt & kiểm tra trực quan **21/21 hình nguyên bản** từ `[1]`–`[4]`, gắn mã `[1]`–`[4]` cho **34/34 phương trình OMML**, loại bỏ công thức ngoài sách và mở rộng bộ kiểm định `ValidateDocx.cs`. | ✅ **XONG** |
| **Giai đoạn 5 — Tiểu luận V7 (Chuẩn form 2 mẫu HaUI `14 pt`, không dùng PPT)** | Trích xuất đặc tả OOXML chính xác và Logo HaUI chính thức từ 02 tệp mẫu HaUI; viết lại toàn bộ văn phong 5 chương và Kết luận sang văn xuôi học thuật liền mạch (gỡ bỏ hoàn toàn cấu trúc/liên kết PPT, Lời cam đoan/Cảm ơn/Tóm tắt/Phụ lục dư thừa); cập nhật mã học viên thực tế (`2026700059`, `2026700235`); hợp nhất xuất PDF 52 trang với `@page :first` (bìa trang `1` không đánh số, thân bài `2–52` căn giữa đầu trang, `diffs=0` trên `90/90` mốc); kiểm tra trực quan toàn bộ 52 trang PDF và đồng bộ hóa toàn bộ kho GitHub + Desktop. | ✅ **XONG (`0 ERRORS`)** |

---

## 5. BẢN ĐỒ TOÀN BỘ TỆP TRONG KHO `hungktkthd/hoctap`

### A. Tệp cấp gốc kho (`hoctap/`)
- [`README.md`](./README.md) — Trang giới thiệu tổng quan kho học tập Cao học HaUI.
- [`index.html`](./index.html) — Cổng học liệu GitHub Pages trực tuyến ([https://hungktkthd.github.io/hoctap/](https://hungktkthd.github.io/hoctap/)).
- [`TIEN_DO_VA_BAN_GIAO_AI.md`](./TIEN_DO_VA_BAN_GIAO_AI.md) — Hồ sơ tiến độ & bàn giao cho AI/ChatGPT khác (tệp này).

### B. Tài liệu chính học phần (`EE7215_May_dien_trong_TBTD_va_DK/`)
- [`Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx`](./EE7215_May_dien_trong_TBTD_va_DK/Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx) — **Tiểu luận Word V7 chuẩn mẫu HaUI `14 pt`** (`3,814.7 KB`, 52 trang, 01 bìa khung đôi có Logo HaUI, 21 hình cắt nguyên bản, 34 công thức OMML gắn `[1]`–`[4]`, 8 bảng nền trắng viền đen, `0 ERRORS, 0 WARNINGS`).
- [`Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf`](./EE7215_May_dien_trong_TBTD_va_DK/Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf) — **Bản PDF vector V7 chuẩn in A4** (`5,104.4 KB`, 52 trang: Bìa `1` không đánh số + Thân bài `2–52` căn giữa đầu trang, khớp `90/90` mốc Mục lục/Danh mục).
- [`Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx`](./EE7215_May_dien_trong_TBTD_va_DK/Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx) & [`.pdf`](./EE7215_May_dien_trong_TBTD_va_DK/Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf) — Bài thuyết trình 32 slide độc lập (trên Desktop mang tên `nhóm 5_da_sua33.pptx`).
- [`To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf`](./EE7215_May_dien_trong_TBTD_va_DK/To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf) — **Tờ tóm tắt ôn thi & bảo vệ in 2 mặt trên 1 tờ A4** (đúng 2 trang, đồng bộ V7 `[1]`–`[4]`).
- [`KICH_BAN_THUYET_TRINH_NHOM5.md`](./EE7215_May_dien_trong_TBTD_va_DK/KICH_BAN_THUYET_TRINH_NHOM5.md) — Kịch bản thuyết trình phân vai 18–20 phút + 6 câu phản biện trọng tâm.
- [`BAO_CAO_DOI_CHIEU_GIAO_TRINH.md`](./EE7215_May_dien_trong_TBTD_va_DK/BAO_CAO_DOI_CHIEU_GIAO_TRINH.md) — Ma trận đối chiếu chi tiết 21 hình & 34 công thức V7 tới từng trang `[1]`–`[4]`.
- [`CONG_THUC_TOM_TAT.md`](./EE7215_May_dien_trong_TBTD_va_DK/CONG_THUC_TOM_TAT.md) — Tổng hợp 34 công thức KaTeX hiển thị trực tiếp trên GitHub.
- [`README.md`](./EE7215_May_dien_trong_TBTD_va_DK/README.md) — Trang mục lục chi tiết học phần EE7215.

### C. Thư mục thành phần (`EE7215_May_dien_trong_TBTD_va_DK/`)
- [`assets/`](./EE7215_May_dien_trong_TBTD_va_DK/assets/) — Đúng **22 tệp PNG**: `haui_logo.png` (Logo HaUI chính thức trên bìa) + **21 hình cắt nguyên bản** từ `[1]`–`[4]` (`fig1_1_overview.png` → `fig5_2_compare_motors_orig.png`), **0 ảnh tự vẽ**.
- [`scripts/`](./EE7215_May_dien_trong_TBTD_va_DK/scripts/) — Trọn bộ mã nguồn tái lập 1-click trên Windows PowerShell 5.1 (.NET Framework C#, không cần cài thư viện ngoài):
  - `DocxOoxmlEngine.cs`, `ThesisContentPart1.cs`, `ThesisContentPart2.cs` (sinh `.docx` & `.html` V7 chuẩn mẫu HaUI `14 pt`)
  - `ValidateDocx.cs` (kiểm định tự động 2-section HaUI `14 pt`, 22 ảnh, `34/34` công thức OMML gắn `[1]`–`[4]`, `0` tham chiếu PPT/GitHub)
  - `build_and_validate.ps1` (1-click dựng lại `.docx` V7 từ `assets/` và kiểm định đạt `0 ERRORS, 0 WARNINGS`)
  - `build_thesis_v7.ps1` (quy trình đầy đủ 2 vòng tự đo trang hội tụ + xuất PDF vector hợp nhất 52 trang)
  - `CropOriginalFigsV6.ps1` (lưu tọa độ cắt chính xác 21 ảnh gốc từ 39 trang PDF `[1]`–`[4]`)
  - `cheatsheet_ee7215.html` (mã nguồn HTML của tờ tóm tắt A4 2 mặt)
  - `verify_repo_integrity.ps1` (kiểm định 77 liên kết Markdown, kiểm tra không lọt PDF/DOCX bên thứ ba, đối chiếu SHA-256 Desktop ↔ GitHub)
- [`simulations/`](./EE7215_May_dien_trong_TBTD_va_DK/simulations/) — 3 kịch bản MATLAB / GNU Octave + 3 ảnh đồ thị mẫu tại `expected_outputs/`.
- [`interactive_lab/index.html`](./EE7215_May_dien_trong_TBTD_va_DK/interactive_lab/index.html) — Phòng thí nghiệm tương tác HTML5 chạy 100% offline.
- [`study_notes/`](./EE7215_May_dien_trong_TBTD_va_DK/study_notes/) — 6 bài ghi chú ôn thi Cao học (`01`→`06`) bao phủ trọn vẹn 8 loại động cơ + Ngân hàng 30 câu hỏi/đáp án.

---

## 6. ĐỐI CHIẾU SHA-256 BÀN GIAO (DESKTOP ↔ GITHUB — V7)

Cả 5 tệp nhị phân bàn giao tại `C:\Users\MCC\OneDrive\Máy tính\ppt\` khớp byte-by-byte (`100% SHA-256`) với kho GitHub `hungktkthd/hoctap`:

| Tệp trên Desktop (`OneDrive\Máy tính\ppt\`) | Tệp tương ứng trên GitHub (`EE7215_...`) | Kích thước | SHA-256 (12 ký tự đầu) |
| :--- | :--- | :---: | :---: |
| `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx` | `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx` | `3,814.7 KB` | `FF9CAAFCAAF7` |
| `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf` | `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf` | `5,104.4 KB` | `98A83F0F125E` |
| `nhóm 5_da_sua33.pptx` | `Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx` | `3,822.2 KB` | `7386367BDCBA` |
| `Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf` | `Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf` | `2,867.9 KB` | `B303B6FD450A` |
| `To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf` | `To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf` | `390.1 KB` | `6C796AB827BE` |

*(Ghi chú: các tệp mẫu `.docx` của nhóm khác và 04 tệp PDF sách giáo trình gốc chỉ lưu cục bộ trên máy cá nhân, tuyệt đối không đưa lên repo GitHub công khai.)*

---

## 7. CÁCH TÁI LẬP & KIỂM ĐỊNH 1-CLICK (WINDOWS POWERSHELL 5.1)

```powershell
# 1. Dựng lại tệp Word .docx V7 (mẫu HaUI 14 pt) từ mã nguồn C# & 22 ảnh gốc + kiểm định OpenXML (0 ERRORS)
powershell -ExecutionPolicy Bypass -File .\EE7215_May_dien_trong_TBTD_va_DK\scripts\build_and_validate.ps1

# 2. Dựng trọn bộ V7 DOCX + PDF vector 52 trang (tự động đo trang 2 vòng hội tụ diffs=0)
powershell -ExecutionPolicy Bypass -File .\EE7215_May_dien_trong_TBTD_va_DK\scripts\build_thesis_v7.ps1

# 3. Kiểm định toàn vẹn kho (liên kết Markdown, vệ sinh bản quyền, khớp SHA-256 với Desktop)
powershell -ExecutionPolicy Bypass -File .\EE7215_May_dien_trong_TBTD_va_DK\scripts\verify_repo_integrity.ps1
```
