using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmCongNo : UserControl
    {
        private const int ChieuCaoTieuDeThuTien = 36;
        private const int ChieuCaoNhapLieu = 76;
        private const int ChieuCaoNutThu = 46;
        private const int ChieuCaoTheToiThieu = 280;
        private bool dangBoTriThuTien;

        private Guna.UI2.WinForms.Guna2ComboBox cbLocTuoiNo;
        private Label lblTongTienHD;
        private Label lblDaThuHD;
        private Label lblNgayLapHoaDon;
        private Label capConLai;
        private TableLayoutPanel tlpTienTomTat;
        private BangThongTinCongNo tblThongTinCongNo;

        public FrmCongNo()
        {
            InitializeComponent();
        }

        private void FrmCongNo_Load(object sender, EventArgs e)
        {
            if (cbPhuongThuc.SelectedIndex < 0) cbPhuongThuc.SelectedIndex = 0;
            TaoBoLocTuoiNo();
            CauHinhLuoi();
            CauHinhGiaoDienChiTietThuTien();
            LoadCongNo();
            BeginInvoke(new Action(CanChinhDoRongCot));
        }

        private void CauHinhLuoi()
        {
            UITheme.ApplyModernGrid(dgvCongNo);
            dgvCongNo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCongNo.RowTemplate.Height = 38;
            dgvCongNo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCongNo.ColumnHeadersHeight = 42;
            dgvCongNo.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvCongNo.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvCongNo.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCongNo.ColumnHeadersDefaultCellStyle.Padding = new Padding(2, 0, 2, 0);

            dgvCongNo.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvCongNo.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            dgvCongNo.AlternatingRowsDefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvCongNo.AlternatingRowsDefaultCellStyle.Padding = new Padding(4, 2, 4, 2);

            dgvCongNo.ColumnHeadersDefaultCellStyle.SelectionBackColor = UITheme.GridHeaderBg;
            dgvCongNo.ColumnHeadersDefaultCellStyle.SelectionForeColor = UITheme.GridHeaderText;
            dgvCongNo.ScrollBars = ScrollBars.Vertical;
            dgvCongNo.Resize += (s, e) => CanChinhDoRongCot();
        }

        private void CanChinhDoRongCot()
        {
            if (dgvCongNo.Columns.Count == 0) return;
            dgvCongNo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            (string Ten, int ToiThieu)[] cotCanChia =
            {
                ("Số HĐ", 78),
                ("Phòng", 82),
                ("Khách hàng", 200),
                ("Còn lại", 118),
                ("Quá hạn", 118)
            };

            int tongToiThieu = 0;
            foreach (var cot in cotCanChia) tongToiThieu += cot.ToiThieu;

            int conTrong = Math.Max(0, dgvCongNo.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - tongToiThieu - 2);
            int chiaDeu = conTrong / cotCanChia.Length;
            int duLe = conTrong % cotCanChia.Length;

            for (int i = 0; i < cotCanChia.Length; i++)
            {
                if (dgvCongNo.Columns[cotCanChia[i].Ten] is not DataGridViewColumn cot) continue;
                if (cot.MinimumWidth != cotCanChia[i].ToiThieu) cot.MinimumWidth = cotCanChia[i].ToiThieu;
                cot.Width = cotCanChia[i].ToiThieu + chiaDeu + (i < duLe ? 1 : 0);
            }
        }

        private void TaoBoLocTuoiNo()
        {
            Label lblNhan = new Label()
            {
                Text = "Tuổi nợ:",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = UITheme.TextMuted,
                BackColor = Color.White,
                Margin = new Padding(0, 8, 8, 0)
            };

            cbLocTuoiNo = UITheme.CreateFilterComboBox(260, 40);
            cbLocTuoiNo.Items.AddRange(new object[]
            {
                "Tất cả tuổi nợ",
                $"Trong hạn (<= {CongNoRules.SoNgayHanThanhToan} ngày)",
                "Quá hạn 1–30 ngày",
                "Quá hạn 31–60 ngày",
                "Quá hạn trên 60 ngày"
            });
            cbLocTuoiNo.SelectedIndex = 0;
            UITheme.AutoFitDropDownWidth(cbLocTuoiNo);
            cbLocTuoiNo.Margin = new Padding(0, 0, 8, 0);
            flowLocTuoiNo.Controls.Add(lblNhan);
            flowLocTuoiNo.Controls.Add(cbLocTuoiNo);

            Guna.UI2.WinForms.Guna2Button btnInGiayNo = TaoNut("In giấy nợ", UITheme.Amber, 8);
            btnInGiayNo.Margin = new Padding(12, 0, 8, 0);
            btnInGiayNo.Click += BtnInGiayNo_Click;
            flowLocTuoiNo.Controls.Add(btnInGiayNo);

            Guna.UI2.WinForms.Guna2Button btnInBaoCao = TaoNut("In báo cáo nợ", UITheme.Teal, 8);
            btnInBaoCao.Click += BtnInBaoCao_Click;
            flowLocTuoiNo.Controls.Add(btnInBaoCao);

            Guna.UI2.WinForms.Guna2Button btnXuatBaoCao = TaoNut("Xuất báo cáo", UITheme.Slate, 8);
            btnXuatBaoCao.Click += BtnXuatBaoCao_Click;
            flowLocTuoiNo.Controls.Add(btnXuatBaoCao);

            Guna.UI2.WinForms.Guna2Button btnNapLai = TaoNut("Nạp lại", UITheme.Slate, 0);
            btnNapLai.Click += BtnNapLai_Click;
            flowLocTuoiNo.Controls.Add(btnNapLai);

            cbLocTuoiNo.SelectedIndexChanged += (s, e) => ApDungLocTuoiNo();
        }

        private Guna.UI2.WinForms.Guna2Button TaoNut(string text, Color mau, int lePhai)
        {
            var btn = new Guna.UI2.WinForms.Guna2Button
            {
                Text = text,
                FillColor = mau,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                BorderRadius = 0,
                Height = 38,
                Padding = new Padding(6, 0, 6, 0),
                Margin = new Padding(0, 0, lePhai, 0),
                Cursor = Cursors.Hand,
                Animated = true
            };
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                btn.Width = (int)Math.Ceiling(g.MeasureString(text, btn.Font).Width) + 50;
            btn.HoverState.FillColor = ControlPaint.Light(mau, 0.15f);
            return btn;
        }

        private void LoadCongNo()
        {
            try
            {
                string query = $@"
                    SELECT X.MaHoaDon,
                           X.[Số HĐ],
                           X.[Phòng],
                           X.[Khách hàng],
                           X.[Điện thoại],
                           X.CCCD,
                           X.LoaiKhach,
                           X.TenDoanhNghiep,
                           X.MaSoThue,
                           X.DiaChiDoanhNghiep,
                           X.[Ngày lập],
                           X.[Tổng thanh toán],
                           X.[Đã thu],
                           X.[Còn lại],
                           X.[Hạn thanh toán],
                           X.SoNgayQuaHan,
                           X.[Quá hạn],
                           X.[Trạng thái],
                           X.NgayLap
                    FROM (
                        SELECT H.MaHoaDon,
                               (SELECT COUNT(*) FROM HOADON H2
                                 WHERE CAST(H2.NgayLap AS DATE) = CAST(H.NgayLap AS DATE)
                                   AND H2.MaHoaDon <= H.MaHoaDon) AS [Số HĐ],
                               (SELECT STRING_AGG(P.SoPhong, ', ')
                                  FROM HOADON_CHITIET HC
                                  JOIN PHIEULUUTRU PLT ON HC.MaPhieuLuuTru = PLT.MaPhieuLuuTru
                                  JOIN PHONG P ON PLT.MaPhong = P.MaPhong
                                 WHERE HC.MaHoaDon = H.MaHoaDon) AS [Phòng],
                               ISNULL(
                                   (SELECT TOP 1 KH.HoTen
                                      FROM HOADON_CHITIET HC
                                      JOIN PHIEULUUTRU PLT ON HC.MaPhieuLuuTru = PLT.MaPhieuLuuTru
                                      JOIN KHACHLUUTRU KLT ON PLT.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                      JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH
                                     WHERE HC.MaHoaDon = H.MaHoaDon),
                                   (SELECT TOP 1 KH2.HoTen
                                      FROM DATPHONG DP
                                      JOIN KHACHANG KH2 ON DP.MaKH = KH2.MaKH
                                     WHERE DP.MaDatPhong = H.MaDatPhong)
                               ) AS [Khách hàng],
                               ISNULL(
                                   (SELECT TOP 1 KH.SDT
                                      FROM HOADON_CHITIET HC
                                      JOIN PHIEULUUTRU PLT ON HC.MaPhieuLuuTru = PLT.MaPhieuLuuTru
                                      JOIN KHACHLUUTRU KLT ON PLT.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                      JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH
                                     WHERE HC.MaHoaDon = H.MaHoaDon),
                                   (SELECT TOP 1 KH2.SDT
                                      FROM DATPHONG DP
                                      JOIN KHACHANG KH2 ON DP.MaKH = KH2.MaKH
                                     WHERE DP.MaDatPhong = H.MaDatPhong)
                               ) AS [Điện thoại],
                               ISNULL(
                                   (SELECT TOP 1 KH.CCCD
                                      FROM HOADON_CHITIET HC
                                      JOIN PHIEULUUTRU PLT ON HC.MaPhieuLuuTru = PLT.MaPhieuLuuTru
                                      JOIN KHACHLUUTRU KLT ON PLT.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                      JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH
                                     WHERE HC.MaHoaDon = H.MaHoaDon),
                                   (SELECT TOP 1 KH2.CCCD
                                      FROM DATPHONG DP
                                      JOIN KHACHANG KH2 ON DP.MaKH = KH2.MaKH
                                     WHERE DP.MaDatPhong = H.MaDatPhong)
                               ) AS CCCD,
                               ISNULL(
                                   (SELECT TOP 1 KH.LoaiKhach
                                      FROM HOADON_CHITIET HC
                                      JOIN PHIEULUUTRU PLT ON HC.MaPhieuLuuTru = PLT.MaPhieuLuuTru
                                      JOIN KHACHLUUTRU KLT ON PLT.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                      JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH
                                     WHERE HC.MaHoaDon = H.MaHoaDon),
                                   (SELECT TOP 1 KH2.LoaiKhach
                                      FROM DATPHONG DP
                                      JOIN KHACHANG KH2 ON DP.MaKH = KH2.MaKH
                                     WHERE DP.MaDatPhong = H.MaDatPhong)
                               ) AS LoaiKhach,
                               ISNULL(
                                   (SELECT TOP 1 KH.TenDoanhNghiep
                                      FROM HOADON_CHITIET HC
                                      JOIN PHIEULUUTRU PLT ON HC.MaPhieuLuuTru = PLT.MaPhieuLuuTru
                                      JOIN KHACHLUUTRU KLT ON PLT.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                      JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH
                                     WHERE HC.MaHoaDon = H.MaHoaDon),
                                   (SELECT TOP 1 KH2.TenDoanhNghiep
                                      FROM DATPHONG DP
                                      JOIN KHACHANG KH2 ON DP.MaKH = KH2.MaKH
                                     WHERE DP.MaDatPhong = H.MaDatPhong)
                               ) AS TenDoanhNghiep,
                               ISNULL(
                                   (SELECT TOP 1 KH.MaSoThue
                                      FROM HOADON_CHITIET HC
                                      JOIN PHIEULUUTRU PLT ON HC.MaPhieuLuuTru = PLT.MaPhieuLuuTru
                                      JOIN KHACHLUUTRU KLT ON PLT.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                      JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH
                                     WHERE HC.MaHoaDon = H.MaHoaDon),
                                   (SELECT TOP 1 KH2.MaSoThue
                                      FROM DATPHONG DP
                                      JOIN KHACHANG KH2 ON DP.MaKH = KH2.MaKH
                                     WHERE DP.MaDatPhong = H.MaDatPhong)
                               ) AS MaSoThue,
                               ISNULL(
                                   (SELECT TOP 1 KH.DiaChiDoanhNghiep
                                      FROM HOADON_CHITIET HC
                                      JOIN PHIEULUUTRU PLT ON HC.MaPhieuLuuTru = PLT.MaPhieuLuuTru
                                      JOIN KHACHLUUTRU KLT ON PLT.MaPhieuLuuTru = KLT.MaPhieuLuuTru AND KLT.LaNguoiDaiDien = 1
                                      JOIN KHACHANG KH ON KLT.MaKH = KH.MaKH
                                     WHERE HC.MaHoaDon = H.MaHoaDon),
                                   (SELECT TOP 1 KH2.DiaChiDoanhNghiep
                                      FROM DATPHONG DP
                                      JOIN KHACHANG KH2 ON DP.MaKH = KH2.MaKH
                                     WHERE DP.MaDatPhong = H.MaDatPhong)
                               ) AS DiaChiDoanhNghiep,
                               CONVERT(VARCHAR(10), H.NgayLap, 103) AS [Ngày lập],
                               H.NgayLap AS NgayLap,
                               H.TongThanhToan AS [Tổng thanh toán],
                               ISNULL((SELECT SUM(T.SoTien) FROM THANHTOAN T WHERE T.MaHoaDon = H.MaHoaDon), 0) AS [Đã thu],
                               H.TongThanhToan - ISNULL((SELECT SUM(T.SoTien) FROM THANHTOAN T WHERE T.MaHoaDon = H.MaHoaDon), 0) AS [Còn lại],
                               CONVERT(VARCHAR(10), DATEADD(DAY, {CongNoRules.SoNgayHanThanhToan}, CAST(H.NgayLap AS DATE)), 103) AS [Hạn thanh toán],
                               CASE WHEN DATEDIFF(DAY, DATEADD(DAY, {CongNoRules.SoNgayHanThanhToan}, CAST(H.NgayLap AS DATE)), CAST(GETDATE() AS DATE)) > 0
                                    THEN DATEDIFF(DAY, DATEADD(DAY, {CongNoRules.SoNgayHanThanhToan}, CAST(H.NgayLap AS DATE)), CAST(GETDATE() AS DATE))
                                    ELSE 0 END AS SoNgayQuaHan,
                               CASE WHEN DATEDIFF(DAY, DATEADD(DAY, {CongNoRules.SoNgayHanThanhToan}, CAST(H.NgayLap AS DATE)), CAST(GETDATE() AS DATE)) > 0
                                    THEN CAST(DATEDIFF(DAY, DATEADD(DAY, {CongNoRules.SoNgayHanThanhToan}, CAST(H.NgayLap AS DATE)), CAST(GETDATE() AS DATE)) AS VARCHAR(10)) + N' ngày'
                                    ELSE N'Trong hạn' END AS [Quá hạn],
                               CASE WHEN H.TrangThai = N'Thanh toán một phần' THEN N'Trả 1 phần' ELSE H.TrangThai END AS [Trạng thái]
                        FROM HOADON H
                        WHERE H.TrangThai IN (N'Chưa thanh toán', N'Thanh toán một phần')
                    ) X
                    ORDER BY X.MaHoaDon ASC";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dgvCongNo.DataSource = dt;
                DinhDangLuoi();
                ApDungLocTuoiNo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách công nợ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangLuoi()
        {
            dgvCongNo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvCongNo.Columns["MaHoaDon"] != null) dgvCongNo.Columns["MaHoaDon"].Visible = false;
            if (dgvCongNo.Columns["NgayLap"] != null) dgvCongNo.Columns["NgayLap"].Visible = false;
            if (dgvCongNo.Columns["CCCD"] != null) dgvCongNo.Columns["CCCD"].Visible = false;
            if (dgvCongNo.Columns["LoaiKhach"] != null) dgvCongNo.Columns["LoaiKhach"].Visible = false;
            if (dgvCongNo.Columns["TenDoanhNghiep"] != null) dgvCongNo.Columns["TenDoanhNghiep"].Visible = false;
            if (dgvCongNo.Columns["MaSoThue"] != null) dgvCongNo.Columns["MaSoThue"].Visible = false;
            if (dgvCongNo.Columns["DiaChiDoanhNghiep"] != null) dgvCongNo.Columns["DiaChiDoanhNghiep"].Visible = false;
            if (dgvCongNo.Columns["Tổng thanh toán"] != null) dgvCongNo.Columns["Tổng thanh toán"].Visible = false;
            if (dgvCongNo.Columns["Ngày lập"] != null) dgvCongNo.Columns["Ngày lập"].Visible = false;
            if (dgvCongNo.Columns["Đã thu"] != null) dgvCongNo.Columns["Đã thu"].Visible = false;
            if (dgvCongNo.Columns["SoNgayQuaHan"] != null) dgvCongNo.Columns["SoNgayQuaHan"].Visible = false;
            if (dgvCongNo.Columns["Điện thoại"] != null) dgvCongNo.Columns["Điện thoại"].Visible = false;
            if (dgvCongNo.Columns["Trạng thái"] != null) dgvCongNo.Columns["Trạng thái"].Visible = false;
            if (dgvCongNo.Columns["Hạn thanh toán"] != null) dgvCongNo.Columns["Hạn thanh toán"].Visible = false;

            if (dgvCongNo.Columns["Số HĐ"] is DataGridViewColumn soHD)
            {
                soHD.HeaderText = "Số HĐ";
                soHD.SortMode = DataGridViewColumnSortMode.NotSortable;
                soHD.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                soHD.MinimumWidth = 76;
                soHD.FillWeight = 8;
                soHD.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                soHD.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                soHD.DisplayIndex = 0;
            }
            if (dgvCongNo.Columns["Phòng"] is DataGridViewColumn phong)
            {
                phong.HeaderText = "Phòng";
                phong.SortMode = DataGridViewColumnSortMode.NotSortable;
                phong.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                phong.MinimumWidth = 78;
                phong.FillWeight = 8;
                phong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                phong.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                phong.DisplayIndex = 1;
            }
            if (dgvCongNo.Columns["Khách hàng"] is DataGridViewColumn khach)
            {
                khach.HeaderText = "Khách hàng";
                khach.SortMode = DataGridViewColumnSortMode.NotSortable;
                khach.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                khach.MinimumWidth = 160;
                khach.FillWeight = 21;
                khach.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                khach.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                khach.DisplayIndex = 2;
            }
            if (dgvCongNo.Columns["Điện thoại"] is DataGridViewColumn dtCol)
            {
                dtCol.HeaderText = "SĐT";
                dtCol.SortMode = DataGridViewColumnSortMode.NotSortable;
                dtCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dtCol.MinimumWidth = 95;
                dtCol.FillWeight = 12;
                dtCol.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
                dtCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dtCol.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dtCol.DisplayIndex = 3;
            }
            if (dgvCongNo.Columns["Còn lại"] is DataGridViewColumn conLai)
            {
                conLai.HeaderText = "Còn nợ";
                conLai.SortMode = DataGridViewColumnSortMode.NotSortable;
                conLai.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                conLai.MinimumWidth = 100;
                conLai.FillWeight = 11;
                conLai.DefaultCellStyle.Format = "N0";
                conLai.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                conLai.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                conLai.DefaultCellStyle.ForeColor = UITheme.Danger;
                conLai.DefaultCellStyle.SelectionForeColor = UITheme.Danger;
                conLai.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                conLai.DisplayIndex = 4;
            }
            if (dgvCongNo.Columns["Hạn thanh toán"] is DataGridViewColumn hanThanhToan)
            {
                hanThanhToan.HeaderText = "Hạn trả";
                hanThanhToan.SortMode = DataGridViewColumnSortMode.NotSortable;
                hanThanhToan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                hanThanhToan.MinimumWidth = 96;
                hanThanhToan.FillWeight = 11;
                hanThanhToan.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
                hanThanhToan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                hanThanhToan.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                hanThanhToan.DefaultCellStyle.ForeColor = UITheme.TextMuted;
                hanThanhToan.DefaultCellStyle.SelectionForeColor = UITheme.TextMain;
                hanThanhToan.DisplayIndex = 5;
            }
            if (dgvCongNo.Columns["Quá hạn"] is DataGridViewColumn quaHan)
            {
                quaHan.HeaderText = "Quá hạn";
                quaHan.SortMode = DataGridViewColumnSortMode.NotSortable;
                quaHan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                quaHan.MinimumWidth = 96;
                quaHan.FillWeight = 10;
                quaHan.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                quaHan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                quaHan.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                quaHan.DisplayIndex = 6;
            }
            if (dgvCongNo.Columns["Trạng thái"] is DataGridViewColumn trangThai)
            {
                trangThai.HeaderText = "Trạng thái";
                trangThai.SortMode = DataGridViewColumnSortMode.NotSortable;
                trangThai.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                trangThai.MinimumWidth = 140;
                trangThai.FillWeight = 15;
                trangThai.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                trangThai.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                trangThai.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                trangThai.DisplayIndex = 7;
            }

            foreach (DataGridViewColumn col in dgvCongNo.Columns)
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            CanChinhDoRongCot();

            foreach (DataGridViewColumn col in dgvCongNo.Columns)
            {
                col.DefaultCellStyle.SelectionBackColor = UITheme.GridSelectionBg;
                col.DefaultCellStyle.SelectionForeColor = UITheme.TextMain;
            }
        }

        private void ApDungLocTuoiNo()
        {
            if (dgvCongNo.DataSource is not DataTable dt) return;

            string boLoc = cbLocTuoiNo?.SelectedIndex switch
            {
                1 => "SoNgayQuaHan = 0",
                2 => "SoNgayQuaHan >= 1 AND SoNgayQuaHan <= 30",
                3 => "SoNgayQuaHan >= 31 AND SoNgayQuaHan <= 60",
                4 => "SoNgayQuaHan > 60",
                _ => ""
            };

            try
            {
                dt.DefaultView.RowFilter = boLoc;
            }
            catch (Exception)
            {
                dt.DefaultView.RowFilter = "";
            }

            cbLocTuoiNo.ForeColor = cbLocTuoiNo.SelectedIndex switch
            {
                1 => UITheme.StatusAvailable,
                2 => UITheme.Amber,
                3 => UITheme.Danger,
                4 => Color.FromArgb(153, 27, 27),
                _ => UITheme.TextMain
            };

            CapNhatKpi(dt);
            CapNhatTrangThaiRong(dt);

            if (dt.DefaultView.Count > 0)
            {
                dgvCongNo.ClearSelection();
                dgvCongNo.CurrentCell = dgvCongNo.Rows[0].Cells["Khách hàng"];
            }
            else
            {
                CapNhatPanel();
            }
        }

        private void CapNhatKpi(DataTable dt)
        {
            decimal tongConLai = 0;
            decimal tongDaThu = 0;
            decimal noQuaHan = 0;
            int soHoaDonQuaHan = 0;

            foreach (DataRowView r in dt.DefaultView)
            {
                tongConLai += Convert.ToDecimal(r["Còn lại"]);
                tongDaThu += Convert.ToDecimal(r["Đã thu"]);

                if (r["SoNgayQuaHan"] != DBNull.Value && Convert.ToInt32(r["SoNgayQuaHan"]) > 0)
                {
                    noQuaHan += Convert.ToDecimal(r["Còn lại"]);
                    soHoaDonQuaHan++;
                }
            }

            bool dangLoc = cbLocTuoiNo != null && cbLocTuoiNo.SelectedIndex > 0;

            lblKpiConLai.Text = tongConLai.ToString("N0") + " đ";
            lblKpiSoHoaDon.Text = dt.DefaultView.Count.ToString();
            lblKpiDaThu.Text = tongDaThu.ToString("N0") + " đ";
            lblKpiQuaHan.Text = noQuaHan.ToString("N0") + " đ";
            lblKpiQuaHan.ForeColor = noQuaHan > 0 ? UITheme.Amber : UITheme.TextMuted;

            lblKpiSoHoaDonSub.Text = dt.DefaultView.Count == 0
                ? (dangLoc ? "không có hóa đơn khớp lọc" : "đã tất toán toàn bộ")
                : (dangLoc ? "hóa đơn khớp bộ lọc" : "hóa đơn đang cần thu tiếp");

            lblKpiQuaHanSub.Text = soHoaDonQuaHan == 0
                ? "không có hóa đơn quá hạn"
                : soHoaDonQuaHan + " hóa đơn quá hạn";
        }

        private void CapNhatTrangThaiRong(DataTable dt)
        {
            bool conDong = dt.DefaultView.Count > 0;
            dgvCongNo.Visible = conDong;
            lblEmptyCongNo.Visible = !conDong;

            if (conDong) return;

            lblEmptyCongNo.Text = dt.Rows.Count == 0
                ? "Không có hóa đơn nào còn nợ.\r\nTất cả hóa đơn đã được tất toán."
                : "Không có hóa đơn nào trong nhóm tuổi nợ này.\r\nChọn \"Tất cả tuổi nợ\" để xem lại danh sách.";
        }

        private void DgvCongNo_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatPanel();
        }

        private void DgvCongNo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
            string tenCot = dgvCongNo.Columns[e.ColumnIndex].Name;

            if (tenCot == "Quá hạn")
            {
                object o = dgvCongNo.Rows[e.RowIndex].Cells["SoNgayQuaHan"].Value;
                int soNgay = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);

                Color mau = soNgay == 0 ? UITheme.StatusAvailable
                          : soNgay <= 30 ? UITheme.Amber
                          : soNgay <= 60 ? UITheme.Danger
                          : Color.FromArgb(153, 27, 27);
                e.CellStyle.ForeColor = mau;
                e.CellStyle.SelectionForeColor = mau;
                return;
            }

            if (tenCot == "Còn lại")
            {
                e.CellStyle.ForeColor = UITheme.Danger;
                e.CellStyle.SelectionForeColor = UITheme.Danger;
                return;
            }

            if (tenCot != "Trạng thái") return;

            Color mauTrangThai = (e.Value?.ToString() == "Chưa thanh toán") ? UITheme.Danger : UITheme.Amber;
            e.CellStyle.ForeColor = mauTrangThai;
            e.CellStyle.SelectionForeColor = mauTrangThai;
        }

        private void CauHinhGiaoDienChiTietThuTien()
        {
            if (tlpMain != null && tlpMain.ColumnStyles.Count >= 2)
            {
                tlpMain.ColumnStyles[0].SizeType = SizeType.Percent;
                tlpMain.ColumnStyles[0].Width = 58F;
                tlpMain.ColumnStyles[1].SizeType = SizeType.Percent;
                tlpMain.ColumnStyles[1].Width = 42F;
            }

            cardThuTien.AutoScroll = false;
            layoutThuTien.AutoScroll = false;
            cardHoaDonDangChon.AutoScroll = false;
            layoutHoaDon.AutoScroll = false;

            layoutThuTien.SuspendLayout();
            layoutThuTien.Controls.Clear();
            layoutThuTien.RowCount = 5;
            layoutThuTien.RowStyles.Clear();
            layoutThuTien.RowStyles.Add(new RowStyle(SizeType.Absolute, ChieuCaoTieuDeThuTien));
            layoutThuTien.RowStyles.Add(new RowStyle(SizeType.Absolute, 300F));
            layoutThuTien.RowStyles.Add(new RowStyle(SizeType.Absolute, ChieuCaoNhapLieu));
            layoutThuTien.RowStyles.Add(new RowStyle(SizeType.Absolute, ChieuCaoNutThu));
            layoutThuTien.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            tlpHeaderThuTien.Dock = DockStyle.Fill;
            tlpHeaderThuTien.Margin = new Padding(0);
            tlpHeaderThuTien.RowCount = 2;
            tlpHeaderThuTien.RowStyles.Clear();
            tlpHeaderThuTien.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpHeaderThuTien.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            lblPhuDeThuTien.Visible = false;

            cardHoaDonDangChon.Dock = DockStyle.Fill;
            cardHoaDonDangChon.Margin = new Padding(0, 4, 0, 8);
            cardHoaDonDangChon.Padding = new Padding(14, 10, 14, 10);
            cardHoaDonDangChon.FillColor = Color.White;
            cardHoaDonDangChon.BorderColor = Color.FromArgb(203, 213, 225);
            cardHoaDonDangChon.BorderThickness = 1;
            cardHoaDonDangChon.BorderRadius = 0;

            layoutHoaDon.SuspendLayout();
            layoutHoaDon.Controls.Clear();
            layoutHoaDon.Dock = DockStyle.Fill;
            layoutHoaDon.ColumnCount = 1;
            layoutHoaDon.ColumnStyles.Clear();
            layoutHoaDon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutHoaDon.RowCount = 4;
            layoutHoaDon.RowStyles.Clear();
            layoutHoaDon.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layoutHoaDon.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutHoaDon.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            layoutHoaDon.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));

            lblHoaDonDangChon.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHoaDonDangChon.ForeColor = Color.FromArgb(15, 23, 42);
            lblHoaDonDangChon.Dock = DockStyle.Fill;
            lblHoaDonDangChon.Margin = new Padding(0);
            lblHoaDonDangChon.TextAlign = ContentAlignment.MiddleLeft;

            if (lblNgayLapHoaDon == null)
            {
                lblNgayLapHoaDon = new Label
                {
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0),
                    TextAlign = ContentAlignment.MiddleRight,
                    UseMnemonic = false
                };
            }

            TableLayoutPanel tlpTieuDeHoaDon = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            tlpTieuDeHoaDon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTieuDeHoaDon.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpTieuDeHoaDon.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTieuDeHoaDon.Controls.Add(lblHoaDonDangChon, 0, 0);
            tlpTieuDeHoaDon.Controls.Add(lblNgayLapHoaDon, 1, 0);

            tblThongTinCongNo = new BangThongTinCongNo();

            tlpTienTomTat = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                BackColor = Color.FromArgb(248, 250, 252),
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single,
                Margin = new Padding(0, 6, 0, 6),
                Padding = new Padding(0)
            };
            tlpTienTomTat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpTienTomTat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpTienTomTat.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpTienTomTat.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpTienTomTat.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Label capTong = new Label { Text = "TỔNG HĐ", Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(71, 85, 105), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, UseMnemonic = false };
            Label capDaThu = new Label { Text = "ĐÃ THU", Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 58, 138), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, UseMnemonic = false };
            capConLai = new Label { Text = "CÒN LẠI", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(185, 28, 28), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, UseMnemonic = false };

            lblTongTienHD = new Label { Text = "0 đ", Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, UseMnemonic = false };
            lblDaThuHD = new Label { Text = "0 đ", Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(29, 78, 216), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, UseMnemonic = false };
            lblConLaiDangChon.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblConLaiDangChon.ForeColor = Color.FromArgb(220, 38, 38);
            lblConLaiDangChon.Dock = DockStyle.Fill;
            lblConLaiDangChon.TextAlign = ContentAlignment.MiddleCenter;
            lblConLaiDangChon.UseMnemonic = false;

            tlpTienTomTat.Controls.Add(capTong, 0, 0);
            tlpTienTomTat.Controls.Add(capDaThu, 1, 0);
            tlpTienTomTat.Controls.Add(capConLai, 2, 0);
            tlpTienTomTat.Controls.Add(lblTongTienHD, 0, 1);
            tlpTienTomTat.Controls.Add(lblDaThuHD, 1, 1);
            tlpTienTomTat.Controls.Add(lblConLaiDangChon, 2, 1);

            lblPhatUocTinh.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblPhatUocTinh.Dock = DockStyle.Fill;
            lblPhatUocTinh.Margin = new Padding(0);
            lblPhatUocTinh.TextAlign = ContentAlignment.MiddleCenter;
            lblPhatUocTinh.UseMnemonic = false;

            layoutHoaDon.Controls.Add(tlpTieuDeHoaDon, 0, 0);
            layoutHoaDon.Controls.Add(tblThongTinCongNo, 0, 1);
            layoutHoaDon.Controls.Add(tlpTienTomTat, 0, 2);
            layoutHoaDon.Controls.Add(lblPhatUocTinh, 0, 3);
            layoutHoaDon.ResumeLayout(true);

            tlpNhapLieu.Dock = DockStyle.Fill;
            tlpNhapLieu.Margin = new Padding(0, 4, 0, 8);
            tlpNhapLieu.RowCount = 2;
            tlpNhapLieu.RowStyles.Clear();
            tlpNhapLieu.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpNhapLieu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            if (lblSoTienCaption != null) lblSoTienCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            if (lblPhuongThucCaption != null) lblPhuongThucCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            btnThu.Dock = DockStyle.Fill;
            btnThu.Margin = new Padding(0);

            layoutThuTien.Controls.Add(tlpHeaderThuTien, 0, 0);
            layoutThuTien.Controls.Add(cardHoaDonDangChon, 0, 1);
            layoutThuTien.Controls.Add(tlpNhapLieu, 0, 2);
            layoutThuTien.Controls.Add(btnThu, 0, 3);
            layoutThuTien.ResumeLayout(true);

            layoutThuTien.SizeChanged -= LayoutThuTien_SizeChanged;
            layoutThuTien.SizeChanged += LayoutThuTien_SizeChanged;
            BoTriChieuCaoThuTien();
        }

        private void LayoutThuTien_SizeChanged(object sender, EventArgs e)
        {
            BoTriChieuCaoThuTien();
        }

        private void BoTriChieuCaoThuTien()
        {
            if (dangBoTriThuTien || layoutThuTien == null || layoutThuTien.RowStyles.Count < 4) return;
            dangBoTriThuTien = true;
            try
            {
                int chieuCaoKhung = layoutThuTien.ClientSize.Height;
                if (chieuCaoKhung <= 0) return;

                int soDong = (tblThongTinCongNo != null && tblThongTinCongNo.Controls.Count > 2)
                    ? tblThongTinCongNo.Controls.Count / 2 : 5;
                int chieuCaoThe = 162 + soDong * 42;
                int chieuCaoKhaDung = chieuCaoKhung - ChieuCaoTieuDeThuTien - ChieuCaoNhapLieu - ChieuCaoNutThu - 12;
                if (chieuCaoKhaDung > ChieuCaoTheToiThieu)
                {
                    chieuCaoThe = Math.Min(chieuCaoThe, chieuCaoKhaDung);
                }

                layoutThuTien.RowStyles[0].Height = ChieuCaoTieuDeThuTien;
                layoutThuTien.RowStyles[1].Height = chieuCaoThe;
                layoutThuTien.RowStyles[2].Height = ChieuCaoNhapLieu;
                layoutThuTien.RowStyles[3].Height = ChieuCaoNutThu;
            }
            finally
            {
                dangBoTriThuTien = false;
            }
        }

        private void NapThongTinCongNo(List<string[]> dong, string thongBaoTrong = "")
        {
            if (tblThongTinCongNo == null) return;
            tblThongTinCongNo.SuspendLayout();
            Control[] cu = new Control[tblThongTinCongNo.Controls.Count];
            tblThongTinCongNo.Controls.CopyTo(cu, 0);
            tblThongTinCongNo.Controls.Clear();
            foreach (Control c in cu) c.Dispose();
            tblThongTinCongNo.RowStyles.Clear();
            tblThongTinCongNo.RowCount = 0;

            if (dong == null || dong.Count == 0)
            {
                Label lblTrong = new Label
                {
                    Text = string.IsNullOrEmpty(thongBaoTrong) ? "Vui lòng chọn hóa đơn để xem thông tin." : thongBaoTrong,
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(148, 163, 184),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill,
                    BackColor = Color.Transparent,
                    UseMnemonic = false
                };
                tblThongTinCongNo.RowCount = 1;
                tblThongTinCongNo.RowStyles.Clear();
                tblThongTinCongNo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                tblThongTinCongNo.Controls.Add(lblTrong, 0, 0);
                tblThongTinCongNo.SetColumnSpan(lblTrong, 2);
            }
            else
            {
                tblThongTinCongNo.RowCount = dong.Count;
                tblThongTinCongNo.RowStyles.Clear();

                float[] weights = new float[dong.Count];
                float totalWeight = 0F;
                for (int i = 0; i < dong.Count; i++)
                {
                    string t = dong[i][0];
                    string vStr = dong[i][1];
                    string s = dong[i].Length > 2 ? dong[i][2] : "normal";
                    bool laDiaChi = s == "address" || t.Contains("Trụ sở") || t.Contains("Địa chỉ");

                    if (laDiaChi && vStr.Length > 55)
                        weights[i] = 2.2F;
                    else if (laDiaChi && vStr.Length > 28)
                        weights[i] = 1.7F;
                    else if (vStr.Length > 40)
                        weights[i] = 1.4F;
                    else
                        weights[i] = 1.0F;

                    totalWeight += weights[i];
                }

                for (int i = 0; i < dong.Count; i++)
                {
                    string tieuDe = dong[i][0];
                    string giaTri = dong[i][1];
                    string style = dong[i].Length > 2 ? dong[i][2] : "normal";

                    bool laDiaChi = style == "address" || tieuDe.Contains("Trụ sở") || tieuDe.Contains("Địa chỉ");

                    Color mauGiaTri = Color.FromArgb(15, 23, 42);
                    Font fGiaTri = new Font("Segoe UI", 10.5F, FontStyle.Regular);

                    if (style == "hot")
                    {
                        mauGiaTri = Color.FromArgb(220, 38, 38);
                        fGiaTri = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                    }
                    else if (style == "primary")
                    {
                        mauGiaTri = Color.FromArgb(29, 78, 216);
                        fGiaTri = new Font("Segoe UI", 11F, FontStyle.Bold);
                    }
                    else if (style == "bold")
                    {
                        fGiaTri = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                    }
                    else if (laDiaChi)
                    {
                        mauGiaTri = Color.FromArgb(51, 65, 85);
                        fGiaTri = new Font("Segoe UI", 10F, FontStyle.Regular);
                    }

                    Label k = new Label
                    {
                        Text = tieuDe,
                        Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                        ForeColor = Color.FromArgb(71, 85, 105),
                        BackColor = Color.Transparent,
                        Dock = DockStyle.Fill,
                        Margin = new Padding(0),
                        Padding = new Padding(12, 4, 6, 4),
                        TextAlign = ContentAlignment.MiddleLeft,
                        AutoEllipsis = false,
                        UseMnemonic = false
                    };

                    Label v = new Label
                    {
                        Text = giaTri,
                        Font = fGiaTri,
                        ForeColor = mauGiaTri,
                        BackColor = Color.Transparent,
                        Dock = DockStyle.Fill,
                        Margin = new Padding(0),
                        Padding = new Padding(10, 4, 10, 4),
                        TextAlign = ContentAlignment.MiddleLeft,
                        AutoEllipsis = false,
                        UseMnemonic = false
                    };

                    tblThongTinCongNo.RowStyles.Add(new RowStyle(SizeType.Percent, (weights[i] / totalWeight) * 100F));
                    tblThongTinCongNo.Controls.Add(k, 0, i);
                    tblThongTinCongNo.Controls.Add(v, 1, i);
                }
            }

            tblThongTinCongNo.ResumeLayout(true);
            tblThongTinCongNo.Invalidate();
            BoTriChieuCaoThuTien();
        }

        private void CapNhatPanel()
        {
            DataGridViewRow dong = dgvCongNo.CurrentRow;
            if (dong == null || dong.DataGridView == null || dgvCongNo.DataSource == null)
            {
                lblHoaDonDangChon.Text = "HÓA ĐƠN #—";
                if (lblNgayLapHoaDon != null) lblNgayLapHoaDon.Text = "";
                NapThongTinCongNo(null, "Chọn hóa đơn ở danh sách bên trái.");
                if (lblTongTienHD != null) lblTongTienHD.Text = "0 đ";
                if (lblDaThuHD != null) lblDaThuHD.Text = "0 đ";
                if (capConLai != null) capConLai.Text = "CÒN LẠI";
                lblConLaiDangChon.Text = "—";
                lblPhatUocTinh.Visible = false;
                if (lblSoTienCaption != null) lblSoTienCaption.Text = "SỐ TIỀN THU";
                txtSoTien.Clear();
                btnThu.Enabled = false;
                return;
            }

            object soHD = dong.Cells["Số HĐ"].Value;
            object khach = dong.Cells["Khách hàng"].Value;
            object sdt = dong.Cells["Điện thoại"].Value;
            object phong = dong.Cells["Phòng"].Value;
            object ngay = dong.Cells["Ngày lập"].Value;
            object han = dong.Cells["Hạn thanh toán"].Value;
            decimal tongTT = dong.Cells["Tổng thanh toán"].Value == null || dong.Cells["Tổng thanh toán"].Value == DBNull.Value
                ? 0 : Convert.ToDecimal(dong.Cells["Tổng thanh toán"].Value);
            decimal daThu = dong.Cells["Đã thu"].Value == null || dong.Cells["Đã thu"].Value == DBNull.Value
                ? 0 : Convert.ToDecimal(dong.Cells["Đã thu"].Value);
            decimal conLai = dong.Cells["Còn lại"].Value == null || dong.Cells["Còn lại"].Value == DBNull.Value
                ? 0 : Convert.ToDecimal(dong.Cells["Còn lại"].Value);

            object oSoNgay = dong.Cells["SoNgayQuaHan"].Value;
            int soNgayQuaHan = (oSoNgay == null || oSoNgay == DBNull.Value) ? 0 : Convert.ToInt32(oSoNgay);

            decimal tienPhat = CongNoRules.TinhPhat(conLai, soNgayQuaHan);
            decimal tongCanThu = conLai + tienPhat;

            string tenKhach = (khach == null || khach == DBNull.Value || string.IsNullOrWhiteSpace(khach.ToString()))
                ? "Chưa xác định" : khach.ToString()!;
            string sdtStr = (sdt == null || sdt == DBNull.Value || string.IsNullOrWhiteSpace(sdt.ToString()))
                ? "—" : sdt.ToString()!;

            lblHoaDonDangChon.Text = "HÓA ĐƠN #" + (soHD?.ToString() ?? "?");

            object tdDN = dong.Cells["TenDoanhNghiep"]?.Value;
            object tdMST = dong.Cells["MaSoThue"]?.Value;
            object tdDiaChi = dong.Cells["DiaChiDoanhNghiep"]?.Value;

            string sTenDN = (tdDN != null && tdDN != DBNull.Value) ? tdDN.ToString()!.Trim() : "";
            string sMST = (tdMST != null && tdMST != DBNull.Value) ? tdMST.ToString()!.Trim() : "";
            string sDiaChi = (tdDiaChi != null && tdDiaChi != DBNull.Value) ? tdDiaChi.ToString()!.Trim() : "";
            string phongStr = (phong == null || phong == DBNull.Value || phong.ToString()!.Length == 0) ? "—" : phong.ToString()!;
            string ngayStr = ngay?.ToString() ?? "—";
            string hanStr = han?.ToString() ?? "—";
            if (lblNgayLapHoaDon != null) lblNgayLapHoaDon.Text = ngayStr;

            var thongTin = new List<string[]>();
            if (!string.IsNullOrEmpty(sTenDN))
            {
                thongTin.Add(new[] { "Doanh nghiệp", sTenDN, "primary" });
                if (!string.IsNullOrEmpty(sMST))
                    thongTin.Add(new[] { "Mã số thuế", sMST, "bold" });
                thongTin.Add(new[] { "Đại diện", $"{tenKhach} ({sdtStr})", "bold" });
                if (!string.IsNullOrEmpty(sDiaChi))
                    thongTin.Add(new[] { "Trụ sở", sDiaChi, "address" });
                thongTin.Add(new[] { "Phòng · Hạn", $"{phongStr} · {hanStr}", soNgayQuaHan > 0 ? "hot" : "bold" });
                if (soNgayQuaHan > 0)
                    thongTin.Add(new[] { "Phạt quá hạn", $"+{tienPhat:N0} đ ({soNgayQuaHan} ngày × {CongNoRules.TyLePhatMoiNgay:P2})", "hot" });
            }
            else
            {
                thongTin.Add(new[] { "Khách hàng", tenKhach, "primary" });
                thongTin.Add(new[] { "Số điện thoại", sdtStr, "bold" });
                thongTin.Add(new[] { "Phòng lưu trú", $"Phòng {phongStr}", "bold" });
                thongTin.Add(new[] { "Hạn thanh toán", hanStr, soNgayQuaHan > 0 ? "hot" : "normal" });
                if (soNgayQuaHan > 0)
                    thongTin.Add(new[] { "Phạt quá hạn", $"+{tienPhat:N0} đ ({soNgayQuaHan} ngày × {CongNoRules.TyLePhatMoiNgay:P2})", "hot" });
            }

            NapThongTinCongNo(thongTin);

            if (lblTongTienHD != null) lblTongTienHD.Text = tongTT.ToString("N0") + " đ";
            if (lblDaThuHD != null) lblDaThuHD.Text = daThu.ToString("N0") + " đ";

            if (capConLai != null)
                capConLai.Text = soNgayQuaHan > 0 ? "TỔNG THU" : "CÒN LẠI";

            lblConLaiDangChon.Text = (soNgayQuaHan > 0 ? tongCanThu : conLai).ToString("N0") + " đ";

            if (soNgayQuaHan > 0)
            {
                lblPhatUocTinh.Text = $"⚠️ Quá hạn {soNgayQuaHan} ngày (Gốc: {conLai:N0} đ + Phạt: {tienPhat:N0} đ)";
                lblPhatUocTinh.ForeColor = Color.FromArgb(180, 83, 9);
                lblPhatUocTinh.BackColor = Color.FromArgb(254, 243, 199);
                lblPhatUocTinh.Visible = true;
            }
            else
            {
                lblPhatUocTinh.Text = "✓ Trong hạn thanh toán";
                lblPhatUocTinh.ForeColor = Color.FromArgb(21, 128, 61);
                lblPhatUocTinh.BackColor = Color.FromArgb(240, 253, 244);
                lblPhatUocTinh.Visible = true;
            }

            txtSoTien.Text = tongCanThu.ToString("N0");
            if (lblSoTienCaption != null)
                lblSoTienCaption.Text = soNgayQuaHan > 0 ? "SỐ TIỀN THU (GỒM PHẠT)" : "SỐ TIỀN THU";
            btnThu.Enabled = tongCanThu > 0;
        }
        private void BtnNapLai_Click(object sender, EventArgs e)
        {
            LoadCongNo();
        }

        private void BtnInGiayNo_Click(object sender, EventArgs e)
        {
            if (dgvCongNo.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn trong danh sách để in giấy nợ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataRowView drv = dgvCongNo.CurrentRow.DataBoundItem as DataRowView;
            DataRow row = drv?.Row;
            if (row == null)
            {
                MessageBox.Show("Không thể lấy dữ liệu của hóa đơn đã chọn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal conLai = 0;
            if (row.Table.Columns.Contains("Còn lại") && row["Còn lại"] != DBNull.Value)
                decimal.TryParse(row["Còn lại"].ToString(), out conLai);

            if (conLai <= 0)
            {
                var chon = MessageBox.Show("Hóa đơn này đã được thanh toán hết (còn nợ = 0 đ). Bạn vẫn muốn in giấy xác nhận không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (chon != DialogResult.Yes) return;
            }

            try
            {
                DebtNotePrinter printer = new DebtNotePrinter(row, CongNoRules.TyLePhatMoiNgay);
                printer.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở bản in giấy nợ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnInBaoCao_Click(object sender, EventArgs e)
        {
            if (dgvCongNo.DataSource is not DataTable dt || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu công nợ để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataTable dtLoc = dt.DefaultView.ToTable();
            if (dtLoc.Rows.Count == 0)
            {
                MessageBox.Show("Nhóm tuổi nợ đang chọn không có bản ghi nào để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataTable dtIn = new DataTable();
            dtIn.Columns.Add("STT", typeof(int));
            dtIn.Columns.Add("Số HĐ", typeof(string));
            dtIn.Columns.Add("Phòng", typeof(string));
            dtIn.Columns.Add("Khách hàng / Đơn vị", typeof(string));
            dtIn.Columns.Add("Điện thoại", typeof(string));
            dtIn.Columns.Add("Ngày lập", typeof(string));
            dtIn.Columns.Add("Tổng tiền", typeof(decimal));
            dtIn.Columns.Add("Đã thu", typeof(decimal));
            dtIn.Columns.Add("Còn nợ", typeof(decimal));
            dtIn.Columns.Add("Hạn trả", typeof(string));
            dtIn.Columns.Add("Tình trạng", typeof(string));

            decimal tongHD = 0, tongDaThu = 0, tongConNo = 0;
            int stt = 1;

            foreach (DataRow r in dtLoc.Rows)
            {
                decimal tt = r["Tổng thanh toán"] != DBNull.Value ? Convert.ToDecimal(r["Tổng thanh toán"]) : 0;
                decimal thu = r["Đã thu"] != DBNull.Value ? Convert.ToDecimal(r["Đã thu"]) : 0;
                decimal no = r["Còn lại"] != DBNull.Value ? Convert.ToDecimal(r["Còn lại"]) : 0;
                tongHD += tt;
                tongDaThu += thu;
                tongConNo += no;

                string tenKhach = r["Khách hàng"]?.ToString() ?? "";
                string tenDN = r.Table.Columns.Contains("TenDoanhNghiep") ? r["TenDoanhNghiep"]?.ToString() ?? "" : "";
                string tenHienThi = !string.IsNullOrWhiteSpace(tenDN) && tenDN != "—" ? tenDN : tenKhach;

                string quaHan = r.Table.Columns.Contains("Quá hạn") ? r["Quá hạn"]?.ToString() ?? "" : "";
                string trangThai = r.Table.Columns.Contains("Trạng thái") ? r["Trạng thái"]?.ToString() ?? "" : "";
                string ttHienThi = quaHan.Contains("ngày") ? quaHan : (string.IsNullOrWhiteSpace(trangThai) ? "Trong hạn" : trangThai);

                string ngayLapStr = r.Table.Columns.Contains("Ngày lập") ? r["Ngày lập"]?.ToString() ?? "" : "";
                if (string.IsNullOrEmpty(ngayLapStr) && r.Table.Columns.Contains("NgayLap") && r["NgayLap"] is DateTime dtl)
                    ngayLapStr = dtl.ToString("dd/MM/yyyy");

                dtIn.Rows.Add(
                    stt++,
                    "#" + (r["Số HĐ"]?.ToString() ?? ""),
                    r["Phòng"]?.ToString() ?? "",
                    tenHienThi,
                    r["Điện thoại"]?.ToString() ?? "",
                    ngayLapStr,
                    tt,
                    thu,
                    no,
                    r["Hạn thanh toán"]?.ToString() ?? "",
                    ttHienThi
                );
            }

            string boLoc = cbLocTuoiNo.SelectedItem?.ToString() ?? "Tất cả tuổi nợ";
            string thongTinKy = $"Danh sách công nợ khách hàng ({boLoc})   •   Thời điểm in: {DateTime.Now:dd/MM/yyyy HH:mm}";

            var kpis = new List<(string TieuDe, string GiaTri)>
            {
                ("SỐ HÓA ĐƠN NỢ", dtIn.Rows.Count.ToString("N0")),
                ("TỔNG GIÁ TRỊ HĐ", tongHD.ToString("N0") + " đ"),
                ("ĐÃ THU TRƯỚC", tongDaThu.ToString("N0") + " đ"),
                ("TỔNG CÔNG NỢ", tongConNo.ToString("N0") + " đ")
            };

            try
            {
                ReportPrinter printer = new ReportPrinter(
                    "BÁO CÁO TỔNG HỢP CÔNG NỢ KHÁCH HÀNG",
                    thongTinKy,
                    dtIn,
                    kpis,
                    Session.HoTen ?? "Kế toán công nợ");
                printer.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở bản in báo cáo công nợ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXuatBaoCao_Click(object sender, EventArgs e)
        {
            if (dgvCongNo.DataSource is not DataTable dt)
            {
                MessageBox.Show("Chưa có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataTable dtIn = dt.DefaultView.ToTable();
            if (dtIn.Rows.Count == 0)
            {
                MessageBox.Show("Danh sách trống, không có dòng nào để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Tệp Excel (*.xlsx)|*.xlsx|Tệp CSV (*.csv)|*.csv";
            sfd.FileName = $"BaoCaoCongNo_{DateTime.Today:yyyyMMdd}.xlsx";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                string boLoc = cbLocTuoiNo.SelectedItem?.ToString() ?? "Tất cả tuổi nợ";

                if (sfd.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                {
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    for (int c = 0; c < dtIn.Columns.Count; c++)
                    {
                        if (c > 0) sb.Append(',');
                        sb.Append("\"" + dtIn.Columns[c].ColumnName.Replace("\"", "\"\"") + "\"");
                    }
                    sb.AppendLine();

                    foreach (DataRow r in dtIn.Rows)
                    {
                        for (int c = 0; c < dtIn.Columns.Count; c++)
                        {
                            if (c > 0) sb.Append(',');
                            string val = r[c] == DBNull.Value ? "" : r[c]?.ToString() ?? "";
                            sb.Append("\"" + val.Replace("\"", "\"\"") + "\"");
                        }
                        sb.AppendLine();
                    }

                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), System.Text.Encoding.UTF8);
                }
                else
                {
                    ExcelExporter.XuatCongNo(dtIn, boLoc, sfd.FileName, Session.HoTen);
                }

                var hoi = MessageBox.Show($"Đã xuất {dtIn.Rows.Count} bản ghi ra tệp thành công!\nĐường dẫn: {sfd.FileName}\n\nBạn có muốn mở tệp ngay không?", "Thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (hoi == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất tệp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnThu_Click(object sender, EventArgs e)
        {
            if (dgvCongNo.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maHoaDon = Convert.ToInt32(dgvCongNo.CurrentRow.Cells["MaHoaDon"].Value);


            string soTienNhap = txtSoTien.Text.Replace(".", "").Replace(",", "").Trim();
            if (!decimal.TryParse(soTienNhap, out decimal soTien) || soTien <= 0)
            {
                MessageBox.Show("Số tiền thu phải là số lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string phuongThuc = cbPhuongThuc.SelectedItem.ToString();

            try
            {
                decimal tienPhatThuThucTe = 0;
                decimal noGocThucTe = 0;
                int soNgayQuaHanThucTe = 0;

                DatabaseHelper.ExecuteInTransaction((conn, tran) =>
                {
                    decimal conNoThucTe;
                    DateTime ngayLap;
                    using (SqlCommand cmdKiem = DatabaseHelper.CreateCommand(conn, tran,
                        @"SELECT H.TongThanhToan - ISNULL(T.DaThu, 0) AS ConNo, H.NgayLap
                          FROM HOADON H WITH (UPDLOCK, HOLDLOCK)
                          OUTER APPLY (SELECT SUM(SoTien) AS DaThu FROM THANHTOAN WHERE MaHoaDon = H.MaHoaDon) T
                          WHERE H.MaHoaDon = @MaHoaDon",
                        new SqlParameter[] { new SqlParameter("@MaHoaDon", maHoaDon) }))
                    {
                        using (var r = cmdKiem.ExecuteReader())
                        {
                            if (!r.Read()) throw new Exception("Không tìm thấy hóa đơn cần thu!");
                            conNoThucTe = (r["ConNo"] == DBNull.Value) ? 0 : Convert.ToDecimal(r["ConNo"]);
                            ngayLap = Convert.ToDateTime(r["NgayLap"]);
                        }
                    }

                    noGocThucTe = conNoThucTe;
                    soNgayQuaHanThucTe = CongNoRules.SoNgayQuaHan(ngayLap, DateTime.Today);
                    decimal tienPhat = CongNoRules.TinhPhat(conNoThucTe, soNgayQuaHanThucTe);
                    decimal tongCanThu = conNoThucTe + tienPhat;

                    if (tongCanThu <= 0)
                        throw new Exception("Hóa đơn này đã được thanh toán đủ, không thu thêm được nữa.");
                    if (soTien > tongCanThu)
                        throw new Exception($"Số tiền thu ({soTien:N0} VNĐ) không được vượt quá tổng phải thu ({tongCanThu:N0} VNĐ, gồm nợ gốc {conNoThucTe:N0} đ và phạt {tienPhat:N0} đ).");

                    tienPhatThuThucTe = (soTien > conNoThucTe) ? (soTien - conNoThucTe) : 0;

                    if (tienPhatThuThucTe > 0)
                    {
                        using (SqlCommand cmdTangTong = DatabaseHelper.CreateCommand(conn, tran,
                            "UPDATE HOADON SET TongThanhToan = TongThanhToan + @TienPhatThu WHERE MaHoaDon = @MaHoaDon",
                            new SqlParameter[] {
                                new SqlParameter("@TienPhatThu", tienPhatThuThucTe),
                                new SqlParameter("@MaHoaDon", maHoaDon)
                            }))
                        {
                            cmdTangTong.ExecuteNonQuery();
                        }
                    }

                    using (SqlCommand cmdTT = DatabaseHelper.CreateCommand(conn, tran,
                        "INSERT INTO THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan) VALUES (@MaHoaDon, @PhuongThuc, @SoTien, GETDATE())",
                        new SqlParameter[] {
                            new SqlParameter("@MaHoaDon", maHoaDon),
                            new SqlParameter("@PhuongThuc", phuongThuc),
                            new SqlParameter("@SoTien", soTien)
                        }))
                    {
                        cmdTT.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdHD = DatabaseHelper.CreateCommand(conn, tran,
                        @"UPDATE HOADON 
                          SET TrangThai = CASE 
                                WHEN ISNULL((SELECT SUM(T.SoTien) FROM THANHTOAN T WHERE T.MaHoaDon = HOADON.MaHoaDon), 0) >= TongThanhToan
                                THEN N'Đã thanh toán' ELSE N'Thanh toán một phần' END
                          WHERE MaHoaDon = @MaHoaDon",
                        new SqlParameter[] { new SqlParameter("@MaHoaDon", maHoaDon) }))
                    {
                        cmdHD.ExecuteNonQuery();
                    }
                });

                string tbPhat = tienPhatThuThucTe > 0
                    ? $"\n(Trong đó: Nợ gốc: {Math.Min(soTien, noGocThucTe):N0} VNĐ, Phạt quá hạn: {tienPhatThuThucTe:N0} VNĐ)"
                    : "";
                MessageBox.Show($"Đã thu tiền và cập nhật hóa đơn thành công!{tbPhat}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                string logPhat = tienPhatThuThucTe > 0
                    ? $" (gồm {Math.Min(soTien, noGocThucTe):N0} đ nợ gốc + {tienPhatThuThucTe:N0} đ phạt quá hạn {soNgayQuaHanThucTe} ngày)"
                    : "";
                AuditLog.Ghi("Thu công nợ", $"Thu {soTien:N0} VNĐ ({phuongThuc}){logPhat} cho hóa đơn #{maHoaDon}.");
                txtSoTien.Clear();
                LoadCongNo();
                CapNhatPanel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thu tiền: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PnlHeader_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(UITheme.CardBorder, 1))
            {
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            }
        }

        private void pnlBody_Paint(object sender, PaintEventArgs e)
        {

        }
    }

    internal sealed class BangThongTinCongNo : TableLayoutPanel
    {
        public BangThongTinCongNo()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            Dock = DockStyle.Fill;
            ColumnCount = 2;
            ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            BackColor = Color.White;
            Margin = new Padding(0, 6, 0, 6);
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

                if (e.Column == 0 && RowCount > 1)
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
