using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class FrmChiTietHoaDon
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTieuDe = null!;
        private GroupBox grpInfo = null!;
        private Label lblCapSoHD = null!;
        private TextBox lblInfo_SoHD = null!;
        private Label lblCapNgayLap = null!;
        private TextBox lblInfo_NgayLap = null!;
        private Label lblCapTrangThai = null!;
        private TextBox lblInfo_TrangThai = null!;
        private Label lblCapNhanVien = null!;
        private TextBox lblInfo_NhanVien = null!;
        private Label lblCap_KhachHang = null!;
        private TextBox lblInfo_KhachHang = null!;
        private Label lblCap_SDT = null!;
        private TextBox lblInfo_SDT = null!;
        private Label lblCap_CCCD = null!;
        private TextBox lblInfo_CCCD = null!;
        private Label lblCapDonDat = null!;
        private TextBox lblInfo_DonDatPhong = null!;
        private Label lblCap_DiaChiDN = null!;
        private TextBox lblInfo_DiaChiDN = null!;
        private Label lblCapKhuyenMai = null!;
        private TextBox lblInfo_KhuyenMai = null!;

        private GroupBox grpTien = null!;
        private Label lblCapTien_Phong = null!;
        private TextBox lblTien_Phong = null!;
        private Label lblCapTien_DV = null!;
        private TextBox lblTien_DV = null!;
        private Label lblCapTamTinh = null!;
        private TextBox lblTien_TamTinh = null!;
        private Label lblCapTien_Giam = null!;
        private TextBox lblTien_Giam = null!;
        private Label lblCapCoc = null!;
        private TextBox lblTien_Coc = null!;
        private Label lblCapPhat = null!;
        private TextBox lblTien_Phat = null!;
        private Label lblCapTong = null!;
        private TextBox lblTien_Tong = null!;
        private Label lblCapTien_DaThu = null!;
        private TextBox lblTien_DaThu = null!;
        private Label lblCapTien_ConLai = null!;
        private TextBox lblTien_ConLai = null!;

        private GroupBox grpBangKe = null!;
        private DataGridView dgvBangKe = null!;
        private GroupBox grpThanhToan = null!;
        private DataGridView dgvThanhToan = null!;

        private Button btnIn = null!;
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
            grpInfo = new GroupBox();
            lblCapSoHD = new Label();
            lblInfo_SoHD = new TextBox();
            lblCapNgayLap = new Label();
            lblInfo_NgayLap = new TextBox();
            lblCapTrangThai = new Label();
            lblInfo_TrangThai = new TextBox();
            lblCapNhanVien = new Label();
            lblInfo_NhanVien = new TextBox();
            lblCap_KhachHang = new Label();
            lblInfo_KhachHang = new TextBox();
            lblCap_SDT = new Label();
            lblInfo_SDT = new TextBox();
            lblCap_CCCD = new Label();
            lblInfo_CCCD = new TextBox();
            lblCapDonDat = new Label();
            lblInfo_DonDatPhong = new TextBox();
            lblCap_DiaChiDN = new Label();
            lblInfo_DiaChiDN = new TextBox();
            lblCapKhuyenMai = new Label();
            lblInfo_KhuyenMai = new TextBox();

            grpTien = new GroupBox();
            lblCapTien_Phong = new Label();
            lblTien_Phong = new TextBox();
            lblCapTien_DV = new Label();
            lblTien_DV = new TextBox();
            lblCapTamTinh = new Label();
            lblTien_TamTinh = new TextBox();
            lblCapTien_Giam = new Label();
            lblTien_Giam = new TextBox();
            lblCapCoc = new Label();
            lblTien_Coc = new TextBox();
            lblCapPhat = new Label();
            lblTien_Phat = new TextBox();
            lblCapTong = new Label();
            lblTien_Tong = new TextBox();
            lblCapTien_DaThu = new Label();
            lblTien_DaThu = new TextBox();
            lblCapTien_ConLai = new Label();
            lblTien_ConLai = new TextBox();

            grpBangKe = new GroupBox();
            dgvBangKe = new DataGridView();
            grpThanhToan = new GroupBox();
            dgvThanhToan = new DataGridView();
            btnIn = new Button();
            btnDong = new Button();

            grpInfo.SuspendLayout();
            grpTien.SuspendLayout();
            grpBangKe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBangKe).BeginInit();
            grpThanhToan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThanhToan).BeginInit();
            SuspendLayout();

            // lblTieuDe
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(30, 58, 138);
            lblTieuDe.Location = new Point(20, 12);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(1300, 36);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "CHI TIẾT HÓA ĐƠN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

            // grpInfo
            grpInfo.BackColor = SystemColors.Control;
            grpInfo.Controls.Add(lblInfo_KhuyenMai);
            grpInfo.Controls.Add(lblCapKhuyenMai);
            grpInfo.Controls.Add(lblInfo_DiaChiDN);
            grpInfo.Controls.Add(lblCap_DiaChiDN);
            grpInfo.Controls.Add(lblInfo_DonDatPhong);
            grpInfo.Controls.Add(lblCapDonDat);
            grpInfo.Controls.Add(lblInfo_CCCD);
            grpInfo.Controls.Add(lblCap_CCCD);
            grpInfo.Controls.Add(lblInfo_SDT);
            grpInfo.Controls.Add(lblCap_SDT);
            grpInfo.Controls.Add(lblInfo_KhachHang);
            grpInfo.Controls.Add(lblCap_KhachHang);
            grpInfo.Controls.Add(lblInfo_NhanVien);
            grpInfo.Controls.Add(lblCapNhanVien);
            grpInfo.Controls.Add(lblInfo_TrangThai);
            grpInfo.Controls.Add(lblCapTrangThai);
            grpInfo.Controls.Add(lblInfo_NgayLap);
            grpInfo.Controls.Add(lblCapNgayLap);
            grpInfo.Controls.Add(lblInfo_SoHD);
            grpInfo.Controls.Add(lblCapSoHD);
            grpInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpInfo.ForeColor = Color.FromArgb(30, 58, 138);
            grpInfo.Location = new Point(20, 56);
            grpInfo.Name = "grpInfo";
            grpInfo.Size = new Size(804, 290);
            grpInfo.TabIndex = 1;
            grpInfo.TabStop = false;
            grpInfo.Text = "Thông tin hóa đơn";

            void InitInfoField(Label lbl, string cap, TextBox txt, int xLbl, int xTxt, int y, int w = 212)
            {
                lbl.AutoSize = true;
                lbl.Font = new Font("Segoe UI", 9.75F);
                lbl.ForeColor = Color.FromArgb(15, 23, 42);
                lbl.Location = new Point(xLbl, y + 3);
                lbl.Text = cap;

                txt.BackColor = Color.White;
                txt.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
                txt.ForeColor = Color.FromArgb(15, 23, 42);
                txt.Location = new Point(xTxt, y);
                txt.ReadOnly = true;
                txt.Size = new Size(w, 25);
                txt.TabStop = false;
                txt.Text = "—";
            }

            InitInfoField(lblCapSoHD, "Số hóa đơn:", lblInfo_SoHD, 18, 192, 34);
            InitInfoField(lblCapNgayLap, "Ngày lập:", lblInfo_NgayLap, 422, 574, 34);
            InitInfoField(lblCapTrangThai, "Trạng thái:", lblInfo_TrangThai, 18, 192, 74);
            InitInfoField(lblCapNhanVien, "Nhân viên lập:", lblInfo_NhanVien, 422, 574, 74);
            InitInfoField(lblCap_KhachHang, "Khách hàng:", lblInfo_KhachHang, 18, 192, 114);
            InitInfoField(lblCap_SDT, "Số điện thoại:", lblInfo_SDT, 422, 574, 114);
            InitInfoField(lblCap_CCCD, "CCCD / Hộ chiếu:", lblInfo_CCCD, 18, 192, 154);
            InitInfoField(lblCapDonDat, "Đơn đặt phòng:", lblInfo_DonDatPhong, 422, 574, 154);
            InitInfoField(lblCap_DiaChiDN, "Phân loại:", lblInfo_DiaChiDN, 18, 192, 194, 594);
            InitInfoField(lblCapKhuyenMai, "Khuyến mãi:", lblInfo_KhuyenMai, 18, 192, 234, 594);

            // grpTien
            grpTien.BackColor = SystemColors.Control;
            grpTien.Controls.Add(lblTien_ConLai);
            grpTien.Controls.Add(lblCapTien_ConLai);
            grpTien.Controls.Add(lblTien_DaThu);
            grpTien.Controls.Add(lblCapTien_DaThu);
            grpTien.Controls.Add(lblTien_Tong);
            grpTien.Controls.Add(lblCapTong);
            grpTien.Controls.Add(lblTien_Phat);
            grpTien.Controls.Add(lblCapPhat);
            grpTien.Controls.Add(lblTien_Coc);
            grpTien.Controls.Add(lblCapCoc);
            grpTien.Controls.Add(lblTien_Giam);
            grpTien.Controls.Add(lblCapTien_Giam);
            grpTien.Controls.Add(lblTien_TamTinh);
            grpTien.Controls.Add(lblCapTamTinh);
            grpTien.Controls.Add(lblTien_DV);
            grpTien.Controls.Add(lblCapTien_DV);
            grpTien.Controls.Add(lblTien_Phong);
            grpTien.Controls.Add(lblCapTien_Phong);
            grpTien.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpTien.ForeColor = Color.FromArgb(30, 58, 138);
            grpTien.Location = new Point(840, 56);
            grpTien.Name = "grpTien";
            grpTien.Size = new Size(480, 290);
            grpTien.TabIndex = 2;
            grpTien.TabStop = false;
            grpTien.Text = "Tổng hợp số tiền";

            void InitMoneyRow(Label lbl, string cap, TextBox txt, int y, bool boldTitle = false)
            {
                lbl.AutoSize = true;
                lbl.Font = new Font("Segoe UI", boldTitle ? 10F : 9.5F, boldTitle ? FontStyle.Bold : FontStyle.Regular);
                lbl.ForeColor = Color.FromArgb(15, 23, 42);
                lbl.Location = new Point(16, y + 2);
                lbl.Text = cap;

                txt.BackColor = Color.White;
                txt.Font = new Font("Segoe UI", boldTitle ? 10.5F : 9.5F, FontStyle.Bold);
                txt.ForeColor = Color.FromArgb(15, 23, 42);
                txt.Location = new Point(268, y);
                txt.ReadOnly = true;
                txt.Size = new Size(194, 24);
                txt.TabStop = false;
                txt.Text = "—";
                txt.TextAlign = HorizontalAlignment.Right;
            }

            InitMoneyRow(lblCapTien_Phong, "Tiền phòng", lblTien_Phong, 28);
            InitMoneyRow(lblCapTien_DV, "Tiền dịch vụ", lblTien_DV, 56);
            InitMoneyRow(lblCapTamTinh, "Tạm tính", lblTien_TamTinh, 84);
            InitMoneyRow(lblCapTien_Giam, "Giảm giá", lblTien_Giam, 112);
            InitMoneyRow(lblCapCoc, "Tiền cọc đã khấu trừ", lblTien_Coc, 140);
            InitMoneyRow(lblCapPhat, "Phạt quá hạn", lblTien_Phat, 168);
            InitMoneyRow(lblCapTong, "TỔNG THANH TOÁN", lblTien_Tong, 198, true);
            lblTien_Tong.BackColor = Color.FromArgb(239, 246, 255);
            lblTien_Tong.ForeColor = Color.FromArgb(30, 58, 138);
            InitMoneyRow(lblCapTien_DaThu, "Đã thu", lblTien_DaThu, 228);
            InitMoneyRow(lblCapTien_ConLai, "Còn lại", lblTien_ConLai, 256);

            // grpBangKe
            grpBangKe.BackColor = SystemColors.Control;
            grpBangKe.Controls.Add(dgvBangKe);
            grpBangKe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpBangKe.ForeColor = Color.FromArgb(30, 58, 138);
            grpBangKe.Location = new Point(20, 358);
            grpBangKe.Name = "grpBangKe";
            grpBangKe.Size = new Size(760, 326);
            grpBangKe.TabIndex = 3;
            grpBangKe.TabStop = false;
            grpBangKe.Text = "Bảng kê chi tiết";

            dgvBangKe.AllowUserToAddRows = false;
            dgvBangKe.AllowUserToResizeRows = false;
            dgvBangKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBangKe.BackgroundColor = Color.White;
            dgvBangKe.ColumnHeadersHeight = 36;
            dgvBangKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBangKe.Font = new Font("Segoe UI", 9.5F);
            dgvBangKe.Location = new Point(14, 28);
            dgvBangKe.MultiSelect = false;
            dgvBangKe.Name = "dgvBangKe";
            dgvBangKe.ReadOnly = true;
            dgvBangKe.RowHeadersVisible = false;
            dgvBangKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBangKe.Size = new Size(732, 284);
            dgvBangKe.TabIndex = 0;

            // grpThanhToan
            grpThanhToan.BackColor = SystemColors.Control;
            grpThanhToan.Controls.Add(dgvThanhToan);
            grpThanhToan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpThanhToan.ForeColor = Color.FromArgb(30, 58, 138);
            grpThanhToan.Location = new Point(796, 358);
            grpThanhToan.Name = "grpThanhToan";
            grpThanhToan.Size = new Size(524, 326);
            grpThanhToan.TabIndex = 4;
            grpThanhToan.TabStop = false;
            grpThanhToan.Text = "Lịch sử thanh toán";

            dgvThanhToan.AllowUserToAddRows = false;
            dgvThanhToan.AllowUserToResizeRows = false;
            dgvThanhToan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThanhToan.BackgroundColor = Color.White;
            dgvThanhToan.ColumnHeadersHeight = 36;
            dgvThanhToan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvThanhToan.Font = new Font("Segoe UI", 9.5F);
            dgvThanhToan.Location = new Point(14, 28);
            dgvThanhToan.MultiSelect = false;
            dgvThanhToan.Name = "dgvThanhToan";
            dgvThanhToan.ReadOnly = true;
            dgvThanhToan.RowHeadersVisible = false;
            dgvThanhToan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThanhToan.Size = new Size(496, 284);
            dgvThanhToan.TabIndex = 0;

            // btnIn
            btnIn.BackColor = Color.FromArgb(37, 99, 235);
            btnIn.Cursor = Cursors.Hand;
            btnIn.FlatAppearance.BorderSize = 0;
            btnIn.FlatStyle = FlatStyle.Flat;
            btnIn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIn.ForeColor = Color.White;
            btnIn.Location = new Point(1006, 700);
            btnIn.Name = "btnIn";
            btnIn.Size = new Size(184, 40);
            btnIn.TabIndex = 5;
            btnIn.Text = "In hóa đơn";
            btnIn.UseVisualStyleBackColor = false;
            btnIn.Click += BtnIn_Click;

            // btnDong
            btnDong.BackColor = Color.White;
            btnDong.Cursor = Cursors.Hand;
            btnDong.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDong.ForeColor = Color.FromArgb(51, 65, 85);
            btnDong.Location = new Point(1206, 700);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(114, 40);
            btnDong.TabIndex = 6;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += BtnDong_Click;

            // FrmChiTietHoaDon
            AcceptButton = btnIn;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Control;
            CancelButton = btnDong;
            ClientSize = new Size(1340, 760);
            Controls.Add(btnDong);
            Controls.Add(btnIn);
            Controls.Add(grpThanhToan);
            Controls.Add(grpBangKe);
            Controls.Add(grpTien);
            Controls.Add(grpInfo);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmChiTietHoaDon";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chi tiết hóa đơn";

            grpInfo.ResumeLayout(false);
            grpInfo.PerformLayout();
            grpTien.ResumeLayout(false);
            grpTien.PerformLayout();
            grpBangKe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBangKe).EndInit();
            grpThanhToan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvThanhToan).EndInit();
            ResumeLayout(false);
        }
    }
}
