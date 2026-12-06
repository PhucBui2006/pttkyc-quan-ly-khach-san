using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmDichVu : Form
    {
        private readonly int? maDV;
        private bool cheDoChiXem;

        public string TenDaLuu { get; private set; } = "";
        public int MaDaLuu { get; private set; }

        public FrmDichVu()
        {
            maDV = null;
            cheDoChiXem = false;
            InitializeComponent();
            CauHinhCheDo();
        }

        public FrmDichVu(int maDV)
        {
            this.maDV = maDV;
            cheDoChiXem = false;
            InitializeComponent();
            CauHinhCheDo();
        }

        public FrmDichVu(int maDV, bool chiXem)
        {
            this.maDV = maDV;
            cheDoChiXem = chiXem;
            InitializeComponent();
            CauHinhCheDo();
        }

        private void CauHinhCheDo()
        {
            UITheme.ApplyTitleBar(this);
            bool themMoi = maDV == null;
            Text = themMoi ? "Thêm dịch vụ mới"
                 : cheDoChiXem ? "Chi tiết dịch vụ" : "Cập nhật dịch vụ";
            lblHeaderTitle.Text = themMoi ? "THÊM DỊCH VỤ MỚI"
                                : cheDoChiXem ? "CHI TIẾT DỊCH VỤ" : "CẬP NHẬT DỊCH VỤ";
            lblHeaderSubtitle.Text = themMoi
                ? "Khai báo dịch vụ để ghi nhận khi khách sử dụng"
                : cheDoChiXem
                    ? "Xem thông tin và lượt sử dụng; bấm nút Sửa nếu cần chỉnh"
                    : "Đơn giá mới chỉ áp dụng cho các lượt dùng sau, hóa đơn đã lập giữ nguyên giá cũ";
            grpSoLieu.Text = themMoi ? "Sau khi lưu" : "Sử dụng dịch vụ";
            btnLuu.Text = themMoi ? "Lưu dịch vụ" : "Cập nhật";
            DatCheDoChiXem(cheDoChiXem);
        }

        private void FrmDichVu_Load(object? sender, EventArgs e)
        {
            UITheme.DinhDangTienKhiNhap(txtDonGia);
            if (maDV == null) cbTrangThai.SelectedIndex = 0;
            else NapDuLieuHienTai(maDV.Value);
        }

        private void BtnSua_Click(object? sender, EventArgs e) => ChuyenSangCheDoSua();

        private void BtnDong_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private static Panel TaoDongSoLieu(string nhan, string giaTri, Color mau)
        {
            Panel row = new Panel() { Width = 246, Height = 54, Margin = new Padding(0, 0, 0, 4), BackColor = SystemColors.Control };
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

            foreach (Control c in new Control[] { txtTenDV, txtDonViTinh, txtDonGia, cbTrangThai })
                c.Enabled = !chiXem;

            btnLuu.Visible = !chiXem;
            btnSua.Visible = chiXem;

            AcceptButton = chiXem ? btnSua : btnLuu;
            CancelButton = btnDong;

            if (!chiXem)
            {
                Text = maDV == null ? "Thêm dịch vụ mới" : "Cập nhật dịch vụ";
                lblHeaderSubtitle.Text = maDV == null
                    ? "Khai báo dịch vụ để ghi nhận khi khách sử dụng"
                    : "Đơn giá mới chỉ áp dụng cho các lượt dùng sau, hóa đơn đã lập giữ nguyên giá cũ";
                txtTenDV.Focus();
            }
        }

        private void ChuyenSangCheDoSua()
        {
            DatCheDoChiXem(false);
            btnLuu.Text = "Cập nhật";
        }

        private void NapDuLieuHienTai(int ma)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT DV.TenDV, DV.DonViTinh, DV.DonGia,
                             ISNULL(DV.TrangThai, N'Hoạt động') AS TrangThai,
                             ISNULL(S.SoLanDung, 0) AS SoLanDung,
                             S.LanDungGanNhat,
                             ISNULL(S.TongDoanhThu, 0) AS TongDoanhThu
                      FROM DICHVU DV
                      OUTER APPLY (SELECT COUNT(*) AS SoLanDung,
                                          MAX(ThoiGian) AS LanDungGanNhat,
                                          SUM(SoLuong * DonGia) AS TongDoanhThu
                                   FROM SUDUNGDICHVU WHERE MaDV = DV.MaDV) S
                      WHERE DV.MaDV = @Ma",
                    new SqlParameter[] { new SqlParameter("@Ma", ma) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Dịch vụ này không còn tồn tại.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                    return;
                }

                DataRow r = dt.Rows[0];
                txtTenDV.Text = r["TenDV"].ToString();
                txtDonViTinh.Text = r["DonViTinh"].ToString();
                txtDonGia.Text = Convert.ToDecimal(r["DonGia"]).ToString("N0");
                ModuleHelper.SetComboByText(cbTrangThai, r["TrangThai"].ToString() ?? "");

                flowSoLieu.Controls.Clear();
                flowSoLieu.Controls.Add(TaoDongSoLieu("Lượt sử dụng",
                    r["SoLanDung"].ToString() + " lượt", UITheme.TextMain));
                flowSoLieu.Controls.Add(TaoDongSoLieu("Tổng doanh thu",
                    Convert.ToDecimal(r["TongDoanhThu"]).ToString("N0") + " đ", UITheme.TextMain));
                flowSoLieu.Controls.Add(TaoDongSoLieu("Lần dùng gần nhất",
                    r["LanDungGanNhat"] == DBNull.Value
                        ? "Chưa dùng lần nào"
                        : Convert.ToDateTime(r["LanDungGanNhat"]).ToString("dd/MM/yyyy"),
                    UITheme.Secondary));
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được thông tin dịch vụ: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            string tenDV = txtTenDV.Text.Trim();
            string donViTinh = txtDonViTinh.Text.Trim();

            if (string.IsNullOrEmpty(tenDV) || string.IsNullOrEmpty(donViTinh))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên dịch vụ và Đơn vị tính!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string rawGia = txtDonGia.Text.Replace(".", "").Replace(",", "").Trim();
            if (!decimal.TryParse(rawGia, out decimal donGia))
            {
                MessageBox.Show("Đơn giá phải là số hợp lệ!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return;
            }
            if (donGia < 0)
            {
                MessageBox.Show("Đơn giá không được âm!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return;
            }

            if (cbTrangThai.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn trạng thái dịch vụ!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbTrangThai.Focus();
                return;
            }

            try
            {
                string? maHienTai = maDV?.ToString();
                if (ModuleHelper.TrungGiaTri("DICHVU", "TenDV", tenDV, "MaDV", maHienTai))
                {
                    MessageBox.Show($"Dịch vụ '{tenDV}' đã tồn tại!", "Trùng dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDV.Focus();
                    return;
                }

                SqlParameter[] pars =
                {
                    new SqlParameter("@TenDV", tenDV),
                    new SqlParameter("@DonViTinh", donViTinh),
                    new SqlParameter("@DonGia", donGia),
                    new SqlParameter("@TrangThai", cbTrangThai.Text)
                };

                if (maDV == null)
                {
                    DataTable dtMoi = DatabaseHelper.ExecuteQuery(
                        @"INSERT INTO DICHVU (TenDV, DonViTinh, DonGia, TrangThai)
                          VALUES (@TenDV, @DonViTinh, @DonGia, @TrangThai);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);", pars);
                    MaDaLuu = Convert.ToInt32(dtMoi.Rows[0][0]);
                }
                else
                {
                    Array.Resize(ref pars, pars.Length + 1);
                    pars[pars.Length - 1] = new SqlParameter("@MaDV", maDV.Value);
                    if (!ModuleHelper.Ghi("Cập nhật dịch vụ '" + tenDV + "'",
                            @"UPDATE DICHVU SET TenDV = @TenDV, DonViTinh = @DonViTinh,
                                                DonGia = @DonGia, TrangThai = @TrangThai
                              WHERE MaDV = @MaDV", pars))
                        return;
                    MaDaLuu = maDV.Value;
                }

                TenDaLuu = tenDV;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không lưu được dịch vụ: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
