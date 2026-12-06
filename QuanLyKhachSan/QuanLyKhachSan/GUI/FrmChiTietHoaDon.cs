using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmChiTietHoaDon : Form
    {
        private readonly int maHoaDon;

        public FrmChiTietHoaDon(int maHoaDon)
        {
            this.maHoaDon = maHoaDon;
            InitializeComponent();
            UITheme.ApplyTitleBar(this);
            KhoiTaoBang();
            NapDuLieu();
        }

        private void KhoiTaoBang()
        {
            dgvBangKe.Columns.Add("NoiDung", "Nội dung");
            dgvBangKe.Columns.Add("ThoiGian", "Thời gian");
            dgvBangKe.Columns.Add("SoLuong", "Số lượng");
            dgvBangKe.Columns.Add("DonGia", "Đơn giá");
            dgvBangKe.Columns.Add("ThanhTien", "Thành tiền");
            dgvBangKe.Columns["NoiDung"].Width = 220;
            dgvBangKe.Columns["ThoiGian"].Width = 140;
            dgvBangKe.Columns["SoLuong"].Width = 90;
            dgvBangKe.Columns["DonGia"].Width = 100;
            dgvBangKe.Columns["ThanhTien"].Width = 120;
        }

        private void BtnIn_Click(object? sender, EventArgs e) => new InvoicePrinter(maHoaDon.ToString()).Print();
        private void BtnDong_Click(object? sender, EventArgs e) => Close();

        private void NapDuLieu()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT H.NgayLap, H.TrangThai, NV.HoTen AS TenNV,
                             KM.TenKM, KM.PhanTramGiam,
                             CASE WHEN H.MaDatPhong IS NULL THEN N'Khách lẻ'
                                  ELSE N'Thuộc đơn #' + CONVERT(NVARCHAR(20), H.MaDatPhong) END AS DonDatPhong,
                             (SELECT COUNT(*) FROM HOADON H2
                               WHERE CAST(H2.NgayLap AS DATE) = CAST(H.NgayLap AS DATE)
                                 AND H2.MaHoaDon <= H.MaHoaDon) AS SoTrongNgay,
                             (SELECT COUNT(*) FROM THANHTOAN T WHERE T.MaHoaDon = H.MaHoaDon) AS SoLanThu,
                             ISNULL((SELECT SUM(T.SoTien) FROM THANHTOAN T WHERE T.MaHoaDon = H.MaHoaDon), 0) AS DaThu,
                             H.TongTienPhong, H.TongTienDV, H.TienGiam, H.TienCocKtn, H.TongThanhToan,
                             (SELECT TOP 1 KH.HoTen
                                FROM HOADON_CHITIET HC
                                JOIN PHIEULUUTRU PLT ON PLT.MaPhieuLuuTru = HC.MaPhieuLuuTru
                                JOIN KHACHLUUTRU KLT ON KLT.MaPhieuLuuTru = PLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                JOIN KHACHANG KH ON KH.MaKH = KLT.MaKH
                               WHERE HC.MaHoaDon = H.MaHoaDon) AS HoTen,
                             (SELECT TOP 1 KH.SDT
                                FROM HOADON_CHITIET HC
                                JOIN PHIEULUUTRU PLT ON PLT.MaPhieuLuuTru = HC.MaPhieuLuuTru
                                JOIN KHACHLUUTRU KLT ON KLT.MaPhieuLuuTru = PLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                JOIN KHACHANG KH ON KH.MaKH = KLT.MaKH
                               WHERE HC.MaHoaDon = H.MaHoaDon) AS SDT,
                             (SELECT TOP 1 KH.CCCD
                                FROM HOADON_CHITIET HC
                                JOIN PHIEULUUTRU PLT ON PLT.MaPhieuLuuTru = HC.MaPhieuLuuTru
                                JOIN KHACHLUUTRU KLT ON KLT.MaPhieuLuuTru = PLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                JOIN KHACHANG KH ON KH.MaKH = KLT.MaKH
                               WHERE HC.MaHoaDon = H.MaHoaDon) AS CCCD,
                             (SELECT TOP 1 ISNULL(KH.LoaiKhach, N'Khách lẻ')
                                FROM HOADON_CHITIET HC
                                JOIN PHIEULUUTRU PLT ON PLT.MaPhieuLuuTru = HC.MaPhieuLuuTru
                                JOIN KHACHLUUTRU KLT ON KLT.MaPhieuLuuTru = PLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                JOIN KHACHANG KH ON KH.MaKH = KLT.MaKH
                               WHERE HC.MaHoaDon = H.MaHoaDon) AS LoaiKhach,
                             (SELECT TOP 1 ISNULL(KH.TenDoanhNghiep, N'')
                                FROM HOADON_CHITIET HC
                                JOIN PHIEULUUTRU PLT ON PLT.MaPhieuLuuTru = HC.MaPhieuLuuTru
                                JOIN KHACHLUUTRU KLT ON KLT.MaPhieuLuuTru = PLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                JOIN KHACHANG KH ON KH.MaKH = KLT.MaKH
                               WHERE HC.MaHoaDon = H.MaHoaDon) AS TenDoanhNghiep,
                             (SELECT TOP 1 ISNULL(KH.MaSoThue, N'')
                                FROM HOADON_CHITIET HC
                                JOIN PHIEULUUTRU PLT ON PLT.MaPhieuLuuTru = HC.MaPhieuLuuTru
                                JOIN KHACHLUUTRU KLT ON KLT.MaPhieuLuuTru = PLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                JOIN KHACHANG KH ON KH.MaKH = KLT.MaKH
                               WHERE HC.MaHoaDon = H.MaHoaDon) AS MaSoThue,
                             (SELECT TOP 1 ISNULL(KH.DiaChiDoanhNghiep, N'')
                                FROM HOADON_CHITIET HC
                                JOIN PHIEULUUTRU PLT ON PLT.MaPhieuLuuTru = HC.MaPhieuLuuTru
                                JOIN KHACHLUUTRU KLT ON KLT.MaPhieuLuuTru = PLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                JOIN KHACHANG KH ON KH.MaKH = KLT.MaKH
                               WHERE HC.MaHoaDon = H.MaHoaDon) AS DiaChiDoanhNghiep
                      FROM HOADON H
                      JOIN NHANVIEN NV ON NV.MaNV = H.MaNV
                      LEFT JOIN KHUYENMAI KM ON KM.MaKM = H.MaKM
                      WHERE H.MaHoaDon = @Ma",
                    new SqlParameter[] { new SqlParameter("@Ma", maHoaDon) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Hóa đơn này không còn tồn tại.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                    return;
                }

                DataRow r = dt.Rows[0];
                string trangThai = r["TrangThai"].ToString() ?? "";
                DateTime ngayLap = Convert.ToDateTime(r["NgayLap"]);
                int soTrongNgay = Convert.ToInt32(r["SoTrongNgay"]);

                Text = $"Chi tiết hóa đơn #{soTrongNgay} ({ngayLap:dd/MM/yyyy})";
                lblTieuDe.Text = $"CHI TIẾT HÓA ĐƠN #{soTrongNgay}";
                lblInfo_SoHD.Text = "#" + soTrongNgay;
                lblInfo_NgayLap.Text = ngayLap.ToString("dd/MM/yyyy HH:mm");
                lblInfo_TrangThai.Text = trangThai;
                lblInfo_NhanVien.Text = r["TenNV"].ToString();

                string loaiKhach = r.Table.Columns.Contains("LoaiKhach") && r["LoaiKhach"] != DBNull.Value
                    ? r["LoaiKhach"].ToString() ?? "" : "";
                string tenDN = r.Table.Columns.Contains("TenDoanhNghiep") && r["TenDoanhNghiep"] != DBNull.Value
                    ? r["TenDoanhNghiep"].ToString() ?? "" : "";
                string mst = r.Table.Columns.Contains("MaSoThue") && r["MaSoThue"] != DBNull.Value
                    ? r["MaSoThue"].ToString() ?? "" : "";
                string diaChiDN = r.Table.Columns.Contains("DiaChiDoanhNghiep") && r["DiaChiDoanhNghiep"] != DBNull.Value
                    ? r["DiaChiDoanhNghiep"].ToString() ?? "" : "";

                bool laDoanhNghiep = loaiKhach == "Khách công ty" || loaiKhach == "Doanh nghiệp" || !string.IsNullOrWhiteSpace(tenDN);

                if (laDoanhNghiep)
                {
                    lblCap_KhachHang.Text = "Doanh nghiệp:";
                    lblInfo_KhachHang.Text = tenDN;
                    lblCap_SDT.Text = "Mã số thuế:";
                    lblInfo_SDT.Text = string.IsNullOrWhiteSpace(mst) ? "—" : mst;
                    lblCap_CCCD.Text = "Người đại diện:";
                    string repName = r["HoTen"] == DBNull.Value ? "—" : r["HoTen"].ToString() ?? "—";
                    string repSdt = r["SDT"] == DBNull.Value ? "" : r["SDT"].ToString() ?? "";
                    lblInfo_CCCD.Text = string.IsNullOrWhiteSpace(repSdt) ? repName : (repName + " (" + repSdt + ")");
                    lblCap_DiaChiDN.Text = "Địa chỉ DN:";
                    lblInfo_DiaChiDN.Text = string.IsNullOrWhiteSpace(diaChiDN) ? "—" : diaChiDN;
                }
                else
                {
                    lblCap_KhachHang.Text = "Khách hàng:";
                    lblInfo_KhachHang.Text = r["HoTen"] == DBNull.Value ? "(chưa có khách đại diện)" : r["HoTen"].ToString();
                    lblCap_SDT.Text = "Số điện thoại:";
                    lblInfo_SDT.Text = r["SDT"] == DBNull.Value ? "—" : r["SDT"].ToString();
                    lblCap_CCCD.Text = "CCCD / Hộ chiếu:";
                    lblInfo_CCCD.Text = r["CCCD"] == DBNull.Value ? "—" : r["CCCD"].ToString();
                    lblCap_DiaChiDN.Text = "Phân loại khách:";
                    lblInfo_DiaChiDN.Text = "Khách lẻ (Cá nhân)";
                }

                lblInfo_DonDatPhong.Text = r["DonDatPhong"].ToString();
                lblInfo_KhuyenMai.Text = r["TenKM"] == DBNull.Value
                    ? "Không áp dụng"
                    : $"Giảm {Convert.ToDecimal(r["PhanTramGiam"]):0.##}% – {r["TenKM"]}";

                Font fDam = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                Font fThuong = new Font("Segoe UI", 9.5F);
                Font fNghieng = new Font("Segoe UI", 9.5F, FontStyle.Italic);
                Color nenMuc = Color.FromArgb(241, 245, 249);
                Color chuMuc = UITheme.TextMain;
                Color nenNhom = UITheme.PrimaryLight;
                Color chuChinh = Color.FromArgb(15, 23, 42);
                Color chuPhu = Color.FromArgb(107, 114, 128);

                int tongDem = 0;
                int soPhong = 0;
                DataTable dtPhong = DatabaseHelper.ExecuteQuery(
                    @"SELECT P.SoPhong, LP.TenLoaiPhong, T.TenTang,
                             PLT.NgayCheckIn, PLT.NgayCheckOut, PLT.DonGiaThucTe, CT.NgayTraDuKien
                      FROM HOADON_CHITIET HC
                      JOIN PHIEULUUTRU PLT ON PLT.MaPhieuLuuTru = HC.MaPhieuLuuTru
                      JOIN PHONG P ON P.MaPhong = PLT.MaPhong
                      JOIN LOAIPHONG LP ON LP.MaLoaiPhong = P.MaLoaiPhong
                      JOIN TANG T ON T.MaTang = P.MaTang
                      LEFT JOIN CHITIETDATPHONG CT ON PLT.MaCTDP = CT.MaCTDP
                      WHERE HC.MaHoaDon = @Ma
                      ORDER BY P.SoPhong",
                    new SqlParameter[] { new SqlParameter("@Ma", maHoaDon) });

                if (dtPhong.Rows.Count > 0)
                    ThemDongBangKe("TIỀN PHÒNG", "", "", "", "", nenMuc, chuMuc, fDam);

                foreach (DataRow rp in dtPhong.Rows)
                {
                    soPhong++;
                    DateTime checkIn = Convert.ToDateTime(rp["NgayCheckIn"]);
                    DateTime checkOut = rp["NgayCheckOut"] == DBNull.Value
                        ? DateTime.Now : Convert.ToDateTime(rp["NgayCheckOut"]);
                    decimal donGia = Convert.ToDecimal(rp["DonGiaThucTe"]);
                    DateTime hanTra = BillingCalculator.HanTra(checkIn, rp["NgayTraDuKien"]);

                    BillingCalculator.KetQuaTinhPhong kq = BillingCalculator.TinhTienPhong(checkIn, checkOut, hanTra, donGia);
                    tongDem += kq.SoDem;

                    ThemDongBangKe(
                        $"Phòng {rp["SoPhong"]} – {rp["TenLoaiPhong"]}",
                        $"{checkIn:dd/MM/yyyy HH:mm}",
                        kq.SoDem + " đêm",
                        donGia.ToString("N0"),
                        (kq.SoDem * donGia).ToString("N0"),
                        Color.White, chuChinh, fThuong);

                    string khoangLuuTru = $"Tầng {rp["TenTang"]} · Nhận phòng {checkIn:dd/MM/yyyy HH:mm} → Trả phòng {checkOut:dd/MM/yyyy HH:mm}";
                    dgvBangKe.Rows[dgvBangKe.Rows.Count - 1].Cells["NoiDung"].ToolTipText = khoangLuuTru;
                    dgvBangKe.Rows[dgvBangKe.Rows.Count - 1].Cells["ThoiGian"].ToolTipText = khoangLuuTru;

                    if (kq.PhuThuQuaGio > 0)
                    {
                        ThemDongBangKe(
                            "Phụ thu quá giờ",
                            $"Trả lúc {checkOut:HH:mm}",
                            kq.PhuThuQuaGio >= donGia ? "100%" : "50%", "", kq.PhuThuQuaGio.ToString("N0"),
                            Color.White, chuChinh, fThuong);
                        dgvBangKe.Rows[dgvBangKe.Rows.Count - 1].Cells["NoiDung"].ToolTipText =
                            $"{BillingCalculator.MoTaPhuThu(kq, donGia)} – quy tắc so với hạn trả: đúng hạn 0%, quá dưới {BillingCalculator.GioNguongPhuThu} giờ 50%, từ {BillingCalculator.GioNguongPhuThu} giờ 100% · thực trả {checkOut:HH:mm}";
                    }
                }

                DataTable dtDV = DatabaseHelper.ExecuteQuery(
                    @"SELECT S.MaDV, D.TenDV, D.DonViTinh, P.SoPhong, S.ThoiGian, S.SoLuong, S.DonGia
                      FROM HOADON_CHITIET HC
                      JOIN SUDUNGDICHVU S ON S.MaPhieuLuuTru = HC.MaPhieuLuuTru
                      JOIN DICHVU D ON D.MaDV = S.MaDV
                      JOIN PHIEULUUTRU PLT ON PLT.MaPhieuLuuTru = S.MaPhieuLuuTru
                      JOIN PHONG P ON P.MaPhong = PLT.MaPhong
                      WHERE HC.MaHoaDon = @Ma
                      ORDER BY D.TenDV, S.ThoiGian",
                    new SqlParameter[] { new SqlParameter("@Ma", maHoaDon) });

                int tongLuot = dtDV.Rows.Count;
                int soLoai = 0;
                var nhomDV = new System.Collections.Generic.List<object[]>();
                int i = 0;
                while (i < dtDV.Rows.Count)
                {
                    int maDV = Convert.ToInt32(dtDV.Rows[i]["MaDV"]);
                    int j = i, tongSL = 0;
                    decimal tongTien = 0;
                    while (j < dtDV.Rows.Count && Convert.ToInt32(dtDV.Rows[j]["MaDV"]) == maDV)
                    {
                        tongSL += Convert.ToInt32(dtDV.Rows[j]["SoLuong"]);
                        tongTien += Convert.ToInt32(dtDV.Rows[j]["SoLuong"]) * Convert.ToDecimal(dtDV.Rows[j]["DonGia"]);
                        j++;
                    }
                    soLoai++;
                    nhomDV.Add(new object[] { dtDV.Rows[i]["TenDV"].ToString() ?? "", dtDV.Rows[i]["DonViTinh"].ToString() ?? "", i, j, tongSL, tongTien });
                    i = j;
                }

                ThemDongBangKe(
                    tongLuot == 0 ? "DỊCH VỤ" : $"DỊCH VỤ ({soLoai} loại, {tongLuot} lượt)",
                    "", "", "", "", nenMuc, chuMuc, fDam);

                if (tongLuot == 0)
                {
                    ThemDongBangKe("Khách chưa sử dụng dịch vụ nào", "", "", "", "0", Color.White, chuPhu, fNghieng);
                }
                else
                {
                    foreach (object[] nhom in nhomDV)
                    {
                        string tenDV = (string)nhom[0];
                        string dvt = (string)nhom[1];
                        int tu = (int)nhom[2], den = (int)nhom[3];
                        int tongSL = (int)nhom[4];
                        decimal tongTien = (decimal)nhom[5];

                        ThemDongBangKe(
                            $"{tenDV}  ({dvt})",
                            $"{den - tu} lượt sử dụng",
                            $"{tongSL} {dvt}",
                            "",
                            tongTien.ToString("N0"),
                            nenNhom, chuChinh, fDam);

                        for (int k = tu; k < den; k++)
                        {
                            int sl = Convert.ToInt32(dtDV.Rows[k]["SoLuong"]);
                            decimal gia = Convert.ToDecimal(dtDV.Rows[k]["DonGia"]);
                            string hauTo = soPhong > 1 ? $" · Phòng {dtDV.Rows[k]["SoPhong"]}" : "";
                            ThemDongBangKe(
                                $"      • Lần {k - tu + 1}{hauTo}",
                                Convert.ToDateTime(dtDV.Rows[k]["ThoiGian"]).ToString("dd/MM/yyyy HH:mm"),
                                $"{sl} {dvt}",
                                gia.ToString("N0"),
                                (sl * gia).ToString("N0"),
                                Color.White, chuPhu, fThuong);
                        }
                    }
                }
                dgvBangKe.ClearSelection();

                decimal tienPhong = Convert.ToDecimal(r["TongTienPhong"]);
                decimal tienDV = Convert.ToDecimal(r["TongTienDV"]);
                decimal tienGiam = Convert.ToDecimal(r["TienGiam"]);
                decimal tienCoc = Convert.ToDecimal(r["TienCocKtn"]);
                decimal tongThanhToan = Convert.ToDecimal(r["TongThanhToan"]);
                decimal daThu = Convert.ToDecimal(r["DaThu"]);
                decimal conLai = tongThanhToan - daThu;

                lblCapTien_Phong.Text = $"Tiền phòng ({tongDem} đêm)";
                lblTien_Phong.Text = tienPhong.ToString("N0") + " đ";
                lblCapTien_DV.Text = $"Tiền dịch vụ ({tongLuot} lượt)";
                lblTien_DV.Text = tienDV.ToString("N0") + " đ";
                lblTien_TamTinh.Text = (tienPhong + tienDV).ToString("N0") + " đ";
                decimal phanTram = r["PhanTramGiam"] == DBNull.Value ? 0 : Convert.ToDecimal(r["PhanTramGiam"]);
                lblCapTien_Giam.Text = phanTram > 0
                    ? $"Giảm giá ({phanTram:0.##}%)"
                    : "Giảm giá";
                lblTien_Giam.Text = (tienGiam > 0 ? "-" : "") + tienGiam.ToString("N0") + " đ";
                lblTien_Giam.ForeColor = tienGiam > 0 ? UITheme.TextMain : UITheme.TextMuted;
                lblTien_Coc.Text = (tienCoc > 0 ? "-" : "") + tienCoc.ToString("N0") + " đ";
                lblTien_Coc.ForeColor = tienCoc > 0 ? UITheme.TextMain : UITheme.TextMuted;
                decimal phatQuaHan = tongThanhToan - (tienPhong + tienDV - tienGiam - tienCoc);
                if (phatQuaHan < 1) phatQuaHan = 0;
                lblTien_Phat.Text = phatQuaHan.ToString("N0") + " đ";
                lblTien_Phat.ForeColor = phatQuaHan > 0 ? UITheme.Danger : UITheme.TextMuted;
                lblTien_Tong.Text = tongThanhToan.ToString("N0") + " đ";
                lblCapTien_DaThu.Text = $"Đã thu ({r["SoLanThu"]} lần)";
                lblTien_DaThu.Text = daThu.ToString("N0") + " đ";
                lblTien_ConLai.Text = conLai.ToString("N0") + " đ";

                dgvThanhToan.DataSource = DatabaseHelper.ExecuteQuery(
                    @"SELECT N'Lần ' + CONVERT(VARCHAR(3), ROW_NUMBER() OVER (ORDER BY T.NgayThanhToan, T.MaThanhToan)) AS [Lần],
                             T.NgayThanhToan AS [Ngày thanh toán],
                             T.PhuongThuc AS [Phương thức],
                             T.SoTien AS [Số tiền],
                             ISNULL(T.MaGiaoDich, '') AS [Mã GD]
                      FROM THANHTOAN T WHERE T.MaHoaDon = @Ma
                      ORDER BY T.NgayThanhToan, T.MaThanhToan",
                    new SqlParameter[] { new SqlParameter("@Ma", maHoaDon) });

                if (dgvThanhToan.Columns["Lần"] != null)
                {
                    dgvThanhToan.Columns["Lần"].FillWeight = 15;
                    dgvThanhToan.Columns["Lần"].DefaultCellStyle.ForeColor = UITheme.Primary;
                }
                if (dgvThanhToan.Columns["Ngày thanh toán"] != null)
                {
                    dgvThanhToan.Columns["Ngày thanh toán"].FillWeight = 30;
                    dgvThanhToan.Columns["Ngày thanh toán"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvThanhToan.Columns["Phương thức"] != null) dgvThanhToan.Columns["Phương thức"].FillWeight = 32;
                if (dgvThanhToan.Columns["Số tiền"] != null)
                {
                    dgvThanhToan.Columns["Số tiền"].FillWeight = 23;
                    dgvThanhToan.Columns["Số tiền"].DefaultCellStyle.Format = "N0";
                    dgvThanhToan.Columns["Số tiền"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvThanhToan.Columns["Mã GD"] != null)
                {
                    dgvThanhToan.Columns["Mã GD"].Visible = false;
                    foreach (DataGridViewRow dong in dgvThanhToan.Rows)
                    {
                        string maGd = dong.Cells["Mã GD"].Value?.ToString() ?? "";
                        if (maGd.Length > 0)
                            dong.Cells["Phương thức"].ToolTipText = "Mã giao dịch: " + maGd;
                    }
                }
                dgvThanhToan.ClearSelection();
                dgvThanhToan.CurrentCell = null;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được chi tiết hóa đơn: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void ThemDongBangKe(string noiDung, string thoiGian, string soLuong, string donGia, string thanhTien,
                                    Color nenMau, Color mauChu, Font font)
        {
            int idx = dgvBangKe.Rows.Add(noiDung, thoiGian, soLuong, donGia, thanhTien);
            DataGridViewRow row = dgvBangKe.Rows[idx];
            row.DefaultCellStyle.BackColor = nenMau;
            row.DefaultCellStyle.ForeColor = mauChu;
            row.DefaultCellStyle.Font = font;
            row.DefaultCellStyle.SelectionBackColor = nenMau;
            row.DefaultCellStyle.SelectionForeColor = mauChu;
        }
    }
}
