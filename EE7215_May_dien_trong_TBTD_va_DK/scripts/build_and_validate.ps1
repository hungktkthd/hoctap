# Reproducible 1-click Build & OpenXML Validator Script — V6 (Windows PowerShell 5.1, zero third-party deps)
# Usage: powershell -ExecutionPolicy Bypass -File .\build_and_validate.ps1

$ErrorActionPreference = 'Stop'
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir   = Split-Path -Parent $scriptDir
$assetsDir = Join-Path $rootDir 'assets'
$docxOut   = Join-Path $rootDir 'Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx'
$tmpDir    = Join-Path $env:TEMP 'ee7215_build_tmp'
New-Item -ItemType Directory -Force -Path $tmpDir | Out-Null
$htmlOut   = Join-Path $tmpDir 'thesis_preview.html'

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
    '_Toc_1'='i'; '_Toc_2'='ii'; '_Toc_3'='iii'; '_Toc_4'='iv'; '_Toc_5'='vii'; '_Toc_8'='ix';
    '_Toc_9'='x'; '_Toc_10'='1'; '_Toc_11'='3'; '_Toc_12'='3'; '_Toc_13'='3'; '_Toc_14'='3';
    '_Toc_15'='4'; '_Lof_16'='4'; '_Toc_17'='4'; '_Lof_18'='5'; '_Toc_19'='5'; '_Lof_20'='6';
    '_Lof_21'='7'; '_Toc_22'='7'; '_Toc_23'='7'; '_Lof_24'='8'; '_Toc_25'='8'; '_Toc_26'='8';
    '_Toc_27'='8'; '_Toc_28'='9'; '_Lof_29'='10'; '_Lot_30'='10'; '_Toc_31'='12'; '_Toc_32'='12';
    '_Toc_33'='12'; '_Lot_34'='13'; '_Toc_35'='13'; '_Toc_36'='13'; '_Toc_37'='13'; '_Lof_38'='14';
    '_Toc_39'='14'; '_Lof_40'='15'; '_Toc_41'='16'; '_Toc_42'='16'; '_Lof_43'='17'; '_Toc_44'='17';
    '_Lof_45'='18'; '_Toc_46'='18'; '_Toc_47'='18'; '_Lof_48'='19'; '_Toc_49'='19'; '_Lot_50'='19';
    '_Toc_51'='21'; '_Toc_52'='21'; '_Toc_53'='21'; '_Toc_54'='21'; '_Toc_55'='22'; '_Toc_56'='22';
    '_Toc_57'='23'; '_Toc_58'='24'; '_Lof_59'='24'; '_Lof_60'='25'; '_Lot_61'='25'; '_Toc_62'='26';
    '_Toc_63'='26'; '_Toc_64'='26'; '_Lof_65'='28'; '_Lot_66'='28'; '_Toc_67'='29'; '_Toc_68'='29';
    '_Toc_69'='29'; '_Toc_70'='29'; '_Lof_71'='31'; '_Lof_72'='32'; '_Toc_73'='32'; '_Toc_74'='32';
    '_Toc_75'='33'; '_Lof_76'='34'; '_Lot_77'='34'; '_Toc_78'='35'; '_Toc_79'='35'; '_Lof_80'='36';
    '_Toc_81'='36'; '_Lof_82'='37'; '_Toc_83'='38'; '_Toc_84'='38'; '_Toc_85'='38'; '_Lot_86'='38';
    '_Toc_87'='38'; '_Lof_88'='39'; '_Toc_89'='39'; '_Toc_90'='39'; '_Lof_91'='40'; '_Toc_92'='40';
    '_Lot_93'='41'; '_Toc_94'='42'; '_Toc_95'='44'; '_Toc_96'='46'; '_Toc_97'='47';
}
foreach ($k in $pairs.Keys) { $pm[$k] = $pairs[$k] }

[HaUIThesis.ThesisBuilder]::BuildAll($assetsDir, $docxOut, $htmlOut, $pm) | Out-Null
$errs = [HaUIThesis.DocxValidator]::Validate($docxOut)
if ($errs -ne 0) { throw "Validation failed with $errs errors!" }
Write-Output ("SUCCESS: Built and verified V6 " + $docxOut)
