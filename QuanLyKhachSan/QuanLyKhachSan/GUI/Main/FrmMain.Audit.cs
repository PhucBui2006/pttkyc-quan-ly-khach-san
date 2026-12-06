using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        private DataGridView dgvAudit;
        private DateTimePicker dtpAudit_Ngay;
        private Label lblAudit_TongKet;
        private Guna.UI2.WinForms.Guna2Button btnAudit_Truoc, btnAudit_Sau;
        private DateTime ngAuditXem = DateTime.Today;

        private static readonly string[] TenThuTrongTuan =
            { "Chủ nhật", "Thứ hai", "Thứ ba", "Thứ tư", "Thứ năm", "Thứ sáu", "Thứ bảy" };

        public void LoadAuditManagementView()
        {
            SetActiveNav(btnNavAudit);
            pnlContent.Controls.Clear();
            pnlContent.BackColor = UITheme.AppBg;
            ngAuditXem = DateTime.Today;

            Guna.UI2.WinForms.Guna2Panel pnlHeader = new Guna.UI2.WinForms.Guna2Panel()
            {
                Dock = DockStyle.Top,
                Height = 124,
                FillColor = UITheme.CardBg,
                Padding = new Padding(20, 12, 20, 12),
                BorderColor = UITheme.CardBorder,
                BorderThickness = 1
            };

            pnlHeader.Controls.Add(new Label()
            {
                Text = "NHẬT KÝ HỆ THỐNG",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = Color.Transparent,
                Dock = DockStyle.Top,
                Height = 44,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            });

            btnAudit_Truoc = TaoNutDieuHuong(false, (s, e) => TimNgayGanNhat(veNgaySau: false));
            btnAudit_Truoc.Margin = new Padding(0, 0, 3, 0);

            btnAudit_Sau = TaoNutDieuHuong(true, (s, e) => TimNgayGanNhat(veNgaySau: true));
            btnAudit_Sau.Margin = new Padding(0, 0, 10, 0);

            dtpAudit_Ngay = new DateTimePicker()
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Width = 180,
                Value = ngAuditXem,
                Margin = new Padding(0, 0, 10, 0)
            };
            dtpAudit_Ngay.ValueChanged += (s, e) =>
            {
                ngAuditXem = dtpAudit_Ngay.Value.Date;
                TaiNhatKyTheoNgay();
            };

            Guna.UI2.WinForms.Guna2Button btnHomNay = CreateNutVuaChu("Hôm nay", UITheme.Primary);
            btnHomNay.Height = 38;
            btnHomNay.Margin = new Padding(0, 0, 8, 0);
            btnHomNay.Click += (s, e) => dtpAudit_Ngay.Value = DateTime.Today;

            Guna.UI2.WinForms.Guna2Button btnRefresh = CreateNutThaoTac("tailai", "Tải lại", MauNutTaiLai, (s, e) => TaiNhatKyTheoNgay(), rightMargin: 16);
            btnRefresh.Height = 38;

            lblAudit_TongKet = new Label()
            {
                Text = "Đang tải...",
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Margin = new Padding(0, 9, 0, 0)
            };

            FlowLayoutPanel flowDieuHuong = new FlowLayoutPanel()
            {
                Dock = DockStyle.Bottom,
                AutoSize = true,
                WrapContents = false,
                BackColor = Color.Transparent
            };
            flowDieuHuong.Controls.Add(btnAudit_Truoc);
            flowDieuHuong.Controls.Add(btnAudit_Sau);
            flowDieuHuong.Controls.Add(dtpAudit_Ngay);
            flowDieuHuong.Controls.Add(btnHomNay);
            flowDieuHuong.Controls.Add(btnRefresh);
            flowDieuHuong.Controls.Add(lblAudit_TongKet);
            pnlHeader.Controls.Add(flowDieuHuong);

            Panel pnlGrid = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(20) };
            Guna.UI2.WinForms.Guna2Panel card = new Guna.UI2.WinForms.Guna2Panel()
            {
                Dock = DockStyle.Fill,
                FillColor = UITheme.CardBg,
                BorderRadius = 0,
                BorderColor = UITheme.CardBorder,
                BorderThickness = 1,
                Padding = new Padding(15)
            };

            dgvAudit = new DataGridView()
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 10.5F)
            };
            UITheme.ApplyModernGrid(dgvAudit);
            card.Controls.Add(dgvAudit);
            pnlGrid.Controls.Add(card);

            pnlContent.Controls.Add(pnlGrid);
            pnlContent.Controls.Add(pnlHeader);

            TaiNhatKyTheoNgay();
        }

        private void TaiNhatKyTheoNgay()
        {
            try
            {
                DateTime tuNgay = ngAuditXem.Date;
                DateTime ngayKeTiep = tuNgay.AddDays(1);
                SqlParameter[] pars =
                {
                    new SqlParameter("@Tu", tuNgay),
                    new SqlParameter("@Den", ngayKeTiep)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT NK.ThoiGian AS [Thời Gian],
                             ISNULL(NV.HoTen, N'(hệ thống)') AS [Người Thao Tác],
                             ISNULL(CV.TenChucVu, N'') AS [Chức Vụ],
                             NK.HanhDong AS [Hành Động], NK.ChiTiet AS [Chi Tiết]
                      FROM NHATKYHOATDONG NK
                      LEFT JOIN NHANVIEN NV ON NK.MaNV = NV.MaNV
                      LEFT JOIN CHUCVU CV ON NV.MaChucVu = CV.MaChucVu
                      WHERE NK.ThoiGian >= @Tu AND NK.ThoiGian < @Den
                      ORDER BY NK.MaNK ASC", pars);

                dgvAudit.DataSource = dt;

                if (dgvAudit.Columns["Thời Gian"] != null)
                    dgvAudit.Columns["Thời Gian"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                if (dgvAudit.Columns["Chi Tiết"] != null)
                    dgvAudit.Columns["Chi Tiết"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dgvAudit.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                UITheme.AutoFitColumnWidths(dgvAudit);
                foreach (DataGridViewColumn col in dgvAudit.Columns)
                    if (col.Visible) col.FillWeight = Math.Max(1, col.Width);
                dgvAudit.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                lblAudit_TongKet.Text = dt.Rows.Count == 0
                    ? $"{TenThuTrongTuan[(int)tuNgay.DayOfWeek]} {tuNgay:dd/MM/yyyy}: không có thao tác nào"
                    : $"{TenThuTrongTuan[(int)tuNgay.DayOfWeek]} {tuNgay:dd/MM/yyyy}: {dt.Rows.Count} thao tác";

                btnAudit_Truoc.Enabled = CoNgayLienTruoc(tuNgay);
                btnAudit_Sau.Enabled = CoNgayLienSau(ngayKeTiep);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không đọc được nhật ký hệ thống: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool CoNgayLienTruoc(DateTime batDau)
        {
            object kq = DatabaseHelper.ExecuteQuery(
                "SELECT MAX(ThoiGian) FROM NHATKYHOATDONG WHERE ThoiGian < @BatDau",
                new SqlParameter[] { new SqlParameter("@BatDau", batDau) }).Rows[0][0];
            return kq != DBNull.Value;
        }

        private bool CoNgayLienSau(DateTime ketThuc)
        {
            object kq = DatabaseHelper.ExecuteQuery(
                "SELECT MIN(ThoiGian) FROM NHATKYHOATDONG WHERE ThoiGian >= @KetThuc",
                new SqlParameter[] { new SqlParameter("@KetThuc", ketThuc) }).Rows[0][0];
            return kq != DBNull.Value;
        }

                private static Image TaoIconChevron(bool sangPhai, int size, Color mau)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                float s = size / 16f;
                using Pen pen = new Pen(mau, 2.2f * s)
                {
                    StartCap = System.Drawing.Drawing2D.LineCap.Round,
                    EndCap = System.Drawing.Drawing2D.LineCap.Round,
                    LineJoin = System.Drawing.Drawing2D.LineJoin.Round
                };
                if (sangPhai)
                {
                    g.DrawLines(pen, new[] {
                        new PointF(6f * s, 4f * s),
                        new PointF(10.5f * s, 8f * s),
                        new PointF(6f * s, 12f * s)
                    });
                }
                else
                {
                    g.DrawLines(pen, new[] {
                        new PointF(10f * s, 4f * s),
                        new PointF(5.5f * s, 8f * s),
                        new PointF(10f * s, 12f * s)
                    });
                }
            }
            return bmp;
        }

        private Guna.UI2.WinForms.Guna2Button TaoNutDieuHuong(bool sangPhai, EventHandler onClick)
        {
            int coIcon = 16;
            var btn = new Guna.UI2.WinForms.Guna2Button()
            {
                Text = "",
                Size = new Size(38, 38),
                FillColor = Color.White,
                BorderColor = Color.FromArgb(203, 213, 225),
                BorderThickness = 1,
                BorderRadius = 0,
                Cursor = Cursors.Hand,
                Animated = true,
                Image = TaoIconChevron(sangPhai, coIcon, Color.FromArgb(51, 65, 85)),
                ImageSize = new Size(coIcon, coIcon)
            };
            btn.HoverState.FillColor = Color.FromArgb(239, 246, 255);
            btn.HoverState.BorderColor = UITheme.Primary;
            btn.HoverState.Image = TaoIconChevron(sangPhai, coIcon, UITheme.Primary);
            btn.DisabledState.FillColor = Color.FromArgb(248, 250, 252);
            btn.DisabledState.BorderColor = Color.FromArgb(226, 232, 240);
            btn.DisabledState.Image = TaoIconChevron(sangPhai, coIcon, Color.FromArgb(156, 163, 175));
            if (onClick != null) btn.Click += onClick;
            return btn;
        }

        private void TimNgayGanNhat(bool veNgaySau)
        {
            try
            {
                object kq = veNgaySau
                    ? DatabaseHelper.ExecuteQuery(
                        "SELECT MIN(ThoiGian) FROM NHATKYHOATDONG WHERE ThoiGian >= @Tu",
                        new SqlParameter[] { new SqlParameter("@Tu", ngAuditXem.Date.AddDays(1)) }).Rows[0][0]
                    : DatabaseHelper.ExecuteQuery(
                        "SELECT MAX(ThoiGian) FROM NHATKYHOATDONG WHERE ThoiGian < @Tu",
                        new SqlParameter[] { new SqlParameter("@Tu", ngAuditXem.Date) }).Rows[0][0];

                if (kq != DBNull.Value) dtpAudit_Ngay.Value = ((DateTime)kq).Date;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xác định được ngày kế tiếp: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

