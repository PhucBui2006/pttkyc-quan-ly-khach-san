using System;
using System.Collections.Generic;

namespace QuanLyKhachSan
{
    public static class QuyenHan
    {
        public const string Dashboard = "Dashboard";
        public const string RoomMap = "RoomMap";
        public const string Booking = "Booking";
        public const string Rooms = "Rooms";
        public const string RoomTypes = "RoomTypes";
        public const string Customers = "Customers";
        public const string Services = "Services";
        public const string ServiceUsage = "ServiceUsage";
        public const string Promotions = "Promotions";
        public const string Payment = "Payment";
        public const string Statistics = "Statistics";
        public const string Employees = "Employees";
        public const string Audit = "Audit";
        public const string Invoices = "Invoices";
        public const string Settings = "Settings";

        private static readonly Dictionary<string, string[]> QuyenTheoChucVu = new Dictionary<string, string[]>
        {
            ["Quản lý"] = new[] { Dashboard, RoomMap, Booking, Rooms, RoomTypes, Customers, Services, ServiceUsage, Promotions, Payment, Statistics, Employees, Audit, Invoices, Settings },
            ["Lễ tân"] = new[] { Dashboard, RoomMap, Booking, Rooms, Customers, Services, ServiceUsage, Promotions, Payment, Invoices },
            ["Buồng phòng"] = new[] { Dashboard, RoomMap, Rooms },
            ["Kế toán"] = new[] { Dashboard, Customers, Payment, Statistics, Invoices }
        };

        public static bool ChoPhep(string chucVu, string chucNang)
        {
            if (string.IsNullOrEmpty(chucVu) || string.IsNullOrEmpty(chucNang)) return false;
            if (QuyenTheoChucVu.TryGetValue(chucVu, out string[] danhSach))
                return Array.IndexOf(danhSach, chucNang) >= 0;
            return false;
        }
    }
}
