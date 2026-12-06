using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    partial class FrmCongNo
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
            pnlHeader = new Panel();
            lblHeaderTitle = new Label();
            pnlBody = new TableLayoutPanel();
            grpTongQuan = new GroupBox();
            tlpKpi = new TableLayoutPanel();

            pnlKpiConLai = new Panel();
            lblKpiConLaiCaption = new Label();
            lblKpiConLai = new Label();
            lblKpiConLaiSub = new Label();

            pnlKpiSoHoaDon = new Panel();
            lblKpiSoHoaDonCaption = new Label();
            lblKpiSoHoaDon = new Label();
            lblKpiSoHoaDonSub = new Label();

            pnlKpiDaThu = new Panel();
            lblKpiDaThuCaption = new Label();
            lblKpiDaThu = new Label();
            lblKpiDaThuSub = new Label();

            pnlKpiQuaHan = new Panel();
            lblKpiQuaHanCaption = new Label();
            lblKpiQuaHan = new Label();
            lblKpiQuaHanSub = new Label();

            tlpMain = new TableLayoutPanel();
            grpDanhSach = new GroupBox();
            layoutDanhSach = new TableLayoutPanel();
            flowLocTuoiNo = new FlowLayoutPanel();
            pnlGridHost = new Panel();
            dgvCongNo = new DataGridView();
            lblEmptyCongNo = new Label();

            grpThuTien = new GroupBox();
            cardThuTien = new Panel();
            layoutThuTien = new TableLayoutPanel();
            tlpHeaderThuTien = new TableLayoutPanel();
            lblPhuDeThuTien = new Label();
            cardHoaDonDangChon = new Guna.UI2.WinForms.Guna2Panel();
            layoutHoaDon = new TableLayoutPanel();
            lblHoaDonDangChon = new Label();
            lblKhachDangChon = new Label();
            lblLienHeDangChon = new Label();
            lblPhongNgayDangChon = new Label();
            lblConLaiCaption = new Label();
            lblConLaiDangChon = new Label();
            lblPhatUocTinh = new Label();

            tlpNhapLieu = new TableLayoutPanel();
            lblSoTienCaption = new Label();
            txtSoTien = new Guna.UI2.WinForms.Guna2TextBox();
            lblPhuongThucCaption = new Label();
            cbPhuongThuc = new Guna.UI2.WinForms.Guna2ComboBox();
            btnThu = new Guna.UI2.WinForms.Guna2Button();
            lblGhiChuThuTien = new Label();

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            grpTongQuan.SuspendLayout();
            tlpKpi.SuspendLayout();
            tlpMain.SuspendLayout();
            grpDanhSach.SuspendLayout();
            layoutDanhSach.SuspendLayout();
            pnlGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCongNo).BeginInit();
            grpThuTien.SuspendLayout();
            cardThuTien.SuspendLayout();
            layoutThuTien.SuspendLayout();
            cardHoaDonDangChon.SuspendLayout();
            tlpNhapLieu.SuspendLayout();
            SuspendLayout();

            // Header
            pnlHeader.BackColor = SystemColors.Control;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 44;
            pnlHeader.Padding = new Padding(16, 8, 16, 0);
            pnlHeader.Paint += PnlHeader_Paint;

            lblHeaderTitle.Dock = DockStyle.Fill;
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(30, 58, 138);
            lblHeaderTitle.Text = "QUẢN LÝ CÔNG NỢ";
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleLeft;
            pnlHeader.Controls.Add(lblHeaderTitle);

            // Body
            pnlBody.BackColor = SystemColors.Control;
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.ColumnCount = 1;
            pnlBody.RowCount = 2;
            pnlBody.Padding = new Padding(16, 8, 16, 16);
            pnlBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 122F));
            pnlBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlBody.Paint += pnlBody_Paint;

            // GroupBox 1: Tổng quan công nợ
            grpTongQuan.Text = "Tổng quan công nợ";
            grpTongQuan.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grpTongQuan.ForeColor = Color.FromArgb(30, 58, 138);
            grpTongQuan.BackColor = SystemColors.Control;
            grpTongQuan.Dock = DockStyle.Fill;
            grpTongQuan.Margin = new Padding(0, 0, 0, 8);
            grpTongQuan.Padding = new Padding(10, 6, 10, 8);

            tlpKpi.Dock = DockStyle.Fill;
            tlpKpi.ColumnCount = 4;
            tlpKpi.RowCount = 1;
            for (int i = 0; i < 4; i++) tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            CauHinhOThongKe(pnlKpiConLai, lblKpiConLaiCaption, lblKpiConLai, lblKpiConLaiSub,
                "Tổng còn lại", "0 đ", "Số dư cần thu", Color.FromArgb(220, 38, 38), new Padding(0, 0, 8, 0));
            CauHinhOThongKe(pnlKpiSoHoaDon, lblKpiSoHoaDonCaption, lblKpiSoHoaDon, lblKpiSoHoaDonSub,
                "Số hóa đơn nợ", "0", "Đang theo dõi", Color.FromArgb(30, 58, 138), new Padding(4, 0, 4, 0));
            CauHinhOThongKe(pnlKpiDaThu, lblKpiDaThuCaption, lblKpiDaThu, lblKpiDaThuSub,
                "Đã thu trước", "0 đ", "Trên các đơn nợ", Color.FromArgb(22, 163, 74), new Padding(4, 0, 4, 0));
            CauHinhOThongKe(pnlKpiQuaHan, lblKpiQuaHanCaption, lblKpiQuaHan, lblKpiQuaHanSub,
                "Nợ quá hạn (> 30 ngày)", "0 đ", "Cần ưu tiên thu", Color.FromArgb(217, 119, 6), new Padding(8, 0, 0, 0));

            tlpKpi.Controls.Add(pnlKpiConLai, 0, 0);
            tlpKpi.Controls.Add(pnlKpiSoHoaDon, 1, 0);
            tlpKpi.Controls.Add(pnlKpiDaThu, 2, 0);
            tlpKpi.Controls.Add(pnlKpiQuaHan, 3, 0);
            grpTongQuan.Controls.Add(tlpKpi);

            // Khu vực chính 2 cột
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.ColumnCount = 2;
            tlpMain.RowCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Cột trái: Danh sách công nợ
            grpDanhSach.Text = "Danh sách hóa đơn công nợ";
            grpDanhSach.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grpDanhSach.ForeColor = Color.FromArgb(30, 58, 138);
            grpDanhSach.BackColor = SystemColors.Control;
            grpDanhSach.Dock = DockStyle.Fill;
            grpDanhSach.Margin = new Padding(0, 0, 10, 0);
            grpDanhSach.Padding = new Padding(10, 8, 10, 10);

            layoutDanhSach.Dock = DockStyle.Fill;
            layoutDanhSach.ColumnCount = 1;
            layoutDanhSach.RowCount = 2;
            layoutDanhSach.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutDanhSach.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutDanhSach.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            flowLocTuoiNo.Dock = DockStyle.Fill;
            flowLocTuoiNo.AutoSize = true;
            flowLocTuoiNo.FlowDirection = FlowDirection.LeftToRight;
            flowLocTuoiNo.WrapContents = true;
            flowLocTuoiNo.Margin = new Padding(0, 0, 0, 8);

            pnlGridHost.Dock = DockStyle.Fill;
            dgvCongNo.Dock = DockStyle.Fill;
            dgvCongNo.AllowUserToAddRows = false;
            dgvCongNo.AllowUserToDeleteRows = false;
            dgvCongNo.ReadOnly = true;
            dgvCongNo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCongNo.MultiSelect = false;
            dgvCongNo.CellFormatting += DgvCongNo_CellFormatting;
            dgvCongNo.SelectionChanged += DgvCongNo_SelectionChanged;

            lblEmptyCongNo.Dock = DockStyle.Fill;
            lblEmptyCongNo.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblEmptyCongNo.ForeColor = Color.FromArgb(100, 116, 139);
            lblEmptyCongNo.TextAlign = ContentAlignment.MiddleCenter;
            lblEmptyCongNo.Visible = false;

            pnlGridHost.Controls.Add(dgvCongNo);
            pnlGridHost.Controls.Add(lblEmptyCongNo);
            lblEmptyCongNo.BringToFront();

            layoutDanhSach.Controls.Add(flowLocTuoiNo, 0, 0);
            layoutDanhSach.Controls.Add(pnlGridHost, 0, 1);
            grpDanhSach.Controls.Add(layoutDanhSach);

            // Cột phải: Thu tiền công nợ
            grpThuTien.Text = "Thông tin && thu tiền công nợ";
            grpThuTien.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grpThuTien.ForeColor = Color.FromArgb(30, 58, 138);
            grpThuTien.BackColor = SystemColors.Control;
            grpThuTien.Dock = DockStyle.Fill;
            grpThuTien.Margin = new Padding(4, 0, 0, 0);
            grpThuTien.Padding = new Padding(10, 8, 10, 10);

            cardThuTien.Dock = DockStyle.Fill;
            cardThuTien.BackColor = SystemColors.Control;

            layoutThuTien.Dock = DockStyle.Fill;
            layoutThuTien.ColumnCount = 1;
            layoutThuTien.RowCount = 3;
            layoutThuTien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutThuTien.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            layoutThuTien.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutThuTien.RowStyles.Add(new RowStyle(SizeType.Absolute, 198F));

            cardHoaDonDangChon.Dock = DockStyle.Fill;
            cardHoaDonDangChon.FillColor = Color.White;
            cardHoaDonDangChon.BorderColor = Color.FromArgb(203, 213, 225);
            cardHoaDonDangChon.BorderThickness = 1;
            cardHoaDonDangChon.BorderRadius = 0;

            layoutHoaDon.Dock = DockStyle.Fill;
            cardHoaDonDangChon.Controls.Add(layoutHoaDon);

            tlpNhapLieu.Dock = DockStyle.Fill;
            tlpNhapLieu.ColumnCount = 2;
            tlpNhapLieu.RowCount = 4;
            tlpNhapLieu.Padding = new Padding(0, 8, 0, 0);
            tlpNhapLieu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpNhapLieu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpNhapLieu.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpNhapLieu.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpNhapLieu.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpNhapLieu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblSoTienCaption.AutoSize = true;
            lblSoTienCaption.Font = new Font("Segoe UI", 9.5F);
            lblSoTienCaption.ForeColor = Color.FromArgb(15, 23, 42);
            lblSoTienCaption.Text = "Số tiền thu (VNĐ):";
            lblSoTienCaption.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

            lblPhuongThucCaption.AutoSize = true;
            lblPhuongThucCaption.Font = new Font("Segoe UI", 9.5F);
            lblPhuongThucCaption.ForeColor = Color.FromArgb(15, 23, 42);
            lblPhuongThucCaption.Text = "Phương thức:";
            lblPhuongThucCaption.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

            txtSoTien.Dock = DockStyle.Fill;
            txtSoTien.Margin = new Padding(0, 4, 10, 4);
            txtSoTien.BorderColor = Color.FromArgb(100, 116, 139);
            txtSoTien.BorderThickness = 1;
            txtSoTien.BorderRadius = 2;
            txtSoTien.FillColor = Color.White;
            txtSoTien.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtSoTien.ForeColor = Color.FromArgb(15, 23, 42);
            txtSoTien.PlaceholderText = "Nhập số tiền cần thu";
            txtSoTien.FocusedState.BorderColor = UITheme.Primary;

            cbPhuongThuc.Dock = DockStyle.Fill;
            cbPhuongThuc.Margin = new Padding(0, 4, 0, 4);
            cbPhuongThuc.BorderColor = Color.FromArgb(100, 116, 139);
            cbPhuongThuc.BorderRadius = 2;
            cbPhuongThuc.DrawMode = DrawMode.OwnerDrawFixed;
            cbPhuongThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPhuongThuc.FillColor = Color.White;
            cbPhuongThuc.Font = new Font("Segoe UI", 9.75F);
            cbPhuongThuc.ForeColor = Color.FromArgb(15, 23, 42);
            cbPhuongThuc.ItemHeight = 28;
            cbPhuongThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ tín dụng" });

            btnThu.Dock = DockStyle.Fill;
            btnThu.Margin = new Padding(0, 4, 0, 4);
            btnThu.BorderRadius = 2;
            btnThu.Cursor = Cursors.Hand;
            btnThu.FillColor = Color.FromArgb(22, 163, 74);
            btnThu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThu.ForeColor = Color.White;
            btnThu.Text = "Xác nhận thu tiền";
            btnThu.Click += BtnThu_Click;

            lblGhiChuThuTien.Dock = DockStyle.Fill;
            lblGhiChuThuTien.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblGhiChuThuTien.ForeColor = Color.FromArgb(100, 116, 139);
            lblGhiChuThuTien.Text = "Chọn một hóa đơn bên trái để thu toàn phần hoặc thu từng đợt.";
            lblGhiChuThuTien.TextAlign = ContentAlignment.MiddleLeft;

            tlpNhapLieu.Controls.Add(lblSoTienCaption, 0, 0);
            tlpNhapLieu.Controls.Add(lblPhuongThucCaption, 1, 0);
            tlpNhapLieu.Controls.Add(txtSoTien, 0, 1);
            tlpNhapLieu.Controls.Add(cbPhuongThuc, 1, 1);
            tlpNhapLieu.Controls.Add(btnThu, 0, 2);
            tlpNhapLieu.SetColumnSpan(btnThu, 2);
            tlpNhapLieu.Controls.Add(lblGhiChuThuTien, 0, 3);
            tlpNhapLieu.SetColumnSpan(lblGhiChuThuTien, 2);

            layoutThuTien.Controls.Add(cardHoaDonDangChon, 0, 1);
            layoutThuTien.Controls.Add(tlpNhapLieu, 0, 2);
            cardThuTien.Controls.Add(layoutThuTien);
            grpThuTien.Controls.Add(cardThuTien);

            tlpMain.Controls.Add(grpDanhSach, 0, 0);
            tlpMain.Controls.Add(grpThuTien, 1, 0);

            pnlBody.Controls.Add(grpTongQuan, 0, 0);
            pnlBody.Controls.Add(tlpMain, 0, 1);

            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Control;
            Size = new Size(1280, 780);
            MinimumSize = new Size(1060, 680);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "FrmCongNo";
            Load += FrmCongNo_Load;

            pnlHeader.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            grpTongQuan.ResumeLayout(false);
            tlpKpi.ResumeLayout(false);
            tlpMain.ResumeLayout(false);
            grpDanhSach.ResumeLayout(false);
            layoutDanhSach.ResumeLayout(false);
            layoutDanhSach.PerformLayout();
            pnlGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCongNo).EndInit();
            grpThuTien.ResumeLayout(false);
            cardThuTien.ResumeLayout(false);
            layoutThuTien.ResumeLayout(false);
            cardHoaDonDangChon.ResumeLayout(false);
            tlpNhapLieu.ResumeLayout(false);
            tlpNhapLieu.PerformLayout();
            ResumeLayout(false);
        }

        private static void CauHinhOThongKe(
            Panel box, Label lblCap, Label lblVal, Label lblSub,
            string caption, string value, string sub, Color valueColor, Padding margin)
        {
            box.BackColor = Color.White;
            box.BorderStyle = BorderStyle.FixedSingle;
            box.Dock = DockStyle.Fill;
            box.Margin = margin;
            box.Padding = new Padding(10, 4, 10, 4);

            lblCap.AutoSize = true;
            lblCap.Font = new Font("Segoe UI", 8.5F);
            lblCap.ForeColor = Color.FromArgb(100, 116, 139);
            lblCap.Location = new Point(10, 6);
            lblCap.Text = caption;

            lblVal.AutoSize = true;
            lblVal.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblVal.ForeColor = valueColor;
            lblVal.Location = new Point(10, 24);
            lblVal.Text = value;

            lblSub.AutoSize = true;
            lblSub.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblSub.Location = new Point(10, 50);
            lblSub.Text = sub;

            box.Controls.Add(lblCap);
            box.Controls.Add(lblVal);
            box.Controls.Add(lblSub);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private TableLayoutPanel pnlBody;
        private GroupBox grpTongQuan;
        private TableLayoutPanel tlpKpi;

        private Panel pnlKpiConLai;
        private Label lblKpiConLaiCaption;
        private Label lblKpiConLai;
        private Label lblKpiConLaiSub;

        private Panel pnlKpiSoHoaDon;
        private Label lblKpiSoHoaDonCaption;
        private Label lblKpiSoHoaDon;
        private Label lblKpiSoHoaDonSub;

        private Panel pnlKpiDaThu;
        private Label lblKpiDaThuCaption;
        private Label lblKpiDaThu;
        private Label lblKpiDaThuSub;

        private Panel pnlKpiQuaHan;
        private Label lblKpiQuaHanCaption;
        private Label lblKpiQuaHan;
        private Label lblKpiQuaHanSub;

        private TableLayoutPanel tlpMain;
        private GroupBox grpDanhSach;
        private TableLayoutPanel layoutDanhSach;
        private FlowLayoutPanel flowLocTuoiNo;
        private Panel pnlGridHost;
        private DataGridView dgvCongNo;
        private Label lblEmptyCongNo;

        private GroupBox grpThuTien;
        private Panel cardThuTien;
        private TableLayoutPanel layoutThuTien;
        private TableLayoutPanel tlpHeaderThuTien;
        private Label lblPhuDeThuTien;
        private Guna.UI2.WinForms.Guna2Panel cardHoaDonDangChon;
        private TableLayoutPanel layoutHoaDon;
        private Label lblHoaDonDangChon;
        private Label lblKhachDangChon;
        private Label lblLienHeDangChon;
        private Label lblPhongNgayDangChon;
        private Label lblConLaiCaption;
        private Label lblConLaiDangChon;
        private Label lblPhatUocTinh;

        private TableLayoutPanel tlpNhapLieu;
        private Label lblSoTienCaption;
        private Guna.UI2.WinForms.Guna2TextBox txtSoTien;
        private Label lblPhuongThucCaption;
        private Guna.UI2.WinForms.Guna2ComboBox cbPhuongThuc;
        private Guna.UI2.WinForms.Guna2Button btnThu;
        private Label lblGhiChuThuTien;
    }
}
