using System;

namespace QuanLyKhachSan
{
    public static class ChinhSachCoc
    {
        public const decimal TiLeToiThieu = 0.30m;

        public static bool LaCongTy(string? loaiKhach) => loaiKhach == "Khách công ty";

        public static decimal TinhCocToiThieu(decimal tongTienPhong)
        {
            if (tongTienPhong <= 0) return 0;
            return Math.Ceiling(tongTienPhong * TiLeToiThieu / 1000m) * 1000m;
        }

        public static bool CocChuaDatMucToiThieu(decimal tienCoc, decimal tongTienPhong)
        {
            if (tienCoc <= 0) return false;
            return tienCoc < TinhCocToiThieu(tongTienPhong);
        }
    }
}
