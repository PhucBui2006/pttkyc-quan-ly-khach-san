using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public class DebtNotePrinter
    {
        private readonly DataRow row;
        private readonly decimal tyLePhatMoiNgay;

        public DebtNotePrinter(DataRow r, decimal tyLePhat = CongNoRules.TyLePhatMoiNgay)
        {
            this.row = r ?? throw new ArgumentNullException(nameof(r));
            this.tyLePhatMoiNgay = tyLePhat;
        }

        public void Print()
        {
            PrintDocument printDoc = new PrintDocument();
            object soHD = row["Số HĐ"];
            printDoc.DocumentName = $"GiayNo_HD_{soHD}";
            printDoc.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
            printDoc.PrintPage += PrintDoc_PrintPage;

            PrintPreviewDialog previewDialog = new PrintPreviewDialog
            {
                Document = printDoc,
                Width = 960,
                Height = 820,
                Text = "Xem trước Giấy ghi nhận nợ & Cam kết thanh toán"
            };
            previewDialog.ShowDialog();
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float left = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float width = e.MarginBounds.Width;

            using Font fHotelName = new Font("Segoe UI", 16F, FontStyle.Bold);
            using Font fSubHotel = new Font("Segoe UI", 9F, FontStyle.Italic);
            using Font fContact = new Font("Segoe UI", 8.5F);
            using Font fDocTitle = new Font("Segoe UI", 15F, FontStyle.Bold);
            using Font fDocSub = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            using Font fSection = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            using Font fBold = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            using Font fRegular = new Font("Segoe UI", 9.5F);
            using Font fItalic = new Font("Segoe UI", 9F, FontStyle.Italic);
            using Font fBigMoney = new Font("Segoe UI", 11.5F, FontStyle.Bold);

            StringFormat center = new StringFormat { Alignment = StringAlignment.Center };

            g.DrawString(ThongTinKhachSan.Ten, fHotelName, Brushes.Black, new RectangleF(left, y, width, 26), center);
            y += 26;
            g.DrawString(ThongTinKhachSan.LoaiHinh, fSubHotel, Brushes.Black, new RectangleF(left, y, width, 18), center);
            y += 18;
            g.DrawString(ThongTinKhachSan.DiaChi, fContact, Brushes.Black, new RectangleF(left, y, width, 16), center);
            y += 16;
            g.DrawString(ThongTinKhachSan.LienHe, fContact, Brushes.Black, new RectangleF(left, y, width, 16), center);
            y += 20;

            using (Pen pHeaderLine = new Pen(Color.FromArgb(51, 65, 85), 1.2f))
                g.DrawLine(pHeaderLine, left, y, left + width, y);
            y += 10;

            g.DrawString("GIẤY XÁC NHẬN CÔNG NỢ & CAM KẾT THANH TOÁN", fDocTitle, Brushes.Black, new RectangleF(left, y, width, 28), center);
            y += 26;

            int maHD = Convert.ToInt32(row["MaHoaDon"]);
            string soHD = row["Số HĐ"]?.ToString() ?? maHD.ToString();
            string ngayLap = row["Ngày lập"]?.ToString() ?? DateTime.Today.ToString("dd/MM/yyyy");
            g.DrawString($"Số chứng từ: GN-{maHD:D5}   |   Hóa đơn tham chiếu: #{soHD}   |   Ngày lập: {ngayLap}", fDocSub, Brushes.Gray, new RectangleF(left, y, width, 18), center);
            y += 24;

            VeTieuDeMuc(g, fSection, "I. THÔNG TIN KHÁCH HÀNG / BÊN NỢ", left, ref y, width);

            string khach = row["Khách hàng"]?.ToString() ?? "—";
            string sdt = row["Điện thoại"]?.ToString() ?? "—";
            string cccd = row["CCCD"]?.ToString() ?? "—";
            string phong = row["Phòng"]?.ToString() ?? "—";
            string loaiKhach = row["LoaiKhach"]?.ToString() ?? "Khách lẻ";
            string tenDN = row["TenDoanhNghiep"]?.ToString() ?? "";
            string mst = row["MaSoThue"]?.ToString() ?? "";
            string diaChiDN = row["DiaChiDoanhNghiep"]?.ToString() ?? "";
            bool laDoanhNghiep = !string.IsNullOrWhiteSpace(tenDN) || loaiKhach.Contains("công ty") || loaiKhach.Contains("Doanh nghiệp");

            float contentW = width - 20;
            float startX = left + 10;

            if (laDoanhNghiep)
            {
                VeDongNguyenHang(g, fBold, fRegular, "Tên doanh nghiệp: ", tenDN, startX, ref y, contentW);

                VeHaiCot(g, fBold, fRegular, "Mã số thuế: ", string.IsNullOrWhiteSpace(mst) ? "—" : mst, "Phòng đã ở: ", phong, startX, ref y, contentW);

                VeDongNguyenHang(g, fBold, fRegular, "Địa chỉ DN: ", string.IsNullOrWhiteSpace(diaChiDN) ? "—" : diaChiDN, startX, ref y, contentW);

                VeHaiCot(g, fBold, fRegular, "Người đại diện: ", khach, "Số điện thoại: ", sdt, startX, ref y, contentW);

                VeHaiCot(g, fBold, fRegular, "CCCD/Hộ chiếu: ", cccd, "Đối tác: ", "Khách đoàn / Doanh nghiệp (B2B)", startX, ref y, contentW);

                y += 6;
            }
            else
            {
                VeHaiCot(g, fBold, fRegular, "Họ và tên khách: ", khach, "Số điện thoại: ", sdt, startX, ref y, contentW);
                VeHaiCot(g, fBold, fRegular, "CCCD / Hộ chiếu: ", cccd, "Phòng lưu trú: ", phong, startX, ref y, contentW);
                VeHaiCot(g, fBold, fRegular, "Phân loại khách: ", loaiKhach, "Hình thức: ", "Khách lưu trú cá nhân", startX, ref y, contentW);

                y += 6;
            }

            VeTieuDeMuc(g, fSection, "II. CHI TIẾT TÌNH TRẠNG CÔNG NỢ", left, ref y, width);

            decimal tongThanhToan = Convert.ToDecimal(row["Tổng thanh toán"]);
            decimal daThu = Convert.ToDecimal(row["Đã thu"]);
            decimal conLai = Convert.ToDecimal(row["Còn lại"]);
            string hanTT = row["Hạn thanh toán"]?.ToString() ?? "—";
            int soNgayQuaHan = row.Table.Columns.Contains("SoNgayQuaHan") && row["SoNgayQuaHan"] != DBNull.Value
                ? Convert.ToInt32(row["SoNgayQuaHan"]) : 0;
            decimal tienPhat = (soNgayQuaHan > 0) ? Math.Round(conLai * tyLePhatMoiNgay * soNgayQuaHan, 0) : 0;
            decimal tongPhaiTra = conLai + tienPhat;

            float boxX = left + 8;
            float boxW = width - 16;
            float boxY = y;

            VeHangBang(g, fRegular, fBold, "1. Tổng giá trị hóa đơn (tiền phòng + dịch vụ):", tongThanhToan.ToString("N0") + " VNĐ", boxX, boxW, ref y);
            VeHangBang(g, fRegular, fBold, "2. Số tiền đã thanh toán trước:", daThu.ToString("N0") + " VNĐ", boxX, boxW, ref y);
            VeHangBang(g, fBold, fBigMoney, "3. SỐ TIỀN CÒN NỢ (NỢ GỐC):", conLai.ToString("N0") + " VNĐ", boxX, boxW, ref y, Color.FromArgb(239, 246, 255));
            VeHangBang(g, fRegular, fRegular, "   (Bằng chữ: " + VietnameseNumberReader.DocSo(conLai) + ")", "", boxX, boxW, ref y);
            VeHangBang(g, fRegular, fRegular, "4. Thời hạn cam kết thanh toán:", hanTT, boxX, boxW, ref y);

            if (soNgayQuaHan > 0)
            {
                VeHangBang(g, fBold, fBold, "5. Tình trạng quá hạn:", $"Quá hạn {soNgayQuaHan} ngày (Lãi phạt {tyLePhatMoiNgay * 100:0.00}%/ngày: {tienPhat:N0} VNĐ)", boxX, boxW, ref y, Color.FromArgb(254, 242, 242));
                VeHangBang(g, fBold, fBigMoney, "6. TỔNG SỐ TIỀN PHẢI NỘP:", tongPhaiTra.ToString("N0") + " VNĐ", boxX, boxW, ref y, Color.FromArgb(254, 249, 195));
            }

            g.DrawRectangle(new Pen(Color.FromArgb(148, 163, 184), 1f), boxX, boxY, boxW, y - boxY);
            y += 16;

            VeTieuDeMuc(g, fSection, "III. CAM KẾT VÀ THỎA THUẬN THANH TOÁN", left, ref y, width);

            VeDoanVanCamKet(g, fRegular, "1. Bên Nợ (Khách hàng / Doanh nghiệp) xác nhận và thừa nhận toàn bộ số liệu công nợ nêu trên là hoàn toàn chính xác, hợp pháp.", startX, ref y, contentW);
            VeDoanVanCamKet(g, fRegular, $"2. Bên Nợ cam kết sẽ hoàn tất việc thanh toán số tiền còn nợ trước hoặc đúng ngày {hanTT}.", startX, ref y, contentW);
            VeDoanVanCamKet(g, fRegular, "3. Hình thức thanh toán: Tiền mặt tại quầy lễ tân hoặc chuyển khoản qua tài khoản ngân hàng của Khách sạn Grand Luxury.", startX, ref y, contentW);
            VeDoanVanCamKet(g, fRegular, "4. Quá thời hạn cam kết nêu trên, Khách sạn có quyền áp dụng các chế tài phạt chậm nộp và thực hiện các biện pháp thu hồi theo quy định của pháp luật.", startX, ref y, contentW);

            y += 10;

            float nuaTrang = width / 2;
            string ngayIn = $"Ninh Thuận, ngày {DateTime.Today:dd} tháng {DateTime.Today:MM} năm {DateTime.Today:yyyy}";
            g.DrawString(ngayIn, fItalic, Brushes.Black, new RectangleF(left + nuaTrang, y, nuaTrang, 18), center);
            y += 20;

            float yChuKy = y;
            g.DrawString("ĐẠI DIỆN KHÁCH HÀNG / BÊN NỢ", fBold, Brushes.Black, new RectangleF(left, yChuKy, nuaTrang, 20), center);
            g.DrawString("ĐẠI DIỆN KHÁCH SẠN / THU NGÂN", fBold, Brushes.Black, new RectangleF(left + nuaTrang, yChuKy, nuaTrang, 20), center);
            yChuKy += 18;

            g.DrawString("(Ký, ghi rõ họ tên)", fItalic, Brushes.Gray, new RectangleF(left, yChuKy, nuaTrang, 16), center);
            g.DrawString("(Ký, đóng dấu hoặc ghi rõ họ tên)", fItalic, Brushes.Gray, new RectangleF(left + nuaTrang, yChuKy, nuaTrang, 16), center);
            yChuKy += 65;

            string tenNguoiKy = !string.IsNullOrWhiteSpace(khach) && khach != "—" ? khach : (laDoanhNghiep ? tenDN : "");
            g.DrawString(tenNguoiKy, fBold, Brushes.Black, new RectangleF(left, yChuKy, nuaTrang, 20), center);
            string tenNV = Session.HoTen ?? "Kế toán công nợ";
            g.DrawString(tenNV, fBold, Brushes.Black, new RectangleF(left + nuaTrang, yChuKy, nuaTrang, 20), center);

            e.HasMorePages = false;
        }

        private void VeTieuDeMuc(Graphics g, Font font, string text, float left, ref float y, float width)
        {
            using Brush brushBg = new SolidBrush(Color.FromArgb(241, 245, 249));
            g.FillRectangle(brushBg, left, y, width, 24);
            g.DrawRectangle(new Pen(Color.FromArgb(203, 213, 225)), left, y, width, 24);
            g.DrawString(text, font, new SolidBrush(Color.FromArgb(30, 41, 59)), left + 8, y + 4);
            y += 28;
        }

        private void VeDongNguyenHang(Graphics g, Font fLabel, Font fVal, string label, string val, float x, ref float y, float maxW)
        {
            SizeF szLabel = g.MeasureString(label, fLabel);
            g.DrawString(label, fLabel, Brushes.Black, x, y);

            float valX = x + szLabel.Width;
            float valW = Math.Max(100, maxW - szLabel.Width);

            SizeF szVal = g.MeasureString(val, fVal, (int)valW);
            float h = Math.Max(19, (float)Math.Ceiling(szVal.Height));

            g.DrawString(val, fVal, Brushes.Black, new RectangleF(valX, y, valW, h));
            y += h + 3;
        }

        private void VeHaiCot(Graphics g, Font fLabel, Font fVal, string label1, string val1, string label2, string val2, float x, ref float y, float totalW)
        {
            float colW = totalW / 2;
            float x1 = x;
            float x2 = x + colW;

            SizeF szL1 = g.MeasureString(label1, fLabel);
            g.DrawString(label1, fLabel, Brushes.Black, x1, y);
            float valW1 = Math.Max(50, colW - szL1.Width - 10);
            g.DrawString(val1, fVal, Brushes.Black, new RectangleF(x1 + szL1.Width, y, valW1, 20));

            SizeF szL2 = g.MeasureString(label2, fLabel);
            g.DrawString(label2, fLabel, Brushes.Black, x2, y);
            float valW2 = Math.Max(50, colW - szL2.Width - 5);
            g.DrawString(val2, fVal, Brushes.Black, new RectangleF(x2 + szL2.Width, y, valW2, 20));

            y += 21;
        }

        private void VeDoanVanCamKet(Graphics g, Font font, string text, float x, ref float y, float maxW)
        {
            SizeF size = g.MeasureString(text, font, (int)maxW);
            float h = (float)Math.Ceiling(size.Height);
            g.DrawString(text, font, Brushes.Black, new RectangleF(x, y, maxW, h + 2));
            y += h + 4;
        }

        private void VeHangBang(Graphics g, Font fLeft, Font fRight, string leftText, string rightText, float x, float w, ref float y, Color? bg = null)
        {
            float rowHeight = 24;
            if (bg.HasValue)
            {
                using Brush b = new SolidBrush(bg.Value);
                g.FillRectangle(b, x, y, w, rowHeight);
            }
            g.DrawLine(new Pen(Color.FromArgb(226, 232, 240)), x, y + rowHeight, x + w, y + rowHeight);
            g.DrawString(leftText, fLeft, Brushes.Black, x + 8, y + 4);
            if (!string.IsNullOrEmpty(rightText))
            {
                StringFormat sfRight = new StringFormat { Alignment = StringAlignment.Far };
                g.DrawString(rightText, fRight, Brushes.Black, new RectangleF(x, y + 3, w - 12, rowHeight), sfRight);
            }
            y += rowHeight;
        }
    }
}
