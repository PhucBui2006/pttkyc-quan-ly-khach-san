using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public class InvoicePrinter
    {
        private static readonly float[] TyLeCotPhong = { 0.24f, 0.17f, 0.17f, 0.09f, 0.15f, 0.18f };
        private static readonly float[] TyLeCotDichVu = { 0.34f, 0.12f, 0.14f, 0.17f, 0.23f };
        private static readonly float[] TyLeCotThanhToan = { 0.12f, 0.31f, 0.27f, 0.30f };

        private const int KieuTieuDeMuc = 0;
        private const int KieuDauBangPhong = 1;
        private const int KieuDongPhong = 2;
        private const int KieuDauBangDichVu = 3;
        private const int KieuDongDichVu = 4;
        private const int KieuGhiChu = 5;
        private const int KieuDongTien = 6;
        private const int KieuDauBangThanhToan = 7;
        private const int KieuDongThanhToan = 8;
        private const int KieuChuKy = 9;
        private const int KieuCamOn = 10;

        private class DongIn
        {
            public int Kieu;
            public string[] O = Array.Empty<string>();
            public bool Dam;
        }

        private readonly string maHoaDon;
        private DataTable dtInvoiceInfo;
        private DataTable dtPhong;
        private DataTable dtDichVu;
        private DataTable dtThanhToan;
        private readonly List<DongIn> dongIn = new List<DongIn>();
        private int chiSoDong;
        private int soTrongNgay;

        public InvoicePrinter(string maHD)
        {
            this.maHoaDon = maHD;
            LoadInvoiceData();
            DungNoiDungHoaDon();
        }

        private void LoadInvoiceData()
        {
            string query = @"SELECT H.MaHoaDon,
                                 (SELECT COUNT(*) FROM HOADON H2
                                   WHERE CAST(H2.NgayLap AS DATE) = CAST(H.NgayLap AS DATE)
                                     AND H2.MaHoaDon <= H.MaHoaDon) AS SoTrongNgay,
                                 (SELECT STRING_AGG(P.SoPhong, ', ')
                                    FROM HOADON_CHITIET HC
                                    JOIN PHIEULUUTRU PLT2 ON HC.MaPhieuLuuTru = PLT2.MaPhieuLuuTru
                                    JOIN PHONG P ON PLT2.MaPhong = P.MaPhong
                                   WHERE HC.MaHoaDon = H.MaHoaDon) AS SoPhong,
                                 (SELECT TOP 1 KH.HoTen
                                    FROM HOADON_CHITIET HC
                                    JOIN PHIEULUUTRU PLT3 ON HC.MaPhieuLuuTru = PLT3.MaPhieuLuuTru
                                    JOIN KHACHLUUTRU KLT ON PLT3.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                    JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH
                                   WHERE HC.MaHoaDon = H.MaHoaDon) AS TenKHACHANG,
                                 (SELECT TOP 1 KH.SDT
                                    FROM HOADON_CHITIET HC
                                    JOIN PHIEULUUTRU PLT4 ON HC.MaPhieuLuuTru = PLT4.MaPhieuLuuTru
                                    JOIN KHACHLUUTRU KLT ON PLT4.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                    JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH
                                   WHERE HC.MaHoaDon = H.MaHoaDon) AS SoDienThoai,
                                 (SELECT TOP 1 KH.CCCD
                                    FROM HOADON_CHITIET HC
                                    JOIN PHIEULUUTRU PLT5 ON HC.MaPhieuLuuTru = PLT5.MaPhieuLuuTru
                                    JOIN KHACHLUUTRU KLT ON PLT5.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                    JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH
                                   WHERE HC.MaHoaDon = H.MaHoaDon) AS CCCD,
                                  (SELECT TOP 1 ISNULL(KH.LoaiKhach, N'Khách lẻ')
                                     FROM HOADON_CHITIET HC
                                     JOIN PHIEULUUTRU PLT6 ON HC.MaPhieuLuuTru = PLT6.MaPhieuLuuTru
                                     JOIN KHACHLUUTRU KLT ON PLT6.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                     JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH
                                    WHERE HC.MaHoaDon = H.MaHoaDon) AS LoaiKhach,
                                  (SELECT TOP 1 ISNULL(KH.TenDoanhNghiep, N'')
                                     FROM HOADON_CHITIET HC
                                     JOIN PHIEULUUTRU PLT7 ON HC.MaPhieuLuuTru = PLT7.MaPhieuLuuTru
                                     JOIN KHACHLUUTRU KLT ON PLT7.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                     JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH
                                    WHERE HC.MaHoaDon = H.MaHoaDon) AS TenDoanhNghiep,
                                  (SELECT TOP 1 ISNULL(KH.MaSoThue, N'')
                                     FROM HOADON_CHITIET HC
                                     JOIN PHIEULUUTRU PLT8 ON HC.MaPhieuLuuTru = PLT8.MaPhieuLuuTru
                                     JOIN KHACHLUUTRU KLT ON PLT8.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                     JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH
                                    WHERE HC.MaHoaDon = H.MaHoaDon) AS MaSoThue,
                                  (SELECT TOP 1 ISNULL(KH.DiaChiDoanhNghiep, N'')
                                     FROM HOADON_CHITIET HC
                                     JOIN PHIEULUUTRU PLT9 ON HC.MaPhieuLuuTru = PLT9.MaPhieuLuuTru
                                     JOIN KHACHLUUTRU KLT ON PLT9.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                     JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH
                                    WHERE HC.MaHoaDon = H.MaHoaDon) AS DiaChiDoanhNghiep,
                                 NV.HoTen AS TenNhanVien,
                                 H.NgayLap, H.TongTienPhong, H.TongTienDV, H.TienGiam, H.TienCocKtn,
                                 H.TongThanhToan, H.TrangThai,
                                 ISNULL((SELECT SUM(T.SoTien) FROM THANHTOAN T WHERE T.MaHoaDon = H.MaHoaDon), 0) AS DaThu
                          FROM HOADON H
                          JOIN NHANVIEN NV ON H.MaNV = NV.MaNV
                          WHERE H.MaHoaDon = @MaHD";

            dtInvoiceInfo = DatabaseHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@MaHD", maHoaDon) });

            dtPhong = DatabaseHelper.ExecuteQuery(
                @"SELECT P.SoPhong, LP.TenLoaiPhong, T.TenTang,
                         PLT.NgayCheckIn, PLT.NgayCheckOut, PLT.DonGiaThucTe, CT.NgayTraDuKien
                  FROM HOADON_CHITIET HC
                  JOIN PHIEULUUTRU PLT ON PLT.MaPhieuLuuTru = HC.MaPhieuLuuTru
                  JOIN PHONG P ON P.MaPhong = PLT.MaPhong
                  JOIN LOAIPHONG LP ON LP.MaLoaiPhong = P.MaLoaiPhong
                  JOIN TANG T ON T.MaTang = P.MaTang
                  LEFT JOIN CHITIETDATPHONG CT ON PLT.MaCTDP = CT.MaCTDP
                  WHERE HC.MaHoaDon = @MaHD
                  ORDER BY P.SoPhong",
                new SqlParameter[] { new SqlParameter("@MaHD", maHoaDon) });

            dtDichVu = DatabaseHelper.ExecuteQuery(
                @"SELECT S.MaDV, D.TenDV, D.DonViTinh, P.SoPhong, S.ThoiGian, S.SoLuong, S.DonGia
                  FROM HOADON_CHITIET HC
                  JOIN SUDUNGDICHVU S ON S.MaPhieuLuuTru = HC.MaPhieuLuuTru
                  JOIN DICHVU D ON D.MaDV = S.MaDV
                  JOIN PHIEULUUTRU PLT ON PLT.MaPhieuLuuTru = S.MaPhieuLuuTru
                  JOIN PHONG P ON P.MaPhong = PLT.MaPhong
                  WHERE HC.MaHoaDon = @MaHD
                  ORDER BY D.TenDV, S.ThoiGian",
                new SqlParameter[] { new SqlParameter("@MaHD", maHoaDon) });

            dtThanhToan = DatabaseHelper.ExecuteQuery(
                @"SELECT T.PhuongThuc, T.SoTien, T.NgayThanhToan
                  FROM THANHTOAN T
                  WHERE T.MaHoaDon = @MaHD
                  ORDER BY T.NgayThanhToan, T.MaThanhToan",
                new SqlParameter[] { new SqlParameter("@MaHD", maHoaDon) });
        }

        private void DungNoiDungHoaDon()
        {
            if (dtInvoiceInfo == null || dtInvoiceInfo.Rows.Count == 0) return;

            DataRow r = dtInvoiceInfo.Rows[0];
            soTrongNgay = Convert.ToInt32(r["SoTrongNgay"]);

            ThemDong(KieuTieuDeMuc, "1. CHI TIẾT TIỀN PHÒNG & LƯU TRÚ");
            ThemDong(KieuDauBangPhong, "Phòng / Loại phòng", "Nhận phòng", "Trả phòng", "Số đêm", "Đơn giá / đêm", "Thành tiền");

            int tongDem = 0;
            decimal tongTienPhongTinhLai = 0;
            foreach (DataRow rp in dtPhong.Rows)
            {
                DateTime checkIn = Convert.ToDateTime(rp["NgayCheckIn"]);
                DateTime checkOut = rp["NgayCheckOut"] == DBNull.Value
                    ? DateTime.Now : Convert.ToDateTime(rp["NgayCheckOut"]);
                decimal donGia = Convert.ToDecimal(rp["DonGiaThucTe"]);
                DateTime hanTra = BillingCalculator.HanTra(checkIn, rp["NgayTraDuKien"]);

                BillingCalculator.KetQuaTinhPhong kq = BillingCalculator.TinhTienPhong(checkIn, checkOut, hanTra, donGia);
                tongDem += kq.SoDem;
                tongTienPhongTinhLai += kq.TongTienPhong;

                ThemDong(KieuDongPhong,
                    $"Phòng {rp["SoPhong"]} – {rp["TenLoaiPhong"]}",
                    checkIn.ToString("dd/MM/yyyy HH:mm"),
                    checkOut.ToString("dd/MM/yyyy HH:mm"),
                    kq.SoDem.ToString(),
                    donGia.ToString("N0"),
                    (kq.SoDem * donGia).ToString("N0"));

                if (kq.PhuThuQuaGio > 0)
                {
                    ThemDong(KieuDongPhong,
                        kq.PhuThuQuaGio >= donGia
                            ? "Phụ thu quá giờ (100%)"
                            : "Phụ thu quá giờ (50%)",
                        "",
                        $"Trả lúc {checkOut:HH:mm}",
                        kq.PhuThuQuaGio >= donGia ? "1" : "0,5",
                        donGia.ToString("N0"),
                        kq.PhuThuQuaGio.ToString("N0"));
                }
            }

            if (dtPhong.Rows.Count == 0)
                ThemDong(KieuGhiChu, "Hóa đơn không gắn với phòng lưu trú nào.");

            decimal tienPhongHD = Convert.ToDecimal(r["TongTienPhong"]);
            if (Math.Abs(tienPhongHD - tongTienPhongTinhLai) > 1)
                ThemDong(KieuGhiChu, "(Tiền phòng trên hóa đơn đã làm tròn theo chính sách của khách sạn.)");

            int tongLuot = dtDichVu.Rows.Count;
            var nhom = new List<string[]>();
            decimal tongTienDVTinhLai = 0;
            int i = 0;
            while (i < dtDichVu.Rows.Count)
            {
                int maDV = Convert.ToInt32(dtDichVu.Rows[i]["MaDV"]);
                int j = i, tongSoLuong = 0, soLan = 0;
                decimal tongTien = 0, donGiaDau = Convert.ToDecimal(dtDichVu.Rows[i]["DonGia"]);
                bool cungGia = true;

                while (j < dtDichVu.Rows.Count && Convert.ToInt32(dtDichVu.Rows[j]["MaDV"]) == maDV)
                {
                    int sl = Convert.ToInt32(dtDichVu.Rows[j]["SoLuong"]);
                    decimal dg = Convert.ToDecimal(dtDichVu.Rows[j]["DonGia"]);
                    if (dg != donGiaDau) cungGia = false;
                    tongSoLuong += sl;
                    soLan++;
                    tongTien += sl * dg;
                    j++;
                }

                tongTienDVTinhLai += tongTien;
                string dvt = dtDichVu.Rows[i]["DonViTinh"].ToString();
                nhom.Add(new[]
                {
                    string.IsNullOrWhiteSpace(dvt)
                        ? dtDichVu.Rows[i]["TenDV"].ToString()
                        : $"{dtDichVu.Rows[i]["TenDV"]} ({dvt})",
                    soLan.ToString(),
                    $"{tongSoLuong} {dvt}".Trim(),
                    (cungGia ? donGiaDau.ToString("N0") : "Nhiều mức giá"),
                    tongTien.ToString("N0")
                });
                i = j;
            }

            ThemDong(KieuTieuDeMuc, tongLuot == 0
                ? "2. DỊCH VỤ ĐÃ SỬ DỤNG"
                : $"2. DỊCH VỤ ĐÃ SỬ DỤNG ({nhom.Count} loại, {tongLuot} lượt)");

            if (nhom.Count == 0)
            {
                ThemDong(KieuGhiChu, "Khách chưa sử dụng dịch vụ nào trong thời gian lưu trú.");
            }
            else
            {
                ThemDong(KieuDauBangDichVu, "Dịch vụ", "Số lượt", "Số lượng", "Đơn giá", "Thành tiền");
                foreach (string[] d in nhom)
                    ThemDong(KieuDongDichVu, d);
            }

            decimal tienDVHD = Convert.ToDecimal(r["TongTienDV"]);
            decimal giamGia = Convert.ToDecimal(r["TienGiam"]);
            decimal coc = Convert.ToDecimal(r["TienCocKtn"]);
            decimal tongThanhToan = Convert.ToDecimal(r["TongThanhToan"]);
            decimal daThu = Convert.ToDecimal(r["DaThu"]);
            decimal conLai = tongThanhToan - daThu;

            ThemDong(KieuTieuDeMuc, "3. TỔNG HỢP THANH TOÁN");
            ThemDong(KieuDongTien, "Tiền phòng" + (dtPhong.Rows.Count > 0 ? $" ({dtPhong.Rows.Count} phòng, {tongDem} đêm)" : ""), tienPhongHD.ToString("N0") + " đ");
            ThemDong(KieuDongTien, "Tiền dịch vụ", tienDVHD.ToString("N0") + " đ");
            ThemDong(KieuDongTien, "Tạm tính", (tienPhongHD + tienDVHD).ToString("N0") + " đ");
            if (giamGia > 0)
                ThemDong(KieuDongTien, "Giảm giá / Khuyến mãi", "-" + giamGia.ToString("N0") + " đ");
            if (coc > 0)
                ThemDong(KieuDongTien, "Tiền cọc đã khấu trừ", "-" + coc.ToString("N0") + " đ");
            decimal phatQuaHan = tongThanhToan - (tienPhongHD + tienDVHD - giamGia - coc);
            if (phatQuaHan >= 1)
                ThemDong(KieuDongTien, "Phạt quá hạn", phatQuaHan.ToString("N0") + " đ");
            ThemDong(KieuDongTien, "TỔNG THANH TOÁN", tongThanhToan.ToString("N0") + " đ", true);
            ThemDong(KieuDongTien, $"Đã thu ({dtThanhToan.Rows.Count} lần)", daThu.ToString("N0") + " đ");
            ThemDong(KieuDongTien, "Còn lại phải thu", conLai > 0 ? conLai.ToString("N0") + " đ" : "0 đ");

            if (Math.Abs(tienDVHD - tongTienDVTinhLai) > 1)
                ThemDong(KieuGhiChu, "(Tiền dịch vụ trên hóa đơn đã làm tròn theo chính sách của khách sạn.)");

            ThemDong(KieuTieuDeMuc, dtThanhToan.Rows.Count == 0
                ? "4. CHI TIẾT CÁC ĐỢT THANH TOÁN"
                : $"4. CHI TIẾT CÁC ĐỢT THANH TOÁN ({dtThanhToan.Rows.Count} lần)");

            if (dtThanhToan.Rows.Count == 0)
            {
                ThemDong(KieuGhiChu, "Chưa ghi nhận đợt thanh toán nào cho hóa đơn này.");
            }
            else
            {
                ThemDong(KieuDauBangThanhToan, "Lần thu", "Thời gian", "Phương thức", "Số tiền");
                int lan = 1;
                foreach (DataRow rt in dtThanhToan.Rows)
                {
                    ThemDong(KieuDongThanhToan,
                        $"Lần {lan}",
                        Convert.ToDateTime(rt["NgayThanhToan"]).ToString("dd/MM/yyyy HH:mm"),
                        rt["PhuongThuc"].ToString(),
                        Convert.ToDecimal(rt["SoTien"]).ToString("N0") + " đ");
                    lan++;
                }
            }

            ThemDong(KieuChuKy);
            ThemDong(KieuCamOn);
        }

        private void ThemDong(int kieu, params string[] o)
        {
            dongIn.Add(new DongIn { Kieu = kieu, O = o });
        }

        private void ThemDong(int kieu, string o1, string o2, bool dam)
        {
            dongIn.Add(new DongIn { Kieu = kieu, O = new[] { o1, o2 }, Dam = dam });
        }

        public void Print()
        {
            if (dtInvoiceInfo == null || dtInvoiceInfo.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy thông tin hóa đơn để in!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            PrintDocument printDoc = new PrintDocument();
            printDoc.DocumentName = $"HoaDon_{soTrongNgay}";
            printDoc.DefaultPageSettings.Margins = new Margins(60, 60, 60, 60);
            printDoc.BeginPrint += (s, e) => chiSoDong = 0;
            printDoc.PrintPage += PrintDoc_PrintPage;

            PrintPreviewDialog previewDialog = new PrintPreviewDialog();
            previewDialog.Document = printDoc;
            previewDialog.Width = 900;
            previewDialog.Height = 760;
            previewDialog.Text = "Xem trước hóa đơn thanh toán";
            previewDialog.ShowDialog();
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float left = e.MarginBounds.Left;
            float width = e.MarginBounds.Width;
            float bottom = e.MarginBounds.Bottom - 6;

            float y = chiSoDong == 0
                ? VeHeaderDayDu(g, left, e.MarginBounds.Top, width)
                : VeHeaderRutGon(g, left, e.MarginBounds.Top, width);

            while (chiSoDong < dongIn.Count)
            {
                DongIn d = dongIn[chiSoDong];
                float cao = CaoCuaDong(d);
                if (y + cao > bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                y = VeDong(g, d, left, y, width);
                chiSoDong++;
            }

            e.HasMorePages = false;
        }

        private float VeHeaderDayDu(Graphics g, float left, float y, float width)
        {
            using Font fTen = new Font("Segoe UI", 17F, FontStyle.Bold);
            using Font fLoai = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            using Font fThuong = new Font("Segoe UI", 9F);
            using Font fTieuDe = new Font("Segoe UI", 15F, FontStyle.Bold);
            StringFormat center = new StringFormat { Alignment = StringAlignment.Center };

            g.DrawString(ThongTinKhachSan.Ten, fTen, Brushes.Black, new RectangleF(left, y, width, 30), center);
            y += 28;
            g.DrawString(ThongTinKhachSan.LoaiHinh, fLoai, Brushes.Black, new RectangleF(left, y, width, 18), center);
            y += 20;
            g.DrawString(ThongTinKhachSan.DiaChi, fThuong, Brushes.Black, new RectangleF(left, y, width, 18), center);
            y += 18;
            g.DrawString(ThongTinKhachSan.LienHe, fThuong, Brushes.Black, new RectangleF(left, y, width, 18), center);
            y += 24;

            g.DrawLine(Pens.Black, left, y, left + width, y);
            y += 10;
            g.DrawString("HÓA ĐƠN THANH TOÁN", fTieuDe, Brushes.Black, new RectangleF(left, y, width, 26), center);
            y += 30;

            DataRow r = dtInvoiceInfo.Rows[0];
            string soHD = $"Số hóa đơn: #{soTrongNgay}";
            string ngayLap = $"Ngày lập: {Convert.ToDateTime(r["NgayLap"]):dd/MM/yyyy HH:mm}";
            string khach = $"Khách hàng: {GiaTri(r["TenKHACHANG"], "(chưa có khách đại diện)")}";
            string sdt = $"Điện thoại: {GiaTri(r["SoDienThoai"], "—")}";
            string cccd = $"CCCD / Hộ chiếu: {GiaTri(r["CCCD"], "—")}";
            string nhanVien = $"Thu ngân: {r["TenNhanVien"]}";
            string phong = $"Phòng: {GiaTri(r["SoPhong"], "—")}";
            string trangThai = $"Trạng thái: {r["TrangThai"]}";

            string loaiKhach = r.Table.Columns.Contains("LoaiKhach") ? r["LoaiKhach"]?.ToString() ?? "" : "";
            string tenDN = r.Table.Columns.Contains("TenDoanhNghiep") ? r["TenDoanhNghiep"]?.ToString() ?? "" : "";
            string mst = r.Table.Columns.Contains("MaSoThue") ? r["MaSoThue"]?.ToString() ?? "" : "";
            string diaChiDN = r.Table.Columns.Contains("DiaChiDoanhNghiep") ? r["DiaChiDoanhNghiep"]?.ToString() ?? "" : "";
            bool laDoanhNghiep = loaiKhach == "Khách công ty" || loaiKhach == "Doanh nghiệp" || !string.IsNullOrWhiteSpace(tenDN);

            using Font fInfo = new Font("Segoe UI", 9.5F);
            using Font fBold = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            float cotPhai = left + width / 2 + 10;
            float cotTrai = left;

            if (laDoanhNghiep)
            {
                g.DrawString(soHD, fInfo, Brushes.Black, cotTrai, y);
                g.DrawString($"Doanh nghiệp: {tenDN}", fBold, Brushes.Black, cotPhai, y);
                y += 18;

                g.DrawString(ngayLap, fInfo, Brushes.Black, cotTrai, y);
                g.DrawString($"Mã số thuế: {GiaTri(mst, "—")}", fInfo, Brushes.Black, cotPhai, y);
                y += 18;

                g.DrawString(phong, fInfo, Brushes.Black, cotTrai, y);
                g.DrawString($"Địa chỉ DN: {GiaTri(diaChiDN, "—")}", fInfo, Brushes.Black, cotPhai, y);
                y += 18;

                g.DrawString(nhanVien, fInfo, Brushes.Black, cotTrai, y);
                string daiDien = GiaTri(r["TenKHACHANG"], "—");
                string sdtDD = GiaTri(r["SoDienThoai"], "");
                g.DrawString($"Đại diện: {daiDien}" + (string.IsNullOrEmpty(sdtDD) ? "" : $" ({sdtDD})"), fInfo, Brushes.Black, cotPhai, y);
                y += 18;

                g.DrawString(trangThai, fInfo, Brushes.Black, cotTrai, y);
                if (!string.IsNullOrWhiteSpace(r["CCCD"]?.ToString()))
                {
                    g.DrawString($"CCCD đại diện: {r["CCCD"]}", fInfo, Brushes.Black, cotPhai, y);
                }
                y += 24;
            }
            else
            {
                g.DrawString(soHD, fInfo, Brushes.Black, cotTrai, y);
                g.DrawString(khach, fInfo, Brushes.Black, cotPhai, y);
                y += 18;
                g.DrawString(ngayLap, fInfo, Brushes.Black, cotTrai, y);
                g.DrawString(sdt, fInfo, Brushes.Black, cotPhai, y);
                y += 18;
                g.DrawString(phong, fInfo, Brushes.Black, cotTrai, y);
                g.DrawString(cccd, fInfo, Brushes.Black, cotPhai, y);
                y += 18;
                g.DrawString(nhanVien, fInfo, Brushes.Black, cotTrai, y);
                g.DrawString(trangThai, fInfo, Brushes.Black, cotPhai, y);
                y += 24;
            }
            return y;
        }

        private float VeHeaderRutGon(Graphics g, float left, float y, float width)
        {
            using Font fTen = new Font("Segoe UI", 11F, FontStyle.Bold);
            using Font fThuong = new Font("Segoe UI", 8.5F);
            g.DrawString($"{ThongTinKhachSan.Ten}  –  HÓA ĐƠN THANH TOÁN #{soTrongNgay} (tiếp theo)", fTen, Brushes.Black, left, y);
            y += 18;
            g.DrawString(ThongTinKhachSan.DiaChi + "  •  " + ThongTinKhachSan.LienHe, fThuong, Brushes.Gray, left, y);
            y += 16;
            g.DrawLine(Pens.Black, left, y, left + width, y);
            y += 10;
            return y;
        }

        private static string GiaTri(object value, string mac_dinh)
        {
            return value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(value.ToString())
                ? mac_dinh
                : value.ToString();
        }

        private float CaoCuaDong(DongIn d)
        {
            switch (d.Kieu)
            {
                case KieuTieuDeMuc: return 32;
                case KieuDauBangPhong:
                case KieuDauBangDichVu:
                case KieuDauBangThanhToan: return 26;
                case KieuGhiChu: return 24;
                case KieuDongTien: return 24;
                case KieuChuKy: return 96;
                case KieuCamOn: return 40;
                default: return 24;
            }
        }

        private float VeDong(Graphics g, DongIn d, float left, float y, float width)
        {
            using Font fThuong = new Font("Segoe UI", 9.5F);
            using Font fDam = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            using Font fNghieng = new Font("Segoe UI", 9F, FontStyle.Italic);
            using Font fTieuDeMuc = new Font("Segoe UI", 10.5F, FontStyle.Bold);

            switch (d.Kieu)
            {
                case KieuTieuDeMuc:
                    g.DrawString(d.O[0], fTieuDeMuc, Brushes.Black, left, y + 8);
                    return y + CaoCuaDong(d);

                case KieuDauBangPhong:
                    return VeHangBang(g, d.O, TyLeCotPhong, 3, left, y, width, fDam, true);

                case KieuDongPhong:
                    return VeHangBang(g, d.O, TyLeCotPhong, 3, left, y, width, fThuong, false);

                case KieuDauBangDichVu:
                    return VeHangBang(g, d.O, TyLeCotDichVu, 1, left, y, width, fDam, true);

                case KieuDongDichVu:
                    return VeHangBang(g, d.O, TyLeCotDichVu, 1, left, y, width, fThuong, false);

                case KieuDauBangThanhToan:
                    return VeHangBang(g, d.O, TyLeCotThanhToan, 3, left, y, width, fDam, true);

                case KieuDongThanhToan:
                    return VeHangBang(g, d.O, TyLeCotThanhToan, 3, left, y, width, fThuong, false);

                case KieuGhiChu:
                    g.DrawString(d.O[0], fNghieng, Brushes.Gray, left + 4, y + 4);
                    return y + CaoCuaDong(d);

                case KieuDongTien:
                {
                    Font f = d.Dam ? new Font("Segoe UI", 11F, FontStyle.Bold) : fThuong;
                    try
                    {
                        if (d.Dam) g.DrawLine(Pens.Gray, left, y, left + width, y);
                        float yChu = y + (d.Dam ? 5 : 3);
                        g.DrawString(d.O[0], f, Brushes.Black, left + 6, yChu);
                        StringFormat right = new StringFormat { Alignment = StringAlignment.Far };
                        g.DrawString(d.O[1], f, Brushes.Black, new RectangleF(left, yChu, width - 6, 20), right);
                    }
                    finally
                    {
                        if (d.Dam) f.Dispose();
                    }
                    return y + CaoCuaDong(d);
                }

                case KieuChuKy:
                {
                    float yChu = y + 24;
                    g.DrawString("Khách hàng", fDam, Brushes.Black, left + width * 0.1f, yChu);
                    g.DrawString("Thu ngân", fDam, Brushes.Black, left + width * 0.62f, yChu);
                    yChu += 18;
                    g.DrawString("(Ký, ghi rõ họ tên)", fNghieng, Brushes.Gray, left + width * 0.1f, yChu);
                    g.DrawString("(Ký, ghi rõ họ tên)", fNghieng, Brushes.Gray, left + width * 0.62f, yChu);
                    return y + CaoCuaDong(d);
                }

                case KieuCamOn:
                {
                    StringFormat center = new StringFormat { Alignment = StringAlignment.Center };
                    g.DrawString("Xin chân thành cảm ơn quý khách và hẹn gặp lại!", fNghieng, Brushes.Gray,
                        new RectangleF(left, y + 12, width, 20), center);
                    return y + CaoCuaDong(d);
                }

                default:
                    return y + 24;
            }
        }

        private float VeHangBang(Graphics g, string[] o, float[] tyLe, int cotSoDauTien,
                                 float left, float y, float width, Font font, bool laDongTieuDe)
        {
            float cao = laDongTieuDe ? 26 : 24;
            if (laDongTieuDe)
                g.FillRectangle(new SolidBrush(Color.FromArgb(238, 242, 238)), left, y, width, cao);

            float x = left;
            for (int i = 0; i < tyLe.Length; i++)
            {
                float rong = width * tyLe[i];
                StringFormat dinhDang = new StringFormat
                {
                    Alignment = i >= cotSoDauTien ? StringAlignment.Far : StringAlignment.Near,
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap
                };

                string text = i < o.Length ? o[i] : "";
                g.DrawString(text, font, Brushes.Black,
                    new RectangleF(x + 4, y + 3, rong - 8, cao - 6), dinhDang);
                x += rong;
            }

            g.DrawLine(Pens.LightGray, left, y + cao, left + width, y + cao);
            return y + cao;
        }
    }
}
