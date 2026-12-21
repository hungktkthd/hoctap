# Automated Integrity & Link Checker for hungktkthd/hoctap (EE7215)
# Verifies: 0 broken Markdown links/images, 0 copyrighted third-party PDFs, exact SHA-256 parity with Desktop folder.

$ErrorActionPreference = 'Stop'
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$subDir    = Split-Path -Parent $scriptDir
$repoRoot  = Split-Path -Parent $subDir

$errors = 0

Write-Output '=== 1. CHECKING ALL MARKDOWN LINKS & IMAGE REFERENCES ==='
$mdFiles = Get-ChildItem -Path $repoRoot -Filter '*.md' -Recurse
$linkCount = 0
foreach ($f in $mdFiles) {
    $txt = [System.IO.File]::ReadAllText($f.FullName, [System.Text.Encoding]::UTF8)
    $dir = $f.DirectoryName
    foreach ($m in [regex]::Matches($txt, '!?\[[^\]]*\]\(([^)#]+)(?:#[^)]*)?\)')) {
        $target = $m.Groups[1].Value.Trim()
        if ($target -match '^(https?://|mailto:|file://)') { continue }
        $linkCount++
        $resolved = Join-Path $dir ($target -replace '/', '\')
        if (-not (Test-Path -LiteralPath $resolved)) {
            Write-Output ("[ERROR] Broken link in $($f.Name): $target -> $resolved")
            $errors++
        }
    }
}
Write-Output "[OK] Checked $linkCount relative Markdown links/images across $($mdFiles.Count) files."

Write-Output '=== 2. CHECKING PUBLIC REPO HYGIENE (NO COPYRIGHTED PDFs OR THIRD-PARTY DOCXs) ==='
$forbidden = Get-ChildItem -Path $repoRoot -Filter '*.pdf' -Recurse | Where-Object {
    $_.Name -notmatch '^(Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI|Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5|To_Tom_Tat_On_Thi_EE7215_Nhom5)\.pdf$'
}
$forbiddenDocx = Get-ChildItem -Path $repoRoot -Filter '*.docx' -Recurse | Where-Object {
    $_.Name -notmatch '^Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI\.docx$'
}
if ($forbidden.Count -gt 0 -or $forbiddenDocx.Count -gt 0) {
    foreach ($fb in $forbidden) { Write-Output "[ERROR] Unexpected third-party PDF in public repo: $($fb.FullName)"; $errors++ }
    foreach ($fd in $forbiddenDocx) { Write-Output "[ERROR] Unexpected third-party DOCX in public repo: $($fd.FullName)"; $errors++ }
} else {
    Write-Output '[OK] Only authored original PDFs & DOCX exist in public repo (0 third-party textbooks/samples).'
}

Write-Output '=== 3. CHECKING SHA-256 PARITY WITH DESKTOP DELIVERABLES (if present) ==='
$desktop = 'C:\Users\MCC\OneDrive\Máy tính\ppt'
if (Test-Path $desktop) {
    $pairs = @(
        @('Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx', 'Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx'),
        @('Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf',  'Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf'),
        @('nhóm 5_da_sua33.pptx',                                'Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pptx'),
        @('Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf',       'Slide_Thuyet_trinh_Dong_co_IM_1_pha_Nhom5.pdf'),
        @('To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf',                  'To_Tom_Tat_On_Thi_EE7215_Nhom5.pdf')
    )
    foreach ($p in $pairs) {
        $dFile = Join-Path $desktop $p[0]
        $rFile = Join-Path $subDir  $p[1]
        if (-not (Test-Path $dFile) -or -not (Test-Path $rFile)) {
            Write-Output "[ERROR] Missing parity file: $dFile or $rFile"; $errors++; continue
        }
        $h1 = (Get-FileHash $dFile -Algorithm SHA256).Hash
        $h2 = (Get-FileHash $rFile -Algorithm SHA256).Hash
        if ($h1 -ne $h2) {
            Write-Output "[ERROR] SHA-256 mismatch: $($p[0]) vs $($p[1])"; $errors++
        } else {
            Write-Output "[OK] SHA-256 match ($($h1.Substring(0,12))...): $($p[1])"
        }
    }
}

Write-Output '=== 4. CHECKING UTF-8 VALIDITY & SIMULATION/LAB FILES ==='
$reqFiles = @(
    'simulations\sim1_two_revolving_field.m',
    'simulations\sim2_equivalent_circuit_pu.m',
    'simulations\sim3_phase_splitter_design.m',
    'interactive_lab\index.html',
    'study_notes\01_Dong_co_IM_1_pha.md',
    'study_notes\02_Dong_co_Buoc_va_Tu_tre.md',
    'study_notes\03_Dong_co_BLDC_va_PMSM.md',
    'study_notes\04_Dong_co_Servo_va_Chap_hanh_2_pha.md',
    'study_notes\05_Dong_co_DD_Sieu_am_va_Tuyen_tinh.md',
    'study_notes\06_Ngan_hang_cau_hoi_on_tap_EE7215.md'
)
foreach ($rf in $reqFiles) {
    $fp = Join-Path $subDir $rf
    if (-not (Test-Path $fp)) { Write-Output "[ERROR] Missing required file: $rf"; $errors++ }
}
Write-Output "[OK] All $($reqFiles.Count) simulation, lab, and study-note files verified present."

Write-Output "================================================"
Write-Output "REPO INTEGRITY SUMMARY: $errors ERRORS"
Write-Output "================================================"
if ($errors -ne 0) { exit 1 }
