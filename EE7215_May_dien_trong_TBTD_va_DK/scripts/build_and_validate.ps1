# Reproducible 1-click Build & OpenXML Validator Script — V11 (61 pages, concise Mở đầu, clean [1]-[4] refs, Chapter 6)
# Usage: powershell -ExecutionPolicy Bypass -File .\build_and_validate.ps1

$ErrorActionPreference = 'Stop'
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir   = Split-Path -Parent $scriptDir
$assetsDir = Join-Path $rootDir 'assets'
$docxOut   = Join-Path $rootDir 'Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx'
$tmpDir    = Join-Path $env:TEMP 'ee7215_build_v11_tmp'
New-Item -ItemType Directory -Force -Path $tmpDir | Out-Null
$htmlOut   = Join-Path $tmpDir 'thesis_v11_preview.html'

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
    '_Toc_1'='2'; '_Toc_2'='5'; '_Toc_3'='7'; '_Toc_4'='8'; '_Toc_5'='9'; '_Toc_6'='9';
    '_Toc_7'='9'; '_Toc_8'='9'; '_Toc_9'='10'; '_Lof_10'='10'; '_Lof_11'='11'; '_Toc_12'='11';
    '_Lof_13'='12'; '_Lof_14'='12'; '_Toc_15'='12'; '_Lof_16'='13'; '_Lof_17'='13'; '_Lof_18'='14';
    '_Toc_19'='14'; '_Toc_20'='14'; '_Lof_21'='15'; '_Lof_22'='15'; '_Lof_23'='16'; '_Toc_24'='16';
    '_Toc_25'='16'; '_Toc_26'='16'; '_Toc_27'='17'; '_Lof_28'='18'; '_Lot_29'='18'; '_Toc_30'='20';
    '_Toc_31'='20'; '_Toc_32'='20'; '_Lot_33'='21'; '_Toc_34'='21'; '_Toc_35'='21'; '_Toc_36'='21';
    '_Lof_37'='22'; '_Lof_38'='23'; '_Toc_39'='23'; '_Lof_40'='24'; '_Toc_41'='24'; '_Toc_42'='24';
    '_Lof_43'='25'; '_Lof_44'='25'; '_Lof_45'='26'; '_Lof_46'='27'; '_Toc_47'='27'; '_Lof_48'='28';
    '_Toc_49'='28'; '_Toc_50'='28'; '_Lof_51'='30'; '_Toc_52'='30'; '_Lot_53'='31'; '_Toc_54'='32';
    '_Toc_55'='32'; '_Toc_56'='32'; '_Toc_57'='32'; '_Toc_58'='33'; '_Lof_59'='33'; '_Toc_60'='33';
    '_Lof_61'='34'; '_Lof_62'='35'; '_Lof_63'='35'; '_Toc_64'='35'; '_Lof_65'='36'; '_Lof_66'='36';
    '_Toc_67'='37'; '_Lot_68'='37'; '_Toc_69'='37'; '_Toc_70'='37'; '_Toc_71'='38'; '_Lof_72'='39';
    '_Lof_73'='40'; '_Lof_74'='40'; '_Lot_75'='41'; '_Toc_76'='42'; '_Toc_77'='42'; '_Toc_78'='42';
    '_Toc_79'='42'; '_Lof_80'='43'; '_Lof_81'='44'; '_Lof_82'='45'; '_Toc_83'='45'; '_Toc_84'='45';
    '_Toc_85'='46'; '_Lof_86'='47'; '_Lot_87'='47'; '_Toc_88'='48'; '_Toc_89'='48'; '_Toc_90'='48';
    '_Lof_91'='49'; '_Toc_92'='50'; '_Toc_93'='50'; '_Toc_94'='50'; '_Lot_95'='50'; '_Toc_96'='50';
    '_Lof_97'='51'; '_Toc_98'='52'; '_Toc_99'='52'; '_Lof_100'='52'; '_Toc_101'='53'; '_Lof_102'='53';
    '_Lof_103'='54'; '_Lof_104'='55'; '_Lot_105'='55'; '_Toc_106'='55'; '_Lof_107'='57'; '_Lof_108'='58';
    '_Toc_109'='59'; '_Toc_110'='59'; '_Toc_111'='60'; '_Toc_112'='61';
}
foreach ($k in $pairs.Keys) { $pm[$k] = $pairs[$k] }

[HaUIThesis.ThesisBuilder]::BuildAll($assetsDir, $docxOut, $htmlOut, $pm) | Out-Null
$errs = [HaUIThesis.DocxValidator]::Validate($docxOut)
if ($errs -ne 0) { throw "Validation failed with $errs errors!" }
Write-Output ("SUCCESS: Built and verified V11 " + $docxOut)
