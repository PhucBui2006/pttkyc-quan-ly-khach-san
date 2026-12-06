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
        private DataGridView dgvBooking;
        private TextBox txtBookingSearch;
        private ComboBox cbBookingCustomerType;
        private ComboBox cbBookingTime;
        private DateTimePicker dtpBookingFrom;
        private DateTimePicker dtpBookingTo;
        private bool bookingDangDoiNgay = false;
        private string selectedMaDatPhong = "";
        private string bookingTabFilter = "Tất cả";

        private Button tabDP_TatCa = null!;
        private Button tabDP_ChoXacNhan = null!;
        private Button tabDP_DaXacNhan = null!;
        private Button tabDP_DaNhan = null!;
        private Button tabDP_QuaHan = null!;
        private Panel pnlTabLine = null!;

        private Label lblDP_DetailTitle = null!;
        private Label lblDP_DetailBadge = null!;
        private Label lblDP_KhachVal = null!;
        private Label lblDP_SDTVal = null!;
        private Label lblDP_PhongVal = null!;
        private Label lblDP_DonGiaVal = null!;
        private Label lblDP_NgayDatVal = null!;
        private Label lblDP_NgayNhanVal = null!;
        private Label lblDP_NgayTraVal = null!;
        private Label lblDP_TienCocVal = null!;

        private Button btnDP_Them = null!;
        private Button btnDP_NhanPhong = null!;
        private Button btnDP_Sua = null!;
        private Button btnDP_GiaHan = null!;
        private Button btnDP_ChiTiet = null!;
        private Button btnDP_InPhieu = null!;
        private Button btnDP_HuyDat = null!;
        private Button btnDP_NoShow = null!;
        private Button btnDP_ThanhToan = null!;
        private Button btnDP_Xoa = null!;

        public void LoadBookingManagementView()
        {
            SetActiveNav(btnNavBooking);
            pnlContent.Controls.Clear();
            pnlContent.BackColor = SystemColors.Control;
            bookingTabFilter = "Tất cả";

            Panel pnlWrap = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Control,
                Padding = new Padding(18, 12, 18, 14)
            };

            // 1. Header trên cùng: Tiêu đề trái + Bảng giá / Làm mới / + Đặt phòng mới bên phải
            Panel pnlTopBar = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = SystemColors.Control
            };

            Label lblTitle = new Label()
            {
                Text = "QUẢN LÝ ĐẶT PHÒNG",
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 6, 0, 0)
            };

            FlowLayoutPanel flowTopActions = new FlowLayoutPanel()
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                WrapContents = false,
                BackColor = SystemColors.Control,
                Padding = new Padding(0, 4, 0, 0)
            };

            Button TaoNutClassic(string text, Color bg, Color fg, EventHandler click, NavIcon? icon = null, Color? border = null, int height = 36, int width = 0)
            {
                var btn = new Button()
                {
                    Text = text,
                    BackColor = bg,
                    ForeColor = fg,
                    FlatStyle = FlatStyle.Flat,
                    UseVisualStyleBackColor = false,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Height = height,
                    Cursor = Cursors.Hand,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Padding = new Padding(6, 0, 6, 0),
                    Margin = new Padding(0, 0, 8, 0)
                };
                if (width > 0) btn.Width = width;
                btn.FlatAppearance.BorderSize = border.HasValue ? 1 : 0;
                btn.FlatAppearance.BorderColor = border ?? bg;
                btn.FlatAppearance.MouseOverBackColor = border.HasValue
                    ? Color.FromArgb(239, 246, 255)
                    : ControlPaint.Light(bg, 0.12f);

                if (icon.HasValue)
                {
                    var bmp = new Bitmap(16, 16);
                    using (Graphics g = Graphics.FromImage(bmp))
                        DrawSidebarIcon(g, icon.Value, new Rectangle(0, 0, 16, 16), fg, bg);
                    btn.Image = bmp;
                    btn.ImageAlign = ContentAlignment.MiddleLeft;
                    btn.TextImageRelation = TextImageRelation.ImageBeforeText;
                    btn.Disposed += (s, e) => btn.Image?.Dispose();
                }

                btn.EnabledChanged += (s, e) =>
                {
                    btn.BackColor = btn.Enabled ? bg : Color.FromArgb(226, 232, 240);
                    btn.ForeColor = btn.Enabled ? fg : Color.FromArgb(148, 163, 184);
                };
                btn.Click += click;
                return btn;
            }

            Button btnPriceList = TaoNutClassic("Bảng giá", Color.FromArgb(239, 246, 255), Color.FromArgb(30, 64, 175),
                (s, e) => HienThiBangGiaChiTiet(), NavIcon.LoaiPhong, Color.FromArgb(191, 219, 254), width: 112);

            Button btnLamMoiDP = TaoNutClassic("Làm mới", Color.FromArgb(100, 116, 139), Color.White, (s, e) =>
            {
                XoaTrangThongTinDatPhong();
                LoadBookingDataGrid(txtBookingSearch.Text.Trim(), bookingTabFilter);
            }, NavIcon.NhatKy, width: 112);

            btnDP_Them = TaoNutClassic("Đặt phòng mới", Color.FromArgb(11, 93, 167), Color.White, (s, e) =>
            {
                FrmThemDatPhong frm = new FrmThemDatPhong();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadBookingDataGrid(txtBookingSearch.Text.Trim(), bookingTabFilter);
                    CapNhatBangGiaVaPhongTrong();
                }
            }, NavIcon.DatPhong, width: 146);
            btnDP_Them.Margin = new Padding(0);

            flowTopActions.Controls.Add(btnPriceList);
            flowTopActions.Controls.Add(btnLamMoiDP);
            flowTopActions.Controls.Add(btnDP_Them);
            pnlTopBar.Controls.Add(lblTitle);
            pnlTopBar.Controls.Add(flowTopActions);

            // 2. Thanh Tab trạng thái: Tất cả | Chờ xác nhận | Đã xác nhận | Đã nhận phòng | Quá hạn
            Panel pnlTabsWrap = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 38,
                BackColor = SystemColors.Control
            };

            FlowLayoutPanel flowTabs = new FlowLayoutPanel()
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = SystemColors.Control
            };

            Button TaoTabTrangThai(string text, string filterKey)
            {
                var btn = new Button()
                {
                    Text = text,
                    Tag = filterKey,
                    AutoSize = true,
                    Height = 34,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = SystemColors.Control,
                    ForeColor = Color.FromArgb(71, 85, 105),
                    Font = new Font("Segoe UI", 9.75F, FontStyle.Regular),
                    Padding = new Padding(8, 0, 8, 0),
                    Margin = new Padding(0, 0, 8, 0),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 232, 240);
                btn.Click += (s, e) =>
                {
                    bookingTabFilter = filterKey;
                    CapNhatHienThiTabBooking();
                    LoadBookingDataGrid(txtBookingSearch.Text.Trim(), bookingTabFilter);
                };
                return btn;
            }

            tabDP_TatCa = TaoTabTrangThai("Tất cả (0)", "Tất cả");
            tabDP_ChoXacNhan = TaoTabTrangThai("Chờ xác nhận (0)", "Chờ xác nhận");
            tabDP_DaXacNhan = TaoTabTrangThai("Đã xác nhận (0)", "Đã xác nhận");
            tabDP_DaNhan = TaoTabTrangThai("Đã nhận phòng (0)", "Đã nhận phòng");
            tabDP_QuaHan = TaoTabTrangThai("Quá hạn (0)", "Quá hạn");

            flowTabs.Controls.AddRange(new Control[] { tabDP_TatCa, tabDP_ChoXacNhan, tabDP_DaXacNhan, tabDP_DaNhan, tabDP_QuaHan });

            Panel pnlTabsBorder = new Panel() { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(203, 213, 225) };
            pnlTabLine = new Panel() { Height = 2, BackColor = Color.FromArgb(30, 58, 138), Top = 35, Width = 80, Left = 0 };
            pnlTabsWrap.Controls.Add(pnlTabLine);
            pnlTabsWrap.Controls.Add(flowTabs);
            pnlTabsWrap.Controls.Add(pnlTabsBorder);
            pnlTabLine.BringToFront();

            // 3. Khung nội dung chính 2 cột: Trái = Lọc + Bảng, Phải = Chi tiết đơn + Nút thao tác
            Panel pnlMainSplit = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = SystemColors.Control,
                Padding = new Padding(0, 10, 0, 0)
            };

            // Cột phải: Card Chi tiết đơn đặt phòng
            Panel pnlDetailGap = new Panel() { Dock = DockStyle.Right, Width = 14, BackColor = SystemColors.Control };
            Panel pnlDetailCard = new Panel()
            {
                Dock = DockStyle.Right,
                Width = 396,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(16, 14, 16, 14)
            };

            lblDP_DetailTitle = new Label()
            {
                Text = "CHI TIẾT ĐƠN ĐẶT PHÒNG",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Panel pnlBadgeWrap = new Panel() { Dock = DockStyle.Top, Height = 40, BackColor = Color.White };
            lblDP_DetailBadge = new Label()
            {
                Text = "Chưa chọn đơn",
                Font = new Font("Segoe UI", 9.75F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                BackColor = Color.FromArgb(241, 245, 249),
                AutoSize = false,
                Size = new Size(184, 30),
                Location = new Point(88, 4),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlBadgeWrap.Controls.Add(lblDP_DetailBadge);

            // Vùng thông tin chi tiết
            TableLayoutPanel tlpDetailInfo = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 12,
                BackColor = Color.White,
                Padding = new Padding(0, 6, 0, 6)
            };
            tlpDetailInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 146F));
            tlpDetailInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 11; i++)
            {
                bool laMuc = (i == 0 || i == 3 || i == 7);
                tlpDetailInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, laMuc ? 34F : 31F));
            }
            tlpDetailInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Label TaoMucDetail(string text) => new Label()
            {
                Text = text,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 6, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft
            };
            Label TaoNhanDetail(string text) => new Label()
            {
                Text = text,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Label TaoGiaTriDetail(bool bold = false) => new Label()
            {
                Text = "—",
                Font = new Font("Segoe UI", bold ? 10.5F : 10F, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = Color.FromArgb(15, 23, 42),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblDP_KhachVal = TaoGiaTriDetail(true);
            lblDP_SDTVal = TaoGiaTriDetail();
            lblDP_PhongVal = TaoGiaTriDetail(true);
            lblDP_DonGiaVal = TaoGiaTriDetail();
            lblDP_NgayDatVal = TaoGiaTriDetail();
            lblDP_NgayNhanVal = TaoGiaTriDetail();
            lblDP_NgayTraVal = TaoGiaTriDetail();
            lblDP_TienCocVal = TaoGiaTriDetail(true);

            tlpDetailInfo.Controls.Add(TaoMucDetail("Thông tin khách"), 0, 0);
            tlpDetailInfo.SetColumnSpan(tlpDetailInfo.GetControlFromPosition(0, 0)!, 2);
            tlpDetailInfo.Controls.Add(TaoNhanDetail("Khách hàng:"), 0, 1);
            tlpDetailInfo.Controls.Add(lblDP_KhachVal, 1, 1);
            tlpDetailInfo.Controls.Add(TaoNhanDetail("SĐT:"), 0, 2);
            tlpDetailInfo.Controls.Add(lblDP_SDTVal, 1, 2);

            tlpDetailInfo.Controls.Add(TaoMucDetail("Thông tin phòng"), 0, 3);
            tlpDetailInfo.SetColumnSpan(tlpDetailInfo.GetControlFromPosition(0, 3)!, 2);
            tlpDetailInfo.Controls.Add(TaoNhanDetail("Phòng:"), 0, 4);
            tlpDetailInfo.Controls.Add(lblDP_PhongVal, 1, 4);
            tlpDetailInfo.Controls.Add(TaoNhanDetail("Đơn giá:"), 0, 5);
            tlpDetailInfo.Controls.Add(lblDP_DonGiaVal, 1, 5);
            tlpDetailInfo.Controls.Add(TaoNhanDetail("Ngày đặt:"), 0, 6);
            tlpDetailInfo.Controls.Add(lblDP_NgayDatVal, 1, 6);

            tlpDetailInfo.Controls.Add(TaoMucDetail("Lưu trú"), 0, 7);
            tlpDetailInfo.SetColumnSpan(tlpDetailInfo.GetControlFromPosition(0, 7)!, 2);
            tlpDetailInfo.Controls.Add(TaoNhanDetail("Nhận dự kiến:"), 0, 8);
            tlpDetailInfo.Controls.Add(lblDP_NgayNhanVal, 1, 8);
            tlpDetailInfo.Controls.Add(TaoNhanDetail("Trả dự kiến:"), 0, 9);
            tlpDetailInfo.Controls.Add(lblDP_NgayTraVal, 1, 9);
            tlpDetailInfo.Controls.Add(TaoNhanDetail("Tiền cọc:"), 0, 10);
            tlpDetailInfo.Controls.Add(lblDP_TienCocVal, 1, 10);

            // Khối nút thao tác ở đáy card chi tiết
            TableLayoutPanel tlpDetailActions = new TableLayoutPanel()
            {
                Dock = DockStyle.Bottom,
                Height = 176,
                ColumnCount = 6,
                RowCount = 4,
                BackColor = Color.White,
                Padding = new Padding(0, 8, 0, 0)
            };
            for (int i = 0; i < 6; i++) tlpDetailActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66F));
            for (int i = 0; i < 4; i++) tlpDetailActions.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            Button TaoNutChiTietDP(string text, Color bg, Color fg, EventHandler click, NavIcon? icon = null, Color? border = null)
            {
                var btn = TaoNutClassic(text, bg, fg, click, icon, border);
                btn.Dock = DockStyle.Fill;
                btn.Margin = new Padding(3);
                return btn;
            }

            btnDP_NhanPhong = TaoNutChiTietDP("Nhận phòng", Color.FromArgb(22, 163, 74), Color.White, BtnBookingCheckIn_Click, NavIcon.Phong);
            btnDP_ThanhToan = TaoNutChiTietDP("Thanh toán", Color.FromArgb(13, 148, 136), Color.White, BtnBookingCheckoutAll_Click, NavIcon.ThanhToan);
            btnDP_GiaHan = TaoNutChiTietDP("Gia hạn", Color.FromArgb(239, 246, 255), Color.FromArgb(29, 78, 216), BtnBookingExtend_Click, NavIcon.NhatKy, Color.FromArgb(191, 219, 254));
            btnDP_InPhieu = TaoNutChiTietDP("In phiếu", Color.FromArgb(248, 250, 252), Color.FromArgb(15, 23, 42), BtnBookingPrintSlip_Click, NavIcon.TraCuuHoaDon, Color.FromArgb(203, 213, 225));
            btnDP_Sua = TaoNutChiTietDP("Sửa", Color.FromArgb(217, 119, 6), Color.White, BtnBookingEdit_Click, NavIcon.SuDungDichVu);
            btnDP_HuyDat = TaoNutChiTietDP("Hủy đặt", Color.FromArgb(220, 38, 38), Color.White, BtnBookingCancel_Click);
            btnDP_NoShow = TaoNutChiTietDP("No-show", Color.FromArgb(234, 88, 12), Color.White, BtnBookingNoShow_Click);
            btnDP_Xoa = TaoNutChiTietDP("Xóa", Color.FromArgb(71, 85, 105), Color.White, BtnBookingDelete_Click);
            btnDP_ChiTiet = TaoNutChiTietDP("Xem chi tiết đầy đủ", Color.FromArgb(239, 246, 255), Color.FromArgb(30, 58, 138), BtnBookingDetail_Click, NavIcon.TongQuan, Color.FromArgb(147, 197, 253));

            tlpDetailActions.Controls.Add(btnDP_NhanPhong, 0, 0);
            tlpDetailActions.SetColumnSpan(btnDP_NhanPhong, 3);
            tlpDetailActions.Controls.Add(btnDP_ThanhToan, 3, 0);
            tlpDetailActions.SetColumnSpan(btnDP_ThanhToan, 3);

            tlpDetailActions.Controls.Add(btnDP_GiaHan, 0, 1);
            tlpDetailActions.SetColumnSpan(btnDP_GiaHan, 2);
            tlpDetailActions.Controls.Add(btnDP_InPhieu, 2, 1);
            tlpDetailActions.SetColumnSpan(btnDP_InPhieu, 2);
            tlpDetailActions.Controls.Add(btnDP_Sua, 4, 1);
            tlpDetailActions.SetColumnSpan(btnDP_Sua, 2);

            tlpDetailActions.Controls.Add(btnDP_HuyDat, 0, 2);
            tlpDetailActions.SetColumnSpan(btnDP_HuyDat, 2);
            tlpDetailActions.Controls.Add(btnDP_NoShow, 2, 2);
            tlpDetailActions.SetColumnSpan(btnDP_NoShow, 2);
            tlpDetailActions.Controls.Add(btnDP_Xoa, 4, 2);
            tlpDetailActions.SetColumnSpan(btnDP_Xoa, 2);

            tlpDetailActions.Controls.Add(btnDP_ChiTiet, 0, 3);
            tlpDetailActions.SetColumnSpan(btnDP_ChiTiet, 6);

            pnlDetailCard.Controls.Add(tlpDetailInfo);
            pnlDetailCard.Controls.Add(tlpDetailActions);
            pnlDetailCard.Controls.Add(pnlBadgeWrap);
            pnlDetailCard.Controls.Add(lblDP_DetailTitle);

            // Cột trái: Thanh lọc + Bảng
            Panel pnlLeft = new Panel() { Dock = DockStyle.Fill, BackColor = SystemColors.Control };

            FlowLayoutPanel flowFilter = new FlowLayoutPanel()
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                BackColor = SystemColors.Control,
                Padding = new Padding(0, 0, 0, 8)
            };
            UITheme.BatDoubleBuffered(flowFilter);

            Panel pnlSearchWrap = new Panel()
            {
                Size = new Size(220, 30),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(6, 4, 6, 2),
                Margin = new Padding(0, 2, 8, 4)
            };
            txtBookingSearch = new TextBox()
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9.5F),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(15, 23, 42),
                PlaceholderText = "Tìm tên khách, SĐT, phòng..."
            };
            txtBookingSearch.TextChanged += (s, e) => LoadBookingDataGrid(txtBookingSearch.Text.Trim(), bookingTabFilter);
            pnlSearchWrap.Controls.Add(txtBookingSearch);

            ComboBox TaoComboClassic(int width, params object[] items)
            {
                var cb = new ComboBox()
                {
                    Width = width,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F),
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(15, 23, 42),
                    Margin = new Padding(0, 2, 8, 4)
                };
                cb.Items.AddRange(items);
                return cb;
            }

            cbBookingCustomerType = TaoComboClassic(146, "Tất cả loại khách", "Khách lẻ", "Khách công ty");
            cbBookingCustomerType.SelectedIndex = 0;
            cbBookingCustomerType.SelectedIndexChanged += (s, e) => LoadBookingDataGrid(txtBookingSearch.Text.Trim(), bookingTabFilter);

            cbBookingTime = TaoComboClassic(136, "Hôm nay", "Hôm qua", "7 ngày qua", "Tháng này", "Tháng trước", "Tất cả thời gian", "Tùy chọn");
            cbBookingTime.SelectedItem = "Tất cả thời gian";
            cbBookingTime.SelectedIndexChanged += CbBookingTime_SelectedIndexChanged;

            Label lblTuNgay = new Label()
            {
                Text = "Từ ngày",
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Margin = new Padding(0, 8, 4, 4)
            };
            dtpBookingFrom = TaoDatePicker(DateTime.Today);
            dtpBookingFrom.Width = 112;
            dtpBookingFrom.Margin = new Padding(0, 4, 8, 4);
            dtpBookingFrom.ValueChanged += DtpBooking_ValueChanged;

            Label lblDenNgay = new Label()
            {
                Text = "Đến ngày",
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Margin = new Padding(0, 8, 4, 4)
            };
            dtpBookingTo = TaoDatePicker(DateTime.Today);
            dtpBookingTo.Width = 112;
            dtpBookingTo.Margin = new Padding(0, 4, 0, 4);
            dtpBookingTo.ValueChanged += DtpBooking_ValueChanged;

            dtpBookingFrom.Enabled = false;
            dtpBookingTo.Enabled = false;

            flowFilter.Controls.Add(pnlSearchWrap);
            flowFilter.Controls.Add(cbBookingCustomerType);
            flowFilter.Controls.Add(cbBookingTime);
            flowFilter.Controls.Add(lblTuNgay);
            flowFilter.Controls.Add(dtpBookingFrom);
            flowFilter.Controls.Add(lblDenNgay);
            flowFilter.Controls.Add(dtpBookingTo);

            DataGridView dgvBookingList = new DataGridView()
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            UITheme.ApplyModernGrid(dgvBookingList);
            dgvBookingList.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            dgvBookingList.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 4, 4, 4);
            dgvBookingList.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvBookingList.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            dgvBookingList.AlternatingRowsDefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvBookingList.AlternatingRowsDefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            dgvBookingList.CellClick += DgvBooking_CellClick;
            dgvBookingList.DataBindingComplete += (s, e) =>
            {
                if (string.IsNullOrEmpty(selectedMaDatPhong))
                {
                    dgvBookingList.ClearSelection();
                    if (dgvBookingList.CurrentCell != null) dgvBookingList.CurrentCell = null;
                }
            };
            dgvBookingList.CellFormatting += DgvBooking_CellFormatting;
            dgvBookingList.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    DgvBooking_CellClick(s, e);
                    BtnBookingDetail_Click(s, EventArgs.Empty);
                }
            };

            pnlLeft.Controls.Add(dgvBookingList);
            pnlLeft.Controls.Add(flowFilter);

            pnlMainSplit.Controls.Add(pnlLeft);
            pnlMainSplit.Controls.Add(pnlDetailGap);
            pnlMainSplit.Controls.Add(pnlDetailCard);

            dgvBooking = dgvBookingList;
            selectedMaDatPhong = "";

            pnlWrap.Controls.Add(pnlMainSplit);
            pnlWrap.Controls.Add(pnlTabsWrap);
            pnlWrap.Controls.Add(pnlTopBar);
            pnlContent.Controls.Add(pnlWrap);

            CapNhatHienThiTabBooking();
            CapNhatTrangThaiNutDP();
            LoadBookingDataGrid();
        }

        private void CapNhatHienThiTabBooking()
        {
            Button[] tabs = { tabDP_TatCa, tabDP_ChoXacNhan, tabDP_DaXacNhan, tabDP_DaNhan, tabDP_QuaHan };
            foreach (var tab in tabs)
            {
                if (tab == null) continue;
                bool active = (tab.Tag?.ToString() ?? "") == bookingTabFilter;
                tab.Font = new Font("Segoe UI", 9.75F, active ? FontStyle.Bold : FontStyle.Regular);
                tab.ForeColor = active ? Color.FromArgb(30, 58, 138) : Color.FromArgb(71, 85, 105);
                if (active && pnlTabLine != null)
                {
                    pnlTabLine.Left = tab.Left + 6;
                    pnlTabLine.Width = Math.Max(40, tab.Width - 12);
                }
            }
        }

        private void CapNhatDemTabBooking()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(@"
                    SELECT
                        COUNT(*) AS Tong,
                        SUM(CASE WHEN DP.TrangThai = N'Chờ xác nhận' THEN 1 ELSE 0 END) AS ChoXN,
                        SUM(CASE WHEN DP.TrangThai = N'Đã xác nhận' THEN 1 ELSE 0 END) AS DaXN,
                        SUM(CASE WHEN DP.TrangThai = N'Đã nhận phòng' THEN 1 ELSE 0 END) AS DaNhan,
                        SUM(CASE WHEN (DP.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận') AND CTDP.NgayNhanDuKien < GETDATE())
                                   OR (DP.TrangThai = N'Đã nhận phòng' AND CTDP.NgayTraDuKien < GETDATE()) THEN 1 ELSE 0 END) AS QuaHan
                    FROM DATPHONG DP
                    JOIN CHITIETDATPHONG CTDP ON DP.MaDatPhong = CTDP.MaDatPhong");
                if (dt.Rows.Count == 0) return;
                DataRow r = dt.Rows[0];
                tabDP_TatCa.Text = $"Tất cả ({r["Tong"]})";
                tabDP_ChoXacNhan.Text = $"Chờ xác nhận ({r["ChoXN"]})";
                tabDP_DaXacNhan.Text = $"Đã xác nhận ({r["DaXN"]})";
                tabDP_DaNhan.Text = $"Đã nhận phòng ({r["DaNhan"]})";
                tabDP_QuaHan.Text = $"Quá hạn ({r["QuaHan"]})";
                CapNhatHienThiTabBooking();
            }
            catch { }
        }

        private void CapNhatTrangThaiNutDP()
        {
            bool coChon = int.TryParse(selectedMaDatPhong, out _);
            if (btnDP_Them != null) btnDP_Them.Enabled = true;
            if (btnDP_NhanPhong != null) btnDP_NhanPhong.Enabled = coChon;
            if (btnDP_Sua != null) btnDP_Sua.Enabled = coChon;
            if (btnDP_GiaHan != null) btnDP_GiaHan.Enabled = coChon;
            if (btnDP_ChiTiet != null) btnDP_ChiTiet.Enabled = coChon;
            if (btnDP_InPhieu != null) btnDP_InPhieu.Enabled = coChon;
            if (btnDP_HuyDat != null) btnDP_HuyDat.Enabled = coChon;
            if (btnDP_NoShow != null) btnDP_NoShow.Enabled = coChon;
            if (btnDP_ThanhToan != null) btnDP_ThanhToan.Enabled = coChon;
            if (btnDP_Xoa != null) btnDP_Xoa.Enabled = coChon;
        }

        private void XoaTrangThongTinDatPhong()
        {
            selectedMaDatPhong = "";
            if (lblDP_DetailTitle != null) lblDP_DetailTitle.Text = "CHI TIẾT ĐƠN ĐẶT PHÒNG";
            if (lblDP_DetailBadge != null)
            {
                lblDP_DetailBadge.Text = "Chưa chọn đơn";
                lblDP_DetailBadge.BackColor = Color.FromArgb(241, 245, 249);
                lblDP_DetailBadge.ForeColor = Color.FromArgb(100, 116, 139);
            }
            if (lblDP_KhachVal != null) lblDP_KhachVal.Text = "—";
            if (lblDP_SDTVal != null) lblDP_SDTVal.Text = "—";
            if (lblDP_PhongVal != null) lblDP_PhongVal.Text = "—";
            if (lblDP_DonGiaVal != null) lblDP_DonGiaVal.Text = "—";
            if (lblDP_NgayDatVal != null) lblDP_NgayDatVal.Text = "—";
            if (lblDP_NgayNhanVal != null) lblDP_NgayNhanVal.Text = "—";
            if (lblDP_NgayTraVal != null)
            {
                lblDP_NgayTraVal.Text = "—";
                lblDP_NgayTraVal.ForeColor = Color.FromArgb(15, 23, 42);
            }
            if (lblDP_TienCocVal != null) lblDP_TienCocVal.Text = "—";
            if (dgvBooking != null)
            {
                dgvBooking.ClearSelection();
                if (dgvBooking.CurrentCell != null) dgvBooking.CurrentCell = null;
            }
            CapNhatTrangThaiNutDP();
        }

        private void NapThongTinDatPhongLenForm(DataGridViewRow row)
        {
            if (row == null) return;
            string maDon = row.Cells["MaDatPhong"]?.Value?.ToString() ?? "";
            string trangThai = row.Cells["Trạng Thái"]?.Value?.ToString() ?? "";

            lblDP_DetailTitle.Text = $"CHI TIẾT ĐƠN ĐẶT PHÒNG #{maDon}";
            lblDP_DetailBadge.Text = trangThai;
            lblDP_DetailBadge.ForeColor = UITheme.MauTrangThai(trangThai);
            lblDP_DetailBadge.BackColor = Color.FromArgb(241, 245, 249);

            lblDP_KhachVal.Text = row.Cells["Khách Hàng"]?.Value?.ToString() ?? "—";
            lblDP_SDTVal.Text = row.Cells["Số Điện Thoại"]?.Value?.ToString() ?? "—";
            lblDP_PhongVal.Text = row.Cells["Phòng"]?.Value?.ToString() ?? "Chưa gán";
            lblDP_DonGiaVal.Text = decimal.TryParse(row.Cells["Đơn Giá"]?.Value?.ToString(), out decimal gia) ? $"{gia:N0} đ" : "—";
            lblDP_TienCocVal.Text = decimal.TryParse(row.Cells["Tiền Cọc"]?.Value?.ToString(), out decimal coc) ? $"{coc:N0} đ" : "—";
            lblDP_NgayDatVal.Text = row.Cells["Ngày Đặt"]?.Value is DateTime nd ? nd.ToString("dd/MM/yyyy") : "—";
            lblDP_NgayNhanVal.Text = row.Cells["Nhận Dự Kiến"]?.Value is DateTime nn ? nn.ToString("dd/MM/yyyy HH:mm") : "—";

            if (row.Cells["Trả Dự Kiến"]?.Value is DateTime nt)
            {
                bool quaHan = (trangThai == "Đã nhận phòng" && nt < DateTime.Now);
                lblDP_NgayTraVal.Text = nt.ToString("dd/MM/yyyy HH:mm") + (quaHan ? "  ●" : "");
                lblDP_NgayTraVal.ForeColor = quaHan ? UITheme.Danger : Color.FromArgb(15, 23, 42);
            }
            else
            {
                lblDP_NgayTraVal.Text = "—";
                lblDP_NgayTraVal.ForeColor = Color.FromArgb(15, 23, 42);
            }
        }

        private void LoadBookingDataGrid(string tuKhoa = "", string trangThai = "")
        {
            if (dgvBooking == null) return;

            try
            {
                var (locNgay, tuNgay, denNgay) = LayBoLocNgayBooking();
                string tabHienTai = string.IsNullOrEmpty(trangThai) ? bookingTabFilter : trangThai;
                bool chiQuaHan = tabHienTai == "Quá hạn";
                string trangThaiLoc = chiQuaHan ? "Tất cả" : tabHienTai;
                string loaiKhach = cbBookingCustomerType?.SelectedItem?.ToString() ?? "";

                string query = @"SELECT 
                            DP.MaDatPhong, 
                            CTDP.MaCTDP,
                            DP.MaKH,
                            KH.HoTen AS [Khách Hàng], 
                            KH.SDT AS [Số Điện Thoại], 
                            CTDP.MaLoaiPhong,
                            P.MaPhong,
                            P.SoPhong AS [Phòng], 
                            DP.NgayDat AS [Ngày Đặt], 
                            CTDP.NgayNhanDuKien AS [Nhận Dự Kiến], 
                            CTDP.NgayTraDuKien AS [Trả Dự Kiến], 
                            CTDP.DonGiaDat AS [Đơn Giá],
                            DP.TienCoc AS [Tiền Cọc], 
                            DP.TrangThai AS [Trạng Thái],
                            CASE 
                                WHEN EXISTS (SELECT 1 FROM PHIEULUUTRU PLT WHERE PLT.MaCTDP = CTDP.MaCTDP AND PLT.TrangThai = N'Đang lưu trú') THEN N'Đang lưu trú'
                                WHEN EXISTS (SELECT 1 FROM PHIEULUUTRU PLT WHERE PLT.MaCTDP = CTDP.MaCTDP AND PLT.TrangThai = N'Đã check-out') THEN N'Đã check-out'
                                ELSE N''
                            END AS [PhieuLuuTru]
                         FROM DATPHONG DP
                         JOIN KHACHANG KH ON DP.MaKH = KH.MaKH
                         JOIN CHITIETDATPHONG CTDP ON DP.MaDatPhong = CTDP.MaDatPhong
                         LEFT JOIN PHONG P ON CTDP.MaPhong = P.MaPhong
                         WHERE (KH.HoTen LIKE @tuKhoa OR KH.SDT LIKE @tuKhoa OR ISNULL(P.SoPhong, '') LIKE @tuKhoa)
                           AND (@trangThai IS NULL OR @trangThai = N'' OR @trangThai = N'Tất cả' OR DP.TrangThai = @trangThai)
                           AND (@loaiKhach = N'' OR @loaiKhach = N'Tất cả loại khách'
                                OR ISNULL(KH.LoaiKhach, N'Khách lẻ') = @loaiKhach)
                           AND (@locNgay = 0 OR (CTDP.NgayNhanDuKien >= @tuNgay AND CTDP.NgayNhanDuKien < @denNgay))
                           AND (@chiQuaHan = 0
                                OR (DP.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận') AND CTDP.NgayNhanDuKien < GETDATE())
                                OR (DP.TrangThai = N'Đã nhận phòng' AND CTDP.NgayTraDuKien < GETDATE()))
                         ORDER BY DP.MaDatPhong ASC";

                SqlParameter[] pars = {
                    new SqlParameter("@tuKhoa", "%" + tuKhoa + "%"),
                    new SqlParameter("@trangThai", trangThaiLoc),
                    new SqlParameter("@loaiKhach", loaiKhach),
                    new SqlParameter("@locNgay", locNgay ? 1 : 0),
                    new SqlParameter("@tuNgay", tuNgay),
                    new SqlParameter("@denNgay", denNgay),
                    new SqlParameter("@chiQuaHan", chiQuaHan ? 1 : 0)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, pars);
                dgvBooking.DataSource = dt;

                if (dgvBooking.Columns["MaDatPhong"] != null)
                {
                    dgvBooking.Columns["MaDatPhong"].Visible = true;
                    dgvBooking.Columns["MaDatPhong"].HeaderText = "Mã Đơn";
                    dgvBooking.Columns["MaDatPhong"].DisplayIndex = 0;
                    dgvBooking.Columns["MaDatPhong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvBooking.Columns["MaCTDP"] != null) dgvBooking.Columns["MaCTDP"].Visible = false;
                if (dgvBooking.Columns["MaKH"] != null) dgvBooking.Columns["MaKH"].Visible = false;
                if (dgvBooking.Columns["MaPhong"] != null) dgvBooking.Columns["MaPhong"].Visible = false;
                if (dgvBooking.Columns["MaLoaiPhong"] != null) dgvBooking.Columns["MaLoaiPhong"].Visible = false;
                if (dgvBooking.Columns["PhieuLuuTru"] != null) dgvBooking.Columns["PhieuLuuTru"].Visible = false;
                if (dgvBooking.Columns["Ngày Đặt"] != null) dgvBooking.Columns["Ngày Đặt"].Visible = false;

                if (dgvBooking.Columns["Tiền Cọc"] != null) dgvBooking.Columns["Tiền Cọc"].DefaultCellStyle.Format = "N0";
                if (dgvBooking.Columns["Đơn Giá"] != null) dgvBooking.Columns["Đơn Giá"].DefaultCellStyle.Format = "N0";

                string[] cotNgay = { "Ngày Đặt", "Nhận Dự Kiến", "Trả Dự Kiến" };
                foreach (string tenCot in cotNgay)
                {
                    if (dgvBooking.Columns[tenCot] != null)
                        dgvBooking.Columns[tenCot].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                CapNhatDoRongCotBooking(dgvBooking);
                CapNhatBangGiaVaPhongTrong();
                CapNhatDemTabBooking();
                dgvBooking.ClearSelection();
                if (dgvBooking.CurrentCell != null) dgvBooking.CurrentCell = null;
                selectedMaDatPhong = "";
                CapNhatTrangThaiNutDP();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách đặt phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void CapNhatDoRongCotBooking(DataGridView dgv)
        {
            (string Cot, int TrongSo)[] trongSo =
            {
                ("MaDatPhong", 65),
                ("Khách Hàng", 145),
                ("Số Điện Thoại", 110),
                ("Phòng", 64),
                ("Ngày Đặt", 93),
                ("Nhận Dự Kiến", 110),
                ("Trả Dự Kiến", 97),
                ("Đơn Giá", 83),
                ("Tiền Cọc", 83),
                ("Trạng Thái", 160)
            };
            foreach (var (cot, so) in trongSo)
            {
                if (dgv.Columns[cot] != null) dgv.Columns[cot].FillWeight = so;
            }
        }

        private void DgvBooking_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBooking.Rows[e.RowIndex];
                if (row.Cells["MaDatPhong"] != null && row.Cells["MaDatPhong"].Value != null)
                {
                    selectedMaDatPhong = row.Cells["MaDatPhong"].Value.ToString();
                    NapThongTinDatPhongLenForm(row);
                    CapNhatTrangThaiNutDP();
                }
            }
        }

        private void CbBookingTime_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (bookingDangDoiNgay) return;
            bookingDangDoiNgay = true;
            try
            {
                string moc = cbBookingTime.SelectedItem?.ToString() ?? "Tất cả thời gian";
                dtpBookingFrom.Enabled = moc != "Tất cả thời gian";
                dtpBookingTo.Enabled = moc != "Tất cả thời gian";

                switch (moc)
                {
                    case "Hôm nay":
                        dtpBookingFrom.Value = DateTime.Today;
                        dtpBookingTo.Value = DateTime.Today;
                        break;
                    case "Hôm qua":
                        dtpBookingFrom.Value = DateTime.Today.AddDays(-1);
                        dtpBookingTo.Value = DateTime.Today.AddDays(-1);
                        break;
                    case "7 ngày qua":
                        dtpBookingFrom.Value = DateTime.Today.AddDays(-6);
                        dtpBookingTo.Value = DateTime.Today;
                        break;
                    case "Tháng này":
                        dtpBookingFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                        dtpBookingTo.Value = DateTime.Today;
                        break;
                    case "Tháng trước":
                        DateTime thangTruoc = DateTime.Today.AddMonths(-1);
                        dtpBookingFrom.Value = new DateTime(thangTruoc.Year, thangTruoc.Month, 1);
                        dtpBookingTo.Value = new DateTime(thangTruoc.Year, thangTruoc.Month, DateTime.DaysInMonth(thangTruoc.Year, thangTruoc.Month));
                        break;
                }
            }
            finally
            {
                bookingDangDoiNgay = false;
            }
            LoadBookingDataGrid(txtBookingSearch.Text.Trim(), bookingTabFilter);
        }

        private void DtpBooking_ValueChanged(object? sender, EventArgs e)
        {
            if (bookingDangDoiNgay) return;
            if (cbBookingTime.SelectedItem?.ToString() != "Tùy chọn")
            {
                bookingDangDoiNgay = true;
                cbBookingTime.SelectedItem = "Tùy chọn";
                bookingDangDoiNgay = false;
            }
            LoadBookingDataGrid(txtBookingSearch.Text.Trim(), bookingTabFilter);
        }

        private (bool Loc, DateTime Tu, DateTime Den) LayBoLocNgayBooking()
        {
            if (cbBookingTime == null || dtpBookingFrom == null || dtpBookingTo == null)
                return (false, DateTime.Today, DateTime.Today.AddDays(1));

            if (cbBookingTime.SelectedItem?.ToString() == "Tất cả thời gian")
                return (false, DateTime.Today, DateTime.Today.AddDays(1));

            DateTime tu = dtpBookingFrom.Value.Date;
            DateTime den = dtpBookingTo.Value.Date;
            if (den < tu) (tu, den) = (den, tu);
            return (true, tu, den.AddDays(1));
        }

        private void DgvBooking_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string cot = dgvBooking.Columns[e.ColumnIndex].Name;
            if (cot != "Nhận Dự Kiến" && cot != "Trả Dự Kiến") return;

            DataGridViewRow row = dgvBooking.Rows[e.RowIndex];
            string trangThai = row.Cells["Trạng Thái"].Value?.ToString() ?? "";
            if (!(row.Cells[cot].Value is DateTime moc)) return;

            bool quaHan = cot == "Nhận Dự Kiến"
                ? (trangThai == "Chờ xác nhận" || trangThai == "Đã xác nhận") && moc < DateTime.Now
                : trangThai == "Đã nhận phòng" && moc < DateTime.Now;

            if (quaHan)
            {
                e.CellStyle.ForeColor = UITheme.Danger;
                e.CellStyle.SelectionForeColor = UITheme.Danger;
            }
        }

        private void BtnBookingExtend_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMaDatPhong))
            {
                MessageBox.Show("Vui lòng chọn đơn đặt phòng cần gia hạn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvBooking.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng bấm chọn lại một dòng đơn đặt phòng trong bảng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvBooking.SelectedRows[0];
            string phieuLuuTru = row.Cells["PhieuLuuTru"].Value?.ToString() ?? "";
            if (phieuLuuTru != "Đang lưu trú")
            {
                MessageBox.Show("Chỉ gia hạn được phòng đang có khách lưu trú.\n" +
                                "Đơn chưa nhận phòng thì dùng nút Sửa để đổi ngày trả dự kiến.",
                    "Chưa thể gia hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maPhong = row.Cells["MaPhong"].Value?.ToString() ?? "";
            string soPhong = row.Cells["Phòng"].Value?.ToString() ?? "";

            using (FrmGiaHanPhong frm = new FrmGiaHanPhong(maPhong, soPhong))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadBookingDataGrid(txtBookingSearch.Text.Trim(), bookingTabFilter);
                }
            }
        }

        private void BtnBookingDetail_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMaDatPhong))
            {
                MessageBox.Show("Vui lòng chọn đơn đặt phòng cần xem chi tiết!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maDatPhong = Convert.ToInt32(selectedMaDatPhong);
            using (FrmChiTietDatPhong frm = new FrmChiTietDatPhong(maDatPhong))
            {
                frm.ShowDialog(this);
            }
        }

        private void BtnBookingPrintSlip_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMaDatPhong))
            {
                MessageBox.Show("Vui lòng chọn đơn đặt phòng cần in phiếu lưu trú!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maDatPhong = Convert.ToInt32(selectedMaDatPhong);
            new CheckInSlipPrinter(maDatPhong).Print();
        }

        private void BtnBookingEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMaDatPhong))
            {
                MessageBox.Show("Vui lòng chọn đơn đặt phòng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvBooking.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng bấm chọn lại một dòng đơn đặt phòng trong bảng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow row = dgvBooking.SelectedRows[0];
            string trangThai = row.Cells["Trạng Thái"].Value.ToString();
            if (trangThai == "Đã nhận phòng" || trangThai == "Hoàn thành")
            {
                MessageBox.Show($"Không thể sửa đơn đặt phòng đang ở trạng thái '{trangThai}'!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int maDatPhong = Convert.ToInt32(selectedMaDatPhong);
            FrmThemDatPhong frm = new FrmThemDatPhong(maDatPhong);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadBookingDataGrid(txtBookingSearch.Text.Trim(), bookingTabFilter);
            }
        }

        private void BtnBookingDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMaDatPhong))
            {
                MessageBox.Show("Vui lòng chọn đơn đặt phòng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvBooking.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng bấm chọn lại một dòng đơn đặt phòng trong bảng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow row = dgvBooking.SelectedRows[0];
            string trangThai = row.Cells["Trạng Thái"].Value.ToString();
            if (trangThai == "Đã nhận phòng" || trangThai == "Hoàn thành")
            {
                MessageBox.Show("Không thể xóa đơn đặt phòng đã hoàn tất nhận phòng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataTable dtPhieu = DatabaseHelper.ExecuteQuery(
                @"SELECT COUNT(*) AS SoPhieuLuuTru FROM PHIEULUUTRU PLT
                  JOIN CHITIETDATPHONG CT ON CT.MaCTDP = PLT.MaCTDP
                  WHERE CT.MaDatPhong = @MaDatPhong",
                new SqlParameter[] { new SqlParameter("@MaDatPhong", selectedMaDatPhong) });
            if (Convert.ToInt32(dtPhieu.Rows[0][0]) > 0)
            {
                MessageBox.Show("Đơn này đã có phiếu lưu trú (bằng chứng doanh thu), không thể xóa vĩnh viễn.\n" +
                                "Hãy dùng chức năng Hủy đơn hoặc No-show để giữ lịch sử.",
                    "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa vĩnh viễn đơn đặt phòng này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    int maNVXoa = GetCurrentMaNV();
                    DatabaseHelper.ExecuteInTransaction((conn, tran) =>
                    {
                        using (SqlCommand cmdPhong = DatabaseHelper.CreateCommand(conn, tran,
                            @"UPDATE PHONG SET TrangThai = N'Trống'
                              WHERE TrangThai = N'Đã đặt'
                                AND MaPhong IN (SELECT CT.MaPhong
                                                FROM CHITIETDATPHONG CT
                                                WHERE CT.MaDatPhong = @MaDatPhong)
                                AND NOT EXISTS (SELECT 1
                                                FROM CHITIETDATPHONG CT2
                                                JOIN DATPHONG DP2 ON DP2.MaDatPhong = CT2.MaDatPhong
                                                WHERE CT2.MaPhong = PHONG.MaPhong
                                                  AND DP2.MaDatPhong <> @MaDatPhong
                                                  AND DP2.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')
                                                  AND CT2.NgayTraDuKien > GETDATE())",
                            new SqlParameter[] { new SqlParameter("@MaDatPhong", selectedMaDatPhong) }))
                        {
                            cmdPhong.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdXoa = DatabaseHelper.CreateCommand(conn, tran,
                            "DELETE FROM DATPHONG WHERE MaDatPhong = @MaDatPhong",
                            new SqlParameter[] { new SqlParameter("@MaDatPhong", selectedMaDatPhong) }))
                        {
                            cmdXoa.ExecuteNonQuery();
                        }
                    });

                    AuditLog.Ghi("Xóa đặt phòng", $"Xóa vĩnh viễn đơn đặt phòng MaDatPhong={selectedMaDatPhong} do MaNV={maNVXoa}");

                    MessageBox.Show("Đã xóa đơn đặt phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBookingDataGrid(txtBookingSearch.Text.Trim(), bookingTabFilter);
                    selectedMaDatPhong = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa đặt phòng: " + ModuleHelper.MoLoi(ex), "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnBookingCheckIn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMaDatPhong))
            {
                MessageBox.Show("Vui lòng chọn đơn đặt phòng cần nhận!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvBooking.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng bấm chọn lại một dòng đơn đặt phòng trong bảng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow row = dgvBooking.SelectedRows[0];
            string trangThai = row.Cells["Trạng Thái"].Value.ToString();
            string phieuLuuTru = row.Cells["PhieuLuuTru"].Value?.ToString() ?? "";

            if (!string.IsNullOrEmpty(phieuLuuTru))
            {
                MessageBox.Show("Phòng này đã có phiếu lưu trú, không thể nhận phòng lại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (trangThai == "Đã hủy" || trangThai == "Hoàn thành" || trangThai == "No-show")
            {
                MessageBox.Show($"Không thể nhận phòng cho đơn đang ở trạng thái '{trangThai}'!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maCTDP = Convert.ToInt32(row.Cells["MaCTDP"].Value);

            using (FrmCheckIn frm = new FrmCheckIn(int.Parse(selectedMaDatPhong), maCTDP))
            {
                frm.ShowDialog(this);
            }
            LoadBookingDataGrid(txtBookingSearch.Text.Trim(), bookingTabFilter);
        }

        private void BtnBookingCancel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMaDatPhong))
            {
                MessageBox.Show("Vui lòng chọn đơn đặt phòng cần hủy!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvBooking.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng bấm chọn lại một dòng đơn đặt phòng trong bảng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow row = dgvBooking.SelectedRows[0];
            string trangThai = row.Cells["Trạng Thái"].Value.ToString();
            if (trangThai != "Chờ xác nhận" && trangThai != "Đã xác nhận")
            {
                MessageBox.Show($"Chỉ hủy được đơn đang ở trạng thái 'Chờ xác nhận' hoặc 'Đã xác nhận' (hiện tại: '{trangThai}')!",
                    "Không thể hủy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn hủy lịch đặt phòng này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int maDatPhongHuy = int.Parse(selectedMaDatPhong);

                    DatabaseHelper.ExecuteInTransaction((conn, tran) =>
                    {
                        using (SqlCommand cmdHuy = DatabaseHelper.CreateCommand(conn, tran,
                            @"UPDATE DATPHONG SET TrangThai = N'Đã hủy'
                              WHERE MaDatPhong = @MaDatPhong
                                AND TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')",
                            new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhongHuy) }))
                        {
                            if (cmdHuy.ExecuteNonQuery() != 1)
                                throw new Exception("Đơn đặt phòng vừa bị thay đổi trạng thái (đã nhận phòng/hoàn thành/hủy), không thể hủy. Hãy tải lại danh sách!");
                        }

                        using (SqlCommand cmdRelease = DatabaseHelper.CreateCommand(conn, tran,
                            @"UPDATE PHONG SET TrangThai = N'Trống' 
                              WHERE TrangThai = N'Đã đặt' 
                                AND MaPhong IN (SELECT MaPhong FROM CHITIETDATPHONG 
                                                  WHERE MaDatPhong = @MaDatPhong AND MaPhong IS NOT NULL)
                                AND NOT EXISTS (SELECT 1
                                                FROM CHITIETDATPHONG CT2
                                                JOIN DATPHONG DP2 ON DP2.MaDatPhong = CT2.MaDatPhong
                                                WHERE CT2.MaPhong = PHONG.MaPhong
                                                  AND DP2.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')
                                                  AND CT2.NgayTraDuKien > GETDATE())",
                            new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhongHuy) }))
                        {
                            cmdRelease.ExecuteNonQuery();
                        }
                    });

                    MessageBox.Show("Đã hủy lịch đặt phòng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    AuditLog.Ghi("Hủy đặt phòng", $"Hủy đơn đặt phòng #{maDatPhongHuy} và giải phóng phòng đã giữ.");
                    LoadBookingDataGrid(txtBookingSearch.Text.Trim(), bookingTabFilter);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hủy phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnBookingNoShow_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMaDatPhong))
            {
                MessageBox.Show("Vui lòng chọn đơn đặt phòng cần đánh dấu No-show!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvBooking.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng bấm chọn lại một dòng đơn đặt phòng trong bảng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow row = dgvBooking.SelectedRows[0];
            string trangThai = row.Cells["Trạng Thái"].Value.ToString();
            if (trangThai != "Chờ xác nhận" && trangThai != "Đã xác nhận")
            {
                MessageBox.Show($"Chỉ đánh dấu No-show cho đơn đang chờ nhận phòng (hiện tại: '{trangThai}')!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime nhanDuKien = Convert.ToDateTime(row.Cells["Nhận Dự Kiến"].Value);
            if (DateTime.Now < nhanDuKien)
            {
                MessageBox.Show($"Chưa quá giờ nhận dự kiến ({nhanDuKien:dd/MM/yyyy HH:mm}). Chưa thể đánh dấu No-show!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Xác nhận khách KHÔNG đến (No-show)?\nCác phòng đã giữ sẽ được giải phóng về 'Trống' (trừ phòng còn đơn đặt trước khác giữ chỗ).",
                "Xác nhận No-show", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                int maDatPhong = int.Parse(selectedMaDatPhong);
                DatabaseHelper.ExecuteInTransaction((conn, tran) =>
                {
                    using (SqlCommand cmdNS = DatabaseHelper.CreateCommand(conn, tran,
                        @"UPDATE DATPHONG SET TrangThai = N'No-show'
                          WHERE MaDatPhong = @MaDatPhong
                            AND TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')",
                        new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) }))
                    {
                        if (cmdNS.ExecuteNonQuery() != 1)
                            throw new Exception("Đơn đặt phòng vừa bị thay đổi trạng thái, không thể đánh dấu No-show. Hãy tải lại danh sách!");
                    }

                    using (SqlCommand cmdRelease = DatabaseHelper.CreateCommand(conn, tran,
                        @"UPDATE PHONG SET TrangThai = N'Trống' 
                          WHERE TrangThai = N'Đã đặt' 
                            AND MaPhong IN (SELECT MaPhong FROM CHITIETDATPHONG 
                                              WHERE MaDatPhong = @MaDatPhong AND MaPhong IS NOT NULL)
                            AND NOT EXISTS (SELECT 1
                                            FROM CHITIETDATPHONG CT2
                                            JOIN DATPHONG DP2 ON DP2.MaDatPhong = CT2.MaDatPhong
                                            WHERE CT2.MaPhong = PHONG.MaPhong
                                              AND DP2.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')
                                              AND CT2.NgayTraDuKien > GETDATE())",
                        new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) }))
                    {
                        cmdRelease.ExecuteNonQuery();
                    }
                });

                DataTable dtKetQua = DatabaseHelper.ExecuteQuery(
                    @"SELECT DISTINCT P.SoPhong, P.TrangThai,
                             (SELECT TOP 1 DP2.MaDatPhong
                                FROM CHITIETDATPHONG CT2
                                JOIN DATPHONG DP2 ON DP2.MaDatPhong = CT2.MaDatPhong
                               WHERE CT2.MaPhong = P.MaPhong
                                 AND DP2.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')
                                 AND CT2.NgayTraDuKien > GETDATE()
                               ORDER BY CT2.NgayNhanDuKien) AS MaDonGiu,
                             (SELECT TOP 1 CT2.NgayNhanDuKien
                                FROM CHITIETDATPHONG CT2
                                JOIN DATPHONG DP2 ON DP2.MaDatPhong = CT2.MaDatPhong
                               WHERE CT2.MaPhong = P.MaPhong
                                 AND DP2.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')
                                 AND CT2.NgayTraDuKien > GETDATE()
                               ORDER BY CT2.NgayNhanDuKien) AS NgayNhanGiu
                      FROM PHONG P
                      JOIN CHITIETDATPHONG CT ON CT.MaPhong = P.MaPhong
                      WHERE CT.MaDatPhong = @MaDatPhong
                      ORDER BY P.SoPhong",
                    new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) });

                List<string> ketQuaPhong = new List<string>();
                foreach (DataRow r in dtKetQua.Rows)
                {
                    string soPhong = r["SoPhong"].ToString();
                    string ttPhong = r["TrangThai"].ToString();
                    if (r["MaDonGiu"] != DBNull.Value)
                    {
                        int maDonGiu = Convert.ToInt32(r["MaDonGiu"]);
                        DateTime ngayNhanGiu = Convert.ToDateTime(r["NgayNhanGiu"]);
                        ketQuaPhong.Add($"• Phòng {soPhong}: vẫn 'Đã đặt' vì còn đơn #{maDonGiu} giữ chỗ (nhận {ngayNhanGiu:dd/MM HH:mm}).");
                    }
                    else if (ttPhong == "Trống")
                    {
                        ketQuaPhong.Add($"• Phòng {soPhong}: đã giải phóng về 'Trống'.");
                    }
                    else
                    {
                        ketQuaPhong.Add($"• Phòng {soPhong}: đang ở trạng thái '{ttPhong}'.");
                    }
                }

                MessageBox.Show($"Đã đánh dấu No-show cho đơn #{maDatPhong}.\n\n" + string.Join("\n", ketQuaPhong),
                    "No-show", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AuditLog.Ghi("No-show", $"Đơn #{maDatPhong} No-show. " + string.Join(" ", ketQuaPhong).Replace("• ", ""));
                LoadBookingDataGrid(txtBookingSearch.Text.Trim(), bookingTabFilter);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đánh dấu No-show: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBookingCheckoutAll_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMaDatPhong))
            {
                MessageBox.Show("Vui lòng chọn đơn đặt phòng cần thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvBooking.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng bấm chọn lại một dòng đơn đặt phòng trong bảng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataGridViewRow row = dgvBooking.SelectedRows[0];
            string trangThai = row.Cells["Trạng Thái"].Value.ToString();
            if (trangThai == "Đã hủy" || trangThai == "Hoàn thành" || trangThai == "No-show")
            {
                MessageBox.Show($"Đơn đang ở trạng thái '{trangThai}' nên không thể thanh toán gộp!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maDatPhong = int.Parse(selectedMaDatPhong);

            try
            {
                DataTable dtDem = DatabaseHelper.ExecuteQuery(
                    @"SELECT COUNT(*) AS SoPhieu
                      FROM PHIEULUUTRU PLT
                      JOIN CHITIETDATPHONG CT ON CT.MaCTDP = PLT.MaCTDP
                      WHERE CT.MaDatPhong = @MaDatPhong AND PLT.TrangThai = N'Đang lưu trú'",
                    new SqlParameter[] { new SqlParameter("@MaDatPhong", maDatPhong) });
                int soPhieu = dtDem.Rows.Count > 0 ? Convert.ToInt32(dtDem.Rows[0]["SoPhieu"]) : 0;

                if (soPhieu == 0)
                {
                    MessageBox.Show("Đơn này không có phiếu lưu trú nào đang hoạt động để thanh toán.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (soPhieu < 2)
                {
                    MessageBox.Show("Đơn này chỉ còn " + soPhieu + " phòng đang lưu trú — không cần gộp, hãy thanh toán từng phòng ở tab Thanh toán.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                LoadPaymentManagementView("", maDatPhong);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thanh toán gộp: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatBangGiaVaPhongTrong()
        {
        }

        private void HienThiBangGiaChiTiet()
        {
            using (Form frm = new Form())
            {
                frm.Text = "Bảng giá phòng & Tình trạng phòng thực tế";
                frm.ClientSize = new Size(1300, 480);
                frm.MinimumSize = new Size(1100, 420);
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.FormBorderStyle = FormBorderStyle.Sizable;
                frm.MaximizeBox = true;
                frm.MinimizeBox = false;
                frm.BackColor = Color.White;

                Panel pnlH = UITheme.CreateDialogHeader(
                    "BẢNG GIÁ NIÊM YẾT - TÌNH TRẠNG PHÒNG THỰC TẾ",
                    "Đơn giá niêm yết theo ngày, sức chứa tối đa và số phòng trống cập nhật thời gian thực",
                    1200,
                    70
                );

                DataGridView dgvGia = new DataGridView()
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = false,
                    RowHeadersVisible = false,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None,
                    CellBorderStyle = DataGridViewCellBorderStyle.Single,
                    GridColor = Color.FromArgb(226, 232, 240),
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false,
                    EnableHeadersVisualStyles = false,
                    AutoGenerateColumns = false,
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular)
                };
                UITheme.BatDoubleBuffered(dgvGia);
                dgvGia.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                dgvGia.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                dgvGia.ColumnHeadersHeight = 46;
                dgvGia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                dgvGia.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
                dgvGia.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
                dgvGia.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
                dgvGia.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
                dgvGia.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                dgvGia.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvGia.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 4, 8, 4);

                dgvGia.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "colHangPhong",
                    HeaderText = "Hạng Phòng",
                    Width = 140,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Alignment = DataGridViewContentAlignment.MiddleLeft,
                        Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                        ForeColor = Color.FromArgb(15, 23, 42),
                        Padding = new Padding(12, 4, 12, 4),
                        WrapMode = DataGridViewTriState.False
                    }
                });

                dgvGia.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "colSucChua",
                    HeaderText = "Sức Chứa",
                    Width = 130,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Alignment = DataGridViewContentAlignment.MiddleCenter,
                        Padding = new Padding(8, 4, 8, 4),
                        WrapMode = DataGridViewTriState.False
                    }
                });

                dgvGia.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "colDonGia",
                    HeaderText = "Đơn Giá Ngày",
                    Width = 190,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Alignment = DataGridViewContentAlignment.MiddleRight,
                        Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                        ForeColor = UITheme.Forest,
                        Padding = new Padding(8, 4, 12, 4),
                        WrapMode = DataGridViewTriState.True
                    }
                });

                dgvGia.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "colTinhTrang",
                    HeaderText = "Tình Trạng",
                    Width = 230,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Alignment = DataGridViewContentAlignment.MiddleCenter,
                        Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                        Padding = new Padding(8, 4, 8, 4),
                        WrapMode = DataGridViewTriState.True
                    }
                });

                dgvGia.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "colTongSo",
                    HeaderText = "Tổng Số Phòng",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Alignment = DataGridViewContentAlignment.MiddleCenter,
                        Padding = new Padding(8, 4, 8, 4),
                        WrapMode = DataGridViewTriState.False
                    }
                });

                dgvGia.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "colTienNghi",
                    HeaderText = "Tiện Nghi & Đặc Điểm",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    MinimumWidth = 280,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Alignment = DataGridViewContentAlignment.MiddleLeft,
                        Padding = new Padding(12, 4, 12, 4),
                        WrapMode = DataGridViewTriState.True
                    }
                });

                string sql = @"SELECT 
                                LP.MaLoaiPhong,
                                LP.TenLoaiPhong,
                                LP.GiaTheoNgay,
                                LP.SoNguoiToiDa,
                                COUNT(CASE WHEN P.TrangThai = N'Trống' THEN 1 END) AS PhongTrong,
                                COUNT(P.MaPhong) AS TongPhong,
                                ISNULL(LP.MoTa, N'') AS MoTa
                               FROM LOAIPHONG LP
                               LEFT JOIN PHONG P ON LP.MaLoaiPhong = P.MaLoaiPhong
                               GROUP BY LP.MaLoaiPhong, LP.TenLoaiPhong, LP.GiaTheoNgay, LP.SoNguoiToiDa, LP.MoTa
                               ORDER BY LP.GiaTheoNgay ASC";
                DataTable dtRaw = DatabaseHelper.ExecuteQuery(sql);

                foreach (DataRow r in dtRaw.Rows)
                {
                    string tenLP = r["TenLoaiPhong"].ToString();
                    decimal gia = Convert.ToDecimal(r["GiaTheoNgay"]);
                    int toiDa = Convert.ToInt32(r["SoNguoiToiDa"]);
                    int phongTrong = Convert.ToInt32(r["PhongTrong"]);
                    int tongPhong = Convert.ToInt32(r["TongPhong"]);
                    string moTa = r["MoTa"].ToString();

                    string sucChuaStr = $"{toiDa} người lớn";
                    string giaStr = $"{gia:N0} đ/ngày";
                    string trangThaiStr = phongTrong > 0 ? $"✓ Còn {phongTrong}/{tongPhong} phòng trống" : $"✕ Hết phòng ({tongPhong}/{tongPhong})";
                    string tongPhongStr = $"{tongPhong} phòng";

                    int rIdx = dgvGia.Rows.Add(tenLP, sucChuaStr, giaStr, trangThaiStr, tongPhongStr, moTa);
                    DataGridViewRow row = dgvGia.Rows[rIdx];

                    DataGridViewCell cellTT = row.Cells["colTinhTrang"];
                    if (phongTrong > 0)
                    {
                        cellTT.Style.ForeColor = Color.FromArgb(21, 128, 61);
                        cellTT.Style.BackColor = Color.FromArgb(220, 252, 231);
                        cellTT.Style.SelectionForeColor = Color.FromArgb(21, 128, 61);
                        cellTT.Style.SelectionBackColor = Color.FromArgb(187, 247, 208);
                    }
                    else
                    {
                        cellTT.Style.ForeColor = Color.FromArgb(185, 28, 28);
                        cellTT.Style.BackColor = Color.FromArgb(254, 226, 226);
                        cellTT.Style.SelectionForeColor = Color.FromArgb(185, 28, 28);
                        cellTT.Style.SelectionBackColor = Color.FromArgb(254, 205, 211);
                    }
                }

                Panel pnlBodyGrid = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(20, 12, 20, 12), BackColor = Color.White };
                pnlBodyGrid.Controls.Add(dgvGia);

                Panel pnlFoot = new Panel() { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(20, 8, 20, 8), BackColor = Color.FromArgb(248, 250, 252) };
                Button btnDong = new Button()
                {
                    Text = "Đóng",
                    Dock = DockStyle.Right,
                    Width = 110,
                    BackColor = Color.FromArgb(71, 85, 105),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnDong.FlatAppearance.BorderSize = 0;
                btnDong.Click += (s, e) => frm.Close();

                Label lblNote = new Label()
                {
                    Text = "💡 Dữ liệu số lượng phòng trống được cập nhật theo thời gian thực từ hệ thống buồng phòng.",
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                };
                pnlFoot.Controls.Add(lblNote);
                pnlFoot.Controls.Add(btnDong);

                frm.Controls.Add(pnlBodyGrid);
                frm.Controls.Add(pnlFoot);
                frm.Controls.Add(pnlH);

                frm.Shown += (s, e) =>
                {
                    dgvGia.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
                    dgvGia.ClearSelection();
                };

                frm.ShowDialog();
            }
        }
    }
}
