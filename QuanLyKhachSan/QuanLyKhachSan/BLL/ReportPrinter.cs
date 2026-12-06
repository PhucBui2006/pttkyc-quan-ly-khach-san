using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public class ReportPrinter
    {
        private readonly string tieuDeBaoCao;
        private readonly string thongTinKy;
        private readonly DataTable dtData;
        private readonly List<(string TieuDe, string GiaTri)> kpis;
        private readonly string nguoiLap;

        private int currentRowIndex;
        private int pageNumber;
        private float[] columnWidths;
        private List<DataColumn> visibleColumns;

        public ReportPrinter(
            string tieuDe,
            string thongTinKy,
            DataTable dt,
            List<(string TieuDe, string GiaTri)> kpiList = null,
            string nguoiLap = null)
        {
            this.tieuDeBaoCao = tieuDe ?? "BÁO CÁO THỐNG KÊ";
            this.thongTinKy = thongTinKy ?? "";
            this.dtData = dt ?? new DataTable();
            this.kpis = kpiList ?? new List<(string, string)>();
            this.nguoiLap = !string.IsNullOrWhiteSpace(nguoiLap) ? nguoiLap : (Session.HoTen ?? "Ban Quản lý");
        }

        public void Print()
        {
            if (dtData == null || dtData.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu báo cáo để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PrintDocument printDoc = new PrintDocument();
            printDoc.DocumentName = tieuDeBaoCao.Replace(" ", "_");

            printDoc.DefaultPageSettings.Landscape = dtData.Columns.Count > 5;
            printDoc.DefaultPageSettings.Margins = new Margins(35, 35, 35, 35);

            printDoc.BeginPrint += (s, e) =>
            {
                currentRowIndex = 0;
                pageNumber = 1;
                ChuanBiCot();
            };

            printDoc.PrintPage += PrintDoc_PrintPage;

            PrintPreviewDialog previewDialog = new PrintPreviewDialog
            {
                Document = printDoc,
                Width = 1050,
                Height = 820,
                Text = "Xem trước: " + tieuDeBaoCao
            };
            previewDialog.ShowDialog();
        }

        private void ChuanBiCot()
        {
            visibleColumns = new List<DataColumn>();
            foreach (DataColumn col in dtData.Columns)
            {
                string ten = col.ColumnName.ToLower();
                if (ten == "mahoadon" || ten == "makh" || ten == "maphong" || ten == "ngaylap_raw" ||
                    ten == "songayquahan" || ten == "diachidoanhnghiep" || ten == "masothue" ||
                    (ten == "ngaylap" && dtData.Columns.Contains("Ngày lập")))
                    continue;
                visibleColumns.Add(col);
            }
        }

        private void TinhDoRongCot(float tongDoRong)
        {
            columnWidths = new float[visibleColumns.Count];
            float[] trongSo = new float[visibleColumns.Count];
            float tongTrongSo = 0;

            for (int i = 0; i < visibleColumns.Count; i++)
            {
                string ten = visibleColumns[i].ColumnName.ToLower();
                float ts = 12f;

                if (ten == "stt") ts = 5f;
                else if (ten.Contains("hđ") || ten.Contains("mã")) ts = 8f;
                else if (ten.Contains("phòng")) ts = 7f;
                else if (ten.Contains("khách") || ten.Contains("tên") || ten.Contains("đơn vị") || ten.Contains("doanh nghiệp")) ts = 25f;
                else if (ten.Contains("điện thoại") || ten.Contains("sđt")) ts = 12f;
                else if (ten.Contains("ngày") || ten.Contains("kỳ")) ts = 10f;
                else if (ten.Contains("tiền") || ten.Contains("doanh thu") || ten.Contains("thu") || ten.Contains("nợ") || ten.Contains("còn")) ts = 14f;
                else if (ten.Contains("hạn") || ten.Contains("thời gian")) ts = 10f;
                else if (ten.Contains("tình trạng") || ten.Contains("quá hạn") || ten.Contains("trạng thái")) ts = 13f;

                trongSo[i] = ts;
                tongTrongSo += ts;
            }

            for (int i = 0; i < visibleColumns.Count; i++)
            {
                columnWidths[i] = (trongSo[i] / tongTrongSo) * tongDoRong;
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float left = e.MarginBounds.Left;
            float top = e.MarginBounds.Top;
            float width = e.MarginBounds.Width;
            float bottom = e.MarginBounds.Bottom - 15;
            float y = top;

            using Font fHotelName = new Font("Segoe UI", 15F, FontStyle.Bold);
            using Font fHotelSub = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            using Font fHotelContact = new Font("Segoe UI", 8.5F);
            using Font fTitle = new Font("Segoe UI", 16F, FontStyle.Bold);
            using Font fSub = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            using Font fHeader = new Font("Segoe UI", 9F, FontStyle.Bold);
            using Font fCell = new Font("Segoe UI", 8.5F);
            using Font fBold = new Font("Segoe UI", 9F, FontStyle.Bold);
            using Font fFooter = new Font("Segoe UI", 8.5F, FontStyle.Italic);

            StringFormat center = new StringFormat { Alignment = StringAlignment.Center };

            if (pageNumber == 1)
            {
                g.DrawString(ThongTinKhachSan.Ten, fHotelName, Brushes.Black, new RectangleF(left, y, width, 24), center);
                y += 24;
                g.DrawString(ThongTinKhachSan.LoaiHinh, fHotelSub, Brushes.Black, new RectangleF(left, y, width, 16), center);
                y += 16;
                g.DrawString($"{ThongTinKhachSan.DiaChi}  •  {ThongTinKhachSan.LienHe}", fHotelContact, Brushes.Black, new RectangleF(left, y, width, 16), center);
                y += 18;

                using (Pen pHeaderLine = new Pen(Color.FromArgb(71, 85, 105), 1.2f))
                    g.DrawLine(pHeaderLine, left, y, left + width, y);
                y += 12;

                using (SolidBrush brTitle = new SolidBrush(Color.FromArgb(30, 58, 138)))
                    g.DrawString(tieuDeBaoCao.ToUpper(), fTitle, brTitle, new RectangleF(left, y, width, 26), center);
                y += 26;

                if (!string.IsNullOrWhiteSpace(thongTinKy))
                {
                    g.DrawString(thongTinKy, fSub, Brushes.Gray, new RectangleF(left, y, width, 18), center);
                    y += 18;
                }

                string ngayLapStr = $"Ngày lập báo cáo: {DateTime.Now:dd/MM/yyyy HH:mm}   •   Người lập biểu: {nguoiLap}   •   Đơn vị tính: VNĐ";
                g.DrawString(ngayLapStr, fSub, Brushes.Gray, new RectangleF(left, y, width, 18), center);
                y += 22;

                if (kpis != null && kpis.Count > 0)
                {
                    y = VeKpiCards(g, left, y, width, kpis);
                    y += 14;
                }
            }
            else
            {
                g.DrawString($"{ThongTinKhachSan.Ten}  –  {tieuDeBaoCao} (Trang {pageNumber})", fHeader, Brushes.Black, left, y);
                y += 18;
                g.DrawLine(Pens.Gray, left, y, left + width, y);
                y += 10;
            }

            if (columnWidths == null)
            {
                TinhDoRongCot(width);
            }

            float headerHeight = 30;
            VeHeaderBang(g, fHeader, left, y, headerHeight);
            y += headerHeight;

            float rowHeight = 26;
            while (currentRowIndex < dtData.Rows.Count)
            {
                float khoangCan = (currentRowIndex == dtData.Rows.Count - 1) ? (rowHeight * 2 + 130) : rowHeight;
                if (y + khoangCan > bottom)
                {
                    e.HasMorePages = true;
                    pageNumber++;
                    return;
                }

                DataRow r = dtData.Rows[currentRowIndex];
                VeDongDuLieu(g, fCell, fBold, r, left, y, rowHeight, currentRowIndex % 2 == 1);
                y += rowHeight;
                currentRowIndex++;
            }

            y = VeHangTongCong(g, fBold, left, y, rowHeight);

            y += 20;
            VePhanChuKy(g, fBold, fSub, left, y, width);

            g.DrawString($"Trang {pageNumber}", fFooter, Brushes.Gray, left + width - 80, bottom);

            e.HasMorePages = false;
        }

        private float VeKpiCards(Graphics g, float left, float y, float width, List<(string TieuDe, string GiaTri)> kpiList)
        {
            int count = Math.Min(kpiList.Count, 4);
            float cardGap = 8;
            float cardWidth = (width - (count - 1) * cardGap) / count;
            float cardHeight = 46;

            using Font fKpiTitle = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            using Font fKpiVal = new Font("Segoe UI", 11F, FontStyle.Bold);

            Color[] colors = { Color.FromArgb(37, 99, 235), Color.FromArgb(13, 148, 136), Color.FromArgb(217, 119, 6), Color.FromArgb(220, 38, 38) };

            for (int i = 0; i < count; i++)
            {
                float cx = left + i * (cardWidth + cardGap);
                RectangleF rect = new RectangleF(cx, y, cardWidth, cardHeight);

                using Brush bg = new SolidBrush(Color.FromArgb(248, 250, 252));
                g.FillRectangle(bg, rect);
                using Pen border = new Pen(Color.FromArgb(203, 213, 225), 1);
                g.DrawRectangle(border, cx, y, cardWidth, cardHeight);

                using Brush bar = new SolidBrush(colors[i % colors.Length]);
                g.FillRectangle(bar, cx, y, 4, cardHeight);

                g.DrawString(kpiList[i].TieuDe.ToUpper(), fKpiTitle, new SolidBrush(Color.FromArgb(100, 116, 139)), cx + 10, y + 6);
                g.DrawString(kpiList[i].GiaTri, fKpiVal, new SolidBrush(Color.FromArgb(15, 23, 42)), cx + 10, y + 20);
            }

            return y + cardHeight;
        }

        private void VeHeaderBang(Graphics g, Font font, float left, float y, float height)
        {
            using Brush bg = new SolidBrush(Color.FromArgb(30, 58, 138));

            float curX = left;
            for (int i = 0; i < visibleColumns.Count; i++)
            {
                float w = columnWidths[i];
                RectangleF cellRect = new RectangleF(curX, y, w, height);

                g.FillRectangle(bg, cellRect);
                g.DrawRectangle(new Pen(Color.FromArgb(71, 85, 105)), curX, y, w, height);

                StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                    FormatFlags = StringFormatFlags.NoWrap,
                    Trimming = StringTrimming.EllipsisCharacter
                };
                g.DrawString(visibleColumns[i].ColumnName, font, Brushes.White, cellRect, sf);

                curX += w;
            }
        }

        private void VeDongDuLieu(Graphics g, Font fCell, Font fBold, DataRow r, float left, float y, float height, bool isAlt)
        {
            float curX = left;
            using Brush bg = new SolidBrush(isAlt ? Color.FromArgb(248, 250, 252) : Color.White);

            for (int i = 0; i < visibleColumns.Count; i++)
            {
                float w = columnWidths[i];
                RectangleF cellRect = new RectangleF(curX, y, w, height);

                g.FillRectangle(bg, cellRect);
                g.DrawRectangle(new Pen(Color.FromArgb(203, 213, 225)), curX, y, w, height);

                object val = r[visibleColumns[i]];
                string text = DinhDangGiaTri(val, visibleColumns[i].ColumnName);

                bool laSo = LaCotTienHoacSo(visibleColumns[i].ColumnName, val);
                string colName = visibleColumns[i].ColumnName.ToLower();

                StringFormat sf = new StringFormat
                {
                    LineAlignment = StringAlignment.Center,
                    FormatFlags = StringFormatFlags.NoWrap,
                    Trimming = StringTrimming.EllipsisCharacter
                };

                if (laSo)
                {
                    sf.Alignment = StringAlignment.Far;
                }
                else if (colName.Contains("stt") || colName.Contains("hđ") || colName.Contains("mã") ||
                         colName.Contains("phòng") || colName.Contains("ngày") || colName.Contains("hạn") ||
                         colName.Contains("điện thoại") || colName.Contains("sđt") || colName.Contains("tình trạng") || colName.Contains("quá hạn"))
                {
                    sf.Alignment = StringAlignment.Center;
                }
                else
                {
                    sf.Alignment = StringAlignment.Near;
                }

                RectangleF textRect = new RectangleF(curX + 3, y, w - 6, height);

                Brush textBrush = Brushes.Black;
                Font cellFont = fCell;

                if (colName.Contains("còn nợ") || colName.Contains("còn lại"))
                {
                    textBrush = new SolidBrush(Color.FromArgb(220, 38, 38));
                    cellFont = fBold;
                }
                else if (colName.Contains("quá hạn") || colName.Contains("tình trạng"))
                {
                    if (text.Contains("ngày"))
                    {
                        textBrush = new SolidBrush(Color.FromArgb(220, 38, 38));
                        cellFont = fBold;
                    }
                    else if (text.Contains("Trong hạn"))
                    {
                        textBrush = new SolidBrush(Color.FromArgb(22, 163, 74));
                    }
                }

                g.DrawString(text, cellFont, textBrush, textRect, sf);

                curX += w;
            }
        }

        private float VeHangTongCong(Graphics g, Font fBold, float left, float y, float height)
        {
            float curX = left;
            using Brush bg = new SolidBrush(Color.FromArgb(239, 246, 255));

            bool coCotTien = false;
            for (int i = 0; i < visibleColumns.Count; i++)
            {
                if (LaCotTienHoacSo(visibleColumns[i].ColumnName, 0m))
                {
                    coCotTien = true;
                    break;
                }
            }

            if (!coCotTien) return y;

            for (int i = 0; i < visibleColumns.Count; i++)
            {
                float w = columnWidths[i];
                RectangleF cellRect = new RectangleF(curX, y, w, height);
                g.FillRectangle(bg, cellRect);
                g.DrawRectangle(new Pen(Color.FromArgb(148, 163, 184)), curX, y, w, height);

                string colName = visibleColumns[i].ColumnName.ToLower();

                if (LaCotTienHoacSo(visibleColumns[i].ColumnName, 0m))
                {
                    decimal tong = 0;
                    foreach (DataRow r in dtData.Rows)
                    {
                        object v = r[visibleColumns[i]];
                        if (v != null && v != DBNull.Value && decimal.TryParse(v.ToString(), out decimal d))
                            tong += d;
                    }

                    StringFormat sf = new StringFormat
                    {
                        LineAlignment = StringAlignment.Center,
                        Alignment = StringAlignment.Far,
                        FormatFlags = StringFormatFlags.NoWrap
                    };

                    Brush bText = (colName.Contains("còn nợ") || colName.Contains("còn lại"))
                        ? new SolidBrush(Color.FromArgb(220, 38, 38))
                        : Brushes.Black;

                    g.DrawString(tong.ToString("N0"), fBold, bText, new RectangleF(curX + 2, y, w - 4, height), sf);
                }
                else if (i == 3 || (i == 0 && visibleColumns.Count <= 6))
                {
                    StringFormat sf = new StringFormat
                    {
                        LineAlignment = StringAlignment.Center,
                        Alignment = StringAlignment.Center,
                        FormatFlags = StringFormatFlags.NoWrap
                    };
                    g.DrawString("TỔNG CỘNG", fBold, new SolidBrush(Color.FromArgb(30, 58, 138)), new RectangleF(curX, y, w, height), sf);
                }

                curX += w;
            }

            return y + height;
        }

        private void VePhanChuKy(Graphics g, Font fBold, Font fItalic, float left, float y, float width)
        {
            float colW = width / 3;
            StringFormat center = new StringFormat { Alignment = StringAlignment.Center };

            string ngayIn = $"Ngày {DateTime.Today:dd} tháng {DateTime.Today:MM} năm {DateTime.Today:yyyy}";
            g.DrawString(ngayIn, fItalic, Brushes.Black, new RectangleF(left + colW * 2, y, colW, 18), center);
            y += 20;

            g.DrawString("NGƯỜI LẬP BÁO CÁO", fBold, Brushes.Black, new RectangleF(left, y, colW, 18), center);
            g.DrawString("KẾ TOÁN TRƯỞNG", fBold, Brushes.Black, new RectangleF(left + colW, y, colW, 18), center);
            g.DrawString("BAN GIÁM ĐỐC", fBold, Brushes.Black, new RectangleF(left + colW * 2, y, colW, 18), center);
            y += 18;

            g.DrawString("(Ký, họ tên)", fItalic, Brushes.Gray, new RectangleF(left, y, colW, 16), center);
            g.DrawString("(Ký, họ tên)", fItalic, Brushes.Gray, new RectangleF(left + colW, y, colW, 16), center);
            g.DrawString("(Ký, đóng dấu)", fItalic, Brushes.Gray, new RectangleF(left + colW * 2, y, colW, 16), center);
            y += 65;

            g.DrawString(nguoiLap, fBold, Brushes.Black, new RectangleF(left, y, colW, 18), center);
        }

        private string DinhDangGiaTri(object val, string colName)
        {
            if (val == null || val == DBNull.Value) return "—";

            if (val is decimal || val is double || val is float)
            {
                decimal d = Convert.ToDecimal(val);
                return d.ToString("N0");
            }
            if (val is int || val is long)
            {
                long l = Convert.ToInt64(val);
                if (colName.Contains("Tiền") || colName.Contains("Đã thu") || colName.Contains("Còn lại") || colName.Contains("Doanh thu"))
                    return l.ToString("N0");
                return l.ToString();
            }
            if (val is DateTime dt)
            {
                return dt.ToString("dd/MM/yyyy");
            }

            return val.ToString();
        }

        private bool LaCotTienHoacSo(string colName, object val)
        {
            if (val is decimal || val is double || val is float)
                return true;
            string s = colName.ToLower();
            return s.Contains("tiền") || s.Contains("thu") || s.Contains("còn lại") || s.Contains("còn nợ") || s.Contains("doanh thu") || s.Contains("giảm giá") || s.Contains("cọc");
        }
    }
}
