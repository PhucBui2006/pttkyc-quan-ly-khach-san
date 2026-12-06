using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        private DateTimePicker dtpTK_TuNgay;
        private DateTimePicker dtpTK_DenNgay;
        private Label lblTK_TongTienPhong;
        private Label lblTK_TongTienDV;
        private Label lblTK_TongDoanhThu;
        private Label lblTK_SoHoaDon;
        private Label lblTK_TieuDe;
        private Label lblTK_SoSanh;
        private Label lblTK_ChartTitle;
        private Guna.UI2.WinForms.Guna2ComboBox cbTK_CheDo;
        private BieuDoDoanhThu chartTK_DoanhThu;
        private BieuDoCoCau chartTK_CoCau;
        private DataTable dtTK_HienTai;

        public void LoadStatisticsManagementView()
        {
            SetActiveNav(btnNavStatistics);
            pnlContent.Controls.Clear();
            pnlContent.BackColor = UITheme.AppBg;

            TableLayoutPanel root = new TableLayoutPanel()
            {
                BackColor = Color.Transparent,
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 14, 20, 14),
                RowCount = 3
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 126F));

            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            root.Controls.Add(TaoHeaderThongKe(), 0, 0);
            root.Controls.Add(TaoKpiThongKe(), 0, 1);
            root.Controls.Add(TaoKhuBieuDoThongKe(), 0, 2);


            pnlContent.Controls.Add(root);
            LoadDataThongKeDoanhThu();
        }

        private Control TaoHeaderThongKe()
        {
            Guna.UI2.WinForms.Guna2Panel pnl = new Guna.UI2.WinForms.Guna2Panel()
            {
                BorderColor = UITheme.CardBorder,
                BorderRadius = 0,
                BorderThickness = 1,
                Dock = DockStyle.Fill,
                FillColor = UITheme.CardBg,
                Margin = new Padding(0, 0, 0, 14),
                Padding = new Padding(20, 12, 20, 10)
            };

            lblTK_TieuDe = new Label()
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = UITheme.TextMain,
                Margin = new Padding(0),
                Text = "BÁO CÁO THỐNG KÊ DOANH THU",
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };

            lblTK_SoSanh = new Label()
            {
                AutoSize = true,
                Anchor = AnchorStyles.Right,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = UITheme.Secondary,
                Margin = new Padding(12, 0, 0, 0),
                Text = "",
                UseMnemonic = false
            };

            TableLayoutPanel tlpTieuDe = new TableLayoutPanel()
            {
                BackColor = Color.Transparent,
                ColumnCount = 2,
                Dock = DockStyle.Top,
                Height = 44,
                Margin = new Padding(0),
                RowCount = 1
            };
            tlpTieuDe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTieuDe.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpTieuDe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTieuDe.Controls.Add(lblTK_TieuDe, 0, 0);
            tlpTieuDe.Controls.Add(lblTK_SoSanh, 1, 0);

            FlowLayoutPanel flowFilter = new FlowLayoutPanel()
            {
                AutoSize = false,
                BackColor = Color.Transparent,
                Dock = DockStyle.Bottom,
                Height = 46,
                Margin = new Padding(0),
                WrapContents = false
            };

            Label lblTu = new Label() { Text = "Từ ngày:", AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = UITheme.Secondary, Margin = new Padding(0, 11, 4, 0), UseMnemonic = false };
            dtpTK_TuNgay = new DateTimePicker() { Width = 155, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Font = new Font("Segoe UI", 10F), Value = DateTime.Today.AddDays(-30), Margin = new Padding(0, 3, 10, 0) };

            Label lblDen = new Label() { Text = "Đến ngày:", AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = UITheme.Secondary, Margin = new Padding(0, 11, 4, 0), UseMnemonic = false };
            dtpTK_DenNgay = new DateTimePicker() { Width = 155, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Font = new Font("Segoe UI", 10F), Value = DateTime.Today, Margin = new Padding(0, 3, 10, 0) };

            Label lblNhom = new Label() { Text = "Nhóm:", AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = UITheme.Secondary, Margin = new Padding(0, 11, 4, 0), UseMnemonic = false };
            cbTK_CheDo = new Guna.UI2.WinForms.Guna2ComboBox()
            {
                Width = 180,
                Height = 40,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                BorderRadius = 0,
                BorderColor = Color.FromArgb(209, 213, 219),
                FocusedState = { BorderColor = UITheme.Primary },
                Margin = new Padding(0, 3, 10, 0)
            };
            cbTK_CheDo.Items.AddRange(new object[] { "Theo ngày", "Theo tháng", "Theo năm" });
            cbTK_CheDo.SelectedIndex = 0;
            UITheme.AutoFitDropDownWidth(cbTK_CheDo);
            cbTK_CheDo.SelectedIndexChanged += (s, e) => LoadDataThongKeDoanhThu();

            Guna.UI2.WinForms.Guna2Button btnXem = CreateNutVuaChu("Xem báo cáo", UITheme.Primary);
            btnXem.Width = btnXem.PreferredSize.Width;
            btnXem.Height = 40;
            btnXem.Margin = new Padding(0, 3, 6, 0);
            btnXem.Click += (s, e) => LoadDataThongKeDoanhThu();

            Guna.UI2.WinForms.Guna2Button btnIn = CreateNutVuaChu("In báo cáo", UITheme.Teal);
            btnIn.Width = btnIn.PreferredSize.Width;
            btnIn.Height = 40;
            btnIn.Margin = new Padding(0, 3, 6, 0);
            btnIn.Click += (s, e) => InBaoCaoDoanhThu();

            Guna.UI2.WinForms.Guna2Button btnXuat = CreateNutVuaChu("Xuất báo cáo", UITheme.Slate);
            btnXuat.Width = btnXuat.PreferredSize.Width;
            btnXuat.Height = 40;
            btnXuat.Margin = new Padding(0, 3, 0, 0);
            btnXuat.Click += (s, e) => XuatBaoCaoDoanhThuCSV();

            flowFilter.Controls.Add(lblTu);
            flowFilter.Controls.Add(dtpTK_TuNgay);
            flowFilter.Controls.Add(lblDen);
            flowFilter.Controls.Add(dtpTK_DenNgay);
            flowFilter.Controls.Add(lblNhom);
            flowFilter.Controls.Add(cbTK_CheDo);
            flowFilter.Controls.Add(btnXem);
            flowFilter.Controls.Add(btnIn);
            flowFilter.Controls.Add(btnXuat);

            pnl.Controls.Add(tlpTieuDe);
            pnl.Controls.Add(flowFilter);
            return pnl;
        }

        private Control TaoKpiThongKe()
        {
            TableLayoutPanel tlp = new TableLayoutPanel()
            {
                BackColor = Color.Transparent,
                ColumnCount = 4,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 14),
                RowCount = 1
            };
            for (int i = 0; i < 4; i++)
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var k0 = TaoTheKpi("TỔNG DOANH THU", "doanh thu đã ghi nhận", UITheme.Primary, true, out lblTK_TongDoanhThu);
            k0.Margin = new Padding(0, 0, 12, 0);

            var k1 = TaoTheKpi("TIỀN PHÒNG", "tiền thuê phòng", UITheme.Info, false, out lblTK_TongTienPhong);
            k1.Margin = new Padding(0, 0, 12, 0);

            var k2 = TaoTheKpi("TIỀN DỊCH VỤ", "dịch vụ khách đã dùng", UITheme.Amber, false, out lblTK_TongTienDV);
            k2.Margin = new Padding(0, 0, 12, 0);

            var k3 = TaoTheKpi("SỐ HÓA ĐƠN", "hóa đơn trong kỳ", Color.FromArgb(124, 58, 237), false, out lblTK_SoHoaDon);
            k3.Margin = new Padding(0);

            tlp.Controls.Add(k0, 0, 0);
            tlp.Controls.Add(k1, 1, 0);
            tlp.Controls.Add(k2, 2, 0);
            tlp.Controls.Add(k3, 3, 0);

            return tlp;
        }

        private Guna.UI2.WinForms.Guna2Panel TaoTheKpi(string caption, string phu, Color mau, bool noiBat, out Label lblGiaTri)
        {
            Guna.UI2.WinForms.Guna2Panel card = new Guna.UI2.WinForms.Guna2Panel()
            {
                BorderColor = noiBat ? UITheme.PrimaryLight : UITheme.CardBorder,
                BorderRadius = 0,
                BorderThickness = 1,
                Dock = DockStyle.Fill,
                FillColor = noiBat ? UITheme.PrimarySoft : UITheme.CardBg,
                Padding = new Padding(18, 12, 18, 10)
            };

            TableLayoutPanel tlp = new TableLayoutPanel()
            {
                BackColor = Color.Transparent,
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                RowCount = 3
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 3; i++)
                tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            tlp.Controls.Add(new Label()
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Margin = new Padding(0, 0, 0, 4),
                Text = caption,
                UseMnemonic = false
            }, 0, 0);

            lblGiaTri = new Label()
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = mau,
                Margin = new Padding(0, 0, 0, 4),
                Text = "0 đ",
                UseMnemonic = false
            };
            tlp.Controls.Add(lblGiaTri, 0, 1);

            tlp.Controls.Add(new Label()
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(100, 116, 139),
                Margin = new Padding(0),
                Text = phu,
                UseMnemonic = false
            }, 0, 2);

            card.Controls.Add(tlp);
            return card;
        }
        private Control TaoKhuBieuDoThongKe()
        {
            TableLayoutPanel tlp = new TableLayoutPanel()
            {
                BackColor = Color.Transparent,
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                RowCount = 1
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            tlp.Controls.Add(TaoTheBieuDoCot(), 0, 0);
            tlp.Controls.Add(TaoTheCoCau(), 1, 0);
            return tlp;
        }

        private Guna.UI2.WinForms.Guna2Panel TaoTheTrang()
        {
            return new Guna.UI2.WinForms.Guna2Panel()
            {
                BorderColor = UITheme.CardBorder,
                BorderRadius = 0,
                BorderThickness = 1,
                Dock = DockStyle.Fill,
                FillColor = UITheme.CardBg,
                Padding = new Padding(16, 12, 16, 12)
            };
        }

        private Guna.UI2.WinForms.Guna2Panel TaoTheBieuDoCot()
        {
            Guna.UI2.WinForms.Guna2Panel card = TaoTheTrang();
            card.Margin = new Padding(0, 0, 14, 0);

            TableLayoutPanel tlp = new TableLayoutPanel()
            {
                BackColor = Color.Transparent,
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                RowCount = 2
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblTK_ChartTitle = new Label()
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = UITheme.TextMain,
                Margin = new Padding(0, 0, 0, 2),
                Text = "DOANH THU THEO NGÀY",
                UseMnemonic = false
            };
            Label lblPhuDe = new Label()
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = UITheme.TextMuted,
                Margin = new Padding(0, 0, 0, 6),
                Text = "Mỗi cột một kỳ, màu chạy theo kỳ — phần vàng trên đỉnh là tiền dịch vụ",
                UseMnemonic = false
            };

            TableLayoutPanel tlpHeader = new TableLayoutPanel()
            {
                BackColor = Color.Transparent,
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                RowCount = 2
            };
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHeader.Controls.Add(lblTK_ChartTitle, 0, 0);
            tlpHeader.Controls.Add(lblPhuDe, 0, 1);

            chartTK_DoanhThu = new BieuDoDoanhThu() { Dock = DockStyle.Fill, Margin = new Padding(0) };

            tlp.Controls.Add(tlpHeader, 0, 0);
            tlp.Controls.Add(chartTK_DoanhThu, 0, 1);
            card.Controls.Add(tlp);
            return card;
        }

        private Guna.UI2.WinForms.Guna2Panel TaoTheCoCau()
        {
            Guna.UI2.WinForms.Guna2Panel card = TaoTheTrang();
            card.Margin = new Padding(0);

            TableLayoutPanel tlp = new TableLayoutPanel()
            {
                BackColor = Color.Transparent,
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                RowCount = 2
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Label lblTieuDe = new Label()
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = UITheme.TextMain,
                Margin = new Padding(0, 0, 0, 2),
                Text = "CƠ CẤU DOANH THU",
                UseMnemonic = false
            };
            Label lblPhuDe = new Label()
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = UITheme.TextMuted,
                Margin = new Padding(0, 0, 0, 6),
                Text = "Tỷ trọng tiền phòng và dịch vụ",
                UseMnemonic = false
            };

            TableLayoutPanel tlpHeader = new TableLayoutPanel()
            {
                BackColor = Color.Transparent,
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                RowCount = 2
            };
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHeader.Controls.Add(lblTieuDe, 0, 0);
            tlpHeader.Controls.Add(lblPhuDe, 0, 1);

            chartTK_CoCau = new BieuDoCoCau() { Dock = DockStyle.Fill, Margin = new Padding(0) };

            tlp.Controls.Add(tlpHeader, 0, 0);
            tlp.Controls.Add(chartTK_CoCau, 0, 1);
            card.Controls.Add(tlp);
            return card;
        }

        private void LoadDataThongKeDoanhThu()
        {
            try
            {
                DateTime tuNgay = dtpTK_TuNgay.Value.Date;
                DateTime denNgay = dtpTK_DenNgay.Value.Date.AddDays(1).AddSeconds(-1);
                string cheDo = (cbTK_CheDo != null && cbTK_CheDo.SelectedItem != null)
                    ? cbTK_CheDo.SelectedItem.ToString() ?? "Theo ngày"
                    : "Theo ngày";

                DataTable dt = LapBaoCaoDoanhThuTheoKy(cheDo, tuNgay, denNgay);
                dtTK_HienTai = dt;

                decimal tongPhong = CongCot(dt, "Tiền phòng");
                decimal tongDV = CongCot(dt, "Tiền dịch vụ");
                decimal tongDoanhThu = CongCot(dt, "Thành tiền");
                decimal soHoaDon = CongCot(dt, "Số HĐ");

                lblTK_TongTienPhong.Text = tongPhong.ToString("N0") + " đ";
                lblTK_TongTienDV.Text = tongDV.ToString("N0") + " đ";
                lblTK_TongDoanhThu.Text = tongDoanhThu.ToString("N0") + " đ";
                lblTK_SoHoaDon.Text = soHoaDon.ToString("N0");

                string donVi = cheDo.Replace("Theo ", "");
                lblTK_ChartTitle.Text = "DOANH THU THEO " + donVi.ToUpper(CultureInfo.GetCultureInfo("vi-VN"));

                List<(string Ky, decimal Phong, decimal DichVu)> diem = new List<(string, decimal, decimal)>();
                foreach (DataRow r in dt.Rows)
                {
                    string ky = r["Kỳ"].ToString() ?? "";
                    if (cheDo.Contains("ngày") && ky.Length >= 10) ky = ky.Substring(0, 5);
                    diem.Add((ky, LayDecimal(r["Tiền phòng"]), LayDecimal(r["Tiền dịch vụ"])));
                }
                chartTK_DoanhThu.DatDuLieu(diem);
                chartTK_CoCau.DatDuLieu(tongPhong, tongDV);

                CapNhatTieuDeSoSanh(tuNgay, denNgay, tongDoanhThu);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static decimal LayDecimal(object giaTri)
        {
            return giaTri == null || giaTri == DBNull.Value ? 0 : Convert.ToDecimal(giaTri);
        }

        private static decimal CongCot(DataTable dt, string tenCot)
        {
            decimal tong = 0;
            if (dt == null || !dt.Columns.Contains(tenCot)) return 0;
            foreach (DataRow r in dt.Rows)
                if (r[tenCot] != DBNull.Value) tong += Convert.ToDecimal(r[tenCot]);
            return tong;
        }

        private void CapNhatTieuDeSoSanh(DateTime tuNgay, DateTime denNgay, decimal doanhThuKyNay)
        {
            if (lblTK_SoSanh == null) return;

            int soNgayKy = (denNgay.Date - tuNgay.Date).Days + 1;
            DateTime ktTu = tuNgay.AddDays(-soNgayKy);
            DateTime ktDen = tuNgay.AddSeconds(-1);

            decimal doanhThuKyTruoc = Convert.ToDecimal(DatabaseHelper.ExecuteQuery(
                @"SELECT ISNULL(SUM(TongThanhToan), 0) FROM HOADON
                  WHERE NgayLap BETWEEN @Tu AND @Den AND TrangThai <> N'Đã hủy'",
                new SqlParameter[] { new SqlParameter("@Tu", ktTu), new SqlParameter("@Den", ktDen) }).Rows[0][0]);

            string soSanh = $"so với {soNgayKy} ngày trước: {doanhThuKyTruoc:N0} VNĐ";
            if (doanhThuKyTruoc > 0)
            {
                double phanTram = (double)(doanhThuKyNay - doanhThuKyTruoc) / (double)doanhThuKyTruoc * 100.0;
                soSanh += $"  ({phanTram.ToString("+0.0;-0.0;0.0", CultureInfo.InvariantCulture)}%)";
                lblTK_SoSanh.ForeColor = phanTram >= 0 ? UITheme.Primary : UITheme.Danger;
            }
            else
            {
                lblTK_SoSanh.ForeColor = UITheme.Secondary;
            }

            lblTK_SoSanh.Text = soSanh;
        }

        private DataTable LapBaoCaoDoanhThuTheoKy(string cheDo, DateTime tuNgay, DateTime denNgay)
        {
            string bieuThucGhop, bieuThucHienThi;
            if (cheDo.Contains("ngày"))
            {
                bieuThucGhop = "FORMAT(H.NgayLap, 'dd/MM/yyyy')";
                bieuThucHienThi = bieuThucGhop;
            }
            else if (cheDo.Contains("tháng"))
            {
                bieuThucGhop = "FORMAT(H.NgayLap, 'MM/yyyy')";
                bieuThucHienThi = bieuThucGhop;
            }
            else
            {
                bieuThucGhop = "FORMAT(H.NgayLap, 'yyyy')";
                bieuThucHienThi = bieuThucGhop;
            }

            string query = $@"SELECT [Kỳ] = {bieuThucHienThi},
                                     [Số HĐ] = COUNT(*),
                                     [Tiền phòng] = SUM(H.TongTienPhong),
                                     [Tiền dịch vụ] = SUM(H.TongTienDV),
                                     [Giảm giá] = SUM(H.TienGiam),
                                     [Cọc đã trừ] = SUM(H.TienCocKtn),
                                     [Thành tiền] = SUM(H.TongThanhToan),
                                     [Đã thu] = ISNULL(SUM(T.DaThu), 0),
                                     [Còn lại] = SUM(H.TongThanhToan) - ISNULL(SUM(T.DaThu), 0),
                                     [Tỷ trọng] = CASE WHEN ISNULL(SUM(SUM(H.TongThanhToan)) OVER (), 0) = 0
                                                       THEN N'-'
                                                       ELSE FORMAT(SUM(H.TongThanhToan) * 100.0
                                                                    / SUM(SUM(H.TongThanhToan)) OVER (), '0.0') + N'%' END
                              FROM HOADON H
                              OUTER APPLY (SELECT SUM(SoTien) AS DaThu FROM THANHTOAN WHERE MaHoaDon = H.MaHoaDon) T
                              WHERE H.NgayLap BETWEEN @TuNgay AND @DenNgay AND H.TrangThai <> N'Đã hủy'
                              GROUP BY {bieuThucGhop}
                              ORDER BY MIN(H.NgayLap)";

            return DatabaseHelper.ExecuteQuery(query,
                new SqlParameter[] { new SqlParameter("@TuNgay", tuNgay), new SqlParameter("@DenNgay", denNgay) });
        }

        private void InBaoCaoDoanhThu()
        {
            if (dtTK_HienTai == null || dtTK_HienTai.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dòng nào để in. Hãy chọn lại khoảng ngày rồi bấm 'Xem báo cáo' trước.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string ky = $"Kỳ thống kê: Từ ngày {dtpTK_TuNgay.Value:dd/MM/yyyy} đến ngày {dtpTK_DenNgay.Value:dd/MM/yyyy} (Nhóm: {cbTK_CheDo.SelectedItem})";
            var kpis = new List<(string TieuDe, string GiaTri)>
            {
                ("TỔNG DOANH THU", lblTK_TongDoanhThu != null ? lblTK_TongDoanhThu.Text : "0 đ"),
                ("TIỀN PHÒNG", lblTK_TongTienPhong != null ? lblTK_TongTienPhong.Text : "0 đ"),
                ("TIỀN DỊCH VỤ", lblTK_TongTienDV != null ? lblTK_TongTienDV.Text : "0 đ"),
                ("SỐ HÓA ĐƠN", lblTK_SoHoaDon != null ? lblTK_SoHoaDon.Text : "0")
            };

            try
            {
                ReportPrinter printer = new ReportPrinter(
                    "BÁO CÁO THỐNG KÊ DOANH THU & KINH DOANH",
                    ky,
                    dtTK_HienTai,
                    kpis,
                    Session.HoTen ?? "Ban Quản lý");
                printer.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở bản in báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XuatBaoCaoDoanhThuCSV()
        {
            if (dtTK_HienTai == null || dtTK_HienTai.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dòng nào để xuất. Hãy chọn lại khoảng ngày rồi bấm Xem báo cáo.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Tệp Excel (*.xlsx)|*.xlsx|Tệp CSV (*.csv)|*.csv";
                sfd.FileName = $"DoanhThu_{dtpTK_TuNgay.Value:yyyyMMdd}_{dtpTK_DenNgay.Value:yyyyMMdd}.xlsx";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    if (sfd.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                    {
                        StringBuilder sb = new StringBuilder();
                        for (int c = 0; c < dtTK_HienTai.Columns.Count; c++)
                        {
                            if (c > 0) sb.Append(',');
                            sb.Append(LamTronCSV(dtTK_HienTai.Columns[c].ColumnName));
                        }
                        sb.Append("\r\n");

                        foreach (DataRow r in dtTK_HienTai.Rows)
                        {
                            for (int c = 0; c < dtTK_HienTai.Columns.Count; c++)
                            {
                                if (c > 0) sb.Append(',');
                                sb.Append(LamTronCSV(GiaTriCSV(r[c])));
                            }
                            sb.Append("\r\n");
                        }

                        File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    }
                    else
                    {
                        string ky = $"Kỳ thống kê: Từ ngày {dtpTK_TuNgay.Value:dd/MM/yyyy} đến ngày {dtpTK_DenNgay.Value:dd/MM/yyyy} ({cbTK_CheDo.SelectedItem})";
                        ExcelExporter.XuatDoanhThu(dtTK_HienTai, ky, sfd.FileName, Session.HoTen);
                    }

                    var hoi = MessageBox.Show($"Đã xuất {dtTK_HienTai.Rows.Count} dòng ra tệp thành công!\n{sfd.FileName}\n\nBạn có muốn mở tệp ngay không?",
                        "Xuất báo cáo", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (hoi == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không xuất được tệp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string GiaTriCSV(object giatr)
        {
            if (giatr == null || giatr == DBNull.Value) return "";
            if (giatr is DateTime d) return d.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            if (giatr is decimal || giatr is double || giatr is int || giatr is long)
                return Convert.ToDecimal(giatr, CultureInfo.InvariantCulture).ToString("0.##", CultureInfo.InvariantCulture);
            return giatr.ToString();
        }

        private static string LamTronCSV(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            if (text.IndexOfAny(new char[] { ',', ';', '"', '\r', '\n' }) < 0) return text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }
    }

    internal sealed class BieuDoDoanhThu : Panel
    {
        private readonly List<(string Ky, decimal Phong, decimal DichVu)> _diem
            = new List<(string Ky, decimal Phong, decimal DichVu)>();

        public BieuDoDoanhThu()
        {
            BackColor = Color.White;
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        public void DatDuLieu(IEnumerable<(string Ky, decimal Phong, decimal DichVu)> diem)
        {
            _diem.Clear();
            _diem.AddRange(diem);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float scale = DeviceDpi / 96f;
            Rectangle area = ClientRectangle;
            if (area.Width < 120 || area.Height < 90) return;

            decimal maxVal = 0;
            foreach (var d in _diem)
            {
                decimal tong = d.Phong + d.DichVu;
                if (tong > maxVal) maxVal = tong;
            }

            int left = (int)Math.Round(56 * scale);
            int right = (int)Math.Round(16 * scale);
            int top = (int)Math.Round(48 * scale);
            int bottom = (int)Math.Round(36 * scale);
            Rectangle plot = new Rectangle(left, top, area.Width - left - right, area.Height - top - bottom);
            if (plot.Width < 40 || plot.Height < 40) return;

            using Font fAxis = new Font("Segoe UI", 9F, FontStyle.Regular);
            using Font fValue = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using Font fPeriod = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            using SolidBrush axisBrush = new SolidBrush(Color.FromArgb(100, 116, 139));
            using SolidBrush periodBrush = new SolidBrush(Color.FromArgb(30, 41, 59));

            if (_diem.Count == 0 || maxVal <= 0)
            {
                using SolidBrush emptyBrush = new SolidBrush(Color.FromArgb(148, 163, 184));
                using StringFormat center = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString("Chưa có doanh thu trong kỳ đã chọn", fPeriod, emptyBrush,
                    new RectangleF(0, 0, area.Width, area.Height), center);
                return;
            }

            decimal niceMax = DinhDangBieuDo.LamTronTruc(maxVal);

            using Pen gridPen = new Pen(Color.FromArgb(226, 232, 240), Math.Max(1f, scale))
            {
                DashStyle = DashStyle.Dash,
                DashPattern = new float[] { 4, 3 }
            };
            using StringFormat sfAxis = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Center
            };

            for (int i = 0; i <= 4; i++)
            {
                float y = plot.Bottom - (plot.Height * i / 4f);
                g.DrawLine(gridPen, plot.Left, y, plot.Right, y);

                decimal val = niceMax * i / 4m;
                string label = DinhDangBieuDo.TienGon(val);
                g.DrawString(label, fAxis, axisBrush,
                    new RectangleF(0, y - 10 * scale, plot.Left - 8 * scale, 20 * scale), sfAxis);
            }

            using (Pen basePen = new Pen(Color.FromArgb(203, 213, 225), 1.5f * scale))
                g.DrawLine(basePen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

            int n = _diem.Count;
            float slot = plot.Width / (float)n;
            float barWidth = Math.Max(10f * scale, Math.Min(40f * scale, slot * 0.58f));
            int buocNhan = Math.Max(1, (int)Math.Ceiling((36f * scale) / slot));
            var listBadges = new List<RectangleF>();

            var palette = new (Color Top, Color Bottom, Color BadgeBg, Color BadgeText)[]
            {
                (Color.FromArgb(59, 130, 246), Color.FromArgb(29, 78, 216), Color.FromArgb(239, 246, 255), Color.FromArgb(29, 78, 216)),
                (Color.FromArgb(139, 92, 246), Color.FromArgb(109, 40, 217), Color.FromArgb(245, 243, 255), Color.FromArgb(109, 40, 217)),
                (Color.FromArgb(236, 72, 153), Color.FromArgb(190, 24, 93), Color.FromArgb(253, 242, 248), Color.FromArgb(190, 24, 93)),
                (Color.FromArgb(245, 158, 11), Color.FromArgb(180, 83, 9), Color.FromArgb(254, 243, 199), Color.FromArgb(180, 83, 9)),
                (Color.FromArgb(239, 68, 68), Color.FromArgb(185, 28, 28), Color.FromArgb(254, 242, 242), Color.FromArgb(185, 28, 28)),
                (Color.FromArgb(20, 184, 166), Color.FromArgb(15, 118, 110), Color.FromArgb(240, 253, 250), Color.FromArgb(15, 118, 110)),
                (Color.FromArgb(16, 185, 129), Color.FromArgb(4, 120, 87), Color.FromArgb(236, 253, 245), Color.FromArgb(4, 120, 87))
            };

            for (int i = 0; i < n; i++)
            {
                var d = _diem[i];
                decimal tong = d.Phong + d.DichVu;
                var colorPair = palette[i % palette.Length];

                float cx = plot.Left + slot * i + slot / 2f;
                float x = cx - barWidth / 2f;

                float hTotal = (float)(plot.Height * (double)(tong / niceMax));
                float hDV = (float)(plot.Height * (double)(d.DichVu / niceMax));
                float hPhong = Math.Max(0, hTotal - hDV);

                float yTop = plot.Bottom - hTotal;

                if (tong > 0 && hTotal >= 2)
                {
                    using (LinearGradientBrush lgb = new LinearGradientBrush(
                        new PointF(x, yTop), new PointF(x, plot.Bottom),
                        colorPair.Top, colorPair.Bottom))
                    {
                        g.FillRectangle(lgb, x, yTop, barWidth, hTotal);
                    }

                    if (d.DichVu > 0 && hDV >= 2)
                    {
                        using (LinearGradientBrush dvLgb = new LinearGradientBrush(
                            new PointF(x, yTop), new PointF(x, yTop + hDV),
                            Color.FromArgb(251, 191, 36), Color.FromArgb(217, 119, 6)))
                        {
                            g.FillRectangle(dvLgb, x, yTop, barWidth, hDV);
                        }
                    }

                    string strVal = DinhDangBieuDo.TienGon(tong);
                    SizeF szVal = g.MeasureString(strVal, fValue);
                    float bW = Math.Max(szVal.Width + 6 * scale, 28 * scale);
                    float bH = 18 * scale;
                    float bX = cx - bW / 2f;
                    float bY = yTop - bH - 3 * scale;

                    RectangleF badgeRect = new RectangleF(bX, bY, bW, bH);

                    bool collides = false;
                    foreach (var prev in listBadges)
                    {
                        RectangleF exp = prev;
                        exp.Inflate(2f * scale, 1f * scale);
                        if (exp.IntersectsWith(badgeRect))
                        {
                            collides = true;
                            break;
                        }
                    }

                    if (collides)
                    {
                        float altY = bY - (bH + 2 * scale);
                        if (altY >= 2)
                        {
                            RectangleF altRect = new RectangleF(bX, altY, bW, bH);
                            bool altCollides = false;
                            foreach (var prev in listBadges)
                            {
                                RectangleF exp = prev;
                                exp.Inflate(2f * scale, 1f * scale);
                                if (exp.IntersectsWith(altRect)) { altCollides = true; break; }
                            }
                            if (!altCollides)
                            {
                                badgeRect = altRect;
                                collides = false;
                            }
                        }

                        if (collides && hTotal >= bH + 6 * scale)
                        {
                            RectangleF inRect = new RectangleF(bX, yTop + 3 * scale, bW, bH);
                            bool inCollides = false;
                            foreach (var prev in listBadges)
                            {
                                RectangleF exp = prev;
                                exp.Inflate(2f * scale, 1f * scale);
                                if (exp.IntersectsWith(inRect)) { inCollides = true; break; }
                            }
                            if (!inCollides)
                            {
                                badgeRect = inRect;
                                collides = false;
                            }
                        }
                    }

                    listBadges.Add(badgeRect);

                    using (GraphicsPath badgePath = UITheme.CreateRectPath(Rectangle.Round(badgeRect)))
                    using (SolidBrush bBg = new SolidBrush(colorPair.BadgeBg))
                    using (Pen bBorder = new Pen(Color.FromArgb(200, colorPair.Top), 1f))
                    using (SolidBrush bText = new SolidBrush(colorPair.BadgeText))
                    using (StringFormat sfVal = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center,
                        FormatFlags = StringFormatFlags.NoWrap
                    })
                    {
                        g.FillPath(bBg, badgePath);
                        g.DrawPath(bBorder, badgePath);
                        g.DrawString(strVal, fValue, bText, badgeRect, sfVal);
                    }
                }
                else
                {
                    if (slot >= 22f * scale)
                    {
                        using SolidBrush zBrush = new SolidBrush(Color.FromArgb(148, 163, 184));
                        using StringFormat sfZero = new StringFormat
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center,
                            FormatFlags = StringFormatFlags.NoWrap
                        };
                        g.DrawString("—", fValue, zBrush,
                            new RectangleF(x, plot.Bottom - 16 * scale, barWidth, 14 * scale), sfZero);
                    }
                }

                float textW = g.MeasureString(d.Ky, fPeriod).Width;
                bool veNhan = (slot >= textW - 2 * scale) || (buocNhan == 1) || (i % buocNhan == 0);
                if (veNhan)
                {
                    float lblW = Math.Max(slot, textW + 6 * scale);
                    RectangleF rectDate = new RectangleF(cx - lblW / 2f, plot.Bottom + 6 * scale, lblW, 20 * scale);
                    using StringFormat sfPeriod = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center,
                        FormatFlags = StringFormatFlags.NoWrap
                    };
                    g.DrawString(d.Ky, fPeriod, periodBrush, rectDate, sfPeriod);
                }
            }
        }
    }
    internal sealed class BieuDoCoCau : Panel
    {
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
        private static readonly Color MauPhong = Color.FromArgb(37, 99, 235);
        private static readonly Color MauDichVu = Color.FromArgb(245, 158, 11);
        private decimal _phong;
        private decimal _dichVu;

        public BieuDoCoCau()
        {
            BackColor = Color.White;
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        public void DatDuLieu(decimal phong, decimal dichVu)
        {
            _phong = phong;
            _dichVu = dichVu;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            float scale = DeviceDpi / 96f;
            Rectangle area = ClientRectangle;
            if (area.Width < 160 || area.Height < 100) return;

            decimal tong = _phong + _dichVu;

            int pad = (int)Math.Round(12 * scale);
            int duongKinhNgoai = (int)Math.Round(Math.Min(area.Height - pad * 2, area.Width * 0.42f));
            if (duongKinhNgoai < 80) return;

            float doDay = Math.Max(22f * scale, duongKinhNgoai * 0.18f);
            int size = duongKinhNgoai - (int)Math.Round(doDay);
            int cx = pad + duongKinhNgoai / 2;
            int cy = area.Height / 2;
            Rectangle ring = new Rectangle(cx - size / 2, cy - size / 2, size, size);

            using (Pen track = new Pen(Color.FromArgb(241, 245, 249), doDay))
            {
                g.DrawEllipse(track, ring);
            }

            if (tong > 0)
            {
                float gocPhong = (float)(_phong / tong * 360m);
                float gocDichVu = 360f - gocPhong;
                float khe = (_phong > 0 && _dichVu > 0) ? 3.5f : 0f;

                if (_phong > 0)
                {
                    using (Pen penP = new Pen(MauPhong, doDay) { StartCap = LineCap.Flat, EndCap = LineCap.Flat })
                    {
                        g.DrawArc(penP, ring, -90f + khe / 2f, gocPhong - khe);
                    }
                }

                if (_dichVu > 0)
                {
                    using (Pen penD = new Pen(MauDichVu, doDay) { StartCap = LineCap.Flat, EndCap = LineCap.Flat })
                    {
                        g.DrawArc(penD, ring, -90f + gocPhong + khe / 2f, gocDichVu - khe);
                    }
                }
            }

            int innerDiam = (int)(size - doDay - 4 * scale);
            if (innerDiam > 40)
            {
                Rectangle innerRect = new Rectangle(cx - innerDiam / 2, cy - innerDiam / 2, innerDiam, innerDiam);
                using (SolidBrush innerBg = new SolidBrush(Color.FromArgb(248, 250, 252)))
                using (Pen innerBorder = new Pen(Color.FromArgb(226, 232, 240), 1f))
                {
                    g.FillEllipse(innerBg, innerRect);
                    g.DrawEllipse(innerBorder, innerRect);
                }
            }

            using Font fTong = new Font("Segoe UI", 16F, FontStyle.Bold);
            using Font fDonVi = new Font("Segoe UI", 8F, FontStyle.Bold);
            using SolidBrush chuDam = new SolidBrush(Color.FromArgb(15, 23, 42));
            using SolidBrush chuMo = new SolidBrush(Color.FromArgb(100, 116, 139));

            string strTong = DinhDangBieuDo.TienGon(tong);
            SizeF coTong = g.MeasureString(strTong, fTong);
            SizeF coDonVi = g.MeasureString("TỔNG DOANH THU", fDonVi);
            float khoiCao = coTong.Height + coDonVi.Height - 2 * scale;
            g.DrawString(strTong, fTong, chuDam, cx - coTong.Width / 2f, cy - khoiCao / 2f);
            g.DrawString("TỔNG DOANH THU", fDonVi, chuMo,
                cx - coDonVi.Width / 2f, cy - khoiCao / 2f + coTong.Height - 2 * scale);

            int legendX = ring.Right + (int)Math.Round(doDay / 2f) + (int)Math.Round(16 * scale);
            int legendRight = area.Right - pad;
            if (legendRight - legendX < 110) return;

            var items = new (string Ten, decimal Tien, Color Mau)[]
            {
                ("Tiền phòng", _phong, MauPhong),
                ("Dịch vụ", _dichVu, MauDichVu)
            };

            using Font fTen = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            using Font fSo = new Font("Segoe UI", 12F, FontStyle.Bold);
            using Font fBadge = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            int rowH = (int)Math.Round(68 * scale);
            int startY = cy - rowH;

            for (int i = 0; i < items.Length; i++)
            {
                var item = items[i];
                int y = startY + i * rowH;
                float pct = tong > 0 ? (float)(item.Tien / tong * 100m) : 0f;

                int dotSize = (int)Math.Round(12 * scale);
                using (SolidBrush dotBrush = new SolidBrush(item.Mau))
                    g.FillEllipse(dotBrush, legendX, y + 4 * scale, dotSize, dotSize);

                float textX = legendX + dotSize + 8 * scale;
                using (SolidBrush nameBrush = new SolidBrush(Color.FromArgb(30, 41, 59)))
                    g.DrawString(item.Ten, fTen, nameBrush, textX, y);

                string strPct = pct.ToString("0.#", Vi) + "%";
                SizeF szPct = g.MeasureString(strPct, fBadge);
                float bW = Math.Max(szPct.Width + 14 * scale, 48 * scale);
                float bH = 22 * scale;
                float bX = legendRight - bW;
                float bY = y;

                RectangleF bRect = new RectangleF(bX, bY, bW, bH);
                Color badgeBg = (item.Mau == MauPhong) ? Color.FromArgb(239, 246, 255) : Color.FromArgb(254, 243, 199);
                Color badgeTxt = (item.Mau == MauPhong) ? Color.FromArgb(29, 78, 216) : Color.FromArgb(180, 83, 9);

                using (GraphicsPath bPath = UITheme.CreateRectPath(Rectangle.Round(bRect)))
                using (SolidBrush bgB = new SolidBrush(badgeBg))
                using (Pen bp = new Pen(Color.FromArgb(120, item.Mau), 1f))
                using (SolidBrush txtB = new SolidBrush(badgeTxt))
                using (StringFormat sfPct = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.FillPath(bgB, bPath);
                    g.DrawPath(bp, bPath);
                    g.DrawString(strPct, fBadge, txtB, bRect, sfPct);
                }

                string strTien = item.Tien.ToString("N0", Vi) + " đ";
                using (SolidBrush soBrush = new SolidBrush(Color.FromArgb(15, 23, 42)))
                    g.DrawString(strTien, fSo, soBrush, textX, y + 24 * scale);

                float barY = y + 52 * scale;
                float barW = Math.Max(40 * scale, legendRight - textX);
                using (GraphicsPath trackP = UITheme.CreateRectPath(new Rectangle((int)textX, (int)barY, (int)barW, (int)(4 * scale))))
                using (SolidBrush trackB = new SolidBrush(Color.FromArgb(241, 245, 249)))
                {
                    g.FillPath(trackB, trackP);
                }

                if (pct > 0)
                {
                    float fillW = Math.Max(4 * scale, barW * pct / 100f);
                    using (GraphicsPath fillP = UITheme.CreateRectPath(new Rectangle((int)textX, (int)barY, (int)fillW, (int)(4 * scale))))
                    using (SolidBrush fillB = new SolidBrush(item.Mau))
                    {
                        g.FillPath(fillB, fillP);
                    }
                }
            }
        }
    }
    internal static class DinhDangBieuDo
    {
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

        public static string TienGon(decimal v)
        {
            decimal a = Math.Abs(v);
            if (a >= 1_000_000_000m) return (v / 1_000_000_000m).ToString("0.##", Vi) + " tỷ";
            if (a >= 10_000_000m) return (v / 1_000_000m).ToString("0.#", Vi) + " tr";
            if (a >= 1_000_000m) return (v / 1_000_000m).ToString("0.##", Vi) + " tr";
            if (a >= 1_000m) return (v / 1_000m).ToString("0.#", Vi) + " k";
            return v.ToString("N0", Vi);
        }

        public static decimal LamTronTruc(decimal max)
        {
            if (max <= 0) return 1;
            decimal tho = max / 4m;
            double mu = Math.Pow(10, Math.Floor(Math.Log10((double)tho)));
            decimal moc = (decimal)mu;
            decimal[] buoc = { 1m, 1.5m, 2m, 2.5m, 3m, 4m, 5m, 10m };
            foreach (decimal b in buoc)
                if (tho <= b * moc) return b * moc * 4m;
            return 40m * moc;
        }
    }
}

