using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmChiTietDatPhong : Form
    {
        private readonly int maDatPhong;

        public FrmChiTietDatPhong(int maDatPhong)
        {
            this.maDatPhong = maDatPhong;
            InitializeComponent();
            UITheme.ApplyTitleBar(this);
            Text = $"Chi tiết đơn đặt phòng #{maDatPhong}";
            lblTieuDe.Text = $"CHI TIẾT ĐƠN ĐẶT PHÒNG #{maDatPhong}";
            NapDuLieu();
        }

        private void BtnInPhieu_Click(object? sender, EventArgs e) => new CheckInSlipPrinter(maDatPhong).Print();

        private void BtnGiaHan_Click(object? sender, EventArgs e)
        {
            using FrmGiaHanPhong frm = new FrmGiaHanPhong(maDatPhong);
            if (frm.ShowDialog() == DialogResult.OK)
                NapDuLieu();
        }

        private void BtnDong_Click(object? sender, EventArgs e) => Close();

        private void NapDuLieu()
        {
            try
            {
                string sqlDP = @"SELECT 
                                    DP.MaDatPhong,
                                    DP.NgayDat,
                                    DP.TienCoc,
                                    DP.TrangThai AS TrangThaiDon,
                                    DP.GhiChu,
                                    NV.HoTen AS TenNhanVienDat,
                                    KH.MaKH,
                                    KH.HoTen AS TenKhachHang,
                                    KH.GioiTinh,
                                    KH.CCCD,
                                    KH.SDT,
                                    KH.Email,
                                    KH.QuocTich,
                                    KH.LoaiKhach,
                                    KH.TenDoanhNghiep,
                                    KH.MaSoThue,
                                    KH.DiaChiDoanhNghiep
                                FROM DATPHONG DP
                                JOIN KHACHANG KH ON DP.MaKH = KH.MaKH
                                JOIN NHANVIEN NV ON DP.MaNV = NV.MaNV
                                WHERE DP.MaDatPhong = @MaDatPhong";

                DataTable dtDP = DatabaseHelper.ExecuteQuery(sqlDP, new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) });
                if (dtDP.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy thông tin đơn đặt phòng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                DataRow rDP = dtDP.Rows[0];

                lblTrai_MaDon.Text = $"#{maDatPhong}";
                lblTrai_KhachHang.Text = rDP["TenKhachHang"]?.ToString() ?? "—";
                lblTrai_SDT.Text = rDP["SDT"]?.ToString() ?? "—";
                lblTrai_CCCD.Text = rDP["CCCD"]?.ToString() ?? "—";

                string gioiTinh = rDP["GioiTinh"]?.ToString() ?? "—";
                string quocTich = string.IsNullOrWhiteSpace(rDP["QuocTich"]?.ToString()) ? "Việt Nam" : rDP["QuocTich"].ToString()!;
                lblTrai_QuocTichGioiTinh.Text = $"{gioiTinh}  •  {quocTich}";

                lblTrai_Email.Text = string.IsNullOrWhiteSpace(rDP["Email"]?.ToString()) ? "—" : rDP["Email"].ToString()!;

                string loaiKhach = rDP["LoaiKhach"]?.ToString() ?? "Khách lẻ";
                string tenDN = rDP["TenDoanhNghiep"]?.ToString() ?? "";
                string mst = rDP["MaSoThue"]?.ToString() ?? "";
                string diaChiDN = rDP["DiaChiDoanhNghiep"]?.ToString() ?? "";

                lblTrai_LoaiKhach.Text = loaiKhach == "Khách công ty" ? "Khách công ty" : "Khách lẻ";
                lblTrai_DoanhNghiep.Text = string.IsNullOrWhiteSpace(tenDN) ? "—" : tenDN;
                lblTrai_MST.Text = string.IsNullOrWhiteSpace(mst) ? "—" : mst;
                lblTrai_DiaChiDN.Text = string.IsNullOrWhiteSpace(diaChiDN) ? "—" : diaChiDN;

                lblTrai_NhanVien.Text = rDP["TenNhanVienDat"]?.ToString() ?? "—";

                string sqlCT = @"SELECT 
                                    CTDP.MaCTDP,
                                    CTDP.MaLoaiPhong,
                                    LP.TenLoaiPhong,
                                    LP.SoNguoiToiDa,
                                    CTDP.MaPhong,
                                    P.SoPhong,
                                    T.TenTang,
                                    CTDP.NgayNhanDuKien,
                                    CTDP.NgayTraDuKien,
                                    CTDP.DonGiaDat
                                FROM CHITIETDATPHONG CTDP
                                JOIN LOAIPHONG LP ON CTDP.MaLoaiPhong = LP.MaLoaiPhong
                                LEFT JOIN PHONG P ON CTDP.MaPhong = P.MaPhong
                                LEFT JOIN TANG T ON P.MaTang = T.MaTang
                                WHERE CTDP.MaDatPhong = @MaDatPhong";

                DataTable dtCT = DatabaseHelper.ExecuteQuery(sqlCT, new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) });

                decimal donGia = 0;
                int soNguoiToiDa = 2;
                DateTime ngayNhan = DateTime.Now;
                DateTime ngayTra = DateTime.Now.AddDays(1);

                if (dtCT.Rows.Count > 0)
                {
                    DataRow rCT = dtCT.Rows[0];
                    lblTrai_LoaiPhong.Text = rCT["TenLoaiPhong"]?.ToString() ?? "—";

                    string soP = rCT["SoPhong"]?.ToString() ?? "";
                    string tenTang = rCT["TenTang"]?.ToString() ?? "";
                    if (!string.IsNullOrWhiteSpace(soP))
                    {
                        lblTrai_Phong.Text = string.IsNullOrWhiteSpace(tenTang) ? $"Phòng {soP}" : $"Phòng {soP} ({tenTang})";
                        lblTrai_Phong.ForeColor = UITheme.PrimaryDark;
                    }
                    else
                    {
                        lblTrai_Phong.Text = "Chưa xếp phòng cụ thể (Xếp khi check-in)";
                        lblTrai_Phong.ForeColor = UITheme.Amber;
                    }

                    if (rCT["DonGiaDat"] != DBNull.Value) donGia = Convert.ToDecimal(rCT["DonGiaDat"]);
                    if (rCT["SoNguoiToiDa"] != DBNull.Value) soNguoiToiDa = Convert.ToInt32(rCT["SoNguoiToiDa"]);
                    if (rCT["NgayNhanDuKien"] != DBNull.Value) ngayNhan = Convert.ToDateTime(rCT["NgayNhanDuKien"]);
                    if (rCT["NgayTraDuKien"] != DBNull.Value) ngayTra = Convert.ToDateTime(rCT["NgayTraDuKien"]);
                }
                else
                {
                    lblTrai_LoaiPhong.Text = "—";
                    lblTrai_Phong.Text = "—";
                }

                string trangThaiDon = rDP["TrangThaiDon"]?.ToString() ?? "Chờ xác nhận";
                lblPhai_TrangThai.Text = trangThaiDon;
                switch (trangThaiDon)
                {
                    case "Đã xác nhận":
                        lblPhai_TrangThai.ForeColor = UITheme.PrimaryDark;
                        lblPhai_TrangThai.BackColor = Color.FromArgb(239, 246, 255);
                        break;
                    case "Hoàn thành":
                        lblPhai_TrangThai.ForeColor = Color.FromArgb(109, 40, 217);
                        lblPhai_TrangThai.BackColor = Color.FromArgb(245, 243, 255);
                        break;
                    case "Đã hủy":
                        lblPhai_TrangThai.ForeColor = UITheme.Danger;
                        lblPhai_TrangThai.BackColor = Color.FromArgb(254, 242, 242);
                        break;
                    default:
                        lblPhai_TrangThai.ForeColor = UITheme.Amber;
                        lblPhai_TrangThai.BackColor = Color.FromArgb(254, 252, 232);
                        break;
                }

                DateTime ngayDat = rDP["NgayDat"] != DBNull.Value ? Convert.ToDateTime(rDP["NgayDat"]) : DateTime.Now;
                lblPhai_NgayDat.Text = ngayDat.ToString("dd/MM/yyyy  HH:mm");
                lblPhai_NgayNhan.Text = ngayNhan.ToString("dd/MM/yyyy  HH:mm");
                lblPhai_NgayTra.Text = ngayTra.ToString("dd/MM/yyyy  HH:mm");

                int soDem = Math.Max(1, (int)Math.Ceiling((ngayTra.Date - ngayNhan.Date).TotalDays));
                lblPhai_SoDem.Text = $"{soDem} đêm ({Math.Max(1, dtCT.Rows.Count)} phòng)";
                lblPhai_SucChua.Text = $"{soNguoiToiDa} người lớn / phòng";

                decimal tamTinh = 0;
                foreach (DataRow rCT in dtCT.Rows)
                {
                    decimal giaPhong = rCT["DonGiaDat"] != DBNull.Value ? Convert.ToDecimal(rCT["DonGiaDat"]) : 0;
                    DateTime nn = rCT["NgayNhanDuKien"] != DBNull.Value ? Convert.ToDateTime(rCT["NgayNhanDuKien"]) : ngayNhan;
                    DateTime nt = rCT["NgayTraDuKien"] != DBNull.Value ? Convert.ToDateTime(rCT["NgayTraDuKien"]) : ngayTra;
                    tamTinh += giaPhong * Math.Max(1, (int)Math.Ceiling((nt.Date - nn.Date).TotalDays));
                }
                decimal tienCoc = rDP["TienCoc"] != DBNull.Value ? Convert.ToDecimal(rDP["TienCoc"]) : 0;
                decimal conLai = Math.Max(0, tamTinh - tienCoc);

                lblPhai_DonGia.Text = $"{donGia:N0} đ / ngày";
                lblPhai_TamTinh.Text = $"{tamTinh:N0} đ";

                if (tienCoc > 0)
                {
                    lblPhai_TienCoc.Text = $"{tienCoc:N0} đ  (Đã đặt cọc)";
                    lblPhai_TienCoc.ForeColor = Color.FromArgb(21, 128, 61);
                }
                else
                {
                    lblPhai_TienCoc.Text = "0 đ  (Chưa thu cọc)";
                    lblPhai_TienCoc.ForeColor = UITheme.TextMuted;
                }

                lblPhai_ConLai.Text = $"{conLai:N0} đ";

                string ghiChu = rDP["GhiChu"]?.ToString() ?? "";
                string kenh = "Trực tiếp tại quầy / Hotline";
                if (ghiChu.Contains("OTA", StringComparison.OrdinalIgnoreCase)) kenh = "OTA / Đại lý du lịch trực tuyến";
                else if (ghiChu.Contains("Zalo", StringComparison.OrdinalIgnoreCase)) kenh = "Zalo Khách sạn";
                else if (ghiChu.Contains("Facebook", StringComparison.OrdinalIgnoreCase) || ghiChu.Contains("FB", StringComparison.OrdinalIgnoreCase)) kenh = "Facebook Fanpage";
                else if (ghiChu.Contains("Website", StringComparison.OrdinalIgnoreCase)) kenh = "Website đặt phòng";
                lblPhai_NguonDat.Text = kenh;

                lblPhai_GhiChu.Text = string.IsNullOrWhiteSpace(ghiChu) ? "Không có ghi chú đặc biệt" : ghiChu;

                string sqlPLT = @"SELECT TOP 1 
                                    PLT.MaPhieuLuuTru,
                                    PLT.NgayCheckIn,
                                    PLT.NgayCheckOut,
                                    PLT.TrangThai,
                                    PLT.SoKhachO,
                                    PLT.GhiChu,
                                    P.SoPhong,
                                    NVCI.HoTen AS TenNhanVienCheckIn
                                FROM PHIEULUUTRU PLT
                                JOIN CHITIETDATPHONG CTDP ON PLT.MaCTDP = CTDP.MaCTDP
                                LEFT JOIN PHONG P ON CTDP.MaPhong = P.MaPhong
                                LEFT JOIN NHANVIEN NVCI ON PLT.MaNVCheckIn = NVCI.MaNV
                                WHERE CTDP.MaDatPhong = @MaDatPhong";

                DataTable dtPLT = DatabaseHelper.ExecuteQuery(sqlPLT, new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) });
                if (dtPLT.Rows.Count > 0)
                {
                    DataRow rPLT = dtPLT.Rows[0];
                    string tt = rPLT["TrangThai"]?.ToString() ?? "Đang lưu trú";
                    string maPLT = rPLT["MaPhieuLuuTru"]?.ToString() ?? "";
                    string phong = rPLT["SoPhong"]?.ToString() ?? "";
                    string soKhach = rPLT["SoKhachO"]?.ToString() ?? "1";
                    lblPhai_LuuTru.Text = $"{tt} (Phiếu #{maPLT} • Phòng {phong} • {soKhach} người lớn)";
                    lblPhai_LuuTru.ForeColor = tt == "Đang lưu trú" ? Color.FromArgb(21, 128, 61) : UITheme.TextMain;

                    string ghiChuLuuTru = rPLT["GhiChu"]?.ToString() ?? "";
                    if (!string.IsNullOrWhiteSpace(ghiChuLuuTru))
                    {
                        lblPhai_GhiChu.Text = "Khách đi cùng: " + ghiChuLuuTru
                            + (string.IsNullOrWhiteSpace(ghiChu) ? "" : "\r\n" + ghiChu);
                    }

                    btnGiaHan.Visible = (tt == "Đang lưu trú");
                }
                else
                {
                    lblPhai_LuuTru.Text = "Chưa làm thủ tục nhận phòng (Check-in)";
                    lblPhai_LuuTru.ForeColor = UITheme.Amber;
                    btnGiaHan.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết đơn đặt phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
