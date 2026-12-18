# Reproducible 1-click Build & OpenXML Validator Script (Windows PowerShell 5.1, zero third-party deps)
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
    '_Toc_15'='4'; '_Lof_16'='4'; '_Toc_17'='5'; '_Lof_18'='5'; '_Toc_19'='6'; '_Lof_20'='6';
    '_Lof_21'='7'; '_Toc_22'='7'; '_Toc_23'='7'; '_Lof_24'='8'; '_Toc_25'='8'; '_Lof_26'='9';
    '_Toc_27'='9'; '_Toc_28'='9'; '_Lof_29'='10'; '_Toc_30'='10'; '_Lof_31'='11'; '_Lof_32'='11';
    '_Lot_33'='12'; '_Toc_34'='13'; '_Toc_35'='13'; '_Toc_36'='13'; '_Lot_37'='14'; '_Toc_38'='14';
    '_Lof_39'='15'; '_Toc_40'='15'; '_Toc_41'='15'; '_Toc_42'='16'; '_Lof_43'='17'; '_Toc_44'='17';
    '_Toc_45'='17'; '_Toc_46'='18'; '_Lof_47'='19'; '_Toc_48'='19'; '_Toc_49'='19'; '_Lof_50'='20';
    '_Toc_51'='20'; '_Lof_52'='21'; '_Lot_53'='21'; '_Toc_54'='22'; '_Toc_55'='22'; '_Toc_56'='22';
    '_Toc_57'='22'; '_Toc_58'='23'; '_Toc_59'='23'; '_Toc_60'='24'; '_Toc_61'='25'; '_Lof_62'='25';
    '_Lot_63'='26'; '_Toc_64'='26'; '_Toc_65'='26'; '_Toc_66'='27'; '_Lof_67'='29'; '_Lot_68'='29';
    '_Toc_69'='30'; '_Toc_70'='30'; '_Toc_71'='30'; '_Toc_72'='30'; '_Lof_73'='32'; '_Lof_74'='33';
    '_Toc_75'='33'; '_Toc_76'='33'; '_Toc_77'='34'; '_Lof_78'='36'; '_Lot_79'='36'; '_Toc_80'='37';
    '_Toc_81'='37'; '_Lof_82'='38'; '_Toc_83'='38'; '_Lof_84'='39'; '_Toc_85'='40'; '_Toc_86'='40';
    '_Toc_87'='40'; '_Lot_88'='40'; '_Toc_89'='40'; '_Lof_90'='41'; '_Toc_91'='41'; '_Toc_92'='41';
    '_Lof_93'='42'; '_Toc_94'='42'; '_Lot_95'='43'; '_Toc_96'='44'; '_Toc_97'='46'; '_Toc_98'='48';
    '_Toc_99'='49';
}
foreach ($k in $pairs.Keys) { $pm[$k] = $pairs[$k] }

[HaUIThesis.ThesisBuilder]::BuildAll($assetsDir, $docxOut, $htmlOut, $pm) | Out-Null
$errs = [HaUIThesis.DocxValidator]::Validate($docxOut)
if ($errs -ne 0) { throw "Validation failed with $errs errors!" }
Write-Output ("SUCCESS: Built and verified " + $docxOut)