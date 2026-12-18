# Bài 02: Động cơ Bước (Stepper), Động cơ Từ trở (SRM / SynRM) và Động cơ Từ trễ (Hysteresis)

> **Học phần:** EE7215 — Máy điện trong thiết bị tự động và điều khiển (Cao học Kỹ thuật Điện — HaUI)  
> **Nguồn giáo trình đối chiếu:** `[2]` Trần Vĩnh Thái (*DKTD*, slides 83–109), `[3]` Nguyễn Trọng Thắng (*Máy điện đặc biệt*, tr. 61, 73), `[4]` *EE4205* HUST (mục 2.3.2, 2.3.5, 2.3.6, tr. 57–58, 82–90).

---

## 1. Động cơ Bước (Stepper Motor)

### 1.1. Nguyên lý và Đặc điểm cấu tạo `[4, tr. 57–58]`
- Biến đổi trực tiếp chuỗi xung điện áp điều khiển (thường dạng **xung vuông đơn cực** hoặc **xung vuông lưỡng cực**) thành các dịch chuyển góc dứt khoát từng bước **không cần cảm biến phản hồi** (điều khiển vòng hở) và **không tích lũy sai số** khi tăng số bước.
- **Ba dạng cấu tạo Rôto phổ biến:**
  1. **Rôto tác dụng:** Mang nam châm vĩnh cửu (NCVC) hoặc dây quấn kích thích.
  2. **Rôto phản kháng (VR / SR):** Khối sắt từ xẻ răng, **không có dây quấn và không có NCVC**.
  3. **Rôto lai (Hybrid):** Kết hợp ưu điểm của rôto NCVC và rôto răng từ cho góc bước rất nhỏ và mômen giữ lớn.

### 1.2. Công thức góc bước & Các chế độ kích thích `[3, Hình 4.20, tr. 73]`, `[4, tr. 58]`
$$\alpha = \frac{360^\circ}{K}, \qquad K = m \cdot n_1 \cdot n_2 \cdot p$$
Trong đó:
- $m$: số cuộn dây điều khiển trên Stato;
- $n_1$: hệ số phương thức kích xung ($n_1 = 1$ khi điều khiển đối xứng — số cuộn kích luôn không đổi; $n_1 = 2$ khi điều khiển không đối xứng — số cuộn kích luân phiên chẵn/lẻ, tức chế độ nửa bước);
- $n_2$: hệ số loại xung ($n_2 = 1$ xung đơn cực; $n_2 = 2$ xung lưỡng cực);
- $p$: số đôi cực rôto.

**Ba trình tự chuyển mạch kinh điển trên động cơ 2 pha (`Hình 4.20` `[3, tr. 73]`):**
1. **Bước đủ 1 pha (Wave drive — 4 nhịp):** Tại mỗi nhịp chỉ kích 1 pha ($S_1^+ \to S_2^- \to S_1^- \to S_2^+$).
2. **Bước đủ 2 pha (Full-step — 4 nhịp):** Kích đồng thời 2 pha mỗi nhịp → mômen lớn hơn.
3. **Nửa bước (Half-step — 8 nhịp):** Phối hợp xen kẽ 1 pha và 2 pha → chia đôi góc bước $\alpha$, chuyển động êm hơn.

---

## 2. Động cơ Từ trở (Reluctance Motor: SynRM & SRM)

### 2.1. Phân loại `[4, tr. 82, 85–87]`
- **Động cơ từ trở đồng bộ (SynRM):** Stato dây quấn 1, 2 hoặc 3 pha; Rôto khối sắt từ có rãnh lõm/khoảng không lấp vật liệu không dẫn từ (nhôm) tạo chênh lệch điện kháng trục dọc – ngang **$x_d \neq x_q$**, không dây quấn kích từ (có thể thêm lồng sóc mở máy).
- **Động cơ từ trở chuyển mạch (Switched Reluctance Motor — SRM):**
  - Cấu trúc **cực lồi kép** (cả Stato và Rôto đều có cực lồi, số cực khác nhau như `6/4`, `8/6`, `10/8` ở dạng hướng kính, hoặc dạng từ trường dọc trục / tuyến tính LSRM) `[2, sl. 83–92]`, `[4, tr. 85–87]`.
  - Stato quấn dây **tập trung** trên từng cực; Rôto chỉ là khối lá thép kỹ thuật điện ghép **không dây quấn, không nam châm vĩnh cửu**.

### 2.2. Ưu và Nhược điểm cốt lõi của SRM `[2, sl. 109]`, `[4, tr. 87–88]`
- **Ưu điểm nổi bật:**
  - Rôto cực kỳ đơn giản, không dây quấn, không NCVC, không chổi than → quán tính nhỏ, chịu tốc độ rất cao, không cần bảo dưỡng.
  - Tổn hao tập trung chủ yếu trên Stato → dễ làm mát; thích hợp cả môi trường dễ cháy nổ.
  - **Đặc điểm ĐỘC NHẤT `[4, tr. 88]`:** Các dây quấn pha **tách biệt nhau về điện và có hỗ cảm không đáng kể**, nên **sự cố điện ở một pha không ảnh hưởng sang các pha khác** (khả năng chịu lỗi pha rất cao).
- **Nhược điểm:**
  - Dao động mômen (**gợn sóng mômen cao**) và tiếng ồn lớn; tổn hao gió cao ở tốc độ lớn (có thể lấp đầy khoảng trống rôto bằng vật liệu không từ tính).
  - Bắt buộc phải có bộ biến đổi bán dẫn công suất và cảm biến vị trí rôto, không khởi động trực tiếp từ lưới được.

---

## 3. Động cơ Từ trễ (Hysteresis Motor — HTS)

### 3.1. Cấu tạo đặc trưng `[3, tr. 61]`, `[4, tr. 89]`
- **Stato:** Lá thép KTĐ mang dây quấn 3 pha hoặc 1 pha tạo từ trường quay.
- **Rôto:** Hình trụ trơn **hoàn toàn không có răng rãnh, không có cuộn dây và không có dây quấn mở máy**; chế tạo từ **vật liệu từ cứng** có vòng từ trễ rộng (thép coban, chrome, Alnico hoặc hợp kim **Vi-ca-lôi / Vicalloy**), thường làm dạng vành đặt trên ống thép hoặc ống nhôm để tiết kiệm hợp kim.

### 3.2. Nguyên lý làm việc & Đặc tính cơ `[3, Hình 4.9, tr. 61]`, `[4, tr. 89–90]`
- **Lúc mở máy:** Dòng điện xoáy cảm ứng trên bề mặt rôto tạo mômen không đồng bộ ban đầu kéo rôto tăng tốc.
- **Khi vào đồng bộ:** Do vòng từ trễ rộng, từ thông rôto $\Phi_R$ chậm pha sau từ thông Stato $\Phi_S$ một góc không gian không đổi $\theta$ ($\theta < 0$ ở chế độ động cơ) → sinh thành phần lực tiếp tuyến $F_t = F \sin\theta$ kéo rôto quay đúng tốc độ đồng bộ.
- **Đặc tính cơ độc đáo (`Hình 4.9d` `[3, tr. 61]`):** Vì $\Phi_S, \Phi_R, \theta$ không phụ thuộc tốc độ quay nên đường đặc tính $M = f(s)$ là **đường thẳng phẳng song song trục hoành** trên toàn miền $0 \le s \le 1$.

### 3.3. Đánh giá kỹ thuật `[3, tr. 61]`, `[4, tr. 90]`
- **Ưu điểm:** Giá rẻ hơn ĐC NCVC, không răng rãnh → **không tạo từ trường sóng điều hòa răng, vận hành cực êm không tiếng ồn**; công suất có thể đạt tới `300 ÷ 400 W` `[3, tr. 61]`.
- **Nhược điểm `[4, tr. 90]`:** Công suất đầu ra chỉ bằng **`1/4` công suất động cơ cảm ứng cùng kích thước**, hiệu suất và mômen thấp, hệ số công suất thấp (**$\cos\varphi = 0{,}3 \div 0{,}45$**).
- **Ứng dụng:** Thiết bị âm thanh, máy ghi âm chất lượng cao, đồng hồ điện, bộ hẹn giờ.
