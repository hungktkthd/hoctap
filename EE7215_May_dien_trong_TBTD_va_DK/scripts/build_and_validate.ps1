# Reproducible 1-click Build & OpenXML Validator Script — V7 (HaUI 14pt Form, Windows PowerShell 5.1, zero third-party deps)
# Usage: powershell -ExecutionPolicy Bypass -File .\build_and_validate.ps1

$ErrorActionPreference = 'Stop'
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir   = Split-Path -Parent $scriptDir
$assetsDir = Join-Path $rootDir 'assets'
$docxOut   = Join-Path $rootDir 'Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx'
$tmpDir    = Join-Path $env:TEMP 'ee7215_build_v7_tmp'
New-Item -ItemType Directory -Force -Path $tmpDir | Out-Null
$htmlOut   = Join-Path $tmpDir 'thesis_v7_preview.html'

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
    '_Toc_7'='9'; '_Toc_8'='9'; '_Toc_9'='10'; '_Lof_10'='10'; '_Toc_11'='10'; '_Lof_12'='11';
    '_Toc_13'='11'; '_Lof_14'='12'; '_Lof_15'='13'; '_Toc_16'='13'; '_Toc_17'='13'; '_Lof_18'='14';
    '_Toc_19'='14'; '_Toc_20'='14'; '_Toc_21'='14'; '_Toc_22'='15'; '_Lof_23'='16'; '_Lot_24'='16';
    '_Toc_25'='18'; '_Toc_26'='18'; '_Toc_27'='18'; '_Lot_28'='19'; '_Toc_29'='19'; '_Toc_30'='19';
    '_Toc_31'='19'; '_Lof_32'='20'; '_Toc_33'='21'; '_Lof_34'='22'; '_Toc_35'='22'; '_Toc_36'='22';
    '_Lof_37'='23'; '_Toc_38'='23'; '_Lof_39'='24'; '_Toc_40'='24'; '_Toc_41'='24'; '_Lof_42'='25';
    '_Toc_43'='25'; '_Lot_44'='26'; '_Toc_45'='27'; '_Toc_46'='27'; '_Toc_47'='27'; '_Toc_48'='27';
    '_Toc_49'='28'; '_Toc_50'='28'; '_Toc_51'='29'; '_Toc_52'='30'; '_Lof_53'='30'; '_Lof_54'='31';
    '_Lot_55'='31'; '_Toc_56'='32'; '_Toc_57'='32'; '_Toc_58'='32'; '_Lof_59'='34'; '_Lot_60'='34';
    '_Toc_61'='35'; '_Toc_62'='35'; '_Toc_63'='35'; '_Toc_64'='35'; '_Lof_65'='37'; '_Lof_66'='38';
    '_Toc_67'='38'; '_Toc_68'='38'; '_Toc_69'='39'; '_Lof_70'='40'; '_Lot_71'='40'; '_Toc_72'='41';
    '_Toc_73'='41'; '_Lof_74'='42'; '_Toc_75'='42'; '_Lof_76'='43'; '_Toc_77'='44'; '_Toc_78'='44';
    '_Toc_79'='44'; '_Lot_80'='44'; '_Toc_81'='44'; '_Lof_82'='45'; '_Toc_83'='45'; '_Toc_84'='45';
    '_Lof_85'='46'; '_Toc_86'='46'; '_Lot_87'='47'; '_Toc_88'='48'; '_Toc_89'='50'; '_Toc_90'='52';
}
foreach ($k in $pairs.Keys) { $pm[$k] = $pairs[$k] }

[HaUIThesis.ThesisBuilder]::BuildAll($assetsDir, $docxOut, $htmlOut, $pm) | Out-Null
$errs = [HaUIThesis.DocxValidator]::Validate($docxOut)
if ($errs -ne 0) { throw "Validation failed with $errs errors!" }
Write-Output ("SUCCESS: Built and verified V7 " + $docxOut)
