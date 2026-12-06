using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    internal static class DashboardCharts
    {
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
        private static readonly Color ChartBg = Color.FromArgb(224, 238, 255);

        public static Panel TaoBieuDoDoanhThu(IReadOnlyList<(DateTime Ngay, decimal DoanhThu)> duLieu)
        {
            BufferedPanel pnl = new BufferedPanel { Dock = DockStyle.Fill, BackColor = ChartBg };
            pnl.Paint += (s, e) => VeDoanhThu(e.Graphics, pnl, duLieu);
            return pnl;
        }

        public static Panel TaoBieuDoTrangThaiPhong(int trong, int dangO, int daDat, int dangDon, int baoTri)
        {
            BufferedPanel pnl = new BufferedPanel { Dock = DockStyle.Fill, BackColor = ChartBg };
            pnl.Paint += (s, e) => VeTrangThaiPhong(e.Graphics, pnl, trong, dangO, daDat, dangDon, baoTri);
            return pnl;
        }

        private static void VeDoanhThu(Graphics g, Control pnl, IReadOnlyList<(DateTime Ngay, decimal DoanhThu)> duLieu)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float scale = pnl.DeviceDpi / 96f;
            Rectangle area = pnl.ClientRectangle;
            if (area.Width < 120 || area.Height < 90 || duLieu == null || duLieu.Count == 0) return;

            decimal maxVal = 0;
            foreach (var d in duLieu)
                if (d.DoanhThu > maxVal) maxVal = d.DoanhThu;

            using Font fAxis = new Font("Segoe UI", 8.5F);
            using Font fValue = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using Font fDay = new Font("Segoe UI", 8.5F);
            using Font fToday = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            if (maxVal <= 0)
            {
                using SolidBrush emptyBrush = new SolidBrush(Color.FromArgb(148, 163, 184));
                using StringFormat center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Chưa có doanh thu trong 7 ngày gần nhất", fToday, emptyBrush, area, center);
                return;
            }

            int left = (int)Math.Round(56 * scale);
            int right = (int)Math.Round(16 * scale);
            int top = (int)Math.Round(28 * scale);
            int bottom = (int)Math.Round(38 * scale);
            Rectangle plot = new Rectangle(left, top, area.Width - left - right, area.Height - top - bottom);
            if (plot.Width < 60 || plot.Height < 40) return;

            decimal niceMax = LamTronTruc(maxVal);

            using SolidBrush axisBrush = new SolidBrush(Color.FromArgb(51, 65, 85));
            using Pen gridPen = new Pen(Color.FromArgb(186, 212, 245), 1f);
            for (int i = 0; i <= 4; i++)
            {
                float pct = i / 4f;
                int y = plot.Bottom - (int)Math.Round(plot.Height * pct);
                g.DrawLine(gridPen, plot.Left, y, plot.Right, y);

                string nhan = DinhDangTien(niceMax * (decimal)pct);
                SizeF co = g.MeasureString(nhan, fAxis);
                g.DrawString(nhan, fAxis, axisBrush, plot.Left - co.Width - 6 * scale, y - co.Height / 2f);
            }

            using Pen axisPen = new Pen(Color.FromArgb(100, 116, 139), 1.5f);
            g.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom);
            g.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

            int slot = plot.Width / duLieu.Count;
            int barWidth = Math.Max(14, (int)Math.Round(Math.Min(slot * 0.52, 42 * scale)));

            using SolidBrush barBrush = new SolidBrush(Color.FromArgb(59, 130, 246));
            using SolidBrush todayBrush = new SolidBrush(Color.FromArgb(29, 78, 216));
            using Pen barBorder = new Pen(Color.FromArgb(30, 64, 175), 1f);
            using SolidBrush valBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
            using StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center };

            for (int i = 0; i < duLieu.Count; i++)
            {
                var d = duLieu[i];
                int cx = plot.Left + slot * i + slot / 2;
                int x = cx - barWidth / 2;
                bool laHomNay = d.Ngay.Date == DateTime.Today;

                int cao = (int)Math.Round(plot.Height * ((double)d.DoanhThu / (double)niceMax));
                if (d.DoanhThu > 0)
                {
                    if (cao < 4) cao = 4;
                    Rectangle barRect = new Rectangle(x, plot.Bottom - cao, barWidth, cao);
                    g.FillRectangle(laHomNay ? todayBrush : barBrush, barRect);
                    g.DrawRectangle(barBorder, barRect);

                    string strVal = DinhDangTien(d.DoanhThu);
                    SizeF szVal = g.MeasureString(strVal, fValue);
                    float vy = Math.Max(2, barRect.Top - szVal.Height - 2 * scale);
                    g.DrawString(strVal, fValue, valBrush, new RectangleF(cx - slot / 2f, vy, slot, szVal.Height + 2), sfCenter);
                }

                string strDate = laHomNay ? $"{d.Ngay:dd/MM}\n(Hôm nay)" : $"{ThuViet(d.Ngay)}\n{d.Ngay:dd/MM}";
                g.DrawString(strDate, laHomNay ? fToday : fDay, laHomNay ? todayBrush : axisBrush,
                    new RectangleF(cx - slot / 2f, plot.Bottom + 4 * scale, slot, bottom - 4 * scale), sfCenter);
            }
        }

        private static void VeTrangThaiPhong(Graphics g, Control pnl,
            int trong, int dangO, int daDat, int dangDon, int baoTri)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float scale = pnl.DeviceDpi / 96f;
            Rectangle area = pnl.ClientRectangle;
            if (area.Width < 160 || area.Height < 100) return;

            var muc = new (string Ten, int SoLuong, Color Mau)[]
            {
                ("Trống", trong, Color.FromArgb(34, 197, 94)),
                ("Đang ở", dangO, Color.FromArgb(59, 130, 246)),
                ("Đã đặt", daDat, Color.FromArgb(245, 158, 11)),
                ("Đang dọn", dangDon, Color.FromArgb(148, 163, 184)),
                ("Bảo trì", baoTri, Color.FromArgb(239, 68, 68))
            };
            int tong = trong + dangO + daDat + dangDon + baoTri;

            int pad = (int)Math.Round(16 * scale);
            int pieSize = (int)Math.Round(Math.Min(area.Height - pad * 2, area.Width * 0.44f));
            if (pieSize < 80) return;

            Rectangle pieRect = new Rectangle(pad, (area.Height - pieSize) / 2, pieSize, pieSize);

            if (tong <= 0)
            {
                using SolidBrush emptyBg = new SolidBrush(Color.FromArgb(226, 232, 240));
                g.FillEllipse(emptyBg, pieRect);
            }
            else
            {
                float gocBatDau = -90f;
                using Pen sliceSep = new Pen(ChartBg, 1.5f);
                foreach (var item in muc)
                {
                    if (item.SoLuong <= 0) continue;
                    float gocMo = 360f * item.SoLuong / tong;
                    using SolidBrush brush = new SolidBrush(item.Mau);
                    g.FillPie(brush, pieRect, gocBatDau, gocMo);
                    if (gocMo < 359.5f)
                        g.DrawPie(sliceSep, pieRect, gocBatDau, gocMo);
                    gocBatDau += gocMo;
                }
                using Pen pieBorder = new Pen(Color.FromArgb(203, 213, 225), 1f);
                g.DrawEllipse(pieBorder, pieRect);
            }

            int legendX = pieRect.Right + (int)Math.Round(22 * scale);
            int legendRight = area.Right - pad;
            if (legendRight - legendX < 100) return;

            using Font fLegend = new Font("Segoe UI", 9.5F);
            using Font fCount = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            using SolidBrush textBrush = new SolidBrush(Color.FromArgb(30, 41, 59));
            using Pen boxBorder = new Pen(Color.FromArgb(148, 163, 184), 1f);

            int rowH = Math.Min((int)Math.Round(34 * scale), (area.Height - pad * 2) / muc.Length);
            int startY = (area.Height - rowH * muc.Length) / 2;
            int boxSize = (int)Math.Round(12 * scale);

            for (int i = 0; i < muc.Length; i++)
            {
                var item = muc[i];
                int y = startY + i * rowH;
                int cy = y + rowH / 2;
                float pct = tong > 0 ? (item.SoLuong * 100f / tong) : 0f;

                Rectangle colorBox = new Rectangle(legendX, cy - boxSize / 2, boxSize, boxSize);
                using (SolidBrush b = new SolidBrush(item.Mau))
                    g.FillRectangle(b, colorBox);
                g.DrawRectangle(boxBorder, colorBox);

                g.DrawString(item.Ten, fLegend, textBrush, legendX + boxSize + 8 * scale, cy - fLegend.Height / 2f);

                string valText = $"{item.SoLuong} ({pct:0}%)";
                SizeF szVal = g.MeasureString(valText, fCount);
                g.DrawString(valText, fCount, textBrush, legendRight - szVal.Width, cy - szVal.Height / 2f);
            }
        }

        private static decimal LamTronTruc(decimal giaTri)
        {
            if (giaTri <= 0) return 1;
            double mu = Math.Floor(Math.Log10((double)giaTri));
            double luyThua = Math.Pow(10, mu);
            double phan = (double)giaTri / luyThua;
            double lamTron = phan <= 1 ? 1 : phan <= 2 ? 2 : phan <= 5 ? 5 : 10;
            return (decimal)(lamTron * luyThua);
        }

        private static string DinhDangTien(decimal giaTri)
        {
            if (giaTri >= 1_000_000_000m)
                return (giaTri / 1_000_000_000m).ToString("0.#", Vi) + " tỷ";
            if (giaTri >= 1_000_000m)
                return (giaTri / 1_000_000m).ToString("0.#", Vi) + " tr";
            if (giaTri >= 1_000m)
                return (giaTri / 1_000m).ToString("0.#", Vi) + " k";
            return giaTri.ToString("0", Vi);
        }

        private static string ThuViet(DateTime ngay) => ngay.DayOfWeek switch
        {
            DayOfWeek.Monday => "T2",
            DayOfWeek.Tuesday => "T3",
            DayOfWeek.Wednesday => "T4",
            DayOfWeek.Thursday => "T5",
            DayOfWeek.Friday => "T6",
            DayOfWeek.Saturday => "T7",
            _ => "CN"
        };

        private sealed class BufferedPanel : Panel
        {
            public BufferedPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }
    }
}
