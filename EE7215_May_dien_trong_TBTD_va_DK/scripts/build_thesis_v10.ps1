# Full 2-Pass Convergent Build Script — V10 (HaUI 14pt Form, 100% Textbook Verified, 41 HD single figures, 35 OMML eqs)
# Usage: powershell -ExecutionPolicy Bypass -File .\build_thesis_v10.ps1

$ErrorActionPreference = 'Stop'
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir   = Split-Path -Parent $scriptDir
$figsDir   = Join-Path $rootDir 'assets'
$tmpDir    = Join-Path $env:TEMP 'ee7215_v10_full_build'
New-Item -ItemType Directory -Force -Path $tmpDir | Out-Null

$edge = 'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe'
if (-not (Test-Path $edge)) { $edge = 'C:\Program Files\Microsoft\Edge\Application\msedge.exe' }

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

$probeCs = @"
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

public static class PdfBookmarkProbeV10Repo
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
}
"@
Add-Type -TypeDefinition $probeCs

function Prepare-UnifiedHtmlV10([string]$fullHtmlPath, [string]$outHtmlPath, [bool]$injectProbeLinks) {
    $html = [System.IO.File]::ReadAllText($fullHtmlPath, [System.Text.Encoding]::UTF8)
    $cssOverride = @"
<style>
  @page {
    size: A4 portrait;
    margin: 2.5cm 2.0cm 2.0cm 3.5cm;
    @top-center {
      content: counter(page);
      font-family: 'Times New Roman', serif;
      font-size: 13pt;
      color: #000;
      vertical-align: bottom;
      padding-bottom: 6pt;
    }
    @bottom-center { content: none; }
  }
  @page :first {
    size: A4 portrait;
    margin: 1.8cm 2.0cm 1.8cm 2.8cm;
    @top-center { content: none; }
    @bottom-center { content: none; }
  }
  .sec-cover { break-after: page; }
  [data-bm] { position: relative; }
</style>
"@
    $out = $html -replace '</head>', "$cssOverride</head>"
    if ($injectProbeLinks) {
        $rx = [regex]'(<[a-z0-9]+[^>]*data-bm="([A-Za-z0-9_]+)"[^>]*>)'
        $out = $rx.Replace($out, '$1<a href="https://bm.local/$2" style="position:absolute;top:0;left:0;font-size:1pt;color:#ffffff;text-decoration:none;">x</a>')
    }
    [System.IO.File]::WriteAllText($outHtmlPath, $out, [System.Text.Encoding]::UTF8)
}

function Print-EdgePdf([string]$htmlPath, [string]$pdfPath, [string]$udName) {
    $ud = Join-Path $tmpDir $udName
    if (Test-Path $pdfPath) { Remove-Item $pdfPath -Force }
    $uri = ([System.Uri]$htmlPath).AbsoluteUri
    $argsList = @('--headless=new', '--disable-gpu', '--no-sandbox', '--no-pdf-header-footer', "--user-data-dir=`"$ud`"", "--print-to-pdf=`"$pdfPath`"", "`"$uri`"")
    Start-Process -FilePath $edge -ArgumentList $argsList -Wait -WindowStyle Hidden
    if (-not (Test-Path $pdfPath)) { throw "Edge failed to render $pdfPath" }
}

$p1Docx = Join-Path $tmpDir 'v10_pass1.docx'
$p1Html = Join-Path $tmpDir 'v10_pass1.html'
[HaUIThesis.ThesisBuilder]::BuildAll($figsDir, $p1Docx, $p1Html, $null) | Out-Null

$probeHtml = Join-Path $tmpDir 'v10_probe1.html'
$probePdf  = Join-Path $tmpDir 'v10_probe1.pdf'
Prepare-UnifiedHtmlV10 $p1Html $probeHtml $true
Print-EdgePdf $probeHtml $probePdf 'ud_p1'

$total1 = 0
$map1 = [PdfBookmarkProbeV10Repo]::ExtractPages($probePdf, [ref]$total1)
$pm = New-Object 'System.Collections.Generic.Dictionary[string,string]'
foreach ($kv in $map1.GetEnumerator()) { $pm[$kv.Key] = $kv.Value.ToString() }

$finalDocx = Join-Path $rootDir 'Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.docx'
$finalPdf  = Join-Path $rootDir 'Tieu_luan_Thac_si_Dong_co_IM_1_pha_Nhom5_HaUI.pdf'
$finalHtml = Join-Path $tmpDir 'v10_final.html'
$total2 = 0

for ($iter = 2; $iter -le 3; $iter++) {
    [HaUIThesis.ThesisBuilder]::BuildAll($figsDir, $finalDocx, $finalHtml, $pm) | Out-Null
    $ph2 = Join-Path $tmpDir "v10_probe$iter.html"
    $pp2 = Join-Path $tmpDir "v10_probe$iter.pdf"
    Prepare-UnifiedHtmlV10 $finalHtml $ph2 $true
    Print-EdgePdf $ph2 $pp2 "ud_p$iter"
    $total2 = 0
    $m2 = [PdfBookmarkProbeV10Repo]::ExtractPages($pp2, [ref]$total2)
    $pmNew = New-Object 'System.Collections.Generic.Dictionary[string,string]'
    foreach ($kv in $m2.GetEnumerator()) { $pmNew[$kv.Key] = $kv.Value.ToString() }
    $diffs = 0
    foreach ($k in $pmNew.Keys) {
        if (-not $pm.ContainsKey($k) -or $pm[$k] -ne $pmNew[$k]) { $diffs++ }
    }
    Write-Output ("Pass $iter convergence: Total=$total2 pages, pageMap diffs=$diffs")
    $pm = $pmNew
    if ($diffs -eq 0) { break }
}

$cleanHtml = Join-Path $tmpDir 'v10_clean.html'
Prepare-UnifiedHtmlV10 $finalHtml $cleanHtml $false
Print-EdgePdf $cleanHtml $finalPdf 'ud_clean'

$errs = [HaUIThesis.DocxValidator]::Validate($finalDocx)
if ($errs -ne 0) { throw "DOCX validation failed with $errs errors!" }
Write-Output ("SUCCESS V10: $total2 pages | DOCX={0:N1} KB | PDF={1:N1} KB" -f ((Get-Item $finalDocx).Length/1KB), ((Get-Item $finalPdf).Length/1KB))
