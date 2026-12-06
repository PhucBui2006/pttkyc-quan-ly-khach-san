using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyKhachSan
{
    public static class Session
    {
        public static int MaNV { get; set; }
        public static string HoTen { get; set; }
        public static string TenChucVu { get; set; }

        public static bool DangXuat { get; set; }

        public static void Reset()
        {
            MaNV = 0;
            HoTen = "";
            TenChucVu = "";
        }
    }
}
