using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        private string currentRoomFilter = "Tất cả"; 

        public void LoadRoomMapView()
        {
            SetActiveNav(btnNavRoomMap);
            pnlContent.Controls.Clear();
            pnlContent.BackColor = Color.FromArgb(244, 247, 245);

            Guna.UI2.WinForms.Guna2Panel pnlFilterBar = new Guna.UI2.WinForms.Guna2Panel();
            pnlFilterBar.Dock = DockStyle.Top;
            pnlFilterBar.Height = 70;
            pnlFilterBar.FillColor = UITheme.CardBg;
            pnlFilterBar.Padding = new Padding(20, 12, 20, 12);
            pnlContent.Controls.Add(pnlFilterBar);

            FlowLayoutPanel flowFilters = new FlowLayoutPanel();
            flowFilters.Dock = DockStyle.Fill;
            flowFilters.WrapContents = false;
            flowFilters.AutoScroll = false;
            pnlFilterBar.Controls.Add(flowFilters);

            int countAll = 0, countTrong = 0, countDangO = 0, countDaDat = 0, countDonDep = 0, countBaoTri = 0;
            try
            {
                DataTable dtCount = DatabaseHelper.ExecuteQuery("SELECT TrangThai, COUNT(*) as SoLuong FROM PHONG GROUP BY TrangThai");
                foreach (DataRow r in dtCount.Rows)
                {
                    int c = Convert.ToInt32(r["SoLuong"]);
                    countAll += c;
                    string st = r["TrangThai"].ToString();
                    if (st == "Trống") countTrong = c;
                    else if (st == "Đang ở") countDangO = c;
                    else if (st == "Đã đặt") countDaDat = c;
                    else if (st == "Đang dọn") countDonDep = c;
                    else if (st == "Bảo trì") countBaoTri = c;
                }
            }
            catch { }

            AddRoomFilterButton(flowFilters, "Tất cả", $"Tất cả ({countAll})", UITheme.Primary);
            AddRoomFilterButton(flowFilters, "Trống", $"Trống ({countTrong})", UITheme.StatusAvailable);
            AddRoomFilterButton(flowFilters, "Đang ở", $"Đang ở ({countDangO})", UITheme.StatusOccupied);
            AddRoomFilterButton(flowFilters, "Đã đặt", $"Đã đặt ({countDaDat})", UITheme.StatusReserved);
            AddRoomFilterButton(flowFilters, "Đang dọn", $"Đang dọn ({countDonDep})", UITheme.StatusCleaning);
            AddRoomFilterButton(flowFilters, "Bảo trì", $"Bảo trì ({countBaoTri})", UITheme.StatusMaintenance);

            FlowLayoutPanel flpRooms = new FlowLayoutPanel();
            flpRooms.Dock = DockStyle.Fill;
            flpRooms.AutoScroll = true;
            flpRooms.Padding = new Padding(20);
            pnlContent.Controls.Add(flpRooms);
            flpRooms.BringToFront();

            string query = @"SELECT P.MaPhong, P.SoPhong, LP.TenLoaiPhong, LP.GiaTheoNgay, P.TrangThai,
                                     ISNULL(OA.NgayTraDuKien, DATEADD(DAY, 1, OA.NgayCheckIn)) AS HanTra,
                                     NB.MaDatPhong AS MaDonGiu, NB.NgayNhanDuKien AS NgayNhanGiu
                              FROM PHONG P 
                              JOIN LOAIPHONG LP ON P.MaLoaiPhong = LP.MaLoaiPhong
                              OUTER APPLY (SELECT TOP 1 PLT.NgayCheckIn, CT.NgayTraDuKien
                                             FROM PHIEULUUTRU PLT
                                             LEFT JOIN CHITIETDATPHONG CT ON PLT.MaCTDP = CT.MaCTDP
                                            WHERE PLT.MaPhong = P.MaPhong AND PLT.TrangThai = N'Đang lưu trú'
                                            ORDER BY PLT.MaPhieuLuuTru DESC) OA
                              OUTER APPLY (SELECT TOP 1 DP2.MaDatPhong, CT2.NgayNhanDuKien
                                             FROM CHITIETDATPHONG CT2
                                             JOIN DATPHONG DP2 ON DP2.MaDatPhong = CT2.MaDatPhong
                                            WHERE CT2.MaPhong = P.MaPhong
                                              AND DP2.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')
                                              AND CT2.NgayTraDuKien > GETDATE()
                                            ORDER BY CT2.NgayNhanDuKien) NB";
            if (!string.IsNullOrEmpty(currentRoomFilter) && currentRoomFilter != "Tất cả")
            {
                query += " WHERE P.TrangThai = @Filter";
            }
            query += " ORDER BY P.SoPhong ASC";

            SqlParameter[] pars = string.IsNullOrEmpty(currentRoomFilter) || currentRoomFilter == "Tất cả"
                ? Array.Empty<SqlParameter>()
                : new SqlParameter[] { new SqlParameter("@Filter", currentRoomFilter) };

            DataTable dt;
            try
            {
                dt = DatabaseHelper.ExecuteQuery(query, pars);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được sơ đồ phòng: " + ex.Message, "Lỗi kết nối dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Font fNumber = new Font("Segoe UI", 15F, FontStyle.Bold);
            Font fType = new Font("Segoe UI", 10F, FontStyle.Regular);
            Font fPrice = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            Font fStatus = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            (bool QuaHan, DateTime? HanTra) XacDinhQuaHan(DataRow row)
            {
                if (row["TrangThai"].ToString() != "Đang ở" || row["HanTra"] == DBNull.Value)
                    return (false, null);
                DateTime han = Convert.ToDateTime(row["HanTra"]);
                return (han < DateTime.Now, han);
            }

            string TrangThaiHienThi(DataRow row)
            {
                if (row["TrangThai"].ToString() != "Đã đặt" || row["MaDonGiu"] == DBNull.Value)
                    return row["TrangThai"].ToString();
                return $"Đã đặt · #{row["MaDonGiu"]} {Convert.ToDateTime(row["NgayNhanGiu"]):dd/MM HH:mm}";
            }

            int cardWidth = 185;
            foreach (DataRow row in dt.Rows)
            {
                decimal gia = row["GiaTheoNgay"] != DBNull.Value ? Convert.ToDecimal(row["GiaTheoNgay"]) : 0;
                var (quaHan, hanTra) = XacDinhQuaHan(row);
                string statusHienThi = quaHan ? $"⚠ Quá hạn trả ({hanTra!.Value:dd/MM HH:mm})" : "●  " + TrangThaiHienThi(row);
                int canRong = TextRenderer.MeasureText($"P. {row["SoPhong"]}", fNumber).Width;
                canRong = Math.Max(canRong, TextRenderer.MeasureText(row["TenLoaiPhong"].ToString(), fType).Width);
                canRong = Math.Max(canRong, TextRenderer.MeasureText($"{gia:N0} đ/ngày", fPrice).Width);
                canRong = Math.Max(canRong, TextRenderer.MeasureText(statusHienThi, fStatus).Width);
                cardWidth = Math.Max(cardWidth, canRong + 30);
            }

            List<Guna.UI2.WinForms.Guna2Panel> danhSachThe = new List<Guna.UI2.WinForms.Guna2Panel>();
            int cardH = 145;
            foreach (DataRow row in dt.Rows)
            {
                string maPhong = row["MaPhong"].ToString();
                string soPhong = row["SoPhong"].ToString();
                string tenLoai = row["TenLoaiPhong"].ToString();
                string trangThai = row["TrangThai"].ToString();
                decimal donGia = row["GiaTheoNgay"] != DBNull.Value ? Convert.ToDecimal(row["GiaTheoNgay"]) : 0;

                var (quaHan, hanTra) = XacDinhQuaHan(row);

                Color statusColor;
                Color statusBg;
                Color statusTextColor;
                string statusText;

                var (stTextColor, stBgColor, stBorderColor) = UITheme.GetStatusColors(trangThai);
                statusColor = trangThai switch
                {
                    "Trống" => Color.FromArgb(22, 163, 74),       
                    "Đang ở" => Color.FromArgb(37, 99, 235),      
                    "Đã đặt" => Color.FromArgb(217, 119, 6),      
                    "Đang dọn" => Color.FromArgb(147, 51, 234),   
                    "Bảo trì" => Color.FromArgb(220, 38, 38),     
                    _ => Color.FromArgb(100, 116, 139)
                };
                statusBg = stBgColor;
                statusTextColor = stTextColor;
                statusText = TrangThaiHienThi(row);

                if (quaHan)
                {
                    statusColor = Color.FromArgb(234, 88, 12);
                    statusBg = Color.FromArgb(255, 247, 237);
                    statusTextColor = Color.FromArgb(194, 65, 12);
                    statusText = $"⚠ Quá hạn trả ({hanTra!.Value:dd/MM HH:mm})";
                }
                Guna.UI2.WinForms.Guna2Panel pnlRoom = new Guna.UI2.WinForms.Guna2Panel();
                pnlRoom.Size = new Size(cardWidth, 145);
                pnlRoom.Margin = new Padding(10);
                pnlRoom.FillColor = statusBg;
                pnlRoom.BorderRadius = 0;
                pnlRoom.BorderColor = statusColor;
                pnlRoom.BorderThickness = quaHan ? 3 : 2;
                pnlRoom.Cursor = Cursors.Hand;
                pnlRoom.Tag = $"{maPhong}|{soPhong}|{trangThai}";

                Label lblRoomNumber = new Label();
                lblRoomNumber.Text = $"P. {soPhong}";
                lblRoomNumber.Font = fNumber;
                lblRoomNumber.ForeColor = Color.FromArgb(15, 23, 42);
                lblRoomNumber.BackColor = statusBg;
                lblRoomNumber.AutoSize = true;
                lblRoomNumber.Location = new Point(14, 14);
                pnlRoom.Controls.Add(lblRoomNumber);

                Label lblRoomType = new Label();
                lblRoomType.Text = $"{tenLoai}";
                lblRoomType.Font = fType;
                lblRoomType.ForeColor = Color.FromArgb(107, 114, 128);
                lblRoomType.BackColor = statusBg;
                lblRoomType.AutoSize = true;
                lblRoomType.Location = new Point(15, lblRoomNumber.Bottom + 2);
                pnlRoom.Controls.Add(lblRoomType);

                Label lblPrice = new Label();
                lblPrice.Text = $"{donGia:N0} đ/ngày";
                lblPrice.Font = fPrice;
                lblPrice.ForeColor = Color.FromArgb(75, 85, 99);
                lblPrice.BackColor = statusBg;
                lblPrice.AutoSize = true;
                lblPrice.Location = new Point(15, lblRoomType.Bottom + 2);
                pnlRoom.Controls.Add(lblPrice);

                Label lblStatus = new Label();
                lblStatus.Text = quaHan ? statusText : "●  " + statusText;
                lblStatus.Font = fStatus;
                lblStatus.ForeColor = statusTextColor;
                lblStatus.BackColor = statusBg;
                lblStatus.AutoSize = true;
                int statusY = Math.Max(lblPrice.Bottom + 8, 145 - 12 - lblStatus.Height);
                lblStatus.Location = new Point(15, statusY);
                pnlRoom.Controls.Add(lblStatus);

                pnlRoom.Height = Math.Max(145, statusY + lblStatus.Height + 12);

                pnlRoom.Click += BtnRoom_Click;
                lblRoomNumber.Click += (s, e) => BtnRoom_Click(pnlRoom, e);
                lblRoomType.Click += (s, e) => BtnRoom_Click(pnlRoom, e);
                lblPrice.Click += (s, e) => BtnRoom_Click(pnlRoom, e);
                lblStatus.Click += (s, e) => BtnRoom_Click(pnlRoom, e);

                void OnRoomMouseUp(object? s, MouseEventArgs e)
                {
                    if (e.Button == MouseButtons.Right)
                    {
                        BtnRoom_Click(pnlRoom, EventArgs.Empty);
                    }
                }
                pnlRoom.MouseUp += OnRoomMouseUp;
                lblRoomNumber.MouseUp += (s, e) => OnRoomMouseUp(pnlRoom, e);
                lblRoomType.MouseUp += (s, e) => OnRoomMouseUp(pnlRoom, e);
                lblPrice.MouseUp += (s, e) => OnRoomMouseUp(pnlRoom, e);
                lblStatus.MouseUp += (s, e) => OnRoomMouseUp(pnlRoom, e);

                flpRooms.Controls.Add(pnlRoom);
                danhSachThe.Add(pnlRoom);
                cardH = Math.Max(cardH, pnlRoom.Height);
            }

            int marginThe = 10;
            int kheThe = marginThe * 2;
            int rongXep = pnlContent.ClientSize.Width - flpRooms.Padding.Horizontal - kheThe;
            int soCot = Math.Max(1, (rongXep + kheThe) / (cardWidth + kheThe));
            int caoVung = pnlContent.ClientSize.Height - pnlFilterBar.Height;
            bool coThanhCuon = ((dt.Rows.Count + soCot - 1) / soCot) * (cardH + kheThe)
                               + flpRooms.Padding.Vertical > caoVung;
            int rongThat = rongXep - (coThanhCuon ? SystemInformation.VerticalScrollBarWidth : 0);
            soCot = Math.Max(1, (rongThat + kheThe) / (cardWidth + kheThe));
            cardWidth = (rongThat - (soCot - 1) * kheThe) / soCot;
            foreach (Guna.UI2.WinForms.Guna2Panel the in danhSachThe)
                the.Width = cardWidth;
        }

        private void AddRoomFilterButton(FlowLayoutPanel flow, string filterKey, string text, Color color)
        {
            var btn = new Guna.UI2.WinForms.Guna2Button();
            btn.Text = text;
            btn.BorderRadius = 0;
            btn.Height = 36;
            btn.AutoSize = true;
            btn.Margin = new Padding(0, 5, 10, 0);
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Animated = true;

            bool isSelected = currentRoomFilter == filterKey;
            if (isSelected)
            {
                btn.FillColor = color;
                btn.ForeColor = Color.White;
            }
            else
            {
                btn.FillColor = Color.FromArgb(249, 250, 251);
                btn.ForeColor = Color.FromArgb(75, 85, 99);
            }

            btn.Click += (s, e) => {
                currentRoomFilter = filterKey;
                LoadRoomMapView();
            };
            flow.Controls.Add(btn);
        }

        private void BtnRoom_Click(object sender, EventArgs e)
        {
            Control ctrl = sender as Control;
            if (ctrl == null || ctrl.Tag == null) return;
            string[] info = ctrl.Tag.ToString().Split('|');
            string maPhong = info[0];
            string soPhong = info[1];
            string trangThai = info[2];

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Font = new Font("Segoe UI", 10.5F);

            if (trangThai == "Trống")
            {
                if (CoQuyen(QuyenHan.Booking))
                {
                    menu.Items.Add($"Nhận phòng ngay cho Phòng {soPhong}", null, (s, ev) => {
                        FrmCheckIn frm = new FrmCheckIn(maPhong, soPhong);
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            LoadRoomMapView();
                        }
                    });
                }
                if (CoQuyen(QuyenHan.Rooms))
                {
                    menu.Items.Add($"Chuyển sang Bảo trì (ngừng bán phòng {soPhong})", null, (s, ev) => {
                        DoiTrangThaiPhong(maPhong, soPhong, "Trống", "Bảo trì");
                    });
                }
            }
            else if (trangThai == "Đang ở")
            {
                if (CoQuyen(QuyenHan.Booking))
                {
                    menu.Items.Add($"⏱️ Gia hạn phòng {soPhong}", null, (s, ev) => {
                        MoFormGiaHanPhong(maPhong, soPhong);
                    });
                }
                if (CoQuyen(QuyenHan.ServiceUsage))
                {
                    menu.Items.Add($"Thêm dịch vụ cho Phòng {soPhong}", null, (s, ev) => {
                        LoadServiceUsageView(maPhong);
                    });
                }
                if (CoQuyen(QuyenHan.Payment))
                {
                    menu.Items.Add($"Thanh toán & Trả phòng {soPhong}", null, (s, ev) => {
                        LoadPaymentManagementView(maPhong);
                    });
                }
            }
            else if (trangThai == "Đang dọn")
            {
                if (CoQuyen(QuyenHan.Rooms))
                {
                    menu.Items.Add($"Hoàn thành dọn dẹp (Chuyển sang Trống)", null, (s, ev) => {
                        DoiTrangThaiPhong(maPhong, soPhong, "Đang dọn", "Trống");
                    });
                }
            }
            else if (trangThai == "Bảo trì")
            {
                if (CoQuyen(QuyenHan.Rooms))
                {
                    menu.Items.Add($"Hoàn thành bảo trì (Chuyển sang Trống)", null, (s, ev) => {
                        DoiTrangThaiPhong(maPhong, soPhong, "Bảo trì", "Trống");
                    });
                }
            }
            menu.Show(Cursor.Position);
        }

        private void MoFormGiaHanPhong(string maPhong, string soPhong)
        {
            using FrmGiaHanPhong frm = new FrmGiaHanPhong(maPhong, soPhong);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadRoomMapView();
            }
        }

        private void DoiTrangThaiPhong(string maPhong, string soPhong, string tuTrangThai, string denTrangThai)
        {
            int maPhongSo = 0;
            int.TryParse(maPhong, out maPhongSo);

            bool giuLichDat = false;
            int soDong = 0;
            try
            {
                DatabaseHelper.ExecuteInTransaction((conn, tran) =>
                {
                    if (denTrangThai == "Trống"
                        && DatabaseHelper.CoDonDatTruocHoatDong(conn, tran, maPhongSo))
                    {
                        denTrangThai = "Đã đặt";
                        giuLichDat = true;
                    }

                    using (SqlCommand cmd = DatabaseHelper.CreateCommand(conn, tran,
                        @"UPDATE PHONG SET TrangThai = @Den WHERE MaPhong = @MaPhong AND TrangThai = @Tu",
                        new SqlParameter[] {
                            new SqlParameter("@Den", denTrangThai),
                            new SqlParameter("@Tu", tuTrangThai),
                            new SqlParameter("@MaPhong", maPhong)
                        }))
                    {
                        soDong = cmd.ExecuteNonQuery();
                    }
                });
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không đổi được trạng thái phòng " + soPhong + ": " + ex.Message,
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (soDong == 0)
            {
                MessageBox.Show($"Phòng {soPhong} đã bị thay đổi trạng thái bởi thao tác khác, vui lòng xem lại sơ đồ.",
                    "Trạng thái đã thay đổi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                AuditLog.Ghi("Đổi trạng thái phòng", $"Phòng {soPhong}: {tuTrangThai} -> {denTrangThai}.");
                if (giuLichDat)
                {
                    MessageBox.Show($"Phòng {soPhong} vẫn còn đơn đặt trước còn hiệu lực nên hệ thống giữ trạng thái 'Đã đặt' thay vì 'Trống'.",
                        "Giữ lịch đặt phòng", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            LoadRoomMapView();
        }
    }
}
