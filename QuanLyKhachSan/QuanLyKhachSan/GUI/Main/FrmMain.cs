using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        private Panel pnlHeader;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Panel pnlHeaderBrand = null!;
        private Label lblUserInfo;
        private Guna.UI2.WinForms.Guna2Panel pnlHeaderUserCard;
        private Guna.UI2.WinForms.Guna2Button btnLogout;
        private SidebarNavButton btnNavDashboard;
        private SidebarNavButton btnNavRoomMap;
        private SidebarNavButton btnNavRooms;
        private SidebarNavButton btnNavRoomTypes;
        private SidebarNavButton btnNavCustomers;
        private SidebarNavButton btnNavServices;
        private SidebarNavButton btnNavServiceUsage;
        private SidebarNavButton btnNavPromotions;
        private SidebarNavButton btnNavEmployees;
        private SidebarNavButton btnNavPayment;
        private SidebarNavButton btnNavCongNo;
        private SidebarNavButton btnNavStatistics;
        private SidebarNavButton btnNavBooking;
        private SidebarNavButton btnNavAudit;
        private SidebarNavButton btnNavInvoices;
        private SidebarNavButton btnNavSettings;
        private SidebarNavButton[] navButtons = Array.Empty<SidebarNavButton>();

        private enum NavIcon
        {
            TongQuan,
            SoDoPhong,
            DatPhong,
            Phong,
            LoaiPhong,
            KhachHang,
            DichVu,
            SuDungDichVu,
            KhuyenMai,
            ThanhToan,
            CongNo,
            ThongKe,
            NhanVien,
            NhatKy,
            TraCuuHoaDon,
            CaiDat,
            DangXuat
        }

        private Image? anhDangXuat;

        private const int HeaderPadRight = 20;
        private const int HeaderGapItems = 14;

        public FrmMain()
        {
            this.DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            UpdateStyles();

            InitializeCustomLayout();
            ApDungPhanQuyen();
            LoadDashboardView();
            this.WindowState = FormWindowState.Maximized;

            pnlHeader.Dock = DockStyle.Top;
            pnlSidebar.Dock = DockStyle.Left;
            pnlContent.Dock = DockStyle.Fill;
        }

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_BORDER_COLOR = 34;
        private const int DWMWA_CAPTION_COLOR = 35;
        private const int DWMWA_TEXT_COLOR = 36;
        private const int WM_SETREDRAW = 11;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int wMsg, bool wParam, int lParam);

        private void ChuyenTrang(Action hanhDong)
        {
            if (pnlContent == null)
            {
                hanhDong();
                return;
            }

            try
            {
                pnlContent.SuspendLayout();
                if (pnlContent.IsHandleCreated)
                    SendMessage(pnlContent.Handle, WM_SETREDRAW, false, 0);

                hanhDong();
            }
            finally
            {
                pnlContent.ResumeLayout(true);
                if (pnlContent.IsHandleCreated)
                {
                    SendMessage(pnlContent.Handle, WM_SETREDRAW, true, 0);
                    pnlContent.Refresh();
                }
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApDungMauThanhTieuDe();
            GanBieuTuongDangXuat();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApDungPhanQuyen();
        }

        private void ApDungMauThanhTieuDe()
        {
            if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000)) return;

            int macDinh = -1;
            DwmSetWindowAttribute(Handle, DWMWA_CAPTION_COLOR, ref macDinh, sizeof(int));
            DwmSetWindowAttribute(Handle, DWMWA_TEXT_COLOR, ref macDinh, sizeof(int));
            DwmSetWindowAttribute(Handle, DWMWA_BORDER_COLOR, ref macDinh, sizeof(int));
            int bat = 0;
            DwmSetWindowAttribute(Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref bat, sizeof(int));
        }

        private void InitializeCustomLayout()
        {
            this.Text = "Hệ thống Quản lý Khách sạn Cao Cấp - Grand Luxury Hotel";
            this.Size = new Size(1300, 780);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1150, 700);

            const int barItemH = 34;
            Color headerBg = SidebarBg;

            pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 50;
            pnlHeader.BackColor = headerBg;
            this.Controls.Add(pnlHeader);

            pnlHeaderBrand = new Panel();
            pnlHeaderBrand.Dock = DockStyle.Left;
            pnlHeaderBrand.Width = 264;
            pnlHeaderBrand.BackColor = headerBg;

            Label lblBrand = new Label();
            lblBrand.Text = "Quản lý khách sạn";
            lblBrand.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Dock = DockStyle.Fill;
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            pnlHeaderBrand.Controls.Add(lblBrand);

            Panel pnlBrandSep = new Panel();
            pnlBrandSep.Dock = DockStyle.Right;
            pnlBrandSep.Width = 1;
            pnlBrandSep.BackColor = SidebarDivider;
            pnlHeaderBrand.Controls.Add(pnlBrandSep);
            pnlHeader.Controls.Add(pnlHeaderBrand);

            pnlHeaderUserCard = new Guna.UI2.WinForms.Guna2Panel();
            pnlHeaderUserCard.FillColor = Color.Transparent;
            pnlHeaderUserCard.BackColor = Color.Transparent;
            pnlHeaderUserCard.BorderThickness = 0;
            pnlHeaderUserCard.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            Guna.UI2.WinForms.Guna2CircleButton avatar = new Guna.UI2.WinForms.Guna2CircleButton();
            avatar.Size = new Size(32, 32);
            avatar.FillColor = Color.FromArgb(219, 234, 254);
            avatar.BorderColor = Color.White;
            avatar.BorderThickness = 1;
            avatar.Image = TaiIconTuResource("kpi_dango.png") ?? TaoAvatarMacDinh(28);
            avatar.ImageSize = new Size(22, 22);
            avatar.ImageAlign = HorizontalAlignment.Center;
            avatar.TabStop = false;
            avatar.Cursor = Cursors.Default;
            pnlHeaderUserCard.Controls.Add(avatar);

            string hoTen = string.IsNullOrEmpty(Session.HoTen) ? "Người dùng" : Session.HoTen;
            string tenChucVu = string.IsNullOrEmpty(Session.TenChucVu) ? "Quản lý" : Session.TenChucVu;

            lblUserInfo = new Label();
            lblUserInfo.Text = $"{hoTen} · {tenChucVu}";
            lblUserInfo.UseMnemonic = false;
            lblUserInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUserInfo.ForeColor = Color.White;
            lblUserInfo.AutoSize = true;
            lblUserInfo.BackColor = Color.Transparent;
            pnlHeaderUserCard.Controls.Add(lblUserInfo);

            Size szName = TextRenderer.MeasureText(lblUserInfo.Text, lblUserInfo.Font);
            int userTextLeft = avatar.Width + 10;
            pnlHeaderUserCard.Size = new Size(userTextLeft + szName.Width + 6, barItemH);
            avatar.Location = new Point(0, (barItemH - avatar.Height) / 2);
            lblUserInfo.Location = new Point(userTextLeft, (barItemH - szName.Height) / 2);
            pnlHeader.Controls.Add(pnlHeaderUserCard);

            btnLogout = new Guna.UI2.WinForms.Guna2Button();
            btnLogout.Text = "Đăng xuất";
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.FillColor = SidebarDark;
            btnLogout.ForeColor = Color.White;
            btnLogout.BorderColor = SidebarDivider;
            btnLogout.BorderThickness = 1;
            btnLogout.BorderRadius = 0;
            btnLogout.Size = new Size(106, barItemH);
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Animated = true;
            btnLogout.TextAlign = HorizontalAlignment.Center;
            btnLogout.ImageAlign = HorizontalAlignment.Left;
            btnLogout.ImageOffset = new Point(10, 0);
            btnLogout.TextOffset = new Point(10, 0);
            btnLogout.HoverState.FillColor = Color.FromArgb(220, 38, 38);
            btnLogout.HoverState.ForeColor = Color.White;
            btnLogout.Click += (s, e) => {
                if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    AuditLog.Ghi("Đăng xuất", $"Tài khoản '{Session.HoTen}' đăng xuất khỏi hệ thống.");
                    Session.Reset();
                    Session.DangXuat = true;
                    this.Close();
                }
            };
            pnlHeader.Controls.Add(btnLogout);

            Panel pnlHeaderLine = new Panel();
            pnlHeaderLine.Dock = DockStyle.Bottom;
            pnlHeaderLine.Height = 1;
            pnlHeaderLine.BackColor = SidebarDark;
            pnlHeader.Controls.Add(pnlHeaderLine);

            pnlHeader.Resize += (s, e) => CapNhatViTriHeader();
            CapNhatViTriHeader();

            InitializeSidebar();

            pnlContent = new Panel();
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BackColor = UITheme.AppBg;
            UITheme.BatDoubleBuffered(pnlContent);
            this.Controls.Add(pnlContent);

            pnlHeader.SendToBack();
            pnlSidebar.BringToFront();
            pnlContent.BringToFront();
        }

        private int GetCurrentMaNV()
        {
            return CurrentUser.GetMaNV();
        }

        private static string LayChuVietTat(string hoTen)
        {
            if (string.IsNullOrWhiteSpace(hoTen)) return "?";
            string[] words = hoTen.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 1) return words[0].Substring(0, 1).ToUpperInvariant();
            return string.Concat(
                words[0].Substring(0, 1),
                words[words.Length - 1].Substring(0, 1)).ToUpperInvariant();
        }

        private static Image TaoAvatarMacDinh(int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (SolidBrush nen = new SolidBrush(Color.FromArgb(226, 232, 240)))
                    g.FillEllipse(nen, 0, 0, size - 1, size - 1);

                using (System.Drawing.Drawing2D.GraphicsPath vongTron = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    vongTron.AddEllipse(0, 0, size - 1, size - 1);
                    g.SetClip(vongTron);
                    using SolidBrush nguoi = new SolidBrush(Color.FromArgb(100, 116, 139));
                    g.FillEllipse(nguoi, size * 0.34f, size * 0.20f, size * 0.32f, size * 0.32f);
                    g.FillEllipse(nguoi, size * 0.14f, size * 0.58f, size * 0.72f, size * 0.60f);
                }
            }
            return bmp;
        }

        private void ShowModule(Control module)
        {
            pnlContent.SuspendLayout();
            Control[] cu = new Control[pnlContent.Controls.Count];
            pnlContent.Controls.CopyTo(cu, 0);
            pnlContent.Controls.Clear();
            pnlContent.BackColor = UITheme.AppBg;
            module.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(module);
            pnlContent.ResumeLayout();

            if (this.IsHandleCreated)
            {
                this.BeginInvoke(new Action(() =>
                {
                    foreach (Control c in cu) c.Dispose();
                }));
            }
            else
            {
                foreach (Control c in cu) c.Dispose();
            }
        }

        private void GanBieuTuongDangXuat()
        {
            if (btnLogout == null) return;

            int co = Math.Max(18, (int)Math.Round(20f * DeviceDpi / 96f));
            Image moi = TaoAnhBieuTuong(NavIcon.DangXuat, Color.White, co);
            Image? cu = anhDangXuat;
            anhDangXuat = moi;

            btnLogout.ImageSize = new Size(co, co);
            btnLogout.Image = moi;
            btnLogout.HoverState.Image = moi;
            btnLogout.ImageOffset = new Point(16, 0);
            btnLogout.TextOffset = new Point((co + 8) / 2, 0);

            int textW = TextRenderer.MeasureText(btnLogout.Text, btnLogout.Font).Width;
            int rong = Math.Max(130, 16 + co + 8 + textW + 16);
            btnLogout.Size = new Size(rong, btnLogout.Height);

            if (pnlHeader != null)
            {
                CapNhatViTriHeader();
            }

            cu?.Dispose();
        }

        private static Image TaoAnhBieuTuong(NavIcon icon, Color mau, int kichThuoc)
        {
            Image? tuResource = TaiIconTuResource($"{icon.ToString().ToLowerInvariant()}.png");
            if (tuResource != null) return tuResource;

            Bitmap bmp = new Bitmap(kichThuoc, kichThuoc);
            if (icon == NavIcon.CaiDat)
            {
                using Graphics g = Graphics.FromImage(bmp);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                float cx = kichThuoc / 2f, cy = kichThuoc / 2f;
                float rOuter = kichThuoc * 0.42f, rInner = kichThuoc * 0.30f;
                using SolidBrush b = new SolidBrush(mau);
                for (int i = 0; i < 8; i++)
                {
                    double ang = i * Math.PI / 4.0;
                    float tx = cx + (float)Math.Cos(ang) * rOuter;
                    float ty = cy + (float)Math.Sin(ang) * rOuter;
                    float sz = kichThuoc * 0.16f;
                    g.FillEllipse(b, tx - sz / 2f, ty - sz / 2f, sz, sz);
                }
                g.FillEllipse(b, cx - rInner, cy - rInner, rInner * 2, rInner * 2);
                using SolidBrush hole = new SolidBrush(Color.Transparent);
                g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                float rHole = kichThuoc * 0.13f;
                g.FillEllipse(hole, cx - rHole, cy - rHole, rHole * 2, rHole * 2);
            }
            return bmp;
        }

        private bool CoQuyen(string chucNang)
        {
            return QuyenHan.ChoPhep(Session.TenChucVu, chucNang);
        }

        private void CapNhatViTriHeader()
        {
            if (pnlHeader == null || btnLogout == null || pnlHeaderUserCard == null) return;

            int headerH = pnlHeader.Height;
            int rightEdge = pnlHeader.ClientSize.Width - HeaderPadRight;

            btnLogout.Location = new Point(rightEdge - btnLogout.Width, (headerH - btnLogout.Height) / 2);
            pnlHeaderUserCard.Location = new Point(btnLogout.Left - HeaderGapItems - pnlHeaderUserCard.Width, (headerH - pnlHeaderUserCard.Height) / 2);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                anhDangXuat?.Dispose();
                anhDangXuat = null;
            }
            base.Dispose(disposing);
        }
    }
}

