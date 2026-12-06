using System;

namespace QuanLyKhachSan
{
    public static class BillingCalculator
    {
        public static readonly TimeSpan GioTraChuan = new TimeSpan(12, 0, 0);
        public const int GioNguongPhuThu = 6;

        public struct KetQuaTinhPhong
        {
            public int SoDem;
            public decimal PhuThuQuaGio;
            public decimal TongTienPhong;
        }

        public static DateTime HanTra(DateTime ngayCheckIn, object ngayTraDuKien)
            => ngayTraDuKien == null || ngayTraDuKien == DBNull.Value
                ? ngayCheckIn.AddDays(1)
                : Convert.ToDateTime(ngayTraDuKien);

        public static KetQuaTinhPhong TinhTienPhong(DateTime ngayCheckIn, DateTime gioTra, DateTime hanTra, decimal donGiaMotDem)
        {
            int soDem = (gioTra.Date - ngayCheckIn.Date).Days;
            if (soDem <= 0) soDem = 1;

            decimal phuThu = 0;
            TimeSpan qua = gioTra - hanTra;
            if (qua > TimeSpan.Zero)
                phuThu = qua.TotalHours < GioNguongPhuThu ? donGiaMotDem * 0.5m : donGiaMotDem;

            return new KetQuaTinhPhong
            {
                SoDem = soDem,
                PhuThuQuaGio = phuThu,
                TongTienPhong = soDem * donGiaMotDem + phuThu
            };
        }

        public static string MoTaPhuThu(KetQuaTinhPhong kq, decimal donGiaMotDem)
        {
            if (kq.PhuThuQuaGio <= 0) return "";
            string muc = kq.PhuThuQuaGio >= donGiaMotDem ? "100% (thêm 1 đêm)" : "50% giá đêm";
            return $"Phụ thu quá giờ ({muc})";
        }

        public static string MucPhanTramPhuThu(DateTime gioTra, DateTime hanTra)
        {
            TimeSpan qua = gioTra - hanTra;
            if (qua <= TimeSpan.Zero) return "0%";
            if (qua.TotalHours < GioNguongPhuThu) return "50%";
            return "100%";
        }

        public static TimeSpan GioQuaHan(DateTime gioTra, DateTime hanTra)
            => gioTra > hanTra ? gioTra - hanTra : TimeSpan.Zero;

        public static decimal LamTronTien(decimal tien) => Math.Round(tien, 0, MidpointRounding.AwayFromZero);

        public static decimal TinhTienGiam(decimal tongTienPhong, decimal tongTienDV, decimal phanTramGiam)
            => LamTronTien((tongTienPhong + tongTienDV) * (phanTramGiam / 100));

        public static (decimal ConLai, decimal TongThanhToan) TinhTongThanhToan(
            decimal tongTienPhong, decimal tongTienDV, decimal tienGiam, decimal tienCoc)
        {
            decimal conLai = tongTienPhong + tongTienDV - tienGiam - tienCoc;
            return (conLai, conLai < 0 ? 0 : LamTronTien(conLai));
        }
    }
}
