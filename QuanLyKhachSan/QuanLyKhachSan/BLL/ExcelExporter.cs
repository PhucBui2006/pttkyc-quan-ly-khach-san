using System;
using System.Data;
using ClosedXML.Excel;

namespace QuanLyKhachSan
{
    public static class ExcelExporter
    {
        private const string DinhDangTien = "#,##0;-#,##0;\"-\"";

        public static void XuatCongNo(DataTable dt, string boLoc, string duongDan, string nguoiLap = null)
        {
            if (dt == null) throw new ArgumentNullException(nameof(dt));

            nguoiLap = !string.IsNullOrWhiteSpace(nguoiLap) ? nguoiLap : (Session.HoTen ?? "Ban Quản lý");

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("TongHopCongNo");
            ws.ShowGridLines = true;
            ws.Style.Font.FontName = "Times New Roman";
            ws.Style.Font.FontSize = 10;

            const int totalCols = 14;

            ws.Column(1).Width = 6;
            ws.Column(2).Width = 10;
            ws.Column(3).Width = 9;
            ws.Column(4).Width = 26;
            ws.Column(5).Width = 13;
            ws.Column(6).Width = 15;
            ws.Column(7).Width = 8;
            ws.Column(8).Width = 12;
            ws.Column(9).Width = 16;
            ws.Column(10).Width = 16;
            ws.Column(11).Width = 16;
            ws.Column(12).Width = 13;
            ws.Column(13).Width = 12;
            ws.Column(14).Width = 16;

            ws.Row(1).Height = 28;
            var rTitle = ws.Range(1, 1, 1, totalCols);
            rTitle.Merge();
            rTitle.Value = "BÁO CÁO TỔNG HỢP CÔNG NỢ PHẢI THU";
            rTitle.Style.Font.Bold = true;
            rTitle.Style.Font.FontSize = 15;
            rTitle.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            rTitle.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            ws.Row(2).Height = 20;
            var rSub = ws.Range(2, 1, 2, totalCols);
            rSub.Merge();
            rSub.Value = $"Nhóm: {boLoc}      |      Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}      |      Đơn vị tính: VNĐ";
            rSub.Style.Font.Italic = true;
            rSub.Style.Font.FontSize = 10;
            rSub.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            rSub.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            ws.Row(3).Height = 8;

            int headerRow = 4;
            ws.Row(headerRow).Height = 34;

            string[] headers =
            {
                "STT", "Mã HĐ", "Phòng", "Tên KH / Đơn vị", "Số điện thoại",
                "CCCD / MST", "Loại", "Ngày lập", "Phải thu (Tổng HĐ)",
                "Đã thu", "Còn nợ (Phải thu)", "Hạn trả", "Quá hạn", "Ghi chú"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = ws.Cell(headerRow, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontSize = 10;
                cell.Style.Font.FontColor = XLColor.Black;
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(255, 255, 0);
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                cell.Style.Alignment.WrapText = true;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                cell.Style.Border.OutsideBorderColor = XLColor.Black;
            }

            int sumRow = 5;
            ws.Row(sumRow).Height = 24;

            var rSumLabel = ws.Range(sumRow, 1, sumRow, 8);
            rSumLabel.Merge();
            rSumLabel.Value = "TỔNG";
            rSumLabel.Style.Font.Bold = true;
            rSumLabel.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            rSumLabel.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            rSumLabel.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            rSumLabel.Style.Border.OutsideBorderColor = XLColor.Black;

            int dataStart = 6;
            int dataEnd = dataStart + dt.Rows.Count - 1;

            var cSumTong = ws.Cell(sumRow, 9);
            if (dt.Rows.Count > 0) cSumTong.FormulaA1 = $"SUM(I{dataStart}:I{dataEnd})";
            else cSumTong.Value = 0;
            DinhDangTongKet(cSumTong);

            var cSumThu = ws.Cell(sumRow, 10);
            if (dt.Rows.Count > 0) cSumThu.FormulaA1 = $"SUM(J{dataStart}:J{dataEnd})";
            else cSumThu.Value = 0;
            DinhDangTongKet(cSumThu);

            var cSumNo = ws.Cell(sumRow, 11);
            if (dt.Rows.Count > 0) cSumNo.FormulaA1 = $"SUM(K{dataStart}:K{dataEnd})";
            else cSumNo.Value = 0;
            DinhDangTongKet(cSumNo);

            for (int col = 12; col <= totalCols; col++)
            {
                var cell = ws.Cell(sumRow, col);
                cell.Value = "-";
                cell.Style.Font.Bold = true;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                cell.Style.Border.OutsideBorderColor = XLColor.Black;
            }

            int curRow = dataStart;
            int stt = 1;

            foreach (DataRow r in dt.Rows)
            {
                ws.Row(curRow).Height = 22;

                DatO(ws.Cell(curRow, 1), stt, XLAlignmentHorizontalValues.Center);

                DatO(ws.Cell(curRow, 2), "#" + LayChuoi(r, "Số HĐ"), XLAlignmentHorizontalValues.Center);

                DatO(ws.Cell(curRow, 3), LayChuoi(r, "Phòng"), XLAlignmentHorizontalValues.Center);

                string tenKhach = LayChuoi(r, "Khách hàng");
                string tenDN = LayChuoi(r, "TenDoanhNghiep");
                string tenHienThi = !string.IsNullOrWhiteSpace(tenDN) && tenDN != "—" ? tenDN : tenKhach;
                var cTen = ws.Cell(curRow, 4);
                DatO(cTen, tenHienThi, XLAlignmentHorizontalValues.Left);
                cTen.Style.Alignment.WrapText = true;

                var cSdt = ws.Cell(curRow, 5);
                cSdt.Style.NumberFormat.Format = "@";
                cSdt.SetValue(LayChuoi(r, "Điện thoại"));
                DinhDangKhungO(cSdt, XLAlignmentHorizontalValues.Center);

                string mst = LayChuoi(r, "MaSoThue");
                string cccd = LayChuoi(r, "CCCD");
                string cccdMst = !string.IsNullOrWhiteSpace(mst) && mst != "—" ? mst : cccd;
                var cCccd = ws.Cell(curRow, 6);
                cCccd.Style.NumberFormat.Format = "@";
                cCccd.SetValue(cccdMst);
                DinhDangKhungO(cCccd, XLAlignmentHorizontalValues.Center);

                string loaiKhach = LayChuoi(r, "LoaiKhach");
                string loaiVietTat = (loaiKhach.Contains("công ty") || loaiKhach.Contains("Doanh nghiệp") || !string.IsNullOrWhiteSpace(tenDN)) ? "B2B" : "KH";
                DatO(ws.Cell(curRow, 7), loaiVietTat, XLAlignmentHorizontalValues.Center);

                DatO(ws.Cell(curRow, 8), LayNgay(r, "NgayLap", "Ngày lập"), XLAlignmentHorizontalValues.Center);

                decimal tongTT = LayTien(r, "Tổng thanh toán");
                var cTongTT = ws.Cell(curRow, 9);
                cTongTT.Value = tongTT;
                cTongTT.Style.NumberFormat.Format = DinhDangTien;
                DinhDangKhungO(cTongTT, XLAlignmentHorizontalValues.Right);

                decimal daThu = LayTien(r, "Đã thu");
                var cDaThu = ws.Cell(curRow, 10);
                cDaThu.Value = daThu;
                cDaThu.Style.NumberFormat.Format = DinhDangTien;
                DinhDangKhungO(cDaThu, XLAlignmentHorizontalValues.Right);

                decimal conNo = LayTien(r, "Còn lại");
                var cConNo = ws.Cell(curRow, 11);
                cConNo.Value = conNo;
                cConNo.Style.NumberFormat.Format = DinhDangTien;
                DinhDangKhungO(cConNo, XLAlignmentHorizontalValues.Right);

                DatO(ws.Cell(curRow, 12), LayChuoi(r, "Hạn thanh toán"), XLAlignmentHorizontalValues.Center);

                string quaHan = LayChuoi(r, "Quá hạn", "-");
                if (quaHan == "0" || quaHan.Contains("Trong hạn")) quaHan = "-";
                DatO(ws.Cell(curRow, 13), quaHan, XLAlignmentHorizontalValues.Center);

                string tt = LayChuoi(r, "Trạng thái", "");
                DatO(ws.Cell(curRow, 14), tt, XLAlignmentHorizontalValues.Left);

                curRow++;
                stt++;
            }

            if (curRow > dataStart)
            {
                var lastRange = ws.Range(curRow - 1, 1, curRow - 1, totalCols);
                lastRange.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                lastRange.Style.Border.BottomBorderColor = XLColor.Black;
            }

            int sigRow = curRow + 2;
            string ngayIn = $"Ninh Thuận, ngày {DateTime.Today:dd} tháng {DateTime.Today:MM} năm {DateTime.Today:yyyy}";
            var rNgay = ws.Range(sigRow, 10, sigRow, 14);
            rNgay.Merge();
            rNgay.Value = ngayIn;
            rNgay.Style.Font.Italic = true;
            rNgay.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            sigRow++;
            TaoOChuKy(ws, sigRow, 1, 4, "NGƯỜI LẬP BIỂU", "(Ký, họ tên)", nguoiLap);
            TaoOChuKy(ws, sigRow, 5, 9, "KẾ TOÁN TRƯỞNG", "(Ký, họ tên)", "Võ Thị Thu Ngân");
            TaoOChuKy(ws, sigRow, 10, 14, "GIÁM ĐỐC", "(Ký, đóng dấu)", "Ban Giám Đốc");

            ws.SheetView.FreezeRows(sumRow);

            wb.SaveAs(duongDan);
        }

        public static void XuatDoanhThu(DataTable dt, string ky, string duongDan, string nguoiLap = null)
        {
            if (dt == null) throw new ArgumentNullException(nameof(dt));

            nguoiLap = !string.IsNullOrWhiteSpace(nguoiLap) ? nguoiLap : (Session.HoTen ?? "Ban Quản lý");

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("TongHopDoanhThu");
            ws.ShowGridLines = true;
            ws.Style.Font.FontName = "Times New Roman";
            ws.Style.Font.FontSize = 10;

            int colCount = dt.Columns.Count;
            int totalCols = colCount + 1;

            ws.Row(1).Height = 28;
            var rTitle = ws.Range(1, 1, 1, totalCols);
            rTitle.Merge();
            rTitle.Value = "BÁO CÁO TỔNG HỢP DOANH THU & KINH DOANH";
            rTitle.Style.Font.Bold = true;
            rTitle.Style.Font.FontSize = 15;
            rTitle.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            rTitle.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            ws.Row(2).Height = 20;
            var rSub = ws.Range(2, 1, 2, totalCols);
            rSub.Merge();
            rSub.Value = $"{ky}      |      Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}      |      Đơn vị tính: VNĐ";
            rSub.Style.Font.Italic = true;
            rSub.Style.Font.FontSize = 10;
            rSub.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            rSub.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            ws.Row(3).Height = 8;

            int headerRow = 4;
            ws.Row(headerRow).Height = 32;

            ws.Cell(headerRow, 1).Value = "STT";
            ws.Cell(headerRow, 1).Style.Font.Bold = true;
            ws.Cell(headerRow, 1).Style.Fill.BackgroundColor = XLColor.FromArgb(255, 255, 0);
            ws.Cell(headerRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(headerRow, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            ws.Cell(headerRow, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Column(1).Width = 6;

            for (int i = 0; i < colCount; i++)
            {
                var cell = ws.Cell(headerRow, i + 2);
                cell.Value = dt.Columns[i].ColumnName;
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(255, 255, 0);
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Column(i + 2).Width = Math.Max(cell.Value.ToString().Length * 1.4 + 4, 14);
            }

            int curRow = headerRow + 1;
            int stt = 1;

            foreach (DataRow r in dt.Rows)
            {
                ws.Row(curRow).Height = 22;
                DatO(ws.Cell(curRow, 1), stt, XLAlignmentHorizontalValues.Center);

                for (int i = 0; i < colCount; i++)
                {
                    var cell = ws.Cell(curRow, i + 2);
                    object val = r[i];
                    string colName = dt.Columns[i].ColumnName.ToLower();

                    if (val is decimal || val is double || val is float || val is int || val is long)
                    {
                        cell.Value = Convert.ToDecimal(val);
                        cell.Style.NumberFormat.Format = DinhDangTien;
                        DinhDangKhungO(cell, XLAlignmentHorizontalValues.Right);
                    }
                    else
                    {
                        cell.Value = val?.ToString() ?? "";
                        var align = (colName.Contains("kỳ") || colName.Contains("ngày") || colName.Contains("tỷ trọng") || colName.Contains("số"))
                            ? XLAlignmentHorizontalValues.Center
                            : XLAlignmentHorizontalValues.Left;
                        DinhDangKhungO(cell, align);
                    }
                }

                curRow++;
                stt++;
            }

            if (curRow > headerRow + 1)
            {
                var lastRange = ws.Range(curRow - 1, 1, curRow - 1, totalCols);
                lastRange.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
            }

            ws.SheetView.FreezeRows(headerRow);
            wb.SaveAs(duongDan);
        }

        private static void DinhDangKhungO(IXLCell cell, XLAlignmentHorizontalValues align)
        {
            cell.Style.Font.FontName = "Times New Roman";
            cell.Style.Font.FontSize = 10;
            cell.Style.Alignment.Horizontal = align;
            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            cell.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
            cell.Style.Border.LeftBorderColor = XLColor.Black;
            cell.Style.Border.RightBorder = XLBorderStyleValues.Thin;
            cell.Style.Border.RightBorderColor = XLColor.Black;
            cell.Style.Border.BottomBorder = XLBorderStyleValues.Dotted;
            cell.Style.Border.BottomBorderColor = XLColor.FromArgb(160, 160, 160);
        }

        private static void DatO(IXLCell cell, object val, XLAlignmentHorizontalValues align)
        {
            cell.Value = val?.ToString() ?? "";
            DinhDangKhungO(cell, align);
        }

        private static void DinhDangTongKet(IXLCell cell)
        {
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontName = "Times New Roman";
            cell.Style.Font.FontSize = 10;
            cell.Style.NumberFormat.Format = DinhDangTien;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            cell.Style.Border.OutsideBorderColor = XLColor.Black;
        }

        private static void TaoOChuKy(IXLWorksheet ws, int startRow, int startCol, int endCol, string tieuDe, string huongDan, string tenNguoi)
        {
            var rTieuDe = ws.Range(startRow, startCol, startRow, endCol);
            rTieuDe.Merge();
            rTieuDe.Value = tieuDe;
            rTieuDe.Style.Font.Bold = true;
            rTieuDe.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            var rHuongDan = ws.Range(startRow + 1, startCol, startRow + 1, endCol);
            rHuongDan.Merge();
            rHuongDan.Value = huongDan;
            rHuongDan.Style.Font.Italic = true;
            rHuongDan.Style.Font.FontSize = 9.5;
            rHuongDan.Style.Font.FontColor = XLColor.FromArgb(80, 80, 80);
            rHuongDan.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            var rTen = ws.Range(startRow + 5, startCol, startRow + 5, endCol);
            rTen.Merge();
            rTen.Value = tenNguoi;
            rTen.Style.Font.Bold = true;
            rTen.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        private static string LayChuoi(DataRow r, string colName, string def = "")
        {
            if (!r.Table.Columns.Contains(colName) || r[colName] == DBNull.Value)
                return def;
            string s = r[colName]?.ToString()?.Trim();
            return string.IsNullOrEmpty(s) ? def : s;
        }

        private static string LayNgay(DataRow r, string colDate, string colStr)
        {
            if (r.Table.Columns.Contains(colDate) && r[colDate] is DateTime dt)
                return dt.ToString("dd/MM/yyyy");
            return LayChuoi(r, colStr);
        }

        private static decimal LayTien(DataRow r, string colName)
        {
            if (!r.Table.Columns.Contains(colName) || r[colName] == DBNull.Value)
                return 0;
            decimal.TryParse(r[colName].ToString(), out decimal res);
            return res;
        }
    }
}
