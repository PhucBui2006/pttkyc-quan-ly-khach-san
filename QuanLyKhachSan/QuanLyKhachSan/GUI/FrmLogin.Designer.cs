namespace QuanLyKhachSan
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            txtUser = new Guna.UI2.WinForms.Guna2TextBox();
            txtPass = new Guna.UI2.WinForms.Guna2TextBox();
            btnLogin = new Guna.UI2.WinForms.Guna2Button();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblUser = new Label();
            lblPass = new Label();
            pnlBrand = new Panel();
            lblVersion = new Label();
            lblFeature3 = new Label();
            lblFeature2 = new Label();
            lblFeature1 = new Label();
            lblBrandSub = new Label();
            lblBrandName = new Label();
            lblBrandIcon = new Label();
            lblSecurity = new Label();
            pnlRight = new Panel();
            btnHienMatKhau = new Guna.UI2.WinForms.Guna2Button();
            pnlBrand.SuspendLayout();
            pnlRight.SuspendLayout();
            SuspendLayout();
            // 
            // txtUser
            // 
            txtUser.BorderColor = Color.FromArgb(209, 213, 219);
            txtUser.BorderRadius = 0;
            txtUser.Cursor = Cursors.IBeam;
            txtUser.CustomizableEdges = customizableEdges1;
            txtUser.DefaultText = "";
            txtUser.FocusedState.BorderColor = Color.FromArgb(37, 99, 235);
            txtUser.Font = new Font("Segoe UI", 10.5F);
            txtUser.ForeColor = Color.FromArgb(15, 23, 42);
            txtUser.HoverState.BorderColor = Color.FromArgb(29, 78, 216);
            txtUser.Location = new Point(62, 262);
            txtUser.Margin = new Padding(5, 8, 5, 8);
            txtUser.Name = "txtUser";
            txtUser.PlaceholderForeColor = Color.FromArgb(156, 163, 175);
            txtUser.PlaceholderText = "Nhập tên đăng nhập...";
            txtUser.SelectedText = "";
            txtUser.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtUser.Size = new Size(462, 66);
            txtUser.TabIndex = 1;
            // 
            // txtPass
            // 
            txtPass.BorderColor = Color.FromArgb(209, 213, 219);
            txtPass.BorderRadius = 0;
            txtPass.Cursor = Cursors.IBeam;
            txtPass.CustomizableEdges = customizableEdges3;
            txtPass.DefaultText = "";
            txtPass.FocusedState.BorderColor = Color.FromArgb(37, 99, 235);
            txtPass.Font = new Font("Segoe UI", 10.5F);
            txtPass.ForeColor = Color.FromArgb(15, 23, 42);
            txtPass.HoverState.BorderColor = Color.FromArgb(29, 78, 216);
            txtPass.Location = new Point(62, 395);
            txtPass.Margin = new Padding(5, 8, 5, 8);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '●';
            txtPass.PlaceholderForeColor = Color.FromArgb(156, 163, 175);
            txtPass.PlaceholderText = "Nhập mật khẩu...";
            txtPass.SelectedText = "";
            txtPass.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtPass.Size = new Size(462, 66);
            txtPass.TabIndex = 2;
            // 
            // btnLogin
            // 
            btnLogin.Animated = true;
            btnLogin.BorderRadius = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.CustomizableEdges = customizableEdges5;
            btnLogin.FillColor = Color.FromArgb(37, 99, 235);
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.HoverState.FillColor = Color.FromArgb(29, 78, 216);
            btnLogin.Location = new Point(62, 523);
            btnLogin.Margin = new Padding(4, 5, 4, 5);
            btnLogin.Name = "btnLogin";
            btnLogin.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnLogin.Size = new Size(462, 72);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "ĐĂNG NHẬP HỆ THỐNG";
            btnLogin.Click += btnLogin_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(62, 81);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(393, 45);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitle.Location = new Point(65, 147);
            lblSubtitle.Margin = new Padding(4, 0, 4, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(374, 25);
            lblSubtitle.TabIndex = 6;
            lblSubtitle.Text = "Vui lòng nhập tài khoản nhân viên của bạn";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUser.ForeColor = Color.FromArgb(75, 85, 99);
            lblUser.Location = new Point(62, 219);
            lblUser.Margin = new Padding(4, 0, 4, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(149, 25);
            lblUser.TabIndex = 5;
            lblUser.Text = "Tên đăng nhập:";
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPass.ForeColor = Color.FromArgb(75, 85, 99);
            lblPass.Location = new Point(62, 352);
            lblPass.Margin = new Padding(4, 0, 4, 0);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(101, 25);
            lblPass.TabIndex = 4;
            lblPass.Text = "Mật khẩu:";
            // 
            // pnlBrand
            // 
            pnlBrand.BackColor = Color.FromArgb(5, 77, 43);
            pnlBrand.Controls.Add(lblVersion);
            pnlBrand.Controls.Add(lblFeature3);
            pnlBrand.Controls.Add(lblFeature2);
            pnlBrand.Controls.Add(lblFeature1);
            pnlBrand.Controls.Add(lblBrandSub);
            pnlBrand.Controls.Add(lblBrandName);
            pnlBrand.Controls.Add(lblBrandIcon);
            pnlBrand.Dock = DockStyle.Left;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Margin = new Padding(4, 5, 4, 5);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(438, 750);
            pnlBrand.TabIndex = 0;
            pnlBrand.Paint += PnlBrand_Paint;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.BackColor = Color.Transparent;
            lblVersion.Font = new Font("Segoe UI", 8.5F);
            lblVersion.ForeColor = Color.FromArgb(209, 213, 219);
            lblVersion.Location = new Point(46, 672);
            lblVersion.Margin = new Padding(4, 0, 4, 0);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(218, 23);
            lblVersion.TabIndex = 0;
            lblVersion.Text = "Phiên bản v2.5 Professional";
            // 
            // lblFeature3
            // 
            lblFeature3.AutoSize = true;
            lblFeature3.BackColor = Color.Transparent;
            lblFeature3.Font = new Font("Segoe UI", 9.5F);
            lblFeature3.ForeColor = Color.FromArgb(229, 231, 235);
            lblFeature3.Location = new Point(46, 492);
            lblFeature3.Margin = new Padding(4, 0, 4, 0);
            lblFeature3.Name = "lblFeature3";
            lblFeature3.Size = new Size(285, 25);
            lblFeature3.TabIndex = 1;
            lblFeature3.Text = "✓  Báo cáo doanh thu chuẩn xác";
            // 
            // lblFeature2
            // 
            lblFeature2.AutoSize = true;
            lblFeature2.BackColor = Color.Transparent;
            lblFeature2.Font = new Font("Segoe UI", 9.5F);
            lblFeature2.ForeColor = Color.FromArgb(229, 231, 235);
            lblFeature2.Location = new Point(46, 438);
            lblFeature2.Margin = new Padding(4, 0, 4, 0);
            lblFeature2.Name = "lblFeature2";
            lblFeature2.Size = new Size(275, 25);
            lblFeature2.TabIndex = 2;
            lblFeature2.Text = "✓  Check-in & Thanh toán tức thì";
            // 
            // lblFeature1
            // 
            lblFeature1.AutoSize = true;
            lblFeature1.BackColor = Color.Transparent;
            lblFeature1.Font = new Font("Segoe UI", 9.5F);
            lblFeature1.ForeColor = Color.FromArgb(229, 231, 235);
            lblFeature1.Location = new Point(46, 383);
            lblFeature1.Margin = new Padding(4, 0, 4, 0);
            lblFeature1.Name = "lblFeature1";
            lblFeature1.Size = new Size(298, 25);
            lblFeature1.TabIndex = 3;
            lblFeature1.Text = "✓  Quản lý sơ đồ phòng trực quan";
            // 
            // lblBrandSub
            // 
            lblBrandSub.AutoSize = true;
            lblBrandSub.BackColor = Color.Transparent;
            lblBrandSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblBrandSub.ForeColor = Color.White;
            lblBrandSub.Location = new Point(46, 256);
            lblBrandSub.Margin = new Padding(4, 0, 4, 0);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(264, 23);
            lblBrandSub.TabIndex = 4;
            lblBrandSub.Text = "HOTEL & RESORT MANAGEMENT";
            // 
            // lblBrandName
            // 
            lblBrandName.AutoSize = true;
            lblBrandName.BackColor = Color.Transparent;
            lblBrandName.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblBrandName.ForeColor = Color.White;
            lblBrandName.Location = new Point(44, 188);
            lblBrandName.Margin = new Padding(4, 0, 4, 0);
            lblBrandName.Name = "lblBrandName";
            lblBrandName.Size = new Size(282, 46);
            lblBrandName.TabIndex = 5;
            lblBrandName.Text = "GRAND LUXURY";
            // 
            // lblBrandIcon
            // 
            lblBrandIcon.AutoSize = true;
            lblBrandIcon.BackColor = Color.Transparent;
            lblBrandIcon.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            lblBrandIcon.ForeColor = Color.White;
            lblBrandIcon.Location = new Point(44, 66);
            lblBrandIcon.Margin = new Padding(4, 0, 4, 0);
            lblBrandIcon.Name = "lblBrandIcon";
            lblBrandIcon.Size = new Size(109, 81);
            lblBrandIcon.TabIndex = 6;
            lblBrandIcon.Text = "GL";
            // 
            // lblSecurity
            // 
            lblSecurity.AutoSize = true;
            lblSecurity.Font = new Font("Segoe UI", 8.5F);
            lblSecurity.ForeColor = Color.FromArgb(107, 114, 128);
            lblSecurity.Location = new Point(69, 617);
            lblSecurity.Margin = new Padding(4, 0, 4, 0);
            lblSecurity.Name = "lblSecurity";
            lblSecurity.Size = new Size(443, 23);
            lblSecurity.TabIndex = 0;
            lblSecurity.Text = "Hệ thống bảo mật nội bộ dành cho nhân viên khách sạn";
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.FromArgb(244, 247, 245);
            pnlRight.Controls.Add(lblSecurity);
            pnlRight.Controls.Add(btnLogin);
            pnlRight.Controls.Add(txtPass);
            pnlRight.Controls.Add(lblPass);
            pnlRight.Controls.Add(txtUser);
            pnlRight.Controls.Add(lblUser);
            pnlRight.Controls.Add(lblSubtitle);
            pnlRight.Controls.Add(lblTitle);
            pnlRight.Controls.Add(btnHienMatKhau);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(438, 0);
            pnlRight.Margin = new Padding(4, 5, 4, 5);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(600, 750);
            pnlRight.TabIndex = 1;
            // 
            // btnHienMatKhau
            // 
            btnHienMatKhau.BorderRadius = 0;
            btnHienMatKhau.Cursor = Cursors.Hand;
            btnHienMatKhau.FillColor = Color.FromArgb(243, 244, 246);
            btnHienMatKhau.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHienMatKhau.ForeColor = Color.FromArgb(17, 24, 39);
            btnHienMatKhau.HoverState.FillColor = Color.FromArgb(229, 231, 235);
            btnHienMatKhau.Location = new Point(438, 410);
            btnHienMatKhau.Margin = new Padding(4, 0, 4, 0);
            btnHienMatKhau.Name = "btnHienMatKhau";
            btnHienMatKhau.Size = new Size(68, 36);
            btnHienMatKhau.TabIndex = 4;
            btnHienMatKhau.Text = "Hiện";
            btnHienMatKhau.Click += btnHienMatKhau_Click;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1038, 750);
            Controls.Add(pnlRight);
            Controls.Add(pnlBrand);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập hệ thống - Quản lý Khách sạn";
            pnlBrand.ResumeLayout(false);
            pnlBrand.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ResumeLayout(false);
        }

        public Guna.UI2.WinForms.Guna2TextBox txtUser;
        public Guna.UI2.WinForms.Guna2TextBox txtPass;
        public Guna.UI2.WinForms.Guna2Button btnLogin;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblBrandIcon;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Label lblFeature1;
        private System.Windows.Forms.Label lblFeature2;
        private System.Windows.Forms.Label lblFeature3;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblSecurity;
        private System.Windows.Forms.Panel pnlRight;
        private Guna.UI2.WinForms.Guna2Button btnHienMatKhau;
    }
}
