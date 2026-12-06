using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmThemDatPhong : Form
    {
        private decimal giaHienTai = 0;
        private int? editMaDatPhong = null;
        private int? editMaCTDP = null;
        private bool _dangTaiDuLieu = false;
        private bool _phongDangChonTrungLich = false;

        private Label lblTenDN = null!;
        private TextBox txtTenDN = null!;
        private Label lblMST = null!;
        private TextBox txtMST = null!;
        private Label lblDiaChiDN = null!;
        private TextBox txtDiaChiDN = null!;
        private Label lblHintCongTy = null!;
        private Label lblCocToiThieu = null!;

        private Label lblSoKhachDat = null!;
        private TextBox txtSoKhachDat = null!;
        private Label lblKhachDiCung = null!;
        private TextBox txtKhachDiCung = null!;
        private Button? btnThemPhong;

        public FrmThemDatPhong()
        {
            InitializeComponent();
            UITheme.ApplyTitleBar(this);
        }

        public FrmThemDatPhong(int maDatPhong) : this()
        {
            editMaDatPhong = maDatPhong;
            this.Text = "Cập Nhật Lịch Đặt Phòng";
            lblHeaderTitle.Text = "CẬP NHẬT PHIẾU ĐẶT PHÒNG";
            btnLuu.Text = "Lưu Cập Nhật";
            if (toggleWalkIn != null) toggleWalkIn.Visible = false;
            btnLuu.Location = new Point(22, 36);

            btnThemPhong = new Button
            {
                Text = "Thêm phòng vào đơn",
                Cursor = Cursors.Hand,
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(22, 92),
                Size = new Size(316, 42),
                TabIndex = 11
            };
            btnThemPhong.FlatAppearance.BorderSize = 0;
            btnThemPhong.Click += BtnThemPhongVaoDon_Click;
            grpChucNang.Controls.Add(btnThemPhong);
            btnHuy.Location = new Point(22, 146);
        }

        private void FrmThemDatPhong_Load(object sender, EventArgs e)
        {
            UITheme.DinhDangTienKhiNhap(txtTienCoc);
            dtpNgayNhan.ValueChanged += DtpNgay_ValueChanged;
            dtpNgayTra.ValueChanged += DtpNgay_ValueChanged;
            cbPhong.SelectedIndexChanged += CbPhong_SelectedIndexChanged;


            lblHintCongTy = new Label()
            {
                Text = "Khách công ty: lúc đặt chỉ cần phân loại. Tên DN, MST, địa chỉ nhập khi nhận phòng.",
                Font = new Font("Segoe UI", 8.75F, FontStyle.Italic),
                ForeColor = UITheme.TextMuted,
                BackColor = SystemColors.Control,
                Location = new Point(20, 178),
                Size = new Size(640, 40),
                Visible = false
            };
            grpKhachHang.Controls.Add(lblHintCongTy);

            lblCocToiThieu = new Label()
            {
                Text = "",
                Font = new Font("Segoe UI", 8.75F, FontStyle.Italic),
                ForeColor = UITheme.TextMuted,
                BackColor = SystemColors.Control,
                Location = new Point(350, 192),
                Size = new Size(310, 58)
            };
            grpDangKy.Controls.Add(lblCocToiThieu);

            lblTenDN = new Label()
            {
                Text = "Tên doanh nghiệp (*):",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = SystemColors.Control,
                Location = new Point(20, 172),
                AutoSize = true,
                Visible = false
            };
            txtTenDN = TaoTextBoxDN(new Point(20, 202), new Size(640, 28), "VD: Công ty CP Công nghệ VNTech");
            lblMST = new Label()
            {
                Text = "Mã số thuế (*):",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = SystemColors.Control,
                Location = new Point(20, 240),
                AutoSize = true,
                Visible = false
            };
            txtMST = TaoTextBoxDN(new Point(20, 270), new Size(310, 28), "VD: 0101234567");
            lblDiaChiDN = new Label()
            {
                Text = "Địa chỉ DN (*):",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = SystemColors.Control,
                Location = new Point(350, 240),
                AutoSize = true,
                Visible = false
            };
            txtDiaChiDN = TaoTextBoxDN(new Point(350, 270), new Size(310, 28), "Số nhà, đường, quận, TP...");
            grpKhachHang.Controls.Add(lblTenDN);
            grpKhachHang.Controls.Add(txtTenDN);
            grpKhachHang.Controls.Add(lblMST);
            grpKhachHang.Controls.Add(txtMST);
            grpKhachHang.Controls.Add(lblDiaChiDN);
            grpKhachHang.Controls.Add(txtDiaChiDN);

            lblSoKhachDat = new Label()
            {
                Text = "Số khách thực tế (*):",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = SystemColors.Control,
                Location = new Point(20, 308),
                AutoSize = true,
                Visible = false
            };
            txtSoKhachDat = TaoTextBoxDN(new Point(20, 338), new Size(110, 28), "1");
            txtSoKhachDat.Text = "1";
            txtSoKhachDat.MaxLength = 2;
            txtSoKhachDat.TextAlign = HorizontalAlignment.Center;
            txtSoKhachDat.KeyPress += (s, ev) =>
            {
                if (!char.IsControl(ev.KeyChar) && !char.IsDigit(ev.KeyChar)) ev.Handled = true;
            };
            lblKhachDiCung = new Label()
            {
                Text = "Khách đi cùng (CCCD - Họ tên):",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = SystemColors.Control,
                Location = new Point(146, 308),
                AutoSize = true,
                Visible = false
            };
            txtKhachDiCung = TaoTextBoxDN(new Point(146, 338), new Size(514, 28),
                "VD: Nguyễn Văn B - 012345678...");
            txtKhachDiCung.MaxLength = 500;

            grpKhachHang.Controls.Add(lblSoKhachDat);
            grpKhachHang.Controls.Add(txtSoKhachDat);
            grpKhachHang.Controls.Add(lblKhachDiCung);
            grpKhachHang.Controls.Add(txtKhachDiCung);

            cbLoaiKhach.SelectedIndexChanged += (s, e) => CapNhatKhuCongTy();
            toggleWalkIn.CheckedChanged += (s, e) => CapNhatKhuCongTy();

            LoadKhachHangData();
            LoadLoaiPhongComboBox();
            LoadDanhSachDatTrongNgay();

            if (editMaDatPhong == null)
            {
                dtpNgayNhan.Value = DateTime.Now;
                dtpNgayTra.Value = DateTime.Now.AddDays(1);
            }
            else
            {
                if (toggleWalkIn != null) toggleWalkIn.Visible = false;
                LoadBookingInfoToEdit(editMaDatPhong.Value);
            }

            CapNhatGoiYCoc();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private TextBox TaoTextBoxDN(Point viTri, Size kichThuoc, string placeholder)
        {
            return new TextBox()
            {
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = viTri,
                PlaceholderText = placeholder,
                Size = kichThuoc,
                Visible = false
            };
        }

        private void CapNhatKhuCongTy()
        {
            bool laCongTy = cbLoaiKhach.SelectedItem?.ToString() == "Khách công ty";
            bool isWalkIn = toggleWalkIn.Checked && editMaDatPhong == null;

            lblHintCongTy.Visible = laCongTy && !isWalkIn;
            bool hienDN = laCongTy && isWalkIn;
            lblTenDN.Visible = txtTenDN.Visible = hienDN;
            lblMST.Visible = txtMST.Visible = hienDN;
            lblDiaChiDN.Visible = txtDiaChiDN.Visible = hienDN;

            lblSoKhachDat.Visible = txtSoKhachDat.Visible = isWalkIn;
            lblKhachDiCung.Visible = txtKhachDiCung.Visible = isWalkIn;

            CapNhatGoiYCoc();
        }

        private void CapNhatGoiYCoc()
        {
            if (lblCocToiThieu == null) return;

            string loaiKhach = cbLoaiKhach.SelectedItem?.ToString() ?? "Khách lẻ";
            int soDem = (int)(dtpNgayTra.Value.Date - dtpNgayNhan.Value.Date).TotalDays;
            if (soDem < 1 || giaHienTai <= 0)
            {
                lblCocToiThieu.Text = $"Cọc tối thiểu {ChinhSachCoc.TiLeToiThieu:P0} tiền phòng (để 0 nếu khách chưa cọc).";
                return;
            }

            decimal tongTienPhong = TinhTongTienPhongDuKien(soDem);
            decimal cocToiThieu = ChinhSachCoc.TinhCocToiThieu(tongTienPhong);
            string ghiChuCongTy = ChinhSachCoc.LaCongTy(loaiKhach)
                ? "\nKhách công ty: phần còn lại ghi nợ khi trả phòng."
                : "";
            lblCocToiThieu.Text = $"Cọc tối thiểu {ChinhSachCoc.TiLeToiThieu:P0} = {cocToiThieu:N0} đ (tổng {tongTienPhong:N0} đ / {soDem} đêm). " +
                                  "Để 0 = chưa cọc, đơn ở trạng thái Chờ xác nhận." + ghiChuCongTy;
        }

        private decimal TinhTongTienPhongDuKien(int soDem)
        {
            decimal tong = soDem * giaHienTai;
            if (editMaDatPhong != null && editMaCTDP != null)
            {
                DataTable dtPhongKhac = DatabaseHelper.ExecuteQuery(
                    @"SELECT ISNULL(SUM(DonGiaDat * CASE WHEN DATEDIFF(DAY, CAST(NgayNhanDuKien AS DATE), CAST(NgayTraDuKien AS DATE)) > 0
                                                        THEN DATEDIFF(DAY, CAST(NgayNhanDuKien AS DATE), CAST(NgayTraDuKien AS DATE))
                                                        ELSE 1 END), 0)
                      FROM CHITIETDATPHONG
                      WHERE MaDatPhong = @MaDatPhong AND MaCTDP <> @MaCTDP",
                    new SqlParameter[] {
                        new SqlParameter("@MaDatPhong", editMaDatPhong.Value),
                        new SqlParameter("@MaCTDP", editMaCTDP.Value)
                    });
                tong += Convert.ToDecimal(dtPhongKhac.Rows[0][0]);
            }
            return tong;
        }

        private void FrmThemDatPhong_Load_Helper() { }

        private void LoadKhachHangData()
        {
            try
            {
                string query = @"SELECT MaKH, HoTen, CCCD, SDT, ISNULL(LoaiKhach, N'Khách lẻ') AS LoaiKhach,
                                        ISNULL(TenDoanhNghiep, N'') AS TenDoanhNghiep,
                                        ISNULL(MaSoThue, N'') AS MaSoThue,
                                        ISNULL(DiaChiDoanhNghiep, N'') AS DiaChiDoanhNghiep,
                                        HoTen + N' · ' + CCCD AS HienThi
                                 FROM KHACHANG ORDER BY HoTen, CCCD";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                cbHoTen.DisplayMember = "HienThi";
                cbHoTen.ValueMember = "MaKH";
                cbHoTen.DataSource = dt;
                cbHoTen.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBookingInfoToEdit(int maDatPhong)
        {
            try
            {
                _dangTaiDuLieu = true;
                string query = @"SELECT DP.MaKH, DP.TienCoc, DP.TrangThai,
                                        CTDP.MaCTDP, CTDP.MaLoaiPhong, CTDP.MaPhong, CTDP.NgayNhanDuKien, CTDP.NgayTraDuKien, CTDP.DonGiaDat,
                                        KH.HoTen, KH.CCCD, KH.SDT, ISNULL(KH.LoaiKhach, N'Khách lẻ') AS LoaiKhach
                                 FROM DATPHONG DP 
                                 JOIN CHITIETDATPHONG CTDP ON DP.MaDatPhong = CTDP.MaDatPhong 
                                 LEFT JOIN KHACHANG KH ON DP.MaKH = KH.MaKH
                                 WHERE DP.MaDatPhong = @MaDatPhong";
                DataTable dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) });

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    editMaCTDP = Convert.ToInt32(r["MaCTDP"]);
                    int maKH = Convert.ToInt32(r["MaKH"]);

                    bool foundKH = false;
                    for (int i = 0; i < cbHoTen.Items.Count; i++)
                    {
                        if (cbHoTen.Items[i] is DataRowView drv && Convert.ToInt32(drv["MaKH"]) == maKH)
                        {
                            cbHoTen.SelectedIndex = i;
                            foundKH = true;
                            break;
                        }
                    }
                    if (!foundKH)
                    {
                        DatTenKhachThuCong(r["HoTen"]?.ToString() ?? "");
                    }
                    txtCCCD.Text = r["CCCD"]?.ToString() ?? "";
                    txtSDT.Text = r["SDT"]?.ToString() ?? "";

                    string lk = r["LoaiKhach"]?.ToString() ?? "Khách lẻ";
                    cbLoaiKhach.SelectedItem = (lk == "Khách công ty") ? "Khách công ty" : "Khách lẻ";

                    txtTienCoc.Text = Convert.ToDecimal(r["TienCoc"]).ToString("N0");
                    dtpNgayNhan.Value = Convert.ToDateTime(r["NgayNhanDuKien"]);
                    dtpNgayTra.Value = Convert.ToDateTime(r["NgayTraDuKien"]);

                    int maLoaiPhong = Convert.ToInt32(r["MaLoaiPhong"]);
                    int? maPhong = (r["MaPhong"] != DBNull.Value) ? Convert.ToInt32(r["MaPhong"]) : (int?)null;

                    for (int i = 0; i < cbLoaiPhong.Items.Count; i++)
                    {
                        if (cbLoaiPhong.Items[i] is DataRowView drv && Convert.ToInt32(drv["MaLoaiPhong"]) == maLoaiPhong)
                        {
                            cbLoaiPhong.SelectedIndex = i;
                            break;
                        }
                    }

                    if (r["DonGiaDat"] != DBNull.Value)
                    {
                        giaHienTai = Convert.ToDecimal(r["DonGiaDat"]);
                    }

                    LoadDanhSachPhongTheoLoai(maLoaiPhong, maPhong);

                    if (maPhong.HasValue)
                    {
                        bool foundPhong = false;
                        for (int i = 0; i < cbPhong.Items.Count; i++)
                        {
                            if (cbPhong.Items[i] is DataRowView drv && drv["MaPhong"] != DBNull.Value && Convert.ToInt32(drv["MaPhong"]) == maPhong.Value)
                            {
                                cbPhong.SelectedIndex = i;
                                foundPhong = true;
                                break;
                            }
                        }
                        if (!foundPhong) cbPhong.SelectedIndex = 0;
                    }
                    else
                    {
                        cbPhong.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin đặt phòng cần sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dangTaiDuLieu = false;
            }
        }

        private void CbHoTen_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbHoTen.SelectedItem is DataRowView row)
            {
                txtCCCD.Text = row["CCCD"]?.ToString() ?? "";
                txtSDT.Text = row["SDT"]?.ToString() ?? "";
                string loaiKhach = row.Row.Table.Columns.Contains("LoaiKhach") ? row["LoaiKhach"]?.ToString() ?? "Khách lẻ" : "Khách lẻ";
                cbLoaiKhach.SelectedItem = (loaiKhach == "Khách công ty") ? "Khách công ty" : "Khách lẻ";
                if (row.Row.Table.Columns.Contains("TenDoanhNghiep")) txtTenDN.Text = row["TenDoanhNghiep"]?.ToString() ?? "";
                if (row.Row.Table.Columns.Contains("MaSoThue")) txtMST.Text = row["MaSoThue"]?.ToString() ?? "";
                if (row.Row.Table.Columns.Contains("DiaChiDoanhNghiep")) txtDiaChiDN.Text = row["DiaChiDoanhNghiep"]?.ToString() ?? "";
            }
            else if (string.IsNullOrWhiteSpace(cbHoTen.Text))
            {
                txtCCCD.Clear();
                txtSDT.Clear();
                cbLoaiKhach.SelectedIndex = 0;
                txtTenDN.Clear();
                txtMST.Clear();
                txtDiaChiDN.Clear();
            }
        }

        private void TxtCCCD_Leave(object sender, EventArgs e)
        {
            string cccd = txtCCCD.Text.Trim();
            if (string.IsNullOrEmpty(cccd) || _dangTaiDuLieu) return;
            TraCuuNhanhKhachHang(cccd, null);
        }

        private void TxtSDT_Leave(object sender, EventArgs e)
        {
            string sdt = txtSDT.Text.Trim();
            if (string.IsNullOrEmpty(sdt) || _dangTaiDuLieu) return;
            TraCuuNhanhKhachHang(null, sdt);
        }

        private void TraCuuNhanhKhachHang(string? cccd, string? sdt)
        {
            try
            {
                string sql = @"SELECT TOP 1 MaKH, HoTen, CCCD, SDT, ISNULL(LoaiKhach, N'Khách lẻ') AS LoaiKhach,
                                      ISNULL(TenDoanhNghiep, N'') AS TenDoanhNghiep,
                                      ISNULL(MaSoThue, N'') AS MaSoThue,
                                      ISNULL(DiaChiDoanhNghiep, N'') AS DiaChiDoanhNghiep
                               FROM KHACHANG WHERE ";
                SqlParameter param;
                string kieuTruong;
                if (!string.IsNullOrEmpty(cccd))
                {
                    sql += "CCCD = @Val";
                    param = new SqlParameter("@Val", cccd);
                    kieuTruong = "CCCD";
                }
                else if (!string.IsNullOrEmpty(sdt))
                {
                    sql += "SDT = @Val";
                    param = new SqlParameter("@Val", sdt);
                    kieuTruong = "Số điện thoại";
                }
                else return;

                DataTable dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter[] { param });
                if (dt.Rows.Count == 0) return;

                DataRow r = dt.Rows[0];
                string tenCu = r["HoTen"]?.ToString()?.Trim() ?? "";
                string tenDangGo = LayHoTenKhachHang();

                if (string.IsNullOrWhiteSpace(tenDangGo) ||
                    string.Equals(tenDangGo, tenCu, StringComparison.OrdinalIgnoreCase))
                {
                    ChonKhachHangCu(Convert.ToInt32(r["MaKH"]), tenCu, r);
                    return;
                }

                DialogResult chon = MessageBox.Show(
                    $"{kieuTruong} '{param.Value}' ĐÃ TỒN TẠI trong hệ thống, đang thuộc khách hàng '{tenCu}'\n" +
                    $"(CCCD: {r["CCCD"]} · SĐT: {r["SDT"]}).\n\n" +
                    "Chọn Yes để dùng hồ sơ khách cũ này (tự điền toàn bộ thông tin),\n" +
                    $"chọn No để giữ nguyên thông tin đang nhập — lưu ý phải sửa {kieuTruong} khác đi trước khi lưu.",
                    $"{kieuTruong} đã tồn tại", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (chon == DialogResult.Yes)
                    ChonKhachHangCu(Convert.ToInt32(r["MaKH"]), tenCu, r);
            }
            catch { }
        }

        private void ChonKhachHangCu(int maKH, string tenCu, DataRow r)
        {
            bool found = false;
            for (int i = 0; i < cbHoTen.Items.Count; i++)
            {
                if (cbHoTen.Items[i] is DataRowView drv && Convert.ToInt32(drv["MaKH"]) == maKH)
                {
                    cbHoTen.SelectedIndex = i;
                    found = true;
                    break;
                }
            }
            if (!found) DatTenKhachThuCong(tenCu);

            if (string.IsNullOrEmpty(txtCCCD.Text)) txtCCCD.Text = r["CCCD"]?.ToString() ?? "";
            if (string.IsNullOrEmpty(txtSDT.Text)) txtSDT.Text = r["SDT"]?.ToString() ?? "";
            string lk = r["LoaiKhach"]?.ToString() ?? "Khách lẻ";
            cbLoaiKhach.SelectedItem = (lk == "Khách công ty") ? "Khách công ty" : "Khách lẻ";
            if (string.IsNullOrEmpty(txtTenDN.Text)) txtTenDN.Text = r["TenDoanhNghiep"]?.ToString() ?? "";
            if (string.IsNullOrEmpty(txtMST.Text)) txtMST.Text = r["MaSoThue"]?.ToString() ?? "";
            if (string.IsNullOrEmpty(txtDiaChiDN.Text)) txtDiaChiDN.Text = r["DiaChiDoanhNghiep"]?.ToString() ?? "";
        }

        private string LayHoTenKhachHang()
        {
            string textHienThi = cbHoTen.Text.Trim();
            string ten = textHienThi;
            int cut = ten.IndexOf(" · ", StringComparison.Ordinal);
            if (cut > 0) ten = ten.Substring(0, cut).Trim();

            if (cbHoTen.SelectedItem is DataRowView row &&
                string.Equals((row["HienThi"]?.ToString() ?? "").Trim(), textHienThi, StringComparison.OrdinalIgnoreCase))
            {
                string tenThat = row["HoTen"]?.ToString()?.Trim();
                if (!string.IsNullOrEmpty(tenThat)) return tenThat;
            }
            return ten;
        }

        private bool _dangChonKhach;

        private static string HienThiCua(DataRowView r) => (r["HienThi"]?.ToString() ?? "").Trim();

        private int TimDongKhachTheoHienThi(string hienThi)
        {
            for (int i = 0; i < cbHoTen.Items.Count; i++)
            {
                if (cbHoTen.Items[i] is DataRowView r &&
                    string.Equals(HienThiCua(r), hienThi, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }

        private void ChonDongKhach(int chiSo)
        {
            if (chiSo < 0) return;
            _dangChonKhach = true;
            try { cbHoTen.SelectedIndex = chiSo; }
            finally { _dangChonKhach = false; }
        }

        private void CbHoTen_Leave(object sender, EventArgs e)
        {
            if (_dangChonKhach) return;
            if (cbHoTen.SelectedItem is DataRowView cur &&
                string.Equals(HienThiCua(cur), cbHoTen.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                return;

            int dong = TimDongKhachTheoHienThi(cbHoTen.Text.Trim());
            ChonDongKhach(dong);
        }

        private void DatTenKhachThuCong(string ten)
        {
            AutoCompleteMode modeCu = cbHoTen.AutoCompleteMode;
            cbHoTen.AutoCompleteMode = AutoCompleteMode.None;
            try
            {
                cbHoTen.SelectedIndex = -1;
                cbHoTen.Text = ten;
            }
            finally
            {
                cbHoTen.AutoCompleteMode = modeCu;
            }
        }

        private string _textTruocEnter = "";

        private void CbHoTen_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                _textTruocEnter = cbHoTen.Text.Trim();
        }

        private void CbHoTen_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            string text = _textTruocEnter;
            if (text.Length == 0) return;

            int dong = TimDongKhachTheoHienThi(text);
            if (dong >= 0)
            {
                ChonDongKhach(dong);
                return;
            }

            if (cbHoTen.Text.Trim().Length == 0)
                DatTenKhachThuCong(text);
        }

        private void ToggleWalkIn_CheckedChanged(object sender, EventArgs e)
        {
            if (toggleWalkIn.Checked)
            {
                dtpNgayNhan.Value = DateTime.Now;
                dtpNgayNhan.Enabled = false;
                lblNgayNhan.Text = "Thời gian nhận (Hiện tại):";
                lblPhong.Text = "Chỉ định số phòng (* Bắt buộc):";
                btnLuu.Text = "Nhận Phòng Ngay";
                btnLuu.BackColor = Color.FromArgb(22, 163, 74);
                grpDangKy.Text = "Thông tin đăng ký (Walk-in)";
            }
            else
            {
                dtpNgayNhan.Enabled = true;
                lblNgayNhan.Text = "Ngày nhận phòng (*):";
                lblPhong.Text = "Chọn phòng (Tùy chọn):";
                btnLuu.Text = editMaDatPhong == null ? "Đặt phòng" : "Lưu Cập Nhật";
                btnLuu.BackColor = UITheme.Primary;
                grpDangKy.Text = "Thông tin đăng ký";
            }

            NapLaiDanhSachPhong();

            CapNhatKhuCongTy();
        }

        private void BtnTimKhach_Click(object? sender, EventArgs e)
        {
            string tuKhoa = txtTimKhach.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập CCCD hoặc số điện thoại để tìm!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTimKhach.Focus();
                return;
            }
            TraCuuNhanhKhachHang(tuKhoa, tuKhoa);
        }

        private void BtnLamMoiKhach_Click(object? sender, EventArgs e)
        {
            txtTimKhach.Text = "";
            cbHoTen.SelectedIndex = -1;
            cbHoTen.Text = "";
            txtCCCD.Text = "";
            txtSDT.Text = "";
            cbLoaiKhach.SelectedIndex = 0;
            CapNhatKhuCongTy();
            cbHoTen.Focus();
        }

        private void LoadDanhSachDatTrongNgay()
        {
            try
            {
                string query = @"SELECT MaLoaiPhong AS [Mã],
                                        TenLoaiPhong AS [Loại phòng],
                                        SoNguoiToiDa AS [Tối đa],
                                        GiaTheoNgay AS [Giá/ngày]
                                 FROM LOAIPHONG
                                 ORDER BY GiaTheoNgay ASC";
                dgvDanhSachDat.DataSource = DatabaseHelper.ExecuteQuery(query);
                if (dgvDanhSachDat.Columns["Mã"] != null) dgvDanhSachDat.Columns["Mã"].FillWeight = 16;
                if (dgvDanhSachDat.Columns["Loại phòng"] != null) dgvDanhSachDat.Columns["Loại phòng"].FillWeight = 36;
                if (dgvDanhSachDat.Columns["Tối đa"] != null)
                {
                    dgvDanhSachDat.Columns["Tối đa"].FillWeight = 20;
                    dgvDanhSachDat.Columns["Tối đa"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvDanhSachDat.Columns["Giá/ngày"] != null)
                {
                    dgvDanhSachDat.Columns["Giá/ngày"].FillWeight = 28;
                    dgvDanhSachDat.Columns["Giá/ngày"].DefaultCellStyle.Format = "N0";
                    dgvDanhSachDat.Columns["Giá/ngày"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            catch { }
        }

        private void DgvDanhSachLoaiPhong_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            object val = dgvDanhSachDat.Rows[e.RowIndex].Cells["Mã"]?.Value;
            if (val != null && int.TryParse(val.ToString(), out int maLoai))
            {
                cbLoaiPhong.SelectedValue = maLoai;
            }
        }

        private void LoadLoaiPhongComboBox()
        {
            try
            {
                string query = "SELECT MaLoaiPhong, TenLoaiPhong, SoNguoiToiDa, GiaTheoNgay, TenLoaiPhong + '  —  ' + FORMAT(GiaTheoNgay, 'N0') + ' đ/ngày' AS HienThi FROM LOAIPHONG";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                cbLoaiPhong.DisplayMember = "HienThi";
                cbLoaiPhong.ValueMember = "MaLoaiPhong";
                cbLoaiPhong.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục loại phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CbLoaiPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbLoaiPhong.SelectedItem is DataRowView row)
            {
                giaHienTai = Convert.ToDecimal(row["GiaTheoNgay"]);
                if (txtInfoMaLoai != null) txtInfoMaLoai.Text = row["MaLoaiPhong"]?.ToString() ?? "";
                if (txtInfoTenLoai != null) txtInfoTenLoai.Text = row["TenLoaiPhong"]?.ToString() ?? "";
                if (txtInfoSucChua != null) txtInfoSucChua.Text = (row["SoNguoiToiDa"]?.ToString() ?? "") + " người";
                if (txtInfoGia != null) txtInfoGia.Text = $"{giaHienTai:N0} VNĐ";

                if (!_dangTaiDuLieu)
                {
                    int maLoaiPhong = Convert.ToInt32(row["MaLoaiPhong"]);
                    AnCanhBaoTrungLich();
                    LoadDanhSachPhongTheoLoai(maLoaiPhong);
                }

                CapNhatGoiYCoc();
            }
        }

        private void LoadDanhSachPhongTheoLoai(int maLoaiPhong, int? currentMaPhong = null)
        {
            try
            {
                bool isWalkIn = toggleWalkIn.Checked && editMaDatPhong == null;

                string dieuKienTrangThai = isWalkIn ? " AND P.TrangThai = N'Trống'" : "";
                DateTime tuNgay = isWalkIn ? DateTime.Now : dtpNgayNhan.Value;
                DateTime denNgay = dtpNgayTra.Value;
                int? loaiTru = editMaCTDP;

                string query = $@"SELECT P.MaPhong, P.SoPhong
                                  FROM PHONG P
                                  WHERE P.MaLoaiPhong = @MaLoaiPhong
                                    {dieuKienTrangThai}
                                    AND (P.MaPhong NOT IN (
                                            SELECT CT.MaPhong
                                            FROM CHITIETDATPHONG CT
                                            JOIN DATPHONG DP ON DP.MaDatPhong = CT.MaDatPhong
                                            WHERE CT.MaPhong IS NOT NULL
                                              AND DP.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')
                                              AND CT.NgayNhanDuKien < @DenNgay
                                              AND CT.NgayTraDuKien > @TuNgay
                                              AND (@LoaiTru IS NULL OR CT.MaCTDP <> @LoaiTru)
                                            UNION
                                            SELECT PLT.MaPhong
                                            FROM PHIEULUUTRU PLT
                                            WHERE PLT.TrangThai = N'Đang lưu trú'
                                              AND PLT.NgayCheckIn < @DenNgay
                                              AND ISNULL((SELECT CT2.NgayTraDuKien FROM CHITIETDATPHONG CT2 WHERE CT2.MaCTDP = PLT.MaCTDP),
                                                         DATEADD(DAY, 1, PLT.NgayCheckIn)) > @TuNgay
                                              AND (@LoaiTru IS NULL OR PLT.MaCTDP <> @LoaiTru)
                                         )
                                         OR P.MaPhong = @CurrentMaPhong)
                                  ORDER BY P.SoPhong";
                SqlParameter[] pars = {
                    new SqlParameter("@MaLoaiPhong", maLoaiPhong),
                    new SqlParameter("@TuNgay", tuNgay),
                    new SqlParameter("@DenNgay", denNgay),
                    new SqlParameter("@LoaiTru", (object?)loaiTru ?? DBNull.Value),
                    new SqlParameter("@CurrentMaPhong", (object?)currentMaPhong ?? DBNull.Value)
                };
                DataTable dt = DatabaseHelper.ExecuteQuery(query, pars);

                if (!isWalkIn)
                {
                    DataRow dr = dt.NewRow();
                    dr["MaPhong"] = DBNull.Value;
                    dr["SoPhong"] = "-- Chọn phòng sau (Tùy chọn) --";
                    dt.Rows.InsertAt(dr, 0);
                }

                int? phongDangChon = null;
                if (cbPhong.SelectedValue != null && cbPhong.SelectedValue != DBNull.Value
                    && int.TryParse(cbPhong.SelectedValue.ToString(), out int curSel))
                {
                    phongDangChon = curSel;
                }

                cbPhong.DisplayMember = "SoPhong";
                cbPhong.ValueMember = "MaPhong";
                cbPhong.DataSource = dt;

                if (phongDangChon.HasValue)
                {
                    for (int i = 0; i < cbPhong.Items.Count; i++)
                    {
                        if (cbPhong.Items[i] is DataRowView drv && drv["MaPhong"] != DBNull.Value
                            && Convert.ToInt32(drv["MaPhong"]) == phongDangChon.Value)
                        {
                            cbPhong.SelectedIndex = i;
                            return;
                        }
                    }
                }

                cbPhong.SelectedIndex = (dt.Rows.Count > 0) ? 0 : -1;
            }
            catch { }
        }

        private void NapLaiDanhSachPhong(bool baoTrungLich = true)
        {
            if (_dangTaiDuLieu) return;
            if (cbLoaiPhong.SelectedValue == null) return;
            if (!int.TryParse(cbLoaiPhong.SelectedValue.ToString(), out int maLoaiPhong)) return;

            int? phongDangChon = null;
            if (cbPhong.SelectedValue != null && cbPhong.SelectedValue != DBNull.Value
                && int.TryParse(cbPhong.SelectedValue.ToString(), out int curSel))
            {
                phongDangChon = curSel;
            }
            string tenPhongDangChon = cbPhong.Text;

            LoadDanhSachPhongTheoLoai(maLoaiPhong);
            AnCanhBaoTrungLich();

            if (!baoTrungLich || !phongDangChon.HasValue) return;

            bool conTrongDanhSach = cbPhong.SelectedValue != null && cbPhong.SelectedValue != DBNull.Value
                && int.TryParse(cbPhong.SelectedValue.ToString(), out int selMoi) && selMoi == phongDangChon.Value;
            if (conTrongDanhSach || !PhongBiTrungLich(phongDangChon.Value)) return;

            if (toggleWalkIn.Checked && editMaDatPhong == null) cbPhong.SelectedIndex = -1;
            HienCanhBaoTrungLich(tenPhongDangChon);
        }

        private bool PhongBiTrungLich(int maPhong)
        {
            try
            {
                DateTime tuNgay = (toggleWalkIn.Checked && editMaDatPhong == null) ? DateTime.Now : dtpNgayNhan.Value;
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    return DatabaseHelper.DemTrungLichPhong(conn, null, maPhong, tuNgay, dtpNgayTra.Value, editMaCTDP) > 0;
                }
            }
            catch { return false; }
        }

        private void HienCanhBaoTrungLich(string tenPhong)
        {
            _phongDangChonTrungLich = true;
            lblPhong.Text = $"⚠ Phòng {tenPhong} trùng lịch — chọn phòng khác:";
            lblPhong.ForeColor = UITheme.Danger;
        }

        private void AnCanhBaoTrungLich()
        {
            if (!_phongDangChonTrungLich) return;
            _phongDangChonTrungLich = false;
            bool isWalkIn = toggleWalkIn.Checked && editMaDatPhong == null;
            lblPhong.Text = isWalkIn ? "Chỉ định số phòng (* Bắt buộc):" : "Chọn phòng (Tùy chọn):";
            lblPhong.ForeColor = Color.FromArgb(15, 23, 42);
        }

        private void CbPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_phongDangChonTrungLich) return;
            if (cbPhong.SelectedValue != null && cbPhong.SelectedValue != DBNull.Value)
                AnCanhBaoTrungLich();
        }

        private void DtpNgay_ValueChanged(object sender, EventArgs e)
        {
            NapLaiDanhSachPhong();
            CapNhatGoiYCoc();
        }

        private void BtnThemPhongVaoDon_Click(object sender, EventArgs e)
        {
            if (editMaDatPhong == null) return;

            if (cbLoaiPhong.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại phòng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbLoaiPhong.Focus();
                return;
            }

            if (cbPhong.SelectedValue == null || cbPhong.SelectedValue == DBNull.Value
                || !int.TryParse(cbPhong.SelectedValue.ToString(), out int maPhongMoi) || maPhongMoi <= 0)
            {
                MessageBox.Show("Vui lòng chọn số phòng cụ thể để thêm vào đơn!", "Chưa chọn phòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbPhong.Focus();
                return;
            }

            DateTime ngayNhan = dtpNgayNhan.Value;
            DateTime ngayTra = dtpNgayTra.Value;
            if (ngayTra.Date <= ngayNhan.Date)
            {
                MessageBox.Show("Ngày trả phòng phải sau ngày nhận phòng ít nhất 1 đêm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dtpNgayTra.Focus();
                return;
            }

            try
            {
                int maDatPhong = editMaDatPhong.Value;
                int maLoaiPhong = Convert.ToInt32(cbLoaiPhong.SelectedValue);
                decimal donGia = giaHienTai;
                string soPhongMoi = "";

                DatabaseHelper.ExecuteInTransaction((conn, tran) =>
                {
                    using (SqlCommand cmdTT = DatabaseHelper.CreateCommand(conn, tran,
                        "SELECT TrangThai FROM DATPHONG WHERE MaDatPhong = @MaDatPhong",
                        new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) }))
                    {
                        string trangThai = cmdTT.ExecuteScalar()?.ToString() ?? "";
                        if (trangThai != "Chờ xác nhận" && trangThai != "Đã xác nhận")
                        {
                            throw new Exception($"Đơn #{maDatPhong} đang ở trạng thái '{trangThai}', chỉ được thêm phòng khi đơn còn 'Chờ xác nhận' hoặc 'Đã xác nhận'.");
                        }
                    }

                    using (SqlCommand cmdPhong = DatabaseHelper.CreateCommand(conn, tran,
                        "SELECT SoPhong FROM PHONG WHERE MaPhong = @MaPhong",
                        new SqlParameter[] { new SqlParameter("@MaPhong", maPhongMoi) }))
                    {
                        object? sp = cmdPhong.ExecuteScalar();
                        if (sp == null)
                            throw new Exception("Phòng đã chọn không tồn tại trong hệ thống.");
                        soPhongMoi = sp.ToString() ?? "";
                    }

                    using (SqlCommand cmdTrung = DatabaseHelper.CreateCommand(conn, tran,
                        "SELECT COUNT(*) FROM CHITIETDATPHONG WHERE MaDatPhong = @MaDatPhong AND MaPhong = @MaPhong",
                        new SqlParameter[] {
                            new SqlParameter("@MaDatPhong", maDatPhong),
                            new SqlParameter("@MaPhong", maPhongMoi)
                        }))
                    {
                        if (Convert.ToInt32(cmdTrung.ExecuteScalar()) > 0)
                            throw new Exception($"Phòng {soPhongMoi} đã có trong đơn #{maDatPhong}, không thêm trùng phòng!");
                    }

                    int soTrung = DatabaseHelper.DemTrungLichPhong(conn, tran, maPhongMoi, ngayNhan, ngayTra);
                    if (soTrung > 0)
                    {
                        throw new Exception($"Phòng {soPhongMoi} đụng lịch với {soTrung} đơn đặt trước/phiếu lưu trú khác trong khoảng {ngayNhan:dd/MM HH:mm} → {ngayTra:dd/MM HH:mm}. Vui lòng chọn phòng khác hoặc đổi thời gian!");
                    }

                    using (SqlCommand cmdCTDP = DatabaseHelper.CreateCommand(conn, tran,
                        @"INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
                          VALUES (@MaDatPhong, @MaLoaiPhong, @MaPhong, @NgayNhan, @NgayTra, @DonGia)",
                        new SqlParameter[] {
                            new SqlParameter("@MaDatPhong", maDatPhong),
                            new SqlParameter("@MaLoaiPhong", maLoaiPhong),
                            new SqlParameter("@MaPhong", maPhongMoi),
                            new SqlParameter("@NgayNhan", ngayNhan),
                            new SqlParameter("@NgayTra", ngayTra),
                            new SqlParameter("@DonGia", donGia)
                        }))
                    {
                        cmdCTDP.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdDat = DatabaseHelper.CreateCommand(conn, tran,
                        "UPDATE PHONG SET TrangThai = N'Đã đặt' WHERE MaPhong = @MaPhong AND TrangThai = N'Trống'",
                        new SqlParameter[] { new SqlParameter("@MaPhong", maPhongMoi) }))
                    {
                        cmdDat.ExecuteNonQuery();
                    }
                });

                AuditLog.Ghi("Thêm phòng vào đơn", $"Đơn #{maDatPhong} được thêm phòng {soPhongMoi} ({ngayNhan:dd/MM HH:mm} → {ngayTra:dd/MM HH:mm}).");
                MessageBox.Show($"Đã thêm phòng {soPhongMoi} vào đơn #{maDatPhong}!\n\nĐơn này giờ có nhiều phòng; mỗi phòng sẽ được nhận/trả riêng lẻ.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapLaiDanhSachPhong(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm phòng vào đơn: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            string hoTen = LayHoTenKhachHang();
            string cccd = txtCCCD.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string loaiKhach = string.IsNullOrWhiteSpace(cbLoaiKhach.Text) ? "Khách lẻ" : cbLoaiKhach.Text.Trim();
            bool isWalkIn = toggleWalkIn.Checked && editMaDatPhong == null;

            if (_phongDangChonTrungLich)
            {
                MessageBox.Show("Phòng đã chọn bị bỏ khỏi danh sách vì trùng lịch với đơn khác trong khoảng thời gian này.\nVui lòng chọn phòng khác hoặc đổi ngày nhận/trả.",
                    "Trùng lịch phòng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbPhong.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập hoặc chọn họ tên khách hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbHoTen.Focus();
                return;
            }

            if (!ModuleHelper.HoTenHopLe(hoTen))
            {
                MessageBox.Show("Họ tên chưa hợp lệ (2-100 ký tự, phải có chữ cái, không nhập toàn số)!",
                    "Định dạng không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbHoTen.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cccd))
            {
                MessageBox.Show("Vui lòng nhập số CCCD/Hộ chiếu của khách hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCCCD.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(sdt))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại liên lạc của khách hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }

            if (!ModuleHelper.CccdHopLe(cccd))
            {
                MessageBox.Show("CCCD/Hộ chiếu chưa hợp lệ!\nCCCD gồm đúng 12 chữ số (VD: 012345678901); hộ chiếu 8-9 ký tự chữ/số.",
                    "Định dạng không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCCCD.Focus();
                return;
            }

            if (!ModuleHelper.SdtHopLe(sdt))
            {
                MessageBox.Show("Số điện thoại phải gồm đúng 10 chữ số (VD: 0901234567)!",
                    "Định dạng không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }

            bool laCongTyKH = loaiKhach == "Khách công ty";
            string tenDN = txtTenDN.Text.Trim();
            string mst = txtMST.Text.Trim();
            string diaChiDN = txtDiaChiDN.Text.Trim();
            int soKhachThucTe = 1;
            string khachDiCung = "";
            if (laCongTyKH && isWalkIn && (string.IsNullOrWhiteSpace(tenDN) || string.IsNullOrWhiteSpace(mst) || string.IsNullOrWhiteSpace(diaChiDN)))
            {
                MessageBox.Show("Khách công ty nhận phòng ngay bắt buộc phải nhập đủ Tên doanh nghiệp, Mã số thuế và Địa chỉ trước khi nhận phòng!",
                    "Thiếu thông tin công ty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDN.Focus();
                return;
            }

            if (laCongTyKH && isWalkIn && !ModuleHelper.MaSoThueHopLe(mst))
            {
                MessageBox.Show("Mã số thuế không hợp lệ!\nMST gồm 10 chữ số (VD: 0101234567); nếu là chi nhánh thì thêm dạng 0101234567-001.",
                    "Định dạng không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMST.Focus();
                return;
            }

            if (laCongTyKH && isWalkIn && !ModuleHelper.DiaChiHopLe(diaChiDN))
            {
                MessageBox.Show("Địa chỉ doanh nghiệp chưa hợp lệ!\nGhi rõ số nhà/đường, phường/xã, quận/huyện, tỉnh/thành (ít nhất 8 ký tự, có số nhà hoặc dấu phẩy).",
                    "Định dạng không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaChiDN.Focus();
                return;
            }

            if (isWalkIn)
            {
                if (!int.TryParse(txtSoKhachDat.Text.Trim(), out soKhachThucTe) || soKhachThucTe < 1)
                {
                    MessageBox.Show("Số lượng khách thực tế phải là số nguyên dương (ít nhất 1 người)!",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoKhachDat.Focus();
                    return;
                }

                if (cbLoaiPhong.SelectedValue != null && int.TryParse(cbLoaiPhong.SelectedValue.ToString(), out int maLoaiDat))
                {
                    DataTable dtSucChua = DatabaseHelper.ExecuteQuery(
                        "SELECT SoNguoiToiDa FROM LOAIPHONG WHERE MaLoaiPhong = @MaLoaiPhong",
                        new SqlParameter[] { new SqlParameter("@MaLoaiPhong", maLoaiDat) });
                    if (dtSucChua.Rows.Count > 0)
                    {
                        int sucChua = Convert.ToInt32(dtSucChua.Rows[0][0]);
                        if (soKhachThucTe > sucChua)
                        {
                            MessageBox.Show($"Loại phòng này chỉ chứa tối đa {sucChua} khách. Vui lòng giảm số khách hoặc chọn loại phòng lớn hơn!",
                                "Vượt sức chứa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtSoKhachDat.Focus();
                            return;
                        }
                    }
                }

                khachDiCung = txtKhachDiCung.Text.Trim();
            }

            DataTable dtTheoCccd = DatabaseHelper.ExecuteQuery(
                "SELECT TOP 1 HoTen FROM KHACHANG WHERE CCCD = @CCCD",
                new SqlParameter[] { new SqlParameter("@CCCD", cccd) });
            if (dtTheoCccd.Rows.Count > 0
                && !string.Equals(dtTheoCccd.Rows[0]["HoTen"]?.ToString()?.Trim(), hoTen, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"CCCD '{cccd}' đã thuộc hồ sơ khách hàng '{dtTheoCccd.Rows[0]["HoTen"]}'.\n\n" +
                                "• Nếu là khách cũ: hãy chọn tên khách trong danh sách 'Họ tên khách hàng'.\n" +
                                "• Nếu là khách mới: hãy nhập CCCD chưa từng đăng ký.",
                                "Trùng hồ sơ khách hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCCCD.Focus();
                return;
            }

            DataTable dtTheoSDT = DatabaseHelper.ExecuteQuery(
                "SELECT TOP 1 HoTen FROM KHACHANG WHERE SDT = @SDT",
                new SqlParameter[] { new SqlParameter("@SDT", sdt) });
            if (dtTheoSDT.Rows.Count > 0
                && !string.Equals(dtTheoSDT.Rows[0]["HoTen"]?.ToString()?.Trim(), hoTen, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"Số điện thoại '{sdt}' đã thuộc hồ sơ khách hàng '{dtTheoSDT.Rows[0]["HoTen"]}'.\n\n" +
                                "• Nếu là khách cũ: hãy chọn tên khách trong danh sách 'Họ tên khách hàng'.\n" +
                                "• Nếu là khách mới: hãy nhập số điện thoại chưa từng đăng ký.",
                                "Trùng hồ sơ khách hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }

            if (cbLoaiPhong.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại phòng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbLoaiPhong.Focus();
                return;
            }

            if (isWalkIn)
            {
                if (cbPhong.SelectedValue == null || cbPhong.SelectedValue == DBNull.Value || !int.TryParse(cbPhong.SelectedValue.ToString(), out int pId) || pId <= 0)
                {
                    MessageBox.Show("Khách nhận phòng ngay (Walk-in) bắt buộc phải chọn số phòng cụ thể!", "Chưa chọn phòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbPhong.Focus();
                    return;
                }
            }

            string rawCoc = txtTienCoc.Text.Replace(".", "").Replace(",", "").Trim();
            if (!decimal.TryParse(rawCoc, out decimal tienCoc) || tienCoc < 0)
            {
                MessageBox.Show("Tiền cọc phải là số hợp lệ và lớn hơn hoặc bằng 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (tienCoc > 500_000_000m)
            {
                MessageBox.Show("Tiền cọc không được vượt quá 500.000.000 đ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTienCoc.Focus();
                return;
            }

            if (!isWalkIn && editMaDatPhong == null)
            {
                if (dtpNgayNhan.Value < DateTime.Now.AddMinutes(-15))
                {
                    MessageBox.Show("Thời gian nhận phòng không thể ở trong quá khứ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpNgayNhan.Focus();
                    return;
                }
            }

            if (dtpNgayTra.Value.Date <= dtpNgayNhan.Value.Date)
            {
                MessageBox.Show("Ngày trả phòng phải sau ngày nhận phòng ít nhất 1 đêm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dtpNgayTra.Focus();
                return;
            }

            int soDemDuKien = (int)(dtpNgayTra.Value.Date - dtpNgayNhan.Value.Date).TotalDays;
            decimal tongTienPhongDuKien = TinhTongTienPhongDuKien(soDemDuKien);
            if (tongTienPhongDuKien > 0 && tienCoc > tongTienPhongDuKien)
            {
                MessageBox.Show($"Tiền cọc không được vượt quá tổng tiền phòng dự kiến ({tongTienPhongDuKien:N0} đ cho {soDemDuKien} đêm)!",
                    "Tiền cọc không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTienCoc.Focus();
                return;
            }

            if (ChinhSachCoc.CocChuaDatMucToiThieu(tienCoc, tongTienPhongDuKien))
            {
                decimal cocToiThieu = ChinhSachCoc.TinhCocToiThieu(tongTienPhongDuKien);
                MessageBox.Show($"Khách phải đặt cọc tối thiểu {ChinhSachCoc.TiLeToiThieu:P0} tiền phòng: {cocToiThieu:N0} đ " +
                                $"(tổng tiền phòng dự kiến {tongTienPhongDuKien:N0} đ cho {soDemDuKien} đêm).\n\n" +
                                "Nếu khách chưa cọc, hãy để 0 — đơn sẽ ở trạng thái 'Chờ xác nhận'.",
                    "Tiền cọc chưa đạt mức tối thiểu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTienCoc.Focus();
                return;
            }

            try
            {
                int maLoaiPhong = Convert.ToInt32(cbLoaiPhong.SelectedValue);
                object maPhongValue = (cbPhong.SelectedValue == null || cbPhong.SelectedValue == DBNull.Value) ? DBNull.Value : cbPhong.SelectedValue;
                DateTime ngayNhan = dtpNgayNhan.Value;
                DateTime ngayTra = dtpNgayTra.Value;
                decimal donGia = giaHienTai;
                decimal coc = tienCoc;
                int? editDP = editMaDatPhong;
                int? editCTDP = editMaCTDP;

                string? thongBaoThanhCong = null;

                DatabaseHelper.ExecuteInTransaction((conn, tran) =>
                {
                    int maKH = 0;

                    void CapNhatKhachHang(int maKHCapNhat)
                    {
                        string sqlUpd = laCongTyKH && isWalkIn
                            ? @"UPDATE KHACHANG SET LoaiKhach = @LoaiKhach, TenDoanhNghiep = @TenDoanhNghiep,
                                                        MaSoThue = @MaSoThue, DiaChiDoanhNghiep = @DiaChiDoanhNghiep
                                 WHERE MaKH = @MaKH"
                            : "UPDATE KHACHANG SET LoaiKhach = @LoaiKhach WHERE MaKH = @MaKH";
                        var parsUpd = new List<SqlParameter>
                        {
                            new SqlParameter("@LoaiKhach", loaiKhach),
                            new SqlParameter("@MaKH", maKHCapNhat)
                        };
                        if (laCongTyKH && isWalkIn)
                        {
                            parsUpd.Add(new SqlParameter("@TenDoanhNghiep", tenDN));
                            parsUpd.Add(new SqlParameter("@MaSoThue", mst));
                            parsUpd.Add(new SqlParameter("@DiaChiDoanhNghiep", string.IsNullOrWhiteSpace(diaChiDN) ? (object)DBNull.Value : diaChiDN));
                        }
                        using SqlCommand cUpd = DatabaseHelper.CreateCommand(conn, tran, sqlUpd, parsUpd.ToArray());
                        cUpd.ExecuteNonQuery();
                    }

                    if (cbHoTen.SelectedItem is DataRowView selRow
                        && int.TryParse(selRow["MaKH"]?.ToString(), out int parsedId) && parsedId > 0
                        && string.Equals(selRow["HoTen"]?.ToString()?.Trim(), hoTen, StringComparison.OrdinalIgnoreCase))
                    {
                        maKH = parsedId;
                        CapNhatKhachHang(maKH);
                    }
                    else
                    {
                        using (SqlCommand cmdChk = DatabaseHelper.CreateCommand(conn, tran,
                            "SELECT TOP 1 MaKH FROM KHACHANG WHERE CCCD = @CCCD",
                            new SqlParameter[] { new SqlParameter("@CCCD", cccd) }))
                        {
                            object? existing = cmdChk.ExecuteScalar();
                            if (existing != null && existing != DBNull.Value)
                            {
                                maKH = Convert.ToInt32(existing);
                            }
                        }

                        if (maKH == 0)
                        {
                            using (SqlCommand cmdChkSDT = DatabaseHelper.CreateCommand(conn, tran,
                                "SELECT TOP 1 MaKH FROM KHACHANG WHERE SDT = @SDT",
                                new SqlParameter[] { new SqlParameter("@SDT", sdt) }))
                            {
                                object? existing = cmdChkSDT.ExecuteScalar();
                                if (existing != null && existing != DBNull.Value)
                                {
                                    maKH = Convert.ToInt32(existing);
                                }
                            }
                        }

                        if (maKH == 0)
                        {
                            using SqlCommand cmdInsKH = DatabaseHelper.CreateCommand(conn, tran,
                                "INSERT INTO KHACHANG (HoTen, CCCD, SDT, LoaiKhach, TenDoanhNghiep, MaSoThue, DiaChiDoanhNghiep) OUTPUT INSERTED.MaKH VALUES (@HoTen, @CCCD, @SDT, @LoaiKhach, @TenDoanhNghiep, @MaSoThue, @DiaChiDoanhNghiep)",
                                new SqlParameter[] {
                                    new SqlParameter("@HoTen", hoTen),
                                    new SqlParameter("@CCCD", cccd),
                                    new SqlParameter("@SDT", sdt),
                                    new SqlParameter("@LoaiKhach", loaiKhach),
                                    new SqlParameter("@TenDoanhNghiep", laCongTyKH && isWalkIn ? (object)tenDN : DBNull.Value),
                                    new SqlParameter("@MaSoThue", laCongTyKH && isWalkIn ? (object)mst : DBNull.Value),
                                    new SqlParameter("@DiaChiDoanhNghiep", laCongTyKH && isWalkIn && !string.IsNullOrWhiteSpace(diaChiDN) ? (object)diaChiDN : DBNull.Value)
                                });
                            maKH = Convert.ToInt32(cmdInsKH.ExecuteScalar());
                        }
                        else
                        {
                            CapNhatKhachHang(maKH);
                        }
                    }

                    void ReserveRoom(object phongVal)
                    {
                        if (phongVal == null || phongVal == DBNull.Value) return;
                        using SqlCommand c = DatabaseHelper.CreateCommand(conn, tran,
                            "UPDATE PHONG SET TrangThai = N'Đã đặt' WHERE MaPhong = @MaPhong AND TrangThai = N'Trống'",
                            new SqlParameter[] { new SqlParameter("@MaPhong", phongVal) });
                        c.ExecuteNonQuery();
                    }
                    void ReleaseRoom(object phongVal)
                    {
                        if (phongVal == null || phongVal == DBNull.Value) return;
                        if (DatabaseHelper.CoDonDatTruocHoatDong(conn, tran, Convert.ToInt32(phongVal))) return;
                        using SqlCommand c = DatabaseHelper.CreateCommand(conn, tran,
                            "UPDATE PHONG SET TrangThai = N'Trống' WHERE MaPhong = @MaPhong AND TrangThai = N'Đã đặt'",
                            new SqlParameter[] { new SqlParameter("@MaPhong", phongVal) });
                        c.ExecuteNonQuery();
                    }

                    if (isWalkIn)
                    {
                        int maNV = CurrentUser.GetMaNV();
                        int maPhongId = Convert.ToInt32(maPhongValue);

                        string soPhongWalkIn = "";
                        using (SqlCommand cmdChkRoom = DatabaseHelper.CreateCommand(conn, tran,
                            "SELECT TrangThai, SoPhong FROM PHONG WHERE MaPhong = @MaPhong",
                            new SqlParameter[] { new SqlParameter("@MaPhong", maPhongId) }))
                        {
                            using SqlDataReader rdr = cmdChkRoom.ExecuteReader();
                            if (!rdr.Read())
                            {
                                throw new Exception("Phòng đã chọn không còn tồn tại trong hệ thống!");
                            }
                            soPhongWalkIn = rdr["SoPhong"]?.ToString() ?? "";
                            string st = rdr["TrangThai"]?.ToString() ?? "";
                            if (st != "Trống")
                            {
                                throw new Exception($"Phòng {soPhongWalkIn} hiện đang ở trạng thái '{st}', không thể nhận ngay!");
                            }
                        }

                        int soTrungWalkIn = DatabaseHelper.DemTrungLichPhong(conn, tran, maPhongId, DateTime.Now, ngayTra);
                        if (soTrungWalkIn > 0)
                        {
                            throw new Exception($"Phòng {soPhongWalkIn} đụng lịch với {soTrungWalkIn} đơn đặt trước/phiếu lưu trú khác trong khoảng thời gian này. Vui lòng chọn phòng khác!");
                        }

                        int maDatPhong;
                        using (SqlCommand cmdDP = DatabaseHelper.CreateCommand(conn, tran,
                            @"INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu) 
                              VALUES (@MaKH, @MaNV, GETDATE(), @TienCoc, N'Đã nhận phòng', N'Khách nhận phòng ngay (Walk-in)');
                              SELECT CAST(SCOPE_IDENTITY() AS INT);",
                            new SqlParameter[] {
                                new SqlParameter("@MaKH", maKH),
                                new SqlParameter("@MaNV", maNV),
                                new SqlParameter("@TienCoc", coc)
                            }))
                        {
                            maDatPhong = Convert.ToInt32(cmdDP.ExecuteScalar());
                        }

                        int maCTDP;
                        using (SqlCommand cmdCTDP = DatabaseHelper.CreateCommand(conn, tran,
                            @"INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat) 
                              VALUES (@MaDatPhong, @MaLoaiPhong, @MaPhong, GETDATE(), @NgayTra, @DonGia);
                              SELECT CAST(SCOPE_IDENTITY() AS INT);",
                            new SqlParameter[] {
                                new SqlParameter("@MaDatPhong", maDatPhong),
                                new SqlParameter("@MaLoaiPhong", maLoaiPhong),
                                new SqlParameter("@MaPhong", maPhongId),
                                new SqlParameter("@NgayTra", ngayTra),
                                new SqlParameter("@DonGia", donGia)
                            }))
                        {
                            maCTDP = Convert.ToInt32(cmdCTDP.ExecuteScalar());
                        }

                        int maPhieuLuuTru;
                        using (SqlCommand cmdPLT = DatabaseHelper.CreateCommand(conn, tran,
                            @"INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, NgayCheckIn, DonGiaThucTe, SoKhachO, TrangThai, TienCoc, GhiChu) 
                              VALUES (@MaCTDP, @MaPhong, @MaNV, GETDATE(), @DonGia, @SoKhachO, N'Đang lưu trú', @TienCoc, @GhiChu);
                              SELECT CAST(SCOPE_IDENTITY() AS INT);",
                            new SqlParameter[] {
                                new SqlParameter("@MaCTDP", maCTDP),
                                new SqlParameter("@MaPhong", maPhongId),
                                new SqlParameter("@MaNV", maNV),
                                new SqlParameter("@DonGia", donGia),
                                new SqlParameter("@SoKhachO", soKhachThucTe),
                                new SqlParameter("@TienCoc", coc),
                                new SqlParameter("@GhiChu", string.IsNullOrWhiteSpace(khachDiCung) ? (object)DBNull.Value : khachDiCung)
                            }))
                        {
                            maPhieuLuuTru = Convert.ToInt32(cmdPLT.ExecuteScalar());
                        }

                        using (SqlCommand cmdKLT = DatabaseHelper.CreateCommand(conn, tran,
                            @"INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) 
                              VALUES (@MaPhieuLuuTru, @MaKH, 1)",
                            new SqlParameter[] {
                                new SqlParameter("@MaPhieuLuuTru", maPhieuLuuTru),
                                new SqlParameter("@MaKH", maKH)
                            }))
                        {
                            cmdKLT.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdPhong = DatabaseHelper.CreateCommand(conn, tran,
                            "UPDATE PHONG SET TrangThai = N'Đang ở' WHERE MaPhong = @MaPhong AND TrangThai = N'Trống'",
                            new SqlParameter[] { new SqlParameter("@MaPhong", maPhongId) }))
                        {
                            if (cmdPhong.ExecuteNonQuery() != 1)
                            {
                                throw new Exception($"Phòng {soPhongWalkIn} vừa bị thay đổi trạng thái bởi người khác, không thể nhận ngay. Vui lòng chọn lại phòng!");
                            }
                        }

                        using (SqlCommand cmdLog = DatabaseHelper.CreateCommand(conn, tran,
                            @"INSERT INTO NHATKYHOATDONG (MaNV, ThoiGian, HanhDong, ChiTiet) 
                              VALUES (@MaNV, GETDATE(), N'Nhận phòng ngay', @ChiTiet)",
                            new SqlParameter[] {
                                new SqlParameter("@MaNV", maNV),
                                new SqlParameter("@ChiTiet", $"Khách '{hoTen}' nhận phòng ngay (Đơn #{maDatPhong}, Phiếu #{maPhieuLuuTru})")
                            }))
                        {
                            cmdLog.ExecuteNonQuery();
                        }

                        thongBaoThanhCong = $"⚡ Đã nhận phòng thành công cho khách {hoTen}!\n• Mã đơn: #{maDatPhong}\n• Phiếu lưu trú: #{maPhieuLuuTru}\n• Phòng đã chuyển sang trạng thái 'Đang ở'.";
                    }
                    else if (editDP == null)
                    {
                        int maNV = CurrentUser.GetMaNV();
                        int maDatPhong;
                        string trangThaiBanDau = (coc > 0) ? "Đã xác nhận" : "Chờ xác nhận";
                        using (SqlCommand cmdDP = DatabaseHelper.CreateCommand(conn, tran,
                            @"INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai) 
                              VALUES (@MaKH, @MaNV, GETDATE(), @TienCoc, @TrangThai);
                              SELECT CAST(SCOPE_IDENTITY() AS INT);",
                            new SqlParameter[] {
                                new SqlParameter("@MaKH", maKH),
                                new SqlParameter("@MaNV", maNV),
                                new SqlParameter("@TienCoc", coc),
                                new SqlParameter("@TrangThai", trangThaiBanDau)
                            }))
                        {
                            maDatPhong = Convert.ToInt32(cmdDP.ExecuteScalar());
                        }

                        if (maPhongValue != null && maPhongValue != DBNull.Value)
                        {
                            int maPhongDat = Convert.ToInt32(maPhongValue);
                            int soTrung = DatabaseHelper.DemTrungLichPhong(conn, tran, maPhongDat, ngayNhan, ngayTra);
                            if (soTrung > 0)
                            {
                                throw new Exception($"Phòng đã chọn đụng lịch với {soTrung} đơn đặt trước/phiếu lưu trú khác trong khoảng {ngayNhan:dd/MM HH:mm} → {ngayTra:dd/MM HH:mm}. Vui lòng chọn phòng khác hoặc đổi thời gian!");
                            }
                        }

                        using (SqlCommand cmdCTDP = DatabaseHelper.CreateCommand(conn, tran,
                            @"INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat) 
                              VALUES (@MaDatPhong, @MaLoaiPhong, @MaPhong, @NgayNhan, @NgayTra, @DonGia)",
                            new SqlParameter[] {
                                new SqlParameter("@MaDatPhong", maDatPhong),
                                new SqlParameter("@MaLoaiPhong", maLoaiPhong),
                                new SqlParameter("@MaPhong", maPhongValue),
                                new SqlParameter("@NgayNhan", ngayNhan),
                                new SqlParameter("@NgayTra", ngayTra),
                                new SqlParameter("@DonGia", donGia)
                            }))
                        {
                            cmdCTDP.ExecuteNonQuery();
                        }

                        ReserveRoom(maPhongValue);

                        thongBaoThanhCong = "Tạo phiếu đặt phòng thành công!";
                    }
                    else
                    {
                        string trangThaiDon;
                        using (SqlCommand cmdTT = DatabaseHelper.CreateCommand(conn, tran,
                            "SELECT TrangThai FROM DATPHONG WITH (UPDLOCK, HOLDLOCK) WHERE MaDatPhong = @Ma",
                            new SqlParameter[] { new SqlParameter("@Ma", editDP!.Value) }))
                        {
                            trangThaiDon = cmdTT.ExecuteScalar()?.ToString() ?? "";
                        }
                        if (trangThaiDon != "Chờ xác nhận" && trangThaiDon != "Đã xác nhận")
                            throw new Exception($"Đơn #{editDP} đang ở trạng thái '{trangThaiDon}' nên không sửa được nữa. Vui lòng tải lại danh sách.");

                        object oldRoom;
                        using (SqlCommand cmdOld = DatabaseHelper.CreateCommand(conn, tran,
                            "SELECT MaPhong FROM CHITIETDATPHONG WHERE MaCTDP = @MaCTDP",
                            new SqlParameter[] { new SqlParameter("@MaCTDP", editCTDP!.Value) }))
                        {
                            object? r = cmdOld.ExecuteScalar();
                            oldRoom = r ?? DBNull.Value;
                        }

                        if (maPhongValue != null && maPhongValue != DBNull.Value)
                        {
                            int maPhongDat = Convert.ToInt32(maPhongValue);
                            int soTrung = DatabaseHelper.DemTrungLichPhong(conn, tran, maPhongDat, ngayNhan, ngayTra, editCTDP);
                            if (soTrung > 0)
                            {
                                throw new Exception($"Phòng đã chọn đụng lịch với {soTrung} đơn đặt trước/phiếu lưu trú khác trong khoảng {ngayNhan:dd/MM HH:mm} → {ngayTra:dd/MM HH:mm}. Vui lòng chọn phòng khác hoặc đổi thời gian!");
                            }
                        }

                        using (SqlCommand cmdDP = DatabaseHelper.CreateCommand(conn, tran,
                            @"UPDATE DATPHONG 
                              SET MaKH = @MaKH, 
                                  TienCoc = @TienCoc,
                                  TrangThai = CASE 
                                      WHEN TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận') THEN 
                                          CASE WHEN @TienCoc > 0 THEN N'Đã xác nhận' ELSE N'Chờ xác nhận' END
                                      ELSE TrangThai 
                                  END
                              WHERE MaDatPhong = @MaDatPhong",
                            new SqlParameter[] {
                                new SqlParameter("@MaKH", maKH),
                                new SqlParameter("@TienCoc", coc),
                                new SqlParameter("@MaDatPhong", editDP.Value)
                            }))
                        {
                            cmdDP.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdCTDP = DatabaseHelper.CreateCommand(conn, tran,
                            @"UPDATE CHITIETDATPHONG 
                              SET MaLoaiPhong = @MaLoaiPhong, MaPhong = @MaPhong, 
                                  NgayNhanDuKien = @NgayNhan, NgayTraDuKien = @NgayTra, DonGiaDat = @DonGia 
                              WHERE MaCTDP = @MaCTDP",
                            new SqlParameter[] {
                                new SqlParameter("@MaLoaiPhong", maLoaiPhong),
                                new SqlParameter("@MaPhong", maPhongValue),
                                new SqlParameter("@NgayNhan", ngayNhan),
                                new SqlParameter("@NgayTra", ngayTra),
                                new SqlParameter("@DonGia", donGia),
                                new SqlParameter("@MaCTDP", editCTDP!.Value)
                            }))
                        {
                            cmdCTDP.ExecuteNonQuery();
                        }

                        ReleaseRoom(oldRoom);
                        ReserveRoom(maPhongValue);

                        string tenPhongCapNhat = (maPhongValue != null && maPhongValue != DBNull.Value)
                            ? cbPhong.Text
                            : "chưa gán phòng";
                        thongBaoThanhCong = $"Đã cập nhật đơn #{editDP}:\n" +
                                            $"• Phòng: {tenPhongCapNhat}\n" +
                                            $"• Nhận phòng: {ngayNhan:dd/MM/yyyy HH:mm}\n" +
                                            $"• Trả phòng: {ngayTra:dd/MM/yyyy HH:mm}\n" +
                                            $"• Tiền cọc: {coc:N0} đ";
                    }
                });

                if (thongBaoThanhCong != null)
                    MessageBox.Show(thongBaoThanhCong, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không lưu được đơn đặt phòng:\n" + ModuleHelper.MoLoi(ex), "Không thể lưu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
