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
        private DataGridView dgvNhanVien = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtNhanVienSearch = null!;
        private ComboBox cbNhanVienLocChucVu = null!;
        private string selectedMaNV = "";
        private string selectedTrangThai = "";

        private Guna.UI2.WinForms.Guna2TextBox txtNV_Ma = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtNV_HoTen = null!;
        private RadioButton rbNV_Nam = null!;
        private RadioButton rbNV_Nu = null!;
        private DateTimePicker dtpNV_NgaySinh = null!;
        private ComboBox cbNV_QueQuan = null!;
        private ComboBox cbNV_ChucVu = null!;
        private ComboBox cbNV_TrangThai = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtNV_SDT = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtNV_Email = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtNV_CCCD = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtNV_TenDN = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtNV_MatKhau = null!;

        private Guna.UI2.WinForms.Guna2Button btnNV_Them = null!;
        private Guna.UI2.WinForms.Guna2Button btnNV_Sua = null!;
        private Guna.UI2.WinForms.Guna2Button btnNV_TrangThai = null!;
        private Guna.UI2.WinForms.Guna2Button btnNV_LamMoi = null!;

        private readonly Dictionary<string, int> _queQuanTheoTen =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        public void LoadEmployeeManagementView()
        {
            SetActiveNav(btnNavEmployees);
            pnlContent.Controls.Clear();
            pnlContent.BackColor = SystemColors.Control;
            selectedMaNV = "";
            selectedTrangThai = "";

            Panel pnlWrap = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Control,
                Padding = new Padding(16, 10, 16, 14)
            };

            // 1. Tiêu đề
            Label lblTieuDe = new Label()
            {
                Text = "THÔNG TIN NHÂN VIÊN",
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

            Guna.UI2.WinForms.Guna2Button TaoNutChucNangNV(string loai, string text, Color mau, EventHandler click)
            {
                var btn = CreateNutThaoTac(loai, text, mau, click, rightMargin: 0);
                btn.Dock = DockStyle.Fill;
                btn.Margin = new Padding(4, 6, 4, 6);
                return btn;
            }

            btnNV_Them = TaoNutChucNangNV("them", "Thêm", MauNutThem, BtnNhanVienThem_Click);
            btnNV_Sua = TaoNutChucNangNV("sua", "Sửa", MauNutSua, BtnNhanVienSua_Click);
            btnNV_TrangThai = TaoNutChucNangNV("xoa", "Ngưng HĐ", MauNutXoa, BtnNhanVienTrangThai_Click);
            btnNV_LamMoi = TaoNutChucNangNV("tailai", "Làm mới", MauNutTaiLai, (s, e) => XoaTrangFormNhanVien());

            tlpNut.Controls.Add(btnNV_Them, 0, 0);
            tlpNut.Controls.Add(btnNV_Sua, 0, 1);
            tlpNut.Controls.Add(btnNV_TrangThai, 0, 2);
            tlpNut.Controls.Add(btnNV_LamMoi, 0, 3);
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
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            for (int i = 0; i < 6; i++) tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            Label TaoNhanNV(string text) => new Label()
            {
                Text = text,
                Font = new Font("Segoe UI", 9.75F),
                ForeColor = Color.FromArgb(15, 23, 42),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(4, 0, 0, 0)
            };

            Guna.UI2.WinForms.Guna2TextBox TaoOInputNV(bool readOnly = false)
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

            txtNV_Ma = TaoOInputNV(readOnly: true);
            txtNV_Ma.PlaceholderText = "Tự động";
            txtNV_HoTen = TaoOInputNV();
            txtNV_HoTen.MaxLength = 100;

            FlowLayoutPanel flowGioiTinh = new FlowLayoutPanel()
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = SystemColors.Control,
                Margin = new Padding(0, 6, 20, 4)
            };
            rbNV_Nam = new RadioButton()
            {
                Text = "Nam",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.75F),
                ForeColor = Color.FromArgb(15, 23, 42),
                Margin = new Padding(2, 3, 18, 0)
            };
            rbNV_Nu = new RadioButton()
            {
                Text = "Nữ",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.75F),
                ForeColor = Color.FromArgb(15, 23, 42),
                Margin = new Padding(0, 3, 0, 0)
            };
            flowGioiTinh.Controls.Add(rbNV_Nam);
            flowGioiTinh.Controls.Add(rbNV_Nu);

            dtpNV_NgaySinh = new DateTimePicker()
            {
                Font = new Font("Segoe UI", 9.75F),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Value = new DateTime(1998, 1, 1),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 7, 20, 6)
            };

            cbNV_QueQuan = new ComboBox()
            {
                Font = new Font("Segoe UI", 9.75F),
                BackColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 20, 6)
            };

            cbNV_ChucVu = new ComboBox()
            {
                Font = new Font("Segoe UI", 9.75F),
                BackColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 20, 6)
            };

            cbNV_TrangThai = new ComboBox()
            {
                Font = new Font("Segoe UI", 9.75F),
                BackColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 20, 6)
            };
            cbNV_TrangThai.Items.AddRange(new object[] { "Hoạt động", "Ngưng hoạt động" });
            cbNV_TrangThai.SelectedIndex = 0;

            txtNV_SDT = TaoOInputNV();
            txtNV_SDT.MaxLength = 15;
            txtNV_Email = TaoOInputNV();
            txtNV_Email.MaxLength = 100;
            txtNV_CCCD = TaoOInputNV();
            txtNV_CCCD.MaxLength = 12;
            txtNV_TenDN = TaoOInputNV();
            txtNV_TenDN.MaxLength = 50;
            txtNV_MatKhau = TaoOInputNV();
            txtNV_MatKhau.MaxLength = 100;
            txtNV_MatKhau.UseSystemPasswordChar = true;
            txtNV_MatKhau.PlaceholderText = "Tối thiểu 6 ký tự";

            // Hàng 0
            tlpForm.Controls.Add(TaoNhanNV("Mã nhân viên:"), 0, 0);
            tlpForm.Controls.Add(txtNV_Ma, 1, 0);
            tlpForm.Controls.Add(TaoNhanNV("Chức vụ *:"), 2, 0);
            tlpForm.Controls.Add(cbNV_ChucVu, 3, 0);

            // Hàng 1
            tlpForm.Controls.Add(TaoNhanNV("Họ và tên *:"), 0, 1);
            tlpForm.Controls.Add(txtNV_HoTen, 1, 1);
            tlpForm.Controls.Add(TaoNhanNV("Số điện thoại *:"), 2, 1);
            tlpForm.Controls.Add(txtNV_SDT, 3, 1);

            // Hàng 2
            tlpForm.Controls.Add(TaoNhanNV("Giới tính *:"), 0, 2);
            tlpForm.Controls.Add(flowGioiTinh, 1, 2);
            tlpForm.Controls.Add(TaoNhanNV("Email:"), 2, 2);
            tlpForm.Controls.Add(txtNV_Email, 3, 2);

            // Hàng 3
            tlpForm.Controls.Add(TaoNhanNV("Ngày sinh *:"), 0, 3);
            tlpForm.Controls.Add(dtpNV_NgaySinh, 1, 3);
            tlpForm.Controls.Add(TaoNhanNV("Số CCCD:"), 2, 3);
            tlpForm.Controls.Add(txtNV_CCCD, 3, 3);

            // Hàng 4
            tlpForm.Controls.Add(TaoNhanNV("Quê quán:"), 0, 4);
            tlpForm.Controls.Add(cbNV_QueQuan, 1, 4);
            tlpForm.Controls.Add(TaoNhanNV("Tên đăng nhập *:"), 2, 4);
            tlpForm.Controls.Add(txtNV_TenDN, 3, 4);

            // Hàng 5
            tlpForm.Controls.Add(TaoNhanNV("Trạng thái:"), 0, 5);
            tlpForm.Controls.Add(cbNV_TrangThai, 1, 5);
            tlpForm.Controls.Add(TaoNhanNV("Mật khẩu *:"), 2, 5);
            tlpForm.Controls.Add(txtNV_MatKhau, 3, 5);

            grpThongTin.Controls.Add(tlpForm);
            pnlTop.Controls.Add(grpThongTin);
            pnlTop.Controls.Add(pnlGap);
            pnlTop.Controls.Add(grpChucNang);

            // 3. Thanh tìm kiếm và lọc giữa 2 nửa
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

            txtNhanVienSearch = TaoOInputNV();
            txtNhanVienSearch.Dock = DockStyle.None;
            txtNhanVienSearch.Size = new Size(260, 32);
            txtNhanVienSearch.PlaceholderText = "Tên, SĐT, email, tài khoản...";
            txtNhanVienSearch.Margin = new Padding(0, 2, 20, 0);
            txtNhanVienSearch.TextChanged += (s, e) => LoadNhanVienDataGrid();

            cbNhanVienLocChucVu = new ComboBox()
            {
                Width = 196,
                Font = new Font("Segoe UI", 9.75F),
                BackColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 3, 0, 0)
            };
            cbNhanVienLocChucVu.Items.Add("Tất cả chức vụ");

            pnlSearch.Controls.Add(lblTim, 0, 0);
            pnlSearch.Controls.Add(txtNhanVienSearch, 1, 0);
            pnlSearch.Controls.Add(cbNhanVienLocChucVu, 2, 0);
            pnlSearch.Controls.Add(new Panel() { Width = 1, Height = 1 }, 3, 0);

            // 4. Nửa dưới: Danh sách nhân viên
            dgvNhanVien = new DataGridView()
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
            UITheme.ApplyModernGrid(dgvNhanVien);
            dgvNhanVien.CellClick += DgvNhanVien_CellClick;
            dgvNhanVien.CellFormatting += DgvNhanVien_CellFormatting;
            dgvNhanVien.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) BtnNhanVienChiTiet_Click(s, EventArgs.Empty);
            };
            dgvNhanVien.DataBindingComplete += (s, e) =>
            {
                if (string.IsNullOrEmpty(selectedMaNV))
                {
                    dgvNhanVien.ClearSelection();
                    if (dgvNhanVien.CurrentCell != null) dgvNhanVien.CurrentCell = null;
                }
            };

            pnlWrap.Controls.Add(dgvNhanVien);
            pnlWrap.Controls.Add(pnlSearch);
            pnlWrap.Controls.Add(pnlTop);
            pnlWrap.Controls.Add(lblTieuDe);
            pnlContent.Controls.Add(pnlWrap);

            NapDanhMucNhanVien();
            cbNhanVienLocChucVu.SelectedIndexChanged += (s, e) => LoadNhanVienDataGrid();
            CapNhatTrangThaiNutNV();
            LoadNhanVienDataGrid();
        }

        private void NapDanhMucNhanVien()
        {
            try
            {
                ModuleHelper.LoadComboBoxData(cbNV_ChucVu,
                    "SELECT MaChucVu, TenChucVu FROM CHUCVU ORDER BY MaChucVu", "TenChucVu", "MaChucVu");
                cbNV_ChucVu.SelectedIndex = -1;

                DataTable dtCV = DatabaseHelper.ExecuteQuery("SELECT TenChucVu FROM CHUCVU ORDER BY MaChucVu");
                foreach (DataRow r in dtCV.Rows)
                    cbNhanVienLocChucVu.Items.Add(r["TenChucVu"].ToString() ?? "");
                cbNhanVienLocChucVu.SelectedIndex = 0;

                DataTable dtQQ = DatabaseHelper.ExecuteQuery("SELECT MaQueQuan, TenQueQuan FROM QUEQUAN ORDER BY TenQueQuan");
                cbNV_QueQuan.Items.Clear();
                _queQuanTheoTen.Clear();
                foreach (DataRow r in dtQQ.Rows)
                {
                    string ten = r["TenQueQuan"].ToString() ?? "";
                    cbNV_QueQuan.Items.Add(ten);
                    _queQuanTheoTen[ten] = Convert.ToInt32(r["MaQueQuan"]);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được danh mục nhân viên: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatTrangThaiNutNV()
        {
            bool coChon = int.TryParse(selectedMaNV, out int maNV);
            if (btnNV_Them != null) btnNV_Them.Enabled = !coChon;
            if (btnNV_Sua != null) btnNV_Sua.Enabled = coChon;
            if (btnNV_TrangThai != null)
            {
                bool dangNgung = selectedTrangThai == "Ngưng hoạt động";
                btnNV_TrangThai.Text = dangNgung ? "Kích hoạt" : "Ngưng HĐ";
                btnNV_TrangThai.FillColor = dangNgung ? UITheme.Primary : MauNutXoa;
                btnNV_TrangThai.Enabled = coChon;
            }
            if (btnNV_LamMoi != null) btnNV_LamMoi.Enabled = true;

            if (cbNV_ChucVu != null)
                cbNV_ChucVu.Enabled = !(coChon && maNV == MaDangNhapHeThong());
            if (txtNV_MatKhau != null)
                txtNV_MatKhau.PlaceholderText = coChon ? "Để trống nếu giữ mật khẩu cũ" : "Tối thiểu 6 ký tự";
        }

        private void XoaTrangFormNhanVien()
        {
            selectedMaNV = "";
            selectedTrangThai = "";
            txtNV_Ma.Text = "";
            txtNV_HoTen.Text = "";
            rbNV_Nam.Checked = false;
            rbNV_Nu.Checked = false;
            dtpNV_NgaySinh.Value = new DateTime(1998, 1, 1);
            cbNV_QueQuan.Text = "";
            cbNV_ChucVu.SelectedIndex = -1;
            cbNV_TrangThai.SelectedIndex = 0;
            txtNV_SDT.Text = "";
            txtNV_Email.Text = "";
            txtNV_CCCD.Text = "";
            txtNV_TenDN.Text = "";
            txtNV_MatKhau.Text = "";
            CapNhatTrangThaiNutNV();
            dgvNhanVien.ClearSelection();
            txtNV_HoTen.Focus();
        }

        private void NapNhanVienLenForm(int maNV)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT NV.MaNV, NV.HoTen, ISNULL(NV.GioiTinh, N'') AS GioiTinh,
                             NV.NgaySinh, ISNULL(QQ.TenQueQuan, N'') AS TenQueQuan,
                             ISNULL(NV.SoCCCD, N'') AS SoCCCD, NV.SDT,
                             ISNULL(NV.Email, N'') AS Email, NV.TenDangNhap,
                             NV.MaChucVu, NV.TrangThai
                      FROM NHANVIEN NV
                      LEFT JOIN QUEQUAN QQ ON NV.MaQueQuan = QQ.MaQueQuan
                      WHERE NV.MaNV = @Ma",
                    new SqlParameter[] { new SqlParameter("@Ma", maNV) });
                if (dt.Rows.Count == 0) return;

                DataRow r = dt.Rows[0];
                txtNV_Ma.Text = r["MaNV"].ToString();
                txtNV_HoTen.Text = r["HoTen"].ToString();
                string gt = (r["GioiTinh"].ToString() ?? "").Trim();
                rbNV_Nam.Checked = gt == "Nam";
                rbNV_Nu.Checked = gt == "Nữ";
                if (r["NgaySinh"] != DBNull.Value)
                    dtpNV_NgaySinh.Value = Convert.ToDateTime(r["NgaySinh"]);
                cbNV_QueQuan.Text = r["TenQueQuan"].ToString();
                txtNV_CCCD.Text = r["SoCCCD"].ToString();
                txtNV_SDT.Text = r["SDT"].ToString();
                txtNV_Email.Text = r["Email"].ToString();
                txtNV_TenDN.Text = r["TenDangNhap"].ToString();
                txtNV_MatKhau.Text = "";
                cbNV_ChucVu.SelectedValue = r["MaChucVu"];
                selectedTrangThai = r["TrangThai"].ToString() ?? "Hoạt động";
                ModuleHelper.SetComboByText(cbNV_TrangThai, selectedTrangThai);
                CapNhatTrangThaiNutNV();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được chi tiết nhân viên: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNhanVienDataGrid()
        {
            if (dgvNhanVien == null) return;

            string tuKhoa = txtNhanVienSearch?.Text.Trim() ?? "";
            string chucVu = cbNhanVienLocChucVu?.SelectedIndex > 0
                ? cbNhanVienLocChucVu.SelectedItem?.ToString() ?? "" : "";

            string query = @"SELECT NV.MaNV AS [Mã],
                                    NV.HoTen AS [Họ tên],
                                    ISNULL(NV.GioiTinh, N'') AS [Giới tính],
                                    CASE WHEN NV.NgaySinh IS NULL THEN N'Chưa rõ'
                                         ELSE CONVERT(NVARCHAR(10), NV.NgaySinh, 103) END AS [Ngày sinh],
                                    CV.TenChucVu AS [Chức vụ],
                                    NV.SDT AS [Số điện thoại],
                                    ISNULL(NV.Email, N'') AS [Email],
                                    ISNULL(NV.SoCCCD, N'') AS [CCCD],
                                    ISNULL(QQ.TenQueQuan, N'Chưa cập nhật') AS [Quê quán],
                                    NV.TenDangNhap AS [Tài khoản],
                                    NV.TrangThai AS [Trạng thái]
                             FROM NHANVIEN NV
                             JOIN CHUCVU CV ON NV.MaChucVu = CV.MaChucVu
                             LEFT JOIN QUEQUAN QQ ON NV.MaQueQuan = QQ.MaQueQuan
                             WHERE (@TuKhoa = ''
                                    OR NV.HoTen LIKE @TuKhoa
                                    OR NV.SDT LIKE @TuKhoa
                                    OR NV.TenDangNhap LIKE @TuKhoa
                                    OR ISNULL(NV.Email, '') LIKE @TuKhoa)
                               AND (@ChucVu = '' OR CV.TenChucVu = @ChucVu)
                             ORDER BY NV.MaNV ASC";

            SqlParameter[] pars =
            {
                new SqlParameter("@TuKhoa", string.IsNullOrEmpty(tuKhoa) ? "" : "%" + tuKhoa + "%"),
                new SqlParameter("@ChucVu", chucVu)
            };

            try
            {
                dgvNhanVien.DataSource = DatabaseHelper.ExecuteQuery(query, pars);
                UITheme.AutoFitColumnWidths(dgvNhanVien);

                if (int.TryParse(selectedMaNV, out int maDangChon))
                {
                    bool timThay = false;
                    foreach (DataGridViewRow row in dgvNhanVien.Rows)
                    {
                        if (row.Cells["Mã"]?.Value?.ToString() == maDangChon.ToString())
                        {
                            row.Selected = true;
                            timThay = true;
                            break;
                        }
                    }
                    if (!timThay) XoaTrangFormNhanVien();
                }
                else
                {
                    dgvNhanVien.ClearSelection();
                    if (dgvNhanVien.CurrentCell != null) dgvNhanVien.CurrentCell = null;
                    CapNhatTrangThaiNutNV();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được danh sách nhân viên: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvNhanVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
            selectedMaNV = row.Cells["Mã"]?.Value?.ToString() ?? "";
            selectedTrangThai = row.Cells["Trạng thái"]?.Value?.ToString() ?? "";
            if (int.TryParse(selectedMaNV, out int maNV))
                NapNhanVienLenForm(maNV);
        }

        private void DgvNhanVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvNhanVien.Columns[e.ColumnIndex].Name != "Trạng thái") return;

            string? trangThai = e.Value?.ToString();
            if (trangThai != "Hoạt động" && trangThai != "Ngưng hoạt động") return;

            e.CellStyle!.ForeColor = trangThai == "Hoạt động" ? Color.FromArgb(22, 163, 74) : UITheme.Danger;
            e.CellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        }

        private bool LayVaKiemTraDuLieuNhanVien(int? maHienTai, out SqlParameter[] pars, out string hoTenOut, out bool coMatKhauMoi)
        {
            pars = Array.Empty<SqlParameter>();
            hoTenOut = txtNV_HoTen.Text.Trim();
            coMatKhauMoi = false;

            bool themMoi = maHienTai == null;
            string gioiTinh = rbNV_Nam.Checked ? "Nam" : rbNV_Nu.Checked ? "Nữ" : "";
            string sdt = txtNV_SDT.Text.Trim();
            string email = txtNV_Email.Text.Trim();
            string cccd = txtNV_CCCD.Text.Trim();
            string tenDN = txtNV_TenDN.Text.Trim();
            string matKhau = txtNV_MatKhau.Text.Trim();
            string tenQueQuan = cbNV_QueQuan.Text.Trim();

            if (string.IsNullOrEmpty(hoTenOut) || string.IsNullOrEmpty(tenDN) || cbNV_ChucVu.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ tên, Tên đăng nhập và chọn Chức vụ!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!ModuleHelper.HoTenHopLe(hoTenOut))
            {
                MessageBox.Show("Họ tên chưa hợp lệ (2-100 ký tự, phải có chữ cái, không nhập toàn số)!",
                    "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNV_HoTen.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(gioiTinh))
            {
                MessageBox.Show("Vui lòng chọn giới tính!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            DateTime ngaySinh = dtpNV_NgaySinh.Value.Date;
            int tuoi = DateTime.Today.Year - ngaySinh.Year - (ngaySinh.Date > DateTime.Today.AddYears(-(DateTime.Today.Year - ngaySinh.Year)) ? 1 : 0);
            if (ngaySinh > DateTime.Today || tuoi < 18 || tuoi > 70)
            {
                MessageBox.Show("Ngày sinh không hợp lệ (nhân viên phải từ 18 đến 70 tuổi)!",
                    "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNV_NgaySinh.Focus();
                return false;
            }
            if (!ModuleHelper.SdtHopLe(sdt))
            {
                MessageBox.Show("Số điện thoại phải gồm đúng 10 chữ số (VD: 0901234567)!",
                    "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNV_SDT.Focus();
                return false;
            }
            if (email.Length > 0 && !ModuleHelper.EmailHopLe(email))
            {
                MessageBox.Show("Email không hợp lệ (VD: an.nguyen@email.vn)!",
                    "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNV_Email.Focus();
                return false;
            }
            if (cccd.Length > 0 && (cccd.Length != 12 || !long.TryParse(cccd, out _)))
            {
                MessageBox.Show("Số CCCD phải gồm đúng 12 chữ số (hoặc để trống nếu chưa có)!",
                    "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNV_CCCD.Focus();
                return false;
            }
            if (tenDN.Contains(' ') || tenDN.Length < 3)
            {
                MessageBox.Show("Tên đăng nhập không có khoảng trắng và phải từ 3 ký tự trở lên!",
                    "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNV_TenDN.Focus();
                return false;
            }
            if (themMoi && matKhau.Length == 0)
            {
                MessageBox.Show("Vui lòng đặt mật khẩu ban đầu cho nhân viên mới!",
                    "Thiếu mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNV_MatKhau.Focus();
                return false;
            }
            if (matKhau.Length > 0 && matKhau.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải từ 6 ký tự trở lên!",
                    "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNV_MatKhau.Focus();
                return false;
            }

            int? maQueQuan = null;
            if (tenQueQuan.Length > 0)
            {
                if (!_queQuanTheoTen.TryGetValue(tenQueQuan, out int maQQ))
                {
                    MessageBox.Show($"Quê quán '{tenQueQuan}' chưa có trong danh mục tỉnh/thành. Hãy chọn từ danh sách gợi ý hoặc để trống.",
                        "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbNV_QueQuan.Focus();
                    return false;
                }
                maQueQuan = maQQ;
            }

            string? maStr = maHienTai?.ToString();
            if (ModuleHelper.TrungGiaTri("NHANVIEN", "SDT", sdt, "MaNV", maStr))
            {
                MessageBox.Show($"Số điện thoại '{sdt}' đã được dùng cho nhân viên khác!", "Trùng dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNV_SDT.Focus();
                return false;
            }
            if (!string.IsNullOrEmpty(email) && ModuleHelper.TrungGiaTri("NHANVIEN", "Email", email, "MaNV", maStr))
            {
                MessageBox.Show($"Email '{email}' đã được dùng cho nhân viên khác!", "Trùng dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNV_Email.Focus();
                return false;
            }
            if (!string.IsNullOrEmpty(cccd) && ModuleHelper.TrungGiaTri("NHANVIEN", "SoCCCD", cccd, "MaNV", maStr))
            {
                MessageBox.Show($"Số CCCD '{cccd}' đã được dùng cho nhân viên khác!", "Trùng dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNV_CCCD.Focus();
                return false;
            }
            if (ModuleHelper.TrungGiaTri("NHANVIEN", "TenDangNhap", tenDN, "MaNV", maStr))
            {
                MessageBox.Show($"Tên đăng nhập '{tenDN}' đã tồn tại!", "Trùng dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNV_TenDN.Focus();
                return false;
            }

            coMatKhauMoi = matKhau.Length > 0;
            var listPars = new List<SqlParameter>
            {
                new SqlParameter("@HoTen", hoTenOut),
                new SqlParameter("@GioiTinh", gioiTinh),
                new SqlParameter("@NgaySinh", ngaySinh),
                new SqlParameter("@MaQueQuan", maQueQuan.HasValue ? (object)maQueQuan.Value : DBNull.Value),
                new SqlParameter("@SoCCCD", string.IsNullOrEmpty(cccd) ? (object)DBNull.Value : cccd),
                new SqlParameter("@SDT", sdt),
                new SqlParameter("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email),
                new SqlParameter("@TenDN", tenDN),
                new SqlParameter("@MaChucVu", cbNV_ChucVu.SelectedValue!),
                new SqlParameter("@TrangThai", cbNV_TrangThai.SelectedIndex >= 0 ? cbNV_TrangThai.Text : "Hoạt động")
            };
            if (coMatKhauMoi)
                listPars.Add(new SqlParameter("@MatKhau", PasswordHasher.HashPassword(matKhau)));

            pars = listPars.ToArray();
            return true;
        }

        private void BtnNhanVienThem_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!LayVaKiemTraDuLieuNhanVien(null, out SqlParameter[] pars, out string hoTen, out _)) return;

                DataTable dtMoi = DatabaseHelper.ExecuteQuery(
                    @"INSERT INTO NHANVIEN (HoTen, GioiTinh, NgaySinh, MaQueQuan, SoCCCD, SDT, Email,
                                            TenDangNhap, MatKhau, MaChucVu, TrangThai)
                      VALUES (@HoTen, @GioiTinh, @NgaySinh, @MaQueQuan, @SoCCCD, @SDT, @Email,
                              @TenDN, @MatKhau, @MaChucVu, @TrangThai);
                      SELECT CAST(SCOPE_IDENTITY() AS INT);", pars);
                int maMoi = Convert.ToInt32(dtMoi.Rows[0][0]);

                AuditLog.Ghi("Thêm nhân viên", $"Tạo hồ sơ nhân viên '{hoTen}' (#{maMoi}).");
                MessageBox.Show($"Đã thêm nhân viên '{hoTen}' thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                XoaTrangFormNhanVien();
                LoadNhanVienDataGrid();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không thêm được nhân viên: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNhanVienSua_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaNV, out int maNV))
            {
                MessageBox.Show("Vui lòng chọn một nhân viên trên danh sách trước đã!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!LayVaKiemTraDuLieuNhanVien(maNV, out SqlParameter[] basePars, out string hoTen, out bool coMatKhauMoi))
                    return;

                var pars = new List<SqlParameter>(basePars) { new SqlParameter("@Ma", maNV) };
                string lenh = coMatKhauMoi
                    ? @"UPDATE NHANVIEN SET HoTen = @HoTen, GioiTinh = @GioiTinh, NgaySinh = @NgaySinh,
                                            MaQueQuan = @MaQueQuan, SoCCCD = @SoCCCD, SDT = @SDT,
                                            Email = @Email, TenDangNhap = @TenDN, MatKhau = @MatKhau,
                                            MaChucVu = @MaChucVu, TrangThai = @TrangThai
                        WHERE MaNV = @Ma"
                    : @"UPDATE NHANVIEN SET HoTen = @HoTen, GioiTinh = @GioiTinh, NgaySinh = @NgaySinh,
                                            MaQueQuan = @MaQueQuan, SoCCCD = @SoCCCD, SDT = @SDT,
                                            Email = @Email, TenDangNhap = @TenDN,
                                            MaChucVu = @MaChucVu, TrangThai = @TrangThai
                        WHERE MaNV = @Ma";

                if (!ModuleHelper.Ghi("Cập nhật nhân viên '" + hoTen + "'", lenh, pars.ToArray())) return;

                AuditLog.Ghi("Sửa nhân viên", $"Cập nhật hồ sơ nhân viên '{hoTen}' (#{maNV}).");
                MessageBox.Show($"Đã cập nhật nhân viên '{hoTen}' thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadNhanVienDataGrid();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không cập nhật được nhân viên: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNhanVienChiTiet_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaNV, out int maNV)) return;

            using FrmChiTietNhanVien frm = new FrmChiTietNhanVien(maNV);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                NapNhanVienLenForm(maNV);
                LoadNhanVienDataGrid();
            }
        }

        private void BtnNhanVienTrangThai_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaNV, out int maNV))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần đổi trạng thái!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool sangHoatDong = selectedTrangThai == "Ngưng hoạt động";
            string trangThaiCu = sangHoatDong ? "Ngưng hoạt động" : "Hoạt động";
            string trangThaiMoi = sangHoatDong ? "Hoạt động" : "Ngưng hoạt động";

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT NV.HoTen, NV.TrangThai,
                             ISNULL(DP.SoDon, 0) AS SoDon,
                             ISNULL(HD.SoHoaDon, 0) AS SoHoaDon
                      FROM NHANVIEN NV
                      OUTER APPLY (SELECT COUNT(*) AS SoDon FROM DATPHONG WHERE MaNV = NV.MaNV) DP
                      OUTER APPLY (SELECT COUNT(*) AS SoHoaDon FROM HOADON WHERE MaNV = NV.MaNV) HD
                      WHERE NV.MaNV = @Ma",
                    new SqlParameter[] { new SqlParameter("@Ma", maNV) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Nhân viên này không còn trong danh sách, vui lòng tải lại.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNhanVienDataGrid();
                    return;
                }

                string hoTen = dt.Rows[0]["HoTen"].ToString() ?? "";
                string trangThaiHienTai = dt.Rows[0]["TrangThai"].ToString() ?? "";
                if (trangThaiHienTai != trangThaiCu)
                {
                    MessageBox.Show($"Trạng thái của '{hoTen}' đã được thay đổi thành '{trangThaiHienTai}' bởi thao tác khác.\nDanh sách sẽ được tải lại để bạn chọn lại.",
                        "Dữ liệu đã thay đổi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadNhanVienDataGrid();
                    return;
                }

                if (!sangHoatDong && MaDangNhapHeThong() == maNV)
                {
                    MessageBox.Show("Bạn không thể ngưng hoạt động chính tài khoản đang đăng nhập,\nvì như vậy sẽ tự khóa quyền vào hệ thống của mình.",
                        "Không thể thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string xacNhan = sangHoatDong
                    ? $"Kích hoạt lại '{hoTen}' để người này đăng nhập và thao tác nghiệp vụ?"
                    : $"Cho ngưng hoạt động '{hoTen}'?\n\n"
                      + $"Nhân viên này đang có {dt.Rows[0]["SoDon"]} phiếu đặt phòng và {dt.Rows[0]["SoHoaDon"]} hóa đơn đã lập.\n"
                      + "Hồ sơ vẫn được giữ nguyên để tra cứu, chỉ mất quyền đăng nhập.";

                if (MessageBox.Show(xacNhan, "Xác nhận đổi trạng thái",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                int soDong = DatabaseHelper.ExecuteNonQuery(
                    @"UPDATE NHANVIEN SET TrangThai = @Moi WHERE MaNV = @Ma AND TrangThai = @Cu",
                    new SqlParameter[]
                    {
                        new SqlParameter("@Moi", trangThaiMoi),
                        new SqlParameter("@Ma", maNV),
                        new SqlParameter("@Cu", trangThaiCu)
                    });

                if (soDong == 0)
                {
                    MessageBox.Show("Trạng thái vừa bị thay đổi bởi thao tác khác, danh sách đã tải lại.",
                        "Không cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadNhanVienDataGrid();
                    return;
                }

                AuditLog.Ghi(sangHoatDong ? "Kích hoạt nhân viên" : "Ngưng hoạt động nhân viên",
                    $"'{hoTen}' (#{maNV}): {trangThaiCu} -> {trangThaiMoi}.");
                XoaTrangFormNhanVien();
                LoadNhanVienDataGrid();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không đổi được trạng thái nhân viên: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int MaDangNhapHeThong() => Session.MaNV > 0 ? Session.MaNV : 0;
    }
}
