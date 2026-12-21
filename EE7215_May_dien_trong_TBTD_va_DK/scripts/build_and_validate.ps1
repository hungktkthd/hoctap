# Reproducible 1-click Build & OpenXML Validator Script — V8 (HaUI 14pt Form, IM 1 pha focus, 36 HD figures)
# Usage: powershell -ExecutionPolicy Bypass -File .\build_and_validate.ps1

$ErrorActionPreference = 'Stop'
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir   = Split-Path -Parent $scriptDir
$assetsDir = Join-Path $rootDir 'assets'
$docxOut   = Join-Path $rootDir 'Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx'
$tmpDir    = Join-Path $env:TEMP 'ee7215_build_v8_tmp'
New-Item -ItemType Directory -Force -Path $tmpDir | Out-Null
$htmlOut   = Join-Path $tmpDir 'thesis_v8_preview.html'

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
    '_Toc_1'='2'; '_Toc_2'='5'; '_Toc_3'='6'; '_Toc_4'='7'; '_Toc_5'='9'; '_Toc_6'='9';
    '_Toc_7'='9'; '_Toc_8'='9'; '_Toc_9'='10'; '_Lof_10'='10'; '_Lof_11'='11'; '_Toc_12'='11';
    '_Lof_13'='12'; '_Lof_14'='12'; '_Toc_15'='12'; '_Lof_16'='13'; '_Lof_17'='14'; '_Lof_18'='15';
    '_Toc_19'='15'; '_Toc_20'='15'; '_Lof_21'='16'; '_Lof_22'='16'; '_Lof_23'='17'; '_Toc_24'='17';
    '_Toc_25'='17'; '_Toc_26'='17'; '_Toc_27'='18'; '_Lof_28'='19'; '_Lot_29'='19'; '_Toc_30'='21';
    '_Toc_31'='21'; '_Toc_32'='21'; '_Lot_33'='22'; '_Toc_34'='22'; '_Toc_35'='22'; '_Toc_36'='22';
    '_Lof_37'='23'; '_Lof_38'='24'; '_Toc_39'='24'; '_Lof_40'='25'; '_Toc_41'='25'; '_Toc_42'='25';
    '_Lof_43'='27'; '_Lof_44'='28'; '_Lof_45'='29'; '_Toc_46'='29'; '_Lof_47'='30'; '_Toc_48'='30';
    '_Toc_49'='30'; '_Lof_50'='32'; '_Toc_51'='32'; '_Lot_52'='33'; '_Toc_53'='34'; '_Toc_54'='34';
    '_Toc_55'='34'; '_Toc_56'='34'; '_Toc_57'='35'; '_Lof_58'='35'; '_Toc_59'='36'; '_Lof_60'='36';
    '_Lof_61'='37'; '_Lof_62'='38'; '_Toc_63'='38'; '_Lof_64'='39'; '_Lof_65'='39'; '_Toc_66'='39';
    '_Lot_67'='40'; '_Toc_68'='40'; '_Toc_69'='40'; '_Toc_70'='41'; '_Lof_71'='42'; '_Lof_72'='43';
    '_Lof_73'='44'; '_Lot_74'='44'; '_Toc_75'='45'; '_Toc_76'='45'; '_Toc_77'='45'; '_Toc_78'='45';
    '_Lof_79'='46'; '_Lof_80'='48'; '_Lof_81'='48'; '_Toc_82'='49'; '_Toc_83'='49'; '_Toc_84'='50';
    '_Lof_85'='51'; '_Lot_86'='51'; '_Toc_87'='52'; '_Toc_88'='52'; '_Lof_89'='53'; '_Toc_90'='53';
    '_Lof_91'='54'; '_Lof_92'='55'; '_Toc_93'='56'; '_Toc_94'='56'; '_Toc_95'='56'; '_Lot_96'='56';
    '_Toc_97'='56'; '_Toc_98'='57'; '_Toc_99'='57'; '_Lof_100'='58'; '_Toc_101'='58'; '_Toc_102'='59';
    '_Toc_103'='59'; '_Toc_104'='59'; '_Lot_105'='60'; '_Toc_106'='61'; '_Toc_107'='63';
}
foreach ($k in $pairs.Keys) { $pm[$k] = $pairs[$k] }

[HaUIThesis.ThesisBuilder]::BuildAll($assetsDir, $docxOut, $htmlOut, $pm) | Out-Null
$errs = [HaUIThesis.DocxValidator]::Validate($docxOut)
if ($errs -ne 0) { throw "Validation failed with $errs errors!" }
Write-Output ("SUCCESS: Built and verified V8 " + $docxOut)
