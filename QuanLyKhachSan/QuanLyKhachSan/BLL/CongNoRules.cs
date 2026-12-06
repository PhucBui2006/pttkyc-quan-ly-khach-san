using System;

namespace QuanLyKhachSan
{
    public static class CongNoRules
    {
        public const int SoNgayHanThanhToan = 7;
        public const decimal TyLePhatMoiNgay = 0.0005m;

        public static DateTime HanThanhToan(DateTime ngayLap) => ngayLap.Date.AddDays(SoNgayHanThanhToan);

        public static int SoNgayQuaHan(DateTime ngayLap, DateTime homNay)
            => Math.Max(0, (homNay.Date - HanThanhToan(ngayLap)).Days);

        public static decimal TinhPhat(decimal conNo, int soNgayQuaHan)
            => soNgayQuaHan > 0
                ? Math.Round(conNo * TyLePhatMoiNgay * soNgayQuaHan, 0, MidpointRounding.AwayFromZero)
                : 0;
    }
}
