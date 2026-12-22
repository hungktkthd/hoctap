# Reproducible 1-click Build & OpenXML Validator Script — V12 (52 pages, Bìa -> Mở đầu -> Mục lục -> DMHA -> DMBB, pure IM 1 pha, Ch.4.4 Ứng dụng, Ch.5 Kết luận)
# Usage: powershell -ExecutionPolicy Bypass -File .\build_and_validate.ps1

$ErrorActionPreference = 'Stop'
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir   = Split-Path -Parent $scriptDir
$assetsDir = Join-Path $rootDir 'assets'
$docxOut   = Join-Path $rootDir 'Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx'
$tmpDir    = Join-Path $env:TEMP 'ee7215_build_v12_tmp'
New-Item -ItemType Directory -Force -Path $tmpDir | Out-Null
$htmlOut   = Join-Path $tmpDir 'thesis_v12_preview.html'

Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
Add-Type -AssemblyName System.Xml

Add-Type -Path @(
    (Join-Path $scriptDir 'DocxOoxmlEngine.cs'),
    (Join-Path $scriptDir 'ThesisContentPart1.cs'),
    (Join-Path $scriptDir 'ThesisContentPart2.cs'),
    (Join-Path $scriptDir 'ValidateDocx.cs')
) -ReferencedAssemblies @('System.Drawing.dll', 'System.IO.Compression.dll', 'System.IO.Compression.FileSystem.dll', 'System.Xml.dll')

$pm = New-Object 'System.Collections.Generic.Dictionary[string,string]'
$pairs = @{
    '_Toc_1'='2'; '_Toc_2'='3'; '_Toc_3'='5'; '_Toc_4'='6'; '_Toc_5'='7'; '_Toc_6'='7';
    '_Toc_7'='7'; '_Toc_8'='7'; '_Toc_9'='8'; '_Lof_10'='8'; '_Lof_11'='9'; '_Toc_12'='9';
    '_Lof_13'='10'; '_Lof_14'='10'; '_Toc_15'='10'; '_Lof_16'='11'; '_Lof_17'='11'; '_Lof_18'='12';
    '_Toc_19'='12'; '_Toc_20'='12'; '_Lof_21'='13'; '_Lof_22'='13'; '_Lof_23'='14'; '_Toc_24'='14';
    '_Toc_25'='14'; '_Toc_26'='14'; '_Toc_27'='15'; '_Lof_28'='16'; '_Lot_29'='16'; '_Toc_30'='18';
    '_Toc_31'='18'; '_Toc_32'='18'; '_Lot_33'='19'; '_Toc_34'='19'; '_Toc_35'='19'; '_Toc_36'='19';
    '_Lof_37'='20'; '_Lof_38'='21'; '_Toc_39'='21'; '_Lof_40'='22'; '_Toc_41'='22'; '_Toc_42'='22';
    '_Lof_43'='23'; '_Lof_44'='23'; '_Lof_45'='24'; '_Lof_46'='25'; '_Toc_47'='25'; '_Lof_48'='26';
    '_Toc_49'='26'; '_Toc_50'='26'; '_Lof_51'='28'; '_Toc_52'='28'; '_Lot_53'='29'; '_Toc_54'='30';
    '_Toc_55'='30'; '_Toc_56'='30'; '_Toc_57'='30'; '_Toc_58'='31'; '_Lof_59'='31'; '_Toc_60'='31';
    '_Lof_61'='32'; '_Lof_62'='33'; '_Lof_63'='33'; '_Toc_64'='33'; '_Lof_65'='34'; '_Lof_66'='34';
    '_Toc_67'='35'; '_Lot_68'='35'; '_Toc_69'='35'; '_Toc_70'='35'; '_Toc_71'='36'; '_Lof_72'='37';
    '_Lof_73'='38'; '_Lof_74'='38'; '_Lot_75'='39'; '_Toc_76'='40'; '_Toc_77'='40'; '_Toc_78'='40';
    '_Toc_79'='40'; '_Lof_80'='41'; '_Lof_81'='42'; '_Lof_82'='43'; '_Toc_83'='43'; '_Toc_84'='43';
    '_Toc_85'='44'; '_Lof_86'='45'; '_Lot_87'='45'; '_Toc_88'='46'; '_Toc_89'='46'; '_Toc_90'='46';
    '_Lof_91'='47'; '_Toc_92'='47'; '_Toc_93'='47'; '_Lot_94'='48'; '_Toc_95'='48'; '_Lof_96'='49';
    '_Toc_97'='50'; '_Toc_98'='50'; '_Toc_99'='50'; '_Toc_100'='52';
}
foreach ($k in $pairs.Keys) { $pm[$k] = $pairs[$k] }

[HaUIThesis.ThesisBuilder]::BuildAll($assetsDir, $docxOut, $htmlOut, $pm) | Out-Null
$errs = [HaUIThesis.DocxValidator]::Validate($docxOut)
if ($errs -ne 0) { throw "Validation failed with $errs errors!" }
Write-Output ("SUCCESS: Built and verified V12 " + $docxOut)
