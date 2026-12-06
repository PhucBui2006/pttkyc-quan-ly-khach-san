using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        public void LoadSettingsView()
        {
            SetActiveNav(btnNavSettings);
            pnlContent.Controls.Clear();
            pnlContent.BackColor = UITheme.AppBg;

            Color mauTieuDe = Color.FromArgb(30, 64, 175);
            Guna.UI2.WinForms.Guna2Panel pnlHeader = new Guna.UI2.WinForms.Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                FillColor = UITheme.CardBg,
                BorderColor = UITheme.CardBorder,
                BorderThickness = 1,
                Padding = new Padding(24, 0, 24, 0)
            };

            FlowLayoutPanel flowHeader = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 18, 0, 0)
            };
            flowHeader.Controls.Add(new PictureBox
            {
                Image = TaoAnhBieuTuong(NavIcon.CaiDat, mauTieuDe, 28),
                SizeMode = PictureBoxSizeMode.CenterImage,
                Size = new Size(32, 32),
                Margin = new Padding(0, 0, 10, 0),
                BackColor = Color.Transparent
            });
            flowHeader.Controls.Add(new Label
            {
                Text = "CÀI ĐẶT HỆ THỐNG",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = mauTieuDe,
                AutoSize = true,
                Margin = new Padding(0, 2, 0, 0),
                BackColor = Color.Transparent
            });
            pnlHeader.Controls.Add(flowHeader);
            pnlContent.Controls.Add(pnlHeader);

            Panel pnlBody = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UITheme.AppBg,
                Padding = new Padding(24),
                AutoScroll = true
            };
            pnlContent.Controls.Add(pnlBody);
            pnlBody.BringToFront();

            Panel pnlKhung = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(24),
                AutoScroll = true
            };
            pnlKhung.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle r = new Rectangle(1, 1, pnlKhung.Width - 3, pnlKhung.Height - 3);
                using GraphicsPath path = TaoDuongBoGoc(r, 12);
                using Pen pen = new Pen(Color.FromArgb(148, 163, 184), 2f);
                e.Graphics.DrawPath(pen, path);
            };
            pnlKhung.Resize += (s, e) => pnlKhung.Invalidate();
            pnlBody.Controls.Add(pnlKhung);

            FlowLayoutPanel flowIcons = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                BackColor = Color.Transparent,
                Padding = new Padding(4)
            };
            pnlKhung.Controls.Add(flowIcons);

            flowIcons.Controls.Add(TaoMucDesktop(
                TaoIconDesktopTang(112),
                "Tầng",
                MoQuanLyTang));

            flowIcons.Controls.Add(TaoMucDesktop(
                TaoIconDesktopGioiHanPhong(112),
                "Giới hạn số phòng",
                MoCauHinhGioiHanPhong));
        }

        private static Panel TaoMucDesktop(Image icon, string tieuDe, Action onClick)
        {
            Panel card = new Panel
            {
                Width = 220,
                Height = 195,
                Margin = new Padding(0, 0, 28, 24),
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Padding = new Padding(12)
            };

            Color vienThuong = Color.FromArgb(148, 163, 184);
            Color vienHover = Color.FromArgb(37, 99, 235);
            bool dangHover = false;

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle r = new Rectangle(1, 1, card.Width - 3, card.Height - 3);
                using GraphicsPath path = TaoDuongBoGoc(r, 12);
                using SolidBrush nen = new SolidBrush(dangHover ? Color.FromArgb(239, 246, 255) : Color.White);
                using Pen pen = new Pen(dangHover ? vienHover : vienThuong, 2f);
                e.Graphics.FillPath(nen, path);
                e.Graphics.DrawPath(pen, path);
            };

            PictureBox pic = new PictureBox
            {
                Image = icon,
                SizeMode = PictureBoxSizeMode.CenterImage,
                Size = new Size(196, 124),
                Location = new Point(12, 16),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };

            Label lblTitle = new Label
            {
                Text = tieuDe,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(200, 34),
                Location = new Point(10, 146),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };

            void GanSuKien(Control c)
            {
                c.Click += (s, e) => onClick();
                c.MouseEnter += (s, e) => { dangHover = true; card.Invalidate(); };
                c.MouseLeave += (s, e) =>
                {
                    Point p = card.PointToClient(Cursor.Position);
                    if (!card.ClientRectangle.Contains(p))
                    {
                        dangHover = false;
                        card.Invalidate();
                    }
                };
            }

            GanSuKien(card);
            GanSuKien(pic);
            GanSuKien(lblTitle);

            card.Controls.Add(pic);
            card.Controls.Add(lblTitle);
            return card;
        }

        private static GraphicsPath TaoDuongBoGoc(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static Bitmap TaoIconDesktopTang(int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float s = size / 64f;
            // Tòa nhà nhiều tầng đa sắc
            using SolidBrush bNen = new SolidBrush(Color.FromArgb(219, 234, 254));
            g.FillEllipse(bNen, 4 * s, 4 * s, 56 * s, 56 * s);

            using SolidBrush bRoof = new SolidBrush(Color.FromArgb(30, 64, 175));
            using SolidBrush bT3 = new SolidBrush(Color.FromArgb(59, 130, 246));
            using SolidBrush bT2 = new SolidBrush(Color.FromArgb(16, 185, 129));
            using SolidBrush bT1 = new SolidBrush(Color.FromArgb(245, 158, 11));
            using SolidBrush bWin = new SolidBrush(Color.White);

            // Mái
            g.FillPolygon(bRoof, new[]
            {
                new PointF(32 * s, 10 * s),
                new PointF(14 * s, 20 * s),
                new PointF(50 * s, 20 * s)
            });

            // 3 tầng xếp chồng
            g.FillRectangle(bT3, 16 * s, 21 * s, 32 * s, 10 * s);
            g.FillRectangle(bT2, 14 * s, 33 * s, 36 * s, 10 * s);
            g.FillRectangle(bT1, 12 * s, 45 * s, 40 * s, 11 * s);

            // Cửa sổ nhỏ
            for (int i = 0; i < 3; i++)
                g.FillRectangle(bWin, (20 + i * 9) * s, 23.5f * s, 5 * s, 5 * s);
            for (int i = 0; i < 4; i++)
                g.FillRectangle(bWin, (18 + i * 8) * s, 35.5f * s, 4.5f * s, 5 * s);
            for (int i = 0; i < 4; i++)
                g.FillRectangle(bWin, (16 + i * 9) * s, 48 * s, 5 * s, 5 * s);

            return bmp;
        }

        private static Bitmap TaoIconDesktopGioiHanPhong(int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float s = size / 64f;
            using SolidBrush bNen = new SolidBrush(Color.FromArgb(254, 243, 199));
            g.FillEllipse(bNen, 4 * s, 4 * s, 56 * s, 56 * s);

            // Cánh cửa phòng màu xanh đậm + tay nắm vàng
            using SolidBrush bDoor = new SolidBrush(Color.FromArgb(15, 118, 110));
            using SolidBrush bFrame = new SolidBrush(Color.FromArgb(20, 184, 166));
            g.FillRectangle(bFrame, 15 * s, 12 * s, 26 * s, 40 * s);
            g.FillRectangle(bDoor, 18 * s, 15 * s, 20 * s, 37 * s);
            using SolidBrush bKnob = new SolidBrush(Color.FromArgb(250, 204, 21));
            g.FillEllipse(bKnob, 32 * s, 32 * s, 4 * s, 4 * s);

            // Bánh răng cài đặt màu cam-đỏ góc phải dưới
            float cx = 44 * s, cy = 44 * s;
            using SolidBrush bGear = new SolidBrush(Color.FromArgb(234, 88, 12));
            for (int i = 0; i < 8; i++)
            {
                double ang = i * Math.PI / 4.0;
                float tx = cx + (float)Math.Cos(ang) * 9.5f * s;
                float ty = cy + (float)Math.Sin(ang) * 9.5f * s;
                g.FillEllipse(bGear, tx - 2.3f * s, ty - 2.3f * s, 4.6f * s, 4.6f * s);
            }
            g.FillEllipse(bGear, cx - 7.5f * s, cy - 7.5f * s, 15 * s, 15 * s);
            using SolidBrush bCenter = new SolidBrush(Color.White);
            g.FillEllipse(bCenter, cx - 3.5f * s, cy - 3.5f * s, 7 * s, 7 * s);

            return bmp;
        }

        private void MoQuanLyTang()
        {
            using Form frm = new Form
            {
                Text = "Quản lý tầng",
                Size = new Size(560, 440),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5F)
            };
            UITheme.ApplyTitleBar(frm);

            DataGridView dgv = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(504, 260),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            TextBox txtTenTang = new TextBox
            {
                Location = new Point(20, 298),
                Size = new Size(240, 28),
                PlaceholderText = "Nhập tên tầng (VD: Tầng 4)"
            };

            Button btnThem = new Button
            {
                Text = "Thêm tầng",
                Location = new Point(272, 296),
                Size = new Size(80, 32),
                BackColor = MauNutThem,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnThem.FlatAppearance.BorderSize = 0;

            Button btnSua = new Button
            {
                Text = "Đổi tên",
                Location = new Point(358, 296),
                Size = new Size(80, 32),
                BackColor = MauNutSua,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSua.FlatAppearance.BorderSize = 0;

            Button btnXoa = new Button
            {
                Text = "Xóa",
                Location = new Point(444, 296),
                Size = new Size(80, 32),
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnXoa.FlatAppearance.BorderSize = 0;

            Label lblGhiChu = new Label
            {
                Text = "Lưu ý: Tên tầng nên chứa số thứ tự (VD: Tầng 1, Tầng 2...) để hệ thống đánh số phòng tự động.",
                Location = new Point(20, 342),
                Size = new Size(504, 40),
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 8.5F)
            };

            void TaiLai()
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(@"
                    SELECT T.MaTang, T.TenTang, COUNT(P.MaPhong) AS SoPhong
                    FROM TANG T
                    LEFT JOIN PHONG P ON P.MaTang = T.MaTang
                    GROUP BY T.MaTang, T.TenTang
                    ORDER BY TRY_CAST(SUBSTRING(T.TenTang, PATINDEX('%[0-9]%', T.TenTang), 10) AS INT), T.TenTang");
                dgv.DataSource = dt;
                if (dgv.Columns.Contains("MaTang"))
                    dgv.Columns["MaTang"].Visible = false;
                if (dgv.Columns.Contains("TenTang"))
                    dgv.Columns["TenTang"].HeaderText = "Tên tầng";
                if (dgv.Columns.Contains("SoPhong"))
                {
                    dgv.Columns["SoPhong"].HeaderText = "Số phòng hiện có";
                    dgv.Columns["SoPhong"].FillWeight = 45;
                }
            }

            dgv.SelectionChanged += (s, e) =>
            {
                if (dgv.CurrentRow?.Cells["TenTang"]?.Value != null)
                    txtTenTang.Text = dgv.CurrentRow.Cells["TenTang"].Value.ToString();
            };

            btnThem.Click += (s, e) =>
            {
                string ten = txtTenTang.Text.Trim();
                if (string.IsNullOrEmpty(ten))
                {
                    MessageBox.Show("Vui lòng nhập tên tầng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    DatabaseHelper.ExecuteNonQuery("INSERT INTO TANG (TenTang) VALUES (@ten)",
                        new[] { new SqlParameter("@ten", ten) });
                    txtTenTang.Clear();
                    TaiLai();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Không thể thêm tầng: " + ModuleHelper.MoLoi(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnSua.Click += (s, e) =>
            {
                if (dgv.CurrentRow?.Cells["MaTang"]?.Value == null) return;
                int maTang = Convert.ToInt32(dgv.CurrentRow.Cells["MaTang"].Value);
                string ten = txtTenTang.Text.Trim();
                if (string.IsNullOrEmpty(ten))
                {
                    MessageBox.Show("Vui lòng nhập tên tầng mới.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    DatabaseHelper.ExecuteNonQuery("UPDATE TANG SET TenTang = @ten WHERE MaTang = @id",
                        new[] { new SqlParameter("@ten", ten), new SqlParameter("@id", maTang) });
                    TaiLai();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Không thể đổi tên tầng: " + ModuleHelper.MoLoi(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnXoa.Click += (s, e) =>
            {
                if (dgv.CurrentRow?.Cells["MaTang"]?.Value == null) return;
                int maTang = Convert.ToInt32(dgv.CurrentRow.Cells["MaTang"].Value);
                int soPhong = Convert.ToInt32(dgv.CurrentRow.Cells["SoPhong"].Value);
                string ten = dgv.CurrentRow.Cells["TenTang"].Value?.ToString() ?? "";
                if (soPhong > 0)
                {
                    MessageBox.Show($"Không thể xóa '{ten}' vì đang có {soPhong} phòng thuộc tầng này.",
                        "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show($"Bạn có chắc muốn xóa '{ten}'?", "Xác nhận xóa",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                try
                {
                    DatabaseHelper.ExecuteNonQuery("DELETE FROM TANG WHERE MaTang = @id",
                        new[] { new SqlParameter("@id", maTang) });
                    txtTenTang.Clear();
                    TaiLai();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Không thể xóa tầng: " + ModuleHelper.MoLoi(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            frm.Controls.Add(dgv);
            frm.Controls.Add(txtTenTang);
            frm.Controls.Add(btnThem);
            frm.Controls.Add(btnSua);
            frm.Controls.Add(btnXoa);
            frm.Controls.Add(lblGhiChu);

            TaiLai();
            frm.ShowDialog(this);
        }

        private void MoCauHinhGioiHanPhong()
        {
            int hienTai = CauHinhHeThong.LaySoPhongToiDaMotTang();
            int toiThieu = 1;
            try
            {
                toiThieu = Math.Max(1, CauHinhHeThong.LayThuTuPhongLonNhatHienTai());
            }
            catch
            {
                // Giữ tối thiểu = 1 nếu chưa đọc được bảng PHONG
            }

            using Form frm = new Form
            {
                Text = "Cấu hình giới hạn số phòng",
                Size = new Size(440, 250),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5F)
            };
            UITheme.ApplyTitleBar(frm);

            Label lblMoTa = new Label
            {
                Text = "Số phòng tối đa trên mỗi tầng (1 – 99):",
                Location = new Point(24, 24),
                Size = new Size(380, 24),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42)
            };

            NumericUpDown numGioiHan = new NumericUpDown
            {
                Location = new Point(24, 58),
                Size = new Size(160, 32),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Minimum = toiThieu,
                Maximum = CauHinhHeThong.GioiHanToiDa,
                Value = Math.Clamp(hienTai, toiThieu, CauHinhHeThong.GioiHanToiDa)
            };

            Label lblGhiChu = new Label
            {
                Text = $"Giới hạn tối thiểu hiện tại là {toiThieu} (dựa theo số thứ tự phòng lớn nhất đang có trong hệ thống).",
                Location = new Point(24, 102),
                Size = new Size(380, 44),
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 8.5F)
            };

            Button btnLuu = new Button
            {
                Text = "Lưu cấu hình",
                Location = new Point(24, 158),
                Size = new Size(130, 36),
                BackColor = MauNutThem,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLuu.FlatAppearance.BorderSize = 0;

            Button btnHuy = new Button
            {
                Text = "Đóng",
                Location = new Point(164, 158),
                Size = new Size(90, 36),
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(15, 23, 42),
                FlatStyle = FlatStyle.Flat
            };
            btnHuy.FlatAppearance.BorderSize = 0;

            btnLuu.Click += (s, e) =>
            {
                try
                {
                    int moi = (int)numGioiHan.Value;
                    CauHinhHeThong.LuuSoPhongToiDaMotTang(moi);
                    MessageBox.Show($"Đã cập nhật giới hạn tối đa {moi} phòng / tầng.",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frm.DialogResult = DialogResult.OK;
                    frm.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể lưu cấu hình: " + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnHuy.Click += (s, e) => frm.Close();

            frm.Controls.Add(lblMoTa);
            frm.Controls.Add(numGioiHan);
            frm.Controls.Add(lblGhiChu);
            frm.Controls.Add(btnLuu);
            frm.Controls.Add(btnHuy);
            frm.ShowDialog(this);
        }
    }
}
