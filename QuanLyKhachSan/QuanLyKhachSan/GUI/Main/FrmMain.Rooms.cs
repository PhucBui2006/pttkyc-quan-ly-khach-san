using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        private DataGridView dgvPhong;
        private Guna.UI2.WinForms.Guna2TextBox txtPhongSearch;
        private Guna.UI2.WinForms.Guna2ComboBox cbPhongLocTang;
        private Guna.UI2.WinForms.Guna2ComboBox cbPhongLocTrangThai;
        private string selectedMaPhong = "";

        public void LoadRoomManagementView()
        {
            SetActiveNav(btnNavRooms);
            pnlContent.Controls.Clear();
            pnlContent.BackColor = UITheme.AppBg;
            selectedMaPhong = "";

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
                Text = "QUẢN LÝ PHÒNG",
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

            txtPhongSearch = UITheme.CreateSearchBox("Số phòng, loại phòng...", 310);
            txtPhongSearch.Margin = new Padding(0, 0, 10, 0);
            txtPhongSearch.TextChanged += (s, e) => LoadPhongDataGrid();
            flow.Controls.Add(txtPhongSearch);

            cbPhongLocTang = UITheme.CreateFilterComboBox(210);
            cbPhongLocTang.Margin = new Padding(0, 0, 8, 0);
            cbPhongLocTang.Items.Add("Tất cả tầng");
            try
            {
                DataTable dtTang = DatabaseHelper.ExecuteQuery(
                    @"SELECT TenTang FROM TANG
                      ORDER BY TRY_CAST(SUBSTRING(TenTang, PATINDEX('%[0-9]%', TenTang), 10) AS INT), TenTang");
                foreach (DataRow r in dtTang.Rows)
                    cbPhongLocTang.Items.Add(r["TenTang"].ToString());
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được danh sách tầng: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            cbPhongLocTang.SelectedIndex = 0;
            UITheme.AutoFitDropDownWidth(cbPhongLocTang);
            cbPhongLocTang.SelectedIndexChanged += (s, e) => LoadPhongDataGrid();
            flow.Controls.Add(cbPhongLocTang);

            cbPhongLocTrangThai = UITheme.CreateFilterComboBox(220);
            cbPhongLocTrangThai.Margin = new Padding(0, 0, 15, 0);
            cbPhongLocTrangThai.Items.Add("Mọi trạng thái");
            foreach (string tt in new[] { "Trống", "Đã đặt", "Đang ở", "Đang dọn", "Bảo trì" })
                cbPhongLocTrangThai.Items.Add(tt);
            cbPhongLocTrangThai.SelectedIndex = 0;
            UITheme.AutoFitDropDownWidth(cbPhongLocTrangThai);
            cbPhongLocTrangThai.SelectedIndexChanged += (s, e) =>
            {
                cbPhongLocTrangThai.ForeColor = UITheme.MauTrangThai(cbPhongLocTrangThai.SelectedItem?.ToString());
                LoadPhongDataGrid();
            };
            flow.Controls.Add(cbPhongLocTrangThai);

            Guna.UI2.WinForms.Guna2Button btnThem = CreateNutThaoTac("them", "Thêm", MauNutThem, BtnPhongThem_Click);
            flow.Controls.Add(btnThem);

            Guna.UI2.WinForms.Guna2Button btnSua = CreateNutThaoTac("sua", "Sửa", MauNutSua, BtnPhongSua_Click);
            flow.Controls.Add(btnSua);

            Guna.UI2.WinForms.Guna2Button btnXoa = CreateNutThaoTac("xoa", "Xóa", MauNutXoa, BtnPhongXoa_Click);
            flow.Controls.Add(btnXoa);

            Guna.UI2.WinForms.Guna2Button btnLamLai = CreateNutThaoTac("tailai", "Tải lại", MauNutTaiLai,
                (s, e) => LoadPhongDataGrid(), rightMargin: 0);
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

            dgvPhong = new DataGridView()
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
            UITheme.ApplyModernGrid(dgvPhong);
            dgvPhong.CellClick += DgvPhong_CellClick;
            dgvPhong.CellFormatting += DgvPhong_CellFormatting;
            dgvPhong.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) BtnPhongSua_Click(s, EventArgs.Empty);
            };

            pnlGridCard.Controls.Add(dgvPhong);
            pnlGrid.Controls.Add(pnlGridCard);

            pnlContent.Controls.Add(pnlGrid);
            pnlContent.Controls.Add(pnlHeader);
            pnlHeader.BringToFront();
            pnlGrid.BringToFront();

            LoadPhongDataGrid();
        }

        private void LoadPhongDataGrid()
        {
            if (dgvPhong == null) return;

            string tuKhoa = txtPhongSearch?.Text.Trim() ?? "";
            string tenTang = cbPhongLocTang?.SelectedIndex > 0 ? cbPhongLocTang.SelectedItem.ToString() : "";
            string trangThai = cbPhongLocTrangThai?.SelectedIndex > 0 ? cbPhongLocTrangThai.SelectedItem.ToString() : "";

            string query = @"SELECT P.MaPhong AS [Mã],
                                    P.SoPhong AS [Số phòng],
                                    T.TenTang AS [Tầng],
                                    LP.TenLoaiPhong AS [Loại phòng],
                                    LP.SoNguoiToiDa AS [Sức chứa],
                                    LP.GiaTheoNgay AS [Giá/ngày],
                                    P.TrangThai AS [Trạng thái],
                                    ISNULL(D.SoDonDat, 0) AS [Phiếu đặt],
                                    ISNULL(S.DangLuuTru, 0) AS [Đang ở]
                             FROM PHONG P
                             JOIN TANG T ON P.MaTang = T.MaTang
                             JOIN LOAIPHONG LP ON P.MaLoaiPhong = LP.MaLoaiPhong
                             OUTER APPLY (SELECT COUNT(*) AS SoDonDat
                                          FROM CHITIETDATPHONG C
                                          JOIN DATPHONG DP ON DP.MaDatPhong = C.MaDatPhong
                                          WHERE C.MaPhong = P.MaPhong
                                            AND DP.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')) D
                             OUTER APPLY (SELECT SUM(CASE WHEN PL.TrangThai = N'Đang lưu trú' THEN 1 ELSE 0 END) AS DangLuuTru
                                          FROM PHIEULUUTRU PL WHERE PL.MaPhong = P.MaPhong) S
                             WHERE (@TuKhoa = ''
                                    OR P.SoPhong LIKE @TuKhoa
                                    OR LP.TenLoaiPhong LIKE @TuKhoa)
                               AND (@TenTang = '' OR T.TenTang = @TenTang)
                               AND (@TrangThai = '' OR P.TrangThai = @TrangThai)
                             ORDER BY TRY_CAST(SUBSTRING(T.TenTang, PATINDEX('%[0-9]%', T.TenTang), 10) AS INT),
                                      P.SoPhong";

            SqlParameter[] pars =
            {
                new SqlParameter("@TuKhoa", string.IsNullOrEmpty(tuKhoa) ? "" : "%" + tuKhoa + "%"),
                new SqlParameter("@TenTang", tenTang),
                new SqlParameter("@TrangThai", trangThai)
            };

            try
            {
                dgvPhong.DataSource = DatabaseHelper.ExecuteQuery(query, pars);

                dgvPhong.Columns["Mã"].Visible = false;
                dgvPhong.Columns["Số phòng"].FillWeight = 78;
                dgvPhong.Columns["Tầng"].FillWeight = 78;
                dgvPhong.Columns["Loại phòng"].FillWeight = 150;
                dgvPhong.Columns["Sức chứa"].FillWeight = 78;
                dgvPhong.Columns["Giá/ngày"].FillWeight = 105;
                dgvPhong.Columns["Trạng thái"].FillWeight = 100;
                dgvPhong.Columns["Phiếu đặt"].FillWeight = 78;
                dgvPhong.Columns["Đang ở"].FillWeight = 68;

                dgvPhong.Columns["Giá/ngày"].DefaultCellStyle.Format = "N0";
                dgvPhong.Columns["Giá/ngày"].DefaultCellStyle.ForeColor = UITheme.TextMain;
                dgvPhong.Columns["Số phòng"].DefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

                CapNhatChonDauPhong();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được danh sách phòng: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatChonDauPhong()
        {
            if (dgvPhong.Rows.Count > 0)
            {
                dgvPhong.Rows[0].Selected = true;
                DocDongPhongDangChon(dgvPhong.Rows[0]);
            }
            else
            {
                selectedMaPhong = "";
            }
        }

        private void DocDongPhongDangChon(DataGridViewRow row)
        {
            selectedMaPhong = row.Cells["Mã"]?.Value?.ToString() ?? "";
        }

        private void DgvPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DocDongPhongDangChon(dgvPhong.Rows[e.RowIndex]);
        }

        private void DgvPhong_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvPhong.Columns[e.ColumnIndex].Name != "Trạng thái") return;

            e.CellStyle.Font = UITheme.FontTitle;
            e.CellStyle.ForeColor = Convert.ToString(e.Value) switch
            {
                "Trống" => UITheme.StatusAvailable,
                "Đang ở" => UITheme.StatusOccupied,
                "Đã đặt" => UITheme.StatusReserved,
                "Đang dọn" => UITheme.StatusCleaning,
                "Bảo trì" => UITheme.StatusMaintenance,
                _ => UITheme.TextMain
            };
        }

        private void BtnPhongThem_Click(object sender, EventArgs e)
        {
            using FrmPhong frm = new FrmPhong();
            if (frm.ShowDialog() != DialogResult.OK) return;

            AuditLog.Ghi("Thêm phòng", $"Tạo phòng mới '{frm.SoPhongDaLuu}' (#{frm.MaDaLuu}).");
            LoadPhongDataGrid();
        }

        private void BtnPhongSua_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaPhong, out int maPhong))
            {
                MessageBox.Show("Vui lòng chọn một phòng trên danh sách trước đã!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using FrmPhong frm = new FrmPhong(maPhong);
            if (frm.ShowDialog() != DialogResult.OK) return;

            AuditLog.Ghi("Sửa phòng", $"Cập nhật phòng '{frm.SoPhongDaLuu}' (#{maPhong}).");
            LoadPhongDataGrid();
        }

        private void BtnPhongXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaPhong, out int maPhong))
            {
                MessageBox.Show("Vui lòng chọn phòng cần xóa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT P.SoPhong, P.TrangThai, T.TenTang,
                             ISNULL(D.SoDonDat, 0) AS SoDonDat,
                             ISNULL(PL.SoPhieu, 0) AS SoPhieu,
                             ISNULL(PL.DangO, 0) AS DangO
                      FROM PHONG P
                      JOIN TANG T ON P.MaTang = T.MaTang
                      OUTER APPLY (SELECT COUNT(*) AS SoDonDat FROM CHITIETDATPHONG C
                                   WHERE C.MaPhong = P.MaPhong) D
                      OUTER APPLY (SELECT COUNT(*) AS SoPhieu,
                                                  SUM(CASE WHEN PL2.TrangThai = N'Đang lưu trú' THEN 1 ELSE 0 END) AS DangO
                                   FROM PHIEULUUTRU PL2 WHERE PL2.MaPhong = P.MaPhong) PL
                      WHERE P.MaPhong = @Ma",
                    new SqlParameter[] { new SqlParameter("@Ma", maPhong) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Phòng này không còn trong danh sách, vui lòng tải lại.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPhongDataGrid();
                    return;
                }

                DataRow r = dt.Rows[0];
                string soPhong = r["SoPhong"].ToString();
                int soDonDat = Convert.ToInt32(r["SoDonDat"]);
                int soPhieu = Convert.ToInt32(r["SoPhieu"]);

                if (soDonDat > 0 || soPhieu > 0)
                {
                    MessageBox.Show(
                        $"Không thể xóa phòng {soPhong} vì phòng đang tham chiếu trong nghiệp vụ:\n\n" +
                        $"  •  {soDonDat} chi tiết phiếu đặt phòng\n" +
                        $"  •  {soPhieu} phiếu lưu trú (đang ở: {r["DangO"]})\n\n" +
                        "Phòng đã phát sinh nghiệp vụ thì phải giữ lại để đối soát hóa đơn và báo cáo;\n" +
                        "nếu phòng ngừng phục vụ, hãy chuyển trạng thái sang 'Bảo trì' (nút Sửa).",
                        "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string xacNhan = $"Xóa phòng {soPhong} ({r["TenTang"]}, đang ở trạng thái '{r["TrangThai"]}')?\n\n" +
                    "Phòng này chưa phát sinh phiếu đặt phòng hay phiếu lưu trú nào nên xóa không ảnh hưởng dữ liệu khác.";

                if (MessageBox.Show(xacNhan, "Xác nhận xóa",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                if (ModuleHelper.Ghi("Xóa phòng '" + soPhong + "'",
                        "DELETE FROM PHONG WHERE MaPhong = @Ma",
                        new SqlParameter[] { new SqlParameter("@Ma", maPhong) }))
                {
                    AuditLog.Ghi("Xóa phòng", $"Xóa phòng '{soPhong}' (#{maPhong}).");
                    selectedMaPhong = "";
                    LoadPhongDataGrid();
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

