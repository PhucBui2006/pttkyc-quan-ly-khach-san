using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmLoaiPhong : Form
    {
        private readonly int? maLoaiPhong;

        public string TenDaLuu { get; private set; } = "";
        public int MaDaLuu { get; private set; }

        public FrmLoaiPhong()
        {
            maLoaiPhong = null;
            InitializeComponent();
            KhoiTaoTrangThai();
        }

        public FrmLoaiPhong(int maLoaiPhong)
        {
            this.maLoaiPhong = maLoaiPhong;
            InitializeComponent();
            KhoiTaoTrangThai();
            NapDuLieuHienTai(maLoaiPhong);
        }

        private void KhoiTaoTrangThai()
        {
            UITheme.ApplyTitleBar(this);
            bool themMoi = maLoaiPhong == null;
            Text = themMoi ? "Thêm loại phòng mới" : "Cập nhật loại phòng";
            lblTieuDe.Text = themMoi ? "THÊM LOẠI PHÒNG MỚI" : "CẬP NHẬT LOẠI PHÒNG";
            btnLuu.Text = themMoi ? "Lưu loại phòng" : "Cập nhật";

            UITheme.DinhDangTienKhiNhap(txtGia);

            flowSoLieu.Controls.Clear();
            flowSoLieu.Controls.Add(TaoDongSoLieu(
                themMoi ? "Trạng thái" : "Đang tải...",
                themMoi ? "Loại phòng chưa tạo" : "",
                UITheme.TextMuted));

            HienThiGiaDuDoan();
        }

        private void BtnHuy_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void TxtGia_TextChanged(object? sender, EventArgs e)
        {
            HienThiGiaDuDoan();
        }

        private Panel TaoDongSoLieu(string nhan, string giaTri, Color mau)
        {
            Panel row = new Panel() { Width = 240, Height = 56, Margin = new Padding(0, 0, 0, 4), BackColor = SystemColors.Control };
            row.Controls.Add(new Label()
            {
                Text = nhan,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = SystemColors.GrayText,
                BackColor = Color.Transparent,
                Location = new Point(0, 2),
                AutoSize = true
            });
            row.Controls.Add(new Label()
            {
                Text = giaTri,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = mau,
                BackColor = Color.Transparent,
                Location = new Point(0, 27),
                AutoSize = true
            });
            return row;
        }

        private void HienThiGiaDuDoan()
        {
            if (lblGiaDuDoan == null) return;

            if (decimal.TryParse(txtGia.Text.Replace(".", "").Replace(",", "").Trim(), out decimal gia) && gia > 0)
                lblGiaDuDoan.Text = $"≈ {gia:N0} đ/đêm   •   {gia * 2:N0} đ/2 đêm   •   {gia * 7:N0} đ/tuần";
            else
                lblGiaDuDoan.Text = "Nhập giá là số, không cần dấu phân cách nghìn.";
        }

        private void NapDuLieuHienTai(int ma)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT LP.TenLoaiPhong, LP.SoNguoiToiDa, LP.GiaTheoNgay, ISNULL(LP.MoTa, N'') AS MoTa,
                             ISNULL(S.SoPhong, 0) AS SoPhong,
                             ISNULL(S.PhongTrong, 0) AS PhongTrong,
                             ISNULL(S.PhongDangO, 0) AS PhongDangO,
                             ISNULL(S.PhongDaDat, 0) AS PhongDaDat,
                             ISNULL(S.PhongKhac, 0) AS PhongKhac,
                             ISNULL(C.SoDonDat, 0) AS SoDonDat
                      FROM LOAIPHONG LP
                      OUTER APPLY (SELECT COUNT(*) AS SoPhong,
                                                  SUM(CASE WHEN P.TrangThai = N'Trống' THEN 1 ELSE 0 END) AS PhongTrong,
                                                  SUM(CASE WHEN P.TrangThai = N'Đang ở' THEN 1 ELSE 0 END) AS PhongDangO,
                                                  SUM(CASE WHEN P.TrangThai = N'Đã đặt' THEN 1 ELSE 0 END) AS PhongDaDat,
                                                  SUM(CASE WHEN P.TrangThai IN (N'Đang dọn', N'Bảo trì') THEN 1 ELSE 0 END) AS PhongKhac
                                           FROM PHONG P WHERE P.MaLoaiPhong = LP.MaLoaiPhong) S
                      OUTER APPLY (SELECT COUNT(*) AS SoDonDat FROM CHITIETDATPHONG C2
                                    WHERE C2.MaLoaiPhong = LP.MaLoaiPhong) C
                      WHERE LP.MaLoaiPhong = @Ma",
                    new SqlParameter[] { new SqlParameter("@Ma", ma) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Loại phòng này không còn tồn tại.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                    return;
                }

                DataRow r = dt.Rows[0];
                txtTenLoai.Text = r["TenLoaiPhong"].ToString();
                numSoNguoi.Value = Math.Min(numSoNguoi.Maximum,
                    Math.Max(numSoNguoi.Minimum, Convert.ToInt32(r["SoNguoiToiDa"])));
                txtGia.Text = Convert.ToDecimal(r["GiaTheoNgay"]).ToString("N0");
                txtMoTa.Text = r["MoTa"].ToString();
                HienThiGiaDuDoan();

                flowSoLieu.Controls.Clear();
                flowSoLieu.Controls.Add(TaoDongSoLieu("Tổng số phòng của loại này",
                    r["SoPhong"].ToString() + " phòng", UITheme.TextMain));
                flowSoLieu.Controls.Add(TaoDongSoLieu("Trống  •  Đang ở  •  Đã giữ chỗ",
                    $"{r["PhongTrong"]}  •  {r["PhongDangO"]}  •  {r["PhongDaDat"]}", UITheme.TextMain));
                flowSoLieu.Controls.Add(TaoDongSoLieu("Đang dọn / Bảo trì",
                    r["PhongKhac"].ToString() + " phòng", UITheme.TextMain));
                flowSoLieu.Controls.Add(TaoDongSoLieu("Phiếu đặt phòng đã lập",
                    r["SoDonDat"].ToString() + " phiếu", UITheme.Secondary));
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được thông tin loại phòng: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            string ten = txtTenLoai.Text.Trim();
            if (string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Vui lòng nhập tên loại phòng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenLoai.Focus();
                return;
            }

            if (!decimal.TryParse(txtGia.Text.Replace(".", "").Replace(",", "").Trim(), out decimal gia) || gia <= 0)
            {
                MessageBox.Show("Giá mỗi đêm phải là số lớn hơn 0 (VD: 1200000)!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGia.Focus();
                return;
            }

            if (gia > 500_000_000)
            {
                MessageBox.Show("Giá mỗi đêm quá lớn, vui lòng kiểm tra lại số vừa nhập!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGia.Focus();
                return;
            }

            try
            {
                if (ModuleHelper.TrungGiaTri("LOAIPHONG", "TenLoaiPhong", ten, "MaLoaiPhong",
                        maLoaiPhong?.ToString()))
                {
                    MessageBox.Show($"Tên loại phòng '{ten}' đã có trong hệ thống, vui lòng chọn tên khác!",
                        "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenLoai.Focus();
                    return;
                }

                SqlParameter[] pars =
                {
                    new SqlParameter("@Ten", ten),
                    new SqlParameter("@SoNguoi", (int)numSoNguoi.Value),
                    new SqlParameter("@Gia", gia),
                    new SqlParameter("@MoTa", string.IsNullOrWhiteSpace(txtMoTa.Text) ? (object)DBNull.Value : txtMoTa.Text.Trim())
                };

                if (maLoaiPhong == null)
                {
                    DataTable dtMoi = DatabaseHelper.ExecuteQuery(
                        @"INSERT INTO LOAIPHONG (TenLoaiPhong, SoNguoiToiDa, GiaTheoNgay, MoTa)
                          VALUES (@Ten, @SoNguoi, @Gia, @MoTa);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);", pars);
                    MaDaLuu = Convert.ToInt32(dtMoi.Rows[0][0]);
                }
                else
                {
                    Array.Resize(ref pars, pars.Length + 1);
                    pars[pars.Length - 1] = new SqlParameter("@Ma", maLoaiPhong.Value);
                    if (!ModuleHelper.Ghi("Cập nhật loại phòng '" + ten + "'",
                            @"UPDATE LOAIPHONG SET TenLoaiPhong = @Ten, SoNguoiToiDa = @SoNguoi,
                                          GiaTheoNgay = @Gia, MoTa = @MoTa
                                   WHERE MaLoaiPhong = @Ma", pars))
                        return;
                    MaDaLuu = maLoaiPhong.Value;
                }

                TenDaLuu = ten;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không lưu được loại phòng: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
