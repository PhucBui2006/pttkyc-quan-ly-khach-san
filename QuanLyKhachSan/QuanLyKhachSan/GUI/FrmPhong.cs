using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmPhong : Form
    {
        private readonly int soPhongToiDaMotTang = CauHinhHeThong.LaySoPhongToiDaMotTang();
        public int SoPhongToiDaMotTang => soPhongToiDaMotTang;

        private readonly int? maPhong;

        private record PhongHienCo(int MaPhong, int MaTang, int SoPhong);
        private readonly List<PhongHienCo> danhSachPhong = new List<PhongHienCo>();
        private readonly Dictionary<int, int> soTangTheoMa = new Dictionary<int, int>();

        public string SoPhongDaLuu { get; private set; } = "";
        public int MaDaLuu { get; private set; }

        public FrmPhong()
        {
            maPhong = null;
            InitializeComponent();
            CauHinhCheDo();
        }

        public FrmPhong(int maPhong)
        {
            this.maPhong = maPhong;
            InitializeComponent();
            CauHinhCheDo();
        }

        private void CauHinhCheDo()
        {
            UITheme.ApplyTitleBar(this);
            bool themMoi = maPhong == null;
            Text = themMoi ? "Thêm phòng mới" : "Cập nhật phòng";
            lblHeaderTitle.Text = themMoi ? "THÊM PHÒNG MỚI" : "CẬP NHẬT THÔNG TIN PHÒNG";
            lblHeaderSubtitle.Text = themMoi
                ? $"Đánh số phòng theo tầng: tầng 1 là 101–{100 + soPhongToiDaMotTang}, tầng 2 là 201–{200 + soPhongToiDaMotTang}, mỗi tầng tối đa {soPhongToiDaMotTang} phòng"
                : "Số phòng và tầng chỉ đổi được khi phòng không còn khách ở trong";
            btnLuu.Text = themMoi ? "Lưu phòng" : "Cập nhật";
        }

        private void FrmPhong_Load(object sender, EventArgs e)
        {
            btnLaySo.Enabled = false;
            btnLaySo.Visible = false;

            NapDanhMuc();
            if (maPhong == null) cbTrangThai.SelectedIndex = 0;
            else NapPhongHienTai(maPhong.Value);
            CapNhatGoiY();
        }

        private void TxtSoPhong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void TxtSoPhong_TextChanged(object sender, EventArgs e)
        {
            CapNhatGoiY();
        }

        private void CbTang_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatGoiY();
        }

        private void BtnLaySo_Click(object sender, EventArgs e)
        {
            if (btnLaySo.Tag is int so)
            {
                txtSoPhong.Text = so.ToString();
                txtSoPhong.Focus();
                txtSoPhong.SelectionStart = txtSoPhong.Text.Length;
            }
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private static int? LayMa(object giaTri, string tenCot)
        {
            if (giaTri == null) return null;
            if (giaTri is IConvertible) return Convert.ToInt32(giaTri);
            if (giaTri is DataRowView dong && dong[tenCot] != DBNull.Value)
                return Convert.ToInt32(dong[tenCot]);
            return null;
        }


        private void NapDanhMuc()
        {
            cbTang.DataSource = DatabaseHelper.ExecuteQuery(
                @"SELECT MaTang, TenTang FROM TANG
                  ORDER BY TRY_CAST(SUBSTRING(TenTang, PATINDEX('%[0-9]%', TenTang), 10) AS INT), TenTang");
            cbTang.DisplayMember = "TenTang";
            cbTang.ValueMember = "MaTang";

            DataTable dtTang = DatabaseHelper.ExecuteQuery("SELECT MaTang, TenTang FROM TANG");
            soTangTheoMa.Clear();
            foreach (DataRow r in dtTang.Rows)
            {
                int? so = LaySoTang(r["TenTang"].ToString());
                if (so != null) soTangTheoMa[Convert.ToInt32(r["MaTang"])] = so.Value;
            }

            cbLoaiPhong.DataSource = DatabaseHelper.ExecuteQuery(
                @"SELECT MaLoaiPhong, TenLoaiPhong + N' · ' + CAST(SoNguoiToiDa AS NVARCHAR(5))
                                          + N' người · ' + FORMAT(GiaTheoNgay / 1000, 'N0', 'vi-VN') + N'k' AS TenLoai
                  FROM LOAIPHONG ORDER BY GiaTheoNgay ASC");
            cbLoaiPhong.DisplayMember = "TenLoai";
            cbLoaiPhong.ValueMember = "MaLoaiPhong";
            if (maPhong == null) cbLoaiPhong.SelectedIndex = 0;

            DataTable dtPhong = DatabaseHelper.ExecuteQuery("SELECT MaPhong, MaTang, SoPhong FROM PHONG");
            danhSachPhong.Clear();
            foreach (DataRow r in dtPhong.Rows)
            {
                if (int.TryParse(r["SoPhong"].ToString().Trim(), out int so))
                    danhSachPhong.Add(new PhongHienCo(Convert.ToInt32(r["MaPhong"]),
                        Convert.ToInt32(r["MaTang"]), so));
            }
        }

        private void NapPhongHienTai(int ma)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT P.SoPhong, P.MaTang, T.TenTang, P.MaLoaiPhong, P.TrangThai,
                             ISNULL(D.SoDonDat, 0) AS SoDonDat,
                             ISNULL(S.SoPhieu, 0) AS SoPhieu,
                             ISNULL(S.DangO, 0) AS DangO
                      FROM PHONG P
                      JOIN TANG T ON P.MaTang = T.MaTang
                      OUTER APPLY (SELECT COUNT(*) AS SoDonDat FROM CHITIETDATPHONG C WHERE C.MaPhong = P.MaPhong) D
                      OUTER APPLY (SELECT COUNT(*) AS SoPhieu,
                                                  SUM(CASE WHEN PL.TrangThai = N'Đang lưu trú' THEN 1 ELSE 0 END) AS DangO
                                           FROM PHIEULUUTRU PL WHERE PL.MaPhong = P.MaPhong) S
                      WHERE P.MaPhong = @Ma",
                    new SqlParameter[] { new SqlParameter("@Ma", ma) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Phòng này không còn trong danh sách.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                    return;
                }

                DataRow r = dt.Rows[0];
                txtSoPhong.Text = r["SoPhong"].ToString();
                cbTang.SelectedValue = Convert.ToInt32(r["MaTang"]);
                cbLoaiPhong.SelectedValue = Convert.ToInt32(r["MaLoaiPhong"]);

                string trangThai = r["TrangThai"].ToString();
                int viTri = cbTrangThai.Items.IndexOf(trangThai);
                if (viTri >= 0)
                {
                    cbTrangThai.SelectedIndex = viTri;
                }
                else
                {
                    cbTrangThai.Items.Add(trangThai);
                    cbTrangThai.SelectedIndex = cbTrangThai.Items.Count - 1;
                    cbTrangThai.Enabled = false;
                }

                flowPhai.Controls.Add(TaoDongSoLieu("Phiếu đặt phòng đã lập",
                    r["SoDonDat"].ToString() + " phiếu", UITheme.Secondary));
                flowPhai.Controls.Add(TaoDongSoLieu("Phiếu lưu trú  •  đang có khách",
                    $"{r["SoPhieu"]}  •  {r["DangO"]}", UITheme.TextMain));
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được thông tin phòng: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }


        private void CapNhatGoiY()
        {
            if (lblQuyTac == null) return;

            int? maTang = LayMa(cbTang.SelectedValue, "MaTang");

            if (maTang == null || !soTangTheoMa.TryGetValue(maTang.Value, out int soTang))
            {
                lblQuyTac.Text = "Chọn tầng để xem dãy số phòng được phép.";
                lblDanhSach.Text = "";
                btnLaySo.Visible = false;
                return;
            }

            int dau = soTang * 100 + 1;
            int cuoi = soTang * 100 + SoPhongToiDaMotTang;
            lblQuyTac.Text = $"Tầng {soTang} nhận các số {dau} → {cuoi}";

            List<int> dangDung = danhSachPhong
                .Where(p => p.MaTang == maTang.Value && p.MaPhong != maPhong)
                .Select(p => p.SoPhong)
                .OrderBy(s => s)
                .ToList();

            lblDanhSach.Text = $"Tầng này đã có {dangDung.Count}/{SoPhongToiDaMotTang} phòng:\n"
                + (dangDung.Count == 0 ? "(chưa có phòng nào)" : string.Join(", ", dangDung));

            int? soTrong = null;
            for (int i = 1; i <= SoPhongToiDaMotTang; i++)
            {
                if (!dangDung.Contains(soTang * 100 + i))
                {
                    soTrong = soTang * 100 + i;
                    break;
                }
            }

            if (soTrong == null)
            {
                btnLaySo.Visible = false;
                lblDanhSach.Text += $"\nTầng {soTang} đã kín {SoPhongToiDaMotTang} phòng theo quy định.";
                return;
            }

            btnLaySo.Visible = maPhong == null;
            btnLaySo.Enabled = true;
            btnLaySo.Tag = soTrong.Value;
            btnLaySo.Text = $"Dùng số {soTrong}";
        }


        private static int? LaySoTang(string tenTang)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in tenTang ?? "")
                if (char.IsDigit(c)) sb.Append(c);
            return sb.Length > 0 && int.TryParse(sb.ToString(), out int kq) && kq > 0 ? kq : (int?)null;
        }

        private bool KiemTraSoPhong(string soPhong, out string thongBao)
        {
            thongBao = "";
            string tenTang = cbTang.Text;

            if (soPhong.Length == 0)
            {
                thongBao = "Vui lòng nhập số phòng (VD: 101).";
                return false;
            }
            if (soPhong.Any(c => !char.IsDigit(c)))
            {
                thongBao = $"Số phòng '{soPhong}' phải chỉ gồm chữ số, không có chữ hay dấu cách.";
                return false;
            }
            if (!int.TryParse(soPhong, out int giaTri) || giaTri <= 0)
            {
                thongBao = $"Số phòng '{soPhong}' không hợp lệ.";
                return false;
            }
            int? maTangChon = LayMa(cbTang.SelectedValue, "MaTang");
            if (maTangChon == null)
            {
                thongBao = "Vui lòng chọn tầng cho phòng.";
                return false;
            }

            if (!soTangTheoMa.TryGetValue(maTangChon.Value, out int soTang))
            {
                thongBao = $"Tầng '{tenTang}' không có số thứ tự trong tên nên không kiểm tra được cách đánh số.\n"
                    + "Đổi tên tầng thành dạng có chữ số (VD: Tầng 3) rồi thử lại.";
                return false;
            }

            int tangCuaSo = giaTri / 100;
            int thuTu = giaTri % 100;
            int dau = soTang * 100 + 1;
            int cuoi = soTang * 100 + SoPhongToiDaMotTang;

            if (tangCuaSo == 0)
            {
                thongBao = $"Số {soPhong} thiếu phần tầng đứng trước.\n"
                    + $"Cách đánh số: số tầng + thứ tự phòng, VD {soTang}01 là phòng đầu tiên của {tenTang}.";
                return false;
            }
            if (tangCuaSo != soTang)
            {
                thongBao = $"Số {soPhong} là phòng của tầng {tangCuaSo}, không thuộc {tenTang} "
                    + $"(chỉ nhận {dau}–{cuoi}).\n\nNếu đúng là muốn để tầng {tangCuaSo}, hãy đổi lại ô Tầng.";
                return false;
            }
            if (thuTu == 0)
            {
                thongBao = $"Không có phòng mang số kết thúc bằng 00. {tenTang} đánh số từ {dau} đến {cuoi}.";
                return false;
            }
            if (thuTu > SoPhongToiDaMotTang)
            {
                thongBao = $"Mỗi tầng tối đa {SoPhongToiDaMotTang} phòng, nên {tenTang} chỉ đến số {cuoi}.\n"
                    + $"Bạn vừa nhập {soPhong} (phòng thứ {thuTu} của tầng).";
                return false;
            }

            if (danhSachPhong.Any(p => p.SoPhong == giaTri && p.MaPhong != maPhong))
            {
                thongBao = $"Số phòng {soPhong} đã có phòng khác đang dùng, vui lòng chọn số khác.";
                return false;
            }

            return true;
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            string soPhong = txtSoPhong.Text.Trim();
            if (!KiemTraSoPhong(soPhong, out string thongBao))
            {
                MessageBox.Show(thongBao, "Số phòng không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoPhong.Focus();
                txtSoPhong.SelectAll();
                return;
            }

            soPhong = int.Parse(soPhong).ToString();
            txtSoPhong.Text = soPhong;

            int? maTang = LayMa(cbTang.SelectedValue, "MaTang");
            int? maLoaiPhong = LayMa(cbLoaiPhong.SelectedValue, "MaLoaiPhong");
            if (maTang == null)
            {
                MessageBox.Show("Vui lòng chọn tầng cho phòng.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbTang.Focus();
                return;
            }
            if (maLoaiPhong == null)
            {
                MessageBox.Show("Vui lòng chọn loại phòng.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbLoaiPhong.Focus();
                return;
            }

            string trangThai = cbTrangThai.Text;
            if (string.IsNullOrEmpty(trangThai))
            {
                MessageBox.Show("Vui lòng chọn trạng thái phòng.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (maPhong != null && !CanDoiSoHoacTang(maPhong.Value, maTang.Value, soPhong, out string lyDo))
                {
                    MessageBox.Show(lyDo, "Không thể thay đổi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SqlParameter[] pars =
                {
                    new SqlParameter("@SoPhong", soPhong),
                    new SqlParameter("@MaTang", maTang),
                    new SqlParameter("@MaLoaiPhong", maLoaiPhong),
                    new SqlParameter("@TrangThai", trangThai)
                };

                if (maPhong == null)
                {
                    DataTable dtMoi = DatabaseHelper.ExecuteQuery(
                        @"INSERT INTO PHONG (SoPhong, MaTang, MaLoaiPhong, TrangThai)
                          VALUES (@SoPhong, @MaTang, @MaLoaiPhong, @TrangThai);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);", pars);
                    MaDaLuu = Convert.ToInt32(dtMoi.Rows[0][0]);
                }
                else
                {
                    List<SqlParameter> danhSach = new List<SqlParameter>(pars)
                    {
                        new SqlParameter("@Ma", maPhong.Value)
                    };
                    if (!ModuleHelper.Ghi("Cập nhật phòng " + soPhong,
                            @"UPDATE PHONG SET SoPhong = @SoPhong, MaTang = @MaTang,
                                      MaLoaiPhong = @MaLoaiPhong,
                                      TrangThai = CASE WHEN EXISTS (SELECT 1 FROM PHIEULUUTRU PL
                                                                    WHERE PL.MaPhong = PHONG.MaPhong
                                                                      AND PL.TrangThai = N'Đang lưu trú')
                                                       THEN N'Đang ở'
                                                       WHEN @TrangThai = N'Trống'
                                                        AND EXISTS (SELECT 1 FROM CHITIETDATPHONG CT
                                                                    JOIN DATPHONG DP ON DP.MaDatPhong = CT.MaDatPhong
                                                                    WHERE CT.MaPhong = PHONG.MaPhong
                                                                      AND DP.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')
                                                                      AND CT.NgayTraDuKien > GETDATE())
                                                       THEN N'Đã đặt' ELSE @TrangThai END
                               WHERE MaPhong = @Ma", danhSach.ToArray()))
                        return;

                    if (trangThai == "Trống" && DatabaseHelper.CoDonDatTruocHoatDong(maPhong.Value))
                    {
                        MessageBox.Show("Phòng này vẫn còn đơn đặt trước còn hiệu lực nên hệ thống giữ trạng thái 'Đã đặt' thay vì 'Trống'.",
                            "Giữ lịch đặt phòng", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    MaDaLuu = maPhong.Value;
                }

                SoPhongDaLuu = soPhong;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không lưu được phòng: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool CanDoiSoHoacTang(int ma, int maTangMoi, string soPhongMoi, out string lyDo)
        {
            lyDo = "";

            DataTable dt = DatabaseHelper.ExecuteQuery(
                @"SELECT P.SoPhong, P.MaTang,
                         ISNULL(S.DangO, 0) AS DangO,
                         ISNULL(D.ChuaTra, 0) AS ChuaTra
                  FROM PHONG P
                  OUTER APPLY (SELECT COUNT(*) AS DangO FROM PHIEULUUTRU PL
                                WHERE PL.MaPhong = P.MaPhong AND PL.TrangThai = N'Đang lưu trú') S
                  OUTER APPLY (SELECT COUNT(*) AS ChuaTra FROM CHITIETDATPHONG C
                                JOIN DATPHONG DP ON C.MaDatPhong = DP.MaDatPhong
                                WHERE C.MaPhong = P.MaPhong
                                  AND DP.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')) D
                  WHERE P.MaPhong = @Ma",
                new SqlParameter[] { new SqlParameter("@Ma", ma) });

            if (dt.Rows.Count == 0)
            {
                lyDo = "Phòng này không còn trong danh sách, vui lòng tải lại.";
                return false;
            }

            int dangO = Convert.ToInt32(dt.Rows[0]["DangO"]);
            int chuaTra = Convert.ToInt32(dt.Rows[0]["ChuaTra"]);
            bool doiSo = dt.Rows[0]["SoPhong"].ToString().Trim() != soPhongMoi;
            bool doiTang = Convert.ToInt32(dt.Rows[0]["MaTang"]) != maTangMoi;

            if ((doiSo || doiTang) && dangO > 0)
            {
                lyDo = $"Phòng này đang có {dangO} phiếu lưu trú chưa trả phòng.\n\n"
                    + "Phải trả phòng xong mới đổi được số phòng hoặc chuyển tầng, nếu không phiếu đang ở sẽ chỉ vào sai phòng.";
                return false;
            }
            if (doiTang && chuaTra > 0)
            {
                lyDo = $"Phòng này còn {chuaTra} lượt đặt đang hiệu lực (chờ xác nhận / đã xác nhận).\n\n"
                    + "Chuyển tầng lúc này sẽ khiến các phiếu đó trỏ sang tầng khác; hãy cho khách trả phòng hoặc "
                    + "hủy đặt trước rồi mới chuyển.";
                return false;
            }
            return true;
        }


        private Panel TaoDongSoLieu(string nhan, string giaTri, Color mau)
        {
            Panel row = new Panel() { Width = 250, Height = 52, Margin = new Padding(0, 4, 0, 0), BackColor = SystemColors.Control };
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
                Location = new Point(0, 24),
                AutoSize = true
            });
            return row;
        }

    }
}
