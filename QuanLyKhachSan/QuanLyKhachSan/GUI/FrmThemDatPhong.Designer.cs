using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    partial class FrmThemDatPhong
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
            grpDangKy = new GroupBox();
            lblLoaiPhong = new Label();
            cbLoaiPhong = new ComboBox();
            lblNgayNhan = new Label();
            dtpNgayNhan = new DateTimePicker();
            lblPhong = new Label();
            cbPhong = new ComboBox();
            lblNgayTra = new Label();
            dtpNgayTra = new DateTimePicker();
            lblTienCoc = new Label();
            txtTienCoc = new TextBox();
            grpTimKhach = new GroupBox();
            lblTimKhach = new Label();
            txtTimKhach = new TextBox();
            btnTimKhach = new Button();
            btnLamMoiKhach = new Button();
            grpKhachHang = new GroupBox();
            lblHoTen = new Label();
            cbHoTen = new ComboBox();
            lblLoaiKhach = new Label();
            cbLoaiKhach = new ComboBox();
            lblCCCD = new Label();
            txtCCCD = new TextBox();
            lblSDT = new Label();
            txtSDT = new TextBox();
            grpLoaiPhong = new GroupBox();
            lblInfoMaLoai = new Label();
            txtInfoMaLoai = new TextBox();
            lblInfoTenLoai = new Label();
            txtInfoTenLoai = new TextBox();
            lblInfoSucChua = new Label();
            txtInfoSucChua = new TextBox();
            lblInfoGia = new Label();
            txtInfoGia = new TextBox();
            grpChucNang = new GroupBox();
            toggleWalkIn = new CheckBox();
            btnLuu = new Button();
            btnHuy = new Button();
            grpDanhSach = new GroupBox();
            dgvDanhSachDat = new DataGridView();
            grpDangKy.SuspendLayout();
            grpTimKhach.SuspendLayout();
            grpKhachHang.SuspendLayout();
            grpLoaiPhong.SuspendLayout();
            grpChucNang.SuspendLayout();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachDat).BeginInit();
            SuspendLayout();
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(30, 58, 138);
            lblHeaderTitle.Location = new Point(22, 16);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(280, 28);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "TẠO PHIẾU ĐẶT PHÒNG MỚI";
            // 
            // grpDangKy
            // 
            grpDangKy.BackColor = SystemColors.Control;
            grpDangKy.Controls.Add(lblLoaiPhong);
            grpDangKy.Controls.Add(cbLoaiPhong);
            grpDangKy.Controls.Add(lblNgayNhan);
            grpDangKy.Controls.Add(dtpNgayNhan);
            grpDangKy.Controls.Add(lblPhong);
            grpDangKy.Controls.Add(cbPhong);
            grpDangKy.Controls.Add(lblNgayTra);
            grpDangKy.Controls.Add(dtpNgayTra);
            grpDangKy.Controls.Add(lblTienCoc);
            grpDangKy.Controls.Add(txtTienCoc);
            grpDangKy.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grpDangKy.ForeColor = Color.FromArgb(30, 58, 138);
            grpDangKy.Location = new Point(22, 54);
            grpDangKy.Name = "grpDangKy";
            grpDangKy.Size = new Size(680, 260);
            grpDangKy.TabIndex = 1;
            grpDangKy.TabStop = false;
            grpDangKy.Text = "Thông tin đăng ký";
            // 
            // lblLoaiPhong
            // 
            lblLoaiPhong.AutoSize = true;
            lblLoaiPhong.Font = new Font("Segoe UI", 9.5F);
            lblLoaiPhong.ForeColor = Color.FromArgb(15, 23, 42);
            lblLoaiPhong.Location = new Point(20, 28);
            lblLoaiPhong.Name = "lblLoaiPhong";
            lblLoaiPhong.Size = new Size(101, 17);
            lblLoaiPhong.TabIndex = 0;
            lblLoaiPhong.Text = "Loại phòng (*):";
            // 
            // cbLoaiPhong
            // 
            cbLoaiPhong.BackColor = Color.White;
            cbLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLoaiPhong.Font = new Font("Segoe UI", 9.75F);
            cbLoaiPhong.Location = new Point(20, 58);
            cbLoaiPhong.Name = "cbLoaiPhong";
            cbLoaiPhong.Size = new Size(310, 25);
            cbLoaiPhong.TabIndex = 1;
            cbLoaiPhong.SelectedIndexChanged += CbLoaiPhong_SelectedIndexChanged;
            // 
            // lblNgayNhan
            // 
            lblNgayNhan.AutoSize = true;
            lblNgayNhan.Font = new Font("Segoe UI", 9.5F);
            lblNgayNhan.ForeColor = Color.FromArgb(15, 23, 42);
            lblNgayNhan.Location = new Point(350, 28);
            lblNgayNhan.Name = "lblNgayNhan";
            lblNgayNhan.Size = new Size(99, 17);
            lblNgayNhan.TabIndex = 2;
            lblNgayNhan.Text = "Ngày nhận (*):";
            // 
            // dtpNgayNhan
            // 
            dtpNgayNhan.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpNgayNhan.Font = new Font("Segoe UI", 9.5F);
            dtpNgayNhan.Format = DateTimePickerFormat.Custom;
            dtpNgayNhan.Location = new Point(350, 58);
            dtpNgayNhan.Name = "dtpNgayNhan";
            dtpNgayNhan.Size = new Size(310, 24);
            dtpNgayNhan.TabIndex = 3;
            // 
            // lblPhong
            // 
            lblPhong.AutoSize = true;
            lblPhong.Font = new Font("Segoe UI", 9.5F);
            lblPhong.ForeColor = Color.FromArgb(15, 23, 42);
            lblPhong.Location = new Point(20, 100);
            lblPhong.Name = "lblPhong";
            lblPhong.Size = new Size(154, 17);
            lblPhong.TabIndex = 4;
            lblPhong.Text = "Chọn phòng (Tùy chọn):";
            // 
            // cbPhong
            // 
            cbPhong.BackColor = Color.White;
            cbPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPhong.Font = new Font("Segoe UI", 9.75F);
            cbPhong.Location = new Point(20, 130);
            cbPhong.Name = "cbPhong";
            cbPhong.Size = new Size(310, 25);
            cbPhong.TabIndex = 5;
            // 
            // lblNgayTra
            // 
            lblNgayTra.AutoSize = true;
            lblNgayTra.Font = new Font("Segoe UI", 9.5F);
            lblNgayTra.ForeColor = Color.FromArgb(15, 23, 42);
            lblNgayTra.Location = new Point(350, 100);
            lblNgayTra.Name = "lblNgayTra";
            lblNgayTra.Size = new Size(85, 17);
            lblNgayTra.TabIndex = 6;
            lblNgayTra.Text = "Ngày trả (*):";
            // 
            // dtpNgayTra
            // 
            dtpNgayTra.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpNgayTra.Font = new Font("Segoe UI", 9.5F);
            dtpNgayTra.Format = DateTimePickerFormat.Custom;
            dtpNgayTra.Location = new Point(350, 130);
            dtpNgayTra.Name = "dtpNgayTra";
            dtpNgayTra.Size = new Size(310, 24);
            dtpNgayTra.TabIndex = 7;
            // 
            // lblTienCoc
            // 
            lblTienCoc.AutoSize = true;
            lblTienCoc.Font = new Font("Segoe UI", 9.5F);
            lblTienCoc.ForeColor = Color.FromArgb(15, 23, 42);
            lblTienCoc.Location = new Point(20, 172);
            lblTienCoc.Name = "lblTienCoc";
            lblTienCoc.Size = new Size(131, 17);
            lblTienCoc.TabIndex = 8;
            lblTienCoc.Text = "Tiền đặt cọc (VNĐ):";
            // 
            // txtTienCoc
            // 
            txtTienCoc.BackColor = Color.White;
            txtTienCoc.BorderStyle = BorderStyle.FixedSingle;
            txtTienCoc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtTienCoc.ForeColor = Color.FromArgb(15, 23, 42);
            txtTienCoc.Location = new Point(20, 202);
            txtTienCoc.Name = "txtTienCoc";
            txtTienCoc.PlaceholderText = "0";
            txtTienCoc.Size = new Size(310, 25);
            txtTienCoc.TabIndex = 9;
            // 
            // grpTimKhach
            // 
            grpTimKhach.BackColor = SystemColors.Control;
            grpTimKhach.Controls.Add(lblTimKhach);
            grpTimKhach.Controls.Add(txtTimKhach);
            grpTimKhach.Controls.Add(btnTimKhach);
            grpTimKhach.Controls.Add(btnLamMoiKhach);
            grpTimKhach.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grpTimKhach.ForeColor = Color.FromArgb(30, 58, 138);
            grpTimKhach.Location = new Point(22, 326);
            grpTimKhach.Name = "grpTimKhach";
            grpTimKhach.Size = new Size(680, 104);
            grpTimKhach.TabIndex = 2;
            grpTimKhach.TabStop = false;
            grpTimKhach.Text = "Tìm kiếm khách hàng";
            // 
            // lblTimKhach
            // 
            lblTimKhach.AutoSize = true;
            lblTimKhach.Font = new Font("Segoe UI", 9.5F);
            lblTimKhach.ForeColor = Color.FromArgb(15, 23, 42);
            lblTimKhach.Location = new Point(20, 28);
            lblTimKhach.Name = "lblTimKhach";
            lblTimKhach.Size = new Size(141, 17);
            lblTimKhach.TabIndex = 0;
            lblTimKhach.Text = "CCCD / Số điện thoại:";
            // 
            // txtTimKhach
            // 
            txtTimKhach.BackColor = Color.White;
            txtTimKhach.BorderStyle = BorderStyle.FixedSingle;
            txtTimKhach.Font = new Font("Segoe UI", 9.75F);
            txtTimKhach.ForeColor = Color.FromArgb(15, 23, 42);
            txtTimKhach.Location = new Point(20, 58);
            txtTimKhach.Name = "txtTimKhach";
            txtTimKhach.PlaceholderText = "Nhập CCCD hoặc SĐT...";
            txtTimKhach.Size = new Size(408, 25);
            txtTimKhach.TabIndex = 1;
            // 
            // btnTimKhach
            // 
            btnTimKhach.Cursor = Cursors.Hand;
            btnTimKhach.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimKhach.Location = new Point(440, 56);
            btnTimKhach.Name = "btnTimKhach";
            btnTimKhach.Size = new Size(108, 32);
            btnTimKhach.TabIndex = 2;
            btnTimKhach.Text = "Tìm kiếm";
            btnTimKhach.Click += BtnTimKhach_Click;
            // 
            // btnLamMoiKhach
            // 
            btnLamMoiKhach.Cursor = Cursors.Hand;
            btnLamMoiKhach.Font = new Font("Segoe UI", 9.5F);
            btnLamMoiKhach.Location = new Point(556, 56);
            btnLamMoiKhach.Name = "btnLamMoiKhach";
            btnLamMoiKhach.Size = new Size(104, 32);
            btnLamMoiKhach.TabIndex = 3;
            btnLamMoiKhach.Text = "Làm mới";
            btnLamMoiKhach.Click += BtnLamMoiKhach_Click;
            // 
            // grpKhachHang
            // 
            grpKhachHang.BackColor = SystemColors.Control;
            grpKhachHang.Controls.Add(lblHoTen);
            grpKhachHang.Controls.Add(cbHoTen);
            grpKhachHang.Controls.Add(lblLoaiKhach);
            grpKhachHang.Controls.Add(cbLoaiKhach);
            grpKhachHang.Controls.Add(lblCCCD);
            grpKhachHang.Controls.Add(txtCCCD);
            grpKhachHang.Controls.Add(lblSDT);
            grpKhachHang.Controls.Add(txtSDT);
            grpKhachHang.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grpKhachHang.ForeColor = Color.FromArgb(30, 58, 138);
            grpKhachHang.Location = new Point(22, 442);
            grpKhachHang.Name = "grpKhachHang";
            grpKhachHang.Size = new Size(680, 384);
            grpKhachHang.TabIndex = 3;
            grpKhachHang.TabStop = false;
            grpKhachHang.Text = "Thông tin khách hàng";
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9.5F);
            lblHoTen.ForeColor = Color.FromArgb(15, 23, 42);
            lblHoTen.Location = new Point(20, 28);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(92, 17);
            lblHoTen.TabIndex = 0;
            lblHoTen.Text = "Họ và tên (*):";
            // 
            // cbHoTen
            // 
            cbHoTen.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbHoTen.AutoCompleteSource = AutoCompleteSource.ListItems;
            cbHoTen.BackColor = Color.White;
            cbHoTen.DropDownHeight = 260;
            cbHoTen.Font = new Font("Segoe UI", 9.75F);
            cbHoTen.IntegralHeight = false;
            cbHoTen.Location = new Point(20, 58);
            cbHoTen.Name = "cbHoTen";
            cbHoTen.Size = new Size(310, 25);
            cbHoTen.TabIndex = 1;
            cbHoTen.SelectedIndexChanged += CbHoTen_SelectedIndexChanged;
            cbHoTen.KeyDown += CbHoTen_KeyDown;
            cbHoTen.KeyUp += CbHoTen_KeyUp;
            cbHoTen.Leave += CbHoTen_Leave;
            // 
            // lblLoaiKhach
            // 
            lblLoaiKhach.AutoSize = true;
            lblLoaiKhach.Font = new Font("Segoe UI", 9.5F);
            lblLoaiKhach.ForeColor = Color.FromArgb(15, 23, 42);
            lblLoaiKhach.Location = new Point(350, 28);
            lblLoaiKhach.Name = "lblLoaiKhach";
            lblLoaiKhach.Size = new Size(116, 17);
            lblLoaiKhach.TabIndex = 2;
            lblLoaiKhach.Text = "Loại khách hàng:";
            // 
            // cbLoaiKhach
            // 
            cbLoaiKhach.BackColor = Color.White;
            cbLoaiKhach.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLoaiKhach.Font = new Font("Segoe UI", 9.75F);
            cbLoaiKhach.Items.AddRange(new object[] { "Khách lẻ", "Khách công ty" });
            cbLoaiKhach.Location = new Point(350, 58);
            cbLoaiKhach.Name = "cbLoaiKhach";
            cbLoaiKhach.Size = new Size(310, 25);
            cbLoaiKhach.TabIndex = 3;
            // 
            // lblCCCD
            // 
            lblCCCD.AutoSize = true;
            lblCCCD.Font = new Font("Segoe UI", 9.5F);
            lblCCCD.ForeColor = Color.FromArgb(15, 23, 42);
            lblCCCD.Location = new Point(20, 100);
            lblCCCD.Name = "lblCCCD";
            lblCCCD.Size = new Size(148, 17);
            lblCCCD.TabIndex = 4;
            lblCCCD.Text = "Số CCCD / Hộ chiếu (*):";
            // 
            // txtCCCD
            // 
            txtCCCD.BackColor = Color.White;
            txtCCCD.BorderStyle = BorderStyle.FixedSingle;
            txtCCCD.Font = new Font("Segoe UI", 9.75F);
            txtCCCD.ForeColor = Color.FromArgb(15, 23, 42);
            txtCCCD.Location = new Point(20, 130);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.PlaceholderText = "12 chữ số CCCD...";
            txtCCCD.Size = new Size(310, 25);
            txtCCCD.TabIndex = 5;
            txtCCCD.Leave += TxtCCCD_Leave;
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.Font = new Font("Segoe UI", 9.5F);
            lblSDT.ForeColor = Color.FromArgb(15, 23, 42);
            lblSDT.Location = new Point(350, 100);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(106, 17);
            lblSDT.TabIndex = 6;
            lblSDT.Text = "Số điện thoại (*):";
            // 
            // txtSDT
            // 
            txtSDT.BackColor = Color.White;
            txtSDT.BorderStyle = BorderStyle.FixedSingle;
            txtSDT.Font = new Font("Segoe UI", 9.75F);
            txtSDT.ForeColor = Color.FromArgb(15, 23, 42);
            txtSDT.Location = new Point(350, 130);
            txtSDT.Name = "txtSDT";
            txtSDT.PlaceholderText = "VD: 0912345678";
            txtSDT.Size = new Size(310, 25);
            txtSDT.TabIndex = 7;
            txtSDT.Leave += TxtSDT_Leave;
            // 
            // grpLoaiPhong
            // 
            grpLoaiPhong.BackColor = SystemColors.Control;
            grpLoaiPhong.Controls.Add(lblInfoMaLoai);
            grpLoaiPhong.Controls.Add(txtInfoMaLoai);
            grpLoaiPhong.Controls.Add(lblInfoTenLoai);
            grpLoaiPhong.Controls.Add(txtInfoTenLoai);
            grpLoaiPhong.Controls.Add(lblInfoSucChua);
            grpLoaiPhong.Controls.Add(txtInfoSucChua);
            grpLoaiPhong.Controls.Add(lblInfoGia);
            grpLoaiPhong.Controls.Add(txtInfoGia);
            grpLoaiPhong.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grpLoaiPhong.ForeColor = Color.FromArgb(30, 58, 138);
            grpLoaiPhong.Location = new Point(720, 54);
            grpLoaiPhong.Name = "grpLoaiPhong";
            grpLoaiPhong.Size = new Size(360, 376);
            grpLoaiPhong.TabIndex = 4;
            grpLoaiPhong.TabStop = false;
            grpLoaiPhong.Text = "Thông tin loại phòng";
            // 
            // lblInfoMaLoai
            // 
            lblInfoMaLoai.AutoSize = true;
            lblInfoMaLoai.Font = new Font("Segoe UI", 9.5F);
            lblInfoMaLoai.ForeColor = Color.FromArgb(15, 23, 42);
            lblInfoMaLoai.Location = new Point(22, 30);
            lblInfoMaLoai.Name = "lblInfoMaLoai";
            lblInfoMaLoai.Size = new Size(99, 17);
            lblInfoMaLoai.TabIndex = 0;
            lblInfoMaLoai.Text = "Mã loại phòng:";
            // 
            // txtInfoMaLoai
            // 
            txtInfoMaLoai.BackColor = Color.White;
            txtInfoMaLoai.BorderStyle = BorderStyle.FixedSingle;
            txtInfoMaLoai.Font = new Font("Segoe UI", 9.75F);
            txtInfoMaLoai.ForeColor = Color.FromArgb(15, 23, 42);
            txtInfoMaLoai.Location = new Point(22, 60);
            txtInfoMaLoai.Name = "txtInfoMaLoai";
            txtInfoMaLoai.ReadOnly = true;
            txtInfoMaLoai.Size = new Size(316, 25);
            txtInfoMaLoai.TabIndex = 1;
            txtInfoMaLoai.TabStop = false;
            // 
            // lblInfoTenLoai
            // 
            lblInfoTenLoai.AutoSize = true;
            lblInfoTenLoai.Font = new Font("Segoe UI", 9.5F);
            lblInfoTenLoai.ForeColor = Color.FromArgb(15, 23, 42);
            lblInfoTenLoai.Location = new Point(22, 104);
            lblInfoTenLoai.Name = "lblInfoTenLoai";
            lblInfoTenLoai.Size = new Size(102, 17);
            lblInfoTenLoai.TabIndex = 2;
            lblInfoTenLoai.Text = "Tên loại phòng:";
            // 
            // txtInfoTenLoai
            // 
            txtInfoTenLoai.BackColor = Color.White;
            txtInfoTenLoai.BorderStyle = BorderStyle.FixedSingle;
            txtInfoTenLoai.Font = new Font("Segoe UI", 9.75F);
            txtInfoTenLoai.ForeColor = Color.FromArgb(15, 23, 42);
            txtInfoTenLoai.Location = new Point(22, 134);
            txtInfoTenLoai.Name = "txtInfoTenLoai";
            txtInfoTenLoai.ReadOnly = true;
            txtInfoTenLoai.Size = new Size(316, 25);
            txtInfoTenLoai.TabIndex = 3;
            txtInfoTenLoai.TabStop = false;
            // 
            // lblInfoSucChua
            // 
            lblInfoSucChua.AutoSize = true;
            lblInfoSucChua.Font = new Font("Segoe UI", 9.5F);
            lblInfoSucChua.ForeColor = Color.FromArgb(15, 23, 42);
            lblInfoSucChua.Location = new Point(22, 178);
            lblInfoSucChua.Name = "lblInfoSucChua";
            lblInfoSucChua.Size = new Size(106, 17);
            lblInfoSucChua.TabIndex = 4;
            lblInfoSucChua.Text = "Số người tối đa:";
            // 
            // txtInfoSucChua
            // 
            txtInfoSucChua.BackColor = Color.White;
            txtInfoSucChua.BorderStyle = BorderStyle.FixedSingle;
            txtInfoSucChua.Font = new Font("Segoe UI", 9.75F);
            txtInfoSucChua.ForeColor = Color.FromArgb(15, 23, 42);
            txtInfoSucChua.Location = new Point(22, 208);
            txtInfoSucChua.Name = "txtInfoSucChua";
            txtInfoSucChua.ReadOnly = true;
            txtInfoSucChua.Size = new Size(316, 25);
            txtInfoSucChua.TabIndex = 5;
            txtInfoSucChua.TabStop = false;
            // 
            // lblInfoGia
            // 
            lblInfoGia.AutoSize = true;
            lblInfoGia.Font = new Font("Segoe UI", 9.5F);
            lblInfoGia.ForeColor = Color.FromArgb(15, 23, 42);
            lblInfoGia.Location = new Point(22, 252);
            lblInfoGia.Name = "lblInfoGia";
            lblInfoGia.Size = new Size(94, 17);
            lblInfoGia.TabIndex = 6;
            lblInfoGia.Text = "Giá theo ngày:";
            // 
            // txtInfoGia
            // 
            txtInfoGia.BackColor = Color.White;
            txtInfoGia.BorderStyle = BorderStyle.FixedSingle;
            txtInfoGia.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            txtInfoGia.ForeColor = Color.FromArgb(30, 58, 138);
            txtInfoGia.Location = new Point(22, 282);
            txtInfoGia.Name = "txtInfoGia";
            txtInfoGia.ReadOnly = true;
            txtInfoGia.Size = new Size(316, 26);
            txtInfoGia.TabIndex = 7;
            txtInfoGia.TabStop = false;
            // 
            // grpChucNang
            // 
            grpChucNang.BackColor = SystemColors.Control;
            grpChucNang.Controls.Add(toggleWalkIn);
            grpChucNang.Controls.Add(btnLuu);
            grpChucNang.Controls.Add(btnHuy);
            grpChucNang.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grpChucNang.ForeColor = Color.FromArgb(30, 58, 138);
            grpChucNang.Location = new Point(720, 442);
            grpChucNang.Name = "grpChucNang";
            grpChucNang.Size = new Size(360, 384);
            grpChucNang.TabIndex = 5;
            grpChucNang.TabStop = false;
            grpChucNang.Text = "Chức năng";
            // 
            // toggleWalkIn
            // 
            toggleWalkIn.BackColor = Color.White;
            toggleWalkIn.Cursor = Cursors.Hand;
            toggleWalkIn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            toggleWalkIn.ForeColor = Color.FromArgb(15, 23, 42);
            toggleWalkIn.Location = new Point(22, 36);
            toggleWalkIn.Name = "toggleWalkIn";
            toggleWalkIn.Padding = new Padding(10, 0, 0, 0);
            toggleWalkIn.Size = new Size(316, 38);
            toggleWalkIn.TabIndex = 0;
            toggleWalkIn.Text = "  Nhận phòng ngay (Walk-in)";
            toggleWalkIn.UseVisualStyleBackColor = false;
            toggleWalkIn.CheckedChanged += ToggleWalkIn_CheckedChanged;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(37, 99, 235);
            btnLuu.Cursor = Cursors.Hand;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(22, 88);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(316, 44);
            btnLuu.TabIndex = 1;
            btnLuu.Text = "Đặt phòng";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += BtnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.Font = new Font("Segoe UI", 10F);
            btnHuy.Location = new Point(22, 144);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(316, 42);
            btnHuy.TabIndex = 2;
            btnHuy.Text = "Đóng";
            btnHuy.Click += btnHuy_Click;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpDanhSach.BackColor = SystemColors.Control;
            grpDanhSach.Controls.Add(dgvDanhSachDat);
            grpDanhSach.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grpDanhSach.ForeColor = Color.FromArgb(30, 58, 138);
            grpDanhSach.Location = new Point(1098, 54);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(440, 772);
            grpDanhSach.TabIndex = 6;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách loại phòng";
            // 
            // dgvDanhSachDat
            // 
            dgvDanhSachDat.AllowUserToAddRows = false;
            dgvDanhSachDat.AllowUserToDeleteRows = false;
            dgvDanhSachDat.AllowUserToResizeRows = false;
            dgvDanhSachDat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDanhSachDat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDanhSachDat.BackgroundColor = Color.White;
            dgvDanhSachDat.ColumnHeadersHeight = 36;
            dgvDanhSachDat.Font = new Font("Segoe UI", 9.5F);
            dgvDanhSachDat.Location = new Point(12, 32);
            dgvDanhSachDat.MultiSelect = false;
            dgvDanhSachDat.Name = "dgvDanhSachDat";
            dgvDanhSachDat.ReadOnly = true;
            dgvDanhSachDat.RowHeadersVisible = false;
            dgvDanhSachDat.RowTemplate.Height = 34;
            dgvDanhSachDat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhSachDat.Size = new Size(416, 726);
            dgvDanhSachDat.TabIndex = 0;
            dgvDanhSachDat.CellClick += DgvDanhSachLoaiPhong_CellClick;
            // 
            // FrmThemDatPhong
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1560, 842);
            Controls.Add(lblHeaderTitle);
            Controls.Add(grpDangKy);
            Controls.Add(grpTimKhach);
            Controls.Add(grpKhachHang);
            Controls.Add(grpLoaiPhong);
            Controls.Add(grpChucNang);
            Controls.Add(grpDanhSach);
            MinimumSize = new Size(1400, 860);
            Name = "FrmThemDatPhong";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đặt phòng";
            Load += FrmThemDatPhong_Load;
            grpDangKy.ResumeLayout(false);
            grpDangKy.PerformLayout();
            grpTimKhach.ResumeLayout(false);
            grpTimKhach.PerformLayout();
            grpKhachHang.ResumeLayout(false);
            grpKhachHang.PerformLayout();
            grpLoaiPhong.ResumeLayout(false);
            grpLoaiPhong.PerformLayout();
            grpChucNang.ResumeLayout(false);
            grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachDat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeaderTitle;
        private GroupBox grpDangKy;
        private Label lblLoaiPhong;
        private ComboBox cbLoaiPhong;
        private Label lblNgayNhan;
        private DateTimePicker dtpNgayNhan;
        private Label lblPhong;
        private ComboBox cbPhong;
        private Label lblNgayTra;
        private DateTimePicker dtpNgayTra;
        private Label lblTienCoc;
        private TextBox txtTienCoc;
        private GroupBox grpTimKhach;
        private Label lblTimKhach;
        private TextBox txtTimKhach;
        private Button btnTimKhach;
        private Button btnLamMoiKhach;
        private GroupBox grpKhachHang;
        private Label lblHoTen;
        private ComboBox cbHoTen;
        private Label lblLoaiKhach;
        private ComboBox cbLoaiKhach;
        private Label lblCCCD;
        private TextBox txtCCCD;
        private Label lblSDT;
        private TextBox txtSDT;
        private GroupBox grpLoaiPhong;
        private Label lblInfoMaLoai;
        private TextBox txtInfoMaLoai;
        private Label lblInfoTenLoai;
        private TextBox txtInfoTenLoai;
        private Label lblInfoSucChua;
        private TextBox txtInfoSucChua;
        private Label lblInfoGia;
        private TextBox txtInfoGia;
        private GroupBox grpChucNang;
        private CheckBox toggleWalkIn;
        private Button btnLuu;
        private Button btnHuy;
        private GroupBox grpDanhSach;
        private DataGridView dgvDanhSachDat;
    }
}
