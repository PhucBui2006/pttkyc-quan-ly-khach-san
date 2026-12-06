using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        private DataGridView dgvPhongDangO = null!;
        private DataGridView dgvSuDungDV = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtSD_TimPhong = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtSD_PhongKhach = null!;
        private ComboBox cbSD_DichVu = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtSD_DonGia = null!;
        private NumericUpDown nudSD_SoLuong = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtSD_ThanhTien = null!;
        private Label lblSuDungTongKet = null!;

        private Guna.UI2.WinForms.Guna2Button btnSD_Them = null!;
        private Guna.UI2.WinForms.Guna2Button btnSD_Sua = null!;
        private Guna.UI2.WinForms.Guna2Button btnSD_Xoa = null!;
        private Guna.UI2.WinForms.Guna2Button btnSD_LamMoi = null!;

        private int _selectedMaPhongSD = 0;
        private int _selectedMaPLT_SD = 0;
        private string _selectedSoPhongSD = "";
        private string selectedMaSDDV = "";

        public void LoadServiceUsageView(string targetMaPhong = "")
        {
            SetActiveNav(btnNavServiceUsage);
            pnlContent.Controls.Clear();
            pnlContent.BackColor = SystemColors.Control;
            _selectedMaPhongSD = int.TryParse(targetMaPhong, out int mp) ? mp : 0;
            _selectedMaPLT_SD = 0;
            _selectedSoPhongSD = "";
            selectedMaSDDV = "";

            Panel pnlWrap = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Control,
                Padding = new Padding(16, 10, 16, 14)
            };

            // 1. Tiêu đề
            Label lblTieuDe = new Label()
            {
                Text = "SỬ DỤNG DỊCH VỤ",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                BackColor = SystemColors.Control,
                Dock = DockStyle.Top,
                Height = 38,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // 2. Bố cục chính: Trái = Danh sách phòng/khách đang ở, Phải = Form thêm dịch vụ + Danh sách dịch vụ đã dùng
            Panel pnlBody = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Control,
                Padding = new Padding(0, 4, 0, 0)
            };

            // --- CỘT TRÁI: Danh sách phòng / khách đang lưu trú ---
            GroupBox grpPhongDangO = new GroupBox()
            {
                Text = "Phòng / Khách đang lưu trú",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                BackColor = SystemColors.Control,
                Dock = DockStyle.Left,
                Width = 410,
                Padding = new Padding(12, 10, 12, 12)
            };

            Panel pnlTimPhong = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = SystemColors.Control,
                Padding = new Padding(0, 2, 0, 8)
            };

            txtSD_TimPhong = TaoOInputSD();
            txtSD_TimPhong.Dock = DockStyle.Fill;
            txtSD_TimPhong.Margin = new Padding(0);
            txtSD_TimPhong.PlaceholderText = "Tìm phòng, tên khách, CCCD...";
            txtSD_TimPhong.TextChanged += (s, e) => NapDanhSachPhongDangO();
            pnlTimPhong.Controls.Add(txtSD_TimPhong);

            dgvPhongDangO = new DataGridView()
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
            UITheme.ApplyModernGrid(dgvPhongDangO);
            dgvPhongDangO.CellClick += DgvPhongDangO_CellClick;
            dgvPhongDangO.DataBindingComplete += (s, e) =>
            {
                if (_selectedMaPhongSD == 0)
                {
                    dgvPhongDangO.ClearSelection();
                    if (dgvPhongDangO.CurrentCell != null) dgvPhongDangO.CurrentCell = null;
                }
            };

            grpPhongDangO.Controls.Add(dgvPhongDangO);
            grpPhongDangO.Controls.Add(pnlTimPhong);

            Panel pnlGapCol = new Panel() { Dock = DockStyle.Left, Width = 14, BackColor = SystemColors.Control };

            // --- CỘT PHẢI ---
            Panel pnlRight = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Control
            };

            // Nửa trên cột phải: Form thêm/sửa dịch vụ + GroupBox Chức năng
            Panel pnlRightTop = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 266,
                BackColor = SystemColors.Control,
                Padding = new Padding(0, 0, 0, 8)
            };

            GroupBox grpChucNang = new GroupBox()
            {
                Text = "Chức năng",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                BackColor = SystemColors.Control,
                Dock = DockStyle.Right,
                Width = 176,
                Padding = new Padding(14, 12, 14, 10)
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

            Guna.UI2.WinForms.Guna2Button TaoNutSD(string loai, string text, Color mau, EventHandler click)
            {
                var btn = CreateNutThaoTac(loai, text, mau, click, rightMargin: 0);
                btn.Dock = DockStyle.Fill;
                btn.Margin = new Padding(4, 4, 4, 4);
                return btn;
            }

            btnSD_Them = TaoNutSD("them", "Thêm DV", MauNutThem, BtnSuDungThem_Click);
            btnSD_Sua = TaoNutSD("sua", "Sửa SL", MauNutSua, BtnSuDungSua_Click);
            btnSD_Xoa = TaoNutSD("xoa", "Xóa DV", MauNutXoa, BtnSuDungXoa_Click);
            btnSD_LamMoi = TaoNutSD("tailai", "Làm mới", MauNutTaiLai, (s, e) => LamMoiTrangSuDungDV());

            tlpNut.Controls.Add(btnSD_Them, 0, 0);
            tlpNut.Controls.Add(btnSD_Sua, 0, 1);
            tlpNut.Controls.Add(btnSD_Xoa, 0, 2);
            tlpNut.Controls.Add(btnSD_LamMoi, 0, 3);
            grpChucNang.Controls.Add(tlpNut);

            Panel pnlGapNut = new Panel() { Dock = DockStyle.Right, Width = 14, BackColor = SystemColors.Control };

            GroupBox grpFormDV = new GroupBox()
            {
                Text = "Thêm / Cập nhật dịch vụ cho phòng",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                BackColor = SystemColors.Control,
                Dock = DockStyle.Fill,
                Padding = new Padding(14, 10, 14, 10)
            };

            TableLayoutPanel tlpForm = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 5,
                BackColor = SystemColors.Control
            };
            UITheme.BatDoubleBuffered(tlpForm);
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 5; i++) tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            Label TaoNhanSD(string text) => new Label()
            {
                Text = text,
                Font = new Font("Segoe UI", 9.75F),
                ForeColor = Color.FromArgb(15, 23, 42),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(4, 0, 0, 0)
            };

            txtSD_PhongKhach = TaoOInputSD(readOnly: true);
            txtSD_PhongKhach.PlaceholderText = "Chọn 1 phòng ở danh sách bên trái...";

            cbSD_DichVu = new ComboBox()
            {
                Font = new Font("Segoe UI", 9.75F),
                BackColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 6, 6)
            };
            cbSD_DichVu.SelectedIndexChanged += (s, e) => CapNhatGiaVaThanhTien();

            txtSD_DonGia = TaoOInputSD(readOnly: true);
            txtSD_DonGia.Text = "0 đ";

            nudSD_SoLuong = new NumericUpDown()
            {
                Font = new Font("Segoe UI", 10F),
                Minimum = 1,
                Maximum = 999,
                Value = 1,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 7, 6, 6)
            };
            nudSD_SoLuong.ValueChanged += (s, e) => CapNhatGiaVaThanhTien();

            txtSD_ThanhTien = TaoOInputSD(readOnly: true);
            txtSD_ThanhTien.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtSD_ThanhTien.ForeColor = Color.FromArgb(30, 58, 138);
            txtSD_ThanhTien.Text = "0 đ";

            tlpForm.Controls.Add(TaoNhanSD("Phòng / Khách:"), 0, 0);
            tlpForm.Controls.Add(txtSD_PhongKhach, 1, 0);
            tlpForm.Controls.Add(TaoNhanSD("Dịch vụ *:"), 0, 1);
            tlpForm.Controls.Add(cbSD_DichVu, 1, 1);
            tlpForm.Controls.Add(TaoNhanSD("Đơn giá:"), 0, 2);
            tlpForm.Controls.Add(txtSD_DonGia, 1, 2);
            tlpForm.Controls.Add(TaoNhanSD("Số lượng *:"), 0, 3);
            tlpForm.Controls.Add(nudSD_SoLuong, 1, 3);
            tlpForm.Controls.Add(TaoNhanSD("Thành tiền:"), 0, 4);
            tlpForm.Controls.Add(txtSD_ThanhTien, 1, 4);

            grpFormDV.Controls.Add(tlpForm);
            pnlRightTop.Controls.Add(grpFormDV);
            pnlRightTop.Controls.Add(pnlGapNut);
            pnlRightTop.Controls.Add(grpChucNang);

            // Nửa dưới cột phải: Danh sách dịch vụ đã sử dụng
            GroupBox grpDaSuDung = new GroupBox()
            {
                Text = "Dịch vụ đã sử dụng",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                BackColor = SystemColors.Control,
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 8, 12, 12)
            };

            lblSuDungTongKet = new Label()
            {
                Text = "Đang tải...",
                Font = new Font("Segoe UI", 9.75F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleRight
            };

            dgvSuDungDV = new DataGridView()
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
            UITheme.ApplyModernGrid(dgvSuDungDV);
            dgvSuDungDV.CellClick += DgvSuDungDV_CellClick;
            dgvSuDungDV.DataBindingComplete += (s, e) =>
            {
                if (string.IsNullOrEmpty(selectedMaSDDV))
                {
                    dgvSuDungDV.ClearSelection();
                    if (dgvSuDungDV.CurrentCell != null) dgvSuDungDV.CurrentCell = null;
                }
            };

            grpDaSuDung.Controls.Add(dgvSuDungDV);
            grpDaSuDung.Controls.Add(lblSuDungTongKet);

            pnlRight.Controls.Add(grpDaSuDung);
            pnlRight.Controls.Add(pnlRightTop);

            pnlBody.Controls.Add(pnlRight);
            pnlBody.Controls.Add(pnlGapCol);
            pnlBody.Controls.Add(grpPhongDangO);

            pnlWrap.Controls.Add(pnlBody);
            pnlWrap.Controls.Add(lblTieuDe);
            pnlContent.Controls.Add(pnlWrap);

            NapComboDichVu();
            NapDanhSachPhongDangO();
            LoadSuDungDataGrid();
            CapNhatTrangThaiNutSD();
        }

        private Guna.UI2.WinForms.Guna2TextBox TaoOInputSD(bool readOnly = false)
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
                Margin = new Padding(0, 6, 6, 6)
            };
            tb.FocusedState.BorderColor = UITheme.Primary;
            tb.HoverState.BorderColor = Color.FromArgb(71, 85, 105);
            return tb;
        }

        private void NapComboDichVu()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT MaDV, DonGia, TenDV, DonViTinh,
                             TenDV + N' - ' + FORMAT(DonGia, 'N0') + N' đ/' + DonViTinh AS HienThi
                      FROM DICHVU
                      WHERE ISNULL(TrangThai, N'Hoạt động') = N'Hoạt động'
                      ORDER BY TenDV");
                cbSD_DichVu.DataSource = dt;
                cbSD_DichVu.DisplayMember = "HienThi";
                cbSD_DichVu.ValueMember = "MaDV";
                CapNhatGiaVaThanhTien();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được danh sách dịch vụ: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatGiaVaThanhTien()
        {
            if (cbSD_DichVu?.SelectedItem is DataRowView r)
            {
                decimal donGia = Convert.ToDecimal(r["DonGia"]);
                decimal thanhTien = donGia * nudSD_SoLuong.Value;
                txtSD_DonGia.Text = $"{donGia:N0} đ";
                txtSD_ThanhTien.Text = $"{thanhTien:N0} đ";
            }
            else
            {
                txtSD_DonGia.Text = "0 đ";
                txtSD_ThanhTien.Text = "0 đ";
            }
        }

        private void NapDanhSachPhongDangO()
        {
            if (dgvPhongDangO == null) return;
            string tuKhoa = txtSD_TimPhong?.Text.Trim() ?? "";

            string query = @"SELECT P.MaPhong,
                                    PLT.MaPhieuLuuTru,
                                    P.SoPhong AS [Phòng],
                                    ISNULL(KH.HoTen, N'') AS [Khách hàng],
                                    ISNULL(KH.CCCD, N'') AS [CCCD],
                                    ISNULL(DV.SoLuot, 0) AS [Số DV]
                             FROM PHIEULUUTRU PLT
                             JOIN PHONG P ON P.MaPhong = PLT.MaPhong
                             LEFT JOIN KHACHLUUTRU KLT ON KLT.MaPhieuLuuTru = PLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                             LEFT JOIN KHACHANG KH ON KH.MaKH = KLT.MaKH
                             OUTER APPLY (SELECT COUNT(*) AS SoLuot FROM SUDUNGDICHVU S WHERE S.MaPhieuLuuTru = PLT.MaPhieuLuuTru) DV
                             WHERE PLT.TrangThai = N'Đang lưu trú'
                               AND (@TuKhoa = ''
                                    OR P.SoPhong LIKE @TuKhoa
                                    OR ISNULL(KH.HoTen, '') LIKE @TuKhoa
                                    OR ISNULL(KH.CCCD, '') LIKE @TuKhoa)
                             ORDER BY P.SoPhong ASC";

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query,
                    new SqlParameter[] { new SqlParameter("@TuKhoa", string.IsNullOrEmpty(tuKhoa) ? "" : "%" + tuKhoa + "%") });
                dgvPhongDangO.DataSource = dt;
                if (dgvPhongDangO.Columns.Contains("MaPhong")) dgvPhongDangO.Columns["MaPhong"].Visible = false;
                if (dgvPhongDangO.Columns.Contains("MaPhieuLuuTru")) dgvPhongDangO.Columns["MaPhieuLuuTru"].Visible = false;
                UITheme.AutoFitColumnWidths(dgvPhongDangO, padding: 24);

                if (_selectedMaPhongSD > 0)
                {
                    bool found = false;
                    foreach (DataGridViewRow row in dgvPhongDangO.Rows)
                    {
                        if (Convert.ToInt32(row.Cells["MaPhong"].Value) == _selectedMaPhongSD)
                        {
                            row.Selected = true;
                            ChonPhongTuDong(row);
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                    {
                        _selectedMaPhongSD = 0;
                        _selectedMaPLT_SD = 0;
                        _selectedSoPhongSD = "";
                        txtSD_PhongKhach.Text = "";
                    }
                }
                else
                {
                    dgvPhongDangO.ClearSelection();
                    if (dgvPhongDangO.CurrentCell != null) dgvPhongDangO.CurrentCell = null;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được danh sách phòng đang ở: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChonPhongTuDong(DataGridViewRow row)
        {
            _selectedMaPhongSD = Convert.ToInt32(row.Cells["MaPhong"].Value);
            _selectedMaPLT_SD = Convert.ToInt32(row.Cells["MaPhieuLuuTru"].Value);
            _selectedSoPhongSD = row.Cells["Phòng"].Value?.ToString() ?? "";
            string khach = row.Cells["Khách hàng"].Value?.ToString() ?? "";
            txtSD_PhongKhach.Text = string.IsNullOrEmpty(khach) ? $"Phòng {_selectedSoPhongSD}" : $"Phòng {_selectedSoPhongSD} - {khach}";
        }

        private void DgvPhongDangO_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            ChonPhongTuDong(dgvPhongDangO.Rows[e.RowIndex]);
            selectedMaSDDV = "";
            cbSD_DichVu.Enabled = true;
            nudSD_SoLuong.Value = 1;
            CapNhatTrangThaiNutSD();
            LoadSuDungDataGrid();
        }

        private void LoadSuDungDataGrid()
        {
            if (dgvSuDungDV == null) return;

            string query = @"SELECT S.MaSDDV AS [Mã],
                                    S.ThoiGian AS [Thời gian],
                                    P.SoPhong AS [Phòng],
                                    D.MaDV,
                                    D.TenDV AS [Dịch vụ],
                                    D.DonViTinh AS [ĐVT],
                                    S.SoLuong AS [Số lượng],
                                    S.DonGia AS [Đơn giá],
                                    S.SoLuong * S.DonGia AS [Thành tiền],
                                    NV.HoTen AS [Nhân viên]
                             FROM SUDUNGDICHVU S
                             JOIN PHIEULUUTRU PLT ON PLT.MaPhieuLuuTru = S.MaPhieuLuuTru
                             JOIN PHONG P ON P.MaPhong = PLT.MaPhong
                             JOIN DICHVU D ON D.MaDV = S.MaDV
                             JOIN NHANVIEN NV ON NV.MaNV = S.MaNV
                             WHERE PLT.TrangThai = N'Đang lưu trú'
                               AND (@MaPhong = 0 OR P.MaPhong = @MaPhong)
                             ORDER BY S.MaSDDV DESC";

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query,
                    new SqlParameter[] { new SqlParameter("@MaPhong", _selectedMaPhongSD) });
                dgvSuDungDV.DataSource = dt;

                if (dgvSuDungDV.Columns.Contains("MaDV")) dgvSuDungDV.Columns["MaDV"].Visible = false;
                if (dgvSuDungDV.Columns.Contains("Thời gian")) dgvSuDungDV.Columns["Thời gian"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                if (dgvSuDungDV.Columns.Contains("Đơn giá")) dgvSuDungDV.Columns["Đơn giá"].DefaultCellStyle.Format = "N0";
                if (dgvSuDungDV.Columns.Contains("Thành tiền")) dgvSuDungDV.Columns["Thành tiền"].DefaultCellStyle.Format = "N0";
                UITheme.AutoFitColumnWidths(dgvSuDungDV);

                decimal tong = 0;
                foreach (DataRow r in dt.Rows)
                    tong += Convert.ToDecimal(r["Thành tiền"]);
                lblSuDungTongKet.Text = dt.Rows.Count == 0
                    ? (_selectedMaPhongSD > 0 ? $"Phòng {_selectedSoPhongSD} chưa sử dụng dịch vụ nào" : "Chưa có lượt sử dụng dịch vụ nào")
                    : $"Tổng: {tong:N0} đ · {dt.Rows.Count} lượt";

                if (string.IsNullOrEmpty(selectedMaSDDV))
                {
                    dgvSuDungDV.ClearSelection();
                    if (dgvSuDungDV.CurrentCell != null) dgvSuDungDV.CurrentCell = null;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được danh sách sử dụng dịch vụ: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatTrangThaiNutSD()
        {
            bool coPhong = _selectedMaPhongSD > 0 && _selectedMaPLT_SD > 0;
            bool coChonDV = int.TryParse(selectedMaSDDV, out _);

            if (btnSD_Them != null) btnSD_Them.Enabled = coPhong && !coChonDV;
            if (btnSD_Sua != null) btnSD_Sua.Enabled = coChonDV;
            if (btnSD_Xoa != null) btnSD_Xoa.Enabled = coChonDV;
            if (btnSD_LamMoi != null) btnSD_LamMoi.Enabled = true;
            if (cbSD_DichVu != null) cbSD_DichVu.Enabled = !coChonDV;
        }

        private void LamMoiTrangSuDungDV()
        {
            selectedMaSDDV = "";
            nudSD_SoLuong.Value = 1;
            if (cbSD_DichVu.Items.Count > 0) cbSD_DichVu.SelectedIndex = 0;
            NapDanhSachPhongDangO();
            LoadSuDungDataGrid();
            CapNhatTrangThaiNutSD();
        }

        private void DgvSuDungDV_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvSuDungDV.Rows[e.RowIndex];
            selectedMaSDDV = row.Cells["Mã"].Value?.ToString() ?? "";

            if (row.Cells["MaDV"].Value != null)
                cbSD_DichVu.SelectedValue = Convert.ToInt32(row.Cells["MaDV"].Value);
            if (row.Cells["Số lượng"].Value != null)
                nudSD_SoLuong.Value = Math.Clamp(Convert.ToInt32(row.Cells["Số lượng"].Value), 1, 999);

            CapNhatGiaVaThanhTien();
            CapNhatTrangThaiNutSD();
        }

        private void BtnSuDungThem_Click(object? sender, EventArgs e)
        {
            if (_selectedMaPhongSD <= 0 || _selectedMaPLT_SD <= 0)
            {
                MessageBox.Show("Vui lòng chọn một phòng đang lưu trú ở danh sách bên trái!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cbSD_DichVu.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ cần thêm!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maDV = Convert.ToInt32(cbSD_DichVu.SelectedValue);
            int soLuong = (int)nudSD_SoLuong.Value;
            string tenDV = (cbSD_DichVu.SelectedItem as DataRowView)?["TenDV"]?.ToString() ?? "";

            try
            {
                string query = @"INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
                                 OUTPUT INSERTED.MaSDDV
                                 SELECT PLT.MaPhieuLuuTru, DV.MaDV, @SoLuong, DV.DonGia, GETDATE(), @MaNV
                                 FROM DICHVU DV
                                 CROSS APPLY (SELECT TOP 1 MaPhieuLuuTru
                                              FROM PHIEULUUTRU
                                              WHERE MaPhong = @MaPhong AND TrangThai = N'Đang lưu trú'
                                              ORDER BY NgayCheckIn DESC) PLT
                                 WHERE DV.MaDV = @MaDV AND ISNULL(DV.TrangThai, N'Hoạt động') = N'Hoạt động'";
                DataTable dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter[]
                {
                    new SqlParameter("@MaPhong", _selectedMaPhongSD),
                    new SqlParameter("@MaDV", maDV),
                    new SqlParameter("@SoLuong", soLuong),
                    new SqlParameter("@MaNV", CurrentUser.GetMaNV())
                });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không thể thêm: phòng đã trả hoặc dịch vụ đã ngừng cung cấp.",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LamMoiTrangSuDungDV();
                    return;
                }

                int maMoi = Convert.ToInt32(dt.Rows[0]["MaSDDV"]);
                AuditLog.Ghi("Ghi nhận dịch vụ", $"Ghi nhận {soLuong} × {tenDV} cho phòng {_selectedSoPhongSD} (#{maMoi}).");
                selectedMaSDDV = "";
                nudSD_SoLuong.Value = 1;
                NapDanhSachPhongDangO();
                LoadSuDungDataGrid();
                CapNhatTrangThaiNutSD();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không thêm được dịch vụ: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSuDungSua_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaSDDV, out int maSDDV))
            {
                MessageBox.Show("Vui lòng chọn một lượt dịch vụ ở bảng bên dưới để sửa số lượng!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soLuong = (int)nudSD_SoLuong.Value;
            try
            {
                string query = @"UPDATE S SET S.SoLuong = @SoLuong
                                 OUTPUT INSERTED.MaSDDV
                                 FROM SUDUNGDICHVU S
                                 JOIN PHIEULUUTRU P ON P.MaPhieuLuuTru = S.MaPhieuLuuTru
                                 WHERE S.MaSDDV = @MaSDDV AND P.TrangThai = N'Đang lưu trú'";
                DataTable dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter[]
                {
                    new SqlParameter("@SoLuong", soLuong),
                    new SqlParameter("@MaSDDV", maSDDV)
                });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không thể cập nhật: phòng đã trả hoặc lượt dịch vụ không còn.",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LamMoiTrangSuDungDV();
                    return;
                }

                AuditLog.Ghi("Sửa lượt dịch vụ", $"Cập nhật số lượng = {soLuong} (#{maSDDV}).");
                selectedMaSDDV = "";
                nudSD_SoLuong.Value = 1;
                LoadSuDungDataGrid();
                CapNhatTrangThaiNutSD();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không cập nhật được lượt dịch vụ: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSuDungXoa_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaSDDV, out int maSDDV))
            {
                MessageBox.Show("Vui lòng chọn lượt dịch vụ cần xóa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string moTa = "";
            if (dgvSuDungDV.SelectedRows.Count > 0)
            {
                DataGridViewRow dong = dgvSuDungDV.SelectedRows[0];
                moTa = $"{dong.Cells["Số lượng"].Value} × {dong.Cells["Dịch vụ"].Value} (Phòng {dong.Cells["Phòng"].Value})";
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa lượt dịch vụ này khỏi phòng?\n\n{moTa}", "Xác nhận xóa",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string query = @"DELETE S
                                 OUTPUT DELETED.MaSDDV
                                 FROM SUDUNGDICHVU S
                                 JOIN PHIEULUUTRU P ON P.MaPhieuLuuTru = S.MaPhieuLuuTru
                                 WHERE S.MaSDDV = @MaSDDV AND P.TrangThai = N'Đang lưu trú'";
                DataTable dt = DatabaseHelper.ExecuteQuery(query,
                    new SqlParameter[] { new SqlParameter("@MaSDDV", maSDDV) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không thể xóa: lượt này không còn hiệu lực hoặc phòng đã được thanh toán.",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LamMoiTrangSuDungDV();
                    return;
                }

                AuditLog.Ghi("Xóa lượt dịch vụ", $"Xóa {moTa} (#{maSDDV}).");
                selectedMaSDDV = "";
                nudSD_SoLuong.Value = 1;
                NapDanhSachPhongDangO();
                LoadSuDungDataGrid();
                CapNhatTrangThaiNutSD();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không xóa được lượt dịch vụ: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
