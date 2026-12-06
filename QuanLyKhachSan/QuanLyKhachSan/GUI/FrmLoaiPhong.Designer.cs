using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class FrmLoaiPhong
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTieuDe = null!;
        private GroupBox grpThongTin = null!;
        private Label lblTenLoai = null!;
        private TextBox txtTenLoai = null!;
        private Label lblSoNguoi = null!;
        private NumericUpDown numSoNguoi = null!;
        private Label lblGia = null!;
        private TextBox txtGia = null!;
        private Label lblMoTa = null!;
        private TextBox txtMoTa = null!;
        private Label lblGiaDuDoan = null!;
        private Button btnLuu = null!;
        private Button btnHuy = null!;
        private GroupBox grpThongKe = null!;
        private FlowLayoutPanel flowSoLieu = null!;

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
            grpThongTin = new GroupBox();
            lblGiaDuDoan = new Label();
            txtMoTa = new TextBox();
            lblMoTa = new Label();
            txtGia = new TextBox();
            lblGia = new Label();
            numSoNguoi = new NumericUpDown();
            lblSoNguoi = new Label();
            txtTenLoai = new TextBox();
            lblTenLoai = new Label();
            btnLuu = new Button();
            btnHuy = new Button();
            grpThongKe = new GroupBox();
            flowSoLieu = new FlowLayoutPanel();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoNguoi).BeginInit();
            grpThongKe.SuspendLayout();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(30, 58, 138);
            lblTieuDe.Location = new Point(24, 16);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(812, 40);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ LOẠI PHÒNG";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTin
            // 
            grpThongTin.BackColor = SystemColors.Control;
            grpThongTin.Controls.Add(lblGiaDuDoan);
            grpThongTin.Controls.Add(txtMoTa);
            grpThongTin.Controls.Add(lblMoTa);
            grpThongTin.Controls.Add(txtGia);
            grpThongTin.Controls.Add(lblGia);
            grpThongTin.Controls.Add(numSoNguoi);
            grpThongTin.Controls.Add(lblSoNguoi);
            grpThongTin.Controls.Add(txtTenLoai);
            grpThongTin.Controls.Add(lblTenLoai);
            grpThongTin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpThongTin.ForeColor = Color.FromArgb(30, 58, 138);
            grpThongTin.Location = new Point(24, 72);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(512, 344);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin loại phòng";
            // 
            // lblGiaDuDoan
            // 
            lblGiaDuDoan.BackColor = Color.White;
            lblGiaDuDoan.BorderStyle = BorderStyle.FixedSingle;
            lblGiaDuDoan.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblGiaDuDoan.ForeColor = Color.FromArgb(30, 58, 138);
            lblGiaDuDoan.Location = new Point(20, 290);
            lblGiaDuDoan.Name = "lblGiaDuDoan";
            lblGiaDuDoan.Padding = new Padding(8, 0, 8, 0);
            lblGiaDuDoan.Size = new Size(468, 34);
            lblGiaDuDoan.TabIndex = 8;
            lblGiaDuDoan.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMoTa
            // 
            txtMoTa.BackColor = Color.White;
            txtMoTa.Font = new Font("Segoe UI", 10F);
            txtMoTa.Location = new Point(196, 182);
            txtMoTa.MaxLength = 500;
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.PlaceholderText = "VD: Phòng rộng, ban công view biển";
            txtMoTa.Size = new Size(292, 92);
            txtMoTa.TabIndex = 7;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 10F);
            lblMoTa.ForeColor = Color.FromArgb(15, 23, 42);
            lblMoTa.Location = new Point(20, 184);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(64, 28);
            lblMoTa.TabIndex = 6;
            lblMoTa.Text = "Mô tả";
            // 
            // txtGia
            // 
            txtGia.BackColor = Color.White;
            txtGia.Font = new Font("Segoe UI", 10F);
            txtGia.Location = new Point(196, 133);
            txtGia.Name = "txtGia";
            txtGia.PlaceholderText = "VD: 1200000";
            txtGia.Size = new Size(292, 34);
            txtGia.TabIndex = 5;
            txtGia.TextChanged += TxtGia_TextChanged;
            // 
            // lblGia
            // 
            lblGia.AutoSize = true;
            lblGia.Font = new Font("Segoe UI", 10F);
            lblGia.ForeColor = Color.FromArgb(15, 23, 42);
            lblGia.Location = new Point(20, 136);
            lblGia.Name = "lblGia";
            lblGia.Size = new Size(169, 28);
            lblGia.TabIndex = 4;
            lblGia.Text = "Giá / đêm (VNĐ) *";
            // 
            // numSoNguoi
            // 
            numSoNguoi.BackColor = Color.White;
            numSoNguoi.Font = new Font("Segoe UI", 10F);
            numSoNguoi.Location = new Point(196, 85);
            numSoNguoi.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numSoNguoi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoNguoi.Name = "numSoNguoi";
            numSoNguoi.Size = new Size(292, 34);
            numSoNguoi.TabIndex = 3;
            numSoNguoi.TextAlign = HorizontalAlignment.Center;
            numSoNguoi.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // lblSoNguoi
            // 
            lblSoNguoi.AutoSize = true;
            lblSoNguoi.Font = new Font("Segoe UI", 10F);
            lblSoNguoi.ForeColor = Color.FromArgb(15, 23, 42);
            lblSoNguoi.Location = new Point(20, 88);
            lblSoNguoi.Name = "lblSoNguoi";
            lblSoNguoi.Size = new Size(161, 28);
            lblSoNguoi.TabIndex = 2;
            lblSoNguoi.Text = "Số người tối đa *";
            // 
            // txtTenLoai
            // 
            txtTenLoai.BackColor = Color.White;
            txtTenLoai.Font = new Font("Segoe UI", 10F);
            txtTenLoai.Location = new Point(196, 37);
            txtTenLoai.MaxLength = 100;
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.PlaceholderText = "VD: Deluxe View Biển";
            txtTenLoai.Size = new Size(292, 34);
            txtTenLoai.TabIndex = 1;
            // 
            // lblTenLoai
            // 
            lblTenLoai.AutoSize = true;
            lblTenLoai.Font = new Font("Segoe UI", 10F);
            lblTenLoai.ForeColor = Color.FromArgb(15, 23, 42);
            lblTenLoai.Location = new Point(20, 40);
            lblTenLoai.Name = "lblTenLoai";
            lblTenLoai.Size = new Size(154, 28);
            lblTenLoai.TabIndex = 0;
            lblTenLoai.Text = "Tên loại phòng *";
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(37, 99, 235);
            btnLuu.Cursor = Cursors.Hand;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(526, 434);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(180, 40);
            btnLuu.TabIndex = 3;
            btnLuu.Text = "Lưu loại phòng";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += BtnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.White;
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHuy.ForeColor = Color.FromArgb(51, 65, 85);
            btnHuy.Location = new Point(722, 434);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(114, 40);
            btnHuy.TabIndex = 4;
            btnHuy.Text = "Đóng";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += BtnHuy_Click;
            // 
            // grpThongKe
            // 
            grpThongKe.BackColor = SystemColors.Control;
            grpThongKe.Controls.Add(flowSoLieu);
            grpThongKe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpThongKe.ForeColor = Color.FromArgb(30, 58, 138);
            grpThongKe.Location = new Point(554, 72);
            grpThongKe.Name = "grpThongKe";
            grpThongKe.Size = new Size(282, 344);
            grpThongKe.TabIndex = 2;
            grpThongKe.TabStop = false;
            grpThongKe.Text = "Đang áp dụng";
            // 
            // flowSoLieu
            // 
            flowSoLieu.AutoScroll = true;
            flowSoLieu.BackColor = SystemColors.Control;
            flowSoLieu.FlowDirection = FlowDirection.TopDown;
            flowSoLieu.Location = new Point(16, 32);
            flowSoLieu.Name = "flowSoLieu";
            flowSoLieu.Size = new Size(250, 296);
            flowSoLieu.TabIndex = 0;
            flowSoLieu.WrapContents = false;
            // 
            // FrmLoaiPhong
            // 
            AcceptButton = btnLuu;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Control;
            CancelButton = btnHuy;
            ClientSize = new Size(860, 494);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(grpThongKe);
            Controls.Add(grpThongTin);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLoaiPhong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý loại phòng";
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoNguoi).EndInit();
            grpThongKe.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
