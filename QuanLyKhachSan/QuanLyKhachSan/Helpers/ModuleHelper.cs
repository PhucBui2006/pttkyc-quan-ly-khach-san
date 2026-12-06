using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public static class ModuleHelper
    {
        public static void LoadComboBoxData(ComboBox cb, string query, string displayMember, string valueMember)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            cb.DataSource = dt;
            cb.DisplayMember = displayMember;
            cb.ValueMember = valueMember;

            if (cb is Guna.UI2.WinForms.Guna2ComboBox gunaCb)
            {
                UITheme.AutoFitDropDownWidth(gunaCb);
            }
            else
            {
                int maxW = cb.Width;
                Font f = cb.Font ?? SystemFonts.DefaultFont;
                foreach (DataRow r in dt.Rows)
                {
                    string t = r[displayMember]?.ToString() ?? "";
                    int w = TextRenderer.MeasureText(t, f).Width + 40;
                    if (w > maxW) maxW = w;
                }
                cb.DropDownWidth = maxW;
            }
        }

        public static void SetComboByText(ComboBox cb, string text)
        {
            cb.SelectedIndex = string.IsNullOrEmpty(text) ? -1 : cb.FindStringExact(text);
        }

        public static object ComboTextOrNull(ComboBox cb)
        {
            return cb.SelectedIndex < 0 ? (object)DBNull.Value : cb.Text;
        }

        public static bool TrungGiaTri(string bang, string cot, string giaTri, string cotId = null, string idHienTai = null)
        {
            if (string.IsNullOrWhiteSpace(giaTri)) return false;

            string sql = $"SELECT COUNT(*) FROM {bang} WHERE {cot} = @GT";
            List<SqlParameter> pars = new List<SqlParameter> { new SqlParameter("@GT", giaTri) };

            if (!string.IsNullOrEmpty(cotId) && !string.IsNullOrEmpty(idHienTai))
            {
                sql += $" AND {cotId} <> @ID";
                pars.Add(new SqlParameter("@ID", idHienTai));
            }

            return Convert.ToInt32(DatabaseHelper.ExecuteQuery(sql, pars.ToArray()).Rows[0][0]) > 0;
        }

        public static bool MaSoThueHopLe(string mst)
        {
            if (string.IsNullOrWhiteSpace(mst)) return false;
            mst = mst.Trim();

            if (mst.Length == 10 || mst.Length == 13)
            {
                foreach (char c in mst)
                    if (!char.IsDigit(c)) return false;
                return true;
            }

            if (mst.Length == 14 && mst[10] == '-')
            {
                for (int i = 0; i < mst.Length; i++)
                    if (i != 10 && !char.IsDigit(mst[i])) return false;
                return true;
            }

            return false;
        }

        public static bool DiaChiHopLe(string diaChi)
        {
            if (string.IsNullOrWhiteSpace(diaChi)) return false;

            string s = diaChi.Trim();
            if (s.Length < 8) return false;

            bool coChu = false, coChiTiet = false;
            foreach (char c in s)
            {
                if (char.IsLetter(c)) coChu = true;
                else if (char.IsDigit(c) || c == ',' || c == '/') coChiTiet = true;
            }
            return coChu && coChiTiet;
        }

        public static bool CccdHopLe(string cccd)
        {
            if (string.IsNullOrWhiteSpace(cccd)) return false;
            cccd = cccd.Trim();

            if (cccd.Length == 12)
            {
                foreach (char c in cccd)
                    if (!char.IsDigit(c)) return false;
                return true;
            }

            if (cccd.Length >= 8 && cccd.Length <= 9)
            {
                foreach (char c in cccd)
                    if (!char.IsLetterOrDigit(c)) return false;
                return true;
            }

            return false;
        }

        public static bool SdtHopLe(string sdt)
        {
            if (string.IsNullOrWhiteSpace(sdt)) return false;
            sdt = sdt.Trim();
            if (sdt.Length != 10) return false;
            foreach (char c in sdt)
                if (!char.IsDigit(c)) return false;
            return true;
        }

        public static bool EmailHopLe(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            string s = email.Trim();
            if (s.Length > 100 || s.Contains(" ")) return false;

            int at = s.IndexOf('@');
            if (at <= 0 || at != s.LastIndexOf('@') || at == s.Length - 1) return false;

            string mien = s.Substring(at + 1);
            int cham = mien.LastIndexOf('.');
            return cham > 0 && cham <= mien.Length - 3;
        }

        public static bool HoTenHopLe(string hoTen)
        {
            if (string.IsNullOrWhiteSpace(hoTen)) return false;
            string s = hoTen.Trim();
            if (s.Length < 2 || s.Length > 100) return false;

            foreach (char c in s)
                if (char.IsLetter(c)) return true;
            return false;
        }

        public static bool Ghi(string hanhDong, string query, SqlParameter[] pars)
        {
            try
            {
                if (DatabaseHelper.ExecuteNonQuery(query, pars) > 0) return true;
                MessageBox.Show("Bản ghi không còn tồn tại (có thể đã bị xóa ở nơi khác). Vui lòng tải lại danh sách.",
                    hanhDong, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"{hanhDong} thất bại: {MoLoi(ex)}", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static string MoLoi(Exception ex)
        {
            if (ex is SqlException sqle)
            {
                switch (sqle.Number)
                {
                    case 2627:
                    case 2601:
                        return "dữ liệu nhập vào bị trùng với bản ghi đã tồn tại.";
                    case 547:
                        return "bản ghi này đang được dữ liệu khác tham chiếu (còn phòng, còn hóa đơn hoặc còn khách lưu trú).";
                    case -2:
                        return "hết thời gian chờ, vui lòng kiểm tra kết nối cơ sở dữ liệu.";
                    case 18456:
                    case 18470:
                        return "không đăng nhập được vào máy chủ SQL, kiểm tra dịch vụ SQL Server Express đang chạy.";
                }
            }
            return ex.Message;
        }
    }

    public static class CurrentUser
    {
        public static int GetMaNV()
        {
            if (Session.MaNV > 0) return Session.MaNV;

            if (!string.IsNullOrWhiteSpace(Session.HoTen))
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT TOP 1 MaNV FROM NHANVIEN WHERE HoTen = @HoTen
                      ORDER BY CASE WHEN TrangThai = N'Đang làm việc' THEN 0 ELSE 1 END, MaNV",
                    new SqlParameter[] { new SqlParameter("@HoTen", Session.HoTen) });
                if (dt.Rows.Count > 0)
                    return Convert.ToInt32(dt.Rows[0]["MaNV"]);
            }

            throw new InvalidOperationException("Không xác định được nhân viên đang đăng nhập.");
        }
    }
}
