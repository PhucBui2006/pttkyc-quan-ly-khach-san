using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class FrmPhong
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblHeaderTitle = null!;
        private Label lblHeaderSubtitle = null!;
        private GroupBox grpThongTin = null!;
        private Label lblTang = null!;
        private ComboBox cbTang = null!;
        private Label lblSoPhong = null!;
        private TextBox txtSoPhong = null!;
        private Button btnLaySo = null!;
        private Label lblLoaiPhong = null!;
        private ComboBox cbLoaiPhong = null!;
        private Label lblTrangThai = null!;
        private ComboBox cbTrangThai = null!;
        private GroupBox grpGoiY = null!;
        private Label lblQuyTac = null!;
        private Label lblDanhSach = null!;
        private FlowLayoutPanel flowPhai = null!;
        private Button btnLuu = null!;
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
            lblHeaderTitle = new Label();
            lblHeaderSubtitle = new Label();
            grpThongTin = new GroupBox();
            cbTrangThai = new ComboBox();
            lblTrangThai = new Label();
            cbLoaiPhong = new ComboBox();
            lblLoaiPhong = new Label();
            btnLaySo = new Button();
            txtSoPhong = new TextBox();
            lblSoPhong = new Label();
            cbTang = new ComboBox();
            lblTang = new Label();
            grpGoiY = new GroupBox();
            flowPhai = new FlowLayoutPanel();
            lblDanhSach = new Label();
            lblQuyTac = new Label();
            btnLuu = new Button();
            btnHuy = new Button();

            grpThongTin.SuspendLayout();
            grpGoiY.SuspendLayout();
            SuspendLayout();

            // lblHeaderTitle
            lblHeaderTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(30, 58, 138);
            lblHeaderTitle.Location = new Point(24, 14);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(832, 32);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "THÊM PHÒNG MỚI";
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblHeaderSubtitle
            lblHeaderSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblHeaderSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblHeaderSubtitle.Location = new Point(24, 46);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(832, 22);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "Đánh số phòng theo tầng: tầng 1 là 101–120, tầng 2 là 201–220";
            lblHeaderSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // grpThongTin
            grpThongTin.BackColor = SystemColors.Control;
            grpThongTin.Controls.Add(cbTrangThai);
            grpThongTin.Controls.Add(lblTrangThai);
            grpThongTin.Controls.Add(cbLoaiPhong);
            grpThongTin.Controls.Add(lblLoaiPhong);
            grpThongTin.Controls.Add(btnLaySo);
            grpThongTin.Controls.Add(txtSoPhong);
            grpThongTin.Controls.Add(lblSoPhong);
            grpThongTin.Controls.Add(cbTang);
            grpThongTin.Controls.Add(lblTang);
            grpThongTin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpThongTin.ForeColor = Color.FromArgb(30, 58, 138);
            grpThongTin.Location = new Point(24, 80);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(510, 304);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin phòng";

            // lblTang
            lblTang.AutoSize = true;
            lblTang.Font = new Font("Segoe UI", 10F);
            lblTang.ForeColor = Color.FromArgb(15, 23, 42);
            lblTang.Location = new Point(20, 46);
            lblTang.Name = "lblTang";
            lblTang.Size = new Size(46, 19);
            lblTang.TabIndex = 0;
            lblTang.Text = "Tầng *";

            // cbTang
            cbTang.BackColor = Color.White;
            cbTang.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTang.Font = new Font("Segoe UI", 10F);
            cbTang.FormattingEnabled = true;
            cbTang.Location = new Point(166, 42);
            cbTang.Name = "cbTang";
            cbTang.Size = new Size(320, 25);
            cbTang.TabIndex = 1;
            cbTang.SelectedIndexChanged += CbTang_SelectedIndexChanged;

            // lblSoPhong
            lblSoPhong.AutoSize = true;
            lblSoPhong.Font = new Font("Segoe UI", 10F);
            lblSoPhong.ForeColor = Color.FromArgb(15, 23, 42);
            lblSoPhong.Location = new Point(20, 106);
            lblSoPhong.Name = "lblSoPhong";
            lblSoPhong.Size = new Size(76, 19);
            lblSoPhong.TabIndex = 2;
            lblSoPhong.Text = "Số phòng *";

            // txtSoPhong
            txtSoPhong.BackColor = Color.White;
            txtSoPhong.Font = new Font("Segoe UI", 10F);
            txtSoPhong.Location = new Point(166, 102);
            txtSoPhong.MaxLength = 10;
            txtSoPhong.Name = "txtSoPhong";
            txtSoPhong.PlaceholderText = "VD: 101";
            txtSoPhong.Size = new Size(162, 25);
            txtSoPhong.TabIndex = 3;
            txtSoPhong.TextChanged += TxtSoPhong_TextChanged;
            txtSoPhong.KeyPress += TxtSoPhong_KeyPress;

            // btnLaySo
            btnLaySo.BackColor = Color.White;
            btnLaySo.Cursor = Cursors.Hand;
            btnLaySo.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnLaySo.FlatStyle = FlatStyle.Flat;
            btnLaySo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLaySo.ForeColor = Color.FromArgb(30, 58, 138);
            btnLaySo.Location = new Point(340, 99);
            btnLaySo.Name = "btnLaySo";
            btnLaySo.Size = new Size(146, 30);
            btnLaySo.TabIndex = 4;
            btnLaySo.Text = "Dùng số ...";
            btnLaySo.UseVisualStyleBackColor = false;
            btnLaySo.Click += BtnLaySo_Click;

            // lblLoaiPhong
            lblLoaiPhong.AutoSize = true;
            lblLoaiPhong.Font = new Font("Segoe UI", 10F);
            lblLoaiPhong.ForeColor = Color.FromArgb(15, 23, 42);
            lblLoaiPhong.Location = new Point(20, 166);
            lblLoaiPhong.Name = "lblLoaiPhong";
            lblLoaiPhong.Size = new Size(88, 19);
            lblLoaiPhong.TabIndex = 5;
            lblLoaiPhong.Text = "Loại phòng *";

            // cbLoaiPhong
            cbLoaiPhong.BackColor = Color.White;
            cbLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLoaiPhong.Font = new Font("Segoe UI", 10F);
            cbLoaiPhong.FormattingEnabled = true;
            cbLoaiPhong.Location = new Point(166, 162);
            cbLoaiPhong.Name = "cbLoaiPhong";
            cbLoaiPhong.Size = new Size(320, 25);
            cbLoaiPhong.TabIndex = 6;

            // lblTrangThai
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI", 10F);
            lblTrangThai.ForeColor = Color.FromArgb(15, 23, 42);
            lblTrangThai.Location = new Point(20, 226);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(82, 19);
            lblTrangThai.TabIndex = 7;
            lblTrangThai.Text = "Trạng thái *";

            // cbTrangThai
            cbTrangThai.BackColor = Color.White;
            cbTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTrangThai.Font = new Font("Segoe UI", 10F);
            cbTrangThai.FormattingEnabled = true;
            cbTrangThai.Items.AddRange(new object[] { "Trống", "Đang dọn", "Bảo trì" });
            cbTrangThai.Location = new Point(166, 222);
            cbTrangThai.Name = "cbTrangThai";
            cbTrangThai.Size = new Size(320, 25);
            cbTrangThai.TabIndex = 8;

            // grpGoiY
            grpGoiY.BackColor = SystemColors.Control;
            grpGoiY.Controls.Add(flowPhai);
            grpGoiY.Controls.Add(lblDanhSach);
            grpGoiY.Controls.Add(lblQuyTac);
            grpGoiY.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpGoiY.ForeColor = Color.FromArgb(30, 58, 138);
            grpGoiY.Location = new Point(552, 80);
            grpGoiY.Name = "grpGoiY";
            grpGoiY.Size = new Size(304, 304);
            grpGoiY.TabIndex = 3;
            grpGoiY.TabStop = false;
            grpGoiY.Text = "Gợi ý số phòng";

            // lblQuyTac
            lblQuyTac.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblQuyTac.ForeColor = Color.FromArgb(15, 23, 42);
            lblQuyTac.Location = new Point(16, 32);
            lblQuyTac.Name = "lblQuyTac";
            lblQuyTac.Size = new Size(272, 48);
            lblQuyTac.TabIndex = 0;
            lblQuyTac.Text = "Chọn tầng để xem dãy số phòng được phép.";

            // lblDanhSach
            lblDanhSach.Font = new Font("Segoe UI", 9.5F);
            lblDanhSach.ForeColor = Color.FromArgb(71, 85, 105);
            lblDanhSach.Location = new Point(16, 86);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(272, 92);
            lblDanhSach.TabIndex = 1;

            // flowPhai
            flowPhai.AutoScroll = true;
            flowPhai.BackColor = SystemColors.Control;
            flowPhai.FlowDirection = FlowDirection.TopDown;
            flowPhai.Location = new Point(16, 180);
            flowPhai.Name = "flowPhai";
            flowPhai.Size = new Size(272, 112);
            flowPhai.TabIndex = 2;
            flowPhai.WrapContents = false;

            // btnLuu
            btnLuu.BackColor = Color.FromArgb(37, 99, 235);
            btnLuu.Cursor = Cursors.Hand;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(566, 404);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(160, 40);
            btnLuu.TabIndex = 4;
            btnLuu.Text = "Lưu phòng";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += BtnLuu_Click;

            // btnHuy
            btnHuy.BackColor = Color.White;
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHuy.ForeColor = Color.FromArgb(51, 65, 85);
            btnHuy.Location = new Point(742, 404);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(114, 40);
            btnHuy.TabIndex = 5;
            btnHuy.Text = "Đóng";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += BtnHuy_Click;

            // FrmPhong
            AcceptButton = btnLuu;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Control;
            CancelButton = btnHuy;
            ClientSize = new Size(880, 466);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(grpGoiY);
            Controls.Add(grpThongTin);
            Controls.Add(lblHeaderSubtitle);
            Controls.Add(lblHeaderTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmPhong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thêm phòng mới";
            Load += FrmPhong_Load;

            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            grpGoiY.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
