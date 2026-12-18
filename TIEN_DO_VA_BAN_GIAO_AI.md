# TIẾN ĐỘ DỰ ÁN & HỒ SƠ BÀN GIAO CHO AI / CHATGPT KHÁC (EE7215 — HaUI)

> **Cập nhật lần cuối:** `18/12/2026 — 17:46 (+07:00)`  
> **Kho GitHub công khai:** https://github.com/hungktkthd/hoctap (nhánh `main`)  
> **Cổng học liệu GitHub Pages:** https://hungktkthd.github.io/hoctap/  
> **Raw URL tệp này (gửi thẳng cho ChatGPT đọc):** https://raw.githubusercontent.com/hungktkthd/hoctap/main/TIEN_DO_VA_BAN_GIAO_AI.md  
> **Trạng thái hiện tại:** **HOÀN THÀNH 100% PHIÊN BẢN V6** (`0 ERRORS, 0 WARNINGS` trên `ValidateDocx.cs` & `0 ERRORS` trên `verify_repo_integrity.ps1`).

---

## 1. PROMPT COPY-PASTE NHANH ĐỂ TIẾP TỤC TRÊN CHATGPT KHÁC

Bạn có thể copy nguyên đoạn khung bên dưới dán vào bất kỳ phiên ChatGPT / AI nào khác (hoặc tải tệp này lên kèm theo):

```text
Tôi đang hoàn thiện đồ án & tiểu luận Thạc sĩ ngành Kỹ thuật điện (mã ngành 8520201) — Trường Đại học Công nghiệp Hà Nội (HaUI), học phần EE7215 (Máy điện trong thiết bị tự động và điều khiển), GVHD: TS. Phí Hoàng Nhã, Nhóm 5 (Nghiêm Đức Bình & Nguyễn Phi Hùng).
Chủ đề: "Nghiên cứu chi tiết Động cơ không đồng bộ một pha (IM 1 pha) & So sánh cấu tạo 8 loại động cơ chính".

Toàn bộ mã nguồn, tiểu luận V6 (Word + PDF 62 trang), 21 ảnh cắt nguyên bản giáo trình, slide 32 trang, mô phỏng MATLAB/Octave, phòng thí nghiệm HTML5 và 6 bài ôn thi đã được đồng bộ tại:
- Repo GitHub: https://github.com/hungktkthd/hoctap
- Hồ sơ tiến độ đầy đủ: https://raw.githubusercontent.com/hungktkthd/hoctap/main/TIEN_DO_VA_BAN_GIAO_AI.md
- Bảng đối chiếu 21 hình & 34 công thức: https://raw.githubusercontent.com/hungktkthd/hoctap/main/EE7215_May_dien_trong_TBTD_va_DK/BAO_CAO_DOI_CHIEU_GIAO_TRINH.md
- Tóm tắt 34 công thức KaTeX: https://raw.githubusercontent.com/hungktkthd/hoctap/main/EE7215_May_dien_trong_TBTD_va_DK/CONG_THUC_TOM_TAT.md

YÊU CẦU CỨNG PHẢI TUÂN THỦ 100%:
1. Chỉ sử dụng 04 giáo trình gốc [1]–[4] (Vũ Gia Hanh 2006, Trần Vĩnh Thái 2008, Nguyễn Trọng Thắng 2006, EE4205 HUST). Tuyệt đối KHÔNG bịa số liệu hay công thức ngoài tài liệu.
2. Trong tiểu luận: mọi hình ảnh và công thức chỉ lấy nguyên bản từ giáo trình [1]–[4], KHÔNG tự vẽ lại sơ đồ.
3. Mọi công thức đều phải gắn mã số tài liệu tham khảo [1]–[4] ngay cạnh số phương trình khớp danh mục TÀI LIỆU THAM KHẢO ở cuối tiểu luận (ví dụ: (2.1) [1], (4.16) [3], (5.3) [2], [4]).
4. Tuân thủ tuyệt đối định dạng Thạc sĩ HaUI (A4; lề 3,5/3,0/3,5/2,0 cm; Times New Roman 13 pt; giãn dòng 1,5; công thức OMML Cambria Math; đánh số trang: bìa không đánh số, phần đầu La Mã i–x, phần nội dung Ả Rập 1–50).

Hãy đọc kỹ trạng thái hiện tại ở tài liệu bàn giao trên và hỗ trợ tôi yêu cầu tiếp theo: [...]
```

---

## 2. THÔNG TIN HỌC PHẦN & 04 TÀI LIỆU THAM KHẢO CHÍNH THỨC `[1]`–`[4]`

- **Trường:** Trường Đại học Công nghiệp Hà Nội (HaUI) — Khoa Điện (Trường Điện – Điện tử)
- **Chương trình:** Đào tạo trình độ Thạc sĩ — Ngành Kỹ thuật điện (Mã ngành `8520201`)
- **Học phần:** Máy điện trong thiết bị tự động và điều khiển (`EE7215` — 03 tín chỉ)
- **Giảng viên hướng dẫn:** **TS. Phí Hoàng Nhã**
- **Nhóm thực hiện:** **Nhóm 5** — Nghiêm Đức Bình, Nguyễn Phi Hùng

### Danh mục 04 Tài liệu Gốc (đã kiểm chứng chính xác từng trang, không đưa file PDF gốc có bản quyền lên repo công khai)

| Mã | Trích dẫn chuẩn IEEE trong Tiểu luận | Tệp gốc trên máy cá nhân (`C:\Users\MCC\OneDrive\Máy tính\ppt\`) |
| :---: | :--- | :--- |
| **`[1]`** | Vũ Gia Hanh (Chủ biên), Trần Khánh Hà, Phan Tử Thụ và Nguyễn Văn Sáu, *Máy điện — Tập 1* (In lần thứ 6, có sửa chữa và bổ sung). Hà Nội: NXB Khoa học và Kỹ thuật, 2006. | `May-dien-T1.pdf` |
| **`[2]`** | Trần Vĩnh Thái, *Bài giảng Máy điện trong điều khiển tự động*. Bộ môn Thiết bị điện – Điện tử, Trường Đại học Bách khoa Hà Nội, 2008. | `[studocu.com] - Tổng hợp kiến thức về máy điện trong điều khiển tự động - DKTD.pdf` |
| **`[3]`** | Nguyễn Trọng Thắng, *Giáo trình Máy điện đặc biệt*. Bộ môn Cơ sở Kỹ thuật điện, Khoa Điện, Trường ĐH Sư phạm Kỹ thuật TP. HCM, 2006. | `may-dien_nguyen-trong-thang_giao-trinh-may-dien-dac-biet.pdf` |
| **`[4]`** | Trường Đại học Bách khoa Hà Nội, *Giáo trình EE4205 — Máy điện trong thiết bị tự động và điều khiển* (Tài liệu học phần lưu hành nội bộ). Hà Nội. | `[studocu.com] - Giao trình EE4205 - Máy Điện Trong Thiết Bị Tự Động và Điều Khiển.pdf` |

---

## 3. CÁC QUY TẮC CỨNG CỦA NGƯỜI DÙNG (USER DIRECTIVES)

1. **Hình ảnh nguyên bản 100% trong Tiểu luận:** Toàn bộ **21/21 hình vẽ** (`Hình 1.1` → `Hình 5.2`) trong Tiểu luận V6 được trích cắt độ phân giải cao trực tiếp từ 04 PDF gốc `[1]`–`[4]` (kịch bản cắt tọa độ chính xác lưu tại [`scripts/CropOriginalFigsV6.ps1`](./EE7215_May_dien_trong_TBTD_va_DK/scripts/CropOriginalFigsV6.ps1)) — **0 hình tự vẽ lại**.
2. **Công thức nguyên bản + gắn mã tài liệu tham khảo:** Toàn bộ **34/34 công thức OMML** (`(2.1) [1]` → `(5.3) [2], [4]`) đều là công thức nguyên bản từ `[1]`–`[4]` (đã loại bỏ các công thức tự gộp ngoài sách như $J\frac{\mathrm{d}\omega}{\mathrm{d}t}$ và $Z_{\text{vào}}(s)$) và **gắn trực tiếp số `[1]`–`[4]`** ngay bên cạnh số thứ tự phương trình, khớp 100% danh mục `TÀI LIỆU THAM KHẢO` cuối tiểu luận.
3. **Quy chuẩn trình bày Thạc sĩ HaUI:** Khổ A4, lề `3,5 / 3,0 / 3,5 / 2,0 cm`, 2 bìa khung đôi không đánh số trang, phần đầu đánh số La Mã `i–x` căn giữa trên đầu trang, phần nội dung đánh số Ả Rập `1–50` căn giữa trên đầu trang, 100% phông *Times New Roman* `13 pt` (thân văn bản) & *Cambria Math* (OMML), giãn dòng `1,5 lines`, mọi chương và mục cấp 2 đều có ≥ 2 mục con, 100% bảng/hình được nhắc trong văn bản trước khi xuất hiện.
4. **An toàn bản quyền kho GitHub công khai:** Tuyệt đối **không** commit 4 tệp PDF sách giáo trình gốc vào repo công khai `hungktkthd/hoctap`.

---

## 4. LỊCH SỬ TIẾN ĐỘ ĐÃ HOÀN THÀNH (V1 → V6)

| Giai đoạn | Nội dung hoàn thành | Trạng thái |
| :--- | :--- | :---: |
| **Giai đoạn 1 — Chuẩn hóa Slide PPTX (32 slide)** | Sửa toàn bộ công thức/ký hiệu phông *Times New Roman* khớp 4 giáo trình, phóng to cỡ chữ hình minh họa, bổ sung Slide 31 so sánh cấu tạo 8 động cơ chính, viết đủ 32/32 ghi chú thuyết trình (Speaker Notes) phân vai Nghiêm Đức Bình (Slide 1–14) & Nguyễn Phi Hùng (Slide 15–32), xuất bản in PDF 32 trang. | ✅ **XONG** |
| **Giai đoạn 2 — Tiểu luận Thạc sĩ HaUI V1–V5** | Xây dựng bộ sinh OpenXML C# thuần không phụ thuộc thư viện ngoài (`DocxOoxmlEngine.cs`, `ThesisContentPart1.cs`, `ThesisContentPart2.cs`, `ValidateDocx.cs`), công thức OMML native, cơ chế đo tọa độ trang tự động 2 vòng hội tụ (`diffs=0`), biên soạn 5 chương + Tóm tắt song ngữ Việt–Anh + Phụ lục A–B–C. | ✅ **XONG** |
| **Giai đoạn 3 — Học liệu số bổ trợ EE7215** | Xây dựng **3 kịch bản mô phỏng MATLAB/Octave** (`sim1..3.m`, sai số `< 10⁻¹²` + 3 ảnh kết quả), **Phòng thí nghiệm tương tác HTML5 offline** (`interactive_lab/index.html`, 4 mô-đun + 20 câu trắc nghiệm), **Kho 6 bài ôn thi Cao học** (`study_notes/01..06` + 30 câu hỏi/đáp án), **Kịch bản bảo vệ 18–20 phút**, **Tờ tóm tắt in 2 mặt A4**, và **Cổng GitHub Pages** đáp ứng di động (`<= 640px`). | ✅ **XONG** |
| **Giai đoạn 4 — Nâng cấp Tiểu luận V6 (Yêu cầu hình nguyên bản & gắn mã `[1]`–`[4]`)** | Render 39 trang giáo trình độ phân giải cao (`2000 px`), trích cắt & kiểm tra trực quan **21/21 hình nguyên bản** từ `[1]`–`[4]`; loại bỏ công thức ngoài giáo trình; bổ sung 3 phương trình Chương 5 (`(5.1) [4]`–`(5.3) [2], [4]`); gắn mã `[1]`–`[4]` cho **34/34 phương trình OMML**; mở rộng bộ kiểm định `ValidateDocx.cs` bắt buộc kiểm tra mã trích dẫn trên từng phương trình; kiểm tra trực quan toàn bộ **62 trang PDF V6** (`Cover=2, Front=10, Main=50`), loại bỏ hoàn toàn trang mồ côi và dòng tràn; cập nhật đồng bộ Tờ tóm tắt A4 2 mặt, Bảng đối chiếu, Tóm tắt 34 công thức, 6 bài ôn thi và Cổng GitHub Pages. | ✅ **XONG (`0 ERRORS`)** |
| **Giai đoạn 5 — Hồ sơ bàn giao đa nền tảng AI** | Tổng hợp toàn bộ kịch bản build/crop/HTML nguồn và tài liệu tiến độ này (`TIEN_DO_VA_BAN_GIAO_AI.md`) đồng bộ 100% lên GitHub & Desktop. | ✅ **XONG** |

---

## 5. BẢN ĐỒ TOÀN BỘ TỆP TRONG KHO `hungktkthd/hoctap`

### A. Tệp cấp gốc kho (`hoctap/`)
- [`README.md`](./README.md) — Trang giới thiệu tổng quan kho học tập Cao học HaUI.
- [`index.html`](./index.html) — Cổng học liệu GitHub Pages trực tuyến ([https://hungktkthd.github.io/hoctap/](https://hungktkthd.github.io/hoctap/)).
- [`TIEN_DO_VA_BAN_GIAO_AI.md`](./TIEN_DO_VA_BAN_GIAO_AI.md) — Hồ sơ tiến độ & bàn giao cho AI/ChatGPT khác (tệp này).

### B. Tài liệu chính học phần (`EE7215_May_dien_trong_TBTD_va_DK/`)
- [`Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx`](./EE7215_May_dien_trong_TBTD_va_DK/Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx) — **Tiểu luận Word V6** (`3,758 KB`, 62 trang, 21 hình cắt nguyên bản, 34 công thức OMML gắn `[1]`–`[4]`, 8 bảng, `0 ERRORS, 0 WARNINGS`).
- [`Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf`](./EE7215_May_dien_trong_TBTD_va_DK/Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf) — **Bản PDF vector V6 chuẩn in A4** (`5,486 KB`, 62 trang: `Cover=2, Front=10 [i–x], Main=50 [1–50]`, khớp 95/95 mốc Mục lục/Danh mục).
- [`Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx`](./EE7215_May_dien_trong_TBTD_va_DK/Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx) & [`.pdf`](./EE7215_May_dien_trong_TBTD_va_DK/Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf) — **Bài thuyết trình 32 slide** + 32/32 Speaker Notes (trên Desktop mang tên `nhóm 5_da_sua33.pptx`).
- [`To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf`](./EE7215_May_dien_trong_TBTD_va_DK/To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf) — **Tờ tóm tắt ôn thi & bảo vệ in 2 mặt trên 1 tờ A4** (đúng 2 trang, đồng bộ công thức V6 `[1]`–`[4]`).
- [`KICH_BAN_THUYET_TRINH_NHOM5.md`](./EE7215_May_dien_trong_TBTD_va_DK/KICH_BAN_THUYET_TRINH_NHOM5.md) — Kịch bản thuyết trình phân vai 18–20 phút + 6 câu phản biện trọng tâm.
- [`BAO_CAO_DOI_CHIEU_GIAO_TRINH.md`](./EE7215_May_dien_trong_TBTD_va_DK/BAO_CAO_DOI_CHIEU_GIAO_TRINH.md) — Ma trận đối chiếu chi tiết 21 hình & 34 công thức V6 tới từng trang `[1]`–`[4]`.
- [`CONG_THUC_TOM_TAT.md`](./EE7215_May_dien_trong_TBTD_va_DK/CONG_THUC_TOM_TAT.md) — Tổng hợp 34 công thức KaTeX hiển thị trực tiếp trên GitHub.
- [`README.md`](./EE7215_May_dien_trong_TBTD_va_DK/README.md) — Trang mục lục chi tiết học phần EE7215.

### C. Thư mục thành phần (`EE7215_May_dien_trong_TBTD_va_DK/`)
- [`assets/`](./EE7215_May_dien_trong_TBTD_va_DK/assets/) — Đúng **21 tệp PNG cắt nguyên bản** từ `[1]`–`[4]` (`fig1_1_overview.png` → `fig5_2_compare_motors_orig.png`), **0 ảnh tự vẽ**.
- [`scripts/`](./EE7215_May_dien_trong_TBTD_va_DK/scripts/) — Trọn bộ mã nguồn tái lập 1-click trên Windows PowerShell 5.1 (.NET Framework C#, không cần cài thư viện ngoài):
  - `DocxOoxmlEngine.cs`, `ThesisContentPart1.cs`, `ThesisContentPart2.cs` (sinh `.docx` & `.html` V6)
  - `ValidateDocx.cs` (kiểm định tự động 10 tiêu chí HaUI + bắt buộc mã `[1]`–`[4]` trên mọi phương trình OMML)
  - `SimplePdfMerger.cs` (ghép 3 phần PDF Cover/Front/Main giữ nguyên đánh số trang)
  - `build_and_validate.ps1` (1-click dựng lại `.docx` V6 từ `assets/` và kiểm định)
  - `build_thesis_v6.ps1` (quy trình đầy đủ 2 vòng tự đo trang hội tụ + xuất PDF vector 62 trang)
  - `CropOriginalFigsV6.ps1` (lưu tọa độ cắt chính xác 21 ảnh gốc từ 39 trang PDF `[1]`–`[4]`)
  - `cheatsheet_ee7215.html` (mã nguồn HTML của tờ tóm tắt A4 2 mặt)
  - `verify_repo_integrity.ps1` (kiểm định 56 liên kết Markdown, kiểm tra không lọt PDF bản quyền, đối chiếu SHA-256 Desktop ↔ GitHub)
- [`simulations/`](./EE7215_May_dien_trong_TBTD_va_DK/simulations/) — 3 kịch bản MATLAB / GNU Octave (`sim1_two_revolving_field.m`, `sim2_equivalent_circuit_pu.m`, `sim3_phase_splitter_design.m`) + 3 ảnh đồ thị mẫu tại `expected_outputs/`.
- [`interactive_lab/index.html`](./EE7215_May_dien_trong_TBTD_va_DK/interactive_lab/index.html) — Phòng thí nghiệm tương tác HTML5 chạy 100% offline (4 mô-đun + 20 câu trắc nghiệm chuẩn `[1]`–`[4]`).
- [`study_notes/`](./EE7215_May_dien_trong_TBTD_va_DK/study_notes/) — 6 bài ghi chú ôn thi Cao học (`01`→`06`) bao phủ trọn vẹn 8 loại động cơ + Ngân hàng 30 câu hỏi/đáp án.

---

## 6. ĐỐI CHIẾU SHA-256 BÀN GIAO (DESKTOP ↔ GITHUB)

Cả 5 tệp nhị phân bàn giao tại `C:\Users\MCC\OneDrive\Máy tính\ppt\` khớp byte-by-byte (`100% SHA-256`) với kho GitHub `hungktkthd/hoctap`:

| Tệp trên Desktop (`OneDrive\Máy tính\ppt\`) | Tệp tương ứng trên GitHub (`EE7215_...`) | SHA-256 (12 ký tự đầu) |
| :--- | :--- | :---: |
| `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx` | `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx` | `55D715F24275` |
| `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf` | `Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf` | `B45EE9B6027C` |
| `nhóm 5_da_sua33.pptx` | `Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx` | `7386367BDCBA` |
| `Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf` | `Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf` | `B303B6FD450A` |
| `To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf` | `To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf` | `08BEF98296EB` |

*(Ghi chú: các tệp `nhóm 5_da_sua33444/33666/3377/3388.pptx` trên Desktop là các bản nháp lưu riêng của người dùng, không ghi đè.)*

---

## 7. GỢI Ý CÁC VIỆC CÓ THỂ LÀM TIẾP TRÊN CHATGPT KHÁC (TÙY CHỌN)

Toàn bộ yêu cầu cốt lõi cho **Tiểu luận Thạc sĩ HaUI V6**, **Slide 32 trang**, **Mô phỏng**, **Lab HTML5** và **Ôn thi** đã hoàn thành `100%` (`0 ERRORS`). Nếu muốn khai thác tiếp trên một ChatGPT khác, các hướng mở rộng nhanh gồm:

1. **Luyện phỏng vấn bảo vệ 1-1 với ChatGPT:** Dán link `KICH_BAN_THUYET_TRINH_NHOM5.md` và `study_notes/06_Ngan_hang_cau_hoi_on_tap_EE7215.md` để ChatGPT đóng vai Hội đồng chấm tiểu luận hỏi đáp phản biện trong 15 phút.
2. **Đồng bộ thêm hình ảnh cắt nguyên bản từ `assets/` sang Slide PPTX (nếu giảng viên yêu cầu cả slide cũng chỉ dùng ảnh cắt từ sách):** Hiện Tiểu luận V6 đã dùng 100% 21 ảnh cắt nguyên bản trong `assets/`, còn Slide 32 trang (`nhóm 5_da_sua33.pptx`) đang giữ nguyên bố cục slide đã duyệt trước đó (gồm sơ đồ màu trực quan Slide 31). Nếu cần đổi slide sang ảnh cắt nguyên bản thì có sẵn 21 tệp PNG trong `assets/`.
3. **Bổ sung kết quả chạy thực nghiệm trên MATLAB/Simulink thật:** Chạy 3 tệp trong `simulations/` trên MATLAB tại phòng máy Khoa Điện (HaUI) để bổ sung số liệu thực nghiệm đối chiếu với bài toán mẫu trong giáo trình `[1]`–`[3]`.

---

## 8. CÁCH TÁI LẬP & KIỂM ĐỊNH 1-CLICK (WINDOWS POWERSHELL 5.1)

```powershell
# 1. Dựng lại tệp Word .docx V6 từ mã nguồn C# & 21 ảnh gốc + chạy kiểm định OpenXML (0 ERRORS)
powershell -ExecutionPolicy Bypass -File .\EE7215_May_dien_trong_TBTD_va_DK\scripts\build_and_validate.ps1

# 2. Kiểm định toàn vẹn kho (liên kết Markdown, vệ sinh bản quyền, khớp SHA-256 với Desktop)
powershell -ExecutionPolicy Bypass -File .\EE7215_May_dien_trong_TBTD_va_DK\scripts\verify_repo_integrity.ps1
```
