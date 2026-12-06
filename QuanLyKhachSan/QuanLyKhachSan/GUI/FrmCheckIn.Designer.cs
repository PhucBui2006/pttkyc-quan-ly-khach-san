using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    partial class FrmCheckIn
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblHeaderTitle = new Label();
            lblHeaderSubtitle = new Label();
            lblRoomBadge = new Label();

            grpKhachHang = new GroupBox();
            txtTraCuuKH = TaoONhap("Tra cứu nhanh bằng CCCD hoặc SĐT...");
            btnTraCuuKH = new Button();
            lblTraCuuResult = new Label();
            lblHoTenKH = TaoNhan("Họ và tên khách hàng (*):");
            txtHoTenKH = TaoONhap("Ví dụ: Nguyễn Văn A");
            lblCCCD = TaoNhan("Số CCCD / Hộ chiếu (*):");
            txtCCCD = TaoONhap("12 số CCCD...");
            lblSDT = TaoNhan("Số điện thoại (*):");
            txtSDT = TaoONhap("09xx xxx xxx");
            lblLoaiKhach = TaoNhan("Phân loại khách hàng:");
            cbLoaiKhach = new ComboBox();
            lblTenDN = TaoNhan("Tên doanh nghiệp (*):");
            txtTenDN = TaoONhap("VD: Công ty CP Công nghệ VNTech");
            lblMST = TaoNhan("Mã số thuế (*):");
            txtMST = TaoONhap("VD: 0101234567");
            lblDiaChiDN = TaoNhan("Địa chỉ doanh nghiệp (*):");
            txtDiaChiDN = TaoONhap("Số nhà, đường, quận, TP...", multi: true);
            lblGhiChuKhach = TaoNhan("Ghi chú về khách hàng:");
            txtGhiChuKhach = TaoONhap("Yêu cầu đặc biệt, khách quen, nguồn khách...", multi: true);

            grpPhong = new GroupBox();
            lblLoaiPhong = TaoNhan("Loại phòng (*):");
            cbLoaiPhong = new ComboBox();
            lblChonPhong = TaoNhan("Phòng trống (*):");
            cbChonPhong = new ComboBox();
            lblNgayNhan = TaoNhan("Thời gian nhận (*):");
            dtpNgayNhan = new DateTimePicker();
            lblNgayTra = TaoNhan("Thời gian trả dự kiến (*):");
            dtpNgayTra = new DateTimePicker();
            lblSoKhach = TaoNhan("Số khách lưu trú:");
            txtSoKhach = TaoONhap(string.Empty);
            lblSucChuaHint = new Label();
            lblDonGia = TaoNhan("Đơn giá theo ngày:");
            txtDonGia = TaoONhap(string.Empty);
            pnlTamTinh = new Panel();
            lblTamTinhTitle = new Label();
            lblTamTinhTien = new Label();
            lblTienCoc = TaoNhan("Tiền đặt cọc trước (VNĐ):");
            txtTienCoc = TaoONhap(string.Empty);
            lblGhiChuLuuTru = TaoNhan("Khách đi cùng (CCCD - Họ tên):");
            txtGhiChuLuuTru = TaoONhap("VD: Nguyễn Văn B - 012345678...", multi: true);

            lblTongKet = new Label();
            btnXacNhanCheckIn = new Button();
            btnHuy = new Button();

            grpKhachHang.SuspendLayout();
            grpPhong.SuspendLayout();
            pnlTamTinh.SuspendLayout();
            SuspendLayout();

            // Tiêu đề form
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(30, 58, 138);
            lblHeaderTitle.Location = new Point(20, 14);
            lblHeaderTitle.Text = "NHẬN PHÒNG (CHECK-IN)";

            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblHeaderSubtitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblHeaderSubtitle.Location = new Point(20, 42);
            lblHeaderSubtitle.Text = "Thủ tục nhận phòng trực tiếp && bàn giao phòng ngay";

            lblRoomBadge.BackColor = Color.FromArgb(37, 99, 235);
            lblRoomBadge.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRoomBadge.ForeColor = Color.White;
            lblRoomBadge.Location = new Point(800, 18);
            lblRoomBadge.Size = new Size(240, 36);
            lblRoomBadge.Text = "⚡ NHẬN PHÒNG NGAY";
            lblRoomBadge.TextAlign = ContentAlignment.MiddleCenter;

            // GroupBox 1: Khách hàng
            grpKhachHang.Text = "1. Thông tin khách hàng";
            grpKhachHang.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpKhachHang.ForeColor = Color.FromArgb(30, 58, 138);
            grpKhachHang.BackColor = SystemColors.Control;
            grpKhachHang.Location = new Point(20, 76);
            grpKhachHang.Size = new Size(500, 526);

            txtTraCuuKH.Location = new Point(18, 30);
            txtTraCuuKH.Size = new Size(364, 30);
            txtTraCuuKH.KeyDown += TxtTraCuuKH_KeyDown;

            btnTraCuuKH.Text = "Tìm";
            btnTraCuuKH.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTraCuuKH.BackColor = Color.FromArgb(37, 99, 235);
            btnTraCuuKH.ForeColor = Color.White;
            btnTraCuuKH.FlatStyle = FlatStyle.Flat;
            btnTraCuuKH.FlatAppearance.BorderSize = 0;
            btnTraCuuKH.Location = new Point(392, 29);
            btnTraCuuKH.Size = new Size(90, 32);
            btnTraCuuKH.Cursor = Cursors.Hand;
            btnTraCuuKH.Click += BtnTraCuuKH_Click;

            lblTraCuuResult.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblTraCuuResult.ForeColor = Color.FromArgb(100, 116, 139);
            lblTraCuuResult.Location = new Point(18, 64);
            lblTraCuuResult.Size = new Size(464, 18);

            lblHoTenKH.Location = new Point(18, 90);
            txtHoTenKH.Location = new Point(18, 112);
            txtHoTenKH.Size = new Size(464, 30);

            lblCCCD.Location = new Point(18, 152);
            txtCCCD.Location = new Point(18, 174);
            txtCCCD.Size = new Size(224, 30);
            txtCCCD.Leave += TxtCCCD_Leave;

            lblSDT.Location = new Point(258, 152);
            txtSDT.Location = new Point(258, 174);
            txtSDT.Size = new Size(224, 30);
            txtSDT.Leave += TxtSDT_Leave;

            lblLoaiKhach.Location = new Point(18, 214);
            cbLoaiKhach.Location = new Point(18, 236);
            cbLoaiKhach.Size = new Size(464, 28);
            cbLoaiKhach.Font = new Font("Segoe UI", 9.75F);
            cbLoaiKhach.BackColor = Color.White;
            cbLoaiKhach.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLoaiKhach.Items.AddRange(new object[] { "Khách lẻ", "Khách công ty" });
            cbLoaiKhach.SelectedIndex = 0;
            cbLoaiKhach.SelectedIndexChanged += CbLoaiKhach_SelectedIndexChanged;

            lblTenDN.Location = new Point(18, 276);
            lblTenDN.Visible = false;
            txtTenDN.Location = new Point(18, 298);
            txtTenDN.Size = new Size(464, 30);
            txtTenDN.Visible = false;

            lblMST.Location = new Point(18, 338);
            lblMST.Visible = false;
            txtMST.Location = new Point(18, 360);
            txtMST.Size = new Size(464, 30);
            txtMST.Visible = false;

            lblDiaChiDN.Location = new Point(18, 400);
            lblDiaChiDN.Visible = false;
            txtDiaChiDN.Location = new Point(18, 422);
            txtDiaChiDN.Size = new Size(464, 72);
            txtDiaChiDN.Visible = false;

            lblGhiChuKhach.Location = new Point(18, 276);
            txtGhiChuKhach.Location = new Point(18, 298);
            txtGhiChuKhach.Size = new Size(464, 120);

            grpKhachHang.Controls.AddRange(new Control[]
            {
                txtTraCuuKH, btnTraCuuKH, lblTraCuuResult,
                lblHoTenKH, txtHoTenKH,
                lblCCCD, txtCCCD, lblSDT, txtSDT,
                lblLoaiKhach, cbLoaiKhach,
                lblTenDN, txtTenDN, lblMST, txtMST, lblDiaChiDN, txtDiaChiDN,
                lblGhiChuKhach, txtGhiChuKhach
            });

            // GroupBox 2: Phòng & chi phí
            grpPhong.Text = "2. Thông tin phòng && chi phí";
            grpPhong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpPhong.ForeColor = Color.FromArgb(30, 58, 138);
            grpPhong.BackColor = SystemColors.Control;
            grpPhong.Location = new Point(540, 76);
            grpPhong.Size = new Size(500, 526);

            lblLoaiPhong.Location = new Point(18, 30);
            cbLoaiPhong.Location = new Point(18, 52);
            cbLoaiPhong.Size = new Size(224, 28);
            cbLoaiPhong.Font = new Font("Segoe UI", 9.75F);
            cbLoaiPhong.BackColor = Color.White;
            cbLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLoaiPhong.SelectedIndexChanged += CbLoaiPhong_SelectedIndexChanged;

            lblChonPhong.Location = new Point(258, 30);
            cbChonPhong.Location = new Point(258, 52);
            cbChonPhong.Size = new Size(224, 28);
            cbChonPhong.Font = new Font("Segoe UI", 9.75F);
            cbChonPhong.BackColor = Color.White;
            cbChonPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cbChonPhong.SelectedIndexChanged += CbChonPhong_SelectedIndexChanged;

            lblNgayNhan.Location = new Point(18, 94);
            dtpNgayNhan.Location = new Point(18, 116);
            dtpNgayNhan.Size = new Size(224, 28);
            dtpNgayNhan.Font = new Font("Segoe UI", 9.75F);
            dtpNgayNhan.Format = DateTimePickerFormat.Custom;
            dtpNgayNhan.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpNgayNhan.ValueChanged += DtpNgay_ValueChanged;

            lblNgayTra.Location = new Point(258, 94);
            dtpNgayTra.Location = new Point(258, 116);
            dtpNgayTra.Size = new Size(224, 28);
            dtpNgayTra.Font = new Font("Segoe UI", 9.75F);
            dtpNgayTra.Format = DateTimePickerFormat.Custom;
            dtpNgayTra.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpNgayTra.ValueChanged += DtpNgay_ValueChanged;

            lblSoKhach.Location = new Point(18, 158);
            txtSoKhach.Location = new Point(18, 180);
            txtSoKhach.Size = new Size(88, 30);
            txtSoKhach.Text = "1";
            txtSoKhach.TextAlign = HorizontalAlignment.Center;

            lblSucChuaHint.AutoSize = true;
            lblSucChuaHint.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblSucChuaHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblSucChuaHint.Location = new Point(114, 186);
            lblSucChuaHint.Text = "(Tối đa: 2)";

            lblDonGia.Location = new Point(258, 158);
            txtDonGia.Location = new Point(258, 180);
            txtDonGia.Size = new Size(224, 30);
            txtDonGia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtDonGia.ForeColor = UITheme.Primary;
            txtDonGia.ReadOnly = true;
            txtDonGia.TextAlign = HorizontalAlignment.Right;

            pnlTamTinh.BackColor = Color.White;
            pnlTamTinh.BorderStyle = BorderStyle.FixedSingle;
            pnlTamTinh.Location = new Point(18, 224);
            pnlTamTinh.Size = new Size(464, 48);

            lblTamTinhTitle.AutoSize = true;
            lblTamTinhTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTamTinhTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTamTinhTitle.Location = new Point(12, 15);
            lblTamTinhTitle.Text = "Tạm tính tiền phòng:";

            lblTamTinhTien.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTamTinhTien.ForeColor = Color.FromArgb(30, 58, 138);
            lblTamTinhTien.Location = new Point(268, 10);
            lblTamTinhTien.Size = new Size(184, 28);
            lblTamTinhTien.Text = "0 VNĐ";
            lblTamTinhTien.TextAlign = ContentAlignment.MiddleRight;
            pnlTamTinh.Controls.Add(lblTamTinhTitle);
            pnlTamTinh.Controls.Add(lblTamTinhTien);

            lblTienCoc.Location = new Point(18, 286);
            txtTienCoc.Location = new Point(18, 308);
            txtTienCoc.Size = new Size(464, 30);
            txtTienCoc.TextChanged += TxtTienCoc_TextChanged;

            lblGhiChuLuuTru.Location = new Point(18, 352);
            txtGhiChuLuuTru.Location = new Point(18, 374);
            txtGhiChuLuuTru.Size = new Size(464, 120);

            grpPhong.Controls.AddRange(new Control[]
            {
                lblLoaiPhong, cbLoaiPhong, lblChonPhong, cbChonPhong,
                lblNgayNhan, dtpNgayNhan, lblNgayTra, dtpNgayTra,
                lblSoKhach, txtSoKhach, lblSucChuaHint, lblDonGia, txtDonGia,
                pnlTamTinh, lblTienCoc, txtTienCoc,
                lblGhiChuLuuTru, txtGhiChuLuuTru
            });

            // Thanh nút dưới cùng
            lblTongKet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTongKet.ForeColor = Color.FromArgb(30, 41, 59);
            lblTongKet.Location = new Point(20, 624);
            lblTongKet.Size = new Size(710, 32);
            lblTongKet.TextAlign = ContentAlignment.MiddleLeft;

            btnXacNhanCheckIn.Text = "Xác nhận nhận phòng";
            btnXacNhanCheckIn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnXacNhanCheckIn.BackColor = Color.FromArgb(22, 163, 74);
            btnXacNhanCheckIn.ForeColor = Color.White;
            btnXacNhanCheckIn.FlatStyle = FlatStyle.Flat;
            btnXacNhanCheckIn.FlatAppearance.BorderSize = 0;
            btnXacNhanCheckIn.Location = new Point(716, 620);
            btnXacNhanCheckIn.Size = new Size(210, 38);
            btnXacNhanCheckIn.Cursor = Cursors.Hand;
            btnXacNhanCheckIn.Click += BtnXacNhanCheckIn_Click;

            btnHuy.Text = "Hủy";
            btnHuy.Font = new Font("Segoe UI", 9.75F);
            btnHuy.Location = new Point(936, 620);
            btnHuy.Size = new Size(104, 38);
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.Click += btnHuy_Click;

            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1060, 676);
            Controls.Add(lblHeaderTitle);
            Controls.Add(lblHeaderSubtitle);
            Controls.Add(lblRoomBadge);
            Controls.Add(grpKhachHang);
            Controls.Add(grpPhong);
            Controls.Add(lblTongKet);
            Controls.Add(btnXacNhanCheckIn);
            Controls.Add(btnHuy);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCheckIn";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nhận phòng (Check-In)";

            grpKhachHang.ResumeLayout(false);
            grpKhachHang.PerformLayout();
            grpPhong.ResumeLayout(false);
            grpPhong.PerformLayout();
            pnlTamTinh.ResumeLayout(false);
            pnlTamTinh.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private static Label TaoNhan(string text) => new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(15, 23, 42),
            Text = text
        };

        private static Guna.UI2.WinForms.Guna2TextBox TaoONhap(string placeholder, bool multi = false)
        {
            var tb = new Guna.UI2.WinForms.Guna2TextBox
            {
                BorderColor = Color.FromArgb(100, 116, 139),
                BorderThickness = 1,
                BorderRadius = 2,
                FillColor = Color.White,
                Font = new Font("Segoe UI", 9.75F),
                ForeColor = Color.FromArgb(15, 23, 42),
                PlaceholderText = placeholder,
                Multiline = multi,
                ScrollBars = multi ? ScrollBars.Vertical : ScrollBars.None
            };
            tb.FocusedState.BorderColor = UITheme.Primary;
            return tb;
        }

        #endregion

        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private Label lblRoomBadge;
        private GroupBox grpKhachHang;
        private Guna.UI2.WinForms.Guna2TextBox txtTraCuuKH;
        private Button btnTraCuuKH;
        private Label lblTraCuuResult;
        private Label lblHoTenKH;
        private Guna.UI2.WinForms.Guna2TextBox txtHoTenKH;
        private Label lblCCCD;
        private Guna.UI2.WinForms.Guna2TextBox txtCCCD;
        private Label lblSDT;
        private Guna.UI2.WinForms.Guna2TextBox txtSDT;
        private Label lblLoaiKhach;
        private ComboBox cbLoaiKhach;
        private Label lblTenDN;
        private Guna.UI2.WinForms.Guna2TextBox txtTenDN;
        private Label lblMST;
        private Guna.UI2.WinForms.Guna2TextBox txtMST;
        private Label lblDiaChiDN;
        private Guna.UI2.WinForms.Guna2TextBox txtDiaChiDN;
        private Label lblGhiChuKhach;
        private Guna.UI2.WinForms.Guna2TextBox txtGhiChuKhach;

        private GroupBox grpPhong;
        private Label lblLoaiPhong;
        private ComboBox cbLoaiPhong;
        private Label lblChonPhong;
        private ComboBox cbChonPhong;
        private Label lblNgayNhan;
        private DateTimePicker dtpNgayNhan;
        private Label lblNgayTra;
        private DateTimePicker dtpNgayTra;
        private Label lblSoKhach;
        private Guna.UI2.WinForms.Guna2TextBox txtSoKhach;
        private Label lblSucChuaHint;
        private Label lblDonGia;
        private Guna.UI2.WinForms.Guna2TextBox txtDonGia;
        private Panel pnlTamTinh;
        private Label lblTamTinhTitle;
        private Label lblTamTinhTien;
        private Label lblTienCoc;
        private Guna.UI2.WinForms.Guna2TextBox txtTienCoc;
        private Label lblGhiChuLuuTru;
        private Guna.UI2.WinForms.Guna2TextBox txtGhiChuLuuTru;

        private Label lblTongKet;
        private Button btnXacNhanCheckIn;
        private Button btnHuy;
    }
}
