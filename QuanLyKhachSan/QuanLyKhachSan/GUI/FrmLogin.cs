using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmLogin : Form
    {
        private bool matKhauDangHien = false;
        private int soLanSai = 0;
        private System.Windows.Forms.Timer? demKhoa;

        public FrmLogin()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin;

            Panel pnlGoldLine = new Panel();
            pnlGoldLine.Location = new System.Drawing.Point(50, 38);
            pnlGoldLine.Size = new System.Drawing.Size(38, 3);
            pnlGoldLine.BackColor = UITheme.Accent;
            pnlRight.Controls.Add(pnlGoldLine);
            pnlGoldLine.BringToFront();

            Panel pnlBrandDivider = new Panel();
            pnlBrandDivider.Location = new System.Drawing.Point(37, 214);
            pnlBrandDivider.Size = new System.Drawing.Size(42, 2);
            pnlBrandDivider.BackColor = UITheme.Accent;
            pnlBrand.Controls.Add(pnlBrandDivider);
            pnlBrandDivider.BringToFront();
        }

        private void btnHienMatKhau_Click(object sender, EventArgs e)
        {
            matKhauDangHien = !matKhauDangHien;
            txtPass.PasswordChar = matKhauDangHien ? '\0' : '●';
            btnHienMatKhau.Text = matKhauDangHien ? "Ẩn" : "Hiện";
            txtPass.Focus();
            txtPass.SelectionStart = txtPass.Text.Length;
            txtPass.SelectionLength = 0;
        }

        private void PnlBrand_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                pnlBrand.ClientRectangle,
                UITheme.ForestDark,
                UITheme.SidebarBg,
                System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal))
            {
                e.Graphics.FillRectangle(brush, pnlBrand.ClientRectangle);
            }

            using (var glow = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(20, 255, 255, 255)))
            {
                e.Graphics.FillEllipse(glow, pnlBrand.Width - 150, -70, 230, 230);
                e.Graphics.FillEllipse(glow, -90, pnlBrand.Height - 130, 190, 190);
            }

            using (var pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(55, 255, 255, 255), 1))
            {
                e.Graphics.DrawLine(pen, pnlBrand.Width - 1, 0, pnlBrand.Width - 1, pnlBrand.Height);
            }
        }

        private void KhoaDangNhap()
        {
            soLanSai = 0;
            int conLai = 30;
            string chuNutGoc = btnLogin.Text;
            btnLogin.Enabled = false;
            txtPass.Enabled = false;
            demKhoa?.Stop();
            demKhoa = new System.Windows.Forms.Timer { Interval = 1000 };
            btnLogin.Text = "Thử lại sau 30 giây";
            demKhoa.Tick += (s, e) =>
            {
                conLai--;
                if (conLai <= 0)
                {
                    demKhoa!.Stop();
                    btnLogin.Enabled = true;
                    btnLogin.Text = chuNutGoc;
                    txtPass.Enabled = true;
                    txtPass.Focus();
                }
                else
                {
                    btnLogin.Text = $"Thử lại sau {conLai} giây";
                }
            };
            demKhoa.Start();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUser.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPass.Focus();
                return;
            }

            string query = @"SELECT NV.MaNV, NV.HoTen, NV.MatKhau, CV.TenChucVu 
                             FROM NHANVIEN NV 
                             JOIN CHUCVU CV ON NV.MaChucVu = CV.MaChucVu 
                             WHERE NV.TenDangNhap = @User AND NV.TrangThai = N'Hoạt động'";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@User", username)
            };

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0 &&
                    PasswordHasher.VerifyPassword(password, dt.Rows[0]["MatKhau"].ToString() ?? ""))
                {
                    Session.MaNV = Convert.ToInt32(dt.Rows[0]["MaNV"]);
                    Session.HoTen = dt.Rows[0]["HoTen"].ToString();
                    Session.TenChucVu = dt.Rows[0]["TenChucVu"].ToString();
                    soLanSai = 0;

                    AuditLog.Ghi("Đăng nhập", $"Tài khoản '{username}' đăng nhập thành công ({Session.TenChucVu}).");

                    MessageBox.Show($"Đăng nhập thành công!\nXin chào: {Session.HoTen} ({Session.TenChucVu})",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    AuditLog.Ghi("Đăng nhập thất bại", $"Sai tên đăng nhập/mật khẩu với tài khoản '{username}'.");
                    soLanSai++;
                    bool biKhoa = soLanSai >= 5;
                    MessageBox.Show(biKhoa
                                        ? "Sai quá 5 lần liên tiếp — tạm khóa đăng nhập 30 giây."
                                        : "Tên đăng nhập hoặc mật khẩu không chính xác!" +
                                          (soLanSai >= 3 ? $"\nCòn {5 - soLanSai} lần thử trước khi bị khóa 30 giây." : ""),
                                    "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPass.Clear();
                    txtPass.Focus();
                    if (biKhoa) KhoaDangNhap();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}