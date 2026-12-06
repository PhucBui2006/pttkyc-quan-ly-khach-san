using System;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    public static class AuditLog
    {
        public static void Ghi(string hanhDong, string chiTiet)
        {
            try
            {
                object maNV = Session.MaNV > 0 ? (object)Session.MaNV : DBNull.Value;
                if (chiTiet != null && chiTiet.Length > 500) chiTiet = chiTiet.Substring(0, 500);
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO NHATKYHOATDONG (MaNV, HanhDong, ChiTiet) VALUES (@MaNV, @HanhDong, @ChiTiet)",
                    new SqlParameter[] {
                        new SqlParameter("@MaNV", maNV),
                        new SqlParameter("@HanhDong", hanhDong),
                        new SqlParameter("@ChiTiet", chiTiet)
                    });
            }
            catch
            {
            }
        }
    }
}
