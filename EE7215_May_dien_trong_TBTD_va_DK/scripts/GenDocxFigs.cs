using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

public static class DocxFigGen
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

    static void DrawCoilVert(Graphics g, Pen pen, float x, float yTop, float len, int loops = 4)
    {
        float step = len / loops;
        for (int i = 0; i < loops; i++) g.DrawArc(pen, x - 14, yTop + i * step, 28, step, 270, 180);
    }

    static void DrawCoilHoriz(Graphics g, Pen pen, float xLeft, float y, float len, int loops = 4)
    {
        float step = len / loops;
        for (int i = 0; i < loops; i++) g.DrawArc(pen, xLeft + i * step, y - 14, step, 28, 180, 180);
    }

    // 1. Textbook-exact Hình 21-4 (GT Máy điện T1, tr. 322): downward U1, -E1A=-E'2A, -E1B=-E'2B, zero border overlap
    public static void GenFig41EquivCircuit(string outPath)
    {
        using (var bmp = new Bitmap(1920, 1280))
        using (var g = InitG(bmp))
        {
            FillRound(g, new RectangleF(10, 10, 1900, 1260), 26, CBg, CBorder, 3f);
            MathDraw.Draw(g, "Mạch điện thay thế ĐC KĐB 1 pha (Hình 21-4, GT Máy điện T1, tr. 322)",
                46, true, CTealDark, new RectangleF(24, 18, 1872, 66), 1);

            float xTerm = 114f, yTop = 160f, xBusL = 716f, xBusR = 1026f, yMid = 668f, yBot = 1202f;

            RectangleF boxA = new RectangleF(468, 250, 1412, 386);
            RectangleF boxB = new RectangleF(468, 760, 1412, 392);
            using (var path = RoundedRect(boxA, 22))
            {
                using (var b = new SolidBrush(Color.FromArgb(234, 247, 248))) g.FillPath(b, path);
                using (var p = new Pen(CTeal, 4f) { DashStyle = DashStyle.Dash }) g.DrawPath(p, path);
            }
            using (var path = RoundedRect(boxB, 22))
            {
                using (var b = new SolidBrush(Color.FromArgb(239, 240, 249))) g.FillPath(b, path);
                using (var p = new Pen(CIndigo, 4f) { DashStyle = DashStyle.Dash }) g.DrawPath(p, path);
            }

            using (var pW = new Pen(CSlate, 4.8f))
            {
                g.DrawLine(pW, xTerm + 18, yTop, 285, yTop);
                using (var pInd = new Pen(CIndigo, 5f)) DrawCoilHoriz(g, pInd, 285, yTop, 132, 4);
                g.DrawLine(pW, 417, yTop, 480, yTop);
                FillRound(g, new RectangleF(480, yTop - 20, 128, 40), 4, Color.White, CSlate, 4.5f);
                g.DrawLine(pW, 608, yTop, xBusR, yTop);

                // Forward A branch
                g.DrawLine(pW, xBusL, yTop, xBusL, 316);
                using (var pL = new Pen(CTealDark, 5f)) DrawCoilVert(g, pL, xBusL, 316, 118, 4);
                g.DrawLine(pW, xBusL, 434, xBusL, 474);
                FillRound(g, new RectangleF(xBusL - 20, 474, 40, 114), 4, Color.White, CTealDark, 4.5f);
                g.DrawLine(pW, xBusL, 588, xBusL, yMid);

                g.DrawLine(pW, xBusR, yTop, xBusR, 316);
                using (var pL = new Pen(CTealDark, 5f)) DrawCoilVert(g, pL, xBusR, 316, 118, 4);
                g.DrawLine(pW, xBusR, 434, xBusR, 474);
                FillRound(g, new RectangleF(xBusR - 20, 474, 40, 114), 4, Color.White, CTealDark, 4.5f);
                g.DrawLine(pW, xBusR, 588, xBusR, yMid);

                g.DrawLine(pW, xBusL, yMid, xBusR, yMid);

                // Backward B branch
                g.DrawLine(pW, xBusL, yMid, xBusL, 826);
                using (var pL = new Pen(CIndigo, 5f)) DrawCoilVert(g, pL, xBusL, 826, 118, 4);
                g.DrawLine(pW, xBusL, 944, xBusL, 984);
                FillRound(g, new RectangleF(xBusL - 20, 984, 40, 114), 4, Color.White, CIndigo, 4.5f);
                g.DrawLine(pW, xBusL, 1098, xBusL, yBot);

                g.DrawLine(pW, xBusR, yMid, xBusR, 826);
                using (var pL = new Pen(CIndigo, 5f)) DrawCoilVert(g, pL, xBusR, 826, 118, 4);
                g.DrawLine(pW, xBusR, 944, xBusR, 984);
                FillRound(g, new RectangleF(xBusR - 20, 984, 40, 114), 4, Color.White, CIndigo, 4.5f);
                g.DrawLine(pW, xBusR, 1098, xBusR, yBot);

                g.DrawLine(pW, xTerm + 18, yBot, xBusR, yBot);
            }

            Action<float, float> dot = (dx, dy) => g.FillEllipse(new SolidBrush(CSlate), dx - 8, dy - 8, 16, 16);
            dot(xBusL, yTop); dot(xBusL, yMid); dot(xBusR, yMid); dot(xBusL, yBot);

            using (var pT = new Pen(CSlate, 5.5f))
            {
                g.FillEllipse(Brushes.White, xTerm - 18, yTop - 18, 36, 36); g.DrawEllipse(pT, xTerm - 18, yTop - 18, 36, 36);
                g.FillEllipse(Brushes.White, xTerm - 18, yBot - 18, 36, 36); g.DrawEllipse(pT, xTerm - 18, yBot - 18, 36, 36);
            }

            // Current I1 enters rightward; Voltage drops U1, -E1A=-E'2A, -E1B=-E'2B point DOWNWARD (passive sign convention matching Hình 21-4, GT tr. 322!)
            using (var pI1 = new Pen(CRed, 7f)) DrawArrow(g, pI1, xTerm + 28, yTop, 272, yTop, 20, 14);
            using (var pU1 = new Pen(CIndigo, 5.5f)) DrawArrow(g, pU1, xTerm, yTop + 34, xTerm, yBot - 34, 22, 14);
            using (var pEA = new Pen(CTealDark, 5f)) DrawArrow(g, pEA, 434, 268, 434, 622, 20, 13);
            using (var pEB = new Pen(CIndigo, 5f)) DrawArrow(g, pEB, 434, 778, 434, 1136, 20, 13);

            // Branch currents downward
            using (var pCA = new Pen(CTealDark, 4f)) { DrawArrow(g, pCA, xBusL, 184, xBusL, 240, 15, 10); DrawArrow(g, pCA, xBusR, 184, xBusR, 240, 15, 10); }
            using (var pCB = new Pen(CIndigo, 4f)) { DrawArrow(g, pCB, xBusL, 686, xBusL, 746, 15, 10); DrawArrow(g, pCB, xBusR, 686, xBusR, 746, 15, 10); }

            MathDraw.Draw(g, "$\\dot{I}_1$", 50, true, CRed, new RectangleF(152, 86, 95, 64), 1);
            MathDraw.Draw(g, "$x_1$", 50, true, CIndigo, new RectangleF(308, 90, 82, 58), 1);
            MathDraw.Draw(g, "$r_1$", 50, true, CSlate, new RectangleF(504, 90, 82, 58), 1);
            MathDraw.Draw(g, "$\\dot{U}_1$", 54, true, CIndigo, new RectangleF(12, 632, 92, 72), 2);

            MathDraw.Draw(g, "$-\\dot{E}_{1A} = -\\dot{E}'_{2A}$", 42, true, CTealDark, new RectangleF(116, 412, 308, 66), 2);
            MathDraw.Draw(g, "$-\\dot{E}_{1B} = -\\dot{E}'_{2B}$", 42, true, CIndigo, new RectangleF(116, 924, 308, 66), 2);

            // Positioned cleanly ABOVE dashed boxes with zero overlap
            MathDraw.Draw(g, "$\\dot{I}_{0A}$", 44, true, CTealDark, new RectangleF(572, 174, 128, 58), 2);
            MathDraw.Draw(g, "$-\\dot{I}'_{2A}$", 44, true, CTealDark, new RectangleF(1042, 174, 175, 58), 0);
            MathDraw.Draw(g, "$x_m$", 46, true, CSlate, new RectangleF(576, 344, 114, 56), 2);
            MathDraw.Draw(g, "$r_m$", 46, true, CSlate, new RectangleF(576, 502, 114, 56), 2);
            MathDraw.Draw(g, "$x'_2$", 46, true, CSlate, new RectangleF(894, 344, 108, 56), 2);
            MathDraw.Draw(g, "$\\frac{r'_2}{s}$", 46, true, CTealDark, new RectangleF(876, 476, 126, 106), 2);

            MathDraw.Draw(g, "$\\dot{I}_{0B}$", 44, true, CIndigo, new RectangleF(572, 682, 128, 58), 2);
            MathDraw.Draw(g, "$-\\dot{I}'_{2B}$", 44, true, CIndigo, new RectangleF(1042, 682, 175, 58), 0);
            MathDraw.Draw(g, "$x_m$", 46, true, CSlate, new RectangleF(576, 854, 114, 56), 2);
            MathDraw.Draw(g, "$r_m$", 46, true, CSlate, new RectangleF(576, 1012, 114, 56), 2);
            MathDraw.Draw(g, "$x'_2$", 46, true, CSlate, new RectangleF(894, 854, 108, 56), 2);
            MathDraw.Draw(g, "$\\frac{r'_2}{2 - s}$", 44, true, CIndigo, new RectangleF(832, 986, 170, 106), 2);

            MathDraw.Draw(g, "THÀNH PHẦN THUẬN (A)", 46, true, CTealDark, new RectangleF(1120, 268, 740, 56), 1);
            MathDraw.Draw(g, "Hệ số trượt $s$  •  $f_{2A} = s\\,f_1$", 42, false, CSlate, new RectangleF(1120, 334, 740, 52), 1);
            MathDraw.Draw(g, "$Z'_{2A} = \\frac{r'_2}{s} + j x'_2$", 46, true, CSlate, new RectangleF(1120, 404, 740, 110), 1);
            MathDraw.Draw(g, "⇒ Sinh mômen quay thuận $M_A$", 43, true, CTealDark, new RectangleF(1120, 542, 740, 56), 1);

            MathDraw.Draw(g, "THÀNH PHẦN NGƯỢC (B)", 46, true, CIndigo, new RectangleF(1120, 778, 740, 56), 1);
            MathDraw.Draw(g, "Hệ số trượt $2-s$  •  $f_{2B} = (2-s)f_1$", 42, false, CSlate, new RectangleF(1120, 844, 740, 52), 1);
            MathDraw.Draw(g, "$Z'_{2B} = \\frac{r'_2}{2 - s} + j x'_2$", 46, true, CSlate, new RectangleF(1120, 914, 740, 110), 1);
            MathDraw.Draw(g, "⇒ Sinh mômen hãm ngược $-M_B$", 43, true, CRed, new RectangleF(1120, 1054, 740, 56), 1);

            bmp.Save(outPath, System.Drawing.Imaging.ImageFormat.Png);
        }
    }

    // 2. Composed real Stator & real Squirrel-Cage Rotor photo figure (from DKTD slides 24-25)
    public static void GenFig19RealPhotos(string statorImgPath, string rotorImgPath, string outPath)
    {
        using (var bmp = new Bitmap(2200, 960))
        using (var g = InitG(bmp))
        {
            FillRound(g, new RectangleF(10, 10, 2180, 940), 22, CBg, CBorder, 3f);
            RectangleF cardL = new RectangleF(38, 36, 1044, 888);
            RectangleF cardR = new RectangleF(1118, 36, 1044, 888);
            FillRound(g, cardL, 18, Color.White, CBorder, 2.5f);
            FillRound(g, cardR, 18, Color.White, CBorder, 2.5f);

            Action<string, RectangleF> drawFit = (path, box) => {
                using (var img = Image.FromFile(path))
                {
                    float scale = Math.Min(box.Width / img.Width, box.Height / img.Height);
                    float w = img.Width * scale, h = img.Height * scale;
                    float x = box.X + (box.Width - w) / 2f, y = box.Y + (box.Height - h) / 2f;
                    g.DrawImage(img, x, y, w, h);
                    using (var p = new Pen(CBorder, 2f)) g.DrawRectangle(p, x, y, w, h);
                }
            };

            drawFit(statorImgPath, new RectangleF(cardL.X + 26, cardL.Y + 26, cardL.Width - 52, 720));
            drawFit(rotorImgPath, new RectangleF(cardR.X + 26, cardR.Y + 26, cardR.Width - 52, 720));

            MathDraw.Draw(g, "(a) Stato thực tế:\nVỏ máy, lõi thép KTĐ, rãnh, cách điện và dây quấn",
                34, true, CTealDark, new RectangleF(cardL.X + 20, cardL.Y + 754, cardL.Width - 40, 120), 1);
            MathDraw.Draw(g, "(b) Rôto lồng sóc thực tế:\nLõi thép ghép, thanh dẫn nhôm vát nghiêng, vòng ngắn mạch",
                34, true, CIndigo, new RectangleF(cardR.X + 20, cardR.Y + 754, cardR.Width - 40, 120), 1);

            bmp.Save(outPath, System.Drawing.Imaging.ImageFormat.Png);
        }
    }

    // 3. Wrap Slide31 comparison infographic with a crisp 5-swatch Color-Coded Structural Legend bar at the top!
    public static void GenFig51Compare8WithLegend(string baseComparePath, string outPath)
    {
        using (var src = Image.FromFile(baseComparePath))
        using (var bmp = new Bitmap(src.Width, src.Height + 104))
        using (var g = InitG(bmp))
        {
            g.Clear(Color.White);
            FillRound(g, new RectangleF(8, 8, bmp.Width - 16, 84), 16, CBg, CBorder, 2.5f);
            MathDraw.Draw(g, "MÀU CẤU TẠO:", 28, true, CSlate, new RectangleF(24, 22, 232, 56), 0);

            var items = new Tuple<Color, string>[] {
                Tuple.Create(Color.FromArgb(205, 218, 232), "Lõi thép KTĐ"),
                Tuple.Create(CIndigo, "Dây quấn Stato"),
                Tuple.Create(CTealDark, "Rôto lồng sóc / Răng từ"),
                Tuple.Create(CRed, "Nam châm N–S / Phản hồi"),
                Tuple.Create(CAmber, "Hall / Áp điện / Tuyến tính")
            };
            float lx = 264f;
            float[] widths = { 268f, 300f, 434f, 456f, 480f };
            for (int i = 0; i < items.Length; i++)
            {
                using (var b = new SolidBrush(items[i].Item1)) g.FillRectangle(b, lx, 34, 30, 30);
                using (var p = new Pen(CSlate, 2f)) g.DrawRectangle(p, lx, 34, 30, 30);
                MathDraw.Draw(g, items[i].Item2, 27, true, CSlate, new RectangleF(lx + 40, 24, widths[i] - 40, 52), 0);
                lx += widths[i];
            }

            g.DrawImage(src, 0, 100, src.Width, src.Height);
            bmp.Save(outPath, System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}
