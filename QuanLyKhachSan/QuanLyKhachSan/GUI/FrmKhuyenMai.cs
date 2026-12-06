using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmKhuyenMai : Form
    {
        private readonly int? maKM;
        private bool cheDoChiXem;

        public string TenDaLuu { get; private set; } = "";
        public int MaDaLuu { get; private set; }

        public FrmKhuyenMai()
        {
            maKM = null;
            cheDoChiXem = false;
            InitializeComponent();
            CauHinhCheDo();
        }

        public FrmKhuyenMai(int maKM)
        {
            this.maKM = maKM;
            cheDoChiXem = false;
            InitializeComponent();
            CauHinhCheDo();
        }

        public FrmKhuyenMai(int maKM, bool chiXem)
        {
            this.maKM = maKM;
            cheDoChiXem = chiXem;
            InitializeComponent();
            CauHinhCheDo();
        }

        private void CauHinhCheDo()
        {
            UITheme.ApplyTitleBar(this);
            bool themMoi = maKM == null;
            Text = themMoi ? "Thêm khuyến mãi mới"
                 : cheDoChiXem ? "Chi tiết khuyến mãi" : "Cập nhật khuyến mãi";
            lblHeaderTitle.Text = themMoi ? "THÊM KHUYẾN MÃI MỚI"
                                : cheDoChiXem ? "CHI TIẾT KHUYẾN MÃI" : "CẬP NHẬT KHUYẾN MÃI";
            lblHeaderSubtitle.Text = themMoi
                ? "Khai báo chương trình giảm giá áp dụng khi thanh toán"
                : cheDoChiXem
                    ? "Xem thông tin và hiệu quả sử dụng; bấm nút Sửa nếu cần chỉnh"
                    : "Thay đổi chỉ áp dụng cho hóa đơn lập sau, hóa đơn cũ giữ nguyên mức giảm";
            grpSoLieu.Text = themMoi ? "Lưu ý khi tạo" : "Hiệu quả khuyến mãi";
            btnLuu.Text = themMoi ? "Lưu khuyến mãi" : "Cập nhật";
            DatCheDoChiXem(cheDoChiXem);
        }

        private void FrmKhuyenMai_Load(object? sender, EventArgs e)
        {
            if (maKM == null)
            {
                cbTrangThai.SelectedIndex = 0;
                dtpBatDau.Value = DateTime.Today;
                dtpKetThuc.Value = DateTime.Today.AddMonths(1);
                flowSoLieu.Controls.Clear();
            }
            else NapDuLieuHienTai(maKM.Value);
        }

        private void BtnSua_Click(object? sender, EventArgs e) => ChuyenSangCheDoSua();

        private void BtnDong_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private static Panel TaoDongSoLieu(string nhan, string giaTri, Color mau)
        {
            Panel row = new Panel() { Width = 250, Height = 54, Margin = new Padding(0, 0, 0, 4), BackColor = SystemColors.Control };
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
                Location = new Point(0, 26),
                AutoSize = true
            });
            return row;
        }

        private void DatCheDoChiXem(bool chiXem)
        {
            cheDoChiXem = chiXem;

            foreach (Control c in new Control[] { txtTenKM, txtPhanTram, dtpBatDau, dtpKetThuc, cbTrangThai })
                c.Enabled = !chiXem;

            btnLuu.Visible = !chiXem;
            btnSua.Visible = chiXem;

            AcceptButton = chiXem ? btnSua : btnLuu;
            CancelButton = btnDong;

            if (!chiXem)
            {
                Text = maKM == null ? "Thêm khuyến mãi mới" : "Cập nhật khuyến mãi";
                lblHeaderSubtitle.Text = maKM == null
                    ? "Khai báo chương trình giảm giá áp dụng khi thanh toán"
                    : "Thay đổi chỉ áp dụng cho hóa đơn lập sau, hóa đơn cũ giữ nguyên mức giảm";
                txtTenKM.Focus();
            }
        }

        private void ChuyenSangCheDoSua()
        {
            DatCheDoChiXem(false);
            btnLuu.Text = "Cập nhật";
        }

        private static string TinhHieuLuc(DateTime batDau, DateTime ketThuc, string trangThai)
        {
            if (!string.IsNullOrEmpty(trangThai) && trangThai != "Hoạt động") return "Ngưng áp dụng";
            if (DateTime.Now < batDau) return "Sắp diễn ra";
            if (DateTime.Now > ketThuc) return "Hết hạn";
            return "Đang áp dụng";
        }

        private static Color MauHieuLuc(string hieuLuc) => hieuLuc switch
        {
            "Đang áp dụng" => UITheme.Primary,
            "Sắp diễn ra" => UITheme.Info,
            "Hết hạn" => UITheme.Amber,
            "Ngưng áp dụng" => UITheme.TextMuted,
            _ => UITheme.TextMain
        };

        private void NapDuLieuHienTai(int ma)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT KM.TenKM, KM.PhanTramGiam, KM.NgayBatDau, KM.NgayKetThuc,
                             ISNULL(KM.TrangThai, N'Hoạt động') AS TrangThai,
                             ISNULL(S.SoHoaDon, 0) AS SoHoaDon,
                             ISNULL(S.TongGiam, 0) AS TongGiam,
                             S.GanNhat
                      FROM KHUYENMAI KM
                      OUTER APPLY (SELECT COUNT(*) AS SoHoaDon,
                                          SUM(TienGiam) AS TongGiam,
                                          MAX(NgayLap) AS GanNhat
                                   FROM HOADON WHERE MaKM = KM.MaKM) S
                      WHERE KM.MaKM = @Ma",
                    new SqlParameter[] { new SqlParameter("@Ma", ma) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Khuyến mãi này không còn tồn tại.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                    return;
                }

                DataRow r = dt.Rows[0];
                DateTime batDau = Convert.ToDateTime(r["NgayBatDau"]);
                DateTime ketThuc = Convert.ToDateTime(r["NgayKetThuc"]);
                string trangThai = r["TrangThai"].ToString() ?? "";

                txtTenKM.Text = r["TenKM"].ToString();
                txtPhanTram.Text = Convert.ToDecimal(r["PhanTramGiam"]).ToString("0.##");
                dtpBatDau.Value = batDau;
                dtpKetThuc.Value = ketThuc;
                cbTrangThai.SelectedIndex = trangThai == "Hoạt động" ? 0 : 1;

                int soHoaDon = Convert.ToInt32(r["SoHoaDon"]);
                string hieuLuc = TinhHieuLuc(batDau, ketThuc, trangThai);

                flowSoLieu.Controls.Clear();
                flowSoLieu.Controls.Add(TaoDongSoLieu("Lượt áp dụng",
                    soHoaDon + " hóa đơn", UITheme.TextMain));
                flowSoLieu.Controls.Add(TaoDongSoLieu("Tổng tiền đã giảm",
                    Convert.ToDecimal(r["TongGiam"]).ToString("N0") + " đ", UITheme.Amber));
                flowSoLieu.Controls.Add(TaoDongSoLieu("Hóa đơn gần nhất",
                    r["GanNhat"] == DBNull.Value
                        ? "Chưa áp dụng lần nào"
                        : Convert.ToDateTime(r["GanNhat"]).ToString("dd/MM/yyyy"),
                    UITheme.Secondary));
                flowSoLieu.Controls.Add(TaoDongSoLieu("Hiệu lực hôm nay",
                    hieuLuc, MauHieuLuc(hieuLuc)));
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được thông tin khuyến mãi: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            string tenKM = txtTenKM.Text.Trim();

            if (string.IsNullOrEmpty(tenKM))
            {
                MessageBox.Show("Vui lòng nhập tên khuyến mãi!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKM.Focus();
                return;
            }

            string phanTramText = txtPhanTram.Text.Trim().Replace("%", "").Trim().Replace(',', '.');
            if (!decimal.TryParse(phanTramText, NumberStyles.Number, CultureInfo.InvariantCulture,
                    out decimal phanTram))
            {
                MessageBox.Show("Giảm giá phải là số hợp lệ (ví dụ 15 hoặc 12.5)!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhanTram.Focus();
                return;
            }
            if (phanTram <= 0 || phanTram > 100)
            {
                MessageBox.Show("Giảm giá phải lớn hơn 0 và không vượt quá 100%!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhanTram.Focus();
                return;
            }

            DateTime ngayBatDau = dtpBatDau.Value.Date;
            DateTime ngayKetThuc = dtpKetThuc.Value.Date;
            if (ngayKetThuc < ngayBatDau)
            {
                MessageBox.Show("Ngày kết thúc phải bằng hoặc sau ngày bắt đầu!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpKetThuc.Focus();
                return;
            }

            if (cbTrangThai.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn trạng thái khuyến mãi!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbTrangThai.Focus();
                return;
            }

            try
            {
                string? maHienTai = maKM?.ToString();
                if (ModuleHelper.TrungGiaTri("KHUYENMAI", "TenKM", tenKM, "MaKM", maHienTai))
                {
                    MessageBox.Show($"Khuyến mãi '{tenKM}' đã tồn tại!", "Trùng dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenKM.Focus();
                    return;
                }

                SqlParameter[] pars =
                {
                    new SqlParameter("@TenKM", tenKM),
                    new SqlParameter("@PhanTramGiam", phanTram),
                    new SqlParameter("@NgayBatDau", ngayBatDau),
                    new SqlParameter("@NgayKetThuc", ngayKetThuc.AddDays(1).AddSeconds(-1)),
                    new SqlParameter("@TrangThai", cbTrangThai.Text)
                };

                if (maKM == null)
                {
                    DataTable dtMoi = DatabaseHelper.ExecuteQuery(
                        @"INSERT INTO KHUYENMAI (TenKM, PhanTramGiam, NgayBatDau, NgayKetThuc, TrangThai)
                          VALUES (@TenKM, @PhanTramGiam, @NgayBatDau, @NgayKetThuc, @TrangThai);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);", pars);
                    MaDaLuu = Convert.ToInt32(dtMoi.Rows[0][0]);
                }
                else
                {
                    Array.Resize(ref pars, pars.Length + 1);
                    pars[pars.Length - 1] = new SqlParameter("@MaKM", maKM.Value);
                    if (!ModuleHelper.Ghi("Cập nhật khuyến mãi '" + tenKM + "'",
                            @"UPDATE KHUYENMAI SET TenKM = @TenKM, PhanTramGiam = @PhanTramGiam,
                                                   NgayBatDau = @NgayBatDau, NgayKetThuc = @NgayKetThuc,
                                                   TrangThai = @TrangThai
                              WHERE MaKM = @MaKM", pars))
                        return;
                    MaDaLuu = maKM.Value;
                }

                TenDaLuu = tenKM;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không lưu được khuyến mãi: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
