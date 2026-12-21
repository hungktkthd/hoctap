# Reproducible 1-click Build & OpenXML Validator Script — V10 (HaUI 14pt Form, Zero-Clip + Sharpened 41 HD Figures, 35 OMML Eqs)
# Usage: powershell -ExecutionPolicy Bypass -File .\build_and_validate.ps1

$ErrorActionPreference = 'Stop'
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir   = Split-Path -Parent $scriptDir
$assetsDir = Join-Path $rootDir 'assets'
$docxOut   = Join-Path $rootDir 'Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx'
$tmpDir    = Join-Path $env:TEMP 'ee7215_build_v10_tmp'
New-Item -ItemType Directory -Force -Path $tmpDir | Out-Null
$htmlOut   = Join-Path $tmpDir 'thesis_v10_preview.html'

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
    '_Toc_1'='2'; '_Toc_2'='5'; '_Toc_3'='7'; '_Toc_4'='8'; '_Toc_5'='10'; '_Toc_6'='10';
    '_Toc_7'='10'; '_Toc_8'='10'; '_Toc_9'='11'; '_Lof_10'='11'; '_Lof_11'='12'; '_Toc_12'='12';
    '_Lof_13'='13'; '_Lof_14'='13'; '_Toc_15'='13'; '_Lof_16'='14'; '_Lof_17'='14'; '_Lof_18'='15';
    '_Toc_19'='15'; '_Toc_20'='15'; '_Lof_21'='16'; '_Lof_22'='17'; '_Lof_23'='17'; '_Toc_24'='17';
    '_Toc_25'='18'; '_Toc_26'='18'; '_Toc_27'='19'; '_Lof_28'='19'; '_Lot_29'='20'; '_Toc_30'='21';
    '_Toc_31'='21'; '_Toc_32'='21'; '_Lot_33'='22'; '_Toc_34'='22'; '_Toc_35'='22'; '_Toc_36'='22';
    '_Lof_37'='23'; '_Lof_38'='24'; '_Toc_39'='24'; '_Lof_40'='25'; '_Toc_41'='25'; '_Toc_42'='25';
    '_Lof_43'='26'; '_Lof_44'='27'; '_Lof_45'='27'; '_Lof_46'='29'; '_Toc_47'='29'; '_Lof_48'='30';
    '_Toc_49'='30'; '_Toc_50'='30'; '_Lof_51'='31'; '_Toc_52'='32'; '_Lot_53'='32'; '_Toc_54'='33';
    '_Toc_55'='33'; '_Toc_56'='33'; '_Toc_57'='33'; '_Toc_58'='34'; '_Lof_59'='34'; '_Toc_60'='34';
    '_Lof_61'='35'; '_Lof_62'='36'; '_Lof_63'='36'; '_Toc_64'='37'; '_Lof_65'='37'; '_Lof_66'='38';
    '_Toc_67'='38'; '_Lot_68'='38'; '_Toc_69'='39'; '_Toc_70'='39'; '_Toc_71'='39'; '_Lof_72'='40';
    '_Lof_73'='42'; '_Lof_74'='42'; '_Lot_75'='43'; '_Toc_76'='44'; '_Toc_77'='44'; '_Toc_78'='44';
    '_Toc_79'='44'; '_Lof_80'='45'; '_Lof_81'='46'; '_Lof_82'='47'; '_Toc_83'='47'; '_Toc_84'='47';
    '_Toc_85'='48'; '_Lof_86'='49'; '_Lot_87'='49'; '_Toc_88'='50'; '_Toc_89'='50'; '_Toc_90'='51';
    '_Lof_91'='51'; '_Toc_92'='52'; '_Toc_93'='52'; '_Toc_94'='52'; '_Lot_95'='52'; '_Toc_96'='53';
    '_Lof_97'='53'; '_Toc_98'='54'; '_Toc_99'='54'; '_Lof_100'='55'; '_Toc_101'='55'; '_Lof_102'='56';
    '_Lof_103'='56'; '_Lof_104'='57'; '_Lot_105'='57'; '_Toc_106'='57'; '_Lof_107'='59'; '_Lof_108'='60';
    '_Toc_109'='61'; '_Toc_110'='63';
}
foreach ($k in $pairs.Keys) { $pm[$k] = $pairs[$k] }

[HaUIThesis.ThesisBuilder]::BuildAll($assetsDir, $docxOut, $htmlOut, $pm) | Out-Null
$errs = [HaUIThesis.DocxValidator]::Validate($docxOut)
if ($errs -ne 0) { throw "Validation failed with $errs errors!" }
Write-Output ("SUCCESS: Built and verified V10 " + $docxOut)
