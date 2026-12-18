$ErrorActionPreference = 'Stop'
$hiDir  = 'C:\Users\MCC\.gemini\antigravity\brain\a61781f5-9ca1-4f98-84bc-13d1e023fdf3\scratch\v6_hi_pages'
$outDir = 'C:\Users\MCC\.gemini\antigravity\brain\a61781f5-9ca1-4f98-84bc-13d1e023fdf3\scratch\v6_orig_figs'
if (Test-Path $outDir) { Remove-Item $outDir -Recurse -Force }
New-Item -ItemType Directory -Path $outDir | Out-Null

Add-Type -AssemblyName System.Drawing

function Crop-Img([string]$file, [double]$x1, [double]$y1, [double]$x2, [double]$y2) {
    $src = [System.Drawing.Image]::FromFile((Join-Path $hiDir $file))
    $rx = [int]($src.Width * $x1); $ry = [int]($src.Height * $y1)
    $rw = [int]($src.Width * ($x2 - $x1)); $rh = [int]($src.Height * ($y2 - $y1))
    $bmp = New-Object System.Drawing.Bitmap($rw, $rh)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.Clear([System.Drawing.Color]::White)
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g.DrawImage($src, (New-Object System.Drawing.Rectangle(0, 0, $rw, $rh)), (New-Object System.Drawing.Rectangle($rx, $ry, $rw, $rh)), [System.Drawing.GraphicsUnit]::Pixel)
    $g.Dispose(); $src.Dispose()
    return $bmp
}

function Save-Single([string]$outName, [string]$file, [double]$x1, [double]$y1, [double]$x2, [double]$y2) {
    $c = Crop-Img $file $x1 $y1 $x2 $y2
    $pad = 18
    $bmp = New-Object System.Drawing.Bitmap(($c.Width + 2*$pad), ($c.Height + 2*$pad))
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.Clear([System.Drawing.Color]::White)
    $g.DrawImage($c, $pad, $pad)
    $g.DrawRectangle((New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(200,208,220), 2)), 1, 1, $bmp.Width - 3, $bmp.Height - 3)
    $g.Dispose(); $c.Dispose()
    $bmp.Save((Join-Path $outDir $outName), [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
}

function Save-Grid([string]$outName, [int]$cols, [object[]]$items, [int]$cellW, [int]$cellH) {
    $rows = [int][Math]::Ceiling($items.Count / [double]$cols)
    $pad = 22; $capH = 44
    $W = $cols * $cellW + ($cols + 1) * $pad
    $H = $rows * ($cellH + $capH) + ($rows + 1) * $pad
    $bmp = New-Object System.Drawing.Bitmap($W, $H)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.Clear([System.Drawing.Color]::White)
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
    $fCap = New-Object System.Drawing.Font('Times New Roman', 17, [System.Drawing.FontStyle]::Bold)
    $sf = New-Object System.Drawing.StringFormat; $sf.Alignment = [System.Drawing.StringAlignment]::Center; $sf.LineAlignment = [System.Drawing.StringAlignment]::Center
    $pen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(195,204,218), 2)

    for ($i = 0; $i -lt $items.Count; $i++) {
        $it = $items[$i]
        $c = Crop-Img $it.f $it.x1 $it.y1 $it.x2 $it.y2
        $col = $i % $cols; $row = [int][Math]::Floor($i / $cols)
        $x0 = $pad + $col * ($cellW + $pad)
        $y0 = $pad + $row * ($cellH + $capH + $pad)
        $g.DrawRectangle($pen, $x0, $y0, $cellW, $cellH + $capH)
        $sc = [Math]::Min(($cellW - 18) / [double]$c.Width, ($cellH - 14) / [double]$c.Height)
        $dw = [int]($c.Width * $sc); $dh = [int]($c.Height * $sc)
        $dx = $x0 + [int](($cellW - $dw) / 2); $dy = $y0 + [int](($cellH - $dh) / 2)
        $g.DrawImage($c, $dx, $dy, $dw, $dh)
        $rectCap = New-Object System.Drawing.RectangleF([float]($x0 + 4), [float]($y0 + $cellH), [float]($cellW - 8), [float]$capH)
        $g.DrawString($it.cap, $fCap, [System.Drawing.Brushes]::Black, $rectCap, $sf)
        $c.Dispose()
    }
    $g.Dispose()
    $bmp.Save((Join-Path $outDir $outName), [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
}

# 1. Hình 1.1: Cấu tạo tổng thể ĐC KĐB (Slide 23 [2, tr. 12] & Hình 15-4 [1, tr. 228])
Save-Grid 'fig1_1_overview.png' 2 @(
    @{ f='dktd_p012.png'; x1=0.33; y1=0.22; x2=0.76; y2=0.41;  cap='(a) Cấu tạo tổng thể ĐC 1 pha [2, tr. 12]' },
    @{ f='mdt1_p221.png'; x1=0.24; y1=0.69; x2=0.80; y2=0.855; cap='(b) Động cơ rôto lồng sóc (Hình 15-4 [1, tr. 228])' }
) 760 500

# 2. Hình 1.2: Lá thép lõi Stato (Hình 15-1 [1, tr. 227]) & Ảnh Stato thực tế ([2, tr. 12])
Save-Grid 'fig1_2_stator_laminations.png' 2 @(
    @{ f='mdt1_p220.png'; x1=0.45; y1=0.14; x2=0.87; y2=0.22; cap='(a) Lá thép KTĐ ghép lõi Stato (Hình 15-1 [1, tr. 227])' },
    @{ f='dktd_p012.png'; x1=0.37; y1=0.67; x2=0.72; y2=0.84; cap='(b) Ảnh thực tế Stato & dây quấn [2, tr. 12]' }
) 760 440

# 3. Hình 1.3: Kết cấu 2 dây quấn lệch 90° & Phân bố từ trường ([2, tr. 13, 16])
Save-Grid 'fig1_3_two_phase_winding.png' 2 @(
    @{ f='dktd_p013.png'; x1=0.32; y1=0.66; x2=0.74; y2=0.85; cap='(a) Hai dây quấn chính – phụ lệch 90° [2, tr. 13]' },
    @{ f='dktd_p016.png'; x1=0.23; y1=0.24; x2=0.78; y2=0.41; cap='(b) Phân bố sức từ động khe hở [2, tr. 16]' }
) 780 460

# 4. Hình 1.4: Sơ đồ trải dây quấn đồng tâm 24 rãnh ([2, tr. 17, slide 33])
Save-Single 'fig1_4_24slot_winding.png' 'dktd_p017.png' 0.25 0.21 0.77 0.41

# 5. Hình 1.5: Rôto lồng sóc & rãnh rôto ([1, Hình 15-2, 15-3, tr. 227–228] & [2, tr. 13])
Save-Grid 'fig1_5_rotor_squirrel.png' 3 @(
    @{ f='mdt1_p220.png'; x1=0.58; y1=0.73; x2=0.82; y2=0.84;  cap='(a) Lồng sóc (Hình 15-2 [1])' },
    @{ f='mdt1_p221.png'; x1=0.25; y1=0.24; x2=0.80; y2=0.495; cap='(b) Rãnh rôto (Hình 15-3 [1])' },
    @{ f='dktd_p013.png'; x1=0.36; y1=0.24; x2=0.73; y2=0.41;  cap='(c) Ảnh rôto thực tế [2, tr. 13]' }
) 530 400

# 6. Hình 1.6: Sơ đồ ĐC vòng ngắn mạch ([1, Hình 21-7, tr. 325])
Save-Single 'fig1_6_shaded_pole.png' 'mdt1_p318.png' 0.16 0.21 0.42 0.352

# 7. Hình 2.1: Phân tích STĐ đập mạch (Hình 11-3 [1, tr. 169]) & Nguyên lý (Hình 21-1 [1, tr. 320])
Save-Grid 'fig2_1_principle_ferraris.png' 2 @(
    @{ f='mdt1_p168.png'; x1=0.45; y1=0.66; x2=0.87; y2=0.802; cap='(a) STĐ đập mạch = 2 STĐ quay (Hình 11-3 [1, tr. 169])' },
    @{ f='mdt1_p313.png'; x1=0.21; y1=0.22; x2=0.82; y2=0.400; cap='(b) Nguyên lý làm việc ĐC IM 1 pha (Hình 21-1 [1, tr. 320])' }
) 760 440

# 8. Hình 2.2: Đặc tính mômen M = f(s) ([1, Hình 21-2, tr. 320])
Save-Single 'fig2_2_torque_split.png' 'mdt1_p313.png' 0.468 0.67 0.90 0.852

# 9. Hình 2.3: Quỹ tích từ trường quay elip (Hình 11-4, 11-5 [1, tr. 170–171]) & Quan hệ 2 pha ([2, tr. 17])
Save-Grid 'fig2_3_elliptical_field.png' 3 @(
    @{ f='mdt1_p169.png'; x1=0.60; y1=0.547; x2=0.97; y2=0.785; cap='(a) Từ trường elip (Hình 11-4 [1])' },
    @{ f='mdt1_p170.png'; x1=0.11; y1=0.45; x2=0.45; y2=0.705; cap='(b) β ≠ π/2 (Hình 11-5 [1])' },
    @{ f='dktd_p017.png'; x1=0.51; y1=0.66; x2=0.82; y2=0.845; cap='(c) Hệ 2 pha lệch θ, β [2, tr. 17]' }
) 530 420

# 10. Hình 2.4: Đồ thị véctơ mở máy bằng tụ điện ([1, Hình 21-6, tr. 324])
Save-Single 'fig2_4_cap_phasor.png' 'mdt1_p317.png' 0.688 0.64 0.945 0.812

# 11. Hình 2.5: Đồ thị véctơ từ thông ĐC vòng ngắn mạch ([1, Hình 21-8, tr. 325])
Save-Single 'fig2_5_shaded_phasor.png' 'mdt1_p318.png' 0.54 0.19 0.83 0.366

# 12. Hình 3.1: Các phương pháp mở máy ĐC IM 1 pha ([1, Hình 21-5a,b,c,d, tr. 324])
Save-Single 'fig3_1_five_starting.png' 'mdt1_p317.png' 0.19 0.21 0.92 0.50

# 13. Hình 3.2: 5 đặc tính cơ M(n) chuẩn theo bài giảng ĐHBK ([2, slides 41–45, tr. 21–23])
Save-Grid 'fig3_2_dktd_curves.png' 3 @(
    @{ f='dktd_p021.png'; x1=0.26; y1=0.24; x2=0.76; y2=0.41; cap='(a) Điện trở khởi động [2, tr. 21]' },
    @{ f='dktd_p021.png'; x1=0.26; y1=0.66; x2=0.76; y2=0.84; cap='(b) Tụ khởi động [2, tr. 21]' },
    @{ f='dktd_p022.png'; x1=0.26; y1=0.24; x2=0.76; y2=0.40; cap='(c) Tụ làm việc [2, tr. 22]' },
    @{ f='dktd_p022.png'; x1=0.26; y1=0.66; x2=0.76; y2=0.84; cap='(d) Tụ khởi động & làm việc [2, tr. 22]' },
    @{ f='dktd_p023.png'; x1=0.25; y1=0.24; x2=0.77; y2=0.40; cap='(e) Vòng ngắn mạch [2, tr. 23]' }
) 530 340

# 14. Hình 3.3: Điều chỉnh tốc độ bằng biến tần & giảm áp Stato ([1, Hình 19-13, 19-14, 19-15, tr. 296–297])
Save-Grid 'fig3_3_speed_control.png' 3 @(
    @{ f='mdt1_p289.png'; x1=0.11; y1=0.49; x2=0.96; y2=0.695; cap='(a) Biến tần áp (Hình 19-13 [1])' },
    @{ f='mdt1_p290.png'; x1=0.52; y1=0.065; x2=0.87; y2=0.235; cap='(b) Giảm áp Stato (Hình 19-14 [1])' },
    @{ f='mdt1_p290.png'; x1=0.45; y1=0.505; x2=0.87; y2=0.658; cap='(c) Bộ điều áp (Hình 19-15 [1])' }
) 540 380

# 15. Hình 4.1: Mạch điện thay thế ĐC KĐB 1 pha ([1, Hình 21-4, tr. 322])
Save-Single 'fig4_1_equiv_circuit.png' 'mdt1_p315.png' 0.27 0.27 0.83 0.40

# 16. Hình 4.2: Thành phần đối xứng & sơ đồ thay thế 2 pha ([2, slides 37–38, tr. 19])
Save-Grid 'fig4_2_two_phase_sym.png' 2 @(
    @{ f='dktd_p019.png'; x1=0.22; y1=0.21; x2=0.80; y2=0.41; cap='(a) Phân tích đối xứng 2 pha [2, tr. 19]' },
    @{ f='dktd_p019.png'; x1=0.37; y1=0.61; x2=0.77; y2=0.85; cap='(b) Sơ đồ thay thế Pha A & Pha B mang tụ C [2, tr. 19]' }
) 760 500

# 17. Hình 4.3: Ảnh hưởng điện trở rôto r'_2 ([1, Hình 21-3, tr. 321])
Save-Single 'fig4_3_rotor_res.png' 'mdt1_p314.png' 0.62 0.26 0.86 0.415

# 18. Hình 4.4: Giản đồ năng lượng ĐC KĐB ([1, Hình 16-7, tr. 243])
Save-Single 'fig4_4_energy_flow.png' 'mdt1_p236.png' 0.16 0.59 0.72 0.805

# 19. Hình 4.5: Rôto cốc rỗng & đặc tính chống tự quay AC ServoMotor ([3, Hình 3.14 & 3.15, tr. 49–50])
Save-Grid 'fig4_5_ac_servo.png' 2 @(
    @{ f='ntt_p050.png'; x1=0.18; y1=0.61; x2=0.88; y2=0.79; cap='(a) Rôto cốc rỗng (Hình 3.14 [3, tr. 49])' },
    @{ f='ntt_p051.png'; x1=0.25; y1=0.09; x2=0.85; y2=0.45; cap='(b) Đặc tính chống tự quay (Hình 3.15 [3, tr. 50])' }
) 760 540

# 20. Hình 5.1: Đấu ĐC 3 pha sang lưới 1 pha ([1, Hình 21-9, tr. 325])
Save-Single 'fig5_1_3ph_to_1ph.png' 'mdt1_p318.png' 0.50 0.57 0.84 0.82

# 21. Hình 5.2: Ảnh cấu tạo nguyên bản từ giáo trình các họ động cơ điều khiển EE7215 ([2], [3], [4])
Save-Grid 'fig5_2_compare_motors_orig.png' 4 @(
    @{ f='dktd_p013.png';   x1=0.33; y1=0.66; x2=0.73; y2=0.85; cap='1. ĐC IM 1 pha [2, tr. 13]' },
    @{ f='ntt_p074.png';    x1=0.35; y1=0.08; x2=0.74; y2=0.26; cap='2. ĐC Bước [3, Hình 4.20]' },
    @{ f='ee4205_p025.png'; x1=0.52; y1=0.11; x2=0.92; y2=0.31; cap='3. DC Servo [4, tr. 48]' },
    @{ f='dktd_p030.png';   x1=0.31; y1=0.66; x2=0.74; y2=0.84; cap='4. ĐC BLDC [2, slide 60]' },
    @{ f='dktd_p024.png';   x1=0.22; y1=0.66; x2=0.81; y2=0.81; cap='5. PMSM IPM [2, sl. 48]' },
    @{ f='ee4205_p042.png'; x1=0.53; y1=0.32; x2=0.92; y2=0.53; cap='6. SRM & SynRM [4, tr. 82]' },
    @{ f='ntt_p062.png';    x1=0.27; y1=0.08; x2=0.81; y2=0.44; cap='7. ĐC Từ trễ [3, Hình 4.9]' },
    @{ f='ee4205_p045.png'; x1=0.13; y1=0.47; x2=0.47; y2=0.62; cap='8. Tuyến tính LSRM [4, tr. 87]' }
) 420 340

Write-Output ("Refined and cropped " + (Get-ChildItem $outDir -Filter '*.png').Count + " 100% original textbook figures!")
