using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class FrmGiaHanPhong
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTieuDe = null!;
        private GroupBox grpHienTai = null!;
        private Label lblCapKhach = null!;
        private TextBox txtKhach = null!;
        private Label lblCapSDT = null!;
        private TextBox txtSDT = null!;
        private Label lblCapPhong = null!;
        private TextBox txtPhong = null!;
        private Label lblCapHangPhong = null!;
        private TextBox txtHangPhong = null!;
        private Label lblCapMaDon = null!;
        private TextBox txtMaDon = null!;
        private Label lblCapCCCD = null!;
        private TextBox txtCCCD = null!;
        private Label lblCapNgayNhan = null!;
        private TextBox txtNgayNhan = null!;
        private Label lblCapHanTraCu = null!;
        private TextBox txtHanTraCu = null!;

        private GroupBox grpGiaHan = null!;
        private Label lblPicker = null!;
        private DateTimePicker dtpNgayTraMoi = null!;
        private Button btnCong1 = null!;
        private Button btnCong2 = null!;
        private Button btnCong3 = null!;
        private Label lblCapSoDem = null!;
        private TextBox lblSoDemThemVal = null!;
        private Label lblCapTienPhatSinh = null!;
        private TextBox lblTienPhatSinhVal = null!;
        private Label lblAlgoHint = null!;

        private Button btnXacNhan = null!;
        private Button btnHuy = null!;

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
            grpHienTai = new GroupBox();
            lblCapKhach = new Label();
            txtKhach = new TextBox();
            lblCapSDT = new Label();
            txtSDT = new TextBox();
            lblCapPhong = new Label();
            txtPhong = new TextBox();
            lblCapHangPhong = new Label();
            txtHangPhong = new TextBox();
            lblCapMaDon = new Label();
            txtMaDon = new TextBox();
            lblCapCCCD = new Label();
            txtCCCD = new TextBox();
            lblCapNgayNhan = new Label();
            txtNgayNhan = new TextBox();
            lblCapHanTraCu = new Label();
            txtHanTraCu = new TextBox();
            grpGiaHan = new GroupBox();
            lblPicker = new Label();
            dtpNgayTraMoi = new DateTimePicker();
            btnCong1 = new Button();
            btnCong2 = new Button();
            btnCong3 = new Button();
            lblCapSoDem = new Label();
            lblSoDemThemVal = new TextBox();
            lblCapTienPhatSinh = new Label();
            lblTienPhatSinhVal = new TextBox();
            lblAlgoHint = new Label();
            btnXacNhan = new Button();
            btnHuy = new Button();

            grpHienTai.SuspendLayout();
            grpGiaHan.SuspendLayout();
            SuspendLayout();

            // lblTieuDe
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(30, 58, 138);
            lblTieuDe.Location = new Point(24, 14);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(1032, 38);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "GIA HẠN LƯU TRÚ";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

            // grpHienTai
            grpHienTai.BackColor = SystemColors.Control;
            grpHienTai.Controls.Add(txtHanTraCu);
            grpHienTai.Controls.Add(lblCapHanTraCu);
            grpHienTai.Controls.Add(txtNgayNhan);
            grpHienTai.Controls.Add(lblCapNgayNhan);
            grpHienTai.Controls.Add(txtCCCD);
            grpHienTai.Controls.Add(lblCapCCCD);
            grpHienTai.Controls.Add(txtMaDon);
            grpHienTai.Controls.Add(lblCapMaDon);
            grpHienTai.Controls.Add(txtHangPhong);
            grpHienTai.Controls.Add(lblCapHangPhong);
            grpHienTai.Controls.Add(txtPhong);
            grpHienTai.Controls.Add(lblCapPhong);
            grpHienTai.Controls.Add(txtSDT);
            grpHienTai.Controls.Add(lblCapSDT);
            grpHienTai.Controls.Add(txtKhach);
            grpHienTai.Controls.Add(lblCapKhach);
            grpHienTai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpHienTai.ForeColor = Color.FromArgb(30, 58, 138);
            grpHienTai.Location = new Point(24, 66);
            grpHienTai.Name = "grpHienTai";
            grpHienTai.Size = new Size(1032, 224);
            grpHienTai.TabIndex = 1;
            grpHienTai.TabStop = false;
            grpHienTai.Text = "Thông tin lưu trú hiện tại";

            void InitRow(Label lbl, string cap, TextBox txt, int xLbl, int xTxt, int y, int w = 290)
            {
                lbl.AutoSize = true;
                lbl.Font = new Font("Segoe UI", 10F);
                lbl.ForeColor = Color.FromArgb(15, 23, 42);
                lbl.Location = new Point(xLbl, y + 3);
                lbl.Text = cap;

                txt.BackColor = Color.White;
                txt.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                txt.ForeColor = Color.FromArgb(15, 23, 42);
                txt.Location = new Point(xTxt, y);
                txt.ReadOnly = true;
                txt.Size = new Size(w, 25);
                txt.TabStop = false;
            }

            InitRow(lblCapKhach, "Khách hàng:", txtKhach, 20, 205, 38);
            InitRow(lblCapSDT, "Số điện thoại:", txtSDT, 524, 706, 38, 304);
            InitRow(lblCapPhong, "Phòng lưu trú:", txtPhong, 20, 205, 82);
            txtPhong.ForeColor = Color.FromArgb(37, 99, 235);
            InitRow(lblCapHangPhong, "Hạng phòng:", txtHangPhong, 524, 706, 82, 304);
            txtHangPhong.Font = new Font("Segoe UI", 10F);
            InitRow(lblCapMaDon, "Mã đơn / Phiếu:", txtMaDon, 20, 205, 126);
            txtMaDon.Font = new Font("Segoe UI", 10F);
            InitRow(lblCapCCCD, "CCCD / Hộ chiếu:", txtCCCD, 524, 706, 126, 304);
            txtCCCD.Font = new Font("Segoe UI", 10F);
            InitRow(lblCapNgayNhan, "Ngày nhận phòng:", txtNgayNhan, 20, 205, 170);
            InitRow(lblCapHanTraCu, "Hạn trả phòng cũ:", txtHanTraCu, 524, 706, 170, 304);
            txtHanTraCu.BackColor = Color.FromArgb(254, 242, 242);
            txtHanTraCu.ForeColor = Color.FromArgb(220, 38, 38);

            // grpGiaHan
            grpGiaHan.BackColor = SystemColors.Control;
            grpGiaHan.Controls.Add(lblAlgoHint);
            grpGiaHan.Controls.Add(lblTienPhatSinhVal);
            grpGiaHan.Controls.Add(lblCapTienPhatSinh);
            grpGiaHan.Controls.Add(lblSoDemThemVal);
            grpGiaHan.Controls.Add(lblCapSoDem);
            grpGiaHan.Controls.Add(btnCong3);
            grpGiaHan.Controls.Add(btnCong2);
            grpGiaHan.Controls.Add(btnCong1);
            grpGiaHan.Controls.Add(dtpNgayTraMoi);
            grpGiaHan.Controls.Add(lblPicker);
            grpGiaHan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpGiaHan.ForeColor = Color.FromArgb(30, 58, 138);
            grpGiaHan.Location = new Point(24, 308);
            grpGiaHan.Name = "grpGiaHan";
            grpGiaHan.Size = new Size(1032, 204);
            grpGiaHan.TabIndex = 2;
            grpGiaHan.TabStop = false;
            grpGiaHan.Text = "Chọn thời gian trả phòng mới";

            // lblPicker
            lblPicker.AutoSize = true;
            lblPicker.Font = new Font("Segoe UI", 10F);
            lblPicker.ForeColor = Color.FromArgb(15, 23, 42);
            lblPicker.Location = new Point(20, 44);
            lblPicker.Name = "lblPicker";
            lblPicker.Size = new Size(134, 19);
            lblPicker.TabIndex = 0;
            lblPicker.Text = "Ngày && giờ trả mới:";

            // dtpNgayTraMoi
            dtpNgayTraMoi.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpNgayTraMoi.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            dtpNgayTraMoi.Format = DateTimePickerFormat.Custom;
            dtpNgayTraMoi.Location = new Point(205, 40);
            dtpNgayTraMoi.Name = "dtpNgayTraMoi";
            dtpNgayTraMoi.Size = new Size(250, 26);
            dtpNgayTraMoi.TabIndex = 1;
            dtpNgayTraMoi.ValueChanged += DtpNgayTraMoi_ValueChanged;

            // btnCong1, 2, 3
            btnCong1.BackColor = Color.White;
            btnCong1.Cursor = Cursors.Hand;
            btnCong1.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnCong1.FlatStyle = FlatStyle.Flat;
            btnCong1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCong1.ForeColor = Color.FromArgb(30, 41, 59);
            btnCong1.Location = new Point(475, 37);
            btnCong1.Name = "btnCong1";
            btnCong1.Size = new Size(100, 32);
            btnCong1.TabIndex = 2;
            btnCong1.Text = "+1 ngày";
            btnCong1.UseVisualStyleBackColor = false;
            btnCong1.Click += BtnCong1_Click;

            btnCong2.BackColor = Color.White;
            btnCong2.Cursor = Cursors.Hand;
            btnCong2.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnCong2.FlatStyle = FlatStyle.Flat;
            btnCong2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCong2.ForeColor = Color.FromArgb(30, 41, 59);
            btnCong2.Location = new Point(587, 37);
            btnCong2.Name = "btnCong2";
            btnCong2.Size = new Size(100, 32);
            btnCong2.TabIndex = 3;
            btnCong2.Text = "+2 ngày";
            btnCong2.UseVisualStyleBackColor = false;
            btnCong2.Click += BtnCong2_Click;

            btnCong3.BackColor = Color.White;
            btnCong3.Cursor = Cursors.Hand;
            btnCong3.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnCong3.FlatStyle = FlatStyle.Flat;
            btnCong3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCong3.ForeColor = Color.FromArgb(30, 41, 59);
            btnCong3.Location = new Point(699, 37);
            btnCong3.Name = "btnCong3";
            btnCong3.Size = new Size(100, 32);
            btnCong3.TabIndex = 4;
            btnCong3.Text = "+3 ngày";
            btnCong3.UseVisualStyleBackColor = false;
            btnCong3.Click += BtnCong3_Click;

            // lblCapSoDem & lblSoDemThemVal
            lblCapSoDem.AutoSize = true;
            lblCapSoDem.Font = new Font("Segoe UI", 10F);
            lblCapSoDem.ForeColor = Color.FromArgb(15, 23, 42);
            lblCapSoDem.Location = new Point(20, 102);
            lblCapSoDem.Name = "lblCapSoDem";
            lblCapSoDem.Size = new Size(146, 19);
            lblCapSoDem.TabIndex = 5;
            lblCapSoDem.Text = "Số đêm gia hạn thêm:";

            lblSoDemThemVal.BackColor = Color.FromArgb(240, 253, 244);
            lblSoDemThemVal.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSoDemThemVal.ForeColor = Color.FromArgb(21, 128, 61);
            lblSoDemThemVal.Location = new Point(225, 98);
            lblSoDemThemVal.Name = "lblSoDemThemVal";
            lblSoDemThemVal.ReadOnly = true;
            lblSoDemThemVal.Size = new Size(270, 26);
            lblSoDemThemVal.TabIndex = 6;
            lblSoDemThemVal.TabStop = false;
            lblSoDemThemVal.Text = "+1 đêm";

            // lblCapTienPhatSinh & lblTienPhatSinhVal
            lblCapTienPhatSinh.AutoSize = true;
            lblCapTienPhatSinh.Font = new Font("Segoe UI", 10F);
            lblCapTienPhatSinh.ForeColor = Color.FromArgb(15, 23, 42);
            lblCapTienPhatSinh.Location = new Point(524, 102);
            lblCapTienPhatSinh.Name = "lblCapTienPhatSinh";
            lblCapTienPhatSinh.Size = new Size(145, 19);
            lblCapTienPhatSinh.TabIndex = 7;
            lblCapTienPhatSinh.Text = "Tiền phòng phát sinh:";

            lblTienPhatSinhVal.BackColor = Color.FromArgb(239, 246, 255);
            lblTienPhatSinhVal.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTienPhatSinhVal.ForeColor = Color.FromArgb(37, 99, 235);
            lblTienPhatSinhVal.Location = new Point(724, 98);
            lblTienPhatSinhVal.Name = "lblTienPhatSinhVal";
            lblTienPhatSinhVal.ReadOnly = true;
            lblTienPhatSinhVal.Size = new Size(286, 26);
            lblTienPhatSinhVal.TabIndex = 8;
            lblTienPhatSinhVal.TabStop = false;
            lblTienPhatSinhVal.Text = "+0 VNĐ";

            // lblAlgoHint
            lblAlgoHint.AutoSize = true;
            lblAlgoHint.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblAlgoHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblAlgoHint.Location = new Point(20, 156);
            lblAlgoHint.Name = "lblAlgoHint";
            lblAlgoHint.Size = new Size(510, 15);
            lblAlgoHint.TabIndex = 9;
            lblAlgoHint.Text = "Hệ thống tự động kiểm tra trùng lịch phòng để tránh Overbooking khi khách gia hạn.";

            // btnXacNhan
            btnXacNhan.BackColor = Color.FromArgb(37, 99, 235);
            btnXacNhan.Cursor = Cursors.Hand;
            btnXacNhan.FlatAppearance.BorderSize = 0;
            btnXacNhan.FlatStyle = FlatStyle.Flat;
            btnXacNhan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnXacNhan.ForeColor = Color.White;
            btnXacNhan.Location = new Point(746, 532);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(180, 40);
            btnXacNhan.TabIndex = 3;
            btnXacNhan.Text = "Lưu gia hạn";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += BtnXacNhan_Click;

            // btnHuy
            btnHuy.BackColor = Color.White;
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHuy.ForeColor = Color.FromArgb(51, 65, 85);
            btnHuy.Location = new Point(942, 532);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(114, 40);
            btnHuy.TabIndex = 4;
            btnHuy.Text = "Đóng";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += BtnHuy_Click;

            // FrmGiaHanPhong
            AcceptButton = btnXacNhan;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Control;
            CancelButton = btnHuy;
            ClientSize = new Size(1080, 594);
            Controls.Add(btnHuy);
            Controls.Add(btnXacNhan);
            Controls.Add(grpGiaHan);
            Controls.Add(grpHienTai);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmGiaHanPhong";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gia hạn lưu trú";

            grpHienTai.ResumeLayout(false);
            grpHienTai.PerformLayout();
            grpGiaHan.ResumeLayout(false);
            grpGiaHan.PerformLayout();
            ResumeLayout(false);
        }
    }
}
