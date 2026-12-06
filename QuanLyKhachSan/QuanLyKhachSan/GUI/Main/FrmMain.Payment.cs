using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        private Guna.UI2.WinForms.Guna2ComboBox cbTT_Phong;
        private Guna.UI2.WinForms.Guna2ComboBox cbTT_KhuyenMai;
        private Guna.UI2.WinForms.Guna2ComboBox cbTT_PhuongThuc;
        private Guna.UI2.WinForms.Guna2TextBox txtTT_SoTienTra;
        private Label lblTT_ConLai;
        private TableLayoutPanel tlpTT_ThongTin;
        private DataGridView dgvTT_BangKe;
        private Label lblTT_CapPhong;
        private Label lblTT_TienPhong;
        private Label lblTT_CapDV;
        private Label lblTT_TienDV;
        private Label lblTT_CapTamTinh;
        private Label lblTT_TamTinh;
        private Label lblTT_CapGiam;
        private Label lblTT_TienGiam;
        private Label lblTT_CapCoc;
        private Label lblTT_TienCoc;
        private Label lblTT_TongThanhToan;
        private Label lblTT_GhiChu;
        private Label lblTT_CapPhuThu;
        private Label lblTT_TienPhuThu;
        private Font tt_FontThuong;
        private Font tt_FontDam;
        private Font tt_FontNghieng;
        private bool tt_DangNap = false;
        private int tt_MaPhieuLuuTru = 0;
        private string tt_MaPhong = "";
        private string tt_SoPhong = "";
        private string tt_TenLoaiPhong = "";
        private string tt_TenTang = "";
        private decimal tt_DonGiaThucTe = 0;
        private DateTime tt_NgayCheckIn;
        private DateTime tt_HanTra;
        private decimal tt_TienCoc = 0;
        private decimal tt_TongTienPhong = 0;
        private decimal tt_TongTienDV = 0;
        private decimal tt_TienGiam = 0;
        private decimal tt_TongThanhToan = 0;
        private int tt_SoNgayO = 0;
        private decimal tt_PhuThuGio = 0;
        private string tt_LoaiKhach = "Khách lẻ";
        private string tt_TenDoanhNghiep = "";
        private string tt_MaSoThue = "";

        private bool tt_GopMode = false;
        private int tt_MaDatPhongGop = 0;
        private DataTable tt_DanhSachPhongGop = new DataTable();
        private Guna.UI2.WinForms.Guna2Button btnTT_Gop;

        private static readonly Color TTMauChinh = UITheme.TextMain;
        private static readonly Color TTMauNenMuc = UITheme.PrimaryLight;
        private static readonly Color TTMauNenDichVu = Color.FromArgb(249, 250, 251);

        public void LoadPaymentManagementView(string targetMaPhong = "", int maDatPhongGop = 0)
        {
            SetActiveNav(btnNavPayment);

            tt_FontThuong = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            tt_FontDam = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            tt_FontNghieng = new Font("Segoe UI", 10.5F, FontStyle.Italic);
            tt_MaPhieuLuuTru = 0;
            tt_MaPhong = "";
            tt_SoPhong = "";

            Panel pnlRoot = new Panel();
            pnlRoot.Padding = new Padding(20);

            TableLayoutPanel tlpMain = new TableLayoutPanel();
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.ColumnCount = 2;
            tlpMain.RowCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlRoot.Controls.Add(tlpMain);

            Guna.UI2.WinForms.Guna2Panel pnlLeft = TaoTheNenThanhToan();
            pnlLeft.Margin = new Padding(0, 0, 10, 0);
            tlpMain.Controls.Add(pnlLeft, 0, 0);

            Guna.UI2.WinForms.Guna2Button btnXacNhan = CreateGunaButton("✓  Xác Nhận Thanh Toán và Trả Phòng", UITheme.Primary, 300);
            btnXacNhan.Dock = DockStyle.Bottom;
            btnXacNhan.Height = 48;
            btnXacNhan.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnXacNhan.Click += BtnXacNhanThanhToan_Click;

            TableLayoutPanel tlpBottom = new TableLayoutPanel();
            tlpBottom.Dock = DockStyle.Bottom;
            tlpBottom.AutoSize = true;
            tlpBottom.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpBottom.ColumnCount = 1;
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBottom.GrowStyle = TableLayoutPanelGrowStyle.AddRows;
            tlpBottom.BackColor = UITheme.CardBg;

            Panel vachNgan = new Panel();
            vachNgan.Height = 1;
            vachNgan.BackColor = Color.FromArgb(229, 231, 235);
            vachNgan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            vachNgan.Margin = new Padding(0, 0, 0, 10);
            tlpBottom.Controls.Add(vachNgan);

            tlpBottom.Controls.Add(TaoNhanThanhToan("Chương trình khuyến mãi:", 9.5F, FontStyle.Bold, Color.FromArgb(55, 65, 81), new Padding(0, 0, 0, 4)));
            cbTT_KhuyenMai = TaoComboThanhToan();
            tlpBottom.Controls.Add(cbTT_KhuyenMai);

            tlpBottom.Controls.Add(TaoNhanThanhToan("Phương thức thanh toán:", 9.5F, FontStyle.Bold, Color.FromArgb(55, 65, 81), new Padding(0, 8, 0, 4)));
            cbTT_PhuongThuc = TaoComboThanhToan();
            cbTT_PhuongThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ tín dụng" });
            cbTT_PhuongThuc.SelectedIndex = 0;
            tlpBottom.Controls.Add(cbTT_PhuongThuc);

            tlpBottom.Controls.Add(TaoNhanThanhToan("Số tiền khách trả (VNĐ):", 9.5F, FontStyle.Bold, Color.FromArgb(55, 65, 81), new Padding(0, 8, 0, 4)));
            txtTT_SoTienTra = new Guna.UI2.WinForms.Guna2TextBox();
            txtTT_SoTienTra.Dock = DockStyle.Fill;
            txtTT_SoTienTra.Height = 40;
            txtTT_SoTienTra.BorderRadius = 0;
            txtTT_SoTienTra.BorderColor = Color.FromArgb(209, 213, 219);
            txtTT_SoTienTra.FocusedState.BorderColor = UITheme.Primary;
            txtTT_SoTienTra.Font = new Font("Segoe UI", 10.5F);
            txtTT_SoTienTra.Margin = new Padding(0, 0, 0, 8);
            txtTT_SoTienTra.Text = "0";
            UITheme.DinhDangTienKhiNhap(txtTT_SoTienTra);
            txtTT_SoTienTra.TextChanged += (s, e) => CapNhatConLai();
            tlpBottom.Controls.Add(txtTT_SoTienTra);

            lblTT_ConLai = TaoNhanThanhToan("", 9.5F, FontStyle.Bold, UITheme.TextMain, new Padding(0, 0, 0, 10));
            lblTT_ConLai.Visible = false;
            tlpBottom.Controls.Add(lblTT_ConLai);

            btnTT_Gop = CreateGunaButton("Thanh toán gộp các phòng của đơn", Color.FromArgb(22, 163, 74), 300);
            btnTT_Gop.Dock = DockStyle.Bottom;
            btnTT_Gop.Height = 42;
            btnTT_Gop.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnTT_Gop.Visible = false;
            btnTT_Gop.Click += BtnTT_Gop_Click;

            Panel khoangCachGop = new Panel();
            khoangCachGop.Dock = DockStyle.Bottom;
            khoangCachGop.Height = 8;
            khoangCachGop.BackColor = UITheme.CardBg;

            Panel pnlCuon = new Panel();
            pnlCuon.Dock = DockStyle.Fill;
            pnlCuon.AutoScroll = true;
            pnlCuon.BackColor = UITheme.CardBg;

            TableLayoutPanel tlpLeft = new TableLayoutPanel();
            tlpLeft.Dock = DockStyle.Top;
            tlpLeft.AutoSize = true;
            tlpLeft.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpLeft.ColumnCount = 1;
            tlpLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLeft.GrowStyle = TableLayoutPanelGrowStyle.AddRows;
            tlpLeft.BackColor = UITheme.CardBg;
            pnlCuon.Controls.Add(tlpLeft);

            tlpLeft.Controls.Add(TaoNhanThanhToan("THANH TOÁN & TRẢ PHÒNG", 13F, FontStyle.Bold, Color.FromArgb(15, 23, 42), new Padding(0, 0, 0, 2)));
            tlpLeft.Controls.Add(TaoNhanThanhToan("Kiểm tra chi tiết phòng, dịch vụ rồi xác nhận thanh toán", 9F, FontStyle.Regular, Color.FromArgb(107, 114, 128), new Padding(0, 0, 0, 6)));

            tlpLeft.Controls.Add(TaoNhanThanhToan("Chọn phòng cần thanh toán:", 9.5F, FontStyle.Bold, Color.FromArgb(55, 65, 81), new Padding(0, 0, 0, 4)));
            cbTT_Phong = TaoComboThanhToan();
            tlpLeft.Controls.Add(cbTT_Phong);

            tlpLeft.Controls.Add(TaoNhanThanhToan("THÔNG TIN LƯU TRÚ", 10.5F, FontStyle.Bold, TTMauChinh, new Padding(0, 10, 0, 4)));
            tlpTT_ThongTin = new BangThongTinLuuTru();
            tlpLeft.Controls.Add(tlpTT_ThongTin);

            pnlLeft.Controls.Add(pnlCuon);
            pnlLeft.Controls.Add(tlpBottom);
            pnlLeft.Controls.Add(btnTT_Gop);
            pnlLeft.Controls.Add(khoangCachGop);
            pnlLeft.Controls.Add(btnXacNhan);

            Guna.UI2.WinForms.Guna2Panel pnlRight = TaoTheNenThanhToan();
            pnlRight.Margin = new Padding(10, 0, 0, 0);
            tlpMain.Controls.Add(pnlRight, 1, 0);

            TableLayoutPanel tlpRight = new TableLayoutPanel();
            tlpRight.Dock = DockStyle.Fill;
            tlpRight.ColumnCount = 1;
            tlpRight.RowCount = 3;
            tlpRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRight.BackColor = Color.Transparent;
            pnlRight.Controls.Add(tlpRight);

            FlowLayoutPanel flpHeader = new FlowLayoutPanel();
            flpHeader.AutoSize = true;
            flpHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpHeader.FlowDirection = FlowDirection.LeftToRight;
            flpHeader.WrapContents = true;
            flpHeader.Margin = Padding.Empty;
            flpHeader.Padding = Padding.Empty;
            flpHeader.BackColor = Color.Transparent;
            tlpRight.Controls.Add(flpHeader, 0, 0);

            TableLayoutPanel tlpTitle = new TableLayoutPanel();
            tlpTitle.AutoSize = true;
            tlpTitle.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpTitle.Margin = new Padding(0, 0, 24, 0);
            tlpTitle.ColumnCount = 1;
            tlpTitle.RowCount = 1;
            tlpTitle.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpTitle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTitle.BackColor = Color.Transparent;
            tlpTitle.Controls.Add(TaoNhanThanhToan("BẢNG KÊ CHI TIẾT HÓA ĐƠN", 12F, FontStyle.Bold, Color.FromArgb(15, 23, 42), Padding.Empty), 0, 0);
            flpHeader.Controls.Add(tlpTitle);
            flpHeader.Controls.Add(TaoBangTraPhuThuNho());

            dgvTT_BangKe = new DataGridView();
            dgvTT_BangKe.Dock = DockStyle.Fill;
            dgvTT_BangKe.Margin = new Padding(0, 0, 0, 0);
            UITheme.ApplyModernGrid(dgvTT_BangKe);
            int chieuCaoDongBangKe = ChieuCaoDongBangKe(tt_FontThuong);
            dgvTT_BangKe.RowTemplate.Height = chieuCaoDongBangKe;
            dgvTT_BangKe.RowsDefaultCellStyle.Padding = new Padding(3, 4, 3, 4);
            dgvTT_BangKe.ColumnHeadersDefaultCellStyle.Padding = new Padding(3, 2, 3, 2);
            dgvTT_BangKe.AllowUserToAddRows = false;
            dgvTT_BangKe.AllowUserToDeleteRows = false;
            dgvTT_BangKe.AllowUserToResizeRows = false;
            dgvTT_BangKe.ReadOnly = true;
            dgvTT_BangKe.RowHeadersVisible = false;
            dgvTT_BangKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ThemCotBangKe("colHangMuc", "Hạng mục", 32F, 155, false);
            ThemCotBangKe("colChiTiet", "Thời gian", 22F, 130, false);
            ThemCotBangKe("colSoLuong", "Số lượng", 12F, 77, true);
            ThemCotBangKe("colDonGia", "Đơn giá", 16F, 82, true);
            ThemCotBangKe("colThanhTien", "Thành tiền", 18F, 86, true);
            tlpRight.Controls.Add(dgvTT_BangKe, 0, 1);

            TableLayoutPanel tlpSum = new TableLayoutPanel();
            tlpSum.Dock = DockStyle.Fill;
            tlpSum.AutoSize = true;
            tlpSum.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpSum.ColumnCount = 2;
            tlpSum.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSum.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpSum.BackColor = Color.Transparent;
            tlpRight.Controls.Add(tlpSum, 0, 2);

            ThemDongTongKet(tlpSum, out lblTT_CapPhong, out lblTT_TienPhong, "Tiền phòng",
                Color.FromArgb(30, 58, 138), Color.FromArgb(29, 78, 216), FontStyle.Regular, FontStyle.Bold);
            ThemDongTongKet(tlpSum, out lblTT_CapPhuThu, out lblTT_TienPhuThu, "Phụ thu quá giờ",
                Color.FromArgb(107, 33, 168), Color.FromArgb(147, 51, 234), FontStyle.Regular, FontStyle.Bold);

            ThemDongTongKet(tlpSum, out lblTT_CapDV, out lblTT_TienDV, "Tiền dịch vụ",
                Color.FromArgb(180, 83, 9), Color.FromArgb(217, 119, 6), FontStyle.Regular, FontStyle.Bold);
            ThemDongTongKet(tlpSum, out lblTT_CapTamTinh, out lblTT_TamTinh, "Tạm tính",
                Color.FromArgb(15, 23, 42), Color.FromArgb(15, 23, 42), FontStyle.Bold, FontStyle.Bold);
            ThemDongTongKet(tlpSum, out lblTT_CapGiam, out lblTT_TienGiam, "Giảm giá khuyến mãi",
                Color.FromArgb(21, 128, 61), Color.FromArgb(22, 163, 74), FontStyle.Regular, FontStyle.Bold);
            ThemDongTongKet(tlpSum, out lblTT_CapCoc, out lblTT_TienCoc, "Đã đặt cọc trước",
                Color.FromArgb(185, 28, 28), Color.FromArgb(220, 38, 38), FontStyle.Regular, FontStyle.Bold);

            Guna.UI2.WinForms.Guna2Panel pnlTotal = new Guna.UI2.WinForms.Guna2Panel();
            pnlTotal.FillColor = UITheme.PrimarySoft;
            pnlTotal.BorderColor = UITheme.PrimaryLight;
            pnlTotal.BorderThickness = 1;
            pnlTotal.BorderRadius = 0;
            pnlTotal.Padding = new Padding(14, 8, 14, 8);
            pnlTotal.Dock = DockStyle.Fill;
            pnlTotal.Margin = new Padding(0, 6, 0, 0);

            TableLayoutPanel tlpTotal = new TableLayoutPanel();
            tlpTotal.Dock = DockStyle.Fill;
            tlpTotal.ColumnCount = 2;
            tlpTotal.RowCount = 1;
            tlpTotal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTotal.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpTotal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTotal.BackColor = Color.Transparent;

            Label capTong = new Label();
            capTong.AutoSize = true;
            capTong.Text = "TỔNG THANH TOÁN";
            capTong.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            capTong.ForeColor = TTMauChinh;
            capTong.Anchor = AnchorStyles.Left;
            tlpTotal.Controls.Add(capTong, 0, 0);

            lblTT_TongThanhToan = new Label();
            lblTT_TongThanhToan.AutoSize = true;
            lblTT_TongThanhToan.Text = "0 VNĐ";
            lblTT_TongThanhToan.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTT_TongThanhToan.ForeColor = TTMauChinh;
            lblTT_TongThanhToan.Anchor = AnchorStyles.Right;
            tlpTotal.Controls.Add(lblTT_TongThanhToan, 1, 0);

            pnlTotal.Controls.Add(tlpTotal);
            pnlTotal.Height = lblTT_TongThanhToan.GetPreferredSize(Size.Empty).Height + 22;
            int rTotal = tlpSum.RowCount;
            tlpSum.RowCount = rTotal + 1;
            tlpSum.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSum.Controls.Add(pnlTotal, 0, rTotal);
            tlpSum.SetColumnSpan(pnlTotal, 2);

            lblTT_GhiChu = new Label();
            lblTT_GhiChu.AutoSize = true;
            lblTT_GhiChu.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblTT_GhiChu.ForeColor = UITheme.TextMain;
            lblTT_GhiChu.Margin = new Padding(0, 6, 0, 0);
            lblTT_GhiChu.Visible = false;
            int rNote = tlpSum.RowCount;
            tlpSum.RowCount = rNote + 1;
            tlpSum.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSum.Controls.Add(lblTT_GhiChu, 0, rNote);
            tlpSum.SetColumnSpan(lblTT_GhiChu, 2);

            ShowModule(pnlRoot);

            dgvTT_BangKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            Font fontTieuDeBangKe = dgvTT_BangKe.ColumnHeadersDefaultCellStyle.Font ?? tt_FontDam;
            int chieuCaoTieuDeBangKe = Math.Max(34, fontTieuDeBangKe.Height + 4 + 6);
            dgvTT_BangKe.ColumnHeadersHeight = chieuCaoTieuDeBangKe;
            dgvTT_BangKe.RowsDefaultCellStyle.Padding = new Padding(3, 4, 3, 4);
            dgvTT_BangKe.ColumnHeadersDefaultCellStyle.Padding = new Padding(3, 2, 3, 2);

            dgvTT_BangKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            tt_DangNap = true;
            try
            {
                LoadDanhSachPhongDangO(targetMaPhong);
                LoadKhuyenMaiCombobox();
            }
            finally
            {
                tt_DangNap = false;
            }
            cbTT_Phong.SelectedIndexChanged += CbTT_Phong_SelectedIndexChanged;
            cbTT_KhuyenMai.SelectedIndexChanged += (s, e) => { if (!tt_DangNap) TinhToanTienThanhToan(); };

            CbTT_Phong_SelectedIndexChanged(null, EventArgs.Empty);

            if (maDatPhongGop > 0) BatCheDoGop(maDatPhongGop);
        }

        private Guna.UI2.WinForms.Guna2Panel TaoTheNenThanhToan()
        {
            Guna.UI2.WinForms.Guna2Panel card = new Guna.UI2.WinForms.Guna2Panel();
            card.Dock = DockStyle.Fill;
            card.FillColor = UITheme.CardBg;
            card.BorderRadius = 0;
            card.BorderColor = UITheme.CardBorder;
            card.BorderThickness = 1;
            card.Padding = new Padding(22);
            return card;
        }

        private Label TaoNhanThanhToan(string text, float size, FontStyle style, Color color, Padding margin)
        {
            Label lbl = new Label();
            lbl.AutoSize = true;
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", size, style);
            lbl.ForeColor = color;
            lbl.Margin = margin;
            lbl.UseMnemonic = false;
            return lbl;
        }

        private Guna.UI2.WinForms.Guna2ComboBox TaoComboThanhToan()
        {
            Guna.UI2.WinForms.Guna2ComboBox cb = new Guna.UI2.WinForms.Guna2ComboBox();
            cb.Dock = DockStyle.Fill;
            cb.Height = 40;
            cb.BorderRadius = 0;
            cb.BorderColor = Color.FromArgb(209, 213, 219);
            cb.FocusedState.BorderColor = UITheme.Primary;
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.Font = new Font("Segoe UI", 10.5F);
            cb.Margin = new Padding(0, 0, 0, 4);
            return cb;
        }

        private void ThemCotBangKe(string name, string header, float fillWeight, int minWidth, bool canPhai)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name = name;
            col.HeaderText = header;
            col.FillWeight = fillWeight;
            col.MinimumWidth = minWidth;
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
            col.HeaderCell.Style.Padding = new Padding(3, 2, 3, 2);
            col.HeaderCell.Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            if (canPhai)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            dgvTT_BangKe.Columns.Add(col);
        }

        private void ThemDongTongKet(TableLayoutPanel tlp, out Label cap, out Label val, string capText,
            Color capColor, Color valColor, FontStyle capStyle = FontStyle.Regular, FontStyle valStyle = FontStyle.Regular)
        {
            cap = new Label();
            cap.AutoSize = true;
            cap.Text = capText;
            cap.Font = new Font("Segoe UI", 10.5F, capStyle);
            cap.ForeColor = capColor;
            cap.Anchor = AnchorStyles.Left;
            cap.Margin = new Padding(0, 2, 12, 2);
            cap.UseMnemonic = false;

            val = new Label();
            val.AutoSize = true;
            val.Text = "0 VNĐ";
            val.Font = new Font("Segoe UI", 10.5F, valStyle);
            val.ForeColor = valColor;
            val.Anchor = AnchorStyles.Right;
            val.Margin = new Padding(0, 2, 0, 2);

            int r = tlp.RowCount;
            tlp.RowCount = r + 1;
            tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlp.Controls.Add(cap, 0, r);
            tlp.Controls.Add(val, 1, r);
        }

        private void ThemDongBangKe(string c0, string c1, string c2, string c3, string c4, Color nen, Color chu, Font font,
            string tooltipC0 = "", string tooltipC1 = "")
        {
            int idx = dgvTT_BangKe.Rows.Add(c0, c1, c2, c3, c4);
            DataGridViewRow r = dgvTT_BangKe.Rows[idx];
            r.DefaultCellStyle.BackColor = nen;
            r.DefaultCellStyle.ForeColor = chu;
            r.DefaultCellStyle.SelectionBackColor = nen;
            r.DefaultCellStyle.Padding = new Padding(3, 4, 3, 4);
            r.DefaultCellStyle.SelectionForeColor = chu;
            r.DefaultCellStyle.Font = font;
            r.Height = ChieuCaoDongBangKe(font);
            if (!string.IsNullOrEmpty(tooltipC0)) r.Cells[0].ToolTipText = tooltipC0;
            if (!string.IsNullOrEmpty(tooltipC1)) r.Cells[1].ToolTipText = tooltipC1;
        }

        private static int ChieuCaoDongBangKe(Font font)
            => Math.Max(30, font.Height + 8 + 4);

        private static string TenTangGon(string tenTang)
            => tenTang.StartsWith("Tầng ", StringComparison.OrdinalIgnoreCase) ? tenTang.Substring(5) : tenTang;

        private void NapThongTinLuuTru(List<string[]> dong, string thongBaoTrong)
        {
            tlpTT_ThongTin.SuspendLayout();
            Control[] cu = new Control[tlpTT_ThongTin.Controls.Count];
            tlpTT_ThongTin.Controls.CopyTo(cu, 0);
            tlpTT_ThongTin.Controls.Clear();
            foreach (Control c in cu) c.Dispose();
            tlpTT_ThongTin.RowStyles.Clear();
            tlpTT_ThongTin.RowCount = 0;

            if (dong == null || dong.Count == 0)
            {
                Label lblTrong = new Label
                {
                    Text = string.IsNullOrEmpty(thongBaoTrong) ? "Vui lòng chọn phòng để xem thông tin lưu trú." : thongBaoTrong,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(148, 163, 184),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill,
                    Padding = new Padding(12, 16, 12, 16),
                    AutoSize = false,
                    Height = 60
                };
                tlpTT_ThongTin.RowCount = 1;
                tlpTT_ThongTin.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
                tlpTT_ThongTin.Controls.Add(lblTrong, 0, 0);
                tlpTT_ThongTin.SetColumnSpan(lblTrong, 2);
            }
            else
            {
                tlpTT_ThongTin.RowCount = dong.Count;

                for (int i = 0; i < dong.Count; i++)
                {
                    string tieuDe = dong[i][0];
                    string giaTri = dong[i][1];

                    Color mauGiaTri = Color.FromArgb(15, 23, 42);
                    Font fGiaTri = new Font("Segoe UI", 9.5F, FontStyle.Bold);

                    if (tieuDe.Equals("Phòng", StringComparison.OrdinalIgnoreCase)
                        || tieuDe.StartsWith("Phòng ", StringComparison.OrdinalIgnoreCase))
                    {
                        mauGiaTri = Color.FromArgb(29, 78, 216);
                        fGiaTri = new Font("Segoe UI", 10F, FontStyle.Bold);
                    }
                    else if (tieuDe.Equals("Đơn giá phòng", StringComparison.OrdinalIgnoreCase))
                    {
                        mauGiaTri = Color.FromArgb(13, 148, 136);
                        fGiaTri = new Font("Segoe UI", 10F, FontStyle.Bold);
                    }
                    else if (tieuDe.Contains("Nhận phòng") || tieuDe.Contains("Trả phòng"))
                    {
                        mauGiaTri = Color.FromArgb(30, 41, 59);
                    }

                    Label k = new Label
                    {
                        Text = tieuDe,
                        Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                        ForeColor = Color.FromArgb(71, 85, 105),
                        BackColor = Color.Transparent,
                        Margin = new Padding(12, 6, 8, 6),
                        AutoSize = true,
                        Anchor = AnchorStyles.Left | AnchorStyles.Top
                    };

                    Label v = new Label
                    {
                        Text = giaTri,
                        Font = fGiaTri,
                        ForeColor = mauGiaTri,
                        BackColor = Color.Transparent,
                        Margin = new Padding(10, 6, 12, 6),
                        AutoSize = true,
                        Anchor = AnchorStyles.Left | AnchorStyles.Top
                    };

                    tlpTT_ThongTin.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    tlpTT_ThongTin.Controls.Add(k, 0, i);
                    tlpTT_ThongTin.Controls.Add(v, 1, i);
                }
            }

            tlpTT_ThongTin.ResumeLayout();
            tlpTT_ThongTin.Invalidate();
        }

        private void LoadDanhSachPhongDangO(string targetMaPhong)
        {
            string query = "SELECT MaPhong, SoPhong FROM PHONG WHERE TrangThai = N'Đang ở' ORDER BY SoPhong";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            cbTT_Phong.DataSource = dt;
            cbTT_Phong.DisplayMember = "SoPhong";
            cbTT_Phong.ValueMember = "MaPhong";

            int maPhongCanChon;
            if (!string.IsNullOrEmpty(targetMaPhong) && int.TryParse(targetMaPhong, out maPhongCanChon))
            {
                cbTT_Phong.SelectedValue = maPhongCanChon;
            }
        }

        private void LoadKhuyenMaiCombobox()
        {
            try
            {
                string query = "SELECT MaKM, TenKM, PhanTramGiam FROM KHUYENMAI WHERE TrangThai = N'Hoạt động' AND GETDATE() BETWEEN NgayBatDau AND NgayKetThuc";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                DataRow dr = dt.NewRow();
                dr["MaKM"] = DBNull.Value;
                dr["TenKM"] = "-- Không áp dụng khuyến mãi --";
                dr["PhanTramGiam"] = 0;
                dt.Rows.InsertAt(dr, 0);

                cbTT_KhuyenMai.DataSource = dt;
                cbTT_KhuyenMai.DisplayMember = "TenKM";
                cbTT_KhuyenMai.ValueMember = "MaKM";
            }
            catch { }
        }

        private void ResetThanhToanView(string thongBao)
        {
            tt_MaPhieuLuuTru = 0;
            tt_TongTienPhong = 0;
            tt_TongTienDV = 0;
            tt_TienGiam = 0;
            tt_TienCoc = 0;
            tt_TongThanhToan = 0;
            tt_SoNgayO = 0;
            tt_LoaiKhach = "Khách lẻ";
            tt_TenDoanhNghiep = "";
            tt_MaSoThue = "";
            tt_GopMode = false;
            tt_MaDatPhongGop = 0;
            tt_DanhSachPhongGop = new DataTable();
            if (btnTT_Gop != null) btnTT_Gop.Visible = false;

            NapThongTinLuuTru(null, thongBao);
            dgvTT_BangKe.Rows.Clear();
            lblTT_CapPhong.Text = "Tiền phòng";
            lblTT_TienPhong.Text = "0 VNĐ";
            lblTT_CapPhuThu.Text = "Phụ thu quá giờ";
            lblTT_TienPhuThu.Text = "0 VNĐ";
            lblTT_TienPhuThu.ForeColor = Color.FromArgb(148, 163, 184);
            lblTT_CapDV.Text = "Tiền dịch vụ";
            lblTT_TienDV.Text = "0 VNĐ";
            lblTT_TamTinh.Text = "0 VNĐ";
            lblTT_CapGiam.Text = "Giảm giá khuyến mãi";
            lblTT_TienGiam.Text = "0 VNĐ";
            lblTT_TienCoc.Text = "0 VNĐ";
            lblTT_TongThanhToan.Text = "0 VNĐ";
            lblTT_GhiChu.Visible = false;
            if (lblTT_ConLai != null)
            {
                lblTT_ConLai.Text = "";
                lblTT_ConLai.Visible = false;
            }
        }

        private static decimal LayTienCocConLai(int maPhieuLuuTru,
            SqlConnection? conn = null, SqlTransaction? tran = null)
        {
            string query = @"SELECT CASE WHEN DP.MaDatPhong IS NULL
                                  THEN ISNULL(PLT.TienCoc, 0)
                                  ELSE ISNULL(DP.TienCoc, 0) - ISNULL((SELECT SUM(H.TienCocKtn)
                                                                       FROM HOADON H
                                                                       WHERE H.MaDatPhong = DP.MaDatPhong), 0)
                             END
                             FROM PHIEULUUTRU PLT WITH (UPDLOCK, HOLDLOCK)
                             LEFT JOIN CHITIETDATPHONG CT ON CT.MaCTDP = PLT.MaCTDP
                             LEFT JOIN DATPHONG DP WITH (UPDLOCK, HOLDLOCK) ON DP.MaDatPhong = CT.MaDatPhong
                             WHERE PLT.MaPhieuLuuTru = @MaPhieuLuuTru";

            object? kq;
            if (conn == null)
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query,
                    new SqlParameter[] { new SqlParameter("@MaPhieuLuuTru", maPhieuLuuTru) });
                if (dt.Rows.Count == 0) return 0;
                kq = dt.Rows[0][0];
            }
            else
            {
                using SqlCommand cmd = DatabaseHelper.CreateCommand(conn, tran, query,
                    new SqlParameter[] { new SqlParameter("@MaPhieuLuuTru", maPhieuLuuTru) });
                kq = cmd.ExecuteScalar();
            }

            if (kq == null || kq == DBNull.Value) return 0;
            decimal conLai = Convert.ToDecimal(kq);
            return conLai < 0 ? 0 : BillingCalculator.LamTronTien(conLai);
        }

        private void CbTT_Phong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tt_DangNap) return;

            tt_GopMode = false;
            tt_MaDatPhongGop = 0;
            tt_DanhSachPhongGop = new DataTable();

            if (cbTT_Phong.SelectedValue == null || cbTT_Phong.SelectedValue is DataRowView)
            {
                ResetThanhToanView("Hiện không có phòng nào đang có khách cần thanh toán.");
                return;
            }

            tt_MaPhong = cbTT_Phong.SelectedValue.ToString();
            tt_SoPhong = cbTT_Phong.Text;

            try
            {
                string query = @"SELECT PLT.MaPhieuLuuTru, PLT.NgayCheckIn, PLT.DonGiaThucTe,
                                        P.SoPhong, LP.TenLoaiPhong, T.TenTang, CT.NgayTraDuKien
                                 FROM PHIEULUUTRU PLT
                                 JOIN PHONG P ON P.MaPhong = PLT.MaPhong
                                 JOIN LOAIPHONG LP ON LP.MaLoaiPhong = P.MaLoaiPhong
                                 JOIN TANG T ON T.MaTang = P.MaTang
                                 LEFT JOIN CHITIETDATPHONG CT ON PLT.MaCTDP = CT.MaCTDP
                                 WHERE PLT.MaPhong = @MaPhong AND PLT.TrangThai = N'Đang lưu trú'";
                DataTable dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@MaPhong", tt_MaPhong) });
                if (dt.Rows.Count == 0)
                {
                    ResetThanhToanView("Phòng này chưa có phiếu lưu trú đang hoạt động.");
                    return;
                }

                tt_MaPhieuLuuTru = Convert.ToInt32(dt.Rows[0]["MaPhieuLuuTru"]);
                tt_NgayCheckIn = Convert.ToDateTime(dt.Rows[0]["NgayCheckIn"]);
                tt_DonGiaThucTe = Convert.ToDecimal(dt.Rows[0]["DonGiaThucTe"]);
                tt_TenLoaiPhong = dt.Rows[0]["TenLoaiPhong"].ToString();
                tt_TenTang = dt.Rows[0]["TenTang"].ToString();
                tt_HanTra = BillingCalculator.HanTra(tt_NgayCheckIn, dt.Rows[0]["NgayTraDuKien"]);
                string ngayTraDuKien = tt_HanTra.ToString("dd/MM/yyyy HH:mm");

                string queryKhach = @"SELECT KH.HoTen, KH.SDT, KH.CCCD, ISNULL(KLT.LaNguoiDaiDien, 0) AS LaNguoiDaiDien,
                                             ISNULL(KH.LoaiKhach, N'Khách lẻ') AS LoaiKhach,
                                             ISNULL(KH.TenDoanhNghiep, N'') AS TenDoanhNghiep,
                                             ISNULL(KH.MaSoThue, N'') AS MaSoThue,
                                             ISNULL(KH.DiaChiDoanhNghiep, N'') AS DiaChiDoanhNghiep
                                      FROM KHACHLUUTRU KLT
                                      JOIN KHACHANG KH ON KH.MaKH = KLT.MaKH
                                      WHERE KLT.MaPhieuLuuTru = @MaPhieuLuuTru
                                      ORDER BY KLT.LaNguoiDaiDien DESC, KH.HoTen";
                DataTable dtKhach = DatabaseHelper.ExecuteQuery(queryKhach, new SqlParameter[] { new SqlParameter("@MaPhieuLuuTru", tt_MaPhieuLuuTru) });

                List<string[]> dong = new List<string[]>();
                dong.Add(new string[] { "Phòng", tt_SoPhong + " – " + tt_TenLoaiPhong });
                dong.Add(new string[] { "Tầng", TenTangGon(tt_TenTang) });
                if (dtKhach.Rows.Count > 0)
                {
                    DataRow rDau = dtKhach.Rows[0];
                    tt_LoaiKhach = rDau["LoaiKhach"].ToString();
                    tt_TenDoanhNghiep = rDau["TenDoanhNghiep"].ToString();
                    tt_MaSoThue = rDau["MaSoThue"].ToString();
                    string diaChiDN = rDau["DiaChiDoanhNghiep"].ToString();
                    bool laDoanhNghiep = tt_LoaiKhach == "Khách công ty" || !string.IsNullOrWhiteSpace(tt_TenDoanhNghiep);

                    if (laDoanhNghiep)
                    {
                        dong.Add(new string[] { "Loại khách", "Khách công ty (B2B)" });
                        dong.Add(new string[] { "Doanh nghiệp", tt_TenDoanhNghiep });
                        if (!string.IsNullOrWhiteSpace(tt_MaSoThue))
                            dong.Add(new string[] { "Mã số thuế", tt_MaSoThue });
                        if (!string.IsNullOrWhiteSpace(diaChiDN))
                            dong.Add(new string[] { "Địa chỉ DN", diaChiDN });
                        dong.Add(new string[] { "Người đại diện", rDau["HoTen"].ToString() });
                        dong.Add(new string[] { "Số điện thoại", rDau["SDT"].ToString() });
                        if (!string.IsNullOrWhiteSpace(rDau["CCCD"]?.ToString()))
                            dong.Add(new string[] { "CCCD đại diện", rDau["CCCD"].ToString() });
                    }
                    else
                    {
                        dong.Add(new string[] { "Loại khách", "Khách lẻ (Cá nhân)" });
                        List<string> tenKhach = new List<string>();
                        foreach (DataRow r in dtKhach.Rows)
                        {
                            bool daiDien = Convert.ToBoolean(r["LaNguoiDaiDien"]);
                            tenKhach.Add(r["HoTen"].ToString() + (daiDien ? " (đại diện)" : ""));
                        }
                        dong.Add(new string[] { "Khách lưu trú", string.Join("\n", tenKhach.ToArray()) });
                        dong.Add(new string[] { "Số điện thoại", rDau["SDT"].ToString() });
                        dong.Add(new string[] { "CCCD", rDau["CCCD"].ToString() });
                    }
                }
                dong.Add(new string[] { "Nhận phòng", tt_NgayCheckIn.ToString("dd/MM/yyyy HH:mm") });
                dong.Add(new string[] { "Trả phòng dự kiến", ngayTraDuKien });
                dong.Add(new string[] { "Đơn giá phòng", tt_DonGiaThucTe.ToString("N0") + " VNĐ / ngày" });
                NapThongTinLuuTru(dong, "");

                TinhToanTienThanhToan();
                CapNhatNutGop();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string MoTaKhoangQuaHan(TimeSpan qua)
            => qua.TotalDays >= 1
                ? (int)qua.TotalDays + "d " + qua.Hours + "h" + qua.Minutes.ToString("00")
                : qua.Hours + "h" + qua.Minutes.ToString("00");

        private static (int MaDatPhong, int SoPhieuHoatDong) ThongTinDonCuaPhieu(int maPhieuLuuTru)
        {
            string query = @"SELECT DP.MaDatPhong,
                                    (SELECT COUNT(*)
                                     FROM PHIEULUUTRU PLT2
                                     JOIN CHITIETDATPHONG CT2 ON CT2.MaCTDP = PLT2.MaCTDP
                                     WHERE CT2.MaDatPhong = DP.MaDatPhong AND PLT2.TrangThai = N'Đang lưu trú') AS SoPhieu
                             FROM PHIEULUUTRU PLT
                             JOIN CHITIETDATPHONG CT ON CT.MaCTDP = PLT.MaCTDP
                             JOIN DATPHONG DP ON DP.MaDatPhong = CT.MaDatPhong
                             WHERE PLT.MaPhieuLuuTru = @MaPhieuLuuTru";
            DataTable dt = DatabaseHelper.ExecuteQuery(query,
                new SqlParameter[] { new SqlParameter("@MaPhieuLuuTru", maPhieuLuuTru) });
            if (dt.Rows.Count == 0) return (0, 0);
            return (Convert.ToInt32(dt.Rows[0]["MaDatPhong"]), Convert.ToInt32(dt.Rows[0]["SoPhieu"]));
        }

        private void CapNhatNutGop()
        {
            if (btnTT_Gop == null) return;
            btnTT_Gop.Visible = false;
            if (tt_GopMode || tt_MaPhieuLuuTru == 0) return;

            (int maDatPhong, int soPhieu) = ThongTinDonCuaPhieu(tt_MaPhieuLuuTru);
            if (maDatPhong > 0 && soPhieu >= 2)
            {
                btnTT_Gop.Text = $"Thanh toán gộp {soPhieu} phòng của đơn #{maDatPhong}";
                btnTT_Gop.Visible = true;
            }
        }

        private void BtnTT_Gop_Click(object sender, EventArgs e)
        {
            if (tt_MaPhieuLuuTru == 0) return;
            (int maDatPhong, int soPhieu) = ThongTinDonCuaPhieu(tt_MaPhieuLuuTru);
            if (maDatPhong <= 0 || soPhieu < 2)
            {
                MessageBox.Show("Đơn này không còn đủ 2 phòng đang lưu trú để thanh toán gộp.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            BatCheDoGop(maDatPhong);
        }

        private void BatCheDoGop(int maDatPhong)
        {
            try
            {
                string query = @"SELECT PLT.MaPhieuLuuTru, PLT.MaPhong, P.SoPhong, LP.TenLoaiPhong, T.TenTang,
                                        PLT.NgayCheckIn, PLT.DonGiaThucTe, CT.NgayTraDuKien
                                 FROM PHIEULUUTRU PLT
                                 JOIN PHONG P ON P.MaPhong = PLT.MaPhong
                                 JOIN LOAIPHONG LP ON LP.MaLoaiPhong = P.MaLoaiPhong
                                 JOIN TANG T ON T.MaTang = P.MaTang
                                 JOIN CHITIETDATPHONG CT ON CT.MaCTDP = PLT.MaCTDP
                                 WHERE CT.MaDatPhong = @MaDatPhong AND PLT.TrangThai = N'Đang lưu trú'
                                 ORDER BY P.SoPhong";
                DataTable dt = DatabaseHelper.ExecuteQuery(query,
                    new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) });
                if (dt.Rows.Count < 2)
                {
                    MessageBox.Show("Đơn này không còn đủ 2 phòng đang lưu trú để thanh toán gộp.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                tt_GopMode = true;
                tt_MaDatPhongGop = maDatPhong;
                tt_DanhSachPhongGop = dt;
                if (btnTT_Gop != null) btnTT_Gop.Visible = false;

                tt_DangNap = true;
                try
                {
                    cbTT_Phong.SelectedValue = Convert.ToInt32(dt.Rows[0]["MaPhong"]);
                }
                catch { }
                tt_DangNap = false;

                string queryKhach = @"SELECT TOP 1 KH.HoTen, KH.SDT, KH.CCCD,
                                             ISNULL(KH.LoaiKhach, N'Khách lẻ') AS LoaiKhach,
                                             ISNULL(KH.TenDoanhNghiep, N'') AS TenDoanhNghiep,
                                             ISNULL(KH.MaSoThue, N'') AS MaSoThue
                                      FROM KHACHLUUTRU KLT
                                      JOIN KHACHANG KH ON KH.MaKH = KLT.MaKH
                                      WHERE KLT.MaPhieuLuuTru = @MaPhieuLuuTru
                                      ORDER BY KLT.LaNguoiDaiDien DESC, KH.HoTen";
                List<int> thuTuPLT = new List<int>();
                if (dt.AsEnumerable().Any(r => Convert.ToInt32(r["MaPhieuLuuTru"]) == tt_MaPhieuLuuTru))
                    thuTuPLT.Add(tt_MaPhieuLuuTru);
                foreach (DataRow r in dt.Rows)
                {
                    int plt = Convert.ToInt32(r["MaPhieuLuuTru"]);
                    if (plt != tt_MaPhieuLuuTru) thuTuPLT.Add(plt);
                }
                DataTable dtKhach = new DataTable();
                foreach (int plt in thuTuPLT)
                {
                    dtKhach = DatabaseHelper.ExecuteQuery(queryKhach,
                        new SqlParameter[] { new SqlParameter("@MaPhieuLuuTru", plt) });
                    if (dtKhach.Rows.Count > 0) break;
                }

                tt_LoaiKhach = "Khách lẻ";
                tt_TenDoanhNghiep = "";
                tt_MaSoThue = "";

                List<string[]> dong = new List<string[]>();
                dong.Add(new string[] { "Đơn đặt phòng", "Đơn #" + maDatPhong + " – thanh toán gộp " + dt.Rows.Count + " phòng" });

                if (dtKhach.Rows.Count > 0)
                {
                    DataRow rK = dtKhach.Rows[0];
                    tt_LoaiKhach = rK["LoaiKhach"].ToString();
                    tt_TenDoanhNghiep = rK["TenDoanhNghiep"].ToString();
                    tt_MaSoThue = rK["MaSoThue"].ToString();
                    bool laDoanhNghiep = tt_LoaiKhach == "Khách công ty" || !string.IsNullOrWhiteSpace(tt_TenDoanhNghiep);

                    if (laDoanhNghiep)
                    {
                        dong.Add(new string[] { "Loại khách", "Khách công ty (B2B)" });
                        dong.Add(new string[] { "Doanh nghiệp", tt_TenDoanhNghiep });
                        if (!string.IsNullOrWhiteSpace(tt_MaSoThue))
                            dong.Add(new string[] { "Mã số thuế", tt_MaSoThue });
                        dong.Add(new string[] { "Người đại diện", rK["HoTen"].ToString() });
                        dong.Add(new string[] { "Số điện thoại", rK["SDT"].ToString() });
                    }
                    else
                    {
                        dong.Add(new string[] { "Khách hàng", rK["HoTen"].ToString() });
                        dong.Add(new string[] { "Số điện thoại", rK["SDT"].ToString() });
                        if (!string.IsNullOrWhiteSpace(rK["CCCD"]?.ToString()))
                            dong.Add(new string[] { "CCCD", rK["CCCD"].ToString() });
                    }
                }

                foreach (DataRow r in dt.Rows)
                {
                    DateTime checkIn = Convert.ToDateTime(r["NgayCheckIn"]);
                    string soPhong = r["SoPhong"].ToString();
                    dong.Add(new string[] { "Phòng " + soPhong,
                        r["TenLoaiPhong"] + " – Tầng " + TenTangGon(r["TenTang"].ToString()) });
                    dong.Add(new string[] { "  Nhận phòng", checkIn.ToString("dd/MM/yyyy HH:mm") });
                    dong.Add(new string[] { "  Trả phòng dự kiến",
                        BillingCalculator.HanTra(checkIn, r["NgayTraDuKien"]).ToString("dd/MM/yyyy HH:mm") });
                }
                NapThongTinLuuTru(dong, "");

                TinhToanTienThanhToan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gộp phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TinhToanTienThanhToan()
        {
            if (tt_GopMode && tt_DanhSachPhongGop.Rows.Count > 0)
            {
                TinhToanTienGop();
                return;
            }

            if (tt_MaPhieuLuuTru == 0) return;

            tt_TienCoc = LayTienCocConLai(tt_MaPhieuLuuTru);

            DateTime bayGio = DateTime.Now;
            BillingCalculator.KetQuaTinhPhong kqPhong = BillingCalculator.TinhTienPhong(tt_NgayCheckIn, bayGio, tt_HanTra, tt_DonGiaThucTe);
            int soNgayO = kqPhong.SoDem;
            tt_SoNgayO = soNgayO;
            decimal tienPhongThuan = soNgayO * tt_DonGiaThucTe;
            tt_PhuThuGio = BillingCalculator.LamTronTien(kqPhong.PhuThuQuaGio);
            tt_TongTienPhong = BillingCalculator.LamTronTien(tienPhongThuan) + tt_PhuThuGio;
            string mucPhuThu = BillingCalculator.MucPhanTramPhuThu(bayGio, tt_HanTra);
            TimeSpan gioQuaHan = BillingCalculator.GioQuaHan(bayGio, tt_HanTra);

            string queryDV = @"SELECT D.MaDV, D.TenDV, D.DonViTinh, S.ThoiGian, S.SoLuong, S.DonGia
                               FROM SUDUNGDICHVU S
                               JOIN DICHVU D ON D.MaDV = S.MaDV
                               WHERE S.MaPhieuLuuTru = @MaPhieuLuuTru
                               ORDER BY D.TenDV, S.ThoiGian";
            DataTable dtDV = DatabaseHelper.ExecuteQuery(queryDV, new SqlParameter[] { new SqlParameter("@MaPhieuLuuTru", tt_MaPhieuLuuTru) });

            dgvTT_BangKe.Rows.Clear();

            string tenTangGon = TenTangGon(tt_TenTang);

            ThemDongBangKe("TIỀN PHÒNG", "", "", "", "", TTMauNenMuc, TTMauChinh, tt_FontDam);
            ThemDongBangKe(
                "Phòng " + tt_SoPhong + " – " + tt_TenLoaiPhong,
                tt_NgayCheckIn.ToString("dd/MM/yyyy HH:mm"),
                soNgayO + " đêm",
                tt_DonGiaThucTe.ToString("N0"),
                tienPhongThuan.ToString("N0"),
                UITheme.CardBg, Color.FromArgb(15, 23, 42), tt_FontThuong,
                "Tầng " + tenTangGon + " · " + tt_DonGiaThucTe.ToString("N0") + " VNĐ/đêm",
                "Nhận phòng " + tt_NgayCheckIn.ToString("dd/MM/yyyy HH:mm") + " → Trả phòng " + bayGio.ToString("dd/MM/yyyy HH:mm"));

            string moTaGioTra = gioQuaHan > TimeSpan.Zero
                ? "quá " + MoTaKhoangQuaHan(gioQuaHan)
                : bayGio.ToString("HH:mm") + " · đúng hạn";
            ThemDongBangKe(
                "Phụ thu quá giờ",
                moTaGioTra,
                mucPhuThu,
                tt_DonGiaThucTe.ToString("N0"),
                tt_PhuThuGio.ToString("N0"),
                UITheme.CardBg,
                tt_PhuThuGio > 0 ? Color.FromArgb(147, 51, 234) : Color.FromArgb(107, 114, 128),
                tt_PhuThuGio > 0 ? tt_FontDam : tt_FontNghieng,
                BillingCalculator.MoTaPhuThu(kqPhong, tt_DonGiaThucTe),
                "Hạn trả " + tt_HanTra.ToString("dd/MM HH:mm") + " – thực trả " + bayGio.ToString("dd/MM HH:mm"));

            decimal tongDV = 0;
            int soLoai = 0;
            int i = 0;
            List<object[]> dongDichVu = new List<object[]>();
            while (i < dtDV.Rows.Count)
            {
                int maDV = Convert.ToInt32(dtDV.Rows[i]["MaDV"]);
                string tenDV = dtDV.Rows[i]["TenDV"].ToString();
                string dvt = dtDV.Rows[i]["DonViTinh"].ToString();

                int j = i;
                int tongSL = 0;
                decimal tongTienDV = 0;
                while (j < dtDV.Rows.Count && Convert.ToInt32(dtDV.Rows[j]["MaDV"]) == maDV)
                {
                    int sl = Convert.ToInt32(dtDV.Rows[j]["SoLuong"]);
                    decimal gia = Convert.ToDecimal(dtDV.Rows[j]["DonGia"]);
                    tongSL += sl;
                    tongTienDV += sl * gia;
                    j++;
                }
                soLoai++;
                tongDV += tongTienDV;

                dongDichVu.Add(new object[] { tenDV, dvt, i, j, tongSL, tongTienDV });
                i = j;
            }
            tt_TongTienDV = BillingCalculator.LamTronTien(tongDV);
            int tongLuot = dtDV.Rows.Count;

            string tieuDeDV = tongLuot == 0
                ? "DỊCH VỤ"
                : "DỊCH VỤ (" + soLoai + " loại)";
            string soLuotDV = tongLuot == 0 ? "" : tongLuot + " lượt";
            ThemDongBangKe(tieuDeDV, soLuotDV, "", "", "", TTMauNenMuc, TTMauChinh, tt_FontDam);

            if (tongLuot == 0)
            {
                ThemDongBangKe("Chưa sử dụng dịch vụ", "", "", "", "0", UITheme.CardBg, Color.FromArgb(107, 114, 128), tt_FontNghieng);
            }
            else
            {
                foreach (object[] nhom in dongDichVu)
                {
                    string tenDV = (string)nhom[0];
                    string dvt = (string)nhom[1];
                    int tu = (int)nhom[2];
                    int den = (int)nhom[3];
                    int tongSL = (int)nhom[4];
                    decimal tongTien = (decimal)nhom[5];

                    ThemDongBangKe(
                        tenDV + "  (" + dvt + ")",
                        (den - tu) + " lượt sử dụng",
                        tongSL + " " + dvt,
                        "",
                        tongTien.ToString("N0"),
                        TTMauNenDichVu, Color.FromArgb(15, 23, 42), tt_FontDam);

                    for (int k = tu; k < den; k++)
                    {
                        int sl = Convert.ToInt32(dtDV.Rows[k]["SoLuong"]);
                        decimal gia = Convert.ToDecimal(dtDV.Rows[k]["DonGia"]);
                        ThemDongBangKe(
                            "      • Lần " + (k - tu + 1),
                            Convert.ToDateTime(dtDV.Rows[k]["ThoiGian"]).ToString("dd/MM/yyyy HH:mm"),
                            sl + " " + dvt,
                            gia.ToString("N0"),
                            (sl * gia).ToString("N0"),
                            UITheme.CardBg, Color.FromArgb(75, 85, 99), tt_FontThuong);
                    }
                }
            }
            dgvTT_BangKe.ClearSelection();

            decimal phanTramGiam = 0;
            string tenKM = "";
            DataRowView rowKM = cbTT_KhuyenMai.SelectedItem as DataRowView;
            if (rowKM != null && rowKM["PhanTramGiam"] != DBNull.Value)
            {
                phanTramGiam = Convert.ToDecimal(rowKM["PhanTramGiam"]);
                if (rowKM["MaKM"] != DBNull.Value) tenKM = rowKM["TenKM"].ToString();
            }
            tt_TienGiam = BillingCalculator.TinhTienGiam(tt_TongTienPhong, tt_TongTienDV, phanTramGiam);

            decimal tamTinh = tt_TongTienPhong + tt_TongTienDV;
            decimal conLai;
            (conLai, tt_TongThanhToan) = BillingCalculator.TinhTongThanhToan(
                tt_TongTienPhong, tt_TongTienDV, tt_TienGiam, tt_TienCoc);

            lblTT_CapPhong.Text = "Tiền phòng (" + soNgayO + " đêm × " + tt_DonGiaThucTe.ToString("N0") + ")";
            lblTT_TienPhong.Text = BillingCalculator.LamTronTien(tienPhongThuan).ToString("N0") + " VNĐ";
            lblTT_TienPhong.ForeColor = Color.FromArgb(29, 78, 216);

            lblTT_CapPhuThu.Text = tt_PhuThuGio > 0
                ? "Phụ thu quá giờ · quá " + MoTaKhoangQuaHan(gioQuaHan) + " · " + mucPhuThu + " × " + tt_DonGiaThucTe.ToString("N0")
                : "Phụ thu quá giờ (thực trả " + bayGio.ToString("HH:mm") + " · đúng hạn)";
            lblTT_TienPhuThu.Text = tt_PhuThuGio.ToString("N0") + " VNĐ";
            lblTT_TienPhuThu.ForeColor = tt_PhuThuGio > 0 ? Color.FromArgb(147, 51, 234) : Color.FromArgb(148, 163, 184);

            lblTT_CapDV.Text = "Tiền dịch vụ (" + tongLuot + " lượt)";
            lblTT_TienDV.Text = tt_TongTienDV.ToString("N0") + " VNĐ";
            lblTT_TienDV.ForeColor = tt_TongTienDV > 0 ? Color.FromArgb(217, 119, 6) : Color.FromArgb(148, 163, 184);

            lblTT_TamTinh.Text = tamTinh.ToString("N0") + " VNĐ";
            lblTT_TamTinh.ForeColor = Color.FromArgb(15, 23, 42);

            lblTT_CapGiam.Text = phanTramGiam > 0
                ? "Giảm giá " + phanTramGiam.ToString("0.##") + "%" + (tenKM != "" ? " (" + tenKM + ")" : "")
                : "Giảm giá khuyến mãi";
            lblTT_TienGiam.Text = (tt_TienGiam > 0 ? "-" : "") + tt_TienGiam.ToString("N0") + " VNĐ";
            lblTT_TienGiam.ForeColor = tt_TienGiam > 0 ? Color.FromArgb(22, 163, 74) : Color.FromArgb(148, 163, 184);

            lblTT_TienCoc.Text = (tt_TienCoc > 0 ? "-" : "") + tt_TienCoc.ToString("N0") + " VNĐ";
            lblTT_TienCoc.ForeColor = tt_TienCoc > 0 ? Color.FromArgb(220, 38, 38) : Color.FromArgb(148, 163, 184);

            lblTT_TongThanhToan.Text = tt_TongThanhToan.ToString("N0") + " VNĐ";

            if (txtTT_SoTienTra != null)
                txtTT_SoTienTra.Text = ((long)Math.Round(tt_TongThanhToan, 0)).ToString();

            if (conLai < 0)
            {
                lblTT_GhiChu.Text = "Tiền cọc vượt tổng chi phí " + (-conLai).ToString("N0") + " VNĐ – cần hoàn lại cho khách.";
                lblTT_GhiChu.Visible = true;
            }
            else
            {
                lblTT_GhiChu.Visible = false;
            }
        }

        private void TinhToanTienGop()
        {
            tt_TienCoc = LayTienCocConLai(Convert.ToInt32(tt_DanhSachPhongGop.Rows[0]["MaPhieuLuuTru"]));

            DateTime bayGio = DateTime.Now;
            decimal tongTienPhong = 0, tongPhuThu = 0, tongTienDV = 0;
            int tongDem = 0, tongLuotDV = 0;

            dgvTT_BangKe.Rows.Clear();
            ThemDongBangKe("THANH TOÁN GỘP", "Đơn #" + tt_MaDatPhongGop + " · " + tt_DanhSachPhongGop.Rows.Count + " phòng", "", "", "",
                TTMauNenMuc, TTMauChinh, tt_FontDam);

            foreach (DataRow r in tt_DanhSachPhongGop.Rows)
            {
                int maPLT = Convert.ToInt32(r["MaPhieuLuuTru"]);
                string soPhong = r["SoPhong"].ToString();
                string loaiPhong = r["TenLoaiPhong"].ToString();
                DateTime checkIn = Convert.ToDateTime(r["NgayCheckIn"]);
                decimal donGia = Convert.ToDecimal(r["DonGiaThucTe"]);
                DateTime hanTra = BillingCalculator.HanTra(checkIn, r["NgayTraDuKien"]);

                BillingCalculator.KetQuaTinhPhong kq = BillingCalculator.TinhTienPhong(checkIn, bayGio, hanTra, donGia);
                decimal tienPhongThuan = kq.SoDem * donGia;
                tongTienPhong += tienPhongThuan;
                tongPhuThu += kq.PhuThuQuaGio;
                tongDem += kq.SoDem;

                ThemDongBangKe(
                    "Phòng " + soPhong + " – " + loaiPhong,
                    checkIn.ToString("dd/MM/yyyy HH:mm"),
                    kq.SoDem + " đêm",
                    donGia.ToString("N0"),
                    tienPhongThuan.ToString("N0"),
                    UITheme.CardBg, Color.FromArgb(15, 23, 42), tt_FontThuong,
                    "Tầng " + TenTangGon(r["TenTang"].ToString()) + " · " + donGia.ToString("N0") + " VNĐ/đêm",
                    "Hạn trả " + hanTra.ToString("dd/MM HH:mm") + " – thực trả " + bayGio.ToString("dd/MM HH:mm"));

                if (kq.PhuThuQuaGio > 0)
                {
                    string muc = BillingCalculator.MucPhanTramPhuThu(bayGio, hanTra);
                    TimeSpan qua = BillingCalculator.GioQuaHan(bayGio, hanTra);
                    ThemDongBangKe(
                        "      Phụ thu quá giờ",
                        "quá " + MoTaKhoangQuaHan(qua),
                        muc,
                        donGia.ToString("N0"),
                        BillingCalculator.LamTronTien(kq.PhuThuQuaGio).ToString("N0"),
                        UITheme.CardBg, Color.FromArgb(147, 51, 234), tt_FontDam,
                        BillingCalculator.MoTaPhuThu(kq, donGia),
                        "Hạn trả " + hanTra.ToString("dd/MM HH:mm"));
                }

                DataTable dtDV = DatabaseHelper.ExecuteQuery(
                    @"SELECT D.TenDV, D.DonViTinh, S.ThoiGian, S.SoLuong, S.DonGia
                      FROM SUDUNGDICHVU S
                      JOIN DICHVU D ON D.MaDV = S.MaDV
                      WHERE S.MaPhieuLuuTru = @MaPhieuLuuTru
                      ORDER BY D.TenDV, S.ThoiGian",
                    new SqlParameter[] { new SqlParameter("@MaPhieuLuuTru", maPLT) });

                foreach (DataRow d in dtDV.Rows)
                {
                    int sl = Convert.ToInt32(d["SoLuong"]);
                    decimal gia = Convert.ToDecimal(d["DonGia"]);
                    tongTienDV += sl * gia;
                    tongLuotDV++;
                    ThemDongBangKe(
                        "      • " + d["TenDV"],
                        Convert.ToDateTime(d["ThoiGian"]).ToString("dd/MM/yyyy HH:mm"),
                        sl + " " + d["DonViTinh"],
                        gia.ToString("N0"),
                        (sl * gia).ToString("N0"),
                        TTMauNenDichVu, Color.FromArgb(75, 85, 99), tt_FontThuong);
                }
            }

            tt_PhuThuGio = BillingCalculator.LamTronTien(tongPhuThu);
            tt_TongTienPhong = BillingCalculator.LamTronTien(tongTienPhong) + tt_PhuThuGio;
            tt_TongTienDV = BillingCalculator.LamTronTien(tongTienDV);

            decimal phanTramGiam = 0;
            string tenKM = "";
            DataRowView rowKM = cbTT_KhuyenMai.SelectedItem as DataRowView;
            if (rowKM != null && rowKM["PhanTramGiam"] != DBNull.Value)
            {
                phanTramGiam = Convert.ToDecimal(rowKM["PhanTramGiam"]);
                if (rowKM["MaKM"] != DBNull.Value) tenKM = rowKM["TenKM"].ToString();
            }
            tt_TienGiam = BillingCalculator.TinhTienGiam(tt_TongTienPhong, tt_TongTienDV, phanTramGiam);

            decimal tamTinh = tt_TongTienPhong + tt_TongTienDV;
            decimal conLai;
            (conLai, tt_TongThanhToan) = BillingCalculator.TinhTongThanhToan(
                tt_TongTienPhong, tt_TongTienDV, tt_TienGiam, tt_TienCoc);

            lblTT_CapPhong.Text = "Tiền phòng gộp (" + tt_DanhSachPhongGop.Rows.Count + " phòng · " + tongDem + " đêm)";
            lblTT_TienPhong.Text = BillingCalculator.LamTronTien(tongTienPhong).ToString("N0") + " VNĐ";
            lblTT_TienPhong.ForeColor = Color.FromArgb(29, 78, 216);

            lblTT_CapPhuThu.Text = tt_PhuThuGio > 0
                ? "Phụ thu quá giờ (" + tt_DanhSachPhongGop.Rows.Count + " phòng)"
                : "Phụ thu quá giờ (không phát sinh)";
            lblTT_TienPhuThu.Text = tt_PhuThuGio.ToString("N0") + " VNĐ";
            lblTT_TienPhuThu.ForeColor = tt_PhuThuGio > 0 ? Color.FromArgb(147, 51, 234) : Color.FromArgb(148, 163, 184);

            lblTT_CapDV.Text = "Tiền dịch vụ (" + tongLuotDV + " lượt)";
            lblTT_TienDV.Text = tt_TongTienDV.ToString("N0") + " VNĐ";
            lblTT_TienDV.ForeColor = tt_TongTienDV > 0 ? Color.FromArgb(217, 119, 6) : Color.FromArgb(148, 163, 184);

            lblTT_TamTinh.Text = tamTinh.ToString("N0") + " VNĐ";
            lblTT_TamTinh.ForeColor = Color.FromArgb(15, 23, 42);

            lblTT_CapGiam.Text = phanTramGiam > 0
                ? "Giảm giá " + phanTramGiam.ToString("0.##") + "%" + (tenKM != "" ? " (" + tenKM + ")" : "")
                : "Giảm giá khuyến mãi";
            lblTT_TienGiam.Text = (tt_TienGiam > 0 ? "-" : "") + tt_TienGiam.ToString("N0") + " VNĐ";
            lblTT_TienGiam.ForeColor = tt_TienGiam > 0 ? Color.FromArgb(22, 163, 74) : Color.FromArgb(148, 163, 184);

            lblTT_TienCoc.Text = (tt_TienCoc > 0 ? "-" : "") + tt_TienCoc.ToString("N0") + " VNĐ";
            lblTT_TienCoc.ForeColor = tt_TienCoc > 0 ? Color.FromArgb(220, 38, 38) : Color.FromArgb(148, 163, 184);

            lblTT_TongThanhToan.Text = tt_TongThanhToan.ToString("N0") + " VNĐ";

            if (txtTT_SoTienTra != null)
                txtTT_SoTienTra.Text = ((long)Math.Round(tt_TongThanhToan, 0)).ToString();

            if (conLai < 0)
            {
                lblTT_GhiChu.Text = "Tiền cọc vượt tổng chi phí " + (-conLai).ToString("N0") + " VNĐ – cần hoàn lại cho khách.";
                lblTT_GhiChu.Visible = true;
            }
            else
            {
                lblTT_GhiChu.Visible = false;
            }

            dgvTT_BangKe.ClearSelection();
        }

        private Control TaoBangTraPhuThuNho()
        {
            TableLayoutPanel tlp = new TableLayoutPanel();
            tlp.AutoSize = true;
            tlp.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlp.Margin = new Padding(12, 0, 0, 0);
            tlp.ColumnCount = 1;
            tlp.RowCount = 1;
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlp.BackColor = Color.Transparent;

            LinkLabel lnkTraCuu = new LinkLabel();
            lnkTraCuu.AutoSize = true;
            lnkTraCuu.Text = "TRA CỨU PHỤ THU QUÁ GIỜ →";
            lnkTraCuu.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lnkTraCuu.LinkColor = Color.FromArgb(107, 33, 168);
            lnkTraCuu.ActiveLinkColor = Color.FromArgb(147, 51, 234);
            lnkTraCuu.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkTraCuu.Padding = new Padding(0, 0, 0, 4);
            lnkTraCuu.LinkClicked += (s, e) => MoBangTraPhuThu();
            tlp.Controls.Add(lnkTraCuu, 0, 0);

            return tlp;
        }

        private TableLayoutPanel TaoBangNhan(string[] tieuDe, string[][] dong, float fontSize, bool[] canGiua)
        {
            TableLayoutPanel tlp = new TableLayoutPanel();
            tlp.AutoSize = true;
            tlp.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlp.ColumnCount = tieuDe.Length;
            tlp.RowCount = dong.Length + 1;
            tlp.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tlp.BackColor = Color.FromArgb(203, 213, 225);
            for (int c = 0; c < tieuDe.Length; c++) tlp.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            for (int r = 0; r <= dong.Length; r++) tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Padding pad = new Padding(8, 3, 8, 3);
            for (int c = 0; c < tieuDe.Length; c++)
            {
                Label lbl = new Label();
                lbl.AutoSize = true;
                lbl.Text = tieuDe[c];
                lbl.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
                lbl.ForeColor = Color.FromArgb(107, 33, 168);
                lbl.BackColor = Color.FromArgb(243, 232, 255);
                lbl.Margin = Padding.Empty;
                lbl.Padding = pad;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                ChoLabelPhuKinO(lbl);
                tlp.Controls.Add(lbl, c, 0);
            }
            for (int r = 0; r < dong.Length; r++)
            {
                for (int c = 0; c < tieuDe.Length; c++)
                {
                    Label lbl = new Label();
                    lbl.AutoSize = true;
                    lbl.Text = dong[r][c];
                    lbl.Font = new Font("Segoe UI", fontSize, FontStyle.Regular);
                    lbl.ForeColor = Color.FromArgb(15, 23, 42);
                    lbl.BackColor = Color.White;
                    lbl.Margin = Padding.Empty;
                    lbl.Padding = pad;
                    lbl.TextAlign = canGiua[c] ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
                    ChoLabelPhuKinO(lbl);
                    tlp.Controls.Add(lbl, c, r + 1);
                }
            }
            return tlp;
        }

        private static void ChoLabelPhuKinO(Label lbl)
        {
            Size pref = lbl.PreferredSize;
            lbl.AutoSize = false;
            lbl.MinimumSize = pref;
            lbl.Dock = DockStyle.Fill;
        }

        private void MoBangTraPhuThu()
        {
            Form frm = new Form();
            frm.Text = "Bảng tra phụ thu quá giờ";
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.FormBorderStyle = FormBorderStyle.FixedDialog;
            frm.MaximizeBox = false;
            frm.MinimizeBox = false;
            frm.BackColor = UITheme.CardBg;

            TableLayoutPanel tlp = new TableLayoutPanel();
            tlp.Dock = DockStyle.Fill;
            tlp.Padding = new Padding(20);
            tlp.ColumnCount = 1;
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlp.RowCount = 0;
            tlp.GrowStyle = TableLayoutPanelGrowStyle.AddRows;
            tlp.BackColor = UITheme.CardBg;
            frm.Controls.Add(tlp);

            tlp.Controls.Add(TaoNhanThanhToan("BẢNG TRA PHỤ THU QUÁ GIỜ", 14F, FontStyle.Bold,
                Color.FromArgb(15, 23, 42), new Padding(0, 0, 0, 2)));
            tlp.Controls.Add(TaoNhanThanhToan(
                "Mốc so sánh là HẠN TRẢ của phiếu lưu trú (giờ trả thực tế so với hạn trả) – áp dụng chung cho mọi loại phòng",
                9.5F, FontStyle.Regular, Color.FromArgb(107, 114, 128), new Padding(0, 0, 0, 12)));

            tlp.Controls.Add(TaoBangNhan(
                new string[] { "Mốc so với hạn trả", "Mức phụ thu", "Cách tính" },
                new string[][]
                {
                    new string[] { "Trước hoặc đúng hạn trả", "0%", "Không phụ thu" },
                    new string[] { $"Quá hạn dưới {BillingCalculator.GioNguongPhuThu} giờ", "50%", "50% × giá 1 đêm" },
                    new string[] { $"Quá hạn từ {BillingCalculator.GioNguongPhuThu} giờ trở đi", "100%", "100% × giá 1 đêm (thêm 1 đêm)" },
                },
                10F, new bool[] { false, true, false }));

            decimal gia = tt_DonGiaThucTe > 0 ? tt_DonGiaThucTe : 1000000;
            Label lblVD = TaoNhanThanhToan(
                $"Ví dụ với đơn giá {gia:N0} VNĐ/đêm:\n" +
                $"• Trả trước/đúng hạn → phụ thu 0 VNĐ\n" +
                $"• Quá hạn 3h30 → 50% × {gia:N0} = {BillingCalculator.LamTronTien(gia * 0.5m):N0} VNĐ\n" +
                $"• Quá hạn từ {BillingCalculator.GioNguongPhuThu} giờ → 100% × {gia:N0} = {BillingCalculator.LamTronTien(gia):N0} VNĐ (thêm 1 đêm)",
                10F, FontStyle.Regular, Color.FromArgb(55, 65, 81), new Padding(0, 0, 0, 12));
            lblVD.MaximumSize = new Size(640, 0);
            tlp.Controls.Add(lblVD);

            string dongApDung;
            if (tt_MaPhieuLuuTru == 0)
            {
                dongApDung = "Chưa chọn phòng thanh toán – chưa áp dụng cho phiếu nào.";
            }
            else
            {
                DateTime bayGio = DateTime.Now;
                string muc = BillingCalculator.MucPhanTramPhuThu(bayGio, tt_HanTra);
                TimeSpan qua = BillingCalculator.GioQuaHan(bayGio, tt_HanTra);
                dongApDung = "Phiếu đang chọn: hạn trả " + tt_HanTra.ToString("dd/MM HH:mm") + " · thực trả " + bayGio.ToString("dd/MM HH:mm")
                    + (qua > TimeSpan.Zero
                        ? " · quá " + MoTaKhoangQuaHan(qua) + " · " + muc + " × " + tt_DonGiaThucTe.ToString("N0") + " = " + tt_PhuThuGio.ToString("N0") + " VNĐ"
                        : " · đúng hạn · mức 0%")
                    + (tt_PhuThuGio > 0
                        ? ""
                        : " · không phát sinh phụ thu");
            }
            Label lblApDung = TaoNhanThanhToan("ÁP DỤNG PHIẾU ĐANG CHỌN: " + dongApDung,
                10F, FontStyle.Bold, Color.FromArgb(107, 33, 168), new Padding(0, 0, 0, 14));
            lblApDung.MaximumSize = new Size(640, 0);
            tlp.Controls.Add(lblApDung);

            Guna.UI2.WinForms.Guna2Button btnDong = CreateGunaButton("Đóng", UITheme.Primary, 140);
            btnDong.Anchor = AnchorStyles.Right;
            btnDong.Click += (s, e) => frm.Close();
            tlp.Controls.Add(btnDong);

            Size kichThuoc = tlp.GetPreferredSize(new Size(700, 0));
            frm.ClientSize = new Size(kichThuoc.Width + 2, kichThuoc.Height + 2);

            frm.CancelButton = btnDong;
            frm.ShowDialog(this);
        }

        private void CapNhatConLai()
        {
            if (lblTT_ConLai == null) return;
            lblTT_ConLai.Visible = true;
            decimal daTra = 0;
            if (txtTT_SoTienTra != null)
                decimal.TryParse(txtTT_SoTienTra.Text.Replace(".", "").Replace(",", "").Trim(), out daTra);

            decimal conLai = tt_TongThanhToan - daTra;
            if (conLai <= 0)
            {
                lblTT_ConLai.Text = "✓ Đã thu đủ";
                lblTT_ConLai.ForeColor = UITheme.TextMain;
            }
            else
            {
                lblTT_ConLai.Text = "Còn phải thu: " + conLai.ToString("N0") + " VNĐ";
                lblTT_ConLai.ForeColor = UITheme.TextMain;
            }
        }

        private int ThucThiThanhToanGop(int maNV, object maKM, string phuongThuc,
            decimal tienThu, decimal tongPhaiThu, string trangThaiHD)
        {
            int maHoaDonKetQua = 0;
            int maDatPhong = tt_MaDatPhongGop;
            DataTable ds = tt_DanhSachPhongGop;

            DatabaseHelper.ExecuteInTransaction((conn, tran) =>
            {
                using (SqlCommand cmdKiem = DatabaseHelper.CreateCommand(conn, tran,
                    @"SELECT COUNT(*)
                      FROM PHIEULUUTRU PLT WITH (UPDLOCK, HOLDLOCK)
                      JOIN CHITIETDATPHONG CT ON CT.MaCTDP = PLT.MaCTDP
                      WHERE CT.MaDatPhong = @MaDatPhong AND PLT.TrangThai = N'Đang lưu trú'",
                    new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) }))
                {
                    int conLai = Convert.ToInt32(cmdKiem.ExecuteScalar());
                    if (conLai != ds.Rows.Count)
                        throw new Exception(
                            $"Một số phòng trong đơn này vừa được thanh toán hoặc trả trước đó " +
                            $"({ds.Rows.Count - conLai} phiếu đã đổi trạng thái). Hãy chọn lại phòng để tính lại rồi xác nhận lại.");
                }

                decimal cocConLai = LayTienCocConLai(Convert.ToInt32(ds.Rows[0]["MaPhieuLuuTru"]), conn, tran);
                if (cocConLai != tt_TienCoc)
                    throw new Exception(
                        "Tiền cọc của đơn này vừa thay đổi (có phòng khác trong cùng đơn vừa được thanh toán)." +
                        " Hãy chọn lại phòng để tính lại rồi xác nhận lại.");

                decimal tienCocKtn = Math.Min(tt_TienCoc, tt_TongTienPhong + tt_TongTienDV - tt_TienGiam);
                if (tienCocKtn < 0) tienCocKtn = 0;

                int maHoaDon;
                using (SqlCommand cmdHD = DatabaseHelper.CreateCommand(conn, tran,
                    @"INSERT INTO HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
                      OUTPUT INSERTED.MaHoaDon
                      VALUES (@MaDatPhong, @MaNV, @MaKM, GETDATE(), @TienPhong, @TienDV, @TienGiam, @TienCoc, @TongThanhToan, @TrangThai)",
                    new SqlParameter[] {
                        new SqlParameter("@MaDatPhong", maDatPhong),
                        new SqlParameter("@MaNV", maNV),
                        new SqlParameter("@MaKM", maKM),
                        new SqlParameter("@TienPhong", tt_TongTienPhong),
                        new SqlParameter("@TienDV", tt_TongTienDV),
                        new SqlParameter("@TienGiam", tt_TienGiam),
                        new SqlParameter("@TienCoc", tienCocKtn),
                        new SqlParameter("@TongThanhToan", tongPhaiThu),
                        new SqlParameter("@TrangThai", trangThaiHD)
                    }))
                {
                    maHoaDon = Convert.ToInt32(cmdHD.ExecuteScalar());
                }
                maHoaDonKetQua = maHoaDon;

                foreach (DataRow r in ds.Rows)
                {
                    int maPLT = Convert.ToInt32(r["MaPhieuLuuTru"]);
                    int maPhongId = Convert.ToInt32(r["MaPhong"]);

                    using (SqlCommand cmdHDCT = DatabaseHelper.CreateCommand(conn, tran,
                        "INSERT INTO HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@MaHoaDon, @MaPhieuLuuTru)",
                        new SqlParameter[] {
                            new SqlParameter("@MaHoaDon", maHoaDon),
                            new SqlParameter("@MaPhieuLuuTru", maPLT)
                        }))
                    {
                        cmdHDCT.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdPLT = DatabaseHelper.CreateCommand(conn, tran,
                        "UPDATE PHIEULUUTRU SET TrangThai = N'Đã check-out', NgayCheckOut = GETDATE(), MaNVCheckOut = @MaNV WHERE MaPhieuLuuTru = @MaPhieuLuuTru",
                        new SqlParameter[] {
                            new SqlParameter("@MaNV", maNV),
                            new SqlParameter("@MaPhieuLuuTru", maPLT)
                        }))
                    {
                        cmdPLT.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdPhong = DatabaseHelper.CreateCommand(conn, tran,
                        "UPDATE PHONG SET TrangThai = N'Đang dọn' WHERE MaPhong = @MaPhong AND TrangThai = N'Đang ở'",
                        new SqlParameter[] { new SqlParameter("@MaPhong", maPhongId) }))
                    {
                        cmdPhong.ExecuteNonQuery();
                    }
                }

                if (tienThu > 0)
                {
                    using SqlCommand cmdTT = DatabaseHelper.CreateCommand(conn, tran,
                        "INSERT INTO THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan) VALUES (@MaHoaDon, @PhuongThuc, @SoTien, GETDATE())",
                        new SqlParameter[] {
                            new SqlParameter("@MaHoaDon", maHoaDon),
                            new SqlParameter("@PhuongThuc", phuongThuc),
                            new SqlParameter("@SoTien", tienThu)
                        });
                    cmdTT.ExecuteNonQuery();
                }

                using (SqlCommand cmdDP = DatabaseHelper.CreateCommand(conn, tran,
                    "UPDATE DATPHONG SET TrangThai = N'Hoàn thành' WHERE MaDatPhong = @MaDatPhong",
                    new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) }))
                {
                    cmdDP.ExecuteNonQuery();
                }
            });

            return maHoaDonKetQua;
        }

        private void BtnXacNhanThanhToan_Click(object sender, EventArgs e)
        {
            if (tt_MaPhieuLuuTru == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng cần thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal tienKhachTra = 0;
            bool coNhapTien = false;
            if (txtTT_SoTienTra != null && decimal.TryParse(txtTT_SoTienTra.Text.Replace(".", "").Replace(",", "").Trim(), out decimal giaTriNhap))
            {
                tienKhachTra = giaTriNhap;
                coNhapTien = true;
            }

            TinhToanTienThanhToan();

            if (!coNhapTien) tienKhachTra = tt_TongThanhToan;
            if (tienKhachTra < 0) tienKhachTra = 0;
            if (tienKhachTra > tt_TongThanhToan)
            {
                MessageBox.Show($"Số tiền khách đưa ({tienKhachTra:N0} VNĐ) lớn hơn tổng phải thu ({tt_TongThanhToan:N0} VNĐ).\n" +
                                "Hệ thống chỉ thu đúng tổng phải thu — số tiền thừa vui lòng trả lại khách!",
                    "Tiền khách đưa vượt tổng", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tienKhachTra = tt_TongThanhToan;
            }
            if (txtTT_SoTienTra != null)
                txtTT_SoTienTra.Text = ((long)BillingCalculator.LamTronTien(tienKhachTra)).ToString();

            decimal conNo = tt_TongThanhToan - tienKhachTra;
            if (conNo > 0 && tt_LoaiKhach != "Khách công ty")
            {
                MessageBox.Show(
                    $"Khách hàng đang thanh toán thuộc nhóm '{tt_LoaiKhach}'.\n\n" +
                    "Theo quy định kiểm soát tài chính của khách sạn:\n" +
                    "• KHÁCH LẺ / CÁ NHÂN: BẮT BUỘC PHẢI THANH TOÁN ĐỦ 100% chi phí trước khi trả phòng (Không được phép ghi nợ).\n" +
                    "• Chỉ KHÁCH HÀNG DOANH NGHIỆP / CÔNG TY có hợp đồng bảo lãnh mới được ghi công nợ.\n\n" +
                    $"Tổng số tiền cần thu đủ: {tt_TongThanhToan:N0} VNĐ (Hiện đang thiếu {conNo:N0} VNĐ).\n" +
                    "Vui lòng thu đủ số tiền trước khi hoàn tất thủ tục trả phòng!",
                    "Chặn ghi nợ khách lẻ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                if (txtTT_SoTienTra != null)
                {
                    txtTT_SoTienTra.Text = ((long)BillingCalculator.LamTronTien(tt_TongThanhToan)).ToString();
                    txtTT_SoTienTra.Focus();
                }
                return;
            }
            string trangThaiHD = conNo <= 0 ? "Đã thanh toán"
                                : (tienKhachTra > 0 ? "Thanh toán một phần" : "Chưa thanh toán");

            string xacNhan;
            if (tt_GopMode)
            {
                xacNhan = "Xác nhận thanh toán GỘP " + tt_DanhSachPhongGop.Rows.Count +
                          " phòng của Đơn #" + tt_MaDatPhongGop + "?\n\n" +
                          "Tổng thanh toán: " + tt_TongThanhToan.ToString("N0") + " VNĐ\n" +
                          "Số tiền thu bây giờ: " + tienKhachTra.ToString("N0") + " VNĐ\n" +
                          (conNo > 0
                            ? "Còn nợ: " + conNo.ToString("N0") + " VNĐ (Ghi nhận công nợ Doanh nghiệp: " + (string.IsNullOrEmpty(tt_TenDoanhNghiep) ? "Khách công ty" : tt_TenDoanhNghiep + " - MST: " + tt_MaSoThue) + ")\n"
                            : "") +
                          "Trạng thái hóa đơn: " + trangThaiHD;
            }
            else
            {
                xacNhan = "Xác nhận thanh toán và trả Phòng " + tt_SoPhong + "?\n\n" +
                          "Tổng thanh toán: " + tt_TongThanhToan.ToString("N0") + " VNĐ\n" +
                          "Số tiền thu bây giờ: " + tienKhachTra.ToString("N0") + " VNĐ\n" +
                          (conNo > 0
                            ? "Còn nợ: " + conNo.ToString("N0") + " VNĐ (Ghi nhận công nợ Doanh nghiệp: " + (string.IsNullOrEmpty(tt_TenDoanhNghiep) ? "Khách công ty" : tt_TenDoanhNghiep + " - MST: " + tt_MaSoThue) + ")\n"
                            : "") +
                          "Trạng thái hóa đơn: " + trangThaiHD;
            }

            if (MessageBox.Show(xacNhan, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                int maNV = GetCurrentMaNV();
                object maKM = (cbTT_KhuyenMai.SelectedValue == DBNull.Value || cbTT_KhuyenMai.SelectedValue == null) ? DBNull.Value : cbTT_KhuyenMai.SelectedValue;
                string phuongThuc = cbTT_PhuongThuc.SelectedItem.ToString();
                decimal tienThu = tienKhachTra;
                decimal tongPhaiThu = tt_TongThanhToan;

                if (tt_GopMode)
                {
                    int maHD = ThucThiThanhToanGop(maNV, maKM, phuongThuc, tienThu, tongPhaiThu, trangThaiHD);
                    MessageBox.Show($"Thanh toán gộp thành công!\nHóa đơn #{maHD} đã lập cho {tt_DanhSachPhongGop.Rows.Count} phòng của Đơn #{tt_MaDatPhongGop}." +
                                    (conNo > 0 ? "\nHóa đơn còn nợ " + conNo.ToString("N0") + " VNĐ." : ""),
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    AuditLog.Ghi("Thanh toán gộp", $"Hóa đơn #{maHD} gộp {tt_DanhSachPhongGop.Rows.Count} phòng của đơn #{tt_MaDatPhongGop}: tổng {tongPhaiThu:N0} VNĐ, thu {tienThu:N0} VNĐ, trạng thái '{trangThaiHD}'.");
                    decimal cocHoanGop = tt_TienCoc - Math.Max(0, tt_TongTienPhong + tt_TongTienDV - tt_TienGiam);
                    if (cocHoanGop > 0)
                        AuditLog.Ghi("Hoàn cọc", $"Hóa đơn gộp #{maHD} (đơn #{tt_MaDatPhongGop}): hoàn lại khách {cocHoanGop:N0} VNĐ tiền cọc dư.");
                    this.BeginInvoke(new Action(() => LoadPaymentManagementView()));
                    return;
                }

                decimal tienCocKtn = Math.Min(tt_TienCoc, tt_TongTienPhong + tt_TongTienDV - tt_TienGiam);
                if (tienCocKtn < 0) tienCocKtn = 0;

                DatabaseHelper.ExecuteInTransaction((conn, tran) =>
                {
                    using (SqlCommand cmdKiem = DatabaseHelper.CreateCommand(conn, tran,
                        "SELECT TrangThai FROM PHIEULUUTRU WITH (UPDLOCK, HOLDLOCK) WHERE MaPhieuLuuTru = @MaPhieuLuuTru",
                        new SqlParameter[] { new SqlParameter("@MaPhieuLuuTru", tt_MaPhieuLuuTru) }))
                    {
                        object? kt = cmdKiem.ExecuteScalar();
                        if (kt == null || kt == DBNull.Value)
                            throw new Exception("Không tìm thấy phiếu lưu trú cần thanh toán.");
                        if (kt.ToString() != "Đang lưu trú")
                            throw new Exception($"Phòng này đã được trả trước đó (trạng thái: {kt}), không lập hóa đơn trùng.");
                    }

                    object maDatPhong;
                    using (SqlCommand cmdDP = DatabaseHelper.CreateCommand(conn, tran,
                        @"SELECT CT.MaDatPhong 
                          FROM PHIEULUUTRU PLT 
                          JOIN CHITIETDATPHONG CT ON PLT.MaCTDP = CT.MaCTDP 
                          WHERE PLT.MaPhieuLuuTru = @MaPhieuLuuTru",
                        new SqlParameter[] { new SqlParameter("@MaPhieuLuuTru", tt_MaPhieuLuuTru) }))
                    {
                        object? r = cmdDP.ExecuteScalar();
                        maDatPhong = r ?? DBNull.Value;
                    }

                    decimal cocConLai = LayTienCocConLai(tt_MaPhieuLuuTru, conn, tran);
                    if (cocConLai != tt_TienCoc)
                        throw new Exception(
                            "Tiền cọc của đơn này vừa thay đổi (có phòng khác trong cùng đơn vừa được thanh toán)." +
                            " Hãy chọn lại phòng để tính lại rồi xác nhận lại.");

                    int maHoaDon;
                    using (SqlCommand cmdHD = DatabaseHelper.CreateCommand(conn, tran,
                        @"INSERT INTO HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
                          OUTPUT INSERTED.MaHoaDon
                          VALUES (@MaDatPhong, @MaNV, @MaKM, GETDATE(), @TienPhong, @TienDV, @TienGiam, @TienCoc, @TongThanhToan, @TrangThai)",
                        new SqlParameter[] {
                            new SqlParameter("@MaDatPhong", maDatPhong),
                            new SqlParameter("@MaNV", maNV),
                            new SqlParameter("@MaKM", maKM),
                            new SqlParameter("@TienPhong", tt_TongTienPhong),
                            new SqlParameter("@TienDV", tt_TongTienDV),
                            new SqlParameter("@TienGiam", tt_TienGiam),
                            new SqlParameter("@TienCoc", tienCocKtn),
                            new SqlParameter("@TongThanhToan", tongPhaiThu),
                            new SqlParameter("@TrangThai", trangThaiHD)
                        }))
                    {
                        maHoaDon = Convert.ToInt32(cmdHD.ExecuteScalar());
                    }

                    using (SqlCommand cmdHDCT = DatabaseHelper.CreateCommand(conn, tran,
                        "INSERT INTO HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@MaHoaDon, @MaPhieuLuuTru)",
                        new SqlParameter[] {
                            new SqlParameter("@MaHoaDon", maHoaDon),
                            new SqlParameter("@MaPhieuLuuTru", tt_MaPhieuLuuTru)
                        }))
                    {
                        cmdHDCT.ExecuteNonQuery();
                    }

                    if (tienThu > 0)
                    {
                        using SqlCommand cmdTT = DatabaseHelper.CreateCommand(conn, tran,
                            "INSERT INTO THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan) VALUES (@MaHoaDon, @PhuongThuc, @SoTien, GETDATE())",
                            new SqlParameter[] {
                                new SqlParameter("@MaHoaDon", maHoaDon),
                                new SqlParameter("@PhuongThuc", phuongThuc),
                                new SqlParameter("@SoTien", tienThu)
                            });
                        cmdTT.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdPLT = DatabaseHelper.CreateCommand(conn, tran,
                        "UPDATE PHIEULUUTRU SET TrangThai = N'Đã check-out', NgayCheckOut = GETDATE(), MaNVCheckOut = @MaNV WHERE MaPhieuLuuTru = @MaPhieuLuuTru",
                        new SqlParameter[] {
                            new SqlParameter("@MaNV", maNV),
                            new SqlParameter("@MaPhieuLuuTru", tt_MaPhieuLuuTru)
                        }))
                    {
                        cmdPLT.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdDP = DatabaseHelper.CreateCommand(conn, tran,
                        @"UPDATE DP SET DP.TrangThai = N'Hoàn thành'
                          FROM DATPHONG DP
                          JOIN CHITIETDATPHONG CTDP ON DP.MaDatPhong = CTDP.MaDatPhong
                          JOIN PHIEULUUTRU PLT ON CTDP.MaCTDP = PLT.MaCTDP
                          WHERE PLT.MaPhieuLuuTru = @MaPhieuLuuTru
                            AND NOT EXISTS (
                                SELECT 1
                                FROM PHIEULUUTRU PLT2
                                JOIN CHITIETDATPHONG CT2 ON CT2.MaCTDP = PLT2.MaCTDP
                                WHERE CT2.MaDatPhong = DP.MaDatPhong
                                  AND PLT2.TrangThai = N'Đang lưu trú')",
                        new SqlParameter[] { new SqlParameter("@MaPhieuLuuTru", tt_MaPhieuLuuTru) }))
                    {
                        cmdDP.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdPhong = DatabaseHelper.CreateCommand(conn, tran,
                        "UPDATE PHONG SET TrangThai = N'Đang dọn' WHERE MaPhong = @MaPhong AND TrangThai = N'Đang ở'",
                        new SqlParameter[] { new SqlParameter("@MaPhong", tt_MaPhong) }))
                    {
                        cmdPhong.ExecuteNonQuery();
                    }
                });

                MessageBox.Show("Thanh toán thành công cho Phòng " + tt_SoPhong + "!" +
                                (conNo > 0 ? "\nHóa đơn còn nợ " + conNo.ToString("N0") + " VNĐ." : ""),
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AuditLog.Ghi("Thanh toán", $"Phòng {tt_SoPhong} (PLT #{tt_MaPhieuLuuTru}): tổng {tt_TongThanhToan:N0} VNĐ, thu {tienThu:N0} VNĐ, trạng thái HĐ '{trangThaiHD}'.");

                decimal chiPhiThucTe = tt_TongTienPhong + tt_TongTienDV - tt_TienGiam;
                decimal cocHoan = tt_TienCoc - Math.Max(0, chiPhiThucTe);
                if (cocHoan > 0)
                {
                    int conPhongChuaTra = Convert.ToInt32(DatabaseHelper.ExecuteQuery(
                        @"SELECT COUNT(*)
                          FROM PHIEULUUTRU PLT
                          JOIN CHITIETDATPHONG CT2 ON CT2.MaCTDP = PLT.MaCTDP
                          JOIN CHITIETDATPHONG CT1 ON CT1.MaDatPhong = CT2.MaDatPhong
                          WHERE CT1.MaCTDP = (SELECT MaCTDP FROM PHIEULUUTRU WHERE MaPhieuLuuTru = @MaPhieuLuuTru)
                            AND PLT.TrangThai = N'Đang lưu trú'",
                        new SqlParameter[] { new SqlParameter("@MaPhieuLuuTru", tt_MaPhieuLuuTru) }).Rows[0][0]);
                    if (conPhongChuaTra == 0)
                        AuditLog.Ghi("Hoàn cọc", $"Trả phòng {tt_SoPhong} (PLT #{tt_MaPhieuLuuTru}): hoàn lại khách {cocHoan:N0} VNĐ tiền cọc dư (cọc {tt_TienCoc:N0}, khấu trừ {Math.Max(0, chiPhiThucTe):N0}).");
                }

                this.BeginInvoke(new Action(() => LoadPaymentManagementView()));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal sealed class BangThongTinLuuTru : TableLayoutPanel
    {
        public BangThongTinLuuTru()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            Dock = DockStyle.Top;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ColumnCount = 2;
            ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            BackColor = Color.White;
            Margin = new Padding(0, 4, 0, 8);
            Padding = new Padding(0);
        }

        protected override void OnCellPaint(TableLayoutCellPaintEventArgs e)
        {
            base.OnCellPaint(e);
            Graphics g = e.Graphics;

            Color bg = (e.Row % 2 == 0) ? Color.White : Color.FromArgb(248, 250, 252);
            using (SolidBrush bRow = new SolidBrush(bg))
            {
                g.FillRectangle(bRow, e.CellBounds);
            }

            using (Pen penBorder = new Pen(Color.FromArgb(226, 232, 240), 1f))
            {
                if (e.Row < RowCount - 1)
                {
                    g.DrawLine(penBorder, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
                }

                if (e.Column == 0)
                {
                    g.DrawLine(penBorder, e.CellBounds.Right - 1, e.CellBounds.Top, e.CellBounds.Right - 1, e.CellBounds.Bottom);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen outerPen = new Pen(Color.FromArgb(203, 213, 225), 1.5f))
            {
                e.Graphics.DrawRectangle(outerPen, 0, 0, Width - 1, Height - 1);
            }
        }
    }
}

