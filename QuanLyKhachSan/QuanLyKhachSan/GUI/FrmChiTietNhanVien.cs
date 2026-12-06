using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmChiTietNhanVien : Form
    {
        private readonly int maNhanVien;

        public FrmChiTietNhanVien(int maNhanVien)
        {
            this.maNhanVien = maNhanVien;
            InitializeComponent();
            UITheme.ApplyTitleBar(this);
            BoTronAvatar();
            NapHoSo(maNhanVien);
        }

        private void BoTronAvatar()
        {
            using GraphicsPath duongTron = new GraphicsPath();
            duongTron.AddEllipse(0, 0, lblChu.Width, lblChu.Height);
            lblChu.Region = new Region(duongTron);
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnDong_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void NapHoSo(int ma)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT NV.MaNV, NV.HoTen, NV.GioiTinh, NV.NgaySinh, NV.SDT, NV.Email,
                             NV.SoCCCD, NV.TenDangNhap, NV.TrangThai,
                             CV.TenChucVu, QQ.TenQueQuan,
                             ISNULL(DP.SoDon, 0) AS SoDonDat,
                             ISNULL(HD.SoHoaDon, 0) AS SoHoaDon
                      FROM NHANVIEN NV
                      JOIN CHUCVU CV ON NV.MaChucVu = CV.MaChucVu
                      LEFT JOIN QUEQUAN QQ ON NV.MaQueQuan = QQ.MaQueQuan
                      OUTER APPLY (SELECT COUNT(*) AS SoDon FROM DATPHONG WHERE MaNV = NV.MaNV) DP
                      OUTER APPLY (SELECT COUNT(*) AS SoHoaDon FROM HOADON WHERE MaNV = NV.MaNV) HD
                      WHERE NV.MaNV = @Ma",
                    new SqlParameter[] { new SqlParameter("@Ma", ma) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Nhân viên này không còn trong hệ thống.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                    return;
                }

                DataRow r = dt.Rows[0];
                string hoTen = r["HoTen"].ToString() ?? "";
                string chucVu = r["TenChucVu"].ToString() ?? "";

                lblChu.Text = LayChuCaiDau(hoTen);
                lblTen.Text = hoTen;
                lblNhan.Text = chucVu + "  •  Mã NV #" + r["MaNV"];

                txtValMaNV.Text = "#" + r["MaNV"];
                txtValGioiTinh.Text = r["GioiTinh"] == DBNull.Value ? "Chưa rõ" : r["GioiTinh"].ToString();
                txtValNgaySinh.Text = r["NgaySinh"] == DBNull.Value ? "Chưa cập nhật"
                    : Convert.ToDateTime(r["NgaySinh"]).ToString("dd/MM/yyyy");
                txtValSDT.Text = r["SDT"].ToString();
                txtValEmail.Text = r["Email"] == DBNull.Value ? "Chưa có" : r["Email"].ToString();
                txtValCCCD.Text = r["SoCCCD"] == DBNull.Value ? "Chưa cập nhật" : r["SoCCCD"].ToString();
                txtValQueQuan.Text = r["TenQueQuan"] == DBNull.Value ? "Chưa cập nhật" : r["TenQueQuan"].ToString();

                txtValTenDN.Text = r["TenDangNhap"].ToString();
                txtValChucVu.Text = chucVu;
                txtValTrangThai.Text = r["TrangThai"].ToString() ?? "";
                txtValDonDat.Text = r["SoDonDat"] + " phiếu";
                txtValHoaDon.Text = r["SoHoaDon"] + " hóa đơn";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được hồ sơ nhân viên: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private static string LayChuCaiDau(string hoTen)
        {
            string[] tu = hoTen.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (tu.Length == 0) return "?";
            if (tu.Length == 1) return char.ToUpperInvariant(tu[0][0]).ToString();
            return char.ToUpperInvariant(tu[tu.Length - 2][0])
                 + char.ToUpperInvariant(tu[tu.Length - 1][0]).ToString();
        }
    }
}
