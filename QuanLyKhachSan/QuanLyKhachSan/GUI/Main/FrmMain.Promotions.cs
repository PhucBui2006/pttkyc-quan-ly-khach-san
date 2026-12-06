using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        private DataGridView dgvKhuyenMai;
        private Guna.UI2.WinForms.Guna2TextBox txtKhuyenMaiSearch;
        private string selectedMaKM = "";

        public void LoadPromotionManagementView()
        {
            SetActiveNav(btnNavPromotions);
            pnlContent.Controls.Clear();
            pnlContent.BackColor = UITheme.AppBg;
            selectedMaKM = "";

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
                Text = "QUẢN LÝ KHUYẾN MÃI",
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

            txtKhuyenMaiSearch = UITheme.CreateSearchBox("Tên khuyến mãi...", 315);
            txtKhuyenMaiSearch.Margin = new Padding(0, 0, 15, 0);
            txtKhuyenMaiSearch.TextChanged += (s, e) => LoadKhuyenMaiDataGrid();
            flow.Controls.Add(txtKhuyenMaiSearch);

            Guna.UI2.WinForms.Guna2Button btnThem = CreateNutThaoTac("them", "Thêm", MauNutThem, BtnKhuyenMaiThem_Click);
            flow.Controls.Add(btnThem);

            Guna.UI2.WinForms.Guna2Button btnSua = CreateNutThaoTac("sua", "Sửa", MauNutSua, BtnKhuyenMaiSua_Click);
            flow.Controls.Add(btnSua);

            Guna.UI2.WinForms.Guna2Button btnXoa = CreateNutThaoTac("xoa", "Xóa", MauNutXoa, BtnKhuyenMaiXoa_Click);
            flow.Controls.Add(btnXoa);

            Guna.UI2.WinForms.Guna2Button btnChiTiet = CreateNutThaoTac("chitiet", "Chi tiết", MauNutChiTiet, BtnKhuyenMaiChiTiet_Click);
            flow.Controls.Add(btnChiTiet);

            Guna.UI2.WinForms.Guna2Button btnLamLai = CreateNutThaoTac("tailai", "Tải lại", MauNutTaiLai, (s, e) => LoadKhuyenMaiDataGrid(), rightMargin: 0);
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

            dgvKhuyenMai = new DataGridView()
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
            UITheme.ApplyModernGrid(dgvKhuyenMai);
            dgvKhuyenMai.CellClick += DgvKhuyenMai_CellClick;
            dgvKhuyenMai.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) BtnKhuyenMaiChiTiet_Click(s, EventArgs.Empty);
            };
            dgvKhuyenMai.CellFormatting += DgvKhuyenMai_CellFormatting;

            pnlGridCard.Controls.Add(dgvKhuyenMai);
            pnlGrid.Controls.Add(pnlGridCard);

            pnlContent.Controls.Add(pnlGrid);
            pnlContent.Controls.Add(pnlHeader);
            pnlHeader.BringToFront();
            pnlGrid.BringToFront();

            LoadKhuyenMaiDataGrid();
        }

        private void LoadKhuyenMaiDataGrid()
        {
            if (dgvKhuyenMai == null) return;

            string tuKhoa = txtKhuyenMaiSearch?.Text.Trim() ?? "";

            string query = @"SELECT KM.MaKM AS [Mã],
                                    KM.TenKM AS [Tên khuyến mãi],
                                    KM.PhanTramGiam AS [Giảm giá],
                                    KM.NgayBatDau AS [Bắt đầu],
                                    KM.NgayKetThuc AS [Kết thúc],
                                    CASE WHEN ISNULL(KM.TrangThai, N'Hoạt động') <> N'Hoạt động'
                                         THEN ISNULL(KM.TrangThai, N'Ngưng áp dụng')
                                         WHEN GETDATE() < KM.NgayBatDau THEN N'Sắp diễn ra'
                                         WHEN GETDATE() > KM.NgayKetThuc THEN N'Hết hạn'
                                         ELSE N'Đang áp dụng' END AS [Trạng thái],
                                    ISNULL(H.SoHoaDon, 0) AS [Lượt áp dụng]
                             FROM KHUYENMAI KM
                             OUTER APPLY (SELECT COUNT(*) AS SoHoaDon
                                          FROM HOADON WHERE MaKM = KM.MaKM) H
                             WHERE (@TuKhoa = '' OR KM.TenKM LIKE @TuKhoa)
                             ORDER BY KM.MaKM ASC";

            SqlParameter[] pars =
            {
                new SqlParameter("@TuKhoa", string.IsNullOrEmpty(tuKhoa) ? "" : "%" + tuKhoa + "%")
            };

            try
            {
                dgvKhuyenMai.DataSource = DatabaseHelper.ExecuteQuery(query, pars);

                dgvKhuyenMai.Columns["Mã"].FillWeight = 45;
                dgvKhuyenMai.Columns["Tên khuyến mãi"].FillWeight = 230;
                dgvKhuyenMai.Columns["Giảm giá"].FillWeight = 70;
                dgvKhuyenMai.Columns["Bắt đầu"].FillWeight = 95;
                dgvKhuyenMai.Columns["Kết thúc"].FillWeight = 95;
                dgvKhuyenMai.Columns["Trạng thái"].FillWeight = 110;
                dgvKhuyenMai.Columns["Lượt áp dụng"].FillWeight = 85;

                dgvKhuyenMai.Columns["Giảm giá"].DefaultCellStyle.Format = @"0.##\%";
                dgvKhuyenMai.Columns["Bắt đầu"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvKhuyenMai.Columns["Kết thúc"].DefaultCellStyle.Format = "dd/MM/yyyy";

                if (dgvKhuyenMai.Rows.Count > 0)
                {
                    dgvKhuyenMai.Rows[0].Selected = true;
                    selectedMaKM = dgvKhuyenMai.Rows[0].Cells["Mã"].Value?.ToString() ?? "";
                }
                else selectedMaKM = "";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được danh sách khuyến mãi: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvKhuyenMai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            selectedMaKM = dgvKhuyenMai.Rows[e.RowIndex].Cells["Mã"].Value?.ToString() ?? "";
        }

        private void DgvKhuyenMai_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvKhuyenMai.Columns[e.ColumnIndex].Name != "Trạng thái") return;

            string trangThai = Convert.ToString(e.Value) ?? "";
            e.CellStyle.Font = UITheme.FontTitle;
            e.CellStyle.ForeColor = trangThai switch
            {
                "Đang áp dụng" => UITheme.Primary,
                "Sắp diễn ra" => UITheme.Info,
                "Hết hạn" => UITheme.Amber,
                "Ngưng áp dụng" => UITheme.TextMuted,
                _ => UITheme.TextMain
            };
        }

        private void BtnKhuyenMaiThem_Click(object sender, EventArgs e)
        {
            using FrmKhuyenMai frm = new FrmKhuyenMai();
            if (frm.ShowDialog() != DialogResult.OK) return;

            AuditLog.Ghi("Thêm khuyến mãi", $"Tạo khuyến mãi '{frm.TenDaLuu}' (#{frm.MaDaLuu}).");
            LoadKhuyenMaiDataGrid();
        }

        private void BtnKhuyenMaiSua_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaKM, out int maKM))
            {
                MessageBox.Show("Vui lòng chọn một khuyến mãi trên danh sách trước đã!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using FrmKhuyenMai frm = new FrmKhuyenMai(maKM);
            if (frm.ShowDialog() != DialogResult.OK) return;

            AuditLog.Ghi("Sửa khuyến mãi", $"Cập nhật khuyến mãi '{frm.TenDaLuu}' (#{maKM}).");
            LoadKhuyenMaiDataGrid();
        }

        private void BtnKhuyenMaiChiTiet_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaKM, out int maKM))
            {
                MessageBox.Show("Vui lòng chọn khuyến mãi cần xem chi tiết!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using FrmKhuyenMai frm = new FrmKhuyenMai(maKM, chiXem: true);
            if (frm.ShowDialog() != DialogResult.OK) return;

            AuditLog.Ghi("Sửa khuyến mãi", $"Cập nhật khuyến mãi '{frm.TenDaLuu}' (#{maKM}) từ form chi tiết.");
            LoadKhuyenMaiDataGrid();
        }

        private void BtnKhuyenMaiXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaKM, out int maKM))
            {
                MessageBox.Show("Vui lòng chọn khuyến mãi cần xóa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT KM.TenKM,
                             ISNULL(H.SoHoaDon, 0) AS SoHoaDon
                      FROM KHUYENMAI KM
                      OUTER APPLY (SELECT COUNT(*) AS SoHoaDon
                                   FROM HOADON WHERE MaKM = KM.MaKM) H
                      WHERE KM.MaKM = @Ma",
                    new SqlParameter[] { new SqlParameter("@Ma", maKM) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Khuyến mãi này không còn trong danh sách, vui lòng tải lại.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadKhuyenMaiDataGrid();
                    return;
                }

                string ten = dt.Rows[0]["TenKM"].ToString();
                int soHoaDon = Convert.ToInt32(dt.Rows[0]["SoHoaDon"]);

                if (soHoaDon > 0)
                {
                    MessageBox.Show(
                        $"Không thể xóa khuyến mãi '{ten}' vì đã áp dụng cho {soHoaDon} hóa đơn.\n\n" +
                        "Nếu không muốn dùng nữa, hãy mở nút Sửa và đổi Trạng thái thành 'Ngưng áp dụng' — " +
                        "khuyến mãi sẽ không còn hiện khi thanh toán nhưng vẫn giữ được lịch sử giảm giá.",
                        "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Bạn có chắc muốn xóa khuyến mãi '{ten}'?", "Xác nhận xóa",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                if (ModuleHelper.Ghi("Xóa khuyến mãi '" + ten + "'",
                        "DELETE FROM KHUYENMAI WHERE MaKM = @Ma",
                        new SqlParameter[] { new SqlParameter("@Ma", maKM) }))
                {
                    AuditLog.Ghi("Xóa khuyến mãi", $"Xóa khuyến mãi '{ten}' (#{maKM}).");
                    selectedMaKM = "";
                    LoadKhuyenMaiDataGrid();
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

