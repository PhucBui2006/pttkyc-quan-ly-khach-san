using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace QuanLyKhachSan
{
    public partial class FrmMain
    {
        /// <summary>
        /// Vẽ icon vector GDI+ nét đậm, mảng khối đặc sắc nét (chuẩn phong cách TCSOFT HOTEL).
        /// </summary>
        private static void DrawSidebarIcon(Graphics g, NavIcon icon, Rectangle bounds, Color color, Color bgColor)
        {
            GraphicsState state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float s = Math.Min(bounds.Width, bounds.Height) / 24f;
            g.TranslateTransform(bounds.X, bounds.Y);

            using var pen = new Pen(color, Math.Max(2.2f, 2.5f * s))
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            using var cutPen = new Pen(bgColor, Math.Max(1.8f, 2.0f * s))
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            using var fill = new SolidBrush(color);
            using var cutFill = new SolidBrush(bgColor);

            switch (icon)
            {
                case NavIcon.TongQuan:
                    // Ngôi nhà đặc sắc nét + cửa khoét
                    {
                        var roof = new[]
                        {
                            new PointF(2.5f * s, 11.5f * s),
                            new PointF(12 * s, 3 * s),
                            new PointF(21.5f * s, 11.5f * s)
                        };
                        g.DrawLines(pen, roof);
                        var house = new[]
                        {
                            new PointF(5 * s, 10.5f * s),
                            new PointF(12 * s, 4.5f * s),
                            new PointF(19 * s, 10.5f * s),
                            new PointF(19 * s, 20.5f * s),
                            new PointF(5 * s, 20.5f * s)
                        };
                        g.FillPolygon(fill, house);
                        FillRoundRect(g, cutFill, 9.8f * s, 13.5f * s, 4.4f * s, 7f * s, 1f * s);
                        g.FillRectangle(fill, 15.8f * s, 4.5f * s, 2.5f * s, 4f * s);
                    }
                    break;

                case NavIcon.SoDoPhong:
                    // Sơ đồ phòng (khung đậm chia 4 phòng rõ ràng)
                    DrawRoundRect(g, pen, null, 3 * s, 3 * s, 18 * s, 18 * s, 2.4f * s);
                    g.DrawLine(pen, 12 * s, 3 * s, 12 * s, 9.5f * s);
                    g.DrawLine(pen, 12 * s, 14.5f * s, 12 * s, 21 * s);
                    g.DrawLine(pen, 3 * s, 12 * s, 9f * s, 12 * s);
                    g.DrawLine(pen, 15f * s, 12 * s, 21 * s, 12 * s);
                    g.FillRectangle(fill, 5.8f * s, 5.8f * s, 3.2f * s, 3.2f * s);
                    g.FillRectangle(fill, 15f * s, 15f * s, 3.2f * s, 3.2f * s);
                    break;

                case NavIcon.DatPhong:
                    // Lịch đặt phòng khối đặc + thanh tiêu đề + dấu tick khoét
                    FillRoundRect(g, fill, 3 * s, 5 * s, 18 * s, 16 * s, 2.5f * s);
                    g.DrawLine(pen, 7.5f * s, 2.8f * s, 7.5f * s, 6f * s);
                    g.DrawLine(pen, 16.5f * s, 2.8f * s, 16.5f * s, 6f * s);
                    g.DrawLine(cutPen, 3.5f * s, 9.8f * s, 20.5f * s, 9.8f * s);
                    g.DrawLines(cutPen, new[]
                    {
                        new PointF(7.8f * s, 15 * s),
                        new PointF(10.8f * s, 18 * s),
                        new PointF(16.5f * s, 12.5f * s)
                    });
                    break;

                case NavIcon.Phong:
                    // Giường khách sạn khối đặc đậm
                    g.FillRectangle(fill, 2.8f * s, 6 * s, 2.8f * s, 14 * s);
                    g.FillRectangle(fill, 18.4f * s, 12 * s, 2.8f * s, 8 * s);
                    FillRoundRect(g, fill, 4.5f * s, 12.5f * s, 15.5f * s, 4.8f * s, 1.4f * s);
                    FillRoundRect(g, fill, 6.5f * s, 8.8f * s, 4.8f * s, 3f * s, 1.2f * s);
                    break;

                case NavIcon.LoaiPhong:
                    // Thẻ phân loại khối đặc + lỗ khoét
                    {
                        var tag = new[]
                        {
                            new PointF(3.5f * s, 11.5f * s),
                            new PointF(3.5f * s, 4 * s),
                            new PointF(11.5f * s, 4 * s),
                            new PointF(20.5f * s, 13 * s),
                            new PointF(12.5f * s, 21 * s)
                        };
                        g.FillPolygon(fill, tag);
                        g.FillEllipse(cutFill, 6.8f * s, 6.8f * s, 3f * s, 3f * s);
                        g.DrawLine(cutPen, 10.5f * s, 13.5f * s, 15 * s, 13.5f * s);
                    }
                    break;

                case NavIcon.KhachHang:
                    // Nhóm khách hàng khối đặc 2 người
                    g.FillEllipse(fill, 4.5f * s, 4 * s, 7 * s, 7 * s);
                    FillRoundRect(g, fill, 2.5f * s, 12.5f * s, 11 * s, 7.5f * s, 4.5f * s);
                    g.FillEllipse(fill, 13.5f * s, 5.5f * s, 5.5f * s, 5.5f * s);
                    FillRoundRect(g, fill, 13.5f * s, 12.5f * s, 8 * s, 6.5f * s, 3.5f * s);
                    break;

                case NavIcon.DichVu:
                    // Chuông phục vụ khối đặc + khay đế đậm
                    g.FillPie(fill, 4 * s, 7 * s, 16 * s, 17 * s, 180, 180);
                    g.FillRectangle(fill, 10.8f * s, 4.5f * s, 2.4f * s, 3f * s);
                    g.DrawLine(pen, 9 * s, 4.5f * s, 15 * s, 4.5f * s);
                    g.DrawLine(pen, 2.8f * s, 17.5f * s, 21.2f * s, 17.5f * s);
                    g.DrawLine(pen, 4.5f * s, 20.2f * s, 19.5f * s, 20.2f * s);
                    break;

                case NavIcon.SuDungDichVu:
                    // Bảng kẹp phiếu dịch vụ khối đặc + dòng khoét
                    FillRoundRect(g, fill, 4.5f * s, 4.5f * s, 15 * s, 16.5f * s, 2.2f * s);
                    FillRoundRect(g, fill, 8.5f * s, 2.5f * s, 7 * s, 3.2f * s, 1.2f * s);
                    g.DrawLine(cutPen, 8 * s, 10.5f * s, 16 * s, 10.5f * s);
                    g.DrawLine(cutPen, 8 * s, 14f * s, 16 * s, 14f * s);
                    g.DrawLine(cutPen, 8 * s, 17.5f * s, 13 * s, 17.5f * s);
                    break;

                case NavIcon.ThanhToan:
                    // Ví / Thẻ thanh toán khối đặc + khóa ví
                    FillRoundRect(g, fill, 3 * s, 5 * s, 18 * s, 14 * s, 2.5f * s);
                    g.DrawLine(cutPen, 3 * s, 9.2f * s, 21 * s, 9.2f * s);
                    FillRoundRect(g, cutFill, 13.5f * s, 12f * s, 7.5f * s, 4.4f * s, 1.4f * s);
                    g.FillEllipse(fill, 15f * s, 13.2f * s, 2.2f * s, 2.2f * s);
                    break;

                case NavIcon.CongNo:
                    // Sổ công nợ khối đặc + ký hiệu $ khoét
                    FillRoundRect(g, fill, 4.5f * s, 3 * s, 15 * s, 18 * s, 2.4f * s);
                    g.DrawLine(cutPen, 12 * s, 6.5f * s, 12 * s, 17.5f * s);
                    g.DrawArc(cutPen, 8.8f * s, 7.8f * s, 6.4f * s, 4.2f * s, 35, 290);
                    g.DrawArc(cutPen, 8.8f * s, 12f * s, 6.4f * s, 4.2f * s, 215, 290);
                    break;

                case NavIcon.KhuyenMai:
                    // Tem khuyến mãi % khối đặc
                    FillRoundRect(g, fill, 3.5f * s, 3.5f * s, 17 * s, 17 * s, 3.2f * s);
                    g.DrawLine(cutPen, 8f * s, 16f * s, 16f * s, 8f * s);
                    g.FillEllipse(cutFill, 7.2f * s, 7.2f * s, 3.2f * s, 3.2f * s);
                    g.FillEllipse(cutFill, 13.6f * s, 13.6f * s, 3.2f * s, 3.2f * s);
                    break;

                case NavIcon.TraCuuHoaDon:
                    // Hóa đơn khối đặc + kính lúp đậm
                    FillRoundRect(g, fill, 3.5f * s, 3 * s, 12.5f * s, 17 * s, 2f * s);
                    g.DrawLine(cutPen, 6.5f * s, 7.5f * s, 13f * s, 7.5f * s);
                    g.DrawLine(cutPen, 6.5f * s, 11.2f * s, 11.5f * s, 11.2f * s);
                    g.DrawLine(cutPen, 6.5f * s, 15f * s, 10f * s, 15f * s);
                    g.FillEllipse(cutFill, 11.5f * s, 11f * s, 8.5f * s, 8.5f * s);
                    g.DrawEllipse(pen, 12.5f * s, 12f * s, 6.2f * s, 6.2f * s);
                    g.DrawLine(pen, 17.6f * s, 17.1f * s, 21f * s, 20.5f * s);
                    break;

                case NavIcon.ThongKe:
                    // Biểu đồ cột đậm trong khung (giống mẫu TCSOFT)
                    DrawRoundRect(g, pen, null, 3 * s, 3.5f * s, 18 * s, 17 * s, 2.4f * s);
                    g.FillRectangle(fill, 6.5f * s, 12f * s, 3f * s, 5.5f * s);
                    g.FillRectangle(fill, 10.6f * s, 8.5f * s, 3f * s, 9f * s);
                    g.FillRectangle(fill, 14.7f * s, 6.5f * s, 3f * s, 11f * s);
                    break;

                case NavIcon.NhatKy:
                    // Đồng hồ nhật ký khối đặc + kim khoét
                    g.FillEllipse(fill, 3.5f * s, 3.5f * s, 17 * s, 17 * s);
                    g.DrawLines(cutPen, new[]
                    {
                        new PointF(12 * s, 7 * s),
                        new PointF(12 * s, 12 * s),
                        new PointF(16 * s, 14.5f * s)
                    });
                    break;

                case NavIcon.NhanVien:
                    // Thẻ nhân viên khối đặc + avatar & dòng khoét
                    FillRoundRect(g, fill, 3 * s, 4.5f * s, 18 * s, 15 * s, 2.4f * s);
                    g.FillEllipse(cutFill, 5.8f * s, 7.5f * s, 4.4f * s, 4.4f * s);
                    FillRoundRect(g, cutFill, 5f * s, 12.8f * s, 6f * s, 4f * s, 2f * s);
                    g.DrawLine(cutPen, 12.8f * s, 9.5f * s, 18.2f * s, 9.5f * s);
                    g.DrawLine(cutPen, 12.8f * s, 13.8f * s, 17.2f * s, 13.8f * s);
                    break;

                case NavIcon.CaiDat:
                    // Bánh răng cài đặt khối đặc đậm
                    {
                        float cx = 12 * s, cy = 12 * s;
                        for (int i = 0; i < 8; i++)
                        {
                            double ang = i * Math.PI / 4.0;
                            float x1 = cx + (float)Math.Cos(ang) * 5.5f * s;
                            float y1 = cy + (float)Math.Sin(ang) * 5.5f * s;
                            float x2 = cx + (float)Math.Cos(ang) * 9.2f * s;
                            float y2 = cy + (float)Math.Sin(ang) * 9.2f * s;
                            using var toothPen = new Pen(color, Math.Max(3f, 3.4f * s)) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                            g.DrawLine(toothPen, x1, y1, x2, y2);
                        }
                        g.FillEllipse(fill, cx - 6.8f * s, cy - 6.8f * s, 13.6f * s, 13.6f * s);
                        g.FillEllipse(cutFill, cx - 2.8f * s, cy - 2.8f * s, 5.6f * s, 5.6f * s);
                    }
                    break;
            }

            g.Restore(state);
        }

        private static void DrawRoundRect(Graphics g, Pen? pen, Brush? brush, float x, float y, float w, float h, float r)
        {
            using var path = new GraphicsPath();
            float d = r * 2;
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + w - d, y, d, d, 270, 90);
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            path.AddArc(x, y + h - d, d, d, 90, 90);
            path.CloseFigure();
            if (brush != null) g.FillPath(brush, path);
            if (pen != null) g.DrawPath(pen, path);
        }

        private static void FillRoundRect(Graphics g, Brush brush, float x, float y, float w, float h, float r)
            => DrawRoundRect(g, null, brush, x, y, w, h, r);
    }
}
