using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

public static class ExtraFigGen
{
    static readonly Color CTealDark = Color.FromArgb(0, 85, 106);
    static readonly Color CTeal = Color.FromArgb(52, 174, 176);
    static readonly Color CTealLight = Color.FromArgb(230, 246, 246);
    static readonly Color CIndigo = Color.FromArgb(74, 74, 132);
    static readonly Color CIndigoLight = Color.FromArgb(238, 239, 250);
    static readonly Color CRed = Color.FromArgb(192, 57, 43);
    static readonly Color CRedLight = Color.FromArgb(253, 241, 240);
    static readonly Color CAmber = Color.FromArgb(196, 102, 26);
    static readonly Color CAmberLight = Color.FromArgb(254, 246, 234);
    static readonly Color CSlate = Color.FromArgb(26, 31, 44);
    static readonly Color CGray = Color.FromArgb(72, 84, 102);
    static readonly Color CBorder = Color.FromArgb(196, 206, 222);
    static readonly Color CBg = Color.FromArgb(247, 249, 252);

    static Graphics InitG(Bitmap bmp)
    {
        var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.Clear(Color.White);
        return g;
    }

    static GraphicsPath RoundedRect(RectangleF r, float rad)
    {
        var p = new GraphicsPath();
        float d = rad * 2;
        if (d > r.Width) d = r.Width;
        if (d > r.Height) d = r.Height;
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    static void FillRound(Graphics g, RectangleF r, float rad, Color fill, Color? stroke = null, float sw = 2.6f)
    {
        using (var path = RoundedRect(r, rad))
        {
            using (var b = new SolidBrush(fill)) g.FillPath(b, path);
            if (stroke.HasValue)
                using (var pen = new Pen(stroke.Value, sw)) g.DrawPath(pen, path);
        }
    }

    static void DrawArrow(Graphics g, Pen pen, float x1, float y1, float x2, float y2, float hl = 18f, float hw = 12f)
    {
        g.DrawLine(pen, x1, y1, x2, y2);
        double ang = Math.Atan2(y2 - y1, x2 - x1);
        using (var b = new SolidBrush(pen.Color))
            g.FillPolygon(b, new[] {
                new PointF(x2, y2),
                new PointF((float)(x2 - hl * Math.Cos(ang) + hw * 0.5 * Math.Sin(ang)), (float)(y2 - hl * Math.Sin(ang) - hw * 0.5 * Math.Cos(ang))),
                new PointF((float)(x2 - hl * Math.Cos(ang) - hw * 0.5 * Math.Sin(ang)), (float)(y2 - hl * Math.Sin(ang) + hw * 0.5 * Math.Cos(ang)))
            });
    }

    static void DrawCoil(Graphics g, Pen pen, float x1, float y1, float x2, float y2, int loops = 4)
    {
        double dx = x2 - x1, dy = y2 - y1;
        double len = Math.Sqrt(dx * dx + dy * dy);
        double ang = Math.Atan2(dy, dx) * 180.0 / Math.PI;
        var st = g.Save();
        g.TranslateTransform(x1, y1);
        g.RotateTransform((float)ang);
        float step = (float)(len / loops);
        for (int i = 0; i < loops; i++)
            g.DrawArc(pen, i * step, -12f, step, 24f, 180, 180);
        g.Restore(st);
    }

    // 1. Hình 4.2: Ảnh hưởng r'_2 lên M = f(s) (Hình 21-3, GT Máy điện T1, tr. 321)
    public static void GenFig42RotorResEffect(string outPath)
    {
        using (var bmp = new Bitmap(1960, 1140))
        using (var g = InitG(bmp))
        {
            FillRound(g, new RectangleF(10, 10, 1940, 1120), 24, CBg, CBorder, 3f);
            MathDraw.Draw(g, "Ảnh hưởng của điện trở mạch rôto $r'_2$ đối với mômen $M = f(s)$ (Hình 21-3, GT tr. 321)",
                42, true, CTealDark, new RectangleF(24, 20, 1912, 62), 1);

            RectangleF cardL = new RectangleF(36, 98, 1080, 1004);
            FillRound(g, cardL, 20, Color.White, CBorder, 2.5f);

            float xLeft = 128f, xRight = 1018f, yBase = 948f, yTop = 180f;
            float gW = xRight - xLeft, gH = yBase - yTop;

            using (var pGrid = new Pen(Color.FromArgb(228, 234, 242), 2f))
            {
                for (int k = 1; k <= 4; k++) { float gx = xLeft + k * gW / 5f; g.DrawLine(pGrid, gx, yTop + 30, gx, yBase); }
                for (int k = 1; k <= 4; k++) { float gy = yBase - k * gH / 5f; g.DrawLine(pGrid, xLeft, gy, xRight, gy); }
            }

            using (var pAx = new Pen(CSlate, 5f))
            {
                DrawArrow(g, pAx, xRight, yBase, xLeft - 36, yBase, 20, 13);
                DrawArrow(g, pAx, xRight, yBase, xRight, yTop - 22, 20, 13);
            }
            MathDraw.Draw(g, "$M$", 44, true, CSlate, new RectangleF(xRight + 14, yTop - 38, 66, 54), 0);
            MathDraw.Draw(g, "$s$", 44, true, CSlate, new RectangleF(xLeft - 82, yBase - 28, 44, 52), 2);

            string[] ticks = { "1", "0,8", "0,6", "0,4", "0,2", "0" };
            for (int k = 0; k <= 5; k++)
            {
                float tx = xLeft + k * gW / 5f;
                using (var pT = new Pen(CSlate, 3.5f)) g.DrawLine(pT, tx, yBase - 8, tx, yBase + 8);
                MathDraw.Draw(g, ticks[k], 34, true, CSlate, new RectangleF(tx - 38, yBase + 16, 76, 42), 1);
            }
            MathDraw.Draw(g, "Đứng yên ($n=0$)", 29, false, CGray, new RectangleF(xLeft - 50, yBase + 62, 250, 40), 0);
            MathDraw.Draw(g, "Đồng bộ ($n=n_1$)", 29, false, CGray, new RectangleF(xRight - 190, yBase + 62, 250, 40), 2);

            // Base sm = 0.065 -> mults 1, 3, 5, 10 give sm = 0.065, 0.195, 0.325, 0.65 (all 4 positive peaks matching Hình 21-3!)
            double smBase = 0.065;
            double[] mults = { 1.0, 3.0, 5.0, 10.0 };
            Color[] cols = { CTealDark, CIndigo, CAmber, CRed };
            string[] lbls = { "$r'_2$", "$3r'_2$", "$5r'_2$", "$10r'_2$" };

            Func<double, double, double> rawM = (s, sm) =>
            {
                if (s <= 0.0005) return 0.0;
                double mA = 1.0 / (s / sm + sm / s);
                double mB = 1.0 / ((2.0 - s) / sm + sm / (2.0 - s));
                return Math.Max(0.0, mA - mB);
            };
            double maxRef = 0.0;
            for (int i = 1; i <= 250; i++) maxRef = Math.Max(maxRef, rawM(i / 250.0, smBase));

            var peaks = new List<PointF>();
            for (int c = 0; c < 4; c++)
            {
                double sm = smBase * mults[c];
                var pts = new List<PointF>();
                float peakX = 0, peakY = yBase;
                for (int i = 0; i <= 250; i++)
                {
                    double s = 1.0 - i / 250.0;
                    double m = rawM(s, sm) / maxRef;
                    float px = xLeft + (float)((1.0 - s) * gW);
                    float py = yBase - (float)(m * gH * 0.90);
                    pts.Add(new PointF(px, py));
                    if (py < peakY) { peakY = py; peakX = px; }
                }
                peaks.Add(new PointF(peakX, peakY));
                using (var pCurve = new Pen(cols[c], c == 0 ? 7.5f : 6.2f))
                    g.DrawLines(pCurve, pts.ToArray());
                using (var bDot = new SolidBrush(cols[c]))
                    g.FillEllipse(bDot, peakX - 8.5f, peakY - 8.5f, 17, 17);
            }

            // Place curve labels cleanly beside each peak with zero collision
            MathDraw.Draw(g, lbls[0], 38, true, cols[0], new RectangleF(peaks[0].X - 85, peaks[0].Y - 56, 110, 48), 1);
            MathDraw.Draw(g, lbls[1], 38, true, cols[1], new RectangleF(peaks[1].X - 108, peaks[1].Y - 56, 116, 48), 1);
            MathDraw.Draw(g, lbls[2], 38, true, cols[2], new RectangleF(peaks[2].X - 116, peaks[2].Y - 52, 116, 48), 1);
            MathDraw.Draw(g, lbls[3], 38, true, cols[3], new RectangleF(peaks[3].X - 118, peaks[3].Y - 56, 128, 48), 1);

            // Trend arrow cleanly from peak[0] to peak[3] shifted slightly up-left
            using (var pTrend = new Pen(CRed, 4.2f) { DashStyle = DashStyle.Dash })
                DrawArrow(g, pTrend, peaks[0].X - 36, peaks[0].Y + 12, peaks[3].X + 14, peaks[3].Y - 14, 20, 13);

            FillRound(g, new RectangleF(144, 214, 496, 112), 16, CRedLight, CRed, 2.5f);
            MathDraw.Draw(g, "Tăng $r'_2$ ⇒ $M_{\\rm{max}}$ giảm mạnh!\n(Khác ĐC 3 pha: $M_{\\rm{max}}$ không đổi)", 30, true, CRed, new RectangleF(158, 224, 468, 92), 1);

            // Right panel
            RectangleF cardR = new RectangleF(1148, 98, 776, 1004);
            FillRound(g, cardR, 20, Color.White, CBorder, 2.5f);
            FillRound(g, new RectangleF(1148, 98, 776, 76), 18, CIndigo);
            MathDraw.Draw(g, "Giải thích bản chất vật lý (GT tr. 321)", 36, true, Color.White, new RectangleF(1148, 98, 776, 76), 1);

            FillRound(g, new RectangleF(1176, 200, 720, 216), 16, CTealLight, CTealDark, 2.5f);
            MathDraw.Draw(g, "1. Cơ chế suy giảm mômen cực đại $M_{\\rm{max}}$", 33, true, CTealDark, new RectangleF(1196, 214, 680, 44), 0);
            MathDraw.Draw(g, "• Khi tăng $r'_2$, cực đại nhánh thuận $M_{A\\rm{max}}$ không đổi\n  nhưng trượt tới hạn $s_{Am}$ dịch về phía trượt lớn.\n• Tại trượt $s_{Am}$ lớn hơn đó, mômen hãm ngược $M_B$\n  tăng lên rõ rệt ⇒ $M_{\\rm{max}} = M_A - M_B$ giảm mạnh.", 27, false, CSlate, new RectangleF(1196, 266, 680, 140), 0);

            FillRound(g, new RectangleF(1176, 442, 720, 222), 16, CIndigoLight, CIndigo, 2.5f);
            MathDraw.Draw(g, "2. Hệ quả đối với ĐC IM 1 pha động lực", 33, true, CIndigo, new RectangleF(1196, 456, 680, 44), 0);
            MathDraw.Draw(g, "• Tại $r'_2$ nhỏ (đường $r'_2$): $M_{\\rm{max}}$ lớn, năng lực quá tải\n  tốt, trượt $s_{\\rm{đm}}$ nhỏ (2 ÷ 5%), hiệu suất cao.\n• Tại $r'_2$ tăng ($3r'_2, 5r'_2, 10r'_2$): đặc tính mềm dần,\n  tổn hao đồng rôto $p_{\\rm{Cu2}} = s\\,P_{\\rm{đt}}$ tăng mạnh.", 27, false, CSlate, new RectangleF(1196, 508, 680, 144), 0);

            FillRound(g, new RectangleF(1176, 690, 720, 240), 16, CAmberLight, CAmber, 2.5f);
            MathDraw.Draw(g, "3. Liên hệ mở rộng ĐC chấp hành 2 pha [3]", 33, true, CAmber, new RectangleF(1196, 704, 680, 44), 0);
            MathDraw.Draw(g, "• Nếu tăng $r'_2$ đủ lớn sao cho $s_m > 1$ ($s_m = 3 \\div 4$),\n  mômen hãm $M_B$ vượt $M_A$ trên toàn dải $0 < s < 1$.\n• Khi đó mômen tổng $M_{\\rm{Σ}} < 0$ ⇒ ĐC tự hãm dừng\n  ngay khi mất áp điều khiển (chống tự quay)!", 27, false, CSlate, new RectangleF(1196, 756, 680, 162), 0);

            MathDraw.Draw(g, "Nguồn đối chiếu: Vũ Gia Hanh & cs. [1, tr. 321]\nvà Nguyễn Trọng Thắng [3, tr. 50].",
                26, false, CGray, new RectangleF(1176, 956, 720, 114), 1);

            bmp.Save(outPath, System.Drawing.Imaging.ImageFormat.Png);
        }
    }

    // 2. Hình 4.3: Giản đồ cân bằng công suất hai nhánh thuận – ngược
    public static void GenFig43EnergyFlow(string outPath)
    {
        using (var bmp = new Bitmap(2160, 1020))
        using (var g = InitG(bmp))
        {
            FillRound(g, new RectangleF(10, 10, 2140, 1000), 24, CBg, CBorder, 3f);
            MathDraw.Draw(g, "Giản đồ cân bằng công suất và dòng năng lượng hai nhánh thuận – ngược của ĐC IM 1 pha",
                42, true, CTealDark, new RectangleF(24, 18, 2112, 62), 1);

            FillRound(g, new RectangleF(38, 224, 290, 210), 18, CIndigoLight, CIndigo, 3.5f);
            MathDraw.Draw(g, "Điện năng vào", 33, true, CIndigo, new RectangleF(48, 240, 270, 44), 1);
            MathDraw.Draw(g, "$P_1 = U_1 I_1 \\cos\\varphi$", 33, true, CSlate, new RectangleF(48, 294, 270, 52), 1);
            MathDraw.Draw(g, "(Lưới 1 pha 220V)", 27, false, CGray, new RectangleF(48, 356, 270, 44), 1);

            using (var pA = new Pen(CIndigo, 7f)) DrawArrow(g, pA, 328, 329, 430, 329, 22, 14);

            using (var pL = new Pen(CRed, 5f)) DrawArrow(g, pL, 379, 329, 379, 626, 20, 13);
            FillRound(g, new RectangleF(196, 634, 366, 236), 16, CRedLight, CRed, 2.8f);
            MathDraw.Draw(g, "Tổn hao Stato", 32, true, CRed, new RectangleF(208, 648, 342, 44), 1);
            MathDraw.Draw(g, "• Đồng Stato: $p_{\\rm{Cu1}} = I_1^2 r_1$\n• Lõi thép Stato: $p_{\\rm{Fe}}$", 28, false, CSlate, new RectangleF(216, 712, 326, 132), 0);

            FillRound(g, new RectangleF(438, 210, 316, 238), 18, CTealLight, CTealDark, 3.5f);
            MathDraw.Draw(g, "Công suất điện từ", 33, true, CTealDark, new RectangleF(448, 224, 296, 44), 1);
            MathDraw.Draw(g, "$P_{\\rm{đt}} = P_{\\rm{đt},A} + P_{\\rm{đt},B}$", 31, true, CSlate, new RectangleF(448, 278, 296, 52), 1);
            MathDraw.Draw(g, "Truyền qua khe hở $\\delta$\nsang mạch rôto", 27, false, CGray, new RectangleF(448, 342, 296, 84), 1);

            using (var pTop = new Pen(CTealDark, 7f))
            {
                g.DrawLine(pTop, 754, 276, 816, 276);
                g.DrawLine(pTop, 816, 276, 816, 198);
                DrawArrow(g, pTop, 816, 198, 870, 198, 20, 13);
            }
            using (var pBot = new Pen(CRed, 6f))
            {
                g.DrawLine(pBot, 754, 388, 816, 388);
                g.DrawLine(pBot, 816, 388, 816, 492);
                DrawArrow(g, pBot, 816, 492, 870, 492, 20, 13);
            }

            // Branch A box (wider 496px so zero edge crowding!)
            FillRound(g, new RectangleF(878, 108, 496, 214), 18, Color.White, CTealDark, 3.2f);
            FillRound(g, new RectangleF(878, 108, 496, 54), 14, CTealDark);
            MathDraw.Draw(g, "NHÁNH THUẬN (A) — Trượt $s$", 29, true, Color.White, new RectangleF(888, 108, 476, 54), 1);
            MathDraw.Draw(g, "$P_{\\rm{đt},A} = I'^2_{2A}\\frac{r'_2}{s}$  ⇒  $p_{\\rm{Cu2},A} = s\\,P_{\\rm{đt},A}$", 28, true, CSlate, new RectangleF(890, 174, 472, 74), 1);
            MathDraw.Draw(g, "Sinh công suất cơ dương: $+(1-s)P_{\\rm{đt},A}$", 26, true, CTealDark, new RectangleF(890, 260, 472, 46), 1);

            // Branch B box (wider 496px!)
            FillRound(g, new RectangleF(878, 360, 496, 240), 18, CRedLight, CRed, 3.2f);
            FillRound(g, new RectangleF(878, 360, 496, 54), 14, CRed);
            MathDraw.Draw(g, "NHÁNH NGƯỢC (B) — Trượt $2 - s$", 28, true, Color.White, new RectangleF(888, 360, 476, 54), 1);
            MathDraw.Draw(g, "$P_{\\rm{đt},B} = I'^2_{2B}\\frac{r'_2}{2-s}$", 29, true, CSlate, new RectangleF(890, 424, 472, 72), 1);
            MathDraw.Draw(g, "Tổn hao đồng: $p_{\\rm{Cu2},B} = (2-s)P_{\\rm{đt},B} > P_{\\rm{đt},B}$\nHãm cơ âm: $-(1-s)P_{\\rm{đt},B}$ (đốt nóng rôto)", 25, true, CRed, new RectangleF(890, 502, 472, 86), 1);

            using (var pCu = new Pen(CRed, 5f)) DrawArrow(g, pCu, 1126, 600, 1126, 678, 20, 13);
            FillRound(g, new RectangleF(858, 686, 536, 184), 16, CAmberLight, CAmber, 2.8f);
            MathDraw.Draw(g, "Tổng tổn hao đồng Rôto ($p_{\\rm{Cu2}}$)", 30, true, CAmber, new RectangleF(872, 698, 508, 44), 1);
            MathDraw.Draw(g, "$p_{\\rm{Cu2}} = p_{\\rm{Cu2},A} + p_{\\rm{Cu2},B} = (I'^2_{2A} + I'^2_{2B})r'_2$\n(Nhánh B tiêu thụ cả $P_{\\rm{đt},B}$ và công cơ hãm!)", 25, false, CSlate, new RectangleF(872, 750, 508, 108), 1);

            using (var pM1 = new Pen(CTealDark, 7f))
            {
                g.DrawLine(pM1, 1374, 214, 1424, 214);
                g.DrawLine(pM1, 1424, 214, 1424, 329);
                DrawArrow(g, pM1, 1424, 329, 1472, 329, 22, 14);
            }
            using (var pM2 = new Pen(CRed, 5f) { DashStyle = DashStyle.Dash })
            {
                g.DrawLine(pM2, 1424, 329, 1424, 480);
                DrawArrow(g, pM2, 1424, 480, 1374, 480, 18, 12);
            }

            FillRound(g, new RectangleF(1480, 216, 316, 226), 18, CTealLight, CTealDark, 3.5f);
            MathDraw.Draw(g, "Công suất cơ tổng", 32, true, CTealDark, new RectangleF(1490, 232, 296, 44), 1);
            MathDraw.Draw(g, "$P_{\\rm{cơ}} = (1-s)(P_{\\rm{đt},A} - P_{\\rm{đt},B})$", 27, true, CSlate, new RectangleF(1486, 286, 304, 56), 1);
            MathDraw.Draw(g, "$= M \\cdot \\omega$  (CT 4.15)", 28, false, CGray, new RectangleF(1490, 356, 296, 46), 1);

            using (var pOut = new Pen(CTealDark, 7f)) DrawArrow(g, pOut, 1796, 329, 1882, 329, 22, 14);

            using (var pLf = new Pen(CRed, 5f)) DrawArrow(g, pLf, 1839, 329, 1839, 626, 20, 13);
            FillRound(g, new RectangleF(1624, 634, 434, 236), 16, CRedLight, CRed, 2.8f);
            MathDraw.Draw(g, "Tổn hao cơ & phụ", 32, true, CRed, new RectangleF(1636, 648, 410, 44), 1);
            MathDraw.Draw(g, "• Ma sát ổ bi & quạt gió: $p_{\\rm{cơ}}$\n• Tổn hao phụ bậc cao: $p_f$\n• Tổng tổn hao: $\\rm{Σ}p = P_1 - P_2$", 26, false, CSlate, new RectangleF(1644, 704, 396, 150), 0);

            FillRound(g, new RectangleF(1890, 220, 232, 218), 18, CTealDark);
            MathDraw.Draw(g, "Công suất\nđầu trục", 31, true, Color.White, new RectangleF(1898, 236, 216, 84), 1);
            MathDraw.Draw(g, "$P_2$", 48, true, Color.FromArgb(255, 238, 175), new RectangleF(1898, 324, 216, 56), 1);
            MathDraw.Draw(g, "$\\eta = P_2 / P_1$", 28, true, Color.White, new RectangleF(1898, 382, 216, 44), 1);

            FillRound(g, new RectangleF(38, 906, 2084, 78), 14, Color.White, CBorder, 2.2f);
            MathDraw.Draw(g, "Mở rộng từ Hình 16-7a (GT Máy điện T1, tr. 243): Vì có thêm nhánh ngược (B), $\\eta$ và $\\cos\\varphi$ của ĐC IM 1 pha thấp hơn ĐC 3 pha.",
                30, true, CSlate, new RectangleF(54, 916, 2052, 58), 1);

            bmp.Save(outPath, System.Drawing.Imaging.ImageFormat.Png);
        }
    }

    // 3. Hình 4.4: ĐC chấp hành KĐB 2 pha (Hình 3.14 & Hình 3.15, [3, tr. 49-50])
    public static void GenFig44AcServomotor(string outPath)
    {
        using (var bmp = new Bitmap(2160, 1080))
        using (var g = InitG(bmp))
        {
            FillRound(g, new RectangleF(10, 10, 2140, 1060), 24, CBg, CBorder, 3f);
            MathDraw.Draw(g, "Động cơ chấp hành KĐB 2 pha (AC ServoMotor): Rôto cốc rỗng & Đặc tính chống tự quay [3, tr. 49–50]",
                40, true, CTealDark, new RectangleF(24, 18, 2112, 62), 1);

            RectangleF cardL = new RectangleF(36, 94, 1016, 950);
            FillRound(g, cardL, 20, Color.White, CBorder, 2.5f);
            FillRound(g, new RectangleF(36, 94, 1016, 68), 18, CTealDark);
            MathDraw.Draw(g, "(a) Sơ đồ nguyên lý & Kết cấu rôto cốc rỗng (Hình 3.14)", 33, true, Color.White, new RectangleF(36, 94, 1016, 68), 1);

            float scx = 232f, scy = 326f;
            using (var pS = new Pen(CIndigo, 4.5f))
            {
                DrawCoil(g, pS, 122, 260, 122, 392, 4);
                g.DrawLine(pS, 88, 260, 122, 260); g.DrawLine(pS, 88, 392, 122, 392);
            }
            using (var pC = new Pen(CTealDark, 4.5f))
            {
                DrawCoil(g, pC, 198, 434, 330, 434, 4);
                g.DrawLine(pC, 198, 434, 198, 468); g.DrawLine(pC, 330, 434, 330, 468);
            }
            using (var bR = new SolidBrush(CTealLight)) g.FillEllipse(bR, scx - 42, scy - 42, 84, 84);
            using (var pR = new Pen(CSlate, 3.8f)) g.DrawEllipse(pR, scx - 42, scy - 42, 84, 84);
            MathDraw.Draw(g, "$U_{\\rm{kt}}$", 32, true, CIndigo, new RectangleF(40, 296, 64, 52), 2);
            MathDraw.Draw(g, "$W_{\\rm{kt}}$", 32, true, CIndigo, new RectangleF(132, 224, 72, 44), 0);
            MathDraw.Draw(g, "$W_{\\rm{đk}}$", 32, true, CTealDark, new RectangleF(230, 386, 76, 44), 1);
            MathDraw.Draw(g, "$U_{\\rm{đk}}$", 32, true, CTealDark, new RectangleF(228, 470, 84, 46), 1);
            MathDraw.Draw(g, "Lệch $90^\\circ$ điện", 27, true, CRed, new RectangleF(76, 518, 290, 42), 1);

            float bx = 468f, by = 224f, bw = 548f, bh = 368f;
            using (var bH = new SolidBrush(Color.FromArgb(226, 232, 240))) g.FillRectangle(bH, bx, by, bw, bh);
            using (var pH = new Pen(CSlate, 3.5f)) g.DrawRectangle(pH, bx, by, bw, bh);
            g.FillRectangle(Brushes.White, bx + 36, by + 32, bw - 72, bh - 64);
            using (var bOS = new SolidBrush(Color.FromArgb(170, 188, 210)))
            {
                g.FillRectangle(bOS, bx + 106, by + 32, 300, 56);
                g.FillRectangle(bOS, bx + 106, by + bh - 88, 300, 56);
            }
            using (var bW = new SolidBrush(CIndigo))
            {
                g.FillRectangle(bW, bx + 144, by + 72, 222, 26);
                g.FillRectangle(bW, bx + 144, by + bh - 98, 222, 26);
            }
            using (var bIS = new SolidBrush(Color.FromArgb(186, 204, 224)))
            {
                g.FillRectangle(bIS, bx + 144, by + 132, 368, 104);
                g.FillRectangle(Brushes.White, bx + 144, by + 172, 368, 24);
            }
            using (var pCup = new Pen(CAmber, 12f))
            {
                g.DrawLine(pCup, bx + 108, by + 112, bx + 412, by + 112);
                g.DrawLine(pCup, bx + 108, by + bh - 112, bx + 412, by + bh - 112);
                g.DrawLine(pCup, bx + 108, by + 112, bx + 108, by + bh - 112);
            }
            using (var bSh = new SolidBrush(CGray)) g.FillRectangle(bSh, bx - 64, by + 172, 174, 24);
            using (var pSh = new Pen(CSlate, 2.5f)) g.DrawRectangle(pSh, bx - 64, by + 172, 174, 24);

            MathDraw.Draw(g, "Stato ngoài + Dây quấn", 26, true, CIndigo, new RectangleF(bx + 70, by - 38, 380, 36), 1);
            MathDraw.Draw(g, "Stato trong (cố định)", 25, true, CSlate, new RectangleF(bx + 158, by + 140, 326, 32), 1);
            MathDraw.Draw(g, "Rôto cốc rỗng (nhôm/duyra)", 27, true, CAmber, new RectangleF(bx + 54, by + bh + 12, 430, 38), 1);
            MathDraw.Draw(g, "Trục\nquay", 24, true, CGray, new RectangleF(bx - 96, by + 204, 92, 62), 1);

            FillRound(g, new RectangleF(62, 658, 964, 358), 16, CTealLight, CTealDark, 2.5f);
            MathDraw.Draw(g, "Thông số đặc trưng ĐC chấp hành KĐB 2 pha [3, tr. 49–50]", 32, true, CTealDark, new RectangleF(80, 672, 928, 46), 1);
            MathDraw.Draw(g, "• Công suất bé: $P = 0,1 \\div 300\\,\\rm{W}$; hai cuộn $W_{\\rm{kt}}$ và $W_{\\rm{đk}}$ lệch $90^\\circ$ điện.\n• Rôto hình cốc rỗng bằng nhôm/duyra (vật liệu không dẫn từ, điện trở lớn)\n  quay trong khe hở giữa Stato ngoài và Stato trong ⇒ quán tính cực nhỏ.\n• Khe hở không khí kép lớn ($\\delta = 0,3 \\div 1,4\\,\\rm{mm}$) ⇒ $I_0$ lớn, $\\cos\\varphi$ và $\\eta$ thấp\n  hơn ĐC IM 1 pha động lực nhưng độ nhạy và tuyến tính điều khiển rất cao.", 27, false, CSlate, new RectangleF(82, 728, 924, 274), 0);

            // RIGHT PANEL
            RectangleF cardR = new RectangleF(1084, 94, 1040, 950);
            FillRound(g, cardR, 20, Color.White, CBorder, 2.5f);
            FillRound(g, new RectangleF(1084, 94, 1040, 68), 18, CIndigo);
            MathDraw.Draw(g, "(b) Điều kiện chống tự quay khi mất tín hiệu điều khiển (Hình 3.15)", 33, true, Color.White, new RectangleF(1084, 94, 1040, 68), 1);

            float rx0 = 1178f, rx1 = 2046f, ryMid = 486f, rH = 248f;
            float rW = rx1 - rx0, rxMid = (rx0 + rx1) / 2f;
            using (var pAx = new Pen(CSlate, 4.8f))
            {
                DrawArrow(g, pAx, rx0 - 20, ryMid, rx1 + 26, ryMid, 18, 12);
                DrawArrow(g, pAx, rx1, ryMid + rH + 14, rx1, ryMid - rH - 20, 18, 12);
                g.DrawLine(pAx, rx0, ryMid - rH, rx0, ryMid + rH);
            }
            using (var pDash = new Pen(CGray, 3f) { DashStyle = DashStyle.Dash })
                g.DrawLine(pDash, rxMid, ryMid - rH, rxMid, ryMid + rH);

            MathDraw.Draw(g, "$M$", 38, true, CSlate, new RectangleF(rx1 + 14, ryMid - rH - 36, 56, 46), 0);
            MathDraw.Draw(g, "$s$", 36, true, CSlate, new RectangleF(rx0 - 54, ryMid - 22, 36, 44), 2);
            MathDraw.Draw(g, "$s = 0$", 30, true, CSlate, new RectangleF(rx0 - 30, ryMid + 10, 90, 38), 1);
            MathDraw.Draw(g, "$s = 1$", 30, true, CRed, new RectangleF(rxMid - 42, ryMid + 10, 84, 38), 1);
            MathDraw.Draw(g, "$s = 2$", 30, true, CSlate, new RectangleF(rx1 - 80, ryMid + 10, 84, 38), 1);

            double smServo = 3.5;
            var ptsT = new List<PointF>();
            var ptsN = new List<PointF>();
            var ptsS = new List<PointF>();
            double mScale = 2.0 / (2.0 / smServo + smServo / 2.0);
            for (int i = 0; i <= 200; i++)
            {
                double s = 2.0 * i / 200.0;
                double mT = (s < 0.001) ? 0.0 : (2.0 / (s / smServo + smServo / s)) / mScale;
                double sB = 2.0 - s;
                double mN = (sB < 0.001) ? 0.0 : -(2.0 / (sB / smServo + smServo / sB)) / mScale;
                double mSum = mT + mN;
                float px = rx0 + (float)((s / 2.0) * rW);
                ptsT.Add(new PointF(px, ryMid - (float)(mT * rH * 0.88)));
                ptsN.Add(new PointF(px, ryMid - (float)(mN * rH * 0.88)));
                ptsS.Add(new PointF(px, ryMid - (float)(mSum * rH * 0.88)));
            }
            var shadePts = new List<PointF>();
            shadePts.Add(new PointF(rx0, ryMid));
            for (int i = 0; i <= 100; i++) shadePts.Add(ptsS[i]);
            shadePts.Add(new PointF(rxMid, ryMid));
            using (var bShd = new SolidBrush(Color.FromArgb(42, 192, 57, 43))) g.FillPolygon(bShd, shadePts.ToArray());

            using (var pT = new Pen(CTealDark, 5.5f) { DashStyle = DashStyle.Dash }) g.DrawLines(pT, ptsT.ToArray());
            using (var pN = new Pen(CIndigo, 5.5f) { DashStyle = DashStyle.Dash }) g.DrawLines(pN, ptsN.ToArray());
            using (var pSum = new Pen(CRed, 7.5f)) g.DrawLines(pSum, ptsS.ToArray());

            MathDraw.Draw(g, "$M_T$ (thuận)", 33, true, CTealDark, new RectangleF(1720, 240, 230, 48), 0);
            MathDraw.Draw(g, "$M_N$ (ngược)", 33, true, CIndigo, new RectangleF(1656, 622, 240, 48), 0);
            MathDraw.Draw(g, "$M_{\\rm{Σ}} = M_T + M_N$", 34, true, CRed, new RectangleF(1224, 526, 290, 50), 0);

            FillRound(g, new RectangleF(1196, 224, 412, 98), 14, CRedLight, CRed, 2.5f);
            MathDraw.Draw(g, "Vùng $0 < s < 1$ ($n > 0$):\n$M_{\\rm{Σ}} < 0$ ⇒ Mômen HÃM tự dừng!", 27, true, CRed, new RectangleF(1206, 234, 392, 78), 1);

            // Clean wrapped contrast box (zero overflow, zero raw **)
            FillRound(g, new RectangleF(1110, 762, 988, 254), 16, CIndigoLight, CIndigo, 2.5f);
            MathDraw.Draw(g, "So sánh điều kiện trượt tới hạn $s_m$ giữa hai họ động cơ:", 31, true, CIndigo, new RectangleF(1128, 774, 952, 42), 0);
            MathDraw.Draw(g, "• ĐC IM 1 pha động lực ($s_m \\approx 0,1 \\div 0,2 < 1$): Khi mất pha phụ vẫn có\n  $M_{\\rm{Σ}} > 0$ nên rôto tiếp tục tự quay theo chiều cũ.\n• ĐC chấp hành KĐB 2 pha ($s_m = 3 \\div 4 > 1$): Khi mất $U_{\\rm{đk}}$, luôn có $M_{\\rm{Σ}} < 0$\n  trên toàn miền $0 < s < 1$ ⇒ triệt tiêu tự quay và tuyến tính hóa đặc tính [3].", 26, false, CSlate, new RectangleF(1128, 822, 952, 184), 0);

            bmp.Save(outPath, System.Drawing.Imaging.ImageFormat.Png);
        }
    }

    // 4. Hình 5.1: Đổi ĐC 3 pha sang lưới 1 pha (Hình 21-9, GT Máy điện T1, tr. 325-326)
    public static void GenFig51ThreePhaseToSingle(string outPath)
    {
        using (var bmp = new Bitmap(2160, 1020))
        using (var g = InitG(bmp))
        {
            FillRound(g, new RectangleF(10, 10, 2140, 1000), 24, CBg, CBorder, 3f);
            MathDraw.Draw(g, "Các phương pháp vận hành động cơ KĐB 3 pha trên lưới điện 1 pha (Hình 21-9, GT tr. 325–326)",
                40, true, CTealDark, new RectangleF(24, 18, 2112, 62), 1);

            string[] titles = {
                "(a) Đấu Sao (Y) — Tụ mở máy $C_k$",
                "(b) Đấu Tam giác ($\\Delta$) — Tụ làm việc $C$",
                "(c) Đấu Sao (Y) — Tụ nhánh phụ $C$",
                "(d) Đấu Sao (Y) — Điện trở mở máy $R_k$"
            };
            string[] notes = {
                "2 pha nối tiếp vào $U_1$;\npha 3 qua $C_k$ và khóa khởi động.",
                "Tận dụng áp pha tốt trên lưới\n1 pha 220V bằng tụ điện $C$.",
                "2 pha nối tiếp nguồn $U_1$;\nnhánh pha 3 nối tụ $C$ + khóa.",
                "Dùng điện trở $R_k$ mở máy rẻ\nnhưng $M_{\\rm{kđ}}$ thấp hơn tụ $C$."
            };
            Color[] acc = { CTealDark, CIndigo, CTealDark, CAmber };

            float cardW = 500f, cardH = 740f, gap = 28f, startX = 38f, startY = 104f;
            for (int m = 0; m < 4; m++)
            {
                float x = startX + m * (cardW + gap);
                RectangleF box = new RectangleF(x, startY, cardW, cardH);
                FillRound(g, box, 20, Color.White, acc[m], 3f);
                FillRound(g, new RectangleF(x, startY, cardW, 68), 18, acc[m]);
                MathDraw.Draw(g, titles[m], 28, true, Color.White, new RectangleF(x + 8, startY + 2, cardW - 16, 64), 1);

                float cx = x + cardW * 0.50f;
                float ySrc = startY + 148f;
                using (var pW = new Pen(CSlate, 4.2f))
                {
                    g.FillEllipse(Brushes.White, cx - 108, ySrc - 10, 20, 20); g.DrawEllipse(pW, cx - 108, ySrc - 10, 20, 20);
                    g.FillEllipse(Brushes.White, cx + 88, ySrc - 10, 20, 20); g.DrawEllipse(pW, cx + 88, ySrc - 10, 20, 20);
                }
                // Label cleanly ABOVE source line so horizontal wires NEVER cross behind text
                MathDraw.Draw(g, "$U_1$ (1~)", 33, true, CRed, new RectangleF(cx - 86, ySrc - 56, 172, 42), 1);

                using (var pW = new Pen(CSlate, 4f))
                using (var pC = new Pen(CIndigo, 4.5f))
                using (var pAux = new Pen(CTealDark, 4.5f))
                {
                    if (m == 0)
                    {
                        float yStar = ySrc + 236f, yTopCoil = ySrc + 112f;
                        g.DrawLine(pW, cx - 98, ySrc + 10, cx - 162, ySrc + 10);
                        g.DrawLine(pW, cx - 162, ySrc + 10, cx - 162, yStar + 112);
                        g.DrawLine(pW, cx - 162, yStar + 112, cx - 110, yStar + 112);
                        g.DrawLine(pW, cx + 98, ySrc + 10, cx + 162, ySrc + 10);
                        g.DrawLine(pW, cx + 162, ySrc + 10, cx + 162, yStar + 112);
                        g.DrawLine(pW, cx + 162, yStar + 112, cx + 110, yStar + 112);
                        DrawCoil(g, pC, cx - 110, yStar + 112, cx, yStar, 4);
                        DrawCoil(g, pC, cx + 110, yStar + 112, cx, yStar, 4);
                        DrawCoil(g, pAux, cx, yStar, cx, yTopCoil, 4);
                        g.DrawLine(pW, cx, yTopCoil, cx + 36, yTopCoil);
                        g.DrawLine(pAux, cx + 36, yTopCoil - 22, cx + 36, yTopCoil + 22);
                        g.DrawLine(pAux, cx + 54, yTopCoil - 22, cx + 54, yTopCoil + 22);
                        g.DrawLine(pW, cx + 54, yTopCoil, cx + 92, yTopCoil);
                        g.DrawLine(pW, cx + 92, yTopCoil, cx + 132, yTopCoil - 18);
                        g.DrawLine(pW, cx + 134, yTopCoil, cx + 162, yTopCoil);
                        MathDraw.Draw(g, "$C_k$", 32, true, CTealDark, new RectangleF(cx + 16, yTopCoil - 64, 62, 42), 1);
                        MathDraw.Draw(g, "KĐ", 26, true, CRed, new RectangleF(cx + 96, yTopCoil + 12, 60, 36), 1);
                    }
                    else if (m == 1)
                    {
                        float xL = cx - 118, xR = cx + 118, yTopD = ySrc + 112f, yBotD = ySrc + 326f;
                        g.DrawLine(pW, cx - 98, ySrc + 10, xL, ySrc + 10); g.DrawLine(pW, xL, ySrc + 10, xL, yTopD);
                        g.DrawLine(pW, cx + 98, ySrc + 10, xR, ySrc + 10); g.DrawLine(pW, xR, ySrc + 10, xR, yTopD);
                        DrawCoil(g, pC, xL, yTopD, xR, yTopD, 4);
                        DrawCoil(g, pC, xL, yTopD, cx, yBotD, 4);
                        DrawCoil(g, pAux, xR, yTopD, cx, yBotD, 4);
                        g.DrawLine(pW, cx, yBotD, cx + 148, yBotD);
                        g.DrawLine(pW, cx + 148, yBotD, cx + 148, yBotD - 76);
                        g.DrawLine(pAux, cx + 126, yBotD - 76, cx + 170, yBotD - 76);
                        g.DrawLine(pAux, cx + 126, yBotD - 94, cx + 170, yBotD - 94);
                        g.DrawLine(pW, cx + 148, yBotD - 94, cx + 148, yTopD);
                        g.DrawLine(pW, cx + 148, yTopD, xR, yTopD);
                        MathDraw.Draw(g, "$C$", 34, true, CTealDark, new RectangleF(cx + 168, yBotD - 114, 52, 46), 0);
                    }
                    else if (m == 2)
                    {
                        float yStar = ySrc + 236f, yTopC = ySrc + 104f;
                        g.DrawLine(pW, cx - 98, ySrc + 10, cx - 150, ySrc + 10);
                        g.DrawLine(pW, cx - 150, ySrc + 10, cx - 150, yStar + 112);
                        g.DrawLine(pW, cx - 150, yStar + 112, cx - 96, yStar + 112);
                        g.DrawLine(pW, cx + 98, ySrc + 10, cx, ySrc + 10);
                        g.DrawLine(pW, cx, ySrc + 10, cx, yTopC);
                        DrawCoil(g, pC, cx, yTopC, cx, yStar, 4);
                        DrawCoil(g, pC, cx - 96, yStar + 112, cx, yStar, 4);
                        DrawCoil(g, pAux, cx + 96, yStar + 112, cx, yStar, 4);
                        g.DrawLine(pW, cx + 96, yStar + 112, cx + 148, yStar + 112);
                        g.DrawLine(pW, cx + 148, yStar + 112, cx + 148, yStar + 14);
                        g.DrawLine(pAux, cx + 126, yStar + 14, cx + 170, yStar + 14);
                        g.DrawLine(pAux, cx + 126, yStar - 4, cx + 170, yStar - 4);
                        g.DrawLine(pW, cx + 148, yStar - 4, cx + 148, yTopC + 20);
                        g.DrawLine(pW, cx + 148, yTopC + 20, cx + 132, yTopC - 20);
                        g.DrawLine(pW, cx + 148, yTopC - 26, cx + 148, ySrc + 10);
                        g.DrawLine(pW, cx + 148, ySrc + 10, cx + 98, ySrc + 10);
                        MathDraw.Draw(g, "$C$", 34, true, CTealDark, new RectangleF(cx + 168, yStar - 16, 48, 46), 0);
                    }
                    else
                    {
                        float yStar = ySrc + 236f, yTopC = ySrc + 104f;
                        g.DrawLine(pW, cx - 98, ySrc + 10, cx - 150, ySrc + 10);
                        g.DrawLine(pW, cx - 150, ySrc + 10, cx - 150, yStar + 112);
                        g.DrawLine(pW, cx - 150, yStar + 112, cx - 96, yStar + 112);
                        g.DrawLine(pW, cx + 98, ySrc + 10, cx, ySrc + 10);
                        g.DrawLine(pW, cx, ySrc + 10, cx, yTopC);
                        DrawCoil(g, pC, cx, yTopC, cx, yStar, 4);
                        DrawCoil(g, pC, cx - 96, yStar + 112, cx, yStar, 4);
                        DrawCoil(g, pAux, cx + 96, yStar + 112, cx, yStar, 4);
                        g.DrawLine(pW, cx + 96, yStar + 112, cx + 148, yStar + 112);
                        g.DrawLine(pW, cx + 148, yStar + 112, cx + 148, yStar + 48);
                        FillRound(g, new RectangleF(cx + 132, yStar - 42, 32, 90), 4, CAmberLight, CAmber, 4f);
                        g.DrawLine(pW, cx + 148, yStar - 42, cx + 148, yTopC + 20);
                        g.DrawLine(pW, cx + 148, yTopC + 20, cx + 132, yTopC - 20);
                        g.DrawLine(pW, cx + 148, yTopC - 26, cx + 148, ySrc + 10);
                        g.DrawLine(pW, cx + 148, ySrc + 10, cx + 98, ySrc + 10);
                        MathDraw.Draw(g, "$R_k$", 34, true, CAmber, new RectangleF(cx + 168, yStar - 16, 56, 46), 0);
                    }
                }

                FillRound(g, new RectangleF(x + 20, startY + 596, cardW - 40, 122), 14, CBg, CBorder, 2f);
                MathDraw.Draw(g, notes[m], 27, false, CSlate, new RectangleF(x + 26, startY + 606, cardW - 52, 102), 1);
            }

            FillRound(g, new RectangleF(38, 874, 2084, 108), 16, CRedLight, CRed, 2.8f);
            MathDraw.Draw(g, "Khuyến nghị kỹ thuật – kinh tế (GT Máy điện T1, tr. 326): Khi đổi ĐC 3 pha sang 1 pha kiểu điện dung,\nđặc tính công suất & quá tải suy giảm, chi phí tụ cao ⇒ chỉ nên áp dụng cho ĐC 3 pha có $P_{\\rm{đm}}$ ≤ 1,7 kW.",
                31, true, CRed, new RectangleF(58, 884, 2044, 88), 1);

            bmp.Save(outPath, System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}
