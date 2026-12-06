using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.IO;
using System.Text.Json;

namespace QuanLyKhachSan
{
    public static class DatabaseHelper
    {
        private const string DefaultConnectionString =
            @"Server=.\SQLEXPRESS;Database=QLKS_TN3;Trusted_Connection=True;TrustServerCertificate=True;";

        private static readonly string connectionString = LoadConnectionString();

        private static string LoadConnectionString()
        {
            try
            {
                string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (File.Exists(path))
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(path));
                    if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs) &&
                        cs.TryGetProperty("Default", out var def) &&
                        !string.IsNullOrWhiteSpace(def.GetString()))
                    {
                        return def.GetString()!;
                    }
                }
            }
            catch
            {
            }

            return DefaultConnectionString;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        private static SqlParameter[] SaoChep(SqlParameter[] nguon)
        {
            SqlParameter[] banSao = new SqlParameter[nguon.Length];
            for (int i = 0; i < nguon.Length; i++)
            {
                if (nguon[i] == null)
                    throw new ArgumentException("Mảng tham số không được chứa giá trị null.");
                banSao[i] = (SqlParameter)((ICloneable)nguon[i]).Clone();
            }
            return banSao;
        }

        public static DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(SaoChep(parameters));
                    }
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public static int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(SaoChep(parameters));
                    }
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static void ExecuteInTransaction(Action<SqlConnection, SqlTransaction> work)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        work(conn, tran);
                        tran.Commit();
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch {  }
                        throw;
                    }
                }
            }
        }

        public static SqlCommand CreateCommand(SqlConnection conn, SqlTransaction tran,
            string query, SqlParameter[]? parameters = null)
        {
            SqlCommand cmd = new SqlCommand(query, conn, tran);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(SaoChep(parameters));
            }
            return cmd;
        }

        public static int DemTrungLichPhong(SqlConnection conn, SqlTransaction tran,
            int maPhong, DateTime tuNgay, DateTime denNgay, int? maCTDPLoaiTru = null)
        {
            const string sql = @"
                SELECT COUNT(*) FROM (
                    SELECT CT.MaCTDP
                    FROM CHITIETDATPHONG CT
                    JOIN DATPHONG DP ON DP.MaDatPhong = CT.MaDatPhong
                    WHERE CT.MaPhong = @MaPhong
                      AND DP.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')
                      AND CT.NgayNhanDuKien < @DenNgay
                      AND CT.NgayTraDuKien > @TuNgay
                      AND (@LoaiTru IS NULL OR CT.MaCTDP <> @LoaiTru)
                    UNION ALL
                    SELECT PLT.MaCTDP
                    FROM PHIEULUUTRU PLT
                    WHERE PLT.MaPhong = @MaPhong
                      AND PLT.TrangThai = N'Đang lưu trú'
                      AND PLT.NgayCheckIn < @DenNgay
                      AND ISNULL((SELECT CT2.NgayTraDuKien FROM CHITIETDATPHONG CT2 WHERE CT2.MaCTDP = PLT.MaCTDP),
                                 DATEADD(DAY, 1, PLT.NgayCheckIn)) > @TuNgay
                      AND (@LoaiTru IS NULL OR PLT.MaCTDP <> @LoaiTru)
                ) AS T";

            SqlParameter[] pars = {
                new SqlParameter("@MaPhong", maPhong),
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay),
                new SqlParameter("@LoaiTru", (object?)maCTDPLoaiTru ?? DBNull.Value)
            };

            using (SqlCommand cmd = CreateCommand(conn, tran, sql, pars))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static bool CoDonDatTruocHoatDong(int maPhong)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                return CoDonDatTruocHoatDong(conn, null, maPhong);
            }
        }

        public static bool CoDonDatTruocHoatDong(SqlConnection conn, SqlTransaction? tran, int maPhong)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM CHITIETDATPHONG CT
                JOIN DATPHONG DP ON DP.MaDatPhong = CT.MaDatPhong
                WHERE CT.MaPhong = @MaPhong
                  AND DP.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')
                  AND CT.NgayTraDuKien > GETDATE()";

            SqlParameter[] pars = { new SqlParameter("@MaPhong", maPhong) };

            using (SqlCommand cmd = CreateCommand(conn, tran, sql, pars))
            {
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
    }
}
