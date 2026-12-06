/* =============================================================
   DEMO: khách hàng trùng tên / gần giống tên
   - "Bùi Duy Mạnh" x2 và "Bui Duy Manh" x1
   - CCCD và SĐT mỗi hồ sơ KHÁC NHAU (CCCD là UNIQUE trong DB)
   - Chạy lại nhiều lần vẫn an toàn: bỏ qua hồ sơ đã có theo CCCD
   ============================================================= */
USE QLKS_TN3;
GO

IF NOT EXISTS (SELECT 1 FROM KHACHANG WHERE CCCD = '099311110001')
    INSERT INTO KHACHANG (HoTen, GioiTinh, CCCD, SDT, Email, QuocTich, LoaiKhach)
    VALUES (N'Bùi Duy Mạnh', N'Nam', '099311110001', '0913111101', 'manh.buiduy1@demo.vn', N'Việt Nam', N'Khách lẻ');

IF NOT EXISTS (SELECT 1 FROM KHACHANG WHERE CCCD = '099311110002')
    INSERT INTO KHACHANG (HoTen, GioiTinh, CCCD, SDT, Email, QuocTich, LoaiKhach)
    VALUES (N'Bùi Duy Mạnh', N'Nam', '099311110002', '0913111102', 'manh.buiduy2@demo.vn', N'Việt Nam', N'Khách lẻ');

IF NOT EXISTS (SELECT 1 FROM KHACHANG WHERE CCCD = '099311110003')
    INSERT INTO KHACHANG (HoTen, GioiTinh, CCCD, SDT, Email, QuocTich, LoaiKhach)
    VALUES (N'Bui Duy Manh', N'Nam', '099311110003', '0913111103', 'manh.buiduy3@demo.vn', N'Việt Nam', N'Khách lẻ');

SELECT MaKH, HoTen, CCCD, SDT, LoaiKhach
FROM KHACHANG
WHERE CCCD LIKE '0993111100%'
ORDER BY CCCD;

SELECT COUNT(*) AS TongKHACHANG FROM KHACHANG;
