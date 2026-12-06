using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class FrmKhuyenMai
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblHeaderTitle = null!;
        private Label lblHeaderSubtitle = null!;
        private GroupBox grpThongTin = null!;
        private Label lblTenKM = null!;
        private TextBox txtTenKM = null!;
        private Label lblPhanTram = null!;
        private TextBox txtPhanTram = null!;
        private Label lblBatDau = null!;
        private DateTimePicker dtpBatDau = null!;
        private Label lblKetThuc = null!;
        private DateTimePicker dtpKetThuc = null!;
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
            dtpKetThuc = new DateTimePicker();
            lblKetThuc = new Label();
            dtpBatDau = new DateTimePicker();
            lblBatDau = new Label();
            txtPhanTram = new TextBox();
            lblPhanTram = new Label();
            txtTenKM = new TextBox();
            lblTenKM = new Label();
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
            lblHeaderTitle.Size = new Size(852, 32);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "THÊM KHUYẾN MÃI MỚI";
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblHeaderSubtitle
            lblHeaderSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblHeaderSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblHeaderSubtitle.Location = new Point(24, 46);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(852, 22);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "Khai báo chương trình giảm giá áp dụng khi thanh toán";
            lblHeaderSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // grpThongTin
            grpThongTin.BackColor = SystemColors.Control;
            grpThongTin.Controls.Add(cbTrangThai);
            grpThongTin.Controls.Add(lblTrangThai);
            grpThongTin.Controls.Add(dtpKetThuc);
            grpThongTin.Controls.Add(lblKetThuc);
            grpThongTin.Controls.Add(dtpBatDau);
            grpThongTin.Controls.Add(lblBatDau);
            grpThongTin.Controls.Add(txtPhanTram);
            grpThongTin.Controls.Add(lblPhanTram);
            grpThongTin.Controls.Add(txtTenKM);
            grpThongTin.Controls.Add(lblTenKM);
            grpThongTin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpThongTin.ForeColor = Color.FromArgb(30, 58, 138);
            grpThongTin.Location = new Point(24, 80);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(540, 312);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin khuyến mãi";

            // lblTenKM
            lblTenKM.AutoSize = true;
            lblTenKM.Font = new Font("Segoe UI", 10F);
            lblTenKM.ForeColor = Color.FromArgb(15, 23, 42);
            lblTenKM.Location = new Point(20, 42);
            lblTenKM.Name = "lblTenKM";
            lblTenKM.Size = new Size(118, 19);
            lblTenKM.TabIndex = 0;
            lblTenKM.Text = "Tên khuyến mãi *";

            // txtTenKM
            txtTenKM.BackColor = Color.White;
            txtTenKM.Font = new Font("Segoe UI", 10F);
            txtTenKM.Location = new Point(194, 38);
            txtTenKM.MaxLength = 100;
            txtTenKM.Name = "txtTenKM";
            txtTenKM.PlaceholderText = "VD: Ưu đãi hè 2026";
            txtTenKM.Size = new Size(324, 25);
            txtTenKM.TabIndex = 1;

            // lblPhanTram
            lblPhanTram.AutoSize = true;
            lblPhanTram.Font = new Font("Segoe UI", 10F);
            lblPhanTram.ForeColor = Color.FromArgb(15, 23, 42);
            lblPhanTram.Location = new Point(20, 94);
            lblPhanTram.Name = "lblPhanTram";
            lblPhanTram.Size = new Size(101, 19);
            lblPhanTram.TabIndex = 2;
            lblPhanTram.Text = "Giảm giá (%) *";

            // txtPhanTram
            txtPhanTram.BackColor = Color.White;
            txtPhanTram.Font = new Font("Segoe UI", 10F);
            txtPhanTram.Location = new Point(194, 90);
            txtPhanTram.Name = "txtPhanTram";
            txtPhanTram.PlaceholderText = "VD: 15 hoặc 12.5";
            txtPhanTram.Size = new Size(324, 25);
            txtPhanTram.TabIndex = 3;

            // lblBatDau
            lblBatDau.AutoSize = true;
            lblBatDau.Font = new Font("Segoe UI", 10F);
            lblBatDau.ForeColor = Color.FromArgb(15, 23, 42);
            lblBatDau.Location = new Point(20, 146);
            lblBatDau.Name = "lblBatDau";
            lblBatDau.Size = new Size(104, 19);
            lblBatDau.TabIndex = 4;
            lblBatDau.Text = "Ngày bắt đầu *";

            // dtpBatDau
            dtpBatDau.CustomFormat = "dd/MM/yyyy";
            dtpBatDau.Font = new Font("Segoe UI", 10F);
            dtpBatDau.Format = DateTimePickerFormat.Custom;
            dtpBatDau.Location = new Point(194, 142);
            dtpBatDau.Name = "dtpBatDau";
            dtpBatDau.Size = new Size(324, 25);
            dtpBatDau.TabIndex = 5;

            // lblKetThuc
            lblKetThuc.AutoSize = true;
            lblKetThuc.Font = new Font("Segoe UI", 10F);
            lblKetThuc.ForeColor = Color.FromArgb(15, 23, 42);
            lblKetThuc.Location = new Point(20, 198);
            lblKetThuc.Name = "lblKetThuc";
            lblKetThuc.Size = new Size(106, 19);
            lblKetThuc.TabIndex = 6;
            lblKetThuc.Text = "Ngày kết thúc *";

            // dtpKetThuc
            dtpKetThuc.CustomFormat = "dd/MM/yyyy";
            dtpKetThuc.Font = new Font("Segoe UI", 10F);
            dtpKetThuc.Format = DateTimePickerFormat.Custom;
            dtpKetThuc.Location = new Point(194, 194);
            dtpKetThuc.Name = "dtpKetThuc";
            dtpKetThuc.Size = new Size(324, 25);
            dtpKetThuc.TabIndex = 7;

            // lblTrangThai
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI", 10F);
            lblTrangThai.ForeColor = Color.FromArgb(15, 23, 42);
            lblTrangThai.Location = new Point(20, 250);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(82, 19);
            lblTrangThai.TabIndex = 8;
            lblTrangThai.Text = "Trạng thái *";

            // cbTrangThai
            cbTrangThai.BackColor = Color.White;
            cbTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTrangThai.Font = new Font("Segoe UI", 10F);
            cbTrangThai.FormattingEnabled = true;
            cbTrangThai.Items.AddRange(new object[] { "Hoạt động", "Ngưng áp dụng" });
            cbTrangThai.Location = new Point(194, 246);
            cbTrangThai.Name = "cbTrangThai";
            cbTrangThai.Size = new Size(324, 25);
            cbTrangThai.TabIndex = 9;

            // grpSoLieu
            grpSoLieu.BackColor = SystemColors.Control;
            grpSoLieu.Controls.Add(flowSoLieu);
            grpSoLieu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpSoLieu.ForeColor = Color.FromArgb(30, 58, 138);
            grpSoLieu.Location = new Point(582, 80);
            grpSoLieu.Name = "grpSoLieu";
            grpSoLieu.Size = new Size(294, 312);
            grpSoLieu.TabIndex = 3;
            grpSoLieu.TabStop = false;
            grpSoLieu.Text = "Hiệu quả khuyến mãi";

            // flowSoLieu
            flowSoLieu.AutoScroll = true;
            flowSoLieu.BackColor = SystemColors.Control;
            flowSoLieu.FlowDirection = FlowDirection.TopDown;
            flowSoLieu.Location = new Point(16, 30);
            flowSoLieu.Name = "flowSoLieu";
            flowSoLieu.Size = new Size(262, 268);
            flowSoLieu.TabIndex = 0;
            flowSoLieu.WrapContents = false;

            // btnSua
            btnSua.BackColor = Color.FromArgb(37, 99, 235);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(582, 410);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(164, 40);
            btnSua.TabIndex = 4;
            btnSua.Text = "Sửa khuyến mãi";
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
            btnLuu.Location = new Point(582, 410);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(164, 40);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu khuyến mãi";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += BtnLuu_Click;

            // btnDong
            btnDong.BackColor = Color.White;
            btnDong.Cursor = Cursors.Hand;
            btnDong.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDong.ForeColor = Color.FromArgb(51, 65, 85);
            btnDong.Location = new Point(762, 410);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(114, 40);
            btnDong.TabIndex = 6;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += BtnDong_Click;

            // FrmKhuyenMai
            AcceptButton = btnLuu;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Control;
            CancelButton = btnDong;
            ClientSize = new Size(900, 472);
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
            Name = "FrmKhuyenMai";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thêm khuyến mãi mới";
            Load += FrmKhuyenMai_Load;

            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            grpSoLieu.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
