using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public partial class FrmMain : Form
    {
        private DataGridView dgvDichVu;
        private Guna.UI2.WinForms.Guna2TextBox txtDichVuSearch;
        private string selectedMaDV = "";

        public void LoadServiceManagementView()
        {
            SetActiveNav(btnNavServices);
            pnlContent.Controls.Clear();
            pnlContent.BackColor = UITheme.AppBg;
            selectedMaDV = "";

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
                Text = "QUẢN LÝ DỊCH VỤ",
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

            txtDichVuSearch = UITheme.CreateSearchBox("Tên dịch vụ, đơn vị tính...", 315);
            txtDichVuSearch.Margin = new Padding(0, 0, 15, 0);
            txtDichVuSearch.TextChanged += (s, e) => LoadDichVuDataGrid();
            flow.Controls.Add(txtDichVuSearch);

            Guna.UI2.WinForms.Guna2Button btnThem = CreateNutThaoTac("them", "Thêm", MauNutThem, BtnDichVuThem_Click);
            flow.Controls.Add(btnThem);

            Guna.UI2.WinForms.Guna2Button btnSua = CreateNutThaoTac("sua", "Sửa", MauNutSua, BtnDichVuSua_Click);
            flow.Controls.Add(btnSua);

            Guna.UI2.WinForms.Guna2Button btnXoa = CreateNutThaoTac("xoa", "Xóa", MauNutXoa, BtnDichVuXoa_Click);
            flow.Controls.Add(btnXoa);

            Guna.UI2.WinForms.Guna2Button btnChiTiet = CreateNutThaoTac("chitiet", "Chi tiết", MauNutChiTiet, BtnDichVuChiTiet_Click);
            flow.Controls.Add(btnChiTiet);

            Guna.UI2.WinForms.Guna2Button btnLamLai = CreateNutThaoTac("tailai", "Tải lại", MauNutTaiLai, (s, e) => LoadDichVuDataGrid(), rightMargin: 0);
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

            dgvDichVu = new DataGridView()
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
            UITheme.ApplyModernGrid(dgvDichVu);
            dgvDichVu.CellClick += DgvDichVu_CellClick;
            dgvDichVu.CellFormatting += DgvDichVu_CellFormatting;
            dgvDichVu.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) BtnDichVuChiTiet_Click(s, EventArgs.Empty);
            };

            pnlGridCard.Controls.Add(dgvDichVu);
            pnlGrid.Controls.Add(pnlGridCard);

            pnlContent.Controls.Add(pnlGrid);
            pnlContent.Controls.Add(pnlHeader);
            pnlHeader.BringToFront();
            pnlGrid.BringToFront();

            LoadDichVuDataGrid();
        }

        private void LoadDichVuDataGrid()
        {
            if (dgvDichVu == null) return;

            string tuKhoa = txtDichVuSearch?.Text.Trim() ?? "";

            string query = @"SELECT DV.MaDV AS [Mã],
                                    DV.TenDV AS [Tên dịch vụ],
                                    DV.DonGia AS [Đơn giá],
                                    DV.DonViTinh AS [Đơn vị tính],
                                    ISNULL(DV.TrangThai, N'Hoạt động') AS [Trạng thái],
                                    ISNULL(S.SoLanDung, 0) AS [Lượt sử dụng]
                             FROM DICHVU DV
                             OUTER APPLY (SELECT COUNT(*) AS SoLanDung
                                          FROM SUDUNGDICHVU WHERE MaDV = DV.MaDV) S
                             WHERE (@TuKhoa = ''
                                    OR DV.TenDV LIKE @TuKhoa
                                    OR DV.DonViTinh LIKE @TuKhoa)
                             ORDER BY DV.MaDV ASC";

            SqlParameter[] pars =
            {
                new SqlParameter("@TuKhoa", string.IsNullOrEmpty(tuKhoa) ? "" : "%" + tuKhoa + "%")
            };

            try
            {
                dgvDichVu.DataSource = DatabaseHelper.ExecuteQuery(query, pars);

                dgvDichVu.Columns["Mã"].FillWeight = 38;
                dgvDichVu.Columns["Tên dịch vụ"].FillWeight = 200;
                dgvDichVu.Columns["Đơn giá"].FillWeight = 95;
                dgvDichVu.Columns["Đơn vị tính"].FillWeight = 85;
                dgvDichVu.Columns["Trạng thái"].FillWeight = 100;
                dgvDichVu.Columns["Lượt sử dụng"].FillWeight = 90;
                dgvDichVu.Columns["Đơn giá"].DefaultCellStyle.Format = "N0";

                if (dgvDichVu.Rows.Count > 0)
                {
                    dgvDichVu.Rows[0].Selected = true;
                    selectedMaDV = dgvDichVu.Rows[0].Cells["Mã"].Value?.ToString() ?? "";
                }
                else selectedMaDV = "";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không tải được danh sách dịch vụ: " + ModuleHelper.MoLoi(ex),
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            selectedMaDV = dgvDichVu.Rows[e.RowIndex].Cells["Mã"].Value?.ToString() ?? "";
        }

        private void DgvDichVu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDichVu.Columns[e.ColumnIndex].Name != "Trạng thái") return;

            e.CellStyle.Font = UITheme.FontTitle;
            e.CellStyle.ForeColor = Convert.ToString(e.Value) == "Hoạt động"
                ? UITheme.Primary
                : UITheme.Danger;
        }

        private void BtnDichVuThem_Click(object sender, EventArgs e)
        {
            using FrmDichVu frm = new FrmDichVu();
            if (frm.ShowDialog() != DialogResult.OK) return;

            AuditLog.Ghi("Thêm dịch vụ", $"Tạo dịch vụ '{frm.TenDaLuu}' (#{frm.MaDaLuu}).");
            LoadDichVuDataGrid();
        }

        private void BtnDichVuSua_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaDV, out int maDV))
            {
                MessageBox.Show("Vui lòng chọn một dịch vụ trên danh sách trước đã!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using FrmDichVu frm = new FrmDichVu(maDV);
            if (frm.ShowDialog() != DialogResult.OK) return;

            AuditLog.Ghi("Sửa dịch vụ", $"Cập nhật dịch vụ '{frm.TenDaLuu}' (#{maDV}).");
            LoadDichVuDataGrid();
        }

        private void BtnDichVuChiTiet_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaDV, out int maDV))
            {
                MessageBox.Show("Vui lòng chọn dịch vụ cần xem chi tiết!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using FrmDichVu frm = new FrmDichVu(maDV, chiXem: true);
            if (frm.ShowDialog() != DialogResult.OK) return;

            AuditLog.Ghi("Sửa dịch vụ", $"Cập nhật dịch vụ '{frm.TenDaLuu}' (#{maDV}) từ form chi tiết.");
            LoadDichVuDataGrid();
        }

        private void BtnDichVuXoa_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(selectedMaDV, out int maDV))
            {
                MessageBox.Show("Vui lòng chọn dịch vụ cần xóa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT DV.TenDV,
                             ISNULL(S.SoLanDung, 0) AS SoLanDung
                      FROM DICHVU DV
                      OUTER APPLY (SELECT COUNT(*) AS SoLanDung
                                   FROM SUDUNGDICHVU WHERE MaDV = DV.MaDV) S
                      WHERE DV.MaDV = @Ma",
                    new SqlParameter[] { new SqlParameter("@Ma", maDV) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Dịch vụ này không còn trong danh sách, vui lòng tải lại.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDichVuDataGrid();
                    return;
                }

                string ten = dt.Rows[0]["TenDV"].ToString();
                int soLanDung = Convert.ToInt32(dt.Rows[0]["SoLanDung"]);

                if (soLanDung > 0)
                {
                    MessageBox.Show(
                        $"Không thể xóa dịch vụ '{ten}' vì đã có {soLanDung} lượt sử dụng gắn với hóa đơn.\n\n" +
                        "Nếu không muốn dùng nữa, hãy mở nút Sửa và đổi Trạng thái thành 'Ngưng cung cấp' — " +
                        "dịch vụ sẽ không còn hiện khi ghi nhận sử dụng nhưng vẫn giữ được lịch sử.",
                        "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show($"Bạn có chắc muốn xóa dịch vụ '{ten}'?", "Xác nhận xóa",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                if (ModuleHelper.Ghi("Xóa dịch vụ '" + ten + "'",
                        "DELETE FROM DICHVU WHERE MaDV = @Ma",
                        new SqlParameter[] { new SqlParameter("@Ma", maDV) }))
                {
                    AuditLog.Ghi("Xóa dịch vụ", $"Xóa dịch vụ '{ten}' (#{maDV}).");
                    selectedMaDV = "";
                    LoadDichVuDataGrid();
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

