using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        private DataGridView dgvInvoices;
        private Guna.UI2.WinForms.Guna2TextBox txtInvSearch;
        private Guna.UI2.WinForms.Guna2ComboBox cbInvTimePreset;
        private DateTimePicker dtpInvFrom;
        private DateTimePicker dtpInvTo;
        private Guna.UI2.WinForms.Guna2ComboBox cbInvStatus;
        private bool isSuppressDateChange = false;

        public void LoadInvoiceLookupView()
        {
            SetActiveNav(btnNavInvoices);
            pnlContent.Controls.Clear();
            pnlContent.BackColor = UITheme.AppBg;

            Guna.UI2.WinForms.Guna2Panel pnlHeader = new Guna.UI2.WinForms.Guna2Panel()
            {
                Dock = DockStyle.Top,
                Height = 126,
                FillColor = UITheme.CardBg,
                Padding = new Padding(20, 10, 20, 10),
                BorderColor = UITheme.CardBorder,
                BorderThickness = 1
            };

            TableLayoutPanel tlpHeader = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel tlpTop = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Label lblTitle = new Label()
            {
                Text = "TRA CỨU HÓA ĐƠN",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };

            FlowLayoutPanel flowActions = new FlowLayoutPanel()
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            Guna.UI2.WinForms.Guna2Button btnDetail = CreateNutThaoTac("chitiet", "Chi tiết", MauNutChiTiet, BtnInvoiceDetail_Click, rightMargin: 8);

            Guna.UI2.WinForms.Guna2Button btnPrint = CreateNutVuaChu("In hóa đơn", UITheme.Info);
            btnPrint.Height = 38;
            btnPrint.Padding = new Padding(6, 0, 6, 0);
            btnPrint.Margin = new Padding(0, 0, 8, 0);
            btnPrint.Click += BtnInvoicePrint_Click;

            Guna.UI2.WinForms.Guna2Button btnExport = CreateNutVuaChu("Xuất Excel", UITheme.Teal);
            btnExport.Height = 38;
            btnExport.Padding = new Padding(6, 0, 6, 0);
            btnExport.Margin = new Padding(0, 0, 8, 0);
            btnExport.Click += BtnInvoiceExport_Click;

            Guna.UI2.WinForms.Guna2Button btnRefresh = CreateNutThaoTac("tailai", "Làm mới", MauNutTaiLai, BtnInvoiceRefresh_Click, rightMargin: 0);

            flowActions.Controls.Add(btnDetail);
            flowActions.Controls.Add(btnPrint);
            flowActions.Controls.Add(btnExport);
            flowActions.Controls.Add(btnRefresh);

            tlpTop.Controls.Add(lblTitle, 0, 0);
            tlpTop.Controls.Add(flowActions, 1, 0);

            FlowLayoutPanel flowFilter = new FlowLayoutPanel()
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 6, 0, 0),
                Padding = new Padding(0)
            };

            txtInvSearch = UITheme.CreateSearchBox("Tìm số HĐ, phòng, khách...", 320);
            txtInvSearch.Margin = new Padding(0, 3, 10, 0);
            txtInvSearch.TextChanged += (s, e) => LoadInvoiceGrid();

            cbInvTimePreset = UITheme.CreateFilterComboBox(200);
            cbInvTimePreset.Margin = new Padding(0, 3, 10, 0);
            cbInvTimePreset.Items.AddRange(new object[] { "Hôm nay", "Hôm qua", "7 ngày qua", "Tháng này", "Tháng trước", "Tất cả thời gian", "Tùy chọn" });
            cbInvTimePreset.SelectedIndexChanged += CbInvTimePreset_SelectedIndexChanged;
            UITheme.AutoFitDropDownWidth(cbInvTimePreset);

            Label lblFrom = new Label()
            {
                Text = "Từ:",
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(75, 85, 99),
                Margin = new Padding(0, 11, 4, 0)
            };
            dtpInvFrom = TaoDatePicker(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1));
            dtpInvFrom.ValueChanged += DtpInv_ValueChanged;

            Label lblTo = new Label()
            {
                Text = "Đến:",
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(75, 85, 99),
                Margin = new Padding(0, 11, 4, 0)
            };
            dtpInvTo = TaoDatePicker(DateTime.Today);
            dtpInvTo.ValueChanged += DtpInv_ValueChanged;

            cbInvTimePreset.SelectedItem = "Tất cả thời gian";

            cbInvStatus = UITheme.CreateFilterComboBox(225);
            cbInvStatus.Margin = new Padding(0, 3, 10, 0);
            cbInvStatus.Items.AddRange(new object[] { "Tất cả", "Chưa thanh toán", "Thanh toán một phần", "Đã thanh toán", "Đã hủy" });
            cbInvStatus.SelectedIndex = 0;
            UITheme.AutoFitDropDownWidth(cbInvStatus);
            cbInvStatus.SelectedIndexChanged += (s, e) =>
            {
                cbInvStatus.ForeColor = UITheme.MauTrangThai(cbInvStatus.SelectedItem?.ToString());
                LoadInvoiceGrid();
            };

            Guna.UI2.WinForms.Guna2Button btnFilter = CreateNutVuaChu("Lọc", UITheme.Primary);
            btnFilter.Height = 38;
            btnFilter.Padding = new Padding(6, 0, 6, 0);
            btnFilter.Margin = new Padding(0, 3, 0, 0);
            btnFilter.Click += (s, e) => LoadInvoiceGrid();

            flowFilter.Controls.Add(txtInvSearch);
            flowFilter.Controls.Add(cbInvTimePreset);
            flowFilter.Controls.Add(lblFrom);
            flowFilter.Controls.Add(dtpInvFrom);
            flowFilter.Controls.Add(lblTo);
            flowFilter.Controls.Add(dtpInvTo);
            flowFilter.Controls.Add(cbInvStatus);
            flowFilter.Controls.Add(btnFilter);

            tlpHeader.Controls.Add(tlpTop, 0, 0);
            tlpHeader.Controls.Add(flowFilter, 0, 1);
            pnlHeader.Controls.Add(tlpHeader);

            Panel pnlGrid = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(20) };
            Guna.UI2.WinForms.Guna2Panel card = new Guna.UI2.WinForms.Guna2Panel()
            {
                Dock = DockStyle.Fill,
                FillColor = UITheme.CardBg,
                BorderRadius = 0,
                BorderColor = UITheme.CardBorder,
                BorderThickness = 1,
                Padding = new Padding(12)
            };

            dgvInvoices = new DataGridView()
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowTemplate = { Height = 40 },
                BackgroundColor = UITheme.CardBg,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 10.5F)
            };
            UITheme.ApplyModernGrid(dgvInvoices);
            dgvInvoices.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) BtnInvoiceDetail_Click(s, EventArgs.Empty);
            };

            card.Controls.Add(dgvInvoices);
            pnlGrid.Controls.Add(card);

            pnlContent.Controls.Add(pnlGrid);
            pnlContent.Controls.Add(pnlHeader);
            pnlHeader.BringToFront();
            pnlGrid.BringToFront();

            LoadInvoiceGrid();
        }

        private void CbInvTimePreset_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isSuppressDateChange) return;
            isSuppressDateChange = true;
            try
            {
                string preset = cbInvTimePreset.SelectedItem?.ToString() ?? "Tháng này";
                switch (preset)
                {
                    case "Hôm nay":
                        dtpInvFrom.Enabled = true;
                        dtpInvTo.Enabled = true;
                        dtpInvFrom.Value = DateTime.Today;
                        dtpInvTo.Value = DateTime.Today;
                        break;
                    case "Hôm qua":
                        dtpInvFrom.Enabled = true;
                        dtpInvTo.Enabled = true;
                        dtpInvFrom.Value = DateTime.Today.AddDays(-1);
                        dtpInvTo.Value = DateTime.Today.AddDays(-1);
                        break;
                    case "7 ngày qua":
                        dtpInvFrom.Enabled = true;
                        dtpInvTo.Enabled = true;
                        dtpInvFrom.Value = DateTime.Today.AddDays(-6);
                        dtpInvTo.Value = DateTime.Today;
                        break;
                    case "Tháng này":
                        dtpInvFrom.Enabled = true;
                        dtpInvTo.Enabled = true;
                        dtpInvFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                        dtpInvTo.Value = DateTime.Today;
                        break;
                    case "Tháng trước":
                        DateTime prev = DateTime.Today.AddMonths(-1);
                        dtpInvFrom.Enabled = true;
                        dtpInvTo.Enabled = true;
                        dtpInvFrom.Value = new DateTime(prev.Year, prev.Month, 1);
                        dtpInvTo.Value = new DateTime(prev.Year, prev.Month, DateTime.DaysInMonth(prev.Year, prev.Month));
                        break;
                    case "Tất cả thời gian":
                        dtpInvFrom.Enabled = false;
                        dtpInvTo.Enabled = false;
                        break;
                    case "Tùy chọn":
                        dtpInvFrom.Enabled = true;
                        dtpInvTo.Enabled = true;
                        break;
                }
            }
            finally
            {
                isSuppressDateChange = false;
            }
            LoadInvoiceGrid();
        }

        private void DtpInv_ValueChanged(object sender, EventArgs e)
        {
            if (isSuppressDateChange) return;
            if (cbInvTimePreset.SelectedItem?.ToString() != "Tùy chọn")
            {
                isSuppressDateChange = true;
                cbInvTimePreset.SelectedItem = "Tùy chọn";
                isSuppressDateChange = false;
            }
            LoadInvoiceGrid();
        }

        private DateTimePicker TaoDatePicker(DateTime giaTri)
        {
            return new DateTimePicker()
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Font = new Font("Segoe UI", 10F),
                Width = 145,
                Value = giaTri,
                Margin = new Padding(0, 3, 10, 0)
            };
        }

        private void LoadInvoiceGrid()
        {
            if (dgvInvoices == null) return;

            string trangThai = (cbInvStatus?.SelectedItem?.ToString() == "Tất cả" || cbInvStatus?.SelectedItem == null)
                ? "" : cbInvStatus.SelectedItem.ToString();
            string tuKhoa = txtInvSearch != null ? txtInvSearch.Text.Trim() : "";
            bool locTatCa = cbInvTimePreset != null && cbInvTimePreset.SelectedItem?.ToString() == "Tất cả thời gian";

            DateTime tuNgay = dtpInvFrom != null ? dtpInvFrom.Value.Date : DateTime.Today.AddDays(-30);
            DateTime denNgay = dtpInvTo != null ? dtpInvTo.Value.Date.AddDays(1).AddSeconds(-1) : DateTime.Today.AddDays(1).AddSeconds(-1);

            string query = @"SELECT H.MaHoaDon,
                                (SELECT COUNT(*)
                                   FROM HOADON H2
                                  WHERE CAST(H2.NgayLap AS DATE) = CAST(H.NgayLap AS DATE)
                                    AND H2.MaHoaDon <= H.MaHoaDon) AS [Số HĐ],
                                H.NgayLap AS [Ngày Lập],
                                (SELECT STRING_AGG(P.SoPhong, ', ') 
                                   FROM HOADON_CHITIET HC 
                                   JOIN PHIEULUUTRU PLT ON HC.MaPhieuLuuTru = PLT.MaPhieuLuuTru 
                                   JOIN PHONG P ON PLT.MaPhong = P.MaPhong 
                                  WHERE HC.MaHoaDon = H.MaHoaDon) AS [Phòng],
                                (SELECT TOP 1 KH.HoTen 
                                   FROM HOADON_CHITIET HC 
                                   JOIN PHIEULUUTRU PLT2 ON HC.MaPhieuLuuTru = PLT2.MaPhieuLuuTru 
                                   JOIN KHACHLUUTRU KLT ON KLT.MaPhieuLuuTru = PLT2.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1 
                                   JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH 
                                  WHERE HC.MaHoaDon = H.MaHoaDon) AS [Khách hàng],
                                H.TongThanhToan AS [Tổng thanh toán],
                                ISNULL((SELECT SUM(T.SoTien) FROM THANHTOAN T WHERE T.MaHoaDon = H.MaHoaDon), 0) AS [Đã thu],
                                H.TongThanhToan - ISNULL((SELECT SUM(T.SoTien) FROM THANHTOAN T WHERE T.MaHoaDon = H.MaHoaDon), 0) AS [Còn lại],
                                H.TrangThai AS [Trạng Thái]
                             FROM HOADON H
                             WHERE (@LocTatCa = 1 OR H.NgayLap BETWEEN @Tu AND @Den)
                               AND (@TT = '' OR H.TrangThai = @TT)
                               AND (@TuKhoa = '' OR (
                                    CAST(H.MaHoaDon AS NVARCHAR(20)) LIKE @TuKhoaPattern
                                 OR EXISTS (
                                      SELECT 1 FROM HOADON_CHITIET HC
                                      JOIN PHIEULUUTRU PLT ON HC.MaPhieuLuuTru = PLT.MaPhieuLuuTru
                                      JOIN PHONG P ON PLT.MaPhong = P.MaPhong
                                      WHERE HC.MaHoaDon = H.MaHoaDon AND P.SoPhong LIKE @TuKhoaPattern
                                    )
                                 OR EXISTS (
                                      SELECT 1 FROM HOADON_CHITIET HC
                                      JOIN PHIEULUUTRU PLT ON HC.MaPhieuLuuTru = PLT.MaPhieuLuuTru
                                      JOIN KHACHLUUTRU KLT ON KLT.MaPhieuLuuTru = PLT.MaPhieuLuuTru
                                      JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH
                                      WHERE HC.MaHoaDon = H.MaHoaDon AND (KH.HoTen LIKE @TuKhoaPattern OR KH.SDT LIKE @TuKhoaPattern)
                                    )
                               ))
                             ORDER BY H.MaHoaDon ASC";

            SqlParameter[] pars = {
                new SqlParameter("@LocTatCa", locTatCa ? 1 : 0),
                new SqlParameter("@Tu", tuNgay),
                new SqlParameter("@Den", denNgay),
                new SqlParameter("@TT", trangThai),
                new SqlParameter("@TuKhoa", tuKhoa),
                new SqlParameter("@TuKhoaPattern", "%" + tuKhoa + "%")
            };

            try
            {
                dgvInvoices.SuspendLayout();
                dgvInvoices.DataSource = DatabaseHelper.ExecuteQuery(query, pars);

                if (dgvInvoices.Columns["MaHoaDon"] != null) dgvInvoices.Columns["MaHoaDon"].Visible = false;
                if (dgvInvoices.Columns["Số HĐ"] != null) dgvInvoices.Columns["Số HĐ"].FillWeight = 50;
                if (dgvInvoices.Columns["Ngày Lập"] != null)
                {
                    dgvInvoices.Columns["Ngày Lập"].FillWeight = 108;
                    dgvInvoices.Columns["Ngày Lập"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvInvoices.Columns["Phòng"] != null) dgvInvoices.Columns["Phòng"].FillWeight = 66;
                if (dgvInvoices.Columns["Khách hàng"] != null) dgvInvoices.Columns["Khách hàng"].FillWeight = 145;
                foreach (string cotTien in new string[] { "Tổng thanh toán", "Đã thu", "Còn lại" })
                    if (dgvInvoices.Columns[cotTien] != null)
                    {
                        dgvInvoices.Columns[cotTien].DefaultCellStyle.Format = "N0";
                        dgvInvoices.Columns[cotTien].FillWeight = 84;
                    }
                if (dgvInvoices.Columns["Trạng Thái"] != null) dgvInvoices.Columns["Trạng Thái"].FillWeight = 138;
            }
            finally
            {
                dgvInvoices.ResumeLayout();
            }

            if (dgvInvoices.Rows.Count > 0) dgvInvoices.Rows[0].Selected = true;
        }

        private DataGridViewRow LayDongHoaDonDangChon()
        {
            if (dgvInvoices.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn trong bảng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return dgvInvoices.SelectedRows[0];
        }

        private void BtnInvoiceDetail_Click(object sender, EventArgs e)
        {
            DataGridViewRow dong = LayDongHoaDonDangChon();
            if (dong == null) return;
            int maHD = Convert.ToInt32(dong.Cells["MaHoaDon"].Value);
            new FrmChiTietHoaDon(maHD).ShowDialog();
        }

        private void BtnInvoicePrint_Click(object sender, EventArgs e)
        {
            DataGridViewRow dong = LayDongHoaDonDangChon();
            if (dong == null) return;
            new InvoicePrinter(dong.Cells["MaHoaDon"].Value.ToString()).Print();
        }

        private void BtnInvoiceExport_Click(object sender, EventArgs e)
        {
            if (dgvInvoices == null || dgvInvoices.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu hóa đơn nào để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Tệp CSV (*.csv)|*.csv|Tất cả tệp (*.*)|*.*";
                sfd.FileName = $"DanhSachHoaDon_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    StringBuilder sb = new StringBuilder();
                    var headerCols = new List<string>();
                    var visibleColIndexes = new List<int>();

                    foreach (DataGridViewColumn col in dgvInvoices.Columns)
                    {
                        if (col.Visible)
                        {
                            headerCols.Add("\"" + col.HeaderText.Replace("\"", "\"\"") + "\"");
                            visibleColIndexes.Add(col.Index);
                        }
                    }
                    sb.AppendLine(string.Join(",", headerCols));

                    foreach (DataGridViewRow row in dgvInvoices.Rows)
                    {
                        if (row.IsNewRow) continue;
                        var rowVals = new List<string>();
                        foreach (int idx in visibleColIndexes)
                        {
                            string val = row.Cells[idx].FormattedValue?.ToString() ?? "";
                            rowVals.Add("\"" + val.Replace("\"", "\"\"") + "\"");
                        }
                        sb.AppendLine(string.Join(",", rowVals));
                    }

                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Xuất danh sách hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất tệp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnInvoiceRefresh_Click(object sender, EventArgs e)
        {
            isSuppressDateChange = true;
            try
            {
                if (txtInvSearch != null) txtInvSearch.Text = "";
                if (cbInvStatus != null) cbInvStatus.SelectedIndex = 0;
            UITheme.AutoFitDropDownWidth(cbInvStatus);
                if (cbInvTimePreset != null) cbInvTimePreset.SelectedItem = "Tháng này";
                if (dtpInvFrom != null)
                {
                    dtpInvFrom.Enabled = true;
                    dtpInvFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                }
                if (dtpInvTo != null)
                {
                    dtpInvTo.Enabled = true;
                    dtpInvTo.Value = DateTime.Today;
                }
            }
            finally
            {
                isSuppressDateChange = false;
            }
            LoadInvoiceGrid();
        }
    }
}
