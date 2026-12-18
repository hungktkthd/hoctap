$ErrorActionPreference = 'Stop'

$scratch = 'C:\Users\MCC\.gemini\antigravity\brain\a61781f5-9ca1-4f98-84bc-13d1e023fdf3\scratch'
$figsDir = Join-Path $scratch 'v6_orig_figs'
$v6Dir   = Join-Path $scratch 'v6_build'
New-Item -ItemType Directory -Force -Path $v6Dir | Out-Null

$edge = 'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe'

Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
Add-Type -AssemblyName System.Xml

Add-Type -Path @(
    (Join-Path $scratch 'DocxOoxmlEngine.cs'),
    (Join-Path $scratch 'ThesisContentPart1.cs'),
    (Join-Path $scratch 'ThesisContentPart2.cs'),
    (Join-Path $scratch 'ValidateDocx.cs'),
    (Join-Path $scratch 'SimplePdfMerger.cs')
) -ReferencedAssemblies @('System.Drawing.dll', 'System.IO.Compression.dll', 'System.IO.Compression.FileSystem.dll', 'System.Xml.dll')

# Helper C# class to read exact page index of each https://bm.local/<id> URI annotation from a Chromium PDF
$probeCs = @"
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

public static class PdfBookmarkProbe
{
    public static Dictionary<string, int> ExtractPages(string pdfPath, out int totalPages)
    {
        var enc = Encoding.GetEncoding("ISO-8859-1");
        string txt = enc.GetString(File.ReadAllBytes(pdfPath));
        var bodies = new Dictionary<int, string>();
        var mObjs = Regex.Matches(txt, @"(?:^|\r|\n)(\d+)\s+0\s+obj\b(.*?)\bendobj\b", RegexOptions.Singleline);
        foreach (Match m in mObjs)
            bodies[int.Parse(m.Groups[1].Value)] = m.Groups[2].Value;

        int rootPagesId = -1;
        foreach (var kv in bodies)
        {
            if (Regex.IsMatch(kv.Value, @"/Type\s*/Catalog\b"))
            {
                var mp = Regex.Match(kv.Value, @"/Pages\s+(\d+)\s+0\s+R");
                if (mp.Success) { rootPagesId = int.Parse(mp.Groups[1].Value); break; }
            }
        }
        var pageOrder = new List<int>();
        Action<int> walk = null;
        walk = (id) => {
            if (!bodies.ContainsKey(id)) return;
            string b = bodies[id];
            if (Regex.IsMatch(b, @"/Type\s*/Pages\b"))
            {
                var mk = Regex.Match(b, @"/Kids\s*\[(.*?)\]", RegexOptions.Singleline);
                if (mk.Success)
                    foreach (Match r in Regex.Matches(mk.Groups[1].Value, @"(\d+)\s+0\s+R"))
                        walk(int.Parse(r.Groups[1].Value));
            }
            else if (Regex.IsMatch(b, @"/Type\s*/Page\b"))
            {
                pageOrder.Add(id);
            }
        };
        if (rootPagesId > 0) walk(rootPagesId);
        totalPages = pageOrder.Count;

        var result = new Dictionary<string, int>();
        for (int idx = 0; idx < pageOrder.Count; idx++)
        {
            int pid = pageOrder[idx];
            string pb = bodies[pid];
            var ma = Regex.Match(pb, @"/Annots\s*\[(.*?)\]", RegexOptions.Singleline);
            if (!ma.Success) continue;
            foreach (Match ar in Regex.Matches(ma.Groups[1].Value, @"(\d+)\s+0\s+R"))
            {
                int aid = int.Parse(ar.Groups[1].Value);
                if (!bodies.ContainsKey(aid)) continue;
                string ab = bodies[aid];
                var mu = Regex.Match(ab, @"https://bm\.local/([A-Za-z0-9_]+)");
                if (mu.Success)
                {
                    string bm = mu.Groups[1].Value;
                    if (!result.ContainsKey(bm)) result[bm] = idx + 1;
                }
            }
        }
        return result;
    }

    public static string ToRoman(int num)
    {
        string[] syms = { "m","cm","d","cd","c","xc","l","xl","x","ix","v","iv","i" };
        int[] vals = { 1000,900,500,400,100,90,50,40,10,9,5,4,1 };
        var sb = new StringBuilder();
        for (int i = 0; i < vals.Length; i++)
            while (num >= vals[i]) { sb.Append(syms[i]); num -= vals[i]; }
        return sb.ToString();
    }
}
"@
Add-Type -TypeDefinition $probeCs

function Split-ThesisHtml([string]$fullHtmlPath, [string]$outPrefix, [bool]$injectProbeLinks) {
    $html = [System.IO.File]::ReadAllText($fullHtmlPath, [System.Text.Encoding]::UTF8)
    $iFront = $html.IndexOf('<div class="sec-front">')
    $iMain  = $html.IndexOf('<div class="sec-main">')
    $iEnd   = $html.LastIndexOf('</body>')
    if ($iFront -lt 0 -or $iMain -lt 0 -or $iEnd -lt 0) { throw "Cannot locate sections in $fullHtmlPath" }

    $headEnd = $html.IndexOf('<body>') + 6
    $head = $html.Substring(0, $headEnd)
    $coverBody = $html.Substring($headEnd, $iFront - $headEnd)
    $frontBody = $html.Substring($iFront, $iMain - $iFront)
    $mainBody  = $html.Substring($iMain, $iEnd - $iMain)
    $tail = "`n</body></html>"

    $headClean = $head -replace '\.sec-front\s*\{[^}]*\}', '.sec-front { }'
    $headClean = $headClean -replace '\.sec-main\s*\{[^}]*\}', '.sec-main { }'

    $cssCover = "<style>@page { size: A4; margin: 1.5cm; @top-center { content: none; } @bottom-center { content: none; } } .cover-wrap { page: auto !important; }</style>"
    $cssFront = "<style>@page { size: A4; margin: 3.0cm 2.0cm 3.5cm 3.5cm; @top-center { content: counter(page, lower-roman); font-family: 'Times New Roman', serif; font-size: 13pt; color: #000; vertical-align: bottom; padding-bottom: 6pt; } @bottom-center { content: none; } } [data-bm] { position: relative; }</style>"
    $cssMain  = "<style>@page { size: A4; margin: 3.0cm 2.0cm 3.5cm 3.5cm; @top-center { content: counter(page, decimal); font-family: 'Times New Roman', serif; font-size: 13pt; color: #000; vertical-align: bottom; padding-bottom: 6pt; } @bottom-center { content: none; } } [data-bm] { position: relative; }</style>"

    if ($injectProbeLinks) {
        $rx = [regex]'(<[a-z0-9]+[^>]*data-bm="([A-Za-z0-9_]+)"[^>]*>)'
        $frontBody = $rx.Replace($frontBody, '$1<a href="https://bm.local/$2" style="position:absolute;top:0;left:0;font-size:1pt;color:#ffffff;text-decoration:none;">x</a>')
        $mainBody  = $rx.Replace($mainBody,  '$1<a href="https://bm.local/$2" style="position:absolute;top:0;left:0;font-size:1pt;color:#ffffff;text-decoration:none;">x</a>')
    }

    $p1 = "${outPrefix}_p1_cover.html"
    $p2 = "${outPrefix}_p2_front.html"
    $p3 = "${outPrefix}_p3_main.html"
    [System.IO.File]::WriteAllText($p1, ($headClean -replace '</head>', "$cssCover</head>") + $coverBody + $tail, [System.Text.Encoding]::UTF8)
    [System.IO.File]::WriteAllText($p2, ($headClean -replace '</head>', "$cssFront</head>") + $frontBody + $tail, [System.Text.Encoding]::UTF8)
    [System.IO.File]::WriteAllText($p3, ($headClean -replace '</head>', "$cssMain</head>")  + $mainBody  + $tail, [System.Text.Encoding]::UTF8)
    return @($p1, $p2, $p3)
}

function Print-EdgePdf([string]$htmlPath, [string]$pdfPath, [string]$udName) {
    $ud = Join-Path $v6Dir $udName
    if (Test-Path $pdfPath) { Remove-Item $pdfPath -Force }
    $uri = ([System.Uri]$htmlPath).AbsoluteUri
    $argsList = @('--headless=new', '--disable-gpu', '--no-sandbox', '--no-pdf-header-footer', "--user-data-dir=`"$ud`"", "--print-to-pdf=`"$pdfPath`"", "`"$uri`"")
    Start-Process -FilePath $edge -ArgumentList $argsList -Wait -WindowStyle Hidden
    if (-not (Test-Path $pdfPath)) { throw "Edge failed to render $pdfPath" }
}

Write-Output '=== PASS 1: Build draft V6 & extract exact bookmark page map ==='
$p1Docx = Join-Path $v6Dir 'v6_pass1.docx'
$p1Html = Join-Path $v6Dir 'v6_pass1.html'
[HaUIThesis.ThesisBuilder]::BuildAll($figsDir, $p1Docx, $p1Html, $null) | Out-Null

$probeHtmls = Split-ThesisHtml $p1Html (Join-Path $v6Dir 'probe') $true
$probeFrontPdf = Join-Path $v6Dir 'probe_front.pdf'
$probeMainPdf  = Join-Path $v6Dir 'probe_main.pdf'
Print-EdgePdf $probeHtmls[1] $probeFrontPdf 'ud_pf'
Print-EdgePdf $probeHtmls[2] $probeMainPdf  'ud_pm'

$frontCount = 0
$mainCount  = 0
$frontMap = [PdfBookmarkProbe]::ExtractPages($probeFrontPdf, [ref]$frontCount)
$mainMap  = [PdfBookmarkProbe]::ExtractPages($probeMainPdf,  [ref]$mainCount)
Write-Output ("Pass 1 probe: Front = $frontCount pages ($($frontMap.Count) bms), Main = $mainCount pages ($($mainMap.Count) bms)")
if ($frontMap.Count -lt 4 -or $mainMap.Count -lt 60) { throw "Bookmark probe extracted too few entries!" }

$pm = New-Object 'System.Collections.Generic.Dictionary[string,string]'
foreach ($kv in $frontMap.GetEnumerator()) { $pm[$kv.Key] = [PdfBookmarkProbe]::ToRoman($kv.Value) }
foreach ($kv in $mainMap.GetEnumerator())  { $pm[$kv.Key] = $kv.Value.ToString() }

for ($iter = 2; $iter -le 3; $iter++) {
    Write-Output "=== PASS ${iter}: Build exact-paged V6 DOCX & verify convergence ==="
    $finalDocx = Join-Path $v6Dir 'Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx'
    $finalHtml = Join-Path $v6Dir 'v6_final.html'
    [HaUIThesis.ThesisBuilder]::BuildAll($figsDir, $finalDocx, $finalHtml, $pm) | Out-Null

    $probe2Htmls = Split-ThesisHtml $finalHtml (Join-Path $v6Dir "probe_i$iter") $true
    $pf2 = Join-Path $v6Dir "probe_front_i$iter.pdf"
    $pm2 = Join-Path $v6Dir "probe_main_i$iter.pdf"
    Print-EdgePdf $probe2Htmls[1] $pf2 "ud_pf_$iter"
    Print-EdgePdf $probe2Htmls[2] $pm2 "ud_pm_$iter"

    $fc2 = 0; $mc2 = 0
    $fm2 = [PdfBookmarkProbe]::ExtractPages($pf2, [ref]$fc2)
    $mm2 = [PdfBookmarkProbe]::ExtractPages($pm2, [ref]$mc2)
    $pmNew = New-Object 'System.Collections.Generic.Dictionary[string,string]'
    foreach ($kv in $fm2.GetEnumerator()) { $pmNew[$kv.Key] = [PdfBookmarkProbe]::ToRoman($kv.Value) }
    foreach ($kv in $mm2.GetEnumerator()) { $pmNew[$kv.Key] = $kv.Value.ToString() }

    $diffs = 0
    foreach ($k in $pmNew.Keys) {
        if (-not $pm.ContainsKey($k) -or $pm[$k] -ne $pmNew[$k]) { $diffs++ }
    }
    Write-Output ("Pass $iter convergence check: Front=$fc2, Main=$mc2, pageMap diffs=$diffs")
    $pm = $pmNew
    if ($diffs -eq 0) { break }
}

Write-Output '=== FINAL CLEAN PDF MERGE (no probe links) ==='
$cleanHtmls = Split-ThesisHtml $finalHtml (Join-Path $v6Dir 'clean') $false
$pdf1 = Join-Path $v6Dir 'clean_p1_cover.pdf'
$pdf2 = Join-Path $v6Dir 'clean_p2_front.pdf'
$pdf3 = Join-Path $v6Dir 'clean_p3_main.pdf'
Print-EdgePdf $cleanHtmls[0] $pdf1 'ud_c1'
Print-EdgePdf $cleanHtmls[1] $pdf2 'ud_c2'
Print-EdgePdf $cleanHtmls[2] $pdf3 'ud_c3'

$finalPdf = Join-Path $v6Dir 'Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf'
[SimplePdfMerger]::Merge(@($pdf1, $pdf2, $pdf3), $finalPdf)

$c1 = 0; $c2 = 0; $c3 = 0
[void][PdfBookmarkProbe]::ExtractPages($pdf1, [ref]$c1)
[void][PdfBookmarkProbe]::ExtractPages($pdf2, [ref]$c2)
[void][PdfBookmarkProbe]::ExtractPages($pdf3, [ref]$c3)
Write-Output ("Clean PDF page breakdown: Cover=$c1, Front=$c2, Main=$c3, Total=$($c1+$c2+$c3)")
if ($c1 -ne 2) { throw "Cover PDF must be 2 pages, got $c1" }
if ($c2 -ne $fc2 -or $c3 -ne $mc2) { throw "Clean vs Probe page mismatch! Probe=($fc2,$mc2) vs Clean=($c2,$c3)" }

$sbMap = New-Object System.Text.StringBuilder
$orderedKeys = $pm.Keys | Sort-Object { [int](($_ -split '_')[-1]) }
foreach ($k in $orderedKeys) {
    [void]$sbMap.AppendLine("'$k'='$($pm[$k])';")
}
[System.IO.File]::WriteAllText((Join-Path $v6Dir 'exact_pagemap_v6.txt'), $sbMap.ToString(), [System.Text.Encoding]::UTF8)

Write-Output '=== VALIDATING V6 DOCX ==='
$errs = [HaUIThesis.DocxValidator]::Validate($finalDocx)
Write-Output ("ValidateDocx errors: $errs")
if ($errs -ne 0) { throw "DOCX validation failed with $errs errors!" }
Write-Output ("V6 DOCX: {0:N1} KB | V6 PDF: {1:N1} KB" -f ((Get-Item $finalDocx).Length/1KB), ((Get-Item $finalPdf).Length/1KB))
