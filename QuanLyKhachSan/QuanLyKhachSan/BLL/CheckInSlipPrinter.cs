using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public class CheckInSlipPrinter
    {
        private readonly int maDatPhong;
        private DataTable? dtBooking;
        private DataTable? dtChiTiet;
        private DataTable? dtPhieuLuuTru;

        public CheckInSlipPrinter(int maDatPhong)
        {
            this.maDatPhong = maDatPhong;
            LoadData();
        }

        public CheckInSlipPrinter(string maDatPhongStr)
        {
            if (int.TryParse(maDatPhongStr, out int id))
            {
                this.maDatPhong = id;
                LoadData();
            }
            else
            {
                this.maDatPhong = 0;
            }
        }

        private void LoadData()
        {
            if (maDatPhong <= 0) return;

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

                dtBooking = DatabaseHelper.ExecuteQuery(sqlDP, new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) });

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

                dtChiTiet = DatabaseHelper.ExecuteQuery(sqlCT, new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) });

                string sqlPLT = @"SELECT 
                                    PLT.MaPhieuLuuTru,
                                    PLT.MaCTDP,
                                    PLT.MaPhong,
                                    P.SoPhong,
                                    PLT.NgayCheckIn,
                                    PLT.NgayCheckOut,
                                    PLT.DonGiaThucTe,
                                    PLT.SoKhachO,
                                    PLT.GhiChu,
                                    PLT.TrangThai,
                                    NVCI.HoTen AS NVCheckIn,
                                    NVCO.HoTen AS NVCheckOut
                                FROM PHIEULUUTRU PLT
                                JOIN CHITIETDATPHONG CTDP ON PLT.MaCTDP = CTDP.MaCTDP
                                JOIN PHONG P ON PLT.MaPhong = P.MaPhong
                                LEFT JOIN NHANVIEN NVCI ON PLT.MaNVCheckIn = NVCI.MaNV
                                LEFT JOIN NHANVIEN NVCO ON PLT.MaNVCheckOut = NVCO.MaNV
                                WHERE CTDP.MaDatPhong = @MaDatPhong";

                dtPhieuLuuTru = DatabaseHelper.ExecuteQuery(sqlPLT, new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu in phiếu nhận phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Print()
        {
            if (dtBooking == null || dtBooking.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy thông tin đơn đặt phòng để in phiếu lưu trú!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                PrintDocument printDoc = new PrintDocument();
                printDoc.DocumentName = $"PhieuNhanPhong_DP_{maDatPhong}";
                printDoc.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
                printDoc.DefaultPageSettings.Margins = new Margins(45, 45, 45, 45);
                printDoc.PrintPage += PrintDoc_PrintPage;

                PrintPreviewDialog previewDialog = new PrintPreviewDialog
                {
                    Document = printDoc,
                    Width = 980,
                    Height = 840,
                    StartPosition = FormStartPosition.CenterScreen,
                    Text = $"Xem trước Phiếu nhận phòng / Phiếu lưu trú #{maDatPhong}"
                };

                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo xem trước in: " + ex.Message, "Lỗi máy in", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            float left = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float width = e.MarginBounds.Width;

            DataRow rDP = dtBooking!.Rows[0];

            using Font fHotelName = new Font("Segoe UI", 16F, FontStyle.Bold);
            using Font fSubHotel = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            using Font fContact = new Font("Segoe UI", 9F);
            using Font fSubInfo = new Font("Segoe UI", 9F);
            StringFormat center = new StringFormat { Alignment = StringAlignment.Center };

            g.DrawString(ThongTinKhachSan.Ten, fHotelName, Brushes.Black, new RectangleF(left, y, width, 36), center);
            y += 36;
            g.DrawString(ThongTinKhachSan.LoaiHinh, fSubHotel, Brushes.Black, new RectangleF(left, y, width, 24), center);
            y += 24;
            g.DrawString(ThongTinKhachSan.DiaChi, fContact, Brushes.Black, new RectangleF(left, y, width, 20), center);
            y += 20;
            g.DrawString(ThongTinKhachSan.LienHe, fContact, Brushes.Black, new RectangleF(left, y, width, 20), center);
            y += 22;

            using (Pen pLine = new Pen(Color.FromArgb(51, 65, 85), 1.2f))
            {
                g.DrawLine(pLine, left, y, left + width, y);
            }
            y += 10;

            bool coCheckIn = dtPhieuLuuTru != null && dtPhieuLuuTru.Rows.Count > 0;
            string subInfoLeft = $"Mã đơn đặt phòng: #{maDatPhong}" + (coCheckIn ? $"   •   Phiếu lưu trú: #{dtPhieuLuuTru!.Rows[0]["MaPhieuLuuTru"]}" : "");
            string subInfoRight = $"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}";
            g.DrawString(subInfoLeft, fSubInfo, Brushes.Black, left, y);
            StringFormat rightFormat = new StringFormat { Alignment = StringAlignment.Far };
            g.DrawString(subInfoRight, fSubInfo, Brushes.Black, new RectangleF(left, y, width, 20), rightFormat);
            y += 24;

            string hoTenKhach = rDP["TenKhachHang"]?.ToString() ?? "—";
            string sdt = rDP["SDT"]?.ToString() ?? "—";
            string cccd = rDP["CCCD"]?.ToString() ?? "—";
            string quocTich = string.IsNullOrWhiteSpace(rDP["QuocTich"]?.ToString()) ? "Việt Nam" : rDP["QuocTich"].ToString()!;
            string loaiKhach = rDP["LoaiKhach"]?.ToString() ?? "Khách lẻ";
            string tenDN = rDP["TenDoanhNghiep"]?.ToString() ?? "";
            string mst = rDP["MaSoThue"]?.ToString() ?? "";
            bool laDoanhNghiep = loaiKhach == "Khách công ty" || !string.IsNullOrWhiteSpace(tenDN);

            decimal tienCoc = rDP["TienCoc"] != DBNull.Value ? Convert.ToDecimal(rDP["TienCoc"]) : 0;
            string ghiChu = rDP["GhiChu"]?.ToString() ?? "";
            string ghiChuLuuTru = "";
            string tenNhanVien = rDP["TenNhanVienDat"]?.ToString() ?? "Lễ tân";

            DateTime ngayDen;
            DateTime ngayDi;
            string soPhong = "";
            string tenLoaiPhong = "";
            int soKhach = 1;
            decimal donGia = 0;
            decimal tongTien = 0;

            if (coCheckIn)
            {
                DataRow rPLT = dtPhieuLuuTru!.Rows[0];
                ngayDen = Convert.ToDateTime(rPLT["NgayCheckIn"]);
                ngayDi = rPLT["NgayCheckOut"] != DBNull.Value
                    ? Convert.ToDateTime(rPLT["NgayCheckOut"])
                    : (dtChiTiet != null && dtChiTiet.Rows.Count > 0 ? Convert.ToDateTime(dtChiTiet.Rows[0]["NgayTraDuKien"]) : DateTime.Now.AddDays(1));
                soPhong = rPLT["SoPhong"]?.ToString() ?? "—";
                soKhach = Convert.ToInt32(rPLT["SoKhachO"]);
                ghiChuLuuTru = rPLT["GhiChu"]?.ToString() ?? "";
                donGia = Convert.ToDecimal(rPLT["DonGiaThucTe"]);
                if (rPLT["NVCheckIn"] != DBNull.Value && !string.IsNullOrWhiteSpace(rPLT["NVCheckIn"].ToString()))
                    tenNhanVien = rPLT["NVCheckIn"].ToString()!;
            }
            else
            {
                if (dtChiTiet != null && dtChiTiet.Rows.Count > 0)
                {
                    DataRow rCT = dtChiTiet.Rows[0];
                    ngayDen = Convert.ToDateTime(rCT["NgayNhanDuKien"]);
                    ngayDi = Convert.ToDateTime(rCT["NgayTraDuKien"]);
                    soPhong = rCT["SoPhong"] != DBNull.Value ? rCT["SoPhong"].ToString()! : "Chưa chỉ định";
                    soKhach = Convert.ToInt32(rCT["SoNguoiToiDa"]);
                    donGia = Convert.ToDecimal(rCT["DonGiaDat"]);
                }
                else
                {
                    ngayDen = DateTime.Now;
                    ngayDi = DateTime.Now.AddDays(1);
                    soPhong = "Chưa chỉ định";
                    soKhach = 2;
                }
            }

            if (dtChiTiet != null && dtChiTiet.Rows.Count > 0)
            {
                tenLoaiPhong = dtChiTiet.Rows[0]["TenLoaiPhong"]?.ToString() ?? "Phòng tiêu chuẩn";
            }
            else
            {
                tenLoaiPhong = "Tiêu chuẩn";
            }

            TimeSpan span = ngayDi.Date - ngayDen.Date;
            int soDem = Math.Max(1, (int)Math.Ceiling(span.TotalDays));

            if (dtChiTiet != null && dtChiTiet.Rows.Count > 0)
            {
                foreach (DataRow r in dtChiTiet.Rows)
                {
                    decimal dg = Convert.ToDecimal(r["DonGiaDat"]);
                    tongTien += dg * soDem;
                }
            }
            else
            {
                tongTien = donGia * soDem;
            }

            decimal conLai = Math.Max(0, tongTien - tienCoc);

            using Font fTieuDeBang = new Font("Segoe UI", 14F, FontStyle.Bold);
            using Font fTieuDeSub = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            using Font fNhan = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            using Font fGiaTri = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            using Font fGiaTriBold = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            using Font fGiaTriLargeBold = new Font("Segoe UI", 11F, FontStyle.Bold);
            using Font fLuuY = new Font("Segoe UI", 9F, FontStyle.Regular);
            using Font fLuuYBold = new Font("Segoe UI", 9F, FontStyle.Bold);
            using Font fNghieng = new Font("Segoe UI", 9F, FontStyle.Italic);

            using Pen pBorder = new Pen(Color.FromArgb(15, 23, 42), 1.5f);
            using Pen pRow = new Pen(Color.FromArgb(71, 85, 105), 1.0f);
            using Pen pCol = new Pen(Color.FromArgb(148, 163, 184), 1.0f);

            float tableTop = y;
            float halfWidth = width / 2f;

            float hTitle = 58f;
            g.FillRectangle(new SolidBrush(Color.FromArgb(248, 250, 252)), left + 1, y + 1, width - 2, hTitle - 1);
            g.DrawString("PHIẾU NHẬN PHÒNG", fTieuDeBang, Brushes.Black, new RectangleF(left, y + 7, width, 28), center);
            g.DrawString("CHECK-IN SLIP", fTieuDeSub, Brushes.Black, new RectangleF(left, y + 33, width, 22), center);
            y += hTitle;
            g.DrawLine(pRow, left, y, left + width, y);

            void DrawFullRow(string label, string value, Brush valBrush, Font valFont, float rowHeight = 36f)
            {
                float lblW = g.MeasureString(label, fNhan).Width;
                g.DrawString(label, fNhan, Brushes.Black, left + 14f, y + 8f);
                float valX = left + 14f + lblW + 14f;
                g.DrawString(value, valFont, valBrush, valX, y + 8f);
                y += rowHeight;
                g.DrawLine(pRow, left, y, left + width, y);
            }

            void DrawSplitRow(string lbl1, string val1, string lbl2, string val2, float rowHeight = 36f)
            {
                float lbl1W = g.MeasureString(lbl1, fNhan).Width;
                g.DrawString(lbl1, fNhan, Brushes.Black, left + 14f, y + 8f);
                g.DrawString(val1, fGiaTriBold, Brushes.Black, left + 14f + lbl1W + 12f, y + 8f);

                g.DrawLine(pCol, left + halfWidth, y, left + halfWidth, y + rowHeight);

                float lbl2W = g.MeasureString(lbl2, fNhan).Width;
                g.DrawString(lbl2, fNhan, Brushes.Black, left + halfWidth + 14f, y + 8f);
                g.DrawString(val2, fGiaTriBold, Brushes.Black, left + halfWidth + 14f + lbl2W + 12f, y + 8f);

                y += rowHeight;
                g.DrawLine(pRow, left, y, left + width, y);
            }

            float hRow1 = laDoanhNghiep ? 46f : 38f;
            float lblNameW = g.MeasureString("Tên khách hàng (Name):", fNhan).Width;
            g.DrawString("Tên khách hàng (Name):", fNhan, Brushes.Black, left + 14f, y + 8f);
            float valX = left + 14f + lblNameW + 14f;
            float valMaxW = (left + width) - valX - 14f;

            if (laDoanhNghiep)
            {
                g.DrawString(hoTenKhach.ToUpperInvariant(), fGiaTriBold, Brushes.Black, valX, y + 5f);
                string infoDN = (tenDN.ToUpperInvariant().StartsWith("CÔNG TY") ? tenDN.ToUpperInvariant() : $"CÔNG TY: {tenDN.ToUpperInvariant()}")
                                + (!string.IsNullOrWhiteSpace(mst) ? $"  (MST: {mst})" : "");
                using Font fSubDN = new Font("Segoe UI", 8.5F, FontStyle.Regular);
                g.DrawString(infoDN, fSubDN, new SolidBrush(Color.FromArgb(51, 65, 85)), new RectangleF(valX, y + 24f, valMaxW, 18f));
            }
            else
            {
                g.DrawString(hoTenKhach.ToUpperInvariant(), fGiaTriBold, Brushes.Black, valX, y + 8f);
            }
            y += hRow1;
            g.DrawLine(pRow, left, y, left + width, y);

            DrawSplitRow("Số điện thoại ( Phone ):", sdt, "CCCD / Hộ chiếu:", cccd);

            DrawSplitRow("Phân loại khách:", loaiKhach, "Quốc tịch (Nationality):", quocTich);

            DrawFullRow("Ngày đến (Arrival Date):", ngayDen.ToString("dd/MM/yyyy  —  HH:mm"), Brushes.Black, fGiaTriBold);

            DrawFullRow("Ngày đi (Departure Date):", $"{ngayDi:dd/MM/yyyy  —  HH:mm}     (Thời gian lưu trú: {soDem} đêm)", Brushes.Black, fGiaTriBold);

            string hienThiSoPhong = string.IsNullOrWhiteSpace(soPhong) || soPhong == "—" ? "Chưa chỉ định" : $"Phòng {soPhong}";
            DrawSplitRow("Loại phòng (Room Type):", tenLoaiPhong, "Số phòng (Room No.):", hienThiSoPhong);

            int soLuongPhong = dtChiTiet != null && dtChiTiet.Rows.Count > 0 ? dtChiTiet.Rows.Count : 1;
            DrawSplitRow("Số lượng khách:", $"{soKhach} người lớn", "Số lượng phòng đặt:", $"{soLuongPhong} phòng");

            float lblTotW = g.MeasureString("Tổng số tiền:", fNhan).Width;
            g.DrawString("Tổng số tiền:", fNhan, Brushes.Black, left + 14f, y + 8f);
            string strTongTien = $"{tongTien:N0} VNĐ";
            g.DrawString(strTongTien, fGiaTriLargeBold, new SolidBrush(Color.FromArgb(15, 23, 42)), left + 14f + lblTotW + 14f, y + 7f);
            float valTotW = g.MeasureString(strTongTien, fGiaTriLargeBold).Width;
            string strDonGia = $"(Đơn giá niêm yết: {donGia:N0} VNĐ/đêm  ×  {soDem} đêm)";
            g.DrawString(strDonGia, fGiaTri, new SolidBrush(Color.FromArgb(100, 116, 139)), left + 14f + lblTotW + 14f + valTotW + 16f, y + 8f);
            y += 38f;
            g.DrawLine(pRow, left, y, left + width, y);

            float lblDepW = g.MeasureString("Đặt cọc (Deposit):", fNhan).Width;
            g.DrawString("Đặt cọc (Deposit):", fNhan, Brushes.Black, left + 14f, y + 8f);
            if (tienCoc > 0)
            {
                g.DrawString($"{tienCoc:N0} VNĐ   (Đã nộp tiền đặt cọc)", fGiaTriLargeBold, new SolidBrush(Color.FromArgb(21, 128, 61)), left + 14f + lblDepW + 14f, y + 7f);
            }
            else
            {
                g.DrawString("0 VNĐ   (Chưa thu tiền đặt cọc)", fGiaTriBold, new SolidBrush(Color.FromArgb(100, 116, 139)), left + 14f + lblDepW + 14f, y + 8f);
            }
            y += 38f;
            g.DrawLine(pRow, left, y, left + width, y);

            float lblBalW = g.MeasureString("Còn lại thanh toán:", fNhan).Width;
            g.DrawString("Còn lại thanh toán:", fNhan, Brushes.Black, left + 14f, y + 8f);
            g.DrawString($"{conLai:N0} VNĐ", fGiaTriLargeBold, new SolidBrush(Color.FromArgb(30, 64, 175)), left + 14f + lblBalW + 14f, y + 7f);
            y += 38f;
            g.DrawLine(pRow, left, y, left + width, y);

            float lblRemW = g.MeasureString("Ghi chú (Remarks):", fNhan).Width;
            g.DrawString("Ghi chú (Remarks):", fNhan, Brushes.Black, left + 14f, y + 8f);
            string ghiChuHienThi = string.IsNullOrWhiteSpace(ghiChu) ? "Không có yêu cầu đặc biệt." : ghiChu;
            if (!string.IsNullOrWhiteSpace(ghiChuLuuTru))
            {
                ghiChuHienThi = string.IsNullOrWhiteSpace(ghiChu)
                    ? "Khách đi cùng: " + ghiChuLuuTru
                    : ghiChu + "  •  Khách đi cùng: " + ghiChuLuuTru;
            }
            float remX = left + 14f + lblRemW + 14f;
            float remW = left + width - 14f - remX;
            float hGhiChu = Math.Max(52f, g.MeasureString(ghiChuHienThi, fGiaTri, new SizeF(remW, 0f)).Height + 24f);
            g.DrawString(ghiChuHienThi, fGiaTri, Brushes.Black,
                new RectangleF(remX, y + 8f, remW, hGhiChu - 16f));

            using (Pen pDot = new Pen(Color.FromArgb(203, 213, 225), 1.0f) { DashStyle = DashStyle.Dot })
            {
                g.DrawLine(pDot, left + 14f, y + hGhiChu - 12f, left + width - 14f, y + hGhiChu - 12f);
            }
            y += hGhiChu;
            g.DrawLine(pRow, left, y, left + width, y);

            float hLuuY = 76f;
            g.FillRectangle(new SolidBrush(Color.FromArgb(254, 252, 232)), left + 1, y + 1, width - 2, hLuuY - 1);
            g.DrawString("Lưu ý:", fLuuYBold, new SolidBrush(Color.FromArgb(180, 83, 9)), left + 14f, y + 8f);
            string line1LuuY = "• Giờ nhận phòng (Check-in) từ 14:00 và giờ trả phòng (Check-out) trước 12:00 trưa hôm sau.";
            string line2LuuY = "• Quý khách ở thêm giờ hoặc gia hạn lưu trú vui lòng thông báo sớm cho Lễ tân sắp xếp.";
            g.DrawString(line1LuuY, fLuuY, Brushes.Black, left + 14f, y + 27f);
            g.DrawString(line2LuuY, fLuuY, Brushes.Black, left + 14f, y + 47f);
            y += hLuuY;
            g.DrawLine(pRow, left, y, left + width, y);

            float hKyTen = 135f;
            g.DrawLine(pCol, left + halfWidth, y, left + halfWidth, y + hKyTen);

            float yKy = y + 14f;
            g.DrawString("Lễ Tân (Reception)", fNhan, Brushes.Black, new RectangleF(left, yKy, halfWidth, 24f), center);
            g.DrawString("Khách hàng (Customer)", fNhan, Brushes.Black, new RectangleF(left + halfWidth, yKy, halfWidth, 24f), center);

            yKy += 24f;
            g.DrawString("(Ký, ghi rõ họ tên)", fNghieng, Brushes.Gray, new RectangleF(left, yKy, halfWidth, 20f), center);
            g.DrawString("(Ký, ghi rõ họ tên)", fNghieng, Brushes.Gray, new RectangleF(left + halfWidth, yKy, halfWidth, 20f), center);

            float yTen = y + hKyTen - 30f;
            g.DrawString(tenNhanVien, fGiaTriBold, Brushes.Black, new RectangleF(left, yTen, halfWidth, 24f), center);
            g.DrawString(hoTenKhach, fGiaTriBold, Brushes.Black, new RectangleF(left + halfWidth, yTen, halfWidth, 24f), center);
            y += hKyTen;

            float tableTotalHeight = y - tableTop;
            g.DrawRectangle(pBorder, left, tableTop, width, tableTotalHeight);

            y += 20f;
            g.DrawString("Kính chúc Quý khách có một kỳ nghỉ thoải mái và trọn vẹn tại Grand Luxury Hotel!", fNghieng, Brushes.Gray, new RectangleF(left, y, width, 24f), center);

            e.HasMorePages = false;
        }
    }
}