using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        private DataGridView dgvKhachHang = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtKhachHangSearch = null!;
        private ComboBox cbKhachHangLoaiKhach = null!;
        private string selectedMaKH = "";

        private Guna.UI2.WinForms.Guna2TextBox txtKH_Ma = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtKH_HoTen = null!;
        private RadioButton rbKH_Nam = null!;
        private RadioButton rbKH_Nu = null!;
        private ComboBox cbKH_LoaiKhach = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtKH_CCCD = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtKH_SDT = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtKH_Email = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtKH_QuocTich = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtKH_TenDN = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtKH_MST = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtKH_DiaChiDN = null!;

        private Guna.UI2.WinForms.Guna2Button btnKH_Them = null!;
        private Guna.UI2.WinForms.Guna2Button btnKH_Sua = null!;
        private Guna.UI2.WinForms.Guna2Button btnKH_Xoa = null!;
        private Guna.UI2.WinForms.Guna2Button btnKH_LamMoi = null!;

        public void LoadCustomerManagementView()
        {
            SetActiveNav(btnNavCustomers);
            pnlContent.Controls.Clear();
            pnlContent.BackColor = SystemColors.Control;
            selectedMaKH = "";

            Panel pnlWrap = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Control,
                Padding = new Padding(16, 10, 16, 14)
            };

            // 1. Tiêu đề
            Label lblTieuDe = new Label()
            {
                Text = "THÔNG TIN KHÁCH HÀNG",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                BackColor = SystemColors.Control,
                Dock = DockStyle.Top,
                Height = 38,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // 2. Nửa trên: Trái = GroupBox Thông tin (2 cột), Phải = GroupBox Chức năng (4 nút dọc)
            Panel pnlTop = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 322,
                BackColor = SystemColors.Control,
                Padding = new Padding(0, 4, 0, 8)
            };

            GroupBox grpChucNang = new GroupBox()
            {
                Text = "Chức năng",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                BackColor = SystemColors.Control,
                Dock = DockStyle.Right,
                Width = 176,
                Padding = new Padding(14, 14, 14, 10)
            };

            TableLayoutPanel tlpNut = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = SystemColors.Control
            };
            tlpNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 4; i++) tlpNut.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));

            Guna.UI2.WinForms.Guna2Button TaoNutChucNangKH(string loai, string text, Color mau, EventHandler click)
            {
                var btn = CreateNutThaoTac(loai, text, mau, click, rightMargin: 0);
                btn.Dock = DockStyle.Fill;
                btn.Margin = new Padding(4, 6, 4, 6);
                return btn;
            }

            btnKH_Them = TaoNutChucNangKH("them", "Thêm", MauNutThem, BtnKhachHangThem_Click);
            btnKH_Sua = TaoNutChucNangKH("sua", "Sửa", MauNutSua, BtnKhachHangSua_Click);
            btnKH_Xoa = TaoNutChucNangKH("xoa", "Xóa", MauNutXoa, BtnKhachHangXoa_Click);
            btnKH_LamMoi = TaoNutChucNangKH("tailai", "Làm mới", MauNutTaiLai, (s, e) => XoaTrangFormKhachHang());

            tlpNut.Controls.Add(btnKH_Them, 0, 0);
            tlpNut.Controls.Add(btnKH_Sua, 0, 1);
            tlpNut.Controls.Add(btnKH_Xoa, 0, 2);
            tlpNut.Controls.Add(btnKH_LamMoi, 0, 3);
            grpChucNang.Controls.Add(tlpNut);

            Panel pnlGap = new Panel() { Dock = DockStyle.Right, Width = 14, BackColor = SystemColors.Control };

            GroupBox grpThongTin = new GroupBox()
            {
                Text = "Thông tin",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                BackColor = SystemColors.Control,
                Dock = DockStyle.Fill,
                Padding = new Padding(14, 10, 14, 10)
            };

            TableLayoutPanel tlpForm = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 6,
                BackColor = SystemColors.Control
            };
            UITheme.BatDoubleBuffered(tlpForm);
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 196F));
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            for (int i = 0; i < 6; i++) tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            Label TaoNhanKH(string text) => new Label()
            {
                Text = text,
                Font = new Font("Segoe UI", 9.75F),
                ForeColor = Color.FromArgb(15, 23, 42),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(4, 0, 0, 0)
            };

            Guna.UI2.WinForms.Guna2TextBox TaoOInputKH(bool readOnly = false, bool multi = false)
            {
                var tb = new Guna.UI2.WinForms.Guna2TextBox()
                {
                    Font = new Font("Segoe UI", 9.75F),
                    FillColor = Color.White,
                    ForeColor = Color.FromArgb(15, 23, 42),
                    BorderColor = Color.FromArgb(100, 116, 139),
                    BorderThickness = 1,
                    BorderRadius = 2,
                    PlaceholderForeColor = Color.FromArgb(148, 163, 184),
                    ReadOnly = readOnly,
                    TabStop = !readOnly,
                    Multiline = multi,
                    ScrollBars = multi ? ScrollBars.Vertical : ScrollBars.None,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0, 6, 20, 6)
                };
                tb.FocusedState.BorderColor = UITheme.Primary;
                tb.HoverState.BorderColor = Color.FromArgb(71, 85, 105);
                tb.DisabledState.FillColor = Color.FromArgb(241, 245, 249);
                tb.DisabledState.BorderColor = Color.FromArgb(148, 163, 184);
                tb.DisabledState.ForeColor = Color.FromArgb(71, 85, 105);
                return tb;
            }

            txtKH_Ma = TaoOInputKH(readOnly: true);
            txtKH_HoTen = TaoOInputKH();
            txtKH_HoTen.MaxLength = 100;

            FlowLayoutPanel flowGioiTinh = new FlowLayoutPanel()
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = SystemColors.Control,
                Margin = new Padding(0, 6, 20, 4)
            };
            rbKH_Nam = new RadioButton()
            {
                Text = "Nam",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.75F),
                ForeColor = Color.FromArgb(15, 23, 42),
                Margin = new Padding(2, 3, 18, 0)
            };
            rbKH_Nu = new RadioButton()
            {
                Text = "Nữ",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.75F),
                ForeColor = Color.FromArgb(15, 23, 42),
                Margin = new Padding(0, 3, 0, 0)
            };
            flowGioiTinh.Controls.Add(rbKH_Nam);
            flowGioiTinh.Controls.Add(rbKH_Nu);

            cbKH_LoaiKhach = new ComboBox()
            {
                Font = new Font("Segoe UI", 9.75F),
                BackColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 20, 6)
            };
            cbKH_LoaiKhach.Items.AddRange(new object[] { "Khách lẻ", "Khách công ty" });
            cbKH_LoaiKhach.SelectedIndex = 0;
            cbKH_LoaiKhach.SelectedIndexChanged += (s, e) => CapNhatTrangThaiDoanhNghiepKH();

            txtKH_CCCD = TaoOInputKH();
            txtKH_CCCD.MaxLength = 20;
            txtKH_SDT = TaoOInputKH();
            txtKH_SDT.MaxLength = 15;
            txtKH_Email = TaoOInputKH();
            txtKH_Email.MaxLength = 100;
            txtKH_QuocTich = TaoOInputKH();
            txtKH_QuocTich.MaxLength = 60;
            txtKH_QuocTich.Text = "Việt Nam";

            txtKH_TenDN = TaoOInputKH();
            txtKH_MST = TaoOInputKH();
            txtKH_DiaChiDN = TaoOInputKH(multi: true);

            tlpForm.Controls.Add(TaoNhanKH("Mã khách hàng:"), 0, 0);
            tlpForm.Controls.Add(txtKH_Ma, 1, 0);
            tlpForm.Controls.Add(TaoNhanKH("CMND / Hộ chiếu *:"), 2, 0);
            tlpForm.Controls.Add(txtKH_CCCD, 3, 0);

            tlpForm.Controls.Add(TaoNhanKH("Tên khách hàng *:"), 0, 1);
            tlpForm.Controls.Add(txtKH_HoTen, 1, 1);
            tlpForm.Controls.Add(TaoNhanKH("Số điện thoại *:"), 2, 1);
            tlpForm.Controls.Add(txtKH_SDT, 3, 1);

            tlpForm.Controls.Add(TaoNhanKH("Giới tính *:"), 0, 2);
            tlpForm.Controls.Add(flowGioiTinh, 1, 2);
            tlpForm.Controls.Add(TaoNhanKH("Email:"), 2, 2);
            tlpForm.Controls.Add(txtKH_Email, 3, 2);

            tlpForm.Controls.Add(TaoNhanKH("Loại khách:"), 0, 3);
            tlpForm.Controls.Add(cbKH_LoaiKhach, 1, 3);
            tlpForm.Controls.Add(TaoNhanKH("Quốc tịch:"), 2, 3);
            tlpForm.Controls.Add(txtKH_QuocTich, 3, 3);

            tlpForm.Controls.Add(TaoNhanKH("Tên doanh nghiệp:"), 0, 4);
            tlpForm.Controls.Add(txtKH_TenDN, 1, 4);
            tlpForm.Controls.Add(TaoNhanKH("Địa chỉ DN:"), 2, 4);
            tlpForm.Controls.Add(txtKH_DiaChiDN, 3, 4);
            tlpForm.SetRowSpan(txtKH_DiaChiDN, 2);

            tlpForm.Controls.Add(TaoNhanKH("Mã số thuế:"), 0, 5);
            tlpForm.Controls.Add(txtKH_MST, 1, 5);

            grpThongTin.Controls.Add(tlpForm);
            pnlTop.Controls.Add(grpThongTin);
            pnlTop.Controls.Add(pnlGap);
            pnlTop.Controls.Add(grpChucNang);

            // 3. Thanh tìm kiếm giữa 2 nửa (căn sát mép trái, tách khỏi DataGridView bên dưới)
            TableLayoutPanel pnlSearch = new TableLayoutPanel()
            {
                Dock = DockStyle.Top,
                Height = 56,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = SystemColors.Control,
                Padding = new Padding(0, 8, 0, 14)
            };
            UITheme.BatDoubleBuffered(pnlSearch);
            pnlSearch.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            pnlSearch.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            pnlSearch.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            pnlSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            Label lblTim = new Label()
            {
                Text = "Tìm kiếm:",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.75F),
                ForeColor = Color.FromArgb(15, 23, 42),
                Margin = new Padding(0, 7, 10, 0)
            };

            txtKhachHangSearch = TaoOInputKH();
            txtKhachHangSearch.Dock = DockStyle.None;
            txtKhachHangSearch.Size = new Size(260, 32);
            txtKhachHangSearch.PlaceholderText = "Tên, SĐT, CCCD, email...";
            txtKhachHangSearch.Margin = new Padding(0, 2, 20, 0);
            txtKhachHangSearch.TextChanged += (s, e) => LoadKhachHangDataGrid();

            cbKhachHangLoaiKhach = new ComboBox()
            {
                Width = 196,
                Font = new Font("Segoe UI", 9.75F),
                BackColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 3, 0, 0)
            };
            cbKhachHangLoaiKhach.Items.AddRange(new object[] { "Tất cả loại khách", "Khách lẻ", "Khách công ty" });
            cbKhachHangLoaiKhach.SelectedIndex = 0;
            cbKhachHangLoaiKhach.SelectedIndexChanged += (s, e) => LoadKhachHangDataGrid();

            pnlSearch.Controls.Add(lblTim, 0, 0);
            pnlSearch.Controls.Add(txtKhachHangSearch, 1, 0);
            pnlSearch.Controls.Add(cbKhachHangLoaiKhach, 2, 0);
            pnlSearch.Controls.Add(new Panel() { Width = 1, Height = 1 }, 3, 0);

            // 4. Nửa dưới: Danh sách khách hàng
            dgvKhachHang = new DataGridView()
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            UITheme.ApplyModernGrid(dgvKhachHang);
            dgvKhachHang.CellClick += DgvKhachHang_CellClick;
            dgvKhachHang.DataBindingComplete += (s, e) =>
            {
                if (string.IsNullOrEmpty(selectedMaKH))
                {
                    dgvKhachHang.ClearSelection();
                    if (dgvKhachHang.CurrentCell != null) dgvKhachHang.CurrentCell = null;
                }
            };

            pnlWrap.Controls.Add(dgvKhachHang);
            pnlWrap.Controls.Add(pnlSearch);
            pnlWrap.Controls.Add(pnlTop);
            pnlWrap.Controls.Add(lblTieuDe);
            pnlContent.Controls.Add(pnlWrap);

            CapNhatTrangThaiDoanhNghiepKH();
            CapNhatTrangThaiNutKH();
            LoadKhachHangDataGrid();
        }

        private void CapNhatTrangThaiNutKH()
        {
            bool coChon = int.TryParse(selectedMaKH, out _);
            if (btnKH_Them != null) btnKH_Them.Enabled = !coChon;
            if (btnKH_Sua != null) btnKH_Sua.Enabled = coChon;
            if (btnKH_Xoa != null) btnKH_Xoa.Enabled = coChon;
            if (btnKH_LamMoi != null) btnKH_LamMoi.Enabled = true;
        }

        private void CapNhatTrangThaiDoanhNghiepKH()
        {
            bool laCongTy = cbKH_LoaiKhach?.SelectedIndex == 1;
            if (txtKH_TenDN != null) txtKH_TenDN.Enabled = laCongTy;
            if (txtKH_MST != null) txtKH_MST.Enabled = laCongTy;
            if (txtKH_DiaChiDN != null) txtKH_DiaChiDN.Enabled = laCongTy;
            if (!laCongTy)
            {
                if (txtKH_TenDN != null) txtKH_TenDN.Text = "";
                if (txtKH_MST != null) txtKH_MST.Text = "";
                if (txtKH_DiaChiDN != null) txtKH_DiaChiDN.Text = "";
            }
        }

        private void XoaTrangFormKhachHang()
        {
            selectedMaKH = "";
            txtKH_Ma.Text = "";
            txtKH_HoTen.Text = "";
            rbKH_Nam.Checked = false;
            rbKH_Nu.Checked = false;
            cbKH_LoaiKhach.SelectedIndex = 0;
            txtKH_CCCD.Text = "";
            txtKH_SDT.Text = "";
            txtKH_Email.Text = "";
            txtKH_QuocTich.Text = "Việt Nam";
            CapNhatTrangThaiDoanhNghiepKH();
            CapNhatTrangThaiNutKH();
            dgvKhachHang.ClearSelection();
            txtKH_HoTen.Focus();
        }

        private void NapKhachHangLenForm(int maKH)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT MaKH, HoTen, ISNULL(GioiTinh, N'') AS GioiTinh, CCCD, SDT,
                             ISNULL(Email, N'') AS Email, ISNULL(QuocTich, N'Việt Nam') AS QuocTich,
                             ISNULL(LoaiKhach, N'Khách lẻ') AS LoaiKhach,
                             ISNULL(TenDoanhNghiep, N'') AS TenDoanhNghiep,
                             ISNULL(MaSoThue, N'') AS MaSoThue,
                             ISNULL(DiaChiDoanhNghiep, N'') AS DiaChiDoanhNghiep
                      FROM KHACHANG WHERE MaKH = @Ma",
                    new SqlParameter[] { new SqlParameter("@Ma", maKH) });
                if (dt.Rows.Count == 0) return;

                DataRow r = dt.Rows[0];
                txtKH_Ma.Text = r["MaKH"].ToString();
                txtKH_HoTen.Text = r["HoTen"].ToString();
                string gt = (r["GioiTinh"].ToString() ?? "").Trim();
                rbKH_Nam.Checked = gt == "Nam";
                rbKH_Nu.Checked = gt == "Nữ";
                txtKH_CCCD.Text = r["CCCD"].ToString();
                txtKH_SDT.Text = r["SDT"].ToString();
                txtKH_Email.Text = r["Email"].ToString();
                txtKH_QuocTich.Text = r["QuocTich"].ToString();
                ModuleHelper.SetComboByText(cbKH_LoaiKhach, r["LoaiKhach"].ToString() ?? "Khách lẻ");
                CapNhatTrangThaiDoanhNghiepKH();
                txtKH_TenDN.Text = r["TenDoanhNghiep"].ToString();
                txtKH_MST.Text = r["MaSoThue"].ToString();
                txtKH_DiaChiDN.Text = r["DiaChiDoanhNghiep"].ToString();
                CapNhatTrangThaiNutKH();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được chi tiết khách hàng: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadKhachHangDataGrid()
        {
            if (dgvKhachHang == null) return;

            string tuKhoa = txtKhachHangSearch?.Text.Trim() ?? "";
            string loaiKhach = cbKhachHangLoaiKhach?.SelectedItem?.ToString() ?? "";

            string query = @"SELECT KH.MaKH AS [Mã KH],
                                    KH.HoTen AS [Họ tên],
                                    ISNULL(KH.GioiTinh, N'') AS [Giới tính],
                                    KH.CCCD AS [CMND / Hộ chiếu],
                                    KH.SDT AS [SĐT],
                                    ISNULL(KH.LoaiKhach, N'Khách lẻ') AS [Loại khách],
                                    ISNULL(KH.TenDoanhNghiep, N'—') AS [Doanh nghiệp],
                                    ISNULL(S.SoLanLuuTru, 0) AS [Lượt ở]
                             FROM KHACHANG KH
                             OUTER APPLY (SELECT COUNT(DISTINCT K.MaPhieuLuuTru) AS SoLanLuuTru
                                          FROM KHACHLUUTRU K WHERE K.MaKH = KH.MaKH) S
                             WHERE (@TuKhoa = ''
                                    OR KH.HoTen COLLATE Vietnamese_CI_AI LIKE @TuKhoa
                                    OR KH.SDT LIKE @TuKhoa
                                    OR KH.CCCD LIKE @TuKhoa
                                    OR ISNULL(KH.TenDoanhNghiep, '') COLLATE Vietnamese_CI_AI LIKE @TuKhoa
                                    OR ISNULL(KH.MaSoThue, '') LIKE @TuKhoa
                                    OR ISNULL(KH.Email, '') COLLATE Vietnamese_CI_AI LIKE @TuKhoa)
                             AND (@LoaiKhach = N'' OR @LoaiKhach = N'Tất cả loại khách'
                                  OR ISNULL(KH.LoaiKhach, N'Khách lẻ') = @LoaiKhach)
                             ORDER BY KH.MaKH ASC";

            SqlParameter[] pars =
            {
                new SqlParameter("@TuKhoa", string.IsNullOrEmpty(tuKhoa) ? "" : "%" + tuKhoa + "%"),
                new SqlParameter("@LoaiKhach", loaiKhach)
            };

            try
            {
                dgvKhachHang.DataSource = DatabaseHelper.ExecuteQuery(query, pars);

                dgvKhachHang.Columns["Mã KH"].FillWeight = 45;
                dgvKhachHang.Columns["Họ tên"].FillWeight = 135;
                dgvKhachHang.Columns["Giới tính"].FillWeight = 55;
                dgvKhachHang.Columns["CMND / Hộ chiếu"].FillWeight = 105;
                dgvKhachHang.Columns["SĐT"].FillWeight = 90;
                dgvKhachHang.Columns["Loại khách"].FillWeight = 85;
                dgvKhachHang.Columns["Doanh nghiệp"].FillWeight = 130;
                dgvKhachHang.Columns["Lượt ở"].FillWeight = 55;

                dgvKhachHang.ClearSelection();
                if (dgvKhachHang.CurrentCell != null) dgvKhachHang.CurrentCell = null;
                selectedMaKH = "";
                CapNhatTrangThaiNutKH();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được danh sách khách hàng: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvKhachHang_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            selectedMaKH = dgvKhachHang.Rows[e.RowIndex].Cells["Mã KH"].Value?.ToString() ?? "";
            if (int.TryParse(selectedMaKH, out int ma)) NapKhachHangLenForm(ma);
        }

        private bool LayVaKiemTraDuLieuKhachHang(int? maHienTai, out SqlParameter[] pars, out string hoTenOut)
        {
            pars = Array.Empty<SqlParameter>();
            hoTenOut = txtKH_HoTen.Text.Trim();
            string cccd = txtKH_CCCD.Text.Trim();
            string sdt = txtKH_SDT.Text.Trim();
            string email = txtKH_Email.Text.Trim();
            string gioiTinh = rbKH_Nam.Checked ? "Nam" : rbKH_Nu.Checked ? "Nữ" : "";
            string loaiKhach = cbKH_LoaiKhach.SelectedItem?.ToString() ?? "Khách lẻ";
            string tenDN = txtKH_TenDN.Text.Trim();
            string mst = txtKH_MST.Text.Trim();
            string diaChiDN = txtKH_DiaChiDN.Text.Trim();

            if (string.IsNullOrEmpty(hoTenOut) || string.IsNullOrEmpty(cccd) || string.IsNullOrEmpty(sdt))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên khách hàng, CMND/Hộ chiếu và Số điện thoại!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!ModuleHelper.HoTenHopLe(hoTenOut))
            {
                MessageBox.Show("Họ tên chưa hợp lệ (2-100 ký tự, phải có chữ cái)!", "Định dạng không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKH_HoTen.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(gioiTinh))
            {
                MessageBox.Show("Vui lòng chọn giới tính (Nam hoặc Nữ)!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!ModuleHelper.CccdHopLe(cccd))
            {
                MessageBox.Show("CCCD phải gồm 12 chữ số (hoặc hộ chiếu 8-9 ký tự chữ/số)!", "Định dạng không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKH_CCCD.Focus();
                return false;
            }
            if (!ModuleHelper.SdtHopLe(sdt))
            {
                MessageBox.Show("Số điện thoại phải gồm đúng 10 chữ số!", "Định dạng không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKH_SDT.Focus();
                return false;
            }
            if (!string.IsNullOrEmpty(email) && !ModuleHelper.EmailHopLe(email))
            {
                MessageBox.Show("Email không đúng định dạng!", "Định dạng không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKH_Email.Focus();
                return false;
            }
            if (loaiKhach == "Khách công ty")
            {
                if (string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(mst) || string.IsNullOrEmpty(diaChiDN))
                {
                    MessageBox.Show("Khách công ty bắt buộc nhập Tên doanh nghiệp, Mã số thuế và Địa chỉ DN!",
                        "Thiếu thông tin công ty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtKH_TenDN.Focus();
                    return false;
                }
                if (!ModuleHelper.MaSoThueHopLe(mst))
                {
                    MessageBox.Show("Mã số thuế không hợp lệ (10 chữ số hoặc 10-3 chi nhánh)!",
                        "Định dạng không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtKH_MST.Focus();
                    return false;
                }
                if (!ModuleHelper.DiaChiHopLe(diaChiDN))
                {
                    MessageBox.Show("Địa chỉ doanh nghiệp chưa hợp lệ!", "Định dạng không hợp lệ",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtKH_DiaChiDN.Focus();
                    return false;
                }
            }

            string? maStr = maHienTai?.ToString();
            if (ModuleHelper.TrungGiaTri("KHACHANG", "CCCD", cccd, "MaKH", maStr))
            {
                MessageBox.Show($"CCCD/hộ chiếu '{cccd}' đã có khách hàng khác dùng!", "Trùng dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKH_CCCD.Focus();
                return false;
            }
            if (ModuleHelper.TrungGiaTri("KHACHANG", "SDT", sdt, "MaKH", maStr))
            {
                MessageBox.Show($"Số điện thoại '{sdt}' đã được dùng cho khách hàng khác!", "Trùng dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKH_SDT.Focus();
                return false;
            }
            if (!string.IsNullOrEmpty(email) && ModuleHelper.TrungGiaTri("KHACHANG", "Email", email, "MaKH", maStr))
            {
                MessageBox.Show($"Email '{email}' đã được dùng cho khách hàng khác!", "Trùng dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKH_Email.Focus();
                return false;
            }

            pars = new[]
            {
                new SqlParameter("@HoTen", hoTenOut),
                new SqlParameter("@GioiTinh", gioiTinh),
                new SqlParameter("@CCCD", cccd),
                new SqlParameter("@SDT", sdt),
                new SqlParameter("@Email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email),
                new SqlParameter("@QuocTich", string.IsNullOrWhiteSpace(txtKH_QuocTich.Text) ? "Việt Nam" : txtKH_QuocTich.Text.Trim()),
                new SqlParameter("@LoaiKhach", loaiKhach),
                new SqlParameter("@TenDoanhNghiep", string.IsNullOrWhiteSpace(tenDN) ? (object)DBNull.Value : tenDN),
                new SqlParameter("@MaSoThue", string.IsNullOrWhiteSpace(mst) ? (object)DBNull.Value : mst),
                new SqlParameter("@DiaChiDoanhNghiep", string.IsNullOrWhiteSpace(diaChiDN) ? (object)DBNull.Value : diaChiDN)
            };
            return true;
        }

        private void BtnKhachHangThem_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!LayVaKiemTraDuLieuKhachHang(null, out SqlParameter[] pars, out string hoTen)) return;

                DataTable dtMoi = DatabaseHelper.ExecuteQuery(
                    @"INSERT INTO KHACHANG (HoTen, GioiTinh, CCCD, SDT, Email, QuocTich, LoaiKhach, TenDoanhNghiep, MaSoThue, DiaChiDoanhNghiep)
                      VALUES (@HoTen, @GioiTinh, @CCCD, @SDT, @Email, @QuocTich, @LoaiKhach, @TenDoanhNghiep, @MaSoThue, @DiaChiDoanhNghiep);
                      SELECT CAST(SCOPE_IDENTITY() AS INT);", pars);
                int maMoi = Convert.ToInt32(dtMoi.Rows[0][0]);

                AuditLog.Ghi("Thêm khách hàng", $"Tạo hồ sơ khách hàng '{hoTen}' (#{maMoi}).");
                MessageBox.Show($"Đã thêm khách hàng '{hoTen}' thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadKhachHangDataGrid();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không thêm được khách hàng: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKhachHangSua_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaKH, out int maKH))
            {
                MessageBox.Show("Vui lòng chọn một khách hàng trên danh sách trước đã!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!LayVaKiemTraDuLieuKhachHang(maKH, out SqlParameter[] pars, out string hoTen)) return;
                Array.Resize(ref pars, pars.Length + 1);
                pars[pars.Length - 1] = new SqlParameter("@MaKH", maKH);

                if (!ModuleHelper.Ghi("Cập nhật khách hàng '" + hoTen + "'",
                        @"UPDATE KHACHANG SET HoTen = @HoTen, GioiTinh = @GioiTinh, CCCD = @CCCD,
                                             SDT = @SDT, Email = @Email, QuocTich = @QuocTich,
                                             LoaiKhach = @LoaiKhach, TenDoanhNghiep = @TenDoanhNghiep,
                                             MaSoThue = @MaSoThue, DiaChiDoanhNghiep = @DiaChiDoanhNghiep
                          WHERE MaKH = @MaKH", pars))
                    return;

                AuditLog.Ghi("Sửa khách hàng", $"Cập nhật hồ sơ khách hàng '{hoTen}' (#{maKH}).");
                MessageBox.Show($"Đã cập nhật khách hàng '{hoTen}' thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadKhachHangDataGrid();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không cập nhật được khách hàng: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKhachHangXoa_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaKH, out int maKH))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT KH.HoTen,
                             ISNULL(D.SoDonDat, 0) AS SoDonDat,
                             ISNULL(L.SoLanLuuTru, 0) AS SoLanLuuTru
                      FROM KHACHANG KH
                      OUTER APPLY (SELECT COUNT(*) AS SoDonDat FROM DATPHONG WHERE MaKH = KH.MaKH) D
                      OUTER APPLY (SELECT COUNT(DISTINCT MaPhieuLuuTru) AS SoLanLuuTru
                                   FROM KHACHLUUTRU WHERE MaKH = KH.MaKH) L
                      WHERE KH.MaKH = @Ma",
                    new SqlParameter[] { new SqlParameter("@Ma", maKH) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Khách hàng này không còn trong danh sách, vui lòng tải lại.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadKhachHangDataGrid();
                    return;
                }

                string ten = dt.Rows[0]["HoTen"].ToString() ?? "";
                int soDonDat = Convert.ToInt32(dt.Rows[0]["SoDonDat"]);
                int soLanLuuTru = Convert.ToInt32(dt.Rows[0]["SoLanLuuTru"]);

                if (soDonDat > 0 || soLanLuuTru > 0)
                {
                    MessageBox.Show(
                        $"Không thể xóa khách hàng '{ten}' vì còn {soDonDat} đơn đặt phòng và {soLanLuuTru} lượt lưu trú tham chiếu.\n\n" +
                        "Hồ sơ khách hàng cần giữ lại để tra cứu lịch sử. Nếu chỉ muốn sửa thông tin, hãy dùng nút Sửa.",
                        "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Bạn có chắc muốn xóa khách hàng '{ten}'?", "Xác nhận xóa",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                if (ModuleHelper.Ghi("Xóa khách hàng '" + ten + "'",
                        "DELETE FROM KHACHANG WHERE MaKH = @Ma",
                        new SqlParameter[] { new SqlParameter("@Ma", maKH) }))
                {
                    AuditLog.Ghi("Xóa khách hàng", $"Xóa hồ sơ khách hàng '{ten}' (#{maKH}).");
                    selectedMaKH = "";
                    LoadKhachHangDataGrid();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không kiểm tra được dữ liệu liên quan: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
