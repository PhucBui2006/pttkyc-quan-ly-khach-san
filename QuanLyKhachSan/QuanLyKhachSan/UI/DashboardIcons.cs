using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace QuanLyKhachSan
{
    /// <summary>
    /// Tạo icon đa sắc nét bằng GDI+ cho các thẻ KPI và tab trên Dashboard.
    /// </summary>
    internal static class DashboardIcons
    {
        public static Bitmap TaoIconKPI(string loai, int size = 64)
        {
            Bitmap bmp = new Bitmap(size, size);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            float s = size / 64f;

            switch (loai)
            {
                case "phongtrong":
                    VeIconPhongTrong(g, s);
                    break;
                case "dango":
                    VeIconDangO(g, s);
                    break;
                case "dondep":
                    VeIconDonDep(g, s);
                    break;
                case "doanhthu":
                    VeIconDoanhThu(g, s);
                    break;
            }
            return bmp;
        }

        public static Bitmap TaoIconTab(string loai, int size = 22)
        {
            Bitmap bmp = new Bitmap(size, size);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            float s = size / 24f;

            switch (loai)
            {
                case "nhanphong":
                    VeTabNhanPhong(g, s);
                    break;
                case "traphong":
                    VeTabTraPhong(g, s);
                    break;
                case "loaiphong":
                    VeTabLoaiPhong(g, s);
                    break;
                case "buong":
                    VeTabBuong(g, s);
                    break;
            }
            return bmp;
        }

        private static void VeIconPhongTrong(Graphics g, float s)
        {
            // Giường khách sạn đa sắc + huy hiệu chìa khóa vàng/xanh
            using (var bg = new LinearGradientBrush(new RectangleF(4 * s, 4 * s, 56 * s, 56 * s),
                Color.FromArgb(70, 255, 255, 255), Color.FromArgb(20, 255, 255, 255), 45f))
                g.FillEllipse(bg, 4 * s, 4 * s, 56 * s, 56 * s);

            // Khung đầu giường (vàng cam)
            using (var bHead = new LinearGradientBrush(new RectangleF(10 * s, 22 * s, 10 * s, 26 * s),
                Color.FromArgb(253, 224, 71), Color.FromArgb(245, 158, 11), 90f))
                FillRoundRect(g, bHead, 10 * s, 22 * s, 9 * s, 26 * s, 3 * s);

            // Nệm trắng + chăn xanh ngọc
            using (var bPillow = new SolidBrush(Color.White))
                FillRoundRect(g, bPillow, 20 * s, 26 * s, 11 * s, 7 * s, 3 * s);

            using (var bBlanket = new LinearGradientBrush(new RectangleF(19 * s, 33 * s, 35 * s, 11 * s),
                Color.FromArgb(56, 189, 248), Color.FromArgb(14, 165, 233), 0f))
                FillRoundRect(g, bBlanket, 19 * s, 33 * s, 35 * s, 11 * s, 3 * s);

            // Chân giường
            using (var bLeg = new SolidBrush(Color.FromArgb(251, 191, 36)))
            {
                g.FillRectangle(bLeg, 12 * s, 44 * s, 4 * s, 6 * s);
                g.FillRectangle(bLeg, 48 * s, 44 * s, 4 * s, 6 * s);
            }

            // Huy hiệu check xanh lá + viền trắng nổi bật
            using (var bBadge = new LinearGradientBrush(new RectangleF(38 * s, 10 * s, 20 * s, 20 * s),
                Color.FromArgb(134, 239, 172), Color.FromArgb(34, 197, 94), 45f))
                g.FillEllipse(bBadge, 38 * s, 10 * s, 20 * s, 20 * s);
            using (var pWhite = new Pen(Color.White, 2f * s))
                g.DrawEllipse(pWhite, 38 * s, 10 * s, 20 * s, 20 * s);
            using (var pTick = new Pen(Color.White, 2.8f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                g.DrawLines(pTick, new[] { new PointF(43 * s, 20 * s), new PointF(47 * s, 24 * s), new PointF(53 * s, 16 * s) });
        }

        private static void VeIconDangO(Graphics g, float s)
        {
            // Mái nhà san hô + khách + thẻ phòng vàng
            using (var bg = new LinearGradientBrush(new RectangleF(4 * s, 4 * s, 56 * s, 56 * s),
                Color.FromArgb(70, 255, 255, 255), Color.FromArgb(20, 255, 255, 255), 45f))
                g.FillEllipse(bg, 4 * s, 4 * s, 56 * s, 56 * s);

            // Thân nhà xanh ngọc sáng
            using (var bWall = new LinearGradientBrush(new RectangleF(14 * s, 27 * s, 36 * s, 25 * s),
                Color.FromArgb(224, 242, 254), Color.FromArgb(125, 211, 252), 90f))
                FillRoundRect(g, bWall, 14 * s, 27 * s, 36 * s, 25 * s, 4 * s);

            // Mái nhà cam san hô
            PointF[] roof = { new PointF(9 * s, 30 * s), new PointF(32 * s, 11 * s), new PointF(55 * s, 30 * s) };
            using (var bRoof = new LinearGradientBrush(new RectangleF(9 * s, 11 * s, 46 * s, 19 * s),
                Color.FromArgb(251, 146, 60), Color.FromArgb(239, 68, 68), 0f))
                g.FillPolygon(bRoof, roof);
            using (var pRoof = new Pen(Color.White, 2f * s) { LineJoin = LineJoin.Round })
                g.DrawPolygon(pRoof, roof);

            // Cửa gỗ vàng + người ở bên trong
            using (var bHead = new SolidBrush(Color.FromArgb(250, 204, 21)))
                g.FillEllipse(bHead, 26 * s, 31 * s, 12 * s, 12 * s);
            using (var bBody = new LinearGradientBrush(new RectangleF(21 * s, 43 * s, 22 * s, 9 * s),
                Color.FromArgb(244, 114, 182), Color.FromArgb(219, 39, 119), 0f))
                FillRoundRect(g, bBody, 21 * s, 43 * s, 22 * s, 9 * s, 4 * s);
        }

        private static void VeIconDonDep(Graphics g, float s)
        {
            // Chổi lau đa sắc + ngôi sao lấp lánh
            using (var bg = new LinearGradientBrush(new RectangleF(4 * s, 4 * s, 56 * s, 56 * s),
                Color.FromArgb(70, 255, 255, 255), Color.FromArgb(20, 255, 255, 255), 45f))
                g.FillEllipse(bg, 4 * s, 4 * s, 56 * s, 56 * s);

            // Cán chổi xanh dương sáng
            using (var pHandle = new Pen(Color.FromArgb(56, 189, 248), 5.5f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawLine(pHandle, 46 * s, 12 * s, 27 * s, 34 * s);

            // Đai nối đỏ cam
            using (var pCollar = new Pen(Color.FromArgb(249, 115, 22), 6f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawLine(pCollar, 22 * s, 30 * s, 32 * s, 38 * s);

            // Đầu chổi vàng rực
            PointF[] bristles = {
                new PointF(21 * s, 31 * s), new PointF(31 * s, 39 * s),
                new PointF(21 * s, 53 * s), new PointF(10 * s, 44 * s)
            };
            using (var bBristle = new LinearGradientBrush(new RectangleF(10 * s, 31 * s, 22 * s, 22 * s),
                Color.FromArgb(254, 240, 138), Color.FromArgb(250, 204, 21), 45f))
                g.FillPolygon(bBristle, bristles);
            using (var pEdge = new Pen(Color.White, 1.5f * s) { LineJoin = LineJoin.Round })
                g.DrawPolygon(pEdge, bristles);

            // Các tia lấp lánh trắng & xanh ngọc
            VeSaoLapLanh(g, 18 * s, 17 * s, 6 * s, Color.FromArgb(165, 243, 252));
            VeSaoLapLanh(g, 48 * s, 36 * s, 7 * s, Color.White);
            VeSaoLapLanh(g, 39 * s, 49 * s, 4.5f * s, Color.FromArgb(253, 224, 71));
        }

        private static void VeIconDoanhThu(Graphics g, float s)
        {
            // Biểu đồ cột 4 màu + mũi tên tăng trưởng vàng/đỏ (kiểu hình mẫu)
            using (var bg = new LinearGradientBrush(new RectangleF(4 * s, 4 * s, 56 * s, 56 * s),
                Color.FromArgb(70, 255, 255, 255), Color.FromArgb(20, 255, 255, 255), 45f))
                g.FillEllipse(bg, 4 * s, 4 * s, 56 * s, 56 * s);

            // 4 cột đa sắc
            using (var b1 = new SolidBrush(Color.FromArgb(56, 189, 248)))
                FillRoundRect(g, b1, 12 * s, 36 * s, 8 * s, 14 * s, 2 * s);
            using (var b2 = new SolidBrush(Color.FromArgb(74, 222, 128)))
                FillRoundRect(g, b2, 23 * s, 30 * s, 8 * s, 20 * s, 2 * s);
            using (var b3 = new SolidBrush(Color.FromArgb(250, 204, 21)))
                FillRoundRect(g, b3, 34 * s, 23 * s, 8 * s, 27 * s, 2 * s);
            using (var b4 = new SolidBrush(Color.FromArgb(251, 146, 60)))
                FillRoundRect(g, b4, 45 * s, 16 * s, 8 * s, 34 * s, 2 * s);

            // Đường mũi tên trắng/vàng đi lên
            using (var pArrow = new Pen(Color.White, 3f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                g.DrawLines(pArrow, new[] { new PointF(13 * s, 29 * s), new PointF(28 * s, 20 * s), new PointF(37 * s, 22 * s), new PointF(51 * s, 10 * s) });

            using (var pHead = new Pen(Color.FromArgb(254, 240, 138), 3f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawLine(pHead, 44 * s, 10 * s, 51 * s, 10 * s);
                g.DrawLine(pHead, 51 * s, 10 * s, 51 * s, 17 * s);
            }
        }

        private static void VeTabNhanPhong(Graphics g, float s)
        {
            // Lịch + dấu check xanh lá
            using (var bBody = new SolidBrush(Color.White))
                FillRoundRect(g, bBody, 3 * s, 4 * s, 18 * s, 17 * s, 3 * s);
            using (var bTop = new SolidBrush(Color.FromArgb(239, 68, 68)))
                FillRoundRect(g, bTop, 3 * s, 4 * s, 18 * s, 6 * s, 2 * s);
            using (var pBorder = new Pen(Color.FromArgb(30, 58, 138), 1.2f * s))
                g.DrawRectangle(pBorder, 3 * s, 4 * s, 18 * s, 17 * s);
            using (var pTick = new Pen(Color.FromArgb(22, 163, 74), 2.4f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                g.DrawLines(pTick, new[] { new PointF(7 * s, 14 * s), new PointF(10.5f * s, 17.5f * s), new PointF(17 * s, 11.5f * s) });
        }

        private static void VeTabTraPhong(Graphics g, float s)
        {
            // Đồng hồ vàng cam + kim đỏ
            using (var bClock = new LinearGradientBrush(new RectangleF(2 * s, 2 * s, 20 * s, 20 * s),
                Color.FromArgb(254, 240, 138), Color.FromArgb(245, 158, 11), 45f))
                g.FillEllipse(bClock, 2 * s, 2 * s, 20 * s, 20 * s);
            using (var pRim = new Pen(Color.FromArgb(180, 83, 9), 1.4f * s))
                g.DrawEllipse(pRim, 2 * s, 2 * s, 20 * s, 20 * s);
            using (var pHand = new Pen(Color.FromArgb(220, 38, 38), 2.2f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawLine(pHand, 12 * s, 12 * s, 12 * s, 6.5f * s);
                g.DrawLine(pHand, 12 * s, 12 * s, 16.5f * s, 14 * s);
            }
        }

        private static void VeTabLoaiPhong(Graphics g, float s)
        {
            // Tòa nhà khách sạn đa sắc
            using (var bBuild = new LinearGradientBrush(new RectangleF(4 * s, 3 * s, 16 * s, 18 * s),
                Color.FromArgb(56, 189, 248), Color.FromArgb(37, 99, 235), 90f))
                FillRoundRect(g, bBuild, 4 * s, 3 * s, 16 * s, 18 * s, 2 * s);
            using (var bRoof = new SolidBrush(Color.FromArgb(249, 115, 22)))
                g.FillRectangle(bRoof, 3 * s, 2 * s, 18 * s, 3.5f * s);
            using (var bWin = new SolidBrush(Color.FromArgb(253, 224, 71)))
            {
                g.FillRectangle(bWin, 7 * s, 8 * s, 3.5f * s, 3.5f * s);
                g.FillRectangle(bWin, 13.5f * s, 8 * s, 3.5f * s, 3.5f * s);
                g.FillRectangle(bWin, 7 * s, 14 * s, 3.5f * s, 3.5f * s);
                g.FillRectangle(bWin, 13.5f * s, 14 * s, 3.5f * s, 3.5f * s);
            }
        }

        private static void VeTabBuong(Graphics g, float s)
        {
            // Chổi + sao lấp lánh cỡ nhỏ
            using (var pHandle = new Pen(Color.FromArgb(14, 165, 233), 2.8f * s) { StartCap = LineCap.Round })
                g.DrawLine(pHandle, 18 * s, 4 * s, 10 * s, 13 * s);
            using (var pCollar = new Pen(Color.FromArgb(239, 68, 68), 3.2f * s) { StartCap = LineCap.Round })
                g.DrawLine(pCollar, 8 * s, 11 * s, 12 * s, 15 * s);
            PointF[] br = { new PointF(8 * s, 12 * s), new PointF(12 * s, 15 * s), new PointF(7 * s, 21 * s), new PointF(3 * s, 18 * s) };
            using (var bBr = new SolidBrush(Color.FromArgb(250, 204, 21)))
                g.FillPolygon(bBr, br);
            VeSaoLapLanh(g, 18 * s, 16 * s, 3.5f * s, Color.FromArgb(34, 197, 94));
        }

        private static void VeSaoLapLanh(Graphics g, float cx, float cy, float r, Color mau)
        {
            PointF[] pts = {
                new PointF(cx, cy - r), new PointF(cx + r * 0.3f, cy - r * 0.3f),
                new PointF(cx + r, cy), new PointF(cx + r * 0.3f, cy + r * 0.3f),
                new PointF(cx, cy + r), new PointF(cx - r * 0.3f, cy + r * 0.3f),
                new PointF(cx - r, cy), new PointF(cx - r * 0.3f, cy - r * 0.3f)
            };
            using SolidBrush b = new SolidBrush(mau);
            g.FillPolygon(b, pts);
        }

        private static void FillRoundRect(Graphics g, Brush brush, float x, float y, float w, float h, float r)
        {
            using GraphicsPath path = new GraphicsPath();
            float d = r * 2;
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + w - d, y, d, d, 270, 90);
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            path.AddArc(x, y + h - d, d, d, 90, 90);
            path.CloseFigure();
            g.FillPath(brush, path);
        }
    }
}
