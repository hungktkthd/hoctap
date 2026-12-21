# Ultra-HD 4K Textbook Figure Cropper — V9 (41 unpacked single original figures, 100% verified from [1]-[4])
param(
    [string]$BooksDir = 'C:\Users\MCC\OneDrive\Máy tính\ppt'
)
$ErrorActionPreference = 'Stop'

Add-Type -AssemblyName System.Runtime.WindowsRuntime
Add-Type -AssemblyName System.Drawing
$null = [Windows.Storage.StorageFile, Windows.Storage, ContentType=WindowsRuntime]
$null = [Windows.Data.Pdf.PdfDocument, Windows.Data.Pdf, ContentType=WindowsRuntime]
$null = [Windows.Data.Pdf.PdfPageRenderOptions, Windows.Data.Pdf, ContentType=WindowsRuntime]
$null = [Windows.Storage.Streams.InMemoryRandomAccessStream, Windows.Storage.Streams, ContentType=WindowsRuntime]
$asTaskGeneric = ([System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object { $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1' })[0]
$asTaskAction  = ([System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object { $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncAction' })[0]
function AwaitOp($op, $t) { $m = $asTaskGeneric.MakeGenericMethod($t); $task = $m.Invoke($null, @($op)); $task.Wait(); return $task.Result }
function AwaitAct($op) { $task = $asTaskAction.Invoke($null, @($op)); $task.Wait() }

$helperCs = @"
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public static class ImgProcV9Repo
{
    public static Bitmap CropTrimAndClean(Bitmap src, double x1, double y1, double x2, double y2, bool cleanMonoScan, int padPx, double mx1 = 0, double my1 = 0, double mx2 = 0, double my2 = 0)
    {
        int rx = Math.Max(0, (int)Math.Round(src.Width * x1));
        int ry = Math.Max(0, (int)Math.Round(src.Height * y1));
        int rw = Math.Min(src.Width - rx, (int)Math.Round(src.Width * (x2 - x1)));
        int rh = Math.Min(src.Height - ry, (int)Math.Round(src.Height * (y2 - y1)));

        Bitmap crop = new Bitmap(rw, rh, PixelFormat.Format32bppArgb);
        using (Graphics g = Graphics.FromImage(crop))
        {
            g.Clear(Color.White);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(src, new Rectangle(0, 0, rw, rh), new Rectangle(rx, ry, rw, rh), GraphicsUnit.Pixel);
            if (mx2 > mx1 && my2 > my1)
            {
                int wx = (int)Math.Round(src.Width * mx1) - rx;
                int wy = (int)Math.Round(src.Height * my1) - ry;
                int ww = (int)Math.Round(src.Width * (mx2 - mx1));
                int wh = (int)Math.Round(src.Height * (my2 - my1));
                g.FillRectangle(Brushes.White, wx, wy, ww, wh);
            }
        }

        Rectangle rect = new Rectangle(0, 0, rw, rh);
        BitmapData bd = crop.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        int bytes = Math.Abs(bd.Stride) * rh;
        byte[] buf = new byte[bytes];
        Marshal.Copy(bd.Scan0, buf, 0, bytes);

        if (cleanMonoScan)
        {
            for (int y = 0; y < rh; y++)
            {
                int rowOff = y * bd.Stride;
                for (int x = 0; x < rw; x++)
                {
                    int idx = rowOff + x * 4;
                    int b = buf[idx], g = buf[idx + 1], r = buf[idx + 2];
                    int lum = (r * 30 + g * 59 + b * 11) / 100;
                    int maxDiff = Math.Max(Math.Abs(r - g), Math.Max(Math.Abs(g - b), Math.Abs(r - b)));
                    if (maxDiff < 24)
                    {
                        if (lum >= 232) { buf[idx] = 255; buf[idx + 1] = 255; buf[idx + 2] = 255; }
                        else if (lum <= 190)
                        {
                            int v = (int)Math.Round((lum - 35) * 175.0 / 155.0);
                            if (v < 0) v = 0; if (v > 175) v = 175;
                            buf[idx] = (byte)v; buf[idx + 1] = (byte)v; buf[idx + 2] = (byte)v;
                        }
                    }
                }
            }
            Marshal.Copy(buf, 0, bd.Scan0, bytes);
        }

        int minX = rw, minY = rh, maxX = -1, maxY = -1;
        for (int y = 0; y < rh; y++)
        {
            int rowOff = y * bd.Stride;
            for (int x = 0; x < rw; x++)
            {
                int idx = rowOff + x * 4;
                if (buf[idx] < 240 || buf[idx + 1] < 240 || buf[idx + 2] < 240)
                {
                    if (x < minX) minX = x; if (x > maxX) maxX = x;
                    if (y < minY) minY = y; if (y > maxY) maxY = y;
                }
            }
        }
        crop.UnlockBits(bd);
        if (maxX <= minX || maxY <= minY) return crop;

        int tw = maxX - minX + 1, th = maxY - minY + 1;
        Bitmap outBmp = new Bitmap(tw + 2 * padPx, th + 2 * padPx, PixelFormat.Format32bppArgb);
        using (Graphics g = Graphics.FromImage(outBmp))
        {
            g.Clear(Color.White);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(crop, new Rectangle(padPx, padPx, tw, th), new Rectangle(minX, minY, tw, th), GraphicsUnit.Pixel);
        }
        crop.Dispose();
        return outBmp;
    }
}
"@
Add-Type -TypeDefinition $helperCs -ReferencedAssemblies @('System.Drawing.dll')

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir   = Split-Path -Parent $scriptDir
$outDir    = Join-Path $rootDir 'assets'
$hiDir     = Join-Path $env:TEMP 'ee7215_v9_4k_pages'
New-Item -ItemType Directory -Force -Path $hiDir | Out-Null
New-Item -ItemType Directory -Force -Path $outDir | Out-Null

function Render-BookPages([string]$pdfFullPath, [string]$prefix, [int[]]$pages1Based, [uint32]$destWidth) {
    $sf = AwaitOp ([Windows.Storage.StorageFile]::GetFileFromPathAsync($pdfFullPath)) ([Windows.Storage.StorageFile])
    $doc = AwaitOp ([Windows.Data.Pdf.PdfDocument]::LoadFromFileAsync($sf)) ([Windows.Data.Pdf.PdfDocument])
    foreach ($p1 in $pages1Based) {
        $outPng = Join-Path $hiDir ("{0}_p{1:D3}.png" -f $prefix, $p1)
        if (Test-Path $outPng) { continue }
        $pg = $doc.GetPage([uint32]($p1 - 1))
        $st = New-Object Windows.Storage.Streams.InMemoryRandomAccessStream
        $opt = New-Object Windows.Data.Pdf.PdfPageRenderOptions; $opt.DestinationWidth = $destWidth
        AwaitAct ($pg.RenderToStreamAsync($st, $opt))
        $ns = [System.IO.WindowsRuntimeStreamExtensions]::AsStreamForRead($st)
        $bmp = New-Object System.Drawing.Bitmap($ns)
        $bmp.Save($outPng, [System.Drawing.Imaging.ImageFormat]::Png)
        $bmp.Dispose(); $ns.Dispose(); $st.Dispose(); $pg.Dispose()
    }
}

Render-BookPages (Join-Path $BooksDir 'May-dien-T1.pdf') 'mdt1' @(168,169,170,220,221,236,289,290,313,314,315,317,318) 3800
Render-BookPages (Join-Path $BooksDir '[studocu.com] - Tổng hợp kiến thức về máy điện trong điều khiển tự động - DKTD.pdf') 'dktd' @(12,13,16,17,18,19,21,22,23) 4000
Render-BookPages (Join-Path $BooksDir 'may-dien_nguyen-trong-thang_giao-trinh-may-dien-dac-biet.pdf') 'ntt' @(50,51) 4000
Render-BookPages (Join-Path $BooksDir '[studocu.com] - Giao trình EE4205 - Máy Điện Trong Thiết Bị Tự Động và Điều Khiển.pdf') 'ee4205' @(27,28,29) 4000

$specs = @(
    @{ n='fig1_01_overview_dktd.png';     f='dktd_p012.png';   x1=0.31;  y1=0.22;  x2=0.82;  y2=0.409; m=$false },
    @{ n='fig1_02_cutaway_mdt1.png';      f='mdt1_p221.png';   x1=0.23;  y1=0.635; x2=0.80;  y2=0.855; m=$true  },
    @{ n='fig1_03_stator_lam.png';        f='mdt1_p220.png';   x1=0.45;  y1=0.14;  x2=0.87;  y2=0.22;  m=$true  },
    @{ n='fig1_04_stator_real.png';       f='dktd_p012.png';   x1=0.37;  y1=0.67;  x2=0.72;  y2=0.84;  m=$false },
    @{ n='fig1_05_two_windings.png';      f='dktd_p013.png';   x1=0.32;  y1=0.66;  x2=0.74;  y2=0.844; m=$false },
    @{ n='fig1_06_mmf_dist.png';          f='dktd_p016.png';   x1=0.23;  y1=0.24;  x2=0.78;  y2=0.41;  m=$false },
    @{ n='fig1_07_24slot_winding.png';    f='dktd_p017.png';   x1=0.31;  y1=0.184; x2=0.77;  y2=0.405; m=$false },
    @{ n='fig1_08_cage_winding.png';      f='mdt1_p220.png';   x1=0.60;  y1=0.73;  x2=0.82;  y2=0.84;  m=$true  },
    @{ n='fig1_09_rotor_slots.png';       f='mdt1_p221.png';   x1=0.215; y1=0.238; x2=0.865; y2=0.505; m=$true  },
    @{ n='fig1_10_rotor_real.png';        f='dktd_p013.png';   x1=0.36;  y1=0.24;  x2=0.73;  y2=0.41;  m=$false },
    @{ n='fig1_11_shaded_pole.png';       f='mdt1_p318.png';   x1=0.16;  y1=0.21;  x2=0.42;  y2=0.352; m=$true  },
    @{ n='fig2_01_ferraris_mmf.png';      f='mdt1_p168.png';   x1=0.415; y1=0.652; x2=0.87;  y2=0.805; m=$true  },
    @{ n='fig2_02_im1ph_principle.png';   f='mdt1_p313.png';   x1=0.20;  y1=0.21;  x2=0.92;  y2=0.402; m=$true  },
    @{ n='fig2_03_torque_split.png';      f='mdt1_p313.png';   x1=0.468; y1=0.67;  x2=0.90;  y2=0.852; m=$true  },
    @{ n='fig2_04_elliptic_amp.png';      f='mdt1_p169.png';   x1=0.60;  y1=0.547; x2=0.97;  y2=0.785; m=$true  },
    @{ n='fig2_05_elliptic_phase.png';    f='mdt1_p170.png';   x1=0.11;  y1=0.45;  x2=0.45;  y2=0.705; m=$true  },
    @{ n='fig2_06_two_phase_vec.png';     f='dktd_p017.png';   x1=0.525; y1=0.665; x2=0.815; y2=0.845; m=$false; mx1=0.520; my1=0.660; mx2=0.585; my2=0.708 },
    @{ n='fig2_07_two_phase_diagram.png'; f='dktd_p018.png';   x1=0.517; y1=0.195; x2=0.815; y2=0.409; m=$false },
    @{ n='fig2_08_cap_phasor.png';        f='mdt1_p317.png';   x1=0.688; y1=0.64;  x2=0.945; y2=0.812; m=$true  },
    @{ n='fig2_09_shaded_phasor.png';     f='mdt1_p318.png';   x1=0.54;  y1=0.19;  x2=0.83;  y2=0.366; m=$true  },
    @{ n='fig3_01_starting_circuits.png'; f='mdt1_p317.png';   x1=0.19;  y1=0.21;  x2=0.92;  y2=0.50;  m=$true  },
    @{ n='fig3_02_curve_res.png';         f='dktd_p021.png';   x1=0.185; y1=0.215; x2=0.805; y2=0.402; m=$false },
    @{ n='fig3_03_curve_cs.png';          f='dktd_p021.png';   x1=0.185; y1=0.640; x2=0.805; y2=0.845; m=$false },
    @{ n='fig3_04_curve_csr.png';         f='dktd_p022.png';   x1=0.185; y1=0.640; x2=0.805; y2=0.845; m=$false },
    @{ n='fig3_05_curve_psc.png';         f='dktd_p022.png';   x1=0.185; y1=0.222; x2=0.805; y2=0.400; m=$false },
    @{ n='fig3_06_curve_shaded.png';      f='dktd_p023.png';   x1=0.185; y1=0.220; x2=0.810; y2=0.402; m=$false },
    @{ n='fig3_07_inverter.png';          f='mdt1_p289.png';   x1=0.11;  y1=0.49;  x2=0.96;  y2=0.695; m=$true  },
    @{ n='fig3_08_voltage_curves.png';    f='mdt1_p290.png';   x1=0.535; y1=0.072; x2=0.87;  y2=0.235; m=$true  },
    @{ n='fig3_09_thyristor_reg.png';     f='mdt1_p290.png';   x1=0.45;  y1=0.505; x2=0.87;  y2=0.658; m=$true  },
    @{ n='fig4_01_equiv_circuit.png';     f='mdt1_p315.png';   x1=0.27;  y1=0.258; x2=0.83;  y2=0.40;  m=$true  },
    @{ n='fig4_02_sym_components.png';    f='dktd_p019.png';   x1=0.22;  y1=0.21;  x2=0.80;  y2=0.41;  m=$false },
    @{ n='fig4_03_two_phase_equiv.png';   f='dktd_p019.png';   x1=0.225; y1=0.605; x2=0.775; y2=0.848; m=$false; mx1=0.220; my1=0.605; mx2=0.335; my2=0.646 },
    @{ n='fig4_04_rotor_res.png';         f='mdt1_p314.png';   x1=0.62;  y1=0.26;  x2=0.86;  y2=0.415; m=$true  },
    @{ n='fig4_05_energy_flow.png';       f='mdt1_p236.png';   x1=0.11;  y1=0.59;  x2=0.77;  y2=0.835; m=$true  },
    @{ n='fig5_01_3ph_to_1ph.png';        f='mdt1_p318.png';   x1=0.50;  y1=0.57;  x2=0.84;  y2=0.82;  m=$true  },
    @{ n='fig5_02_ac_servo_struct.png';   f='ntt_p050.png';    x1=0.18;  y1=0.588; x2=0.88;  y2=0.79;  m=$true  },
    @{ n='fig5_03_amp_ctrl_curves.png';   f='ee4205_p027.png'; x1=0.515; y1=0.654; x2=0.950; y2=0.862; m=$true  },
    @{ n='fig5_04_phase_ctrl_curves.png'; f='ee4205_p028.png'; x1=0.055; y1=0.680; x2=0.485; y2=0.905; m=$true  },
    @{ n='fig5_05_mixed_ctrl_curves.png'; f='ee4205_p028.png'; x1=0.520; y1=0.440; x2=0.955; y2=0.668; m=$true; mx1=0.520; my1=0.435; mx2=0.760; my2=0.475 },
    @{ n='fig5_06_selfrun_ee4205.png';    f='ee4205_p029.png'; x1=0.285; y1=0.568; x2=0.495; y2=0.935; m=$true  },
    @{ n='fig5_07_ac_servo_curve.png';    f='ntt_p051.png';    x1=0.225; y1=0.082; x2=0.85;  y2=0.45;  m=$true  }
)

$cache = @{}
foreach ($sp in $specs) {
    $srcPath = Join-Path $hiDir $sp.f
    if (-not $cache.ContainsKey($srcPath)) { $cache[$srcPath] = [System.Drawing.Bitmap]::FromFile($srcPath) }
    $mx1 = if ($sp.ContainsKey('mx1')) { $sp.mx1 } else { 0.0 }
    $my1 = if ($sp.ContainsKey('my1')) { $sp.my1 } else { 0.0 }
    $mx2 = if ($sp.ContainsKey('mx2')) { $sp.mx2 } else { 0.0 }
    $my2 = if ($sp.ContainsKey('my2')) { $sp.my2 } else { 0.0 }
    $outBmp = [ImgProcV9Repo]::CropTrimAndClean($cache[$srcPath], $sp.x1, $sp.y1, $sp.x2, $sp.y2, $sp.m, 14, $mx1, $my1, $mx2, $my2)
    $outBmp.Save((Join-Path $outDir $sp.n), [System.Drawing.Imaging.ImageFormat]::Png)
    $outBmp.Dispose()
}
foreach ($bm in $cache.Values) { $bm.Dispose() }
Write-Output ("Cropped 41 single ultra-HD textbook figures into $outDir")
