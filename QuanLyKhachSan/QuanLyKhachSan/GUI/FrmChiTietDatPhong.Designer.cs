using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class FrmChiTietDatPhong
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTieuDe = null!;
        private GroupBox grpKhachHang = null!;
        private Label lblCapMaDon = null!;
        private TextBox lblTrai_MaDon = null!;
        private Label lblCapKhachHang = null!;
        private TextBox lblTrai_KhachHang = null!;
        private Label lblCapSDT = null!;
        private TextBox lblTrai_SDT = null!;
        private Label lblCapCCCD = null!;
        private TextBox lblTrai_CCCD = null!;
        private Label lblCapQuocTich = null!;
        private TextBox lblTrai_QuocTichGioiTinh = null!;
        private Label lblCapEmail = null!;
        private TextBox lblTrai_Email = null!;
        private Label lblCapLoaiKhach = null!;
        private TextBox lblTrai_LoaiKhach = null!;
        private Label lblCapDoanhNghiep = null!;
        private TextBox lblTrai_DoanhNghiep = null!;
        private Label lblCapMST = null!;
        private TextBox lblTrai_MST = null!;
        private Label lblCapDiaChiDN = null!;
        private TextBox lblTrai_DiaChiDN = null!;
        private Label lblCapLoaiPhong = null!;
        private TextBox lblTrai_LoaiPhong = null!;
        private Label lblCapPhong = null!;
        private TextBox lblTrai_Phong = null!;
        private Label lblCapNhanVien = null!;
        private TextBox lblTrai_NhanVien = null!;

        private GroupBox grpLuuTru = null!;
        private Label lblCapTrangThai = null!;
        private TextBox lblPhai_TrangThai = null!;
        private Label lblCapNgayDat = null!;
        private TextBox lblPhai_NgayDat = null!;
        private Label lblCapNgayNhan = null!;
        private TextBox lblPhai_NgayNhan = null!;
        private Label lblCapNgayTra = null!;
        private TextBox lblPhai_NgayTra = null!;
        private Label lblCapSoDem = null!;
        private TextBox lblPhai_SoDem = null!;
        private Label lblCapSucChua = null!;
        private TextBox lblPhai_SucChua = null!;
        private Label lblCapDonGia = null!;
        private TextBox lblPhai_DonGia = null!;
        private Label lblCapTamTinh = null!;
        private TextBox lblPhai_TamTinh = null!;
        private Label lblCapTienCoc = null!;
        private TextBox lblPhai_TienCoc = null!;
        private Label lblCapConLai = null!;
        private TextBox lblPhai_ConLai = null!;
        private Label lblCapNguonDat = null!;
        private TextBox lblPhai_NguonDat = null!;
        private Label lblCapLuuTru = null!;
        private TextBox lblPhai_LuuTru = null!;
        private Label lblCapGhiChu = null!;
        private TextBox lblPhai_GhiChu = null!;

        private Button btnGiaHan = null!;
        private Button btnInPhieu = null!;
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
            grpKhachHang = new GroupBox();
            lblCapMaDon = new Label();
            lblTrai_MaDon = new TextBox();
            lblCapKhachHang = new Label();
            lblTrai_KhachHang = new TextBox();
            lblCapSDT = new Label();
            lblTrai_SDT = new TextBox();
            lblCapCCCD = new Label();
            lblTrai_CCCD = new TextBox();
            lblCapQuocTich = new Label();
            lblTrai_QuocTichGioiTinh = new TextBox();
            lblCapEmail = new Label();
            lblTrai_Email = new TextBox();
            lblCapLoaiKhach = new Label();
            lblTrai_LoaiKhach = new TextBox();
            lblCapDoanhNghiep = new Label();
            lblTrai_DoanhNghiep = new TextBox();
            lblCapMST = new Label();
            lblTrai_MST = new TextBox();
            lblCapDiaChiDN = new Label();
            lblTrai_DiaChiDN = new TextBox();
            lblCapLoaiPhong = new Label();
            lblTrai_LoaiPhong = new TextBox();
            lblCapPhong = new Label();
            lblTrai_Phong = new TextBox();
            lblCapNhanVien = new Label();
            lblTrai_NhanVien = new TextBox();
            grpLuuTru = new GroupBox();
            lblCapTrangThai = new Label();
            lblPhai_TrangThai = new TextBox();
            lblCapNgayDat = new Label();
            lblPhai_NgayDat = new TextBox();
            lblCapNgayNhan = new Label();
            lblPhai_NgayNhan = new TextBox();
            lblCapNgayTra = new Label();
            lblPhai_NgayTra = new TextBox();
            lblCapSoDem = new Label();
            lblPhai_SoDem = new TextBox();
            lblCapSucChua = new Label();
            lblPhai_SucChua = new TextBox();
            lblCapDonGia = new Label();
            lblPhai_DonGia = new TextBox();
            lblCapTamTinh = new Label();
            lblPhai_TamTinh = new TextBox();
            lblCapTienCoc = new Label();
            lblPhai_TienCoc = new TextBox();
            lblCapConLai = new Label();
            lblPhai_ConLai = new TextBox();
            lblCapNguonDat = new Label();
            lblPhai_NguonDat = new TextBox();
            lblCapLuuTru = new Label();
            lblPhai_LuuTru = new TextBox();
            lblCapGhiChu = new Label();
            lblPhai_GhiChu = new TextBox();
            btnGiaHan = new Button();
            btnInPhieu = new Button();
            btnDong = new Button();

            grpKhachHang.SuspendLayout();
            grpLuuTru.SuspendLayout();
            SuspendLayout();

            // lblTieuDe
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(30, 58, 138);
            lblTieuDe.Location = new Point(20, 12);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(1220, 38);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "CHI TIẾT ĐƠN ĐẶT PHÒNG";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

            // grpKhachHang
            grpKhachHang.BackColor = SystemColors.Control;
            grpKhachHang.Controls.Add(lblTrai_NhanVien);
            grpKhachHang.Controls.Add(lblCapNhanVien);
            grpKhachHang.Controls.Add(lblTrai_Phong);
            grpKhachHang.Controls.Add(lblCapPhong);
            grpKhachHang.Controls.Add(lblTrai_LoaiPhong);
            grpKhachHang.Controls.Add(lblCapLoaiPhong);
            grpKhachHang.Controls.Add(lblTrai_DiaChiDN);
            grpKhachHang.Controls.Add(lblCapDiaChiDN);
            grpKhachHang.Controls.Add(lblTrai_MST);
            grpKhachHang.Controls.Add(lblCapMST);
            grpKhachHang.Controls.Add(lblTrai_DoanhNghiep);
            grpKhachHang.Controls.Add(lblCapDoanhNghiep);
            grpKhachHang.Controls.Add(lblTrai_LoaiKhach);
            grpKhachHang.Controls.Add(lblCapLoaiKhach);
            grpKhachHang.Controls.Add(lblTrai_Email);
            grpKhachHang.Controls.Add(lblCapEmail);
            grpKhachHang.Controls.Add(lblTrai_QuocTichGioiTinh);
            grpKhachHang.Controls.Add(lblCapQuocTich);
            grpKhachHang.Controls.Add(lblTrai_CCCD);
            grpKhachHang.Controls.Add(lblCapCCCD);
            grpKhachHang.Controls.Add(lblTrai_SDT);
            grpKhachHang.Controls.Add(lblCapSDT);
            grpKhachHang.Controls.Add(lblTrai_KhachHang);
            grpKhachHang.Controls.Add(lblCapKhachHang);
            grpKhachHang.Controls.Add(lblTrai_MaDon);
            grpKhachHang.Controls.Add(lblCapMaDon);
            grpKhachHang.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpKhachHang.ForeColor = Color.FromArgb(30, 58, 138);
            grpKhachHang.Location = new Point(20, 62);
            grpKhachHang.Name = "grpKhachHang";
            grpKhachHang.Size = new Size(600, 594);
            grpKhachHang.TabIndex = 1;
            grpKhachHang.TabStop = false;
            grpKhachHang.Text = "Thông tin đặt phòng && khách hàng";

            void InitLeftRow(Label lbl, string cap, TextBox txt, int y, int h = 25, bool multi = false)
            {
                lbl.AutoSize = true;
                lbl.Font = new Font("Segoe UI", 9.75F);
                lbl.ForeColor = Color.FromArgb(15, 23, 42);
                lbl.Location = new Point(18, y + 3);
                lbl.Text = cap;

                txt.BackColor = Color.White;
                txt.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
                txt.ForeColor = Color.FromArgb(15, 23, 42);
                txt.Location = new Point(215, y);
                txt.Multiline = multi;
                txt.ReadOnly = true;
                txt.Size = new Size(365, h);
                txt.TabStop = false;
                txt.Text = "—";
            }

            InitLeftRow(lblCapMaDon, "Mã đơn đặt:", lblTrai_MaDon, 32);
            InitLeftRow(lblCapKhachHang, "Họ tên khách:", lblTrai_KhachHang, 70);
            InitLeftRow(lblCapSDT, "Số điện thoại:", lblTrai_SDT, 108);
            InitLeftRow(lblCapCCCD, "CCCD / Hộ chiếu:", lblTrai_CCCD, 146);
            InitLeftRow(lblCapQuocTich, "Giới tính / Quốc tịch:", lblTrai_QuocTichGioiTinh, 184);
            InitLeftRow(lblCapEmail, "Email liên hệ:", lblTrai_Email, 222);
            InitLeftRow(lblCapLoaiKhach, "Phân loại khách:", lblTrai_LoaiKhach, 260);
            InitLeftRow(lblCapDoanhNghiep, "Tên doanh nghiệp:", lblTrai_DoanhNghiep, 298, 42, true);
            InitLeftRow(lblCapMST, "Mã số thuế:", lblTrai_MST, 350);
            InitLeftRow(lblCapDiaChiDN, "Địa chỉ DN:", lblTrai_DiaChiDN, 388, 60, true);
            InitLeftRow(lblCapLoaiPhong, "Hạng loại phòng:", lblTrai_LoaiPhong, 458);
            InitLeftRow(lblCapPhong, "Phòng được xếp:", lblTrai_Phong, 496);
            InitLeftRow(lblCapNhanVien, "Lễ tân tiếp nhận:", lblTrai_NhanVien, 534);

            // grpLuuTru
            grpLuuTru.BackColor = SystemColors.Control;
            grpLuuTru.Controls.Add(lblPhai_GhiChu);
            grpLuuTru.Controls.Add(lblCapGhiChu);
            grpLuuTru.Controls.Add(lblPhai_LuuTru);
            grpLuuTru.Controls.Add(lblCapLuuTru);
            grpLuuTru.Controls.Add(lblPhai_NguonDat);
            grpLuuTru.Controls.Add(lblCapNguonDat);
            grpLuuTru.Controls.Add(lblPhai_ConLai);
            grpLuuTru.Controls.Add(lblCapConLai);
            grpLuuTru.Controls.Add(lblPhai_TienCoc);
            grpLuuTru.Controls.Add(lblCapTienCoc);
            grpLuuTru.Controls.Add(lblPhai_TamTinh);
            grpLuuTru.Controls.Add(lblCapTamTinh);
            grpLuuTru.Controls.Add(lblPhai_DonGia);
            grpLuuTru.Controls.Add(lblCapDonGia);
            grpLuuTru.Controls.Add(lblPhai_SucChua);
            grpLuuTru.Controls.Add(lblCapSucChua);
            grpLuuTru.Controls.Add(lblPhai_SoDem);
            grpLuuTru.Controls.Add(lblCapSoDem);
            grpLuuTru.Controls.Add(lblPhai_NgayTra);
            grpLuuTru.Controls.Add(lblCapNgayTra);
            grpLuuTru.Controls.Add(lblPhai_NgayNhan);
            grpLuuTru.Controls.Add(lblCapNgayNhan);
            grpLuuTru.Controls.Add(lblPhai_NgayDat);
            grpLuuTru.Controls.Add(lblCapNgayDat);
            grpLuuTru.Controls.Add(lblPhai_TrangThai);
            grpLuuTru.Controls.Add(lblCapTrangThai);
            grpLuuTru.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpLuuTru.ForeColor = Color.FromArgb(30, 58, 138);
            grpLuuTru.Location = new Point(638, 62);
            grpLuuTru.Name = "grpLuuTru";
            grpLuuTru.Size = new Size(602, 594);
            grpLuuTru.TabIndex = 2;
            grpLuuTru.TabStop = false;
            grpLuuTru.Text = "Thời gian, chi phí && lưu trú";

            void InitRightRow(Label lbl, string cap, TextBox txt, int y, int h = 25, bool multi = false)
            {
                lbl.AutoSize = true;
                lbl.Font = new Font("Segoe UI", 9.75F);
                lbl.ForeColor = Color.FromArgb(15, 23, 42);
                lbl.Location = new Point(18, y + 3);
                lbl.Text = cap;

                txt.BackColor = Color.White;
                txt.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
                txt.ForeColor = Color.FromArgb(15, 23, 42);
                txt.Location = new Point(215, y);
                txt.Multiline = multi;
                txt.ReadOnly = true;
                txt.Size = new Size(367, h);
                txt.TabStop = false;
                txt.Text = "—";
            }

            InitRightRow(lblCapTrangThai, "Trạng thái đơn:", lblPhai_TrangThai, 32);
            InitRightRow(lblCapNgayDat, "Ngày đặt phòng:", lblPhai_NgayDat, 70);
            InitRightRow(lblCapNgayNhan, "Ngày nhận phòng:", lblPhai_NgayNhan, 108);
            InitRightRow(lblCapNgayTra, "Ngày trả phòng:", lblPhai_NgayTra, 146);
            InitRightRow(lblCapSoDem, "Thời gian lưu trú:", lblPhai_SoDem, 184);
            InitRightRow(lblCapSucChua, "Sức chứa tối đa:", lblPhai_SucChua, 222);
            InitRightRow(lblCapDonGia, "Đơn giá niêm yết:", lblPhai_DonGia, 260);
            InitRightRow(lblCapTamTinh, "Tạm tính tiền:", lblPhai_TamTinh, 298);
            InitRightRow(lblCapTienCoc, "Tiền cọc đã nộp:", lblPhai_TienCoc, 336);
            InitRightRow(lblCapConLai, "Tổng còn lại:", lblPhai_ConLai, 374);
            lblPhai_ConLai.BackColor = Color.FromArgb(239, 246, 255);
            lblPhai_ConLai.ForeColor = Color.FromArgb(29, 78, 216);
            InitRightRow(lblCapNguonDat, "Kênh / Nguồn đặt:", lblPhai_NguonDat, 412);
            InitRightRow(lblCapLuuTru, "Tình trạng lưu trú:", lblPhai_LuuTru, 450, 52, true);
            InitRightRow(lblCapGhiChu, "Ghi chú && Yêu cầu:", lblPhai_GhiChu, 510, 66, true);
            lblPhai_GhiChu.Font = new Font("Segoe UI", 9.75F);

            // btnGiaHan
            btnGiaHan.BackColor = Color.FromArgb(22, 163, 74);
            btnGiaHan.Cursor = Cursors.Hand;
            btnGiaHan.FlatAppearance.BorderSize = 0;
            btnGiaHan.FlatStyle = FlatStyle.Flat;
            btnGiaHan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGiaHan.ForeColor = Color.White;
            btnGiaHan.Location = new Point(708, 674);
            btnGiaHan.Name = "btnGiaHan";
            btnGiaHan.Size = new Size(180, 40);
            btnGiaHan.TabIndex = 3;
            btnGiaHan.Text = "Gia hạn lưu trú";
            btnGiaHan.UseVisualStyleBackColor = false;
            btnGiaHan.Visible = false;
            btnGiaHan.Click += BtnGiaHan_Click;

            // btnInPhieu
            btnInPhieu.BackColor = Color.FromArgb(37, 99, 235);
            btnInPhieu.Cursor = Cursors.Hand;
            btnInPhieu.FlatAppearance.BorderSize = 0;
            btnInPhieu.FlatStyle = FlatStyle.Flat;
            btnInPhieu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnInPhieu.ForeColor = Color.White;
            btnInPhieu.Location = new Point(904, 674);
            btnInPhieu.Name = "btnInPhieu";
            btnInPhieu.Size = new Size(206, 40);
            btnInPhieu.TabIndex = 4;
            btnInPhieu.Text = "In phiếu lưu trú";
            btnInPhieu.UseVisualStyleBackColor = false;
            btnInPhieu.Click += BtnInPhieu_Click;

            // btnDong
            btnDong.BackColor = Color.White;
            btnDong.Cursor = Cursors.Hand;
            btnDong.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDong.ForeColor = Color.FromArgb(51, 65, 85);
            btnDong.Location = new Point(1126, 674);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(114, 40);
            btnDong.TabIndex = 5;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += BtnDong_Click;

            // FrmChiTietDatPhong
            AcceptButton = btnInPhieu;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Control;
            CancelButton = btnDong;
            ClientSize = new Size(1260, 734);
            Controls.Add(btnDong);
            Controls.Add(btnInPhieu);
            Controls.Add(btnGiaHan);
            Controls.Add(grpLuuTru);
            Controls.Add(grpKhachHang);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmChiTietDatPhong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chi tiết đơn đặt phòng";

            grpKhachHang.ResumeLayout(false);
            grpKhachHang.PerformLayout();
            grpLuuTru.ResumeLayout(false);
            grpLuuTru.PerformLayout();
            ResumeLayout(false);
        }
    }
}
