using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class FrmDichVu
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblHeaderTitle = null!;
        private Label lblHeaderSubtitle = null!;
        private GroupBox grpThongTin = null!;
        private Label lblTenDV = null!;
        private TextBox txtTenDV = null!;
        private Label lblDonViTinh = null!;
        private TextBox txtDonViTinh = null!;
        private Label lblDonGia = null!;
        private TextBox txtDonGia = null!;
        private Label lblTrangThai = null!;
        private ComboBox cbTrangThai = null!;
        private GroupBox grpSoLieu = null!;
        private FlowLayoutPanel flowSoLieu = null!;
        private Button btnSua = null!;
        private Button btnLuu = null!;
        private Button btnDong = null!;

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
            lblHeaderTitle = new Label();
            lblHeaderSubtitle = new Label();
            grpThongTin = new GroupBox();
            cbTrangThai = new ComboBox();
            lblTrangThai = new Label();
            txtDonGia = new TextBox();
            lblDonGia = new Label();
            txtDonViTinh = new TextBox();
            lblDonViTinh = new Label();
            txtTenDV = new TextBox();
            lblTenDV = new Label();
            grpSoLieu = new GroupBox();
            flowSoLieu = new FlowLayoutPanel();
            btnSua = new Button();
            btnLuu = new Button();
            btnDong = new Button();

            grpThongTin.SuspendLayout();
            grpSoLieu.SuspendLayout();
            SuspendLayout();

            // lblHeaderTitle
            lblHeaderTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(30, 58, 138);
            lblHeaderTitle.Location = new Point(24, 14);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(812, 32);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "THÊM DỊCH VỤ MỚI";
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblHeaderSubtitle
            lblHeaderSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblHeaderSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblHeaderSubtitle.Location = new Point(24, 46);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(812, 22);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "Khai báo dịch vụ để ghi nhận khi khách sử dụng";
            lblHeaderSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // grpThongTin
            grpThongTin.BackColor = SystemColors.Control;
            grpThongTin.Controls.Add(cbTrangThai);
            grpThongTin.Controls.Add(lblTrangThai);
            grpThongTin.Controls.Add(txtDonGia);
            grpThongTin.Controls.Add(lblDonGia);
            grpThongTin.Controls.Add(txtDonViTinh);
            grpThongTin.Controls.Add(lblDonViTinh);
            grpThongTin.Controls.Add(txtTenDV);
            grpThongTin.Controls.Add(lblTenDV);
            grpThongTin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpThongTin.ForeColor = Color.FromArgb(30, 58, 138);
            grpThongTin.Location = new Point(24, 80);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(504, 278);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin dịch vụ";

            // lblTenDV
            lblTenDV.AutoSize = true;
            lblTenDV.Font = new Font("Segoe UI", 10F);
            lblTenDV.ForeColor = Color.FromArgb(15, 23, 42);
            lblTenDV.Location = new Point(20, 44);
            lblTenDV.Name = "lblTenDV";
            lblTenDV.Size = new Size(92, 19);
            lblTenDV.TabIndex = 0;
            lblTenDV.Text = "Tên dịch vụ *";

            // txtTenDV
            txtTenDV.BackColor = Color.White;
            txtTenDV.Font = new Font("Segoe UI", 10F);
            txtTenDV.Location = new Point(176, 40);
            txtTenDV.MaxLength = 100;
            txtTenDV.Name = "txtTenDV";
            txtTenDV.PlaceholderText = "VD: Giặt ủi, Nước suối, Đưa đón sân bay";
            txtTenDV.Size = new Size(304, 25);
            txtTenDV.TabIndex = 1;

            // lblDonViTinh
            lblDonViTinh.AutoSize = true;
            lblDonViTinh.Font = new Font("Segoe UI", 10F);
            lblDonViTinh.ForeColor = Color.FromArgb(15, 23, 42);
            lblDonViTinh.Location = new Point(20, 98);
            lblDonViTinh.Name = "lblDonViTinh";
            lblDonViTinh.Size = new Size(94, 19);
            lblDonViTinh.TabIndex = 2;
            lblDonViTinh.Text = "Đơn vị tính *";

            // txtDonViTinh
            txtDonViTinh.BackColor = Color.White;
            txtDonViTinh.Font = new Font("Segoe UI", 10F);
            txtDonViTinh.Location = new Point(176, 94);
            txtDonViTinh.MaxLength = 50;
            txtDonViTinh.Name = "txtDonViTinh";
            txtDonViTinh.PlaceholderText = "VD: Lần, Chai, Bộ, Giờ";
            txtDonViTinh.Size = new Size(304, 25);
            txtDonViTinh.TabIndex = 3;

            // lblDonGia
            lblDonGia.AutoSize = true;
            lblDonGia.Font = new Font("Segoe UI", 10F);
            lblDonGia.ForeColor = Color.FromArgb(15, 23, 42);
            lblDonGia.Location = new Point(20, 152);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(112, 19);
            lblDonGia.TabIndex = 4;
            lblDonGia.Text = "Đơn giá (VNĐ) *";

            // txtDonGia
            txtDonGia.BackColor = Color.White;
            txtDonGia.Font = new Font("Segoe UI", 10F);
            txtDonGia.Location = new Point(176, 148);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.PlaceholderText = "VD: 50000";
            txtDonGia.Size = new Size(304, 25);
            txtDonGia.TabIndex = 5;

            // lblTrangThai
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI", 10F);
            lblTrangThai.ForeColor = Color.FromArgb(15, 23, 42);
            lblTrangThai.Location = new Point(20, 206);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(82, 19);
            lblTrangThai.TabIndex = 6;
            lblTrangThai.Text = "Trạng thái *";

            // cbTrangThai
            cbTrangThai.BackColor = Color.White;
            cbTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTrangThai.Font = new Font("Segoe UI", 10F);
            cbTrangThai.FormattingEnabled = true;
            cbTrangThai.Items.AddRange(new object[] { "Hoạt động", "Ngừng cung cấp" });
            cbTrangThai.Location = new Point(176, 202);
            cbTrangThai.Name = "cbTrangThai";
            cbTrangThai.Size = new Size(304, 25);
            cbTrangThai.TabIndex = 7;

            // grpSoLieu
            grpSoLieu.BackColor = SystemColors.Control;
            grpSoLieu.Controls.Add(flowSoLieu);
            grpSoLieu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpSoLieu.ForeColor = Color.FromArgb(30, 58, 138);
            grpSoLieu.Location = new Point(546, 80);
            grpSoLieu.Name = "grpSoLieu";
            grpSoLieu.Size = new Size(290, 278);
            grpSoLieu.TabIndex = 3;
            grpSoLieu.TabStop = false;
            grpSoLieu.Text = "Sử dụng dịch vụ";

            // flowSoLieu
            flowSoLieu.AutoScroll = true;
            flowSoLieu.BackColor = SystemColors.Control;
            flowSoLieu.FlowDirection = FlowDirection.TopDown;
            flowSoLieu.Location = new Point(16, 30);
            flowSoLieu.Name = "flowSoLieu";
            flowSoLieu.Size = new Size(258, 234);
            flowSoLieu.TabIndex = 0;
            flowSoLieu.WrapContents = false;

            // btnSua
            btnSua.BackColor = Color.FromArgb(37, 99, 235);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(546, 376);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(160, 40);
            btnSua.TabIndex = 4;
            btnSua.Text = "Sửa dịch vụ";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Visible = false;
            btnSua.Click += BtnSua_Click;

            // btnLuu
            btnLuu.BackColor = Color.FromArgb(37, 99, 235);
            btnLuu.Cursor = Cursors.Hand;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(546, 376);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(160, 40);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu dịch vụ";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += BtnLuu_Click;

            // btnDong
            btnDong.BackColor = Color.White;
            btnDong.Cursor = Cursors.Hand;
            btnDong.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDong.ForeColor = Color.FromArgb(51, 65, 85);
            btnDong.Location = new Point(722, 376);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(114, 40);
            btnDong.TabIndex = 6;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += BtnDong_Click;

            // FrmDichVu
            AcceptButton = btnLuu;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Control;
            CancelButton = btnDong;
            ClientSize = new Size(860, 438);
            Controls.Add(btnDong);
            Controls.Add(btnLuu);
            Controls.Add(btnSua);
            Controls.Add(grpSoLieu);
            Controls.Add(grpThongTin);
            Controls.Add(lblHeaderSubtitle);
            Controls.Add(lblHeaderTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmDichVu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thêm dịch vụ mới";
            Load += FrmDichVu_Load;

            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            grpSoLieu.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
