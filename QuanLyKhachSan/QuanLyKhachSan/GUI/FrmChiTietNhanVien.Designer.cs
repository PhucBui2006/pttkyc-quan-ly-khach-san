using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class FrmChiTietNhanVien
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTieuDe = null!;
        private GroupBox grpCaNhan = null!;
        private Label lblChu = null!;
        private Label lblTen = null!;
        private Label lblNhan = null!;
        private Label lblCapMaNV = null!;
        private TextBox txtValMaNV = null!;
        private Label lblCapGioiTinh = null!;
        private TextBox txtValGioiTinh = null!;
        private Label lblCapNgaySinh = null!;
        private TextBox txtValNgaySinh = null!;
        private Label lblCapSDT = null!;
        private TextBox txtValSDT = null!;
        private Label lblCapEmail = null!;
        private TextBox txtValEmail = null!;
        private Label lblCapCCCD = null!;
        private TextBox txtValCCCD = null!;
        private Label lblCapQueQuan = null!;
        private TextBox txtValQueQuan = null!;
        private GroupBox grpCongViec = null!;
        private Label lblCapTenDN = null!;
        private TextBox txtValTenDN = null!;
        private Label lblCapChucVu = null!;
        private TextBox txtValChucVu = null!;
        private Label lblCapTrangThai = null!;
        private TextBox txtValTrangThai = null!;
        private Label lblCapDonDat = null!;
        private TextBox txtValDonDat = null!;
        private Label lblCapHoaDon = null!;
        private TextBox txtValHoaDon = null!;
        private Button btnSua = null!;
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
            lblTieuDe = new Label();
            grpCaNhan = new GroupBox();
            lblChu = new Label();
            lblTen = new Label();
            lblNhan = new Label();
            lblCapMaNV = new Label();
            txtValMaNV = new TextBox();
            lblCapGioiTinh = new Label();
            txtValGioiTinh = new TextBox();
            lblCapNgaySinh = new Label();
            txtValNgaySinh = new TextBox();
            lblCapSDT = new Label();
            txtValSDT = new TextBox();
            lblCapEmail = new Label();
            txtValEmail = new TextBox();
            lblCapCCCD = new Label();
            txtValCCCD = new TextBox();
            lblCapQueQuan = new Label();
            txtValQueQuan = new TextBox();
            grpCongViec = new GroupBox();
            lblCapTenDN = new Label();
            txtValTenDN = new TextBox();
            lblCapChucVu = new Label();
            txtValChucVu = new TextBox();
            lblCapTrangThai = new Label();
            txtValTrangThai = new TextBox();
            lblCapDonDat = new Label();
            txtValDonDat = new TextBox();
            lblCapHoaDon = new Label();
            txtValHoaDon = new TextBox();
            btnSua = new Button();
            btnDong = new Button();

            grpCaNhan.SuspendLayout();
            grpCongViec.SuspendLayout();
            SuspendLayout();

            // lblTieuDe
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(30, 58, 138);
            lblTieuDe.Location = new Point(24, 16);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(932, 40);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "HỒ SƠ CHI TIẾT NHÂN VIÊN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

            // grpCaNhan
            grpCaNhan.BackColor = SystemColors.Control;
            grpCaNhan.Controls.Add(txtValQueQuan);
            grpCaNhan.Controls.Add(lblCapQueQuan);
            grpCaNhan.Controls.Add(txtValCCCD);
            grpCaNhan.Controls.Add(lblCapCCCD);
            grpCaNhan.Controls.Add(txtValEmail);
            grpCaNhan.Controls.Add(lblCapEmail);
            grpCaNhan.Controls.Add(txtValSDT);
            grpCaNhan.Controls.Add(lblCapSDT);
            grpCaNhan.Controls.Add(txtValNgaySinh);
            grpCaNhan.Controls.Add(lblCapNgaySinh);
            grpCaNhan.Controls.Add(txtValGioiTinh);
            grpCaNhan.Controls.Add(lblCapGioiTinh);
            grpCaNhan.Controls.Add(txtValMaNV);
            grpCaNhan.Controls.Add(lblCapMaNV);
            grpCaNhan.Controls.Add(lblNhan);
            grpCaNhan.Controls.Add(lblTen);
            grpCaNhan.Controls.Add(lblChu);
            grpCaNhan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpCaNhan.ForeColor = Color.FromArgb(30, 58, 138);
            grpCaNhan.Location = new Point(24, 72);
            grpCaNhan.Name = "grpCaNhan";
            grpCaNhan.Size = new Size(466, 444);
            grpCaNhan.TabIndex = 1;
            grpCaNhan.TabStop = false;
            grpCaNhan.Text = "Thông tin cá nhân && liên hệ";

            // lblChu
            lblChu.BackColor = Color.FromArgb(37, 99, 235);
            lblChu.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblChu.ForeColor = Color.White;
            lblChu.Location = new Point(22, 34);
            lblChu.Name = "lblChu";
            lblChu.Size = new Size(60, 60);
            lblChu.TabIndex = 0;
            lblChu.Text = "?";
            lblChu.TextAlign = ContentAlignment.MiddleCenter;

            // lblTen
            lblTen.AutoEllipsis = true;
            lblTen.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTen.ForeColor = Color.FromArgb(15, 23, 42);
            lblTen.Location = new Point(96, 36);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(346, 26);
            lblTen.TabIndex = 1;
            lblTen.Text = "Đang tải...";

            // lblNhan
            lblNhan.AutoEllipsis = true;
            lblNhan.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblNhan.ForeColor = Color.FromArgb(100, 116, 139);
            lblNhan.Location = new Point(96, 66);
            lblNhan.Name = "lblNhan";
            lblNhan.Size = new Size(346, 22);
            lblNhan.TabIndex = 2;

            // grpCaNhan fields
            lblCapMaNV.AutoSize = true;
            lblCapMaNV.Font = new Font("Segoe UI", 10F);
            lblCapMaNV.ForeColor = Color.FromArgb(15, 23, 42);
            lblCapMaNV.Location = new Point(22, 122);
            lblCapMaNV.Name = "lblCapMaNV";
            lblCapMaNV.Size = new Size(92, 19);
            lblCapMaNV.TabIndex = 3;
            lblCapMaNV.Text = "Mã nhân viên";

            txtValMaNV.BackColor = Color.White;
            txtValMaNV.Font = new Font("Segoe UI", 10F);
            txtValMaNV.Location = new Point(176, 119);
            txtValMaNV.Name = "txtValMaNV";
            txtValMaNV.ReadOnly = true;
            txtValMaNV.Size = new Size(266, 25);
            txtValMaNV.TabIndex = 4;
            txtValMaNV.TabStop = false;

            lblCapGioiTinh.AutoSize = true;
            lblCapGioiTinh.Font = new Font("Segoe UI", 10F);
            lblCapGioiTinh.ForeColor = Color.FromArgb(15, 23, 42);
            lblCapGioiTinh.Location = new Point(22, 166);
            lblCapGioiTinh.Name = "lblCapGioiTinh";
            lblCapGioiTinh.Size = new Size(63, 19);
            lblCapGioiTinh.TabIndex = 5;
            lblCapGioiTinh.Text = "Giới tính";

            txtValGioiTinh.BackColor = Color.White;
            txtValGioiTinh.Font = new Font("Segoe UI", 10F);
            txtValGioiTinh.Location = new Point(176, 163);
            txtValGioiTinh.Name = "txtValGioiTinh";
            txtValGioiTinh.ReadOnly = true;
            txtValGioiTinh.Size = new Size(266, 25);
            txtValGioiTinh.TabIndex = 6;
            txtValGioiTinh.TabStop = false;

            lblCapNgaySinh.AutoSize = true;
            lblCapNgaySinh.Font = new Font("Segoe UI", 10F);
            lblCapNgaySinh.ForeColor = Color.FromArgb(15, 23, 42);
            lblCapNgaySinh.Location = new Point(22, 210);
            lblCapNgaySinh.Name = "lblCapNgaySinh";
            lblCapNgaySinh.Size = new Size(70, 19);
            lblCapNgaySinh.TabIndex = 7;
            lblCapNgaySinh.Text = "Ngày sinh";

            txtValNgaySinh.BackColor = Color.White;
            txtValNgaySinh.Font = new Font("Segoe UI", 10F);
            txtValNgaySinh.Location = new Point(176, 207);
            txtValNgaySinh.Name = "txtValNgaySinh";
            txtValNgaySinh.ReadOnly = true;
            txtValNgaySinh.Size = new Size(266, 25);
            txtValNgaySinh.TabIndex = 8;
            txtValNgaySinh.TabStop = false;

            lblCapSDT.AutoSize = true;
            lblCapSDT.Font = new Font("Segoe UI", 10F);
            lblCapSDT.ForeColor = Color.FromArgb(15, 23, 42);
            lblCapSDT.Location = new Point(22, 254);
            lblCapSDT.Name = "lblCapSDT";
            lblCapSDT.Size = new Size(92, 19);
            lblCapSDT.TabIndex = 9;
            lblCapSDT.Text = "Số điện thoại";

            txtValSDT.BackColor = Color.White;
            txtValSDT.Font = new Font("Segoe UI", 10F);
            txtValSDT.Location = new Point(176, 251);
            txtValSDT.Name = "txtValSDT";
            txtValSDT.ReadOnly = true;
            txtValSDT.Size = new Size(266, 25);
            txtValSDT.TabIndex = 10;
            txtValSDT.TabStop = false;

            lblCapEmail.AutoSize = true;
            lblCapEmail.Font = new Font("Segoe UI", 10F);
            lblCapEmail.ForeColor = Color.FromArgb(15, 23, 42);
            lblCapEmail.Location = new Point(22, 298);
            lblCapEmail.Name = "lblCapEmail";
            lblCapEmail.Size = new Size(42, 19);
            lblCapEmail.TabIndex = 11;
            lblCapEmail.Text = "Email";

            txtValEmail.BackColor = Color.White;
            txtValEmail.Font = new Font("Segoe UI", 10F);
            txtValEmail.Location = new Point(176, 295);
            txtValEmail.Name = "txtValEmail";
            txtValEmail.ReadOnly = true;
            txtValEmail.Size = new Size(266, 25);
            txtValEmail.TabIndex = 12;
            txtValEmail.TabStop = false;

            lblCapCCCD.AutoSize = true;
            lblCapCCCD.Font = new Font("Segoe UI", 10F);
            lblCapCCCD.ForeColor = Color.FromArgb(15, 23, 42);
            lblCapCCCD.Location = new Point(22, 342);
            lblCapCCCD.Name = "lblCapCCCD";
            lblCapCCCD.Size = new Size(63, 19);
            lblCapCCCD.TabIndex = 13;
            lblCapCCCD.Text = "Số CCCD";

            txtValCCCD.BackColor = Color.White;
            txtValCCCD.Font = new Font("Segoe UI", 10F);
            txtValCCCD.Location = new Point(176, 339);
            txtValCCCD.Name = "txtValCCCD";
            txtValCCCD.ReadOnly = true;
            txtValCCCD.Size = new Size(266, 25);
            txtValCCCD.TabIndex = 14;
            txtValCCCD.TabStop = false;

            lblCapQueQuan.AutoSize = true;
            lblCapQueQuan.Font = new Font("Segoe UI", 10F);
            lblCapQueQuan.ForeColor = Color.FromArgb(15, 23, 42);
            lblCapQueQuan.Location = new Point(22, 386);
            lblCapQueQuan.Name = "lblCapQueQuan";
            lblCapQueQuan.Size = new Size(70, 19);
            lblCapQueQuan.TabIndex = 15;
            lblCapQueQuan.Text = "Quê quán";

            txtValQueQuan.BackColor = Color.White;
            txtValQueQuan.Font = new Font("Segoe UI", 10F);
            txtValQueQuan.Location = new Point(176, 383);
            txtValQueQuan.Name = "txtValQueQuan";
            txtValQueQuan.ReadOnly = true;
            txtValQueQuan.Size = new Size(266, 25);
            txtValQueQuan.TabIndex = 16;
            txtValQueQuan.TabStop = false;

            // grpCongViec
            grpCongViec.BackColor = SystemColors.Control;
            grpCongViec.Controls.Add(txtValHoaDon);
            grpCongViec.Controls.Add(lblCapHoaDon);
            grpCongViec.Controls.Add(txtValDonDat);
            grpCongViec.Controls.Add(lblCapDonDat);
            grpCongViec.Controls.Add(txtValTrangThai);
            grpCongViec.Controls.Add(lblCapTrangThai);
            grpCongViec.Controls.Add(txtValChucVu);
            grpCongViec.Controls.Add(lblCapChucVu);
            grpCongViec.Controls.Add(txtValTenDN);
            grpCongViec.Controls.Add(lblCapTenDN);
            grpCongViec.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpCongViec.ForeColor = Color.FromArgb(30, 58, 138);
            grpCongViec.Location = new Point(512, 72);
            grpCongViec.Name = "grpCongViec";
            grpCongViec.Size = new Size(444, 444);
            grpCongViec.TabIndex = 2;
            grpCongViec.TabStop = false;
            grpCongViec.Text = "Tài khoản && Công việc";

            lblCapTenDN.AutoSize = true;
            lblCapTenDN.Font = new Font("Segoe UI", 10F);
            lblCapTenDN.ForeColor = Color.FromArgb(15, 23, 42);
            lblCapTenDN.Location = new Point(22, 42);
            lblCapTenDN.Name = "lblCapTenDN";
            lblCapTenDN.Size = new Size(104, 19);
            lblCapTenDN.TabIndex = 0;
            lblCapTenDN.Text = "Tên đăng nhập";

            txtValTenDN.BackColor = Color.White;
            txtValTenDN.Font = new Font("Segoe UI", 10F);
            txtValTenDN.Location = new Point(190, 39);
            txtValTenDN.Name = "txtValTenDN";
            txtValTenDN.ReadOnly = true;
            txtValTenDN.Size = new Size(232, 25);
            txtValTenDN.TabIndex = 1;
            txtValTenDN.TabStop = false;

            lblCapChucVu.AutoSize = true;
            lblCapChucVu.Font = new Font("Segoe UI", 10F);
            lblCapChucVu.ForeColor = Color.FromArgb(15, 23, 42);
            lblCapChucVu.Location = new Point(22, 92);
            lblCapChucVu.Name = "lblCapChucVu";
            lblCapChucVu.Size = new Size(58, 19);
            lblCapChucVu.TabIndex = 2;
            lblCapChucVu.Text = "Chức vụ";

            txtValChucVu.BackColor = Color.White;
            txtValChucVu.Font = new Font("Segoe UI", 10F);
            txtValChucVu.Location = new Point(190, 89);
            txtValChucVu.Name = "txtValChucVu";
            txtValChucVu.ReadOnly = true;
            txtValChucVu.Size = new Size(232, 25);
            txtValChucVu.TabIndex = 3;
            txtValChucVu.TabStop = false;

            lblCapTrangThai.AutoSize = true;
            lblCapTrangThai.Font = new Font("Segoe UI", 10F);
            lblCapTrangThai.ForeColor = Color.FromArgb(15, 23, 42);
            lblCapTrangThai.Location = new Point(22, 142);
            lblCapTrangThai.Name = "lblCapTrangThai";
            lblCapTrangThai.Size = new Size(71, 19);
            lblCapTrangThai.TabIndex = 4;
            lblCapTrangThai.Text = "Trạng thái";

            txtValTrangThai.BackColor = Color.White;
            txtValTrangThai.Font = new Font("Segoe UI", 10F);
            txtValTrangThai.Location = new Point(190, 139);
            txtValTrangThai.Name = "txtValTrangThai";
            txtValTrangThai.ReadOnly = true;
            txtValTrangThai.Size = new Size(232, 25);
            txtValTrangThai.TabIndex = 5;
            txtValTrangThai.TabStop = false;

            lblCapDonDat.AutoSize = true;
            lblCapDonDat.Font = new Font("Segoe UI", 10F);
            lblCapDonDat.ForeColor = Color.FromArgb(15, 23, 42);
            lblCapDonDat.Location = new Point(22, 192);
            lblCapDonDat.Name = "lblCapDonDat";
            lblCapDonDat.Size = new Size(134, 19);
            lblCapDonDat.TabIndex = 6;
            lblCapDonDat.Text = "Phiếu đặt đã lập";

            txtValDonDat.BackColor = Color.White;
            txtValDonDat.Font = new Font("Segoe UI", 10F);
            txtValDonDat.Location = new Point(190, 189);
            txtValDonDat.Name = "txtValDonDat";
            txtValDonDat.ReadOnly = true;
            txtValDonDat.Size = new Size(232, 25);
            txtValDonDat.TabIndex = 7;
            txtValDonDat.TabStop = false;

            lblCapHoaDon.AutoSize = true;
            lblCapHoaDon.Font = new Font("Segoe UI", 10F);
            lblCapHoaDon.ForeColor = Color.FromArgb(15, 23, 42);
            lblCapHoaDon.Location = new Point(22, 242);
            lblCapHoaDon.Name = "lblCapHoaDon";
            lblCapHoaDon.Size = new Size(118, 19);
            lblCapHoaDon.TabIndex = 8;
            lblCapHoaDon.Text = "Hóa đơn đã lập";

            txtValHoaDon.BackColor = Color.White;
            txtValHoaDon.Font = new Font("Segoe UI", 10F);
            txtValHoaDon.Location = new Point(190, 239);
            txtValHoaDon.Name = "txtValHoaDon";
            txtValHoaDon.ReadOnly = true;
            txtValHoaDon.Size = new Size(232, 25);
            txtValHoaDon.TabIndex = 9;
            txtValHoaDon.TabStop = false;

            // btnSua
            btnSua.BackColor = Color.FromArgb(37, 99, 235);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(666, 536);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(160, 40);
            btnSua.TabIndex = 3;
            btnSua.Text = "Chỉnh sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += BtnSua_Click;

            // btnDong
            btnDong.BackColor = Color.White;
            btnDong.Cursor = Cursors.Hand;
            btnDong.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDong.ForeColor = Color.FromArgb(51, 65, 85);
            btnDong.Location = new Point(842, 536);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(114, 40);
            btnDong.TabIndex = 4;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += BtnDong_Click;

            // FrmChiTietNhanVien
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Control;
            CancelButton = btnDong;
            ClientSize = new Size(980, 598);
            Controls.Add(btnDong);
            Controls.Add(btnSua);
            Controls.Add(grpCongViec);
            Controls.Add(grpCaNhan);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmChiTietNhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chi tiết hồ sơ nhân viên";

            grpCaNhan.ResumeLayout(false);
            grpCaNhan.PerformLayout();
            grpCongViec.ResumeLayout(false);
            grpCongViec.PerformLayout();
            ResumeLayout(false);
        }
    }
}
