using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmGiaHanPhong : Form
    {
        private int maPhong = 0;
        private string soPhong = "";

        private int maCTDP = 0;
        private int maDatPhong = 0;
        private int maPhieuLuuTru = 0;
        private string tenKhachHang = "";
        private string sdt = "";
        private string cccd = "";
        private string tenLoaiPhong = "";
        private decimal donGia = 0;
        private DateTime ngayCheckIn = DateTime.Now;
        private DateTime ngayDiCu = DateTime.Now;

        public FrmGiaHanPhong(string maPhongStr, string soPhong)
        {
            int.TryParse(maPhongStr, out this.maPhong);
            this.soPhong = soPhong ?? "";

            InitializeComponent();
            UITheme.ApplyTitleBar(this);
            Text = string.IsNullOrEmpty(this.soPhong) ? "Gia hạn lưu trú" : $"Gia hạn lưu trú - Phòng {this.soPhong}";
            lblTieuDe.Text = string.IsNullOrEmpty(this.soPhong) ? "GIA HẠN LƯU TRÚ" : $"GIA HẠN LƯU TRÚ — PHÒNG {this.soPhong}";
            LoadStayDataByRoom();
        }

        public FrmGiaHanPhong(int maDatPhong)
        {
            this.maDatPhong = maDatPhong;
            this.soPhong = "";

            InitializeComponent();
            UITheme.ApplyTitleBar(this);
            LoadStayDataByBooking();
        }

        private void BtnCong1_Click(object? sender, EventArgs e) => CongNgay(1);
        private void BtnCong2_Click(object? sender, EventArgs e) => CongNgay(2);
        private void BtnCong3_Click(object? sender, EventArgs e) => CongNgay(3);
        private void BtnHuy_Click(object? sender, EventArgs e) => Close();

        private void CongNgay(int soNgay)
        {
            DateTime target = ngayDiCu.AddDays(soNgay);
            if (target > dtpNgayTraMoi.MaxDate) target = dtpNgayTraMoi.MaxDate;
            if (target < dtpNgayTraMoi.MinDate) target = dtpNgayTraMoi.MinDate;
            dtpNgayTraMoi.Value = target;
        }

        private void LoadStayDataByRoom()
        {
            if (maPhong <= 0) return;

            try
            {
                string sql = @"
                    SELECT TOP 1 
                        PLT.MaPhieuLuuTru,
                        PLT.MaCTDP,
                        CTDP.MaDatPhong,
                        P.MaPhong,
                        P.SoPhong,
                        LP.TenLoaiPhong,
                        ISNULL(KH.HoTen, ISNULL(KH2.HoTen, N'Khách lưu trú')) AS TenKhachHang,
                        ISNULL(KH.SDT, KH2.SDT) AS SDT,
                        ISNULL(KH.CCCD, KH2.CCCD) AS CCCD,
                        PLT.NgayCheckIn,
                        ISNULL(CTDP.NgayTraDuKien, DATEADD(day, 1, PLT.NgayCheckIn)) AS NgayTraDuKien,
                        ISNULL(PLT.DonGiaThucTe, CTDP.DonGiaDat) AS DonGia
                    FROM PHIEULUUTRU PLT
                    JOIN PHONG P ON PLT.MaPhong = P.MaPhong
                    JOIN LOAIPHONG LP ON P.MaLoaiPhong = LP.MaLoaiPhong
                    LEFT JOIN CHITIETDATPHONG CTDP ON PLT.MaCTDP = CTDP.MaCTDP
                    LEFT JOIN DATPHONG DP ON CTDP.MaDatPhong = DP.MaDatPhong
                    LEFT JOIN KHACHANG KH ON DP.MaKH = KH.MaKH
                    LEFT JOIN KHACHLUUTRU KLT ON PLT.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                    LEFT JOIN KHACHANG KH2 ON KLT.MaKH = KH2.MaKH
                    WHERE PLT.MaPhong = @MaPhong 
                      AND (PLT.TrangThai = N'Đang lưu trú' OR PLT.TrangThai NOT LIKE N'%check-out%')
                    ORDER BY PLT.MaPhieuLuuTru DESC";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter[] { new SqlParameter("@MaPhong", maPhong) });
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show($"Phòng {soPhong} hiện không có phiếu lưu trú nào đang hoạt động!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    BeginInvoke(new Action(Close));
                    return;
                }

                PopulateData(dt.Rows[0]);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin lưu trú: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BeginInvoke(new Action(Close));
            }
        }

        private void LoadStayDataByBooking()
        {
            if (maDatPhong <= 0) return;

            try
            {
                string sql = @"
                    SELECT TOP 1 
                        PLT.MaPhieuLuuTru,
                        PLT.MaCTDP,
                        CTDP.MaDatPhong,
                        P.MaPhong,
                        P.SoPhong,
                        LP.TenLoaiPhong,
                        ISNULL(KH.HoTen, ISNULL(KH2.HoTen, N'Khách lưu trú')) AS TenKhachHang,
                        ISNULL(KH.SDT, KH2.SDT) AS SDT,
                        ISNULL(KH.CCCD, KH2.CCCD) AS CCCD,
                        PLT.NgayCheckIn,
                        ISNULL(CTDP.NgayTraDuKien, DATEADD(day, 1, PLT.NgayCheckIn)) AS NgayTraDuKien,
                        ISNULL(PLT.DonGiaThucTe, CTDP.DonGiaDat) AS DonGia
                    FROM PHIEULUUTRU PLT
                    JOIN PHONG P ON PLT.MaPhong = P.MaPhong
                    JOIN LOAIPHONG LP ON P.MaLoaiPhong = LP.MaLoaiPhong
                    JOIN CHITIETDATPHONG CTDP ON PLT.MaCTDP = CTDP.MaCTDP
                    JOIN DATPHONG DP ON CTDP.MaDatPhong = DP.MaDatPhong
                    LEFT JOIN KHACHANG KH ON DP.MaKH = KH.MaKH
                    LEFT JOIN KHACHLUUTRU KLT ON PLT.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                    LEFT JOIN KHACHANG KH2 ON KLT.MaKH = KH2.MaKH
                    WHERE CTDP.MaDatPhong = @MaDatPhong 
                      AND (PLT.TrangThai = N'Đang lưu trú' OR PLT.TrangThai NOT LIKE N'%check-out%')
                    ORDER BY PLT.MaPhieuLuuTru DESC";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) });
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Đơn đặt phòng này hiện không có phiếu lưu trú nào đang hoạt động!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    BeginInvoke(new Action(Close));
                    return;
                }

                PopulateData(dt.Rows[0]);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin đơn đặt phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BeginInvoke(new Action(Close));
            }
        }

        private void PopulateData(DataRow r)
        {
            maCTDP = Convert.ToInt32(r["MaCTDP"]);
            maDatPhong = Convert.ToInt32(r["MaDatPhong"]);
            maPhieuLuuTru = Convert.ToInt32(r["MaPhieuLuuTru"]);
            maPhong = Convert.ToInt32(r["MaPhong"]);
            soPhong = r["SoPhong"]?.ToString() ?? soPhong;
            tenKhachHang = r["TenKhachHang"]?.ToString() ?? "—";
            sdt = r["SDT"]?.ToString() ?? "—";
            cccd = r["CCCD"]?.ToString() ?? "—";
            tenLoaiPhong = r["TenLoaiPhong"]?.ToString() ?? "—";
            donGia = r["DonGia"] != DBNull.Value ? Convert.ToDecimal(r["DonGia"]) : 0;
            ngayCheckIn = Convert.ToDateTime(r["NgayCheckIn"]);
            ngayDiCu = Convert.ToDateTime(r["NgayTraDuKien"]);

            Text = $"Gia hạn lưu trú - Phòng {soPhong}";
            lblTieuDe.Text = $"GIA HẠN LƯU TRÚ — PHÒNG {soPhong}";

            txtKhach.Text = tenKhachHang.ToUpperInvariant();
            txtSDT.Text = sdt;
            txtPhong.Text = $"Phòng {soPhong}";
            txtHangPhong.Text = $"{tenLoaiPhong} ({donGia:N0} đ/ngày)";
            txtMaDon.Text = $"Đơn #{maDatPhong}  •  Phiếu #{maPhieuLuuTru}";
            txtCCCD.Text = cccd;
            txtNgayNhan.Text = ngayCheckIn.ToString("dd/MM/yyyy HH:mm");
            txtHanTraCu.Text = ngayDiCu.ToString("dd/MM/yyyy HH:mm");

            dtpNgayTraMoi.MinDate = ngayDiCu;
            dtpNgayTraMoi.Value = ngayDiCu.AddDays(1).Date.Add(BillingCalculator.GioTraChuan);
            DtpNgayTraMoi_ValueChanged(this, EventArgs.Empty);
        }

        private void DtpNgayTraMoi_ValueChanged(object? sender, EventArgs e)
        {
            DateTime ngayMoi = dtpNgayTraMoi.Value;
            if (ngayMoi <= ngayDiCu)
            {
                lblSoDemThemVal.Text = "Ngày không hợp lệ";
                lblSoDemThemVal.ForeColor = Color.FromArgb(217, 119, 6);
                lblTienPhatSinhVal.Text = "0 VNĐ";
                btnXacNhan.Enabled = false;
                return;
            }

            btnXacNhan.Enabled = true;

            TimeSpan diffMoi = ngayMoi.Date - ngayDiCu.Date;
            int soDemThem = (int)Math.Max(1, Math.Ceiling(diffMoi.TotalDays));
            decimal tienPhatSinh = soDemThem * donGia;

            lblSoDemThemVal.Text = $"+{soDemThem} đêm (đến {ngayMoi:dd/MM/yyyy})";
            lblSoDemThemVal.ForeColor = Color.FromArgb(21, 128, 61);

            lblTienPhatSinhVal.Text = $"+{tienPhatSinh:N0} VNĐ";
            lblTienPhatSinhVal.ForeColor = Color.FromArgb(37, 99, 235);
        }

        private void BtnXacNhan_Click(object? sender, EventArgs e)
        {
            DateTime ngayGiaHanMoi = dtpNgayTraMoi.Value;

            if (ngayGiaHanMoi <= ngayDiCu)
            {
                MessageBox.Show("Ngày giờ trả phòng mới phải lớn hơn ngày dự kiến đi cũ!", "Thời gian không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sqlCheckConflict = @"
                    SELECT TOP 1 
                        DP.MaDatPhong,
                        KH.HoTen AS TenKhachB,
                        KH.SDT AS SdtKhachB,
                        CTDP.NgayNhanDuKien,
                        CTDP.NgayTraDuKien,
                        DP.TrangThai
                    FROM CHITIETDATPHONG CTDP
                    JOIN DATPHONG DP ON CTDP.MaDatPhong = DP.MaDatPhong
                    LEFT JOIN KHACHANG KH ON DP.MaKH = KH.MaKH
                    WHERE CTDP.MaPhong = @MaPhong
                      AND CTDP.MaCTDP != @MaCTDP
                      AND DP.MaDatPhong != @MaDatPhong
                      AND DP.TrangThai NOT IN (N'Đã hủy', N'Hoàn thành', N'No-show')
                      AND CTDP.NgayNhanDuKien < @NgayGiaHanMoi
                      AND CTDP.NgayTraDuKien > @NgayDiCu
                    ORDER BY CTDP.NgayNhanDuKien ASC";

                SqlParameter[] pars = new SqlParameter[]
                {
                    new SqlParameter("@MaPhong", maPhong),
                    new SqlParameter("@MaCTDP", maCTDP),
                    new SqlParameter("@MaDatPhong", maDatPhong),
                    new SqlParameter("@NgayGiaHanMoi", ngayGiaHanMoi),
                    new SqlParameter("@NgayDiCu", ngayDiCu)
                };

                DataTable dtConflict = DatabaseHelper.ExecuteQuery(sqlCheckConflict, pars);

                if (dtConflict.Rows.Count > 0)
                {
                    DataRow rowB = dtConflict.Rows[0];
                    string tenKhachB = rowB["TenKhachB"]?.ToString() ?? "Khách đặt trước";
                    string sdtKhachB = rowB["SdtKhachB"]?.ToString() ?? "—";
                    DateTime ngayNhanB = Convert.ToDateTime(rowB["NgayNhanDuKien"]);
                    int maDPB = Convert.ToInt32(rowB["MaDatPhong"]);

                    string msg = $"KHÔNG THỂ GIA HẠN PHÒNG {soPhong}!\n\n" +
                                 $"Phòng này đã có khách khác đặt trước:\n" +
                                 $"• Khách đặt: {tenKhachB} (SĐT: {sdtKhachB})\n" +
                                 $"• Mã đơn đặt: #{maDPB}\n" +
                                 $"• Ngày nhận phòng dự kiến: {ngayNhanB:dd/MM/yyyy HH:mm}\n\n" +
                                 $"Hướng xử lý: Lễ tân vui lòng hướng dẫn khách chuyển sang phòng khác còn trống cho quãng thời gian gia hạn!";

                    MessageBox.Show(msg, "Cảnh báo trùng lịch phòng (Overbooking)", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                TimeSpan diffMoi = ngayGiaHanMoi.Date - ngayDiCu.Date;
                int soDemThem = (int)Math.Max(1, Math.Ceiling(diffMoi.TotalDays));
                decimal tienPhatSinh = soDemThem * donGia;

                DialogResult dr = MessageBox.Show(
                    $"Xác nhận gia hạn phòng {soPhong}?\n\n" +
                    $"• Khách hàng: {tenKhachHang}\n" +
                    $"• Hạn trả mới: {ngayGiaHanMoi:dd/MM/yyyy HH:mm} (+{soDemThem} đêm)\n" +
                    $"• Tiền phòng phát sinh: +{tienPhatSinh:N0} VNĐ\n\n" +
                    $"Hệ thống sẽ cập nhật ngày dự kiến trả phòng cho khách.",
                    "Xác nhận gia hạn lưu trú",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dr != DialogResult.Yes) return;

                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using var tran = conn.BeginTransaction();
                    try
                    {
                        using (var cmdChkLai = DatabaseHelper.CreateCommand(conn, tran, sqlCheckConflict, pars))
                        {
                            object? xungDot = cmdChkLai.ExecuteScalar();
                            if (xungDot != null && xungDot != DBNull.Value)
                                throw new Exception(
                                    "Phòng vừa có đơn đặt trước mới xung đột với khoảng thời gian gia hạn. Vui lòng tải lại và thử lại!");
                        }

                        string sqlUpdateCTDP = @"
                            UPDATE CHITIETDATPHONG 
                            SET NgayTraDuKien = @NgayTraMoi
                            WHERE MaCTDP = @MaCTDP";

                        using (var cmd = new SqlCommand(sqlUpdateCTDP, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@NgayTraMoi", ngayGiaHanMoi);
                            cmd.Parameters.AddWithValue("@MaCTDP", maCTDP);
                            cmd.ExecuteNonQuery();
                        }

                        string logGiaHan = $"[Gia hạn lúc {DateTime.Now:dd/MM/yyyy HH:mm}] Phòng {soPhong} gia hạn đến {ngayGiaHanMoi:dd/MM/yyyy HH:mm} (cũ: {ngayDiCu:dd/MM/yyyy HH:mm})";
                        using (var cmd = new SqlCommand(
                            "UPDATE DATPHONG SET GhiChu = LEFT(ISNULL(GhiChu, N''), 130) + CHAR(13) + CHAR(10) + @LogGiaHan WHERE MaDatPhong = @MaDatPhong",
                            conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@LogGiaHan", logGiaHan);
                            cmd.Parameters.AddWithValue("@MaDatPhong", maDatPhong);
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }

                try
                {
                    AuditLog.Ghi("Gia hạn phòng", $"Phòng {soPhong} (Đơn #{maDatPhong}, Phiếu #{maPhieuLuuTru}) được gia hạn từ {ngayDiCu:dd/MM/yyyy HH:mm} đến {ngayGiaHanMoi:dd/MM/yyyy HH:mm}");
                }
                catch { }

                MessageBox.Show(
                    $"Gia hạn phòng {soPhong} thành công!\n\nThời hạn trả phòng mới: {ngayGiaHanMoi:dd/MM/yyyy HH:mm}",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu gia hạn phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
