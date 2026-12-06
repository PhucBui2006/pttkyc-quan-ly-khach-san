using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmCheckIn : Form
    {
        private string? chiDinhMaPhong = null;
        private string? chiDinhSoPhong = null;

        private decimal donGiaPhong = 0;
        private int soNguoiToiDa = 2;
        private int? maKhachHangDaChon = null;
        private bool dangNapDuLieu = false;

        private int? maDatPhongHienTai = null;
        private int? maCTDPHienTai = null;
        private int? maCTDPChiDinh = null;

        private decimal cocDaThuCuaDon = 0;
        private decimal tongTienDonDuKien = 0;

        public FrmCheckIn()
        {
            InitializeComponent();
            UITheme.ApplyTitleBar(this);
            SetupFormDefaults();
        }

        public FrmCheckIn(string maPhong, string soPhong) : this()
        {
            this.chiDinhMaPhong = maPhong;
            this.chiDinhSoPhong = soPhong;

            this.Text = $"Nhận phòng nhanh - Phòng {soPhong}";
            lblHeaderSubtitle.Text = $"Hoàn tất thủ tục lưu trú & bàn giao chìa khóa Phòng {soPhong}";
            lblRoomBadge.Text = $"PHÒNG {soPhong}";
            lblRoomBadge.BackColor = UITheme.Primary;
        }

        public FrmCheckIn(int maDatPhong) : this()
        {
            this.maDatPhongHienTai = maDatPhong;
            this.Text = "Nhận Phòng - Đơn Đặt Trước";
            NapDuLieuDonDatTruoc();
        }

        public FrmCheckIn(int maDatPhong, int maCTDP) : this()
        {
            this.maDatPhongHienTai = maDatPhong;
            this.maCTDPChiDinh = maCTDP;
            this.Text = "Nhận Phòng - Đơn Đặt Trước";
            NapDuLieuDonDatTruoc();
        }

        private void SetupFormDefaults()
        {
            UITheme.DinhDangTienKhiNhap(txtTienCoc);

            dtpNgayNhan.Value = DateTime.Now;
            dtpNgayTra.Value = DateTime.Now.AddDays(1).Date.Add(BillingCalculator.GioTraChuan);

            LoadDanhSachLoaiPhong();

            if (!string.IsNullOrEmpty(chiDinhMaPhong))
            {
                KhoaPhongChiDinh();
            }
            else
            {
                lblRoomBadge.Text = "⚡ NHẬN PHÒNG NGAY";
                lblRoomBadge.BackColor = UITheme.Emerald;
            }

            CapNhatTamTinh();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnTraCuuKH_Click(object sender, EventArgs e)
        {
            ThucHienTraCuuKhachCu(txtTraCuuKH.Text.Trim());
        }

        private void TxtTraCuuKH_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ThucHienTraCuuKhachCu(txtTraCuuKH.Text.Trim());
            }
        }

        private void TxtCCCD_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTenKH.Text) && !string.IsNullOrWhiteSpace(txtCCCD.Text))
            {
                ThucHienTraCuuKhachCu(txtCCCD.Text.Trim(), capNhatOtim: false);
            }
        }

        private void TxtSDT_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTenKH.Text) && !string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                ThucHienTraCuuKhachCu(txtSDT.Text.Trim(), capNhatOtim: false);
            }
        }

        private void CbLoaiKhach_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool laCongTy = cbLoaiKhach.SelectedItem?.ToString() == "Khách công ty";
            lblTenDN.Visible = txtTenDN.Visible = laCongTy;
            lblMST.Visible = txtMST.Visible = laCongTy;
            lblDiaChiDN.Visible = txtDiaChiDN.Visible = laCongTy;
            lblGhiChuKhach.Visible = !laCongTy;
            txtGhiChuKhach.Visible = !laCongTy;

            CapNhatTamTinh();
        }

        private void ThucHienTraCuuKhachCu(string tuKhoa, bool capNhatOtim = true)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                lblTraCuuResult.Text = "Vui lòng nhập CCCD hoặc Số điện thoại để tra cứu.";
                lblTraCuuResult.ForeColor = UITheme.Amber;
                return;
            }

            try
            {
                string sql = @"SELECT TOP 1 MaKH, HoTen, CCCD, SDT,
                                      ISNULL(LoaiKhach, N'Khách lẻ') AS LoaiKhach,
                                      ISNULL(TenDoanhNghiep, N'') AS TenDoanhNghiep,
                                      ISNULL(MaSoThue, N'') AS MaSoThue,
                                      ISNULL(DiaChiDoanhNghiep, N'') AS DiaChiDoanhNghiep
                               FROM KHACHANG 
                               WHERE CCCD = @TuKhoa OR SDT = @TuKhoa";
                SqlParameter[] pars = { new SqlParameter("@TuKhoa", tuKhoa) };
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, pars);

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    maKhachHangDaChon = Convert.ToInt32(r["MaKH"]);
                    txtHoTenKH.Text = r["HoTen"].ToString();
                    txtCCCD.Text = r["CCCD"].ToString();
                    txtSDT.Text = r["SDT"].ToString();

                    string loaiKhach = r["LoaiKhach"].ToString();
                    cbLoaiKhach.SelectedItem = (loaiKhach == "Khách công ty") ? "Khách công ty" : "Khách lẻ";
                    txtTenDN.Text = r["TenDoanhNghiep"].ToString();
                    txtMST.Text = r["MaSoThue"].ToString();
                    txtDiaChiDN.Text = r["DiaChiDoanhNghiep"].ToString();

                    if (capNhatOtim) txtTraCuuKH.Text = tuKhoa;
                    lblTraCuuResult.Text = $"✓ Tìm thấy khách cũ: {r["HoTen"]} (Mã KH: #{maKhachHangDaChon})";
                    lblTraCuuResult.ForeColor = UITheme.Emerald;
                }
                else
                {
                    maKhachHangDaChon = null;
                    lblTraCuuResult.Text = "✕ Không tìm thấy khách cũ. Đây là khách hàng mới!";
                    lblTraCuuResult.ForeColor = UITheme.Slate;
                }
            }
            catch (Exception ex)
            {
                lblTraCuuResult.Text = "Lỗi tra cứu: " + ex.Message;
                lblTraCuuResult.ForeColor = Color.Red;
            }
        }

        private void LoadDanhSachLoaiPhong()
        {
            try
            {
                dangNapDuLieu = true;
                string query = "SELECT MaLoaiPhong, TenLoaiPhong, GiaTheoNgay, SoNguoiToiDa FROM LOAIPHONG ORDER BY GiaTheoNgay ASC";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                cbLoaiPhong.DisplayMember = "TenLoaiPhong";
                cbLoaiPhong.ValueMember = "MaLoaiPhong";
                cbLoaiPhong.DataSource = dt;

                if (cbLoaiPhong.Items.Count > 0)
                {
                    cbLoaiPhong.SelectedIndex = 0;
                    NapDanhSachPhongTrongTheoLoai(Convert.ToInt32(cbLoaiPhong.SelectedValue));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục loại phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dangNapDuLieu = false;
            }
        }

        private void NapDanhSachPhongTrongTheoLoai(int maLoaiPhong)
        {
            try
            {
                string queryLP = "SELECT GiaTheoNgay, SoNguoiToiDa FROM LOAIPHONG WHERE MaLoaiPhong = @MaLoaiPhong";
                DataTable dtLP = DatabaseHelper.ExecuteQuery(queryLP, new SqlParameter[] { new SqlParameter("@MaLoaiPhong", maLoaiPhong) });
                if (dtLP.Rows.Count > 0)
                {
                    soNguoiToiDa = Convert.ToInt32(dtLP.Rows[0]["SoNguoiToiDa"]);
                    lblSucChuaHint.Text = $"(Tối đa {soNguoiToiDa} khách)";
                    if (maDatPhongHienTai == null)
                    {
                        donGiaPhong = Convert.ToDecimal(dtLP.Rows[0]["GiaTheoNgay"]);
                        txtDonGia.Text = donGiaPhong.ToString("N0") + " đ";
                    }
                }

                DateTime denNgay = dtpNgayTra.Value;
                string queryPhong = @"SELECT P.MaPhong, P.SoPhong 
                                      FROM PHONG P
                                      WHERE P.MaLoaiPhong = @MaLoaiPhong 
                                        AND P.TrangThai = N'Trống'
                                        AND P.MaPhong NOT IN (
                                            SELECT CT.MaPhong
                                            FROM CHITIETDATPHONG CT
                                            JOIN DATPHONG DP ON DP.MaDatPhong = CT.MaDatPhong
                                            WHERE CT.MaPhong IS NOT NULL
                                              AND DP.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')
                                              AND CT.NgayNhanDuKien < @DenNgay
                                              AND CT.NgayTraDuKien > GETDATE()
                                            UNION
                                            SELECT PLT.MaPhong
                                            FROM PHIEULUUTRU PLT
                                            WHERE PLT.TrangThai = N'Đang lưu trú'
                                              AND PLT.NgayCheckIn < @DenNgay
                                              AND ISNULL((SELECT CT2.NgayTraDuKien FROM CHITIETDATPHONG CT2 WHERE CT2.MaCTDP = PLT.MaCTDP),
                                                         DATEADD(DAY, 1, PLT.NgayCheckIn)) > GETDATE()
                                        )
                                      ORDER BY P.SoPhong";
                SqlParameter[] pars = {
                    new SqlParameter("@MaLoaiPhong", maLoaiPhong),
                    new SqlParameter("@DenNgay", denNgay)
                };
                DataTable dtPhong = DatabaseHelper.ExecuteQuery(queryPhong, pars);

                int? phongDangChon = null;
                if (cbChonPhong.SelectedValue != null
                    && int.TryParse(cbChonPhong.SelectedValue.ToString(), out int curSel) && curSel > 0)
                {
                    phongDangChon = curSel;
                }

                cbChonPhong.DisplayMember = "SoPhong";
                cbChonPhong.ValueMember = "MaPhong";
                cbChonPhong.DataSource = dtPhong;

                if (phongDangChon.HasValue)
                {
                    for (int i = 0; i < cbChonPhong.Items.Count; i++)
                    {
                        if (cbChonPhong.Items[i] is DataRowView drv && drv["MaPhong"] != DBNull.Value
                            && Convert.ToInt32(drv["MaPhong"]) == phongDangChon.Value)
                        {
                            cbChonPhong.SelectedIndex = i;
                            CapNhatTamTinh();
                            return;
                        }
                    }
                }

                if (dtPhong.Rows.Count > 0)
                {
                    cbChonPhong.SelectedIndex = 0;
                }
                else
                {
                    cbChonPhong.DataSource = null;
                    cbChonPhong.Items.Clear();
                    cbChonPhong.Items.Add("Hết phòng trống");
                    cbChonPhong.SelectedIndex = 0;
                }

                CapNhatTamTinh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KhoaPhongChiDinh()
        {
            try
            {
                string query = @"SELECT P.MaPhong, P.SoPhong, P.MaLoaiPhong, LP.TenLoaiPhong, LP.GiaTheoNgay, LP.SoNguoiToiDa
                                 FROM PHONG P 
                                 JOIN LOAIPHONG LP ON P.MaLoaiPhong = LP.MaLoaiPhong 
                                 WHERE P.MaPhong = @MaPhong";
                DataTable dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@MaPhong", chiDinhMaPhong) });

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    donGiaPhong = Convert.ToDecimal(r["GiaTheoNgay"]);
                    soNguoiToiDa = Convert.ToInt32(r["SoNguoiToiDa"]);

                    cbLoaiPhong.SelectedValue = Convert.ToInt32(r["MaLoaiPhong"]);
                    cbLoaiPhong.Enabled = false;

                    DataTable dtP = new DataTable();
                    dtP.Columns.Add("MaPhong", typeof(int));
                    dtP.Columns.Add("SoPhong", typeof(string));
                    dtP.Rows.Add(r["MaPhong"], r["SoPhong"].ToString());

                    cbChonPhong.DataSource = dtP;
                    cbChonPhong.DisplayMember = "SoPhong";
                    cbChonPhong.ValueMember = "MaPhong";
                    cbChonPhong.SelectedIndex = 0;
                    cbChonPhong.Enabled = false;

                    txtDonGia.Text = donGiaPhong.ToString("N0") + " đ";
                    lblSucChuaHint.Text = $"(Tối đa {soNguoiToiDa} khách)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin phòng chỉ định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NapDuLieuDonDatTruoc()
        {
            if (maDatPhongHienTai == null) return;
            try
            {
                string sql = @"SELECT DP.MaKH, DP.TienCoc,
                                      ISNULL((SELECT SUM(CT2.DonGiaDat * CASE WHEN DATEDIFF(DAY, CT2.NgayNhanDuKien, CT2.NgayTraDuKien) < 1
                                                                             THEN 1 ELSE DATEDIFF(DAY, CT2.NgayNhanDuKien, CT2.NgayTraDuKien) END)
                                                FROM CHITIETDATPHONG CT2 WHERE CT2.MaDatPhong = DP.MaDatPhong), 0) AS TongDon,
                                      CT.MaCTDP, CT.MaLoaiPhong, CT.MaPhong, CT.NgayNhanDuKien, CT.NgayTraDuKien, CT.DonGiaDat
                               FROM DATPHONG DP
                               JOIN CHITIETDATPHONG CT ON CT.MaDatPhong = DP.MaDatPhong
                               WHERE DP.MaDatPhong = @MaDatPhong";
                List<SqlParameter> pars = new List<SqlParameter>
                {
                    new SqlParameter("@MaDatPhong", maDatPhongHienTai.Value)
                };
                if (maCTDPChiDinh.HasValue)
                {
                    sql += " AND CT.MaCTDP = @MaCTDP";
                    pars.Add(new SqlParameter("@MaCTDP", maCTDPChiDinh.Value));
                }
                sql += " ORDER BY CT.MaCTDP";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, pars.ToArray());
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy đơn đặt phòng để nhận!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                DataRow r = dt.Rows[0];
                maCTDPHienTai = Convert.ToInt32(r["MaCTDP"]);
                int maLoaiPhong = Convert.ToInt32(r["MaLoaiPhong"]);

                DataTable dtKH = DatabaseHelper.ExecuteQuery(
                    @"SELECT MaKH, ISNULL(HoTen, N'') AS HoTen, ISNULL(CCCD, N'') AS CCCD, ISNULL(SDT, N'') AS SDT,
                             ISNULL(LoaiKhach, N'Khách lẻ') AS LoaiKhach,
                             ISNULL(TenDoanhNghiep, N'') AS TenDoanhNghiep,
                             ISNULL(MaSoThue, N'') AS MaSoThue,
                             ISNULL(DiaChiDoanhNghiep, N'') AS DiaChiDoanhNghiep
                      FROM KHACHANG WHERE MaKH = @MaKH",
                    new SqlParameter[] { new SqlParameter("@MaKH", Convert.ToInt32(r["MaKH"])) });
                if (dtKH.Rows.Count > 0)
                {
                    DataRow kh = dtKH.Rows[0];
                    maKhachHangDaChon = Convert.ToInt32(kh["MaKH"]);
                    txtHoTenKH.Text = kh["HoTen"].ToString();
                    txtCCCD.Text = kh["CCCD"].ToString();
                    txtSDT.Text = kh["SDT"].ToString();
                    cbLoaiKhach.SelectedItem = kh["LoaiKhach"].ToString() == "Khách công ty" ? "Khách công ty" : "Khách lẻ";
                    txtTenDN.Text = kh["TenDoanhNghiep"].ToString();
                    txtMST.Text = kh["MaSoThue"].ToString();
                    txtDiaChiDN.Text = kh["DiaChiDoanhNghiep"].ToString();
                }

                dangNapDuLieu = true;
                dtpNgayNhan.Value = DateTime.Now;
                dtpNgayTra.Value = Convert.ToDateTime(r["NgayTraDuKien"]);
                dangNapDuLieu = false;
                cocDaThuCuaDon = Convert.ToDecimal(r["TienCoc"]);
                tongTienDonDuKien = Convert.ToDecimal(r["TongDon"]);
                txtTienCoc.Text = cocDaThuCuaDon.ToString("N0");

                cbLoaiPhong.SelectedValue = maLoaiPhong;
                cbLoaiPhong.Enabled = false;

                if (r["MaPhong"] != DBNull.Value)
                {
                    KhoaPhongDonDat(Convert.ToInt32(r["MaPhong"]));
                }
                else
                {
                    NapDanhSachPhongTrongTheoLoai(maLoaiPhong);
                }

                donGiaPhong = Convert.ToDecimal(r["DonGiaDat"]);
                txtDonGia.Text = donGiaPhong.ToString("N0") + " đ";

                lblRoomBadge.Text = $"ĐƠN ĐẶT #{maDatPhongHienTai}";
                lblRoomBadge.BackColor = UITheme.Amber;
                lblHeaderSubtitle.Text = "Bổ sung đầy đủ thông tin khách hàng rồi bấm Xác nhận nhận phòng";

                CapNhatTamTinh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu đơn đặt phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KhoaPhongDonDat(int maPhongId)
        {
            try
            {
                string query = @"SELECT P.MaPhong, P.SoPhong, P.MaLoaiPhong, P.TrangThai, LP.GiaTheoNgay, LP.SoNguoiToiDa
                                 FROM PHONG P 
                                 JOIN LOAIPHONG LP ON P.MaLoaiPhong = LP.MaLoaiPhong 
                                 WHERE P.MaPhong = @MaPhong";
                DataTable dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@MaPhong", maPhongId) });
                if (dt.Rows.Count == 0) return;

                DataRow r = dt.Rows[0];
                string trangThai = r["TrangThai"]?.ToString() ?? "";
                if (trangThai != "Trống" && trangThai != "Đã đặt")
                {
                    MessageBox.Show($"Phòng {r["SoPhong"]} của đơn hiện ở trạng thái '{trangThai}' — vui lòng chọn phòng trống khác cùng loại để nhận khách!",
                        "Phòng không khả dụng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                soNguoiToiDa = Convert.ToInt32(r["SoNguoiToiDa"]);

                DataTable dtP = new DataTable();
                dtP.Columns.Add("MaPhong", typeof(int));
                dtP.Columns.Add("SoPhong", typeof(string));
                dtP.Rows.Add(r["MaPhong"], r["SoPhong"].ToString());

                cbChonPhong.DataSource = dtP;
                cbChonPhong.DisplayMember = "SoPhong";
                cbChonPhong.ValueMember = "MaPhong";
                cbChonPhong.SelectedIndex = 0;
                cbChonPhong.Enabled = false;

                lblSucChuaHint.Text = $"(Tối đa {soNguoiToiDa} khách)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin phòng của đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CbLoaiPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNapDuLieu || cbLoaiPhong.SelectedValue == null) return;
            if (int.TryParse(cbLoaiPhong.SelectedValue.ToString(), out int maLoaiPhong))
            {
                NapDanhSachPhongTrongTheoLoai(maLoaiPhong);
            }
        }

        private void CbChonPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatTamTinh();
        }

        private void DtpNgay_ValueChanged(object sender, EventArgs e)
        {
            CapNhatTamTinh();
            NapLaiDanhSachPhong();
        }

        private void NapLaiDanhSachPhong()
        {
            if (dangNapDuLieu || !string.IsNullOrEmpty(chiDinhMaPhong)) return;
            if (maDatPhongHienTai != null && !cbChonPhong.Enabled) return;
            if (cbLoaiPhong.SelectedValue == null) return;
            if (int.TryParse(cbLoaiPhong.SelectedValue.ToString(), out int maLoaiPhong))
            {
                NapDanhSachPhongTrongTheoLoai(maLoaiPhong);
            }
        }

        private void TxtTienCoc_TextChanged(object sender, EventArgs e)
        {
            CapNhatTamTinh();
        }

        private void CapNhatTamTinh()
        {
            DateTime ngayNhan = dtpNgayNhan.Value;
            DateTime ngayTra = dtpNgayTra.Value;

            int soDem = (int)(ngayTra.Date - ngayNhan.Date).TotalDays;
            if (soDem < 1) soDem = 1;

            decimal tamTinhTienPhong = soDem * donGiaPhong;

            lblTamTinhTitle.Text = $"Tạm tính tiền phòng ({soDem} đêm):";
            lblTamTinhTien.Text = $"{tamTinhTienPhong:N0} VNĐ";

            if (tamTinhTienPhong > 0)
                lblTienCoc.Text = $"Tiền đặt cọc trước (VNĐ) — tối thiểu {ChinhSachCoc.TinhCocToiThieu(tamTinhTienPhong):N0} đ:";
            else
                lblTienCoc.Text = "Tiền đặt cọc trước (VNĐ):";

            string soPhongHienThi = cbChonPhong.Text;
            if (string.IsNullOrWhiteSpace(soPhongHienThi) || soPhongHienThi == "Hết phòng trống")
                soPhongHienThi = "--";

            string rawCoc = txtTienCoc.Text.Replace(".", "").Replace(",", "").Trim();
            decimal.TryParse(rawCoc, out decimal tienCoc);

            lblTongKet.Text = $"Phòng: {soPhongHienThi}  |  {soDem} đêm  |  Tạm tính: {tamTinhTienPhong:N0} đ  |  Đặt cọc: {tienCoc:N0} đ";
        }

        private void BtnXacNhanCheckIn_Click(object sender, EventArgs e)
        {
            if (cbChonPhong.SelectedValue == null || !int.TryParse(cbChonPhong.SelectedValue.ToString(), out int maPhongId))
            {
                MessageBox.Show("Vui lòng chọn phòng trống để thực hiện nhận phòng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string soPhong = cbChonPhong.Text;

            string hoTen = txtHoTenKH.Text.Trim();
            string cccd = txtCCCD.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string loaiKhach = cbLoaiKhach.SelectedItem?.ToString() ?? "Khách lẻ";
            bool laCongTy = loaiKhach == "Khách công ty";
            string tenDN = txtTenDN.Text.Trim();
            string mst = txtMST.Text.Trim();
            string diaChiDN = txtDiaChiDN.Text.Trim();
            string ghiChuKhach = txtGhiChuKhach.Text.Trim();
            string ghiChuLuuTru = txtGhiChuLuuTru.Text.Trim();

            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(cccd) || string.IsNullOrWhiteSpace(sdt))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng (Họ tên, CCCD, SĐT)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ModuleHelper.HoTenHopLe(hoTen))
            {
                MessageBox.Show("Họ tên chưa hợp lệ (2-100 ký tự, phải có chữ cái, không nhập toàn số)!",
                    "Định dạng không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTenKH.Focus();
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

            if (laCongTy && (string.IsNullOrWhiteSpace(tenDN) || string.IsNullOrWhiteSpace(mst) || string.IsNullOrWhiteSpace(diaChiDN)))
            {
                MessageBox.Show("Khách công ty bắt buộc phải nhập đủ Tên doanh nghiệp, Mã số thuế và Địa chỉ trước khi nhận phòng!",
                    "Thiếu thông tin công ty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDN.Focus();
                return;
            }

            if (laCongTy && !ModuleHelper.MaSoThueHopLe(mst))
            {
                MessageBox.Show("Mã số thuế không hợp lệ!\nMST gồm 10 chữ số (VD: 0101234567); nếu là chi nhánh thì thêm dạng 0101234567-001.",
                    "Định dạng không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMST.Focus();
                return;
            }

            if (laCongTy && !ModuleHelper.DiaChiHopLe(diaChiDN))
            {
                MessageBox.Show("Địa chỉ doanh nghiệp chưa hợp lệ!\nGhi rõ số nhà/đường, phường/xã, quận/huyện, tỉnh/thành (ít nhất 8 ký tự, có số nhà hoặc dấu phẩy).",
                    "Định dạng không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaChiDN.Focus();
                return;
            }

            if (!int.TryParse(txtSoKhach.Text.Trim(), out int soKhachO) || soKhachO < 1)
            {
                MessageBox.Show("Số khách lưu trú phải là số nguyên dương (ít nhất 1 người)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (soKhachO > soNguoiToiDa)
            {
                MessageBox.Show($"Phòng này chỉ có sức chứa tối đa {soNguoiToiDa} khách. Vui lòng giảm số khách hoặc chọn loại phòng lớn hơn!", "Vượt sức chứa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime ngayNhan = dtpNgayNhan.Value;
            DateTime ngayTra = dtpNgayTra.Value;
            if (ngayTra.Date <= ngayNhan.Date)
            {
                MessageBox.Show("Ngày trả phòng phải sau ngày nhận phòng ít nhất 1 đêm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string rawCoc = txtTienCoc.Text.Replace(".", "").Replace(",", "").Trim();
            if (!decimal.TryParse(rawCoc, out decimal tienCoc) || tienCoc < 0)
            {
                MessageBox.Show("Tiền đặt cọc trước phải là số không âm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (tienCoc > 500_000_000m)
            {
                MessageBox.Show("Tiền đặt cọc không được vượt quá 500.000.000 đ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTienCoc.Focus();
                return;
            }

            int soDemDuKien = (int)(ngayTra.Date - ngayNhan.Date).TotalDays;
            decimal tongTienPhongDuKien = tongTienDonDuKien > 0 ? tongTienDonDuKien : soDemDuKien * donGiaPhong;

            if (cocDaThuCuaDon > 0 && tienCoc < cocDaThuCuaDon)
            {
                MessageBox.Show($"Đơn đã thu cọc {cocDaThuCuaDon:N0} đ, không thể giảm xuống {tienCoc:N0} đ.\n" +
                                "Cần điều chỉnh thì sửa ở đơn đặt phòng, không sửa ở bước nhận phòng.",
                    "Cọc đã thu không được giảm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTienCoc.Focus();
                return;
            }

            if (tongTienPhongDuKien > 0 && tienCoc > tongTienPhongDuKien)
            {
                MessageBox.Show($"Tiền đặt cọc không được vượt quá tổng tiền phòng dự kiến ({tongTienPhongDuKien:N0} đ)!",
                    "Tiền cọc không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTienCoc.Focus();
                return;
            }

            if (tienCoc > 0 && tienCoc < ChinhSachCoc.TinhCocToiThieu(tongTienPhongDuKien)
                && tienCoc != cocDaThuCuaDon)
            {
                MessageBox.Show($"Khách phải đặt cọc tối thiểu {ChinhSachCoc.TiLeToiThieu:P0} tiền phòng: {ChinhSachCoc.TinhCocToiThieu(tongTienPhongDuKien):N0} đ " +
                                $"(tạm tính {tongTienPhongDuKien:N0} đ cho {soDemDuKien} đêm).\n\nSố cọc đã nhập thấp hơn mức tối thiểu.",
                    "Tiền cọc chưa đạt mức tối thiểu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTienCoc.Focus();
                return;
            }

            DataTable dtTheoCccd = DatabaseHelper.ExecuteQuery(
                "SELECT TOP 1 HoTen FROM KHACHANG WHERE CCCD = @CCCD",
                new SqlParameter[] { new SqlParameter("@CCCD", cccd) });
            if (dtTheoCccd.Rows.Count > 0
                && !string.Equals(dtTheoCccd.Rows[0]["HoTen"]?.ToString()?.Trim(), hoTen, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"CCCD '{cccd}' đã thuộc hồ sơ khách hàng '{dtTheoCccd.Rows[0]["HoTen"]}'.\n\n" +
                                "• Nếu là khách cũ: hãy bấm 'Tra cứu khách cũ' bằng đúng CCCD này để điền hồ sơ.\n" +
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
                                "• Nếu là khách cũ: hãy bấm 'Tra cứu khách cũ' bằng đúng số điện thoại này để điền hồ sơ.\n" +
                                "• Nếu là khách mới: hãy nhập số điện thoại chưa từng đăng ký.",
                                "Trùng hồ sơ khách hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }

            if (cbLoaiPhong.SelectedValue == null || !int.TryParse(cbLoaiPhong.SelectedValue.ToString(), out int maLoaiPhong))
            {
                MessageBox.Show("Vui lòng chọn loại phòng hợp lệ trước khi nhận phòng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbLoaiPhong.Focus();
                return;
            }

            try
            {
                int maNV = CurrentUser.GetMaNV();
                int maDatPhongMoi = 0;
                int maPhieuLuuTruMoi = 0;

                DatabaseHelper.ExecuteInTransaction((conn, tran) =>
                {
                    string trangThaiHienTai = "";
                    using (SqlCommand cmdChkPhong = DatabaseHelper.CreateCommand(conn, tran,
                        "SELECT SoPhong, TrangThai FROM PHONG WHERE MaPhong = @MaPhong",
                        new SqlParameter[] { new SqlParameter("@MaPhong", maPhongId) }))
                    {
                        using SqlDataReader rdr = cmdChkPhong.ExecuteReader();
                        if (!rdr.Read())
                        {
                            throw new Exception($"Phòng {soPhong} không tồn tại trong hệ thống!");
                        }
                        trangThaiHienTai = rdr["TrangThai"]?.ToString() ?? "";
                    }
                    if (trangThaiHienTai != "Trống" && (maDatPhongHienTai == null || trangThaiHienTai != "Đã đặt"))
                    {
                        if (maDatPhongHienTai == null)
                            throw new Exception($"Phòng {soPhong} hiện ở trạng thái '{trangThaiHienTai}' — chỉ nhận khách khi phòng đã 'Trống' (dọn dẹp xong)!");
                        throw new Exception($"Phòng {soPhong} hiện ở trạng thái '{trangThaiHienTai}' — phòng phải 'Trống' (dọn xong) hoặc 'Đã đặt' (được giữ cho đơn này) mới nhận khách!");
                    }

                    int soTrungLich = DatabaseHelper.DemTrungLichPhong(conn, tran, maPhongId, DateTime.Now, ngayTra, maCTDPHienTai);
                    if (soTrungLich > 0)
                    {
                        throw new Exception($"Phòng {soPhong} đụng lịch với {soTrungLich} đơn đặt trước/phiếu lưu trú khác trong khoảng thời gian này. Vui lòng chọn phòng khác!");
                    }

                    int maKH = 0;
                    using (SqlCommand cmdChk = DatabaseHelper.CreateCommand(conn, tran,
                        @"SELECT TOP 1 MaKH FROM KHACHANG
                          WHERE CCCD = @CCCD OR SDT = @SDT
                          ORDER BY CASE WHEN CCCD = @CCCD THEN 0 ELSE 1 END",
                        new SqlParameter[] {
                            new SqlParameter("@CCCD", cccd),
                            new SqlParameter("@SDT", sdt)
                        }))
                    {
                        object? obj = cmdChk.ExecuteScalar();
                        if (obj != null && obj != DBNull.Value)
                        {
                            maKH = Convert.ToInt32(obj);
                            string sqlUpdKH = laCongTy
                                ? @"UPDATE KHACHANG SET LoaiKhach = @LoaiKhach, TenDoanhNghiep = @TenDoanhNghiep,
                                                             MaSoThue = @MaSoThue, DiaChiDoanhNghiep = @DiaChiDoanhNghiep
                                     WHERE MaKH = @MaKH"
                                : "UPDATE KHACHANG SET LoaiKhach = @LoaiKhach WHERE MaKH = @MaKH";
                            var parsUpdKH = new List<SqlParameter>
                            {
                                new SqlParameter("@LoaiKhach", loaiKhach),
                                new SqlParameter("@MaKH", maKH)
                            };
                            if (laCongTy)
                            {
                                parsUpdKH.Add(new SqlParameter("@TenDoanhNghiep", tenDN));
                                parsUpdKH.Add(new SqlParameter("@MaSoThue", mst));
                                parsUpdKH.Add(new SqlParameter("@DiaChiDoanhNghiep", string.IsNullOrWhiteSpace(diaChiDN) ? (object)DBNull.Value : diaChiDN));
                            }
                            using SqlCommand cmdUpdKH = DatabaseHelper.CreateCommand(conn, tran, sqlUpdKH, parsUpdKH.ToArray());
                            cmdUpdKH.ExecuteNonQuery();
                        }
                        else
                        {
                            using SqlCommand cmdInsKH = DatabaseHelper.CreateCommand(conn, tran,
                                @"INSERT INTO KHACHANG (HoTen, CCCD, SDT, LoaiKhach, TenDoanhNghiep, MaSoThue, DiaChiDoanhNghiep) 
                                  OUTPUT INSERTED.MaKH 
                                  VALUES (@HoTen, @CCCD, @SDT, @LoaiKhach, @TenDoanhNghiep, @MaSoThue, @DiaChiDoanhNghiep);",
                                new SqlParameter[] {
                                    new SqlParameter("@HoTen", hoTen),
                                    new SqlParameter("@CCCD", cccd),
                                    new SqlParameter("@SDT", sdt),
                                    new SqlParameter("@LoaiKhach", loaiKhach),
                                    new SqlParameter("@TenDoanhNghiep", laCongTy ? (object)tenDN : DBNull.Value),
                                    new SqlParameter("@MaSoThue", laCongTy ? (object)mst : DBNull.Value),
                                    new SqlParameter("@DiaChiDoanhNghiep", laCongTy && !string.IsNullOrWhiteSpace(diaChiDN) ? (object)diaChiDN : DBNull.Value)
                                });
                            maKH = Convert.ToInt32(cmdInsKH.ExecuteScalar());
                        }
                    }

                    int maCTDP;
                    if (maDatPhongHienTai == null)
                    {
                        string ghiChuDP = string.IsNullOrWhiteSpace(ghiChuKhach)
                            ? "Khách lẻ nhận phòng trực tiếp"
                            : "Khách lẻ - " + ghiChuKhach;

                        using (SqlCommand cmdDP = DatabaseHelper.CreateCommand(conn, tran,
                            @"INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
                              VALUES (@MaKH, @MaNV, @NgayDat, @TienCoc, N'Đã nhận phòng', @GhiChu);
                              SELECT CAST(SCOPE_IDENTITY() AS INT);",
                            new SqlParameter[] {
                                new SqlParameter("@MaKH", maKH),
                                new SqlParameter("@MaNV", maNV),
                                new SqlParameter("@NgayDat", ngayNhan),
                                new SqlParameter("@TienCoc", tienCoc),
                                new SqlParameter("@GhiChu", ghiChuDP)
                            }))
                        {
                            maDatPhongMoi = Convert.ToInt32(cmdDP.ExecuteScalar());
                        }

                        using (SqlCommand cmdCTDP = DatabaseHelper.CreateCommand(conn, tran,
                            @"INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
                              VALUES (@MaDatPhong, @MaLoaiPhong, @MaPhong, @NgayNhan, @NgayTra, @DonGia);
                              SELECT CAST(SCOPE_IDENTITY() AS INT);",
                            new SqlParameter[] {
                                new SqlParameter("@MaDatPhong", maDatPhongMoi),
                                new SqlParameter("@MaLoaiPhong", maLoaiPhong),
                                new SqlParameter("@MaPhong", maPhongId),
                                new SqlParameter("@NgayNhan", ngayNhan),
                                new SqlParameter("@NgayTra", ngayTra),
                                new SqlParameter("@DonGia", donGiaPhong)
                            }))
                        {
                            maCTDP = Convert.ToInt32(cmdCTDP.ExecuteScalar());
                        }
                    }
                    else
                    {
                        maDatPhongMoi = maDatPhongHienTai.Value;
                        maCTDP = maCTDPHienTai!.Value;
                        using (SqlCommand cmdDP = DatabaseHelper.CreateCommand(conn, tran,
                            "UPDATE DATPHONG SET TrangThai = N'Đã nhận phòng', TienCoc = @TienCoc, MaNV = @MaNV WHERE MaDatPhong = @MaDatPhong",
                            new SqlParameter[] {
                                new SqlParameter("@TienCoc", tienCoc),
                                new SqlParameter("@MaNV", maNV),
                                new SqlParameter("@MaDatPhong", maDatPhongMoi)
                            }))
                        {
                            cmdDP.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdCTDP = DatabaseHelper.CreateCommand(conn, tran,
                            "UPDATE CHITIETDATPHONG SET MaPhong = @MaPhong, NgayTraDuKien = @NgayTra WHERE MaCTDP = @MaCTDP",
                            new SqlParameter[] {
                                new SqlParameter("@MaPhong", maPhongId),
                                new SqlParameter("@NgayTra", ngayTra),
                                new SqlParameter("@MaCTDP", maCTDP)
                            }))
                        {
                            cmdCTDP.ExecuteNonQuery();
                        }
                    }

                    using (SqlCommand cmdPLT = DatabaseHelper.CreateCommand(conn, tran,
                        @"INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, NgayCheckIn, DonGiaThucTe, SoKhachO, TrangThai, TienCoc, GhiChu)
                          VALUES (@MaCTDP, @MaPhong, @MaNV, @NgayCheckIn, @DonGia, @SoKhachO, N'Đang lưu trú', @TienCoc, @GhiChu);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        new SqlParameter[] {
                            new SqlParameter("@MaCTDP", maCTDP),
                            new SqlParameter("@MaPhong", maPhongId),
                            new SqlParameter("@MaNV", maNV),
                            new SqlParameter("@NgayCheckIn", maDatPhongHienTai != null ? DateTime.Now : ngayNhan),
                            new SqlParameter("@DonGia", donGiaPhong),
                            new SqlParameter("@SoKhachO", soKhachO),
                            new SqlParameter("@TienCoc", tienCoc),
                            new SqlParameter("@GhiChu", string.IsNullOrWhiteSpace(ghiChuLuuTru) ? (object)DBNull.Value : ghiChuLuuTru)
                        }))
                    {
                        maPhieuLuuTruMoi = Convert.ToInt32(cmdPLT.ExecuteScalar());
                    }

                    using (SqlCommand cmdKLT = DatabaseHelper.CreateCommand(conn, tran,
                        @"INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) 
                          VALUES (@MaPhieuLuuTru, @MaKH, 1);",
                        new SqlParameter[] {
                            new SqlParameter("@MaPhieuLuuTru", maPhieuLuuTruMoi),
                            new SqlParameter("@MaKH", maKH)
                        }))
                    {
                        cmdKLT.ExecuteNonQuery();
                    }

                    string sqlPhong = maDatPhongHienTai == null
                        ? "UPDATE PHONG SET TrangThai = N'Đang ở' WHERE MaPhong = @MaPhong AND TrangThai = N'Trống'"
                        : "UPDATE PHONG SET TrangThai = N'Đang ở' WHERE MaPhong = @MaPhong AND TrangThai IN (N'Trống', N'Đã đặt')";
                    using (SqlCommand cmdPhong = DatabaseHelper.CreateCommand(conn, tran,
                        sqlPhong,
                        new SqlParameter[] { new SqlParameter("@MaPhong", maPhongId) }))
                    {
                        if (cmdPhong.ExecuteNonQuery() != 1)
                        {
                            throw new Exception($"Phòng {soPhong} vừa bị thay đổi trạng thái bởi người khác, không thể nhận phòng. Vui lòng chọn lại phòng!");
                        }
                    }

                    string hanhDongLog = maDatPhongHienTai == null ? "Nhận phòng nhanh" : "Nhận phòng đơn đặt trước";
                    string chiTietLog = maDatPhongHienTai == null
                        ? $"Khách lẻ '{hoTen}' nhận phòng {soPhong} (Đơn #{maDatPhongMoi}, Phiếu #{maPhieuLuuTruMoi})"
                        : $"Nhận phòng đơn đặt #{maDatPhongMoi}: '{hoTen}' nhận phòng {soPhong} (Phiếu #{maPhieuLuuTruMoi})";
                    using (SqlCommand cmdLog = DatabaseHelper.CreateCommand(conn, tran,
                        @"INSERT INTO NHATKYHOATDONG (MaNV, ThoiGian, HanhDong, ChiTiet)
                          VALUES (@MaNV, GETDATE(), @HanhDong, @ChiTiet);",
                        new SqlParameter[] {
                            new SqlParameter("@MaNV", maNV),
                            new SqlParameter("@HanhDong", hanhDongLog),
                            new SqlParameter("@ChiTiet", chiTietLog)
                        }))
                    {
                        cmdLog.ExecuteNonQuery();
                    }
                });

                MessageBox.Show(
                    $"Nhận phòng thành công cho Phòng {soPhong}!\n\n" +
                    $"• Khách hàng: {hoTen} ({sdt})\n" +
                    $"• Mã đơn đặt: #{maDatPhongMoi}\n" +
                    $"• Mã phiếu lưu trú: #{maPhieuLuuTruMoi}\n" +
                    $"• Tiền cọc: {tienCoc:N0} VNĐ\n\n" +
                    "Hệ thống đã tự động đồng bộ sang Sơ đồ phòng, Đặt phòng và Hóa đơn.",
                    "Nhận phòng thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực hiện nhận phòng: " + ModuleHelper.MoLoi(ex), "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
