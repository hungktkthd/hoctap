# Bộ Mô Phỏng MATLAB / GNU Octave — Động Cơ Không Đồng Bộ Một Pha (EE7215)

Thư mục này chứa 3 kịch bản mô phỏng số độc lập (tương thích **MATLAB R2018b+** và **GNU Octave 6.0+**, không yêu cầu Toolbox mở rộng), được lập trình đối chiếu chặt chẽ 100% theo hệ phương trình trong giáo trình của Nhóm 5 (Học phần *Máy điện trong thiết bị tự động và điều khiển — EE7215*, HaUI).

> **Nguyên tắc minh bạch dữ liệu:** Các tham số mạch điện thay thế sử dụng hệ đơn vị tương đối (**p.u.**) chuẩn hóa nhằm kiểm chứng định tính và định lượng đúng quy luật toán học của giáo trình, không bịa đặt số liệu catalogue thực nghiệm. Riêng ví dụ điều chỉnh tốc độ bằng điện áp trong `sim2_equivalent_circuit_pu.m` sử dụng đúng 100% số liệu ví dụ chuẩn trong tài liệu `[1, tr. 297]`.

## Danh mục kịch bản

| Tệp | Nội dung mô phỏng | Đối chiếu giáo trình | Tự kiểm chứng số học |
| :--- | :--- | :--- | :--- |
| [`sim1_two_revolving_field.m`](./sim1_two_revolving_field.m) | Phân tích Ferraris hai từ trường quay ngược chiều $F_1 = F_A + F_B$; phân tách mômen $M(s) = M_A(s) - M_B(s)$; khảo sát ảnh hưởng $r'_2$ và điều kiện chống tự chạy AC ServoMotor ($s_m = 3{,}5$) | `[1, CT (11-4a), tr. 169; Hình 21-2, 21-3, tr. 320–321]`, `[3, Hình 3.15, tr. 51]` | `assert(max_err < 1e-12)` cho CT (11-4a); kiểm chứng $M(1) = 0$ và $M(s) < 0$ với $s_m = 3{,}5$ |
| [`sim2_equivalent_circuit_pu.m`](./sim2_equivalent_circuit_pu.m) | Giải sơ đồ thay thế phức $Z_{\text{vào}} = Z_1 + Z_A + Z_B$ (theo quy ước Hình 21-4), tính $P_{\text{đt},A}, P_{\text{đt},B}, p_{\text{Cu2}}, P_{\text{cơ}}, \eta, \cos\varphi$; giải ví dụ điều chỉnh điện áp Stato $n = n_1(1 - s/x^2)$ | `[1, Hình 21-4, CT (21-3)–(21-8), tr. 322–323; Hình 19-14, CT (19-10), tr. 297]` | `assert(max_balance_err < 1e-11)` kiểm chứng định luật bảo toàn năng lượng; kiểm chứng $s_m \approx 0{,}15$ và $x_{\min} = 0{,}7071$ |
| [`sim3_phase_splitter_design.m`](./sim3_phase_splitter_design.m) | Giải hệ phương trình điều kiện từ trường quay tròn, chứng minh $x_C < 0$, vẽ quỹ tích vectơ STĐ (đập mạch → elip → tròn) và đồ thị vectơ dòng điện khởi động dùng tụ | `[2, tr. 20, slide 39]`, `[1, Hình 11-4, 11-5, tr. 170–171; Hình 21-6, tr. 326]` | `assert(|res1| < 1e-12 && |res2| < 1e-12)`; kiểm chứng $\|F_B\|/\|F_A\| = 1{,}000000$ và góc lệch pha $90{,}00^\circ$ |

## Hướng dẫn chạy nhanh

### Trên MATLAB
```matlab
cd('EE7215_May_dien_trong_TBTD_va_DK/simulations')
sim1_two_revolving_field
sim2_equivalent_circuit_pu
sim3_phase_splitter_design
```

### Trên GNU Octave (miễn phí, mã nguồn mở)
```bash
octave --persist sim1_two_revolving_field.m
octave --persist sim2_equivalent_circuit_pu.m
octave --persist sim3_phase_splitter_design.m
```

---

## Đồ thị Kết quả Kiểm chứng Số học (`expected_outputs/`)

### 1. Phân tích mômen $M(s) = M_A - M_B$ & Ảnh hưởng $r'_2$ / Chống tự chạy AC ServoMotor (`sim1`)
![Kết quả mô phỏng Sim1](./expected_outputs/sim1_output.png)

### 2. Mạch điện thay thế phức Hình 21-4 & Bảo toàn tổn hao đồng rôto (`sim2`)
![Kết quả mô phỏng Sim2](./expected_outputs/sim2_output.png)

### 3. Quỹ tích STĐ khe hở không khí & Đồ thị vectơ khởi động dùng tụ tối ưu (`sim3`)
![Kết quả mô phỏng Sim3](./expected_outputs/sim3_output.png)

