using System;

namespace QuanLyKhachSan
{
    public static class VietnameseNumberReader
    {
        private static readonly string[] ChuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
        private static readonly string[] DonViTien = { "", "nghìn", "triệu", "tỷ", "nghìn tỷ", "triệu tỷ" };

        public static string DocSo(decimal soTien)
        {
            long n = (long)Math.Round(soTien, 0, MidpointRounding.AwayFromZero);
            if (n == 0) return "Không đồng";
            if (n < 0) return "Âm " + DocSo(-n);

            string ketQua = "";
            int donViIndex = 0;

            while (n > 0)
            {
                int baChuSo = (int)(n % 1000);
                if (baChuSo > 0)
                {
                    string chuoiBaChuSo = DocBaChuSo(baChuSo, n >= 1000);
                    ketQua = chuoiBaChuSo + " " + DonViTien[donViIndex] + " " + ketQua;
                }
                n /= 1000;
                donViIndex++;
            }

            ketQua = ketQua.Trim();
            if (string.IsNullOrWhiteSpace(ketQua)) return "Không đồng";

            ketQua = char.ToUpper(ketQua[0]) + ketQua.Substring(1) + " đồng chẵn";
            while (ketQua.Contains("  ")) ketQua = ketQua.Replace("  ", " ");
            return ketQua;
        }

        private static string DocBaChuSo(int so, bool coHangCaoHon)
        {
            int tram = so / 100;
            int chuc = (so % 100) / 10;
            int donVi = so % 10;

            string chuoi = "";

            if (tram > 0 || coHangCaoHon)
            {
                chuoi += ChuSo[tram] + " trăm";
            }

            if (chuc > 1)
            {
                chuoi += (string.IsNullOrEmpty(chuoi) ? "" : " ") + ChuSo[chuc] + " mươi";
                if (donVi == 1) chuoi += " mốt";
                else if (donVi == 4) chuoi += " tư";
                else if (donVi == 5) chuoi += " lăm";
                else if (donVi > 0) chuoi += " " + ChuSo[donVi];
            }
            else if (chuc == 1)
            {
                chuoi += (string.IsNullOrEmpty(chuoi) ? "" : " ") + "mười";
                if (donVi == 1) chuoi += " một";
                else if (donVi == 5) chuoi += " lăm";
                else if (donVi > 0) chuoi += " " + ChuSo[donVi];
            }
            else
            {
                if (donVi > 0)
                {
                    if (!string.IsNullOrEmpty(chuoi))
                    {
                        chuoi += " lẻ " + ChuSo[donVi];
                    }
                    else
                    {
                        chuoi += ChuSo[donVi];
                    }
                }
            }

            return chuoi;
        }
    }
}
