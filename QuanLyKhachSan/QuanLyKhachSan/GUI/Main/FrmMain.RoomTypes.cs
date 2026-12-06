using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        private DataGridView dgvLoaiPhong;
        private Guna.UI2.WinForms.Guna2TextBox txtLoaiPhongSearch;
        private string selectedMaLoaiPhong = "";

        public void LoadRoomTypeManagementView()
        {
            SetActiveNav(btnNavRoomTypes);
            pnlContent.Controls.Clear();
            pnlContent.BackColor = UITheme.AppBg;
            selectedMaLoaiPhong = "";

            Guna.UI2.WinForms.Guna2Panel pnlHeader = new Guna.UI2.WinForms.Guna2Panel()
            {
                Dock = DockStyle.Top,
                Height = 124,
                FillColor = UITheme.CardBg,
                Padding = new Padding(20, 12, 20, 12),
                BorderColor = UITheme.CardBorder,
                BorderThickness = 1
            };

            pnlHeader.Controls.Add(new Label()
            {
                Text = "QUẢN LÝ LOẠI PHÒNG",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = Color.Transparent,
                Dock = DockStyle.Top,
                Height = 44,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            });

            FlowLayoutPanel flow = new FlowLayoutPanel()
            {
                Dock = DockStyle.Bottom,
                AutoSize = true,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 0, 12)
            };

            txtLoaiPhongSearch = UITheme.CreateSearchBox("Tên loại phòng, mô tả...", 325);
            txtLoaiPhongSearch.Margin = new Padding(0, 0, 15, 0);
            txtLoaiPhongSearch.TextChanged += (s, e) =>
                LoadLoaiPhongDataGrid(txtLoaiPhongSearch.Text.Trim());
            flow.Controls.Add(txtLoaiPhongSearch);

            Guna.UI2.WinForms.Guna2Button btnThem = CreateNutThaoTac("them", "Thêm", MauNutThem, BtnLoaiPhongThem_Click);
            flow.Controls.Add(btnThem);

            Guna.UI2.WinForms.Guna2Button btnSua = CreateNutThaoTac("sua", "Sửa", MauNutSua, BtnLoaiPhongSua_Click);
            flow.Controls.Add(btnSua);

            Guna.UI2.WinForms.Guna2Button btnXoa = CreateNutThaoTac("xoa", "Xóa", MauNutXoa, BtnLoaiPhongXoa_Click);
            flow.Controls.Add(btnXoa);

            Guna.UI2.WinForms.Guna2Button btnLamLai = CreateNutThaoTac("tailai", "Tải lại", MauNutTaiLai,
                (s, e) => LoadLoaiPhongDataGrid(txtLoaiPhongSearch.Text.Trim()), rightMargin: 0);
            flow.Controls.Add(btnLamLai);

            pnlHeader.Controls.Add(flow);

            Panel pnlGrid = new Panel()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            Guna.UI2.WinForms.Guna2Panel pnlGridCard = new Guna.UI2.WinForms.Guna2Panel()
            {
                Dock = DockStyle.Fill,
                FillColor = UITheme.CardBg,
                BorderRadius = 0,
                BorderColor = UITheme.CardBorder,
                BorderThickness = 1,
                Padding = new Padding(12)
            };

            dgvLoaiPhong = new DataGridView()
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowTemplate = { Height = 40 },
                BackgroundColor = UITheme.CardBg,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            UITheme.ApplyModernGrid(dgvLoaiPhong);
            dgvLoaiPhong.CellClick += DgvLoaiPhong_CellClick;
            dgvLoaiPhong.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) BtnLoaiPhongSua_Click(s, EventArgs.Empty);
            };

            pnlGridCard.Controls.Add(dgvLoaiPhong);
            pnlGrid.Controls.Add(pnlGridCard);

            pnlContent.Controls.Add(pnlGrid);
            pnlContent.Controls.Add(pnlHeader);
            pnlHeader.BringToFront();
            pnlGrid.BringToFront();

            LoadLoaiPhongDataGrid();
        }

        private void LoadLoaiPhongDataGrid(string tuKhoa = "")
        {
            if (dgvLoaiPhong == null) return;

            string where = "";
            SqlParameter[] pars = Array.Empty<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                where = "WHERE LP.TenLoaiPhong LIKE @TuKhoa OR ISNULL(LP.MoTa, N'') LIKE @TuKhoa";
                pars = new SqlParameter[] { new SqlParameter("@TuKhoa", "%" + tuKhoa.Trim() + "%") };
            }

            string query = $@"SELECT LP.MaLoaiPhong AS [Mã],
                                     LP.TenLoaiPhong AS [Tên loại phòng],
                                     LP.SoNguoiToiDa AS [Số người tối đa],
                                     LP.GiaTheoNgay AS [Giá/ngày],
                                     ISNULL(S.SoPhong, 0) AS [Số phòng],
                                     ISNULL(S.PhongTrong, 0) AS [Trống],
                                     ISNULL(S.PhongDangO, 0) AS [Đang ở],
                                     ISNULL(S.PhongDaDat, 0) AS [Đã giữ],
                                     ISNULL(S.PhongKhac, 0) AS [Dọn/BT],
                                     LP.MoTa AS [Mô tả]
                              FROM LOAIPHONG LP
                              OUTER APPLY (SELECT COUNT(*) AS SoPhong,
                                                  SUM(CASE WHEN P.TrangThai = N'Trống' THEN 1 ELSE 0 END) AS PhongTrong,
                                                  SUM(CASE WHEN P.TrangThai = N'Đang ở' THEN 1 ELSE 0 END) AS PhongDangO,
                                                  SUM(CASE WHEN P.TrangThai = N'Đã đặt' THEN 1 ELSE 0 END) AS PhongDaDat,
                                                  SUM(CASE WHEN P.TrangThai IN (N'Đang dọn', N'Bảo trì') THEN 1 ELSE 0 END) AS PhongKhac
                                           FROM PHONG P WHERE P.MaLoaiPhong = LP.MaLoaiPhong) S
                              {where}
                              ORDER BY LP.MaLoaiPhong ASC";

            try
            {
                dgvLoaiPhong.DataSource = DatabaseHelper.ExecuteQuery(query, pars);

                dgvLoaiPhong.Columns["Giá/ngày"].DefaultCellStyle.Format = "N0";
                dgvLoaiPhong.Columns["Giá/ngày"].DefaultCellStyle.ForeColor = UITheme.TextMain;
                dgvLoaiPhong.Columns["Giá/ngày"].DefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                dgvLoaiPhong.Columns["Mô tả"].DefaultCellStyle.WrapMode = DataGridViewTriState.False;

                (string Cot, int TrongSo)[] trongSo =
                {
                    ("Mã", 52),
                    ("Tên loại phòng", 131),
                    ("Số người tối đa", 135),
                    ("Giá/ngày", 96),
                    ("Số phòng", 83),
                    ("Trống", 56),
                    ("Đang ở", 66),
                    ("Đã giữ", 62),
                    ("Dọn/BT", 68),
                    ("Mô tả", 252)
                };
                foreach (var (cot, so) in trongSo)
                {
                    if (dgvLoaiPhong.Columns[cot] != null) dgvLoaiPhong.Columns[cot].FillWeight = so;
                }

                if (dgvLoaiPhong.Rows.Count > 0)
                {
                    dgvLoaiPhong.Rows[0].Selected = true;
                    selectedMaLoaiPhong = dgvLoaiPhong.Rows[0].Cells["Mã"].Value?.ToString() ?? "";
                }
                else selectedMaLoaiPhong = "";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được danh sách loại phòng: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvLoaiPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            selectedMaLoaiPhong = dgvLoaiPhong.Rows[e.RowIndex].Cells["Mã"].Value?.ToString() ?? "";
        }

        private void BtnLoaiPhongThem_Click(object sender, EventArgs e)
        {
            using FrmLoaiPhong frm = new FrmLoaiPhong();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                AuditLog.Ghi("Thêm loại phòng", $"Tạo loại phòng mới '{frm.TenDaLuu}' (#{frm.MaDaLuu}).");
                LoadLoaiPhongDataGrid(txtLoaiPhongSearch.Text.Trim());
            }
        }

        private void BtnLoaiPhongSua_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaLoaiPhong, out int maLoaiPhong))
            {
                MessageBox.Show("Vui lòng chọn một loại phòng trên danh sách trước đã!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using FrmLoaiPhong frm = new FrmLoaiPhong(maLoaiPhong);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                AuditLog.Ghi("Sửa loại phòng", $"Cập nhật loại phòng '{frm.TenDaLuu}' (#{maLoaiPhong}).");
                LoadLoaiPhongDataGrid(txtLoaiPhongSearch.Text.Trim());
            }
        }

        private void BtnLoaiPhongXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaLoaiPhong, out int maLoaiPhong))
            {
                MessageBox.Show("Vui lòng chọn loại phòng cần xóa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT LP.TenLoaiPhong,
                             ISNULL(P.SoLuong, 0) AS SoPhong,
                             ISNULL(C.SoLuong, 0) AS SoDonDat
                      FROM LOAIPHONG LP
                      OUTER APPLY (SELECT COUNT(*) AS SoLuong FROM PHONG WHERE MaLoaiPhong = LP.MaLoaiPhong) P
                      OUTER APPLY (SELECT COUNT(*) AS SoLuong FROM CHITIETDATPHONG WHERE MaLoaiPhong = LP.MaLoaiPhong) C
                      WHERE LP.MaLoaiPhong = @Ma",
                    new SqlParameter[] { new SqlParameter("@Ma", maLoaiPhong) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Loại phòng này không còn trong danh sách, vui lòng tải lại.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadLoaiPhongDataGrid(txtLoaiPhongSearch.Text.Trim());
                    return;
                }

                string ten = dt.Rows[0]["TenLoaiPhong"].ToString();
                int soPhong = Convert.ToInt32(dt.Rows[0]["SoPhong"]);
                int soDonDat = Convert.ToInt32(dt.Rows[0]["SoDonDat"]);

                if (soPhong > 0 || soDonDat > 0)
                {
                    MessageBox.Show(
                        $"Không thể xóa loại phòng '{ten}' vì còn {soPhong} phòng và {soDonDat} phiếu đặt phòng tham chiếu.\n\n" +
                        "Hãy chuyển các phòng thuộc loại này sang loại khác (mục Quản lý phòng) rồi mới xóa.",
                        "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Bạn có chắc muốn xóa loại phòng '{ten}'?", "Xác nhận xóa",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                if (ModuleHelper.Ghi("Xóa loại phòng '" + ten + "'",
                        "DELETE FROM LOAIPHONG WHERE MaLoaiPhong = @Ma",
                        new SqlParameter[] { new SqlParameter("@Ma", maLoaiPhong) }))
                {
                    AuditLog.Ghi("Xóa loại phòng", $"Xóa loại phòng '{ten}' (#{maLoaiPhong}).");
                    selectedMaLoaiPhong = "";
                    LoadLoaiPhongDataGrid(txtLoaiPhongSearch.Text.Trim());
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không kiểm tra được dữ liệu liên quan: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

