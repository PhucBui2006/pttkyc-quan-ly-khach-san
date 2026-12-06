using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan
{
    internal static class CauHinhHeThong
    {
        public const int MacDinhSoPhongMotTang = 20;
        public const int GioiHanToiDa = 99;
        private const string KhoaSoPhongMotTang = "SoPhongToiDaMotTang";

        private static void DamBaoBangCauHinh()
        {
            const string sql = @"
IF OBJECT_ID('dbo.CAUHINH', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CAUHINH (
        MaCauHinh NVARCHAR(50) NOT NULL CONSTRAINT PK_CAUHINH PRIMARY KEY,
        GiaTri NVARCHAR(200) NOT NULL
    );
END
IF NOT EXISTS (SELECT 1 FROM dbo.CAUHINH WHERE MaCauHinh = @k)
    INSERT INTO dbo.CAUHINH (MaCauHinh, GiaTri) VALUES (@k, @v);";

            DatabaseHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@k", KhoaSoPhongMotTang),
                new SqlParameter("@v", MacDinhSoPhongMotTang.ToString())
            });
        }

        public static int LaySoPhongToiDaMotTang()
        {
            try
            {
                DamBaoBangCauHinh();
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    "SELECT GiaTri FROM dbo.CAUHINH WHERE MaCauHinh = @k",
                    new[] { new SqlParameter("@k", KhoaSoPhongMotTang) });

                if (dt.Rows.Count > 0 && int.TryParse(dt.Rows[0][0]?.ToString(), out int giaTri) && giaTri >= 1 && giaTri <= GioiHanToiDa)
                    return giaTri;
            }
            catch
            {
                // Fallback mặc định nếu DB chưa sẵn sàng
            }

            return MacDinhSoPhongMotTang;
        }

        public static void LuuSoPhongToiDaMotTang(int soPhongToiDa)
        {
            if (soPhongToiDa < 1 || soPhongToiDa > GioiHanToiDa)
                throw new ArgumentOutOfRangeException(nameof(soPhongToiDa),
                    $"Số phòng tối đa mỗi tầng phải nằm trong khoảng 1 đến {GioiHanToiDa}.");

            DamBaoBangCauHinh();
            const string sql = @"
IF EXISTS (SELECT 1 FROM dbo.CAUHINH WHERE MaCauHinh = @k)
    UPDATE dbo.CAUHINH SET GiaTri = @v WHERE MaCauHinh = @k;
ELSE
    INSERT INTO dbo.CAUHINH (MaCauHinh, GiaTri) VALUES (@k, @v);";

            DatabaseHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@k", KhoaSoPhongMotTang),
                new SqlParameter("@v", soPhongToiDa.ToString())
            });
        }

        public static int LayThuTuPhongLonNhatHienTai()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT SoPhong FROM PHONG");
            int maxThuTu = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (int.TryParse(row["SoPhong"]?.ToString(), out int soPhong) && soPhong > 0)
                {
                    int thuTu = soPhong % 100;
                    if (thuTu > maxThuTu) maxThuTu = thuTu;
                }
            }
            return maxThuTu;
        }
    }
}
