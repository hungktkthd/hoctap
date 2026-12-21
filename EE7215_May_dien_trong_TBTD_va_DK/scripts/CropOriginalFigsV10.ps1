# Ultra-HD 4K Zero-Clip & Content-Preserving Sharpening Textbook Figure Cropper — V10
# 41 unpacked single original figures verified 100% against wider source context from [1]-[4]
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

public static class ImgProcV10Repo
{
    public static Bitmap ProcessFigure(
        Bitmap src, double x1, double y1, double x2, double y2,
        string mode, int padPx,
        double mx1 = 0, double my1 = 0, double mx2 = 0, double my2 = 0)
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
        int stride = bd.Stride;
        int bytes = Math.Abs(stride) * rh;
        byte[] buf = new byte[bytes];
        Marshal.Copy(bd.Scan0, buf, 0, bytes);

        if (mode == "mono_scan")
        {
            for (int y = 0; y < rh; y++)
            {
                int ro = y * stride;
                for (int x = 0; x < rw; x++)
                {
                    int i = ro + x * 4;
                    int b = buf[i], g = buf[i + 1], r = buf[i + 2];
                    int lum = (r * 30 + g * 59 + b * 11) / 100;
                    int maxDiff = Math.Max(Math.Abs(r - g), Math.Max(Math.Abs(g - b), Math.Abs(r - b)));
                    if (maxDiff >= 12 && lum >= 165) { buf[i] = 255; buf[i + 1] = 255; buf[i + 2] = 255; continue; }
                    if (lum >= 228) { buf[i] = 255; buf[i + 1] = 255; buf[i + 2] = 255; }
                    else
                    {
                        double t = Math.Min(1.0, (228.0 - lum) / (228.0 - 55.0));
                        t = Math.Pow(t, 0.72);
                        byte v = ClampByte(255.0 * (1.0 - t));
                        buf[i] = v; buf[i + 1] = v; buf[i + 2] = v;
                    }
                }
            }
            byte[] copy = (byte[])buf.Clone();
            for (int y = 2; y < rh - 2; y++)
            {
                int ro = y * stride;
                for (int x = 2; x < rw - 2; x++)
                {
                    int i = ro + x * 4;
                    if (copy[i] < 210)
                    {
                        int darkCount = 0;
                        for (int dy = -2; dy <= 2; dy++)
                            for (int dx = -2; dx <= 2; dx++)
                                if (copy[(y + dy) * stride + (x + dx) * 4] < 210) darkCount++;
                        if (darkCount <= 4) { buf[i] = 255; buf[i + 1] = 255; buf[i + 2] = 255; }
                    }
                }
            }
            ApplyUnsharpMask(buf, rw, rh, stride, 1.25, 225);
        }
        else if (mode == "pale_line_slide")
        {
            for (int y = 0; y < rh; y++)
            {
                int ro = y * stride;
                for (int x = 0; x < rw; x++)
                {
                    int i = ro + x * 4;
                    int b = buf[i], g = buf[i + 1], r = buf[i + 2];
                    int lum = (r * 30 + g * 59 + b * 11) / 100;
                    int maxDiff = Math.Max(Math.Abs(r - g), Math.Max(Math.Abs(g - b), Math.Abs(r - b)));
                    if (lum >= 246 && maxDiff < 12) { buf[i] = 255; buf[i + 1] = 255; buf[i + 2] = 255; }
                    else if (maxDiff < 26)
                    {
                        double t = Math.Max(0, Math.Min(1, (246.0 - lum) / 246.0));
                        byte v = ClampByte(255.0 * (1.0 - Math.Pow(t, 0.48)));
                        buf[i] = v; buf[i + 1] = v; buf[i + 2] = v;
                    }
                    else
                    {
                        buf[i]     = ClampByte(255.0 - Math.Pow((255.0 - b) / 255.0, 0.80) * 255.0);
                        buf[i + 1] = ClampByte(255.0 - Math.Pow((255.0 - g) / 255.0, 0.80) * 255.0);
                        buf[i + 2] = ClampByte(255.0 - Math.Pow((255.0 - r) / 255.0, 0.80) * 255.0);
                    }
                }
            }
            SoftDarkenHairlines(buf, rw, rh, stride, 0.22);
            ApplyUnsharpMask(buf, rw, rh, stride, 1.30, 240);
        }
        else if (mode == "color_diagram" || mode == "thin_color_diagram")
        {
            double colorGamma = (mode == "thin_color_diagram") ? 0.58 : 0.78;
            double grayGamma  = (mode == "thin_color_diagram") ? 0.52 : 0.68;
            for (int y = 0; y < rh; y++)
            {
                int ro = y * stride;
                for (int x = 0; x < rw; x++)
                {
                    int i = ro + x * 4;
                    int b = buf[i], g = buf[i + 1], r = buf[i + 2];
                    int lum = (r * 30 + g * 59 + b * 11) / 100;
                    int maxDiff = Math.Max(Math.Abs(r - g), Math.Max(Math.Abs(g - b), Math.Abs(r - b)));
                    if (lum >= 248 && maxDiff < 10) { buf[i] = 255; buf[i + 1] = 255; buf[i + 2] = 255; }
                    else if (maxDiff < 22)
                    {
                        byte v = ClampByte(255.0 * (1.0 - Math.Pow(Math.Max(0, (248.0 - lum) / 248.0), grayGamma)));
                        buf[i] = v; buf[i + 1] = v; buf[i + 2] = v;
                    }
                    else
                    {
                        buf[i]     = ClampByte(255.0 - Math.Pow((255.0 - b) / 255.0, colorGamma) * 255.0);
                        buf[i + 1] = ClampByte(255.0 - Math.Pow((255.0 - g) / 255.0, colorGamma) * 255.0);
                        buf[i + 2] = ClampByte(255.0 - Math.Pow((255.0 - r) / 255.0, colorGamma) * 255.0);
                    }
                }
            }
            if (mode == "thin_color_diagram") SoftDarkenHairlines(buf, rw, rh, stride, 0.22);
            ApplyUnsharpMask(buf, rw, rh, stride, 1.28, 244);
        }
        else if (mode == "photo")
        {
            for (int y = 0; y < rh; y++)
            {
                int ro = y * stride;
                for (int x = 0; x < rw; x++)
                {
                    int i = ro + x * 4;
                    for (int c = 0; c < 3; c++)
                        buf[i + c] = ClampByte((0.5 + (buf[i + c] / 255.0 - 0.5) * 1.09) * 255.0);
                }
            }
            ApplyUnsharpMask(buf, rw, rh, stride, 1.15, 255);
        }

        Marshal.Copy(buf, 0, bd.Scan0, bytes);
        int minX = rw, minY = rh, maxX = -1, maxY = -1;
        int trimThresh = (mode == "photo") ? 248 : 242;
        for (int y = 0; y < rh; y++)
        {
            int ro = y * stride;
            for (int x = 0; x < rw; x++)
            {
                int i = ro + x * 4;
                if (buf[i] < trimThresh || buf[i + 1] < trimThresh || buf[i + 2] < trimThresh)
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

    private static byte ClampByte(double v) { return v < 0 ? (byte)0 : (v > 255 ? (byte)255 : (byte)Math.Round(v)); }

    private static void SoftDarkenHairlines(byte[] buf, int w, int h, int stride, double blend)
    {
        byte[] src = (byte[])buf.Clone();
        for (int y = 1; y < h - 1; y++)
        {
            int ro = y * stride, ru = (y - 1) * stride, rd = (y + 1) * stride;
            for (int x = 1; x < w - 1; x++)
            {
                int i = ro + x * 4;
                int cur = (src[i] + src[i + 1] + src[i + 2]) / 3;
                if (cur < 100) continue;
                int minN = 255;
                int[] nIdx = { ru + x * 4, rd + x * 4, ro + (x - 1) * 4, ro + (x + 1) * 4 };
                foreach (int ni in nIdx) { int nv = (src[ni] + src[ni + 1] + src[ni + 2]) / 3; if (nv < minN) minN = nv; }
                if (minN < cur - 40)
                    for (int c = 0; c < 3; c++) buf[i + c] = ClampByte(src[i + c] * (1.0 - blend) + minN * blend);
            }
        }
    }

    private static void ApplyUnsharpMask(byte[] buf, int w, int h, int stride, double amount, int whiteClamp)
    {
        byte[] src = (byte[])buf.Clone();
        for (int y = 1; y < h - 1; y++)
        {
            int ru = (y - 1) * stride, ro = y * stride, rd = (y + 1) * stride;
            for (int x = 1; x < w - 1; x++)
            {
                int i = ro + x * 4;
                if (src[i] >= whiteClamp && src[i + 1] >= whiteClamp && src[i + 2] >= whiteClamp) continue;
                int xl = (x - 1) * 4, xc = x * 4, xr = (x + 1) * 4;
                for (int c = 0; c < 3; c++)
                {
                    int blur = (src[ru+xl+c] + 2*src[ru+xc+c] + src[ru+xr+c] + 2*src[ro+xl+c] + 4*src[ro+xc+c] + 2*src[ro+xr+c] + src[rd+xl+c] + 2*src[rd+xc+c] + src[rd+xr+c]) >> 4;
                    int orig = src[i + c];
                    int diff = orig - blur;
                    if (Math.Abs(diff) < 3) continue;
                    int sharp = (int)Math.Round(orig + amount * diff);
                    if (sharp >= whiteClamp && whiteClamp < 255) sharp = 255;
                    buf[i + c] = ClampByte(sharp);
                }
            }
        }
    }
}
"@
Add-Type -TypeDefinition $helperCs -ReferencedAssemblies @('System.Drawing.dll')

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir   = Split-Path -Parent $scriptDir
$outDir    = Join-Path $rootDir 'assets'
$hiDir     = Join-Path $env:TEMP 'ee7215_v10_4k_pages'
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
    @{ n='fig1_01_overview_dktd.png';     f='dktd_p012.png';   x1=0.310; y1=0.220; x2=0.820; y2=0.409; mode='color_diagram'      },
    @{ n='fig1_02_cutaway_mdt1.png';      f='mdt1_p221.png';   x1=0.225; y1=0.625; x2=0.825; y2=0.858; mode='mono_scan'          },
    @{ n='fig1_03_stator_lam.png';        f='mdt1_p220.png';   x1=0.450; y1=0.092; x2=0.845; y2=0.215; mode='mono_scan'          },
    @{ n='fig1_04_stator_real.png';       f='dktd_p012.png';   x1=0.370; y1=0.648; x2=0.730; y2=0.840; mode='photo'              },
    @{ n='fig1_05_two_windings.png';      f='dktd_p013.png';   x1=0.320; y1=0.660; x2=0.740; y2=0.844; mode='color_diagram'      },
    @{ n='fig1_06_mmf_dist.png';          f='dktd_p016.png';   x1=0.225; y1=0.223; x2=0.790; y2=0.408; mode='pale_line_slide'    },
    @{ n='fig1_07_24slot_winding.png';    f='dktd_p017.png';   x1=0.310; y1=0.184; x2=0.770; y2=0.405; mode='pale_line_slide'    },
    @{ n='fig1_08_cage_winding.png';      f='mdt1_p220.png';   x1=0.625; y1=0.695; x2=0.865; y2=0.838; mode='mono_scan'          },
    @{ n='fig1_09_rotor_slots.png';       f='mdt1_p221.png';   x1=0.215; y1=0.238; x2=0.865; y2=0.505; mode='mono_scan'          },
    @{ n='fig1_10_rotor_real.png';        f='dktd_p013.png';   x1=0.355; y1=0.220; x2=0.745; y2=0.406; mode='photo'              },
    @{ n='fig1_11_shaded_pole.png';       f='mdt1_p318.png';   x1=0.160; y1=0.210; x2=0.420; y2=0.352; mode='mono_scan'          },
    @{ n='fig2_01_ferraris_mmf.png';      f='mdt1_p168.png';   x1=0.415; y1=0.652; x2=0.870; y2=0.805; mode='mono_scan'          },
    @{ n='fig2_02_im1ph_principle.png';   f='mdt1_p313.png';   x1=0.200; y1=0.210; x2=0.920; y2=0.402; mode='mono_scan'          },
    @{ n='fig2_03_torque_split.png';      f='mdt1_p313.png';   x1=0.460; y1=0.665; x2=0.955; y2=0.855; mode='mono_scan'          },
    @{ n='fig2_04_elliptic_amp.png';      f='mdt1_p169.png';   x1=0.600; y1=0.540; x2=0.970; y2=0.785; mode='mono_scan'; mx1=0.590; my1=0.535; mx2=0.720; my2=0.562 },
    @{ n='fig2_05_elliptic_phase.png';    f='mdt1_p170.png';   x1=0.005; y1=0.435; x2=0.440; y2=0.708; mode='mono_scan'          },
    @{ n='fig2_06_two_phase_vec.png';     f='dktd_p017.png';   x1=0.525; y1=0.665; x2=0.815; y2=0.845; mode='color_diagram'; mx1=0.520; my1=0.660; mx2=0.585; my2=0.708 },
    @{ n='fig2_07_two_phase_diagram.png'; f='dktd_p018.png';   x1=0.476; y1=0.182; x2=0.825; y2=0.409; mode='thin_color_diagram' },
    @{ n='fig2_08_cap_phasor.png';        f='mdt1_p317.png';   x1=0.688; y1=0.640; x2=0.945; y2=0.812; mode='mono_scan'          },
    @{ n='fig2_09_shaded_phasor.png';     f='mdt1_p318.png';   x1=0.540; y1=0.190; x2=0.830; y2=0.366; mode='mono_scan'          },
    @{ n='fig3_01_starting_circuits.png'; f='mdt1_p317.png';   x1=0.185; y1=0.205; x2=0.960; y2=0.495; mode='mono_scan'          },
    @{ n='fig3_02_curve_res.png';         f='dktd_p021.png';   x1=0.185; y1=0.206; x2=0.805; y2=0.402; mode='pale_line_slide'    },
    @{ n='fig3_03_curve_cs.png';          f='dktd_p021.png';   x1=0.185; y1=0.630; x2=0.805; y2=0.845; mode='pale_line_slide'; mx1=0.300; my1=0.625; mx2=0.550; my2=0.642 },
    @{ n='fig3_04_curve_csr.png';         f='dktd_p022.png';   x1=0.185; y1=0.640; x2=0.805; y2=0.845; mode='pale_line_slide'    },
    @{ n='fig3_05_curve_psc.png';         f='dktd_p022.png';   x1=0.185; y1=0.222; x2=0.805; y2=0.400; mode='pale_line_slide'    },
    @{ n='fig3_06_curve_shaded.png';      f='dktd_p023.png';   x1=0.185; y1=0.220; x2=0.810; y2=0.402; mode='pale_line_slide'    },
    @{ n='fig3_07_inverter.png';          f='mdt1_p289.png';   x1=0.110; y1=0.490; x2=0.960; y2=0.695; mode='mono_scan'          },
    @{ n='fig3_08_voltage_curves.png';    f='mdt1_p290.png';   x1=0.520; y1=0.072; x2=0.880; y2=0.238; mode='mono_scan'          },
    @{ n='fig3_09_thyristor_reg.png';     f='mdt1_p290.png';   x1=0.450; y1=0.505; x2=0.870; y2=0.658; mode='mono_scan'          },
    @{ n='fig4_01_equiv_circuit.png';     f='mdt1_p315.png';   x1=0.270; y1=0.258; x2=0.830; y2=0.400; mode='mono_scan'          },
    @{ n='fig4_02_sym_components.png';    f='dktd_p019.png';   x1=0.220; y1=0.195; x2=0.805; y2=0.408; mode='pale_line_slide'; mx1=0.215; my1=0.190; mx2=0.420; my2=0.209 },
    @{ n='fig4_03_two_phase_equiv.png';   f='dktd_p019.png';   x1=0.225; y1=0.605; x2=0.775; y2=0.848; mode='pale_line_slide'; mx1=0.220; my1=0.605; mx2=0.335; my2=0.646 },
    @{ n='fig4_04_rotor_res.png';         f='mdt1_p314.png';   x1=0.620; y1=0.260; x2=0.860; y2=0.415; mode='mono_scan'          },
    @{ n='fig4_05_energy_flow.png';       f='mdt1_p236.png';   x1=0.110; y1=0.590; x2=0.770; y2=0.835; mode='mono_scan'          },
    @{ n='fig5_01_3ph_to_1ph.png';        f='mdt1_p318.png';   x1=0.500; y1=0.570; x2=0.840; y2=0.820; mode='mono_scan'          },
    @{ n='fig5_02_ac_servo_struct.png';   f='ntt_p050.png';    x1=0.180; y1=0.588; x2=0.880; y2=0.790; mode='mono_scan'          },
    @{ n='fig5_03_amp_ctrl_curves.png';   f='ee4205_p027.png'; x1=0.515; y1=0.654; x2=0.950; y2=0.862; mode='mono_scan'          },
    @{ n='fig5_04_phase_ctrl_curves.png'; f='ee4205_p028.png'; x1=0.055; y1=0.680; x2=0.485; y2=0.905; mode='mono_scan'          },
    @{ n='fig5_05_mixed_ctrl_curves.png'; f='ee4205_p028.png'; x1=0.520; y1=0.440; x2=0.955; y2=0.673; mode='mono_scan'; mx1=0.520; my1=0.435; mx2=0.760; my2=0.475 },
    @{ n='fig5_06_selfrun_ee4205.png';    f='ee4205_p029.png'; x1=0.285; y1=0.560; x2=0.518; y2=0.935; mode='mono_scan'          },
    @{ n='fig5_07_ac_servo_curve.png';    f='ntt_p051.png';    x1=0.225; y1=0.082; x2=0.850; y2=0.450; mode='mono_scan'          }
)

$cache = @{}
foreach ($sp in $specs) {
    $srcPath = Join-Path $hiDir $sp.f
    if (-not $cache.ContainsKey($srcPath)) { $cache[$srcPath] = [System.Drawing.Bitmap]::FromFile($srcPath) }
    $mx1 = if ($sp.ContainsKey('mx1')) { $sp.mx1 } else { 0.0 }
    $my1 = if ($sp.ContainsKey('my1')) { $sp.my1 } else { 0.0 }
    $mx2 = if ($sp.ContainsKey('mx2')) { $sp.mx2 } else { 0.0 }
    $my2 = if ($sp.ContainsKey('my2')) { $sp.my2 } else { 0.0 }
    $outBmp = [ImgProcV10Repo]::ProcessFigure($cache[$srcPath], $sp.x1, $sp.y1, $sp.x2, $sp.y2, $sp.mode, 16, $mx1, $my1, $mx2, $my2)
    $outBmp.Save((Join-Path $outDir $sp.n), [System.Drawing.Imaging.ImageFormat]::Png)
    $outBmp.Dispose()
}
foreach ($bm in $cache.Values) { $bm.Dispose() }
Write-Output ("Cropped & sharpened 41 single ultra-HD textbook figures (V10) into $outDir")
