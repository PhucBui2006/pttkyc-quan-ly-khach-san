using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        public void LoadDashboardView()
        {
            SetActiveNav(btnNavDashboard);
            pnlContent.Controls.Clear();
            pnlContent.BackColor = SystemColors.Control;

            int totalRooms = 0, emptyRooms = 0, activeRooms = 0, reservedRooms = 0;
            int cleaningRooms = 0, maintenanceRooms = 0;
            int arrivalsToday = 0, departuresToday = 0, overdueRooms = 0;
            decimal revenueToday = 0;
            DataTable? dtRev7 = null;

            try
            {
                DataTable dtRooms = DatabaseHelper.ExecuteQuery(
                    @"SELECT ISNULL(SUM(CASE WHEN TrangThai = N'Trống' THEN 1 ELSE 0 END), 0) AS Trong,
                             ISNULL(SUM(CASE WHEN TrangThai = N'Đang ở' THEN 1 ELSE 0 END), 0) AS DangO,
                             ISNULL(SUM(CASE WHEN TrangThai = N'Đã đặt' THEN 1 ELSE 0 END), 0) AS DaDat,
                             ISNULL(SUM(CASE WHEN TrangThai = N'Đang dọn' THEN 1 ELSE 0 END), 0) AS DangDon,
                             ISNULL(SUM(CASE WHEN TrangThai = N'Bảo trì' THEN 1 ELSE 0 END), 0) AS BaoTri,
                             COUNT(*) AS Tong
                      FROM PHONG");
                if (dtRooms.Rows.Count > 0)
                {
                    DataRow r = dtRooms.Rows[0];
                    emptyRooms = Convert.ToInt32(r["Trong"]);
                    activeRooms = Convert.ToInt32(r["DangO"]);
                    reservedRooms = Convert.ToInt32(r["DaDat"]);
                    cleaningRooms = Convert.ToInt32(r["DangDon"]);
                    maintenanceRooms = Convert.ToInt32(r["BaoTri"]);
                    totalRooms = Convert.ToInt32(r["Tong"]);
                }

                DataTable dtRev = DatabaseHelper.ExecuteQuery(
                    @"SELECT ISNULL(SUM(CASE WHEN CAST(NgayLap AS DATE) = CAST(GETDATE() AS DATE)
                                             THEN TongThanhToan ELSE 0 END), 0) AS HomNay
                      FROM HOADON
                      WHERE TrangThai <> N'Đã hủy'
                        AND NgayLap >= CAST(GETDATE() AS DATE)");
                if (dtRev.Rows.Count > 0)
                    revenueToday = Convert.ToDecimal(dtRev.Rows[0]["HomNay"]);

                dtRev7 = DatabaseHelper.ExecuteQuery(
                    @"SELECT CAST(NgayLap AS DATE) AS Ngay, ISNULL(SUM(TongThanhToan), 0) AS DoanhThu
                      FROM HOADON
                      WHERE TrangThai <> N'Đã hủy'
                        AND NgayLap >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE))
                      GROUP BY CAST(NgayLap AS DATE)");

                arrivalsToday = Convert.ToInt32(DatabaseHelper.ExecuteQuery(
                    @"SELECT COUNT(DISTINCT DP.MaDatPhong)
                      FROM DATPHONG DP JOIN CHITIETDATPHONG CT ON CT.MaDatPhong = DP.MaDatPhong
                      WHERE CAST(CT.NgayNhanDuKien AS DATE) = CAST(GETDATE() AS DATE)
                        AND DP.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')").Rows[0][0]);

                departuresToday = Convert.ToInt32(DatabaseHelper.ExecuteQuery(
                    @"SELECT COUNT(*) FROM PHIEULUUTRU PLT
                      LEFT JOIN CHITIETDATPHONG CT ON PLT.MaCTDP = CT.MaCTDP
                      WHERE PLT.TrangThai = N'Đang lưu trú'
                        AND CAST(ISNULL(CT.NgayTraDuKien, DATEADD(DAY, 1, PLT.NgayCheckIn)) AS DATE) = CAST(GETDATE() AS DATE)").Rows[0][0]);

                overdueRooms = Convert.ToInt32(DatabaseHelper.ExecuteQuery(
                    @"SELECT COUNT(*)
                      FROM PHIEULUUTRU PLT
                      JOIN PHONG P ON PLT.MaPhong = P.MaPhong AND P.TrangThai = N'Đang ở'
                      LEFT JOIN CHITIETDATPHONG CT ON PLT.MaCTDP = CT.MaCTDP
                      WHERE PLT.TrangThai = N'Đang lưu trú'
                        AND ISNULL(CT.NgayTraDuKien, DATEADD(DAY, 1, PLT.NgayCheckIn)) < GETDATE()").Rows[0][0]);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được số liệu tổng quan: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            List<(DateTime Ngay, decimal DoanhThu)> doanhThu7Ngay = new List<(DateTime Ngay, decimal DoanhThu)>();
            Dictionary<DateTime, decimal> doanhThuTheoNgay = new Dictionary<DateTime, decimal>();
            if (dtRev7 != null)
            {
                foreach (DataRow r in dtRev7.Rows)
                {
                    DateTime ngay = Convert.ToDateTime(r["Ngay"]).Date;
                    doanhThuTheoNgay[ngay] = r["DoanhThu"] != DBNull.Value ? Convert.ToDecimal(r["DoanhThu"]) : 0;
                }
            }
            for (int i = 6; i >= 0; i--)
            {
                DateTime ngay = DateTime.Today.AddDays(-i);
                doanhThu7Ngay.Add((ngay, doanhThuTheoNgay.TryGetValue(ngay, out decimal tien) ? tien : 0));
            }

            TableLayoutPanel root = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = SystemColors.Control,
                Padding = new Padding(16, 10, 16, 14)
            };
            UITheme.BatDoubleBuffered(root);
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 128F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 300F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlContent.Controls.Add(root);

            // 0. Tiêu đề trang Tổng quan khách sạn + icon lớn
            Panel pnlPageHeader = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 8)
            };
            PictureBox picHeader = new PictureBox()
            {
                Size = new Size(28, 28),
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(0, 4),
                Image = TaiIconTuResource("tongquan_32.png")
            };
            Label lblPageTitle = new Label()
            {
                Text = "TỔNG QUAN KHÁCH SẠN",
                AutoSize = true,
                Location = new Point(36, 4),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                BackColor = Color.Transparent
            };
            Panel pnlHeaderSep = new Panel()
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = Color.FromArgb(203, 213, 225)
            };
            pnlPageHeader.Controls.Add(picHeader);
            pnlPageHeader.Controls.Add(lblPageTitle);
            pnlPageHeader.Controls.Add(pnlHeaderSep);
            root.Controls.Add(pnlPageHeader, 0, 0);

            // 1. Hàng 4 thẻ KPI màu đậm cổ điển, chữ trắng, icon đậm bên trái, giãn cách đều
            TableLayoutPanel kpiRow = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 14)
            };
            for (int i = 0; i < 4; i++)
                kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            kpiRow.Controls.Add(TaoTheKPI("Phòng trống", $"{emptyRooms:00} / {totalRooms:00}", "phongtrong",
                Color.FromArgb(21, 128, 61), Color.FromArgb(20, 83, 45), Color.White, 18), 0, 0);

            kpiRow.Controls.Add(TaoTheKPI("Đang ở", $"{activeRooms:00} / {totalRooms:00}", "dango",
                Color.FromArgb(29, 78, 216), Color.FromArgb(30, 58, 138), Color.White, 18), 1, 0);

            kpiRow.Controls.Add(TaoTheKPI("Đang dọn / Bảo trì", $"{cleaningRooms + maintenanceRooms:00} / {totalRooms:00}", "dondep",
                Color.FromArgb(180, 120, 18), Color.FromArgb(120, 74, 10), Color.White, 18), 2, 0);

            kpiRow.Controls.Add(TaoTheKPI("Doanh thu hôm nay", $"{revenueToday:N0} đ", "doanhthu",
                Color.FromArgb(185, 56, 56), Color.FromArgb(127, 29, 29), Color.White, 0), 3, 0);

            root.Controls.Add(kpiRow, 0, 1);

            // 2. Hàng giữa: Trái = Doanh thu 7 ngày gần nhất, Phải = Cơ cấu trạng thái phòng (nền xanh + viền đầy đủ)
            TableLayoutPanel midRow = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 12)
            };
            midRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            midRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));

            Control chartRev = DashboardCharts.TaoBieuDoDoanhThu(doanhThu7Ngay);
            Control chartRooms = DashboardCharts.TaoBieuDoTrangThaiPhong(
                emptyRooms, activeRooms, reservedRooms, cleaningRooms, maintenanceRooms);

            midRow.Controls.Add(TaoKhungBieuDo("Doanh thu 7 ngày gần nhất", chartRev, 14), 0, 0);
            midRow.Controls.Add(TaoKhungBieuDo("Cơ cấu trạng thái phòng", chartRooms, 0), 1, 0);
            root.Controls.Add(midRow, 0, 2);

            // 3. Hàng dưới: TabControl nền xanh, tab đang chọn nổi bật xanh đậm, có icon và viền đầy đủ
            Panel pnlTabsWrap = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(224, 238, 255),
                Padding = new Padding(6)
            };
            pnlTabsWrap.Paint += (s, e) => VeVienDayDu(e.Graphics, pnlTabsWrap.ClientRectangle, Color.FromArgb(59, 130, 246), 2);

            TabControl tabs = new BlueTabControl()
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                DrawMode = TabDrawMode.OwnerDrawFixed,
                SizeMode = TabSizeMode.Normal,
                Padding = new Point(24, 7),
                ItemSize = new Size(0, 38)
            };
            tabs.DrawItem += VeTabCoIcon;

            tabs.TabPages.Add(TaoTabDanhSach($"Khách sắp nhận phòng hôm nay ({arrivalsToday})", "nhanphong",
                @"SELECT DP.MaDatPhong AS [Mã đặt],
                         ISNULL((SELECT STRING_AGG(P.SoPhong, ', ') FROM CHITIETDATPHONG C2
                                   JOIN PHONG P ON C2.MaPhong = P.MaPhong
                                  WHERE C2.MaDatPhong = DP.MaDatPhong), N'(chưa gán)') AS [Phòng],
                         KH.HoTen AS [Khách hàng],
                         KH.SDT AS [Số điện thoại],
                         CONVERT(VARCHAR(5), CT.NgayNhanDuKien, 108) AS [Giờ nhận dự kiến],
                         DP.TrangThai AS [Trạng thái]
                  FROM DATPHONG DP
                  JOIN KHACHANG KH ON DP.MaKH = KH.MaKH
                  JOIN CHITIETDATPHONG CT ON CT.MaDatPhong = DP.MaDatPhong
                  WHERE CAST(CT.NgayNhanDuKien AS DATE) = CAST(GETDATE() AS DATE)
                    AND DP.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')
                  ORDER BY CT.NgayNhanDuKien ASC",
                "Không có khách sắp nhận phòng hôm nay"));

            tabs.TabPages.Add(TaoTabDanhSach($"Khách sắp trả phòng / Quá giờ ({departuresToday + overdueRooms})", "traphong",
                @"SELECT P.SoPhong AS [Phòng],
                         KH.HoTen AS [Khách hàng],
                         PLT.SoKhachO AS [Số khách],
                         FORMAT(PLT.NgayCheckIn, 'dd/MM HH:mm') AS [Nhận lúc],
                         FORMAT(ISNULL(CT.NgayTraDuKien, DATEADD(DAY, 1, PLT.NgayCheckIn)), 'dd/MM HH:mm') AS [Hạn trả],
                         CASE WHEN ISNULL(CT.NgayTraDuKien, DATEADD(DAY, 1, PLT.NgayCheckIn)) < GETDATE()
                              THEN N'Quá giờ' ELSE N'Trả hôm nay' END AS [Trạng thái]
                  FROM PHIEULUUTRU PLT
                  JOIN PHONG P ON PLT.MaPhong = P.MaPhong
                  LEFT JOIN CHITIETDATPHONG CT ON PLT.MaCTDP = CT.MaCTDP
                  OUTER APPLY (SELECT TOP 1 K2.HoTen FROM KHACHLUUTRU KL
                                 JOIN KHACHANG K2 ON KL.MaKH = K2.MaKH
                                WHERE KL.MaPhieuLuuTru = PLT.MaPhieuLuuTru
                                ORDER BY KL.LaNguoiDaiDien DESC) KH
                  WHERE PLT.TrangThai = N'Đang lưu trú'
                    AND CAST(ISNULL(CT.NgayTraDuKien, DATEADD(DAY, 1, PLT.NgayCheckIn)) AS DATE) <= CAST(GETDATE() AS DATE)
                  ORDER BY Hạn_tra ASC".Replace("Hạn_tra", "ISNULL(CT.NgayTraDuKien, DATEADD(DAY, 1, PLT.NgayCheckIn))"),
                "Không có khách sắp trả phòng hoặc quá giờ"));

            tabs.TabPages.Add(TaoTabDanhSach("Tình trạng theo loại phòng", "loaiphong",
                @"SELECT LP.TenLoaiPhong AS [Loại phòng],
                         COUNT(P.MaPhong) AS [Tổng],
                         SUM(CASE WHEN P.TrangThai = N'Đang ở' THEN 1 ELSE 0 END) AS [Đang ở],
                         SUM(CASE WHEN P.TrangThai = N'Trống' THEN 1 ELSE 0 END) AS [Trống],
                         SUM(CASE WHEN P.TrangThai = N'Đã đặt' THEN 1 ELSE 0 END) AS [Đã đặt],
                         FORMAT(MAX(LP.GiaTheoNgay), 'N0') AS [Giá/đêm]
                  FROM LOAIPHONG LP
                  LEFT JOIN PHONG P ON P.MaLoaiPhong = LP.MaLoaiPhong
                  GROUP BY LP.TenLoaiPhong
                  ORDER BY LP.TenLoaiPhong",
                "Chưa có dữ liệu loại phòng"));

            tabs.TabPages.Add(TaoTabDanhSach($"Buồng cần dọn / Bảo trì ({cleaningRooms + maintenanceRooms})", "buong",
                @"SELECT P.SoPhong AS [Phòng],
                         LP.TenLoaiPhong AS [Loại phòng],
                         T.TenTang AS [Tầng],
                         P.TrangThai AS [Trạng thái]
                  FROM PHONG P
                  JOIN LOAIPHONG LP ON P.MaLoaiPhong = LP.MaLoaiPhong
                  JOIN TANG T ON P.MaTang = T.MaTang
                  WHERE P.TrangThai IN (N'Đang dọn', N'Bảo trì')
                  ORDER BY P.SoPhong ASC",
                "Không có buồng cần dọn hoặc bảo trì"));

            pnlTabsWrap.Controls.Add(tabs);
            root.Controls.Add(pnlTabsWrap, 0, 3);
        }

        private Panel TaoTheKPI(string tieuDe, string giaTri, string iconKey, Color mauNen, Color mauVien, Color mauChu, int rightMargin)
        {
            Panel card = new Panel()
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, rightMargin, 0),
                BackColor = mauNen,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(16, 14, 14, 14)
            };
            card.Paint += (s, e) => VeVienDayDu(e.Graphics, card.ClientRectangle, mauVien, 2);

            PictureBox pic = new PictureBox()
            {
                Size = new Size(60, 60),
                Width = 60,
                SizeMode = PictureBoxSizeMode.Zoom,
                Dock = DockStyle.Left,
                BackColor = Color.Transparent,
                Image = DashboardIcons.TaoIconKPI(iconKey, 64)
            };

            Panel pnlText = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(14, 0, 0, 0)
            };

            Label lblTieuDe = new Label()
            {
                Text = tieuDe,
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = mauChu,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.BottomLeft
            };

            float fontSize = giaTri.Length > 10 ? 16.5F : 22F;
            Label lblGiaTri = new Label()
            {
                Text = giaTri,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", fontSize, FontStyle.Bold),
                ForeColor = mauChu,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.TopLeft
            };

            pnlText.Controls.Add(lblGiaTri);
            pnlText.Controls.Add(lblTieuDe);

            card.Controls.Add(pnlText);
            card.Controls.Add(pic);
            return card;
        }

        private static Panel TaoKhungBieuDo(string tieuDe, Control chart, int rightMargin)
        {
            Panel card = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(224, 238, 255),
                Margin = new Padding(0, 0, rightMargin, 0),
                Padding = new Padding(10, 6, 10, 10)
            };
            card.Paint += (s, e) => VeVienDayDu(e.Graphics, card.ClientRectangle, Color.FromArgb(59, 130, 246), 2);

            Label lbl = new Label()
            {
                Text = tieuDe,
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Panel sep = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Color.FromArgb(147, 197, 253)
            };

            chart.Dock = DockStyle.Fill;
            card.Controls.Add(chart);
            card.Controls.Add(sep);
            card.Controls.Add(lbl);
            return card;
        }

        private static void VeVienDayDu(Graphics g, Rectangle rect, Color mauVien, int doDay)
        {
            ControlPaint.DrawBorder(g, rect,
                mauVien, doDay, ButtonBorderStyle.Solid,
                mauVien, doDay, ButtonBorderStyle.Solid,
                mauVien, doDay, ButtonBorderStyle.Solid,
                mauVien, doDay, ButtonBorderStyle.Solid);
        }

        private static void VeTabCoIcon(object? sender, DrawItemEventArgs e)
        {
            if (sender is not TabControl tabs || e.Index < 0 || e.Index >= tabs.TabPages.Count) return;

            TabPage page = tabs.TabPages[e.Index];
            bool dangChon = e.Index == tabs.SelectedIndex;
            Rectangle rect = e.Bounds;

            Color nen = dangChon ? Color.FromArgb(29, 78, 216) : Color.FromArgb(219, 234, 254);
            Color vien = dangChon ? Color.FromArgb(30, 58, 138) : Color.FromArgb(147, 197, 253);
            Color chu = dangChon ? Color.White : Color.FromArgb(30, 58, 138);

            using (SolidBrush bgBrush = new SolidBrush(nen))
                e.Graphics.FillRectangle(bgBrush, rect);

            using (Pen borderPen = new Pen(vien, dangChon ? 1.5f : 1f))
                e.Graphics.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);

            int textLeft = rect.X + 10;
            if (page.Tag is Image icon)
            {
                int iconSize = 20;
                int iconY = rect.Y + (rect.Height - iconSize) / 2;
                e.Graphics.DrawImage(icon, new Rectangle(textLeft, iconY, iconSize, iconSize));
                textLeft += iconSize + 7;
            }

            Rectangle textRect = new Rectangle(textLeft, rect.Y, Math.Max(10, rect.Right - textLeft - 6), rect.Height);
            using Font font = new Font(tabs.Font, dangChon ? FontStyle.Bold : FontStyle.Regular);
            TextRenderer.DrawText(e.Graphics, page.Text, font, textRect, chu,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        private TabPage TaoTabDanhSach(string tieuDe, string iconKey, string query, string thongBaoTrong)
        {
            TabPage page = new TabPage(tieuDe)
            {
                BackColor = Color.FromArgb(239, 246, 255),
                Padding = new Padding(8),
                Tag = DashboardIcons.TaoIconTab(iconKey, 22)
            };

            DataGridView dgv = new DataGridView()
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                RowTemplate = { Height = 36 },
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            UITheme.ApplyModernGrid(dgv);

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                if (dt.Rows.Count == 0)
                {
                    page.Controls.Add(new Label()
                    {
                        Text = thongBaoTrong,
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Segoe UI", 10F),
                        ForeColor = UITheme.TextMuted
                    });
                    return page;
                }

                dgv.DataSource = dt;
                UITheme.AutoFitColumnWidths(dgv);
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv.DataBindingComplete += (s, e) =>
                {
                    dgv.ClearSelection();
                    if (dgv.CurrentCell != null) dgv.CurrentCell = null;
                };
                page.Controls.Add(dgv);
            }
            catch (Exception ex)
            {
                page.Controls.Add(new Label()
                {
                    Text = "Không tải được dữ liệu: " + ex.Message,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = UITheme.Danger
                });
            }

            return page;
        }

        private sealed class BlueTabControl : TabControl
        {
            protected override void WndProc(ref Message m)
            {
                if (m.Msg == 0x0014)
                {
                    using Graphics g = Graphics.FromHdc(m.WParam);
                    using SolidBrush b = new SolidBrush(Color.FromArgb(224, 238, 255));
                    g.FillRectangle(b, ClientRectangle);
                    m.Result = (IntPtr)1;
                    return;
                }
                base.WndProc(ref m);
            }
        }
    }
}
