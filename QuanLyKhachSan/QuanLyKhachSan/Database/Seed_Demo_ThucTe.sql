-- =====================================================================
-- DỮ LIỆU DEMO THỰC TẾ (bổ sung): 10 khách, 10 đơn đủ trạng thái,
-- 10 lượt dịch vụ, 2 hóa đơn lịch sử đã thu đủ.
-- Chạy:
--   sqlcmd -S .\SQLEXPRESS -d QLKS_TN3 -C -I -f 65001 -b -i Seed_Demo_ThucTe.sql
-- Đặc điểm:
--   * Chỉ INSERT/UPDATE, KHÔNG xóa dữ liệu đang có; chạy lại sẽ bỏ qua.
--   * Mọi ngày neo theo GETDATE() (D = ngày chạy script).
--   * Toàn bộ trong một transaction: lỗi bất kỳ sẽ rollback.
--   * KHÔNG đụng 2 phòng 106 (Single) và 504 (Superior): giữ 'Trống'
--     để test nhập tay đặt phòng / nhận phòng.
--
-- KỊCH BẢN:
--   A1 Lê... (công ty)  401 Deluxe  D+2 -> D+4  Đã xác nhận, cọc 1.000.000
--   A2 khách lẻ         102 Standard D+4 -> D+6 Đã xác nhận, cọc 500.000
--   A3 công ty          201 Superior D+8 -> D+10 Đã xác nhận, cọc 800.000
--   B1 khách lẻ         502 Superior D+3 -> D+5 Chờ xác nhận, chưa cọc
--   B2 công ty (2 phòng) 404 Suite + 204 Superior D+5 -> D+7 Chờ xác nhận
--   C1 khách lẻ         106 Single   D-9 -> D-7  Hoàn thành, hóa đơn 840.000 (cọc 300.000)
--   C2 công ty          504 Superior D-14 -> D-12 Hoàn thành, hóa đơn 1.760.000
--   D1 khách lẻ         106 Single   D+3 -> D+5  Đã hủy
--   D2 khách lẻ         504 Superior D-2 -> D-1  No-show, cọc 200.000
--   E1 công ty          403 Deluxe   D-5 -> D-3  Hoàn thành, hóa đơn 2.750.000, mới thu 1.500.000 (còn nợ)
-- =====================================================================

USE QLKS_TN3;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

BEGIN TRY
    BEGIN TRAN;

    IF EXISTS (SELECT 1 FROM dbo.KHACHANG WHERE CCCD = '099201001234')
    BEGIN
        ROLLBACK TRAN;
        PRINT N'Dữ liệu demo thực tế đã tồn tại, không thêm lần nữa (xóa theo hướng dẫn nếu muốn nạp lại).';
        RETURN;
    END

    DECLARE @letan  INT = (SELECT MaNV FROM dbo.NHANVIEN WHERE TenDangNhap = 'letan');
    DECLARE @letan2 INT = (SELECT MaNV FROM dbo.NHANVIEN WHERE TenDangNhap = 'letan2');
    DECLARE @buong  INT = (SELECT MaNV FROM dbo.NHANVIEN WHERE TenDangNhap = 'buongphong');
    DECLARE @ketoan INT = (SELECT MaNV FROM dbo.NHANVIEN WHERE TenDangNhap = 'ketoan');

    DECLARE @d0date DATE = CAST(GETDATE() AS DATE);
    DECLARE @d0     DATETIME = CAST(@d0date AS DATETIME);

    -- Mốc thời gian (phút kể từ 00:00 của ngày tương ứng)
    DECLARE @a1n DATETIME = DATEADD(MINUTE,  840, DATEADD(DAY,  2, @d0)); -- D+2 14:00
    DECLARE @a1t DATETIME = DATEADD(MINUTE,  720, DATEADD(DAY,  4, @d0)); -- D+4 12:00
    DECLARE @a2n DATETIME = DATEADD(MINUTE,  840, DATEADD(DAY,  4, @d0)); -- D+4 14:00
    DECLARE @a2t DATETIME = DATEADD(MINUTE,  720, DATEADD(DAY,  6, @d0)); -- D+6 12:00
    DECLARE @a3n DATETIME = DATEADD(MINUTE,  840, DATEADD(DAY,  8, @d0)); -- D+8 14:00
    DECLARE @a3t DATETIME = DATEADD(MINUTE,  720, DATEADD(DAY, 10, @d0)); -- D+10 12:00
    DECLARE @b1n DATETIME = DATEADD(MINUTE,  840, DATEADD(DAY,  3, @d0)); -- D+3 14:00
    DECLARE @b1t DATETIME = DATEADD(MINUTE,  720, DATEADD(DAY,  5, @d0)); -- D+5 12:00
    DECLARE @b2n DATETIME = DATEADD(MINUTE,  840, DATEADD(DAY,  5, @d0)); -- D+5 14:00
    DECLARE @b2t DATETIME = DATEADD(MINUTE,  720, DATEADD(DAY,  7, @d0)); -- D+7 12:00
    DECLARE @c1n DATETIME = DATEADD(MINUTE,  840, DATEADD(DAY, -9, @d0)); -- D-9 14:00
    DECLARE @c1t DATETIME = DATEADD(MINUTE,  720, DATEADD(DAY, -7, @d0)); -- D-7 12:00
    DECLARE @c2n DATETIME = DATEADD(MINUTE,  840, DATEADD(DAY,-14, @d0)); -- D-14 14:00
    DECLARE @c2t DATETIME = DATEADD(MINUTE,  720, DATEADD(DAY,-12, @d0)); -- D-12 12:00
    DECLARE @d1n DATETIME = DATEADD(MINUTE,  840, DATEADD(DAY,  3, @d0)); -- D+3 14:00
    DECLARE @d1t DATETIME = DATEADD(MINUTE,  720, DATEADD(DAY,  5, @d0)); -- D+5 12:00
    DECLARE @d2n DATETIME = DATEADD(MINUTE,  840, DATEADD(DAY, -2, @d0)); -- D-2 14:00
    DECLARE @d2t DATETIME = DATEADD(MINUTE,  720, DATEADD(DAY, -1, @d0)); -- D-1 12:00

    DECLARE @lpStd INT = (SELECT MaLoaiPhong FROM dbo.LOAIPHONG WHERE TenLoaiPhong = N'Standard');
    DECLARE @lpSup INT = (SELECT MaLoaiPhong FROM dbo.LOAIPHONG WHERE TenLoaiPhong = N'Superior');
    DECLARE @lpDel INT = (SELECT MaLoaiPhong FROM dbo.LOAIPHONG WHERE TenLoaiPhong = N'Deluxe');
    DECLARE @lpSui INT = (SELECT MaLoaiPhong FROM dbo.LOAIPHONG WHERE TenLoaiPhong = N'Suite');
    DECLARE @lpSin INT = (SELECT MaLoaiPhong FROM dbo.LOAIPHONG WHERE TenLoaiPhong = N'Single');

    DECLARE @p102 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '102');
    DECLARE @p106 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '106');
    DECLARE @p201 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '201');
    DECLARE @p204 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '204');
    DECLARE @p401 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '401');
    DECLARE @p403 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '403');
    DECLARE @p404 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '404');
    DECLARE @p502 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '502');
    DECLARE @p504 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '504');

    DECLARE @dvGiatUi INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Giặt ủi');
    DECLARE @dvAnSang INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Ăn sáng');
    DECLARE @dvDuaDon INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Đưa đón sân bay');
    DECLARE @dvMinibar INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Minibar');
    DECLARE @dvSpa     INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Spa thư giãn');
    DECLARE @dvNuoc    INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Nước suối');
    DECLARE @dvGiatHap INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Giặt hấp');
    DECLARE @dvHoBoi   INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Hồ bơi vô cực');

    -- -----------------------------------------------------------------
    -- 1. KHÁCH HÀNG (5 khách lẻ + 5 khách công ty) — CCCD/SĐT/MST mới
    -- -----------------------------------------------------------------
    INSERT INTO dbo.KHACHANG (HoTen, GioiTinh, CCCD, SDT, Email, QuocTich, LoaiKhach) VALUES
        (N'Nguyễn Hoàng Phúc', N'Nam', '099201001234', '0905123451', 'hoangphuc@demo.vn', N'Việt Nam', N'Khách lẻ'),
        (N'Trần Lê Thu Trang', N'Nữ',  '099202002345', '0905123452', 'thutrang@demo.vn',  N'Việt Nam', N'Khách lẻ'),
        (N'Lê Quốc Cường',     N'Nam', '099203003456', '0905123453', 'quoccuong@demo.vn', N'Việt Nam', N'Khách lẻ'),
        (N'Phạm Thùy Dung',    N'Nữ',  '099204004567', '0905123454', 'thuydung@demo.vn',  N'Việt Nam', N'Khách lẻ'),
        (N'Bùi Đăng Khoa',     N'Nam', '099205005678', '0905123455', 'dangkhoa@demo.vn',  N'Việt Nam', N'Khách lẻ');

    INSERT INTO dbo.KHACHANG (HoTen, GioiTinh, CCCD, SDT, Email, QuocTich, LoaiKhach,
                              TenDoanhNghiep, MaSoThue, DiaChiDoanhNghiep) VALUES
        (N'Trương Văn Hòa',        N'Nam', '099206006789', '0905123456', 'vanhoa@dongavlx.vn',  N'Việt Nam', N'Khách công ty',
         N'Công ty TNHH Vật liệu Xây dựng Đông Á', '0319874561', N'128 Nguyễn Văn Linh, Phường Tân Phú, Quận 7, TP.HCM'),
        (N'Nguyễn Thị Hương Giang', N'Nữ',  '099207007890', '0905123457', 'huonggiang@vietthanh.vn', N'Việt Nam', N'Khách công ty',
         N'Công ty Cổ phần Cà phê Việt Thành', '0319874562', N'45 Lý Thường Kiệt, Phường 7, Quận 10, TP.HCM'),
        (N'Đinh Minh Tuấn',        N'Nam', '099208008901', '0905123458', 'minhtuan@sghn-logistics.vn', N'Việt Nam', N'Khách công ty',
         N'Công ty TNHH Logistics Sài Gòn - Hà Nội', '0319874563', N'22 Trường Sơn, Phường 2, Quận Tân Bình, TP.HCM'),
        (N'Lâm Thanh Vân',         N'Nữ',  '099209009012', '0905123459', 'thanhvan@ansinhpharma.vn', N'Việt Nam', N'Khách công ty',
         N'Công ty Cổ phần Dược phẩm An Sinh', '0319874564', N'76 Nguyễn Trãi, Phường 3, Quận 5, TP.HCM'),
        (N'Hồ Nhật Minh',          N'Nam', '099210010123', '0905123460', 'nhatminh@evncmc.vn', N'Việt Nam', N'Khách công ty',
         N'Tập đoàn Điện lực Miền Trung - Công ty CP', '0319874565', N'189 Hàm Nghi, Phường Nguyễn Thái Bình, Quận 1, TP.HCM');

    DECLARE @kh1 INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '099201001234');
    DECLARE @kh2 INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '099202002345');
    DECLARE @kh3 INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '099203003456');
    DECLARE @kh4 INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '099204004567');
    DECLARE @kh5 INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '099205005678');
    DECLARE @kh6 INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '099206006789');
    DECLARE @kh7 INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '099207007890');
    DECLARE @kh8 INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '099208008901');
    DECLARE @kh9 INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '099209009012');
    DECLARE @kh10 INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '099210010123');

    -- -----------------------------------------------------------------
    -- 2. ĐƠN A1: ĐÃ XÁC NHẬN — 401 Deluxe, D+2 -> D+4, cọc 1.000.000
    -- -----------------------------------------------------------------
    DECLARE @dpA1 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh6, @letan, DATEADD(DAY, -3, GETDATE()), 1000000, N'Đã xác nhận',
            N'DEMO · Đoàn 2 khách công tác, đã cọc 1.000.000');
    SET @dpA1 = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpA1, @lpDel, @p401, @a1n, @a1t, 1200000);

    -- -----------------------------------------------------------------
    -- 3. ĐƠN A2: ĐÃ XÁC NHẬN — 102 Standard, D+4 -> D+6, cọc 500.000
    -- -----------------------------------------------------------------
    DECLARE @dpA2 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh2, @letan, DATEADD(DAY, -1, GETDATE()), 500000, N'Đã xác nhận',
            N'DEMO · Khách lẻ ở 2 đêm, đã cọc 500.000');
    SET @dpA2 = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpA2, @lpStd, @p102, @a2n, @a2t, 500000);

    -- -----------------------------------------------------------------
    -- 4. ĐƠN A3: ĐÃ XÁC NHẬN — 201 Superior, D+8 -> D+10, cọc 800.000
    -- -----------------------------------------------------------------
    DECLARE @dpA3 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh7, @letan, DATEADD(DAY, -2, GETDATE()), 800000, N'Đã xác nhận',
            N'DEMO · Khách công ty, thanh toán bằng chuyển khoản, đã cọc 800.000');
    SET @dpA3 = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpA3, @lpSup, @p201, @a3n, @a3t, 800000);

    -- -----------------------------------------------------------------
    -- 5. ĐƠN B1: CHỜ XÁC NHẬN — 502 Superior, D+3 -> D+5, chưa cọc
    -- -----------------------------------------------------------------
    DECLARE @dpB1 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh1, @letan2, GETDATE(), 0, N'Chờ xác nhận',
            N'DEMO · Đặt qua điện thoại, chờ khách xác nhận lại');
    SET @dpB1 = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB1, @lpSup, @p502, @b1n, @b1t, 800000);

    -- -----------------------------------------------------------------
    -- 6. ĐƠN B2: CHỜ XÁC NHẬN, 2 PHÒNG — 404 Suite + 204 Superior, D+5 -> D+7
    --    -> test "Sửa đơn" / "Nhận phòng từng phòng" / "Thanh toán gộp"
    -- -----------------------------------------------------------------
    DECLARE @dpB2 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh8, @letan, GETDATE(), 0, N'Chờ xác nhận',
            N'DEMO · Đoàn công tác 2 phòng (Suite + Superior), chưa cọc');
    SET @dpB2 = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat) VALUES
        (@dpB2, @lpSui, @p404, @b2n, @b2t, 2000000),
        (@dpB2, @lpSup, @p204, @b2n, @b2t, 800000);

    -- -----------------------------------------------------------------
    -- 7. ĐƠN C1: HOÀN THÀNH — 106 Single, D-9 -> D-7
    --    Phòng 600.000 + Ăn sáng 240.000, cọc 300.000 -> thu thêm 540.000
    -- -----------------------------------------------------------------
    DECLARE @dpC1 INT, @ctC1 INT, @plC1 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh3, @letan, DATEADD(DAY, -11, GETDATE()), 300000, N'Hoàn thành',
            N'DEMO · Khách lẻ ở 2 đêm, đã trả phòng và thanh toán đủ');
    SET @dpC1 = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpC1, @lpSin, @p106, @c1n, @c1t, 300000);
    SET @ctC1 = SCOPE_IDENTITY();
    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctC1, @p106, @letan, @ketoan, DATEADD(MINUTE, 15, @c1n), DATEADD(MINUTE, -10, @c1t),
            300000, 1, N'Đã check-out', 300000);
    SET @plC1 = SCOPE_IDENTITY();
    INSERT INTO dbo.KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@plC1, @kh3, 1);
    INSERT INTO dbo.SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV) VALUES
        (@plC1, @dvAnSang, 2, 120000, DATEADD(MINUTE, 420, DATEADD(DAY, -8, @d0)), @buong);

    DECLARE @hdC1 INT;
    INSERT INTO dbo.HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
    VALUES (@dpC1, @ketoan, NULL, @c1t, 600000, 240000, 0, 300000, 540000, N'Đã thanh toán');
    SET @hdC1 = SCOPE_IDENTITY();
    INSERT INTO dbo.HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@hdC1, @plC1);
    INSERT INTO dbo.THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan, MaGiaoDich)
    VALUES (@hdC1, N'Tiền mặt', 540000, DATEADD(MINUTE, 5, @c1t), NULL);

    -- -----------------------------------------------------------------
    -- 8. ĐƠN C2: HOÀN THÀNH — 504 Superior, D-14 -> D-12
    --    Phòng 1.600.000 + Minibar 160.000 -> thu đủ 1.760.000
    -- -----------------------------------------------------------------
    DECLARE @dpC2 INT, @ctC2 INT, @plC2 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh9, @letan, DATEADD(DAY, -16, GETDATE()), 0, N'Hoàn thành',
            N'DEMO · Khách công ty ở 2 đêm, xuất hóa đơn chuyển khoản');
    SET @dpC2 = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpC2, @lpSup, @p504, @c2n, @c2t, 800000);
    SET @ctC2 = SCOPE_IDENTITY();
    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctC2, @p504, @letan, @letan, DATEADD(MINUTE, 10, @c2n), DATEADD(MINUTE, -15, @c2t),
            800000, 2, N'Đã check-out', 0);
    SET @plC2 = SCOPE_IDENTITY();
    INSERT INTO dbo.KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@plC2, @kh9, 1);
    INSERT INTO dbo.SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV) VALUES
        (@plC2, @dvMinibar, 2, 80000, DATEADD(MINUTE, 1200, DATEADD(DAY, -13, @d0)), @buong);

    DECLARE @hdC2 INT;
    INSERT INTO dbo.HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
    VALUES (@dpC2, @ketoan, NULL, @c2t, 1600000, 160000, 0, 0, 1760000, N'Đã thanh toán');
    SET @hdC2 = SCOPE_IDENTITY();
    INSERT INTO dbo.HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@hdC2, @plC2);
    INSERT INTO dbo.THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan, MaGiaoDich)
    VALUES (@hdC2, N'Chuyển khoản', 1760000, DATEADD(MINUTE, 10, @c2t), N'CK-DEMO-ANSINH-01');

    -- -----------------------------------------------------------------
    -- 9. ĐƠN D1: ĐÃ HỦY — 106 Single, D+3 -> D+5 (không giữ phòng)
    -- -----------------------------------------------------------------
    DECLARE @dpD1 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh4, @letan, DATEADD(DAY, -1, GETDATE()), 0, N'Đã hủy',
            N'DEMO · Khách hủy do đổi lịch công tác, đã hoàn cọc');
    SET @dpD1 = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpD1, @lpSin, @p106, @d1n, @d1t, 300000);

    -- -----------------------------------------------------------------
    -- 10. ĐƠN D2: NO-SHOW — 504 Superior, D-2 -> D-1, cọc 200.000
    -- -----------------------------------------------------------------
    DECLARE @dpD2 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh5, @letan2, DATEADD(DAY, -4, GETDATE()), 200000, N'No-show',
            N'DEMO · Khách không đến, không liên hệ được; giữ cọc 200.000');
    SET @dpD2 = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpD2, @lpSup, @p504, @d2n, @d2t, 800000);

    -- -----------------------------------------------------------------
    -- 10b. ĐƠN E1: HOÀN THÀNH, THANH TOÁN MỘT PHẦN — 403 Deluxe, D-5 -> D-3
    --      Phòng 2.400.000 + đưa đón sân bay 350.000 = 2.750.000
    --      Đã thu 1.500.000 -> còn nợ công ty 1.250.000 (demo công nợ / thu nhiều lần)
    -- -----------------------------------------------------------------
    DECLARE @e1n DATETIME = DATEADD(MINUTE,  840, DATEADD(DAY, -5, @d0)); -- D-5 14:00
    DECLARE @e1t DATETIME = DATEADD(MINUTE,  720, DATEADD(DAY, -3, @d0)); -- D-3 12:00

    DECLARE @dpE1 INT, @ctE1 INT, @plE1 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh10, @letan, DATEADD(DAY, -7, GETDATE()), 0, N'Hoàn thành',
            N'DEMO · Đoàn công ty trả trước một phần, còn nợ 1.250.000');
    SET @dpE1 = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpE1, @lpDel, @p403, @e1n, @e1t, 1200000);
    SET @ctE1 = SCOPE_IDENTITY();
    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctE1, @p403, @letan, @ketoan, DATEADD(MINUTE, 5, @e1n), DATEADD(MINUTE, -20, @e1t),
            1200000, 2, N'Đã check-out', 0);
    SET @plE1 = SCOPE_IDENTITY();
    INSERT INTO dbo.KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@plE1, @kh10, 1);
    INSERT INTO dbo.SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV) VALUES
        (@plE1, @dvDuaDon, 1, 350000, DATEADD(MINUTE, 810, DATEADD(DAY, -5, @d0)), @buong);

    DECLARE @hdE1 INT;
    INSERT INTO dbo.HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
    VALUES (@dpE1, @ketoan, NULL, @e1t, 2400000, 350000, 0, 0, 2750000, N'Thanh toán một phần');
    SET @hdE1 = SCOPE_IDENTITY();
    INSERT INTO dbo.HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@hdE1, @plE1);
    INSERT INTO dbo.THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan, MaGiaoDich)
    VALUES (@hdE1, N'Chuyển khoản', 1500000, DATEADD(MINUTE, 10, @e1t), N'CK-DEMO-EVN-01');

    -- -----------------------------------------------------------------
    -- 11. DỊCH VỤ ĐANG PHÁT SINH cho các phiếu đang lưu trú (8 lượt)
    --     (tổng tiền dịch vụ của từng phiếu thay đổi khi trả phòng -> demo thật)
    -- -----------------------------------------------------------------
    INSERT INTO dbo.SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
    SELECT PLT.MaPhieuLuuTru, X.MaDV, X.SoLuong, DV.DonGia, X.ThoiGian, @buong
    FROM (VALUES
        (1,  @dvGiatHap, 2, DATEADD(MINUTE, 1140, DATEADD(DAY, -1, @d0))),
        (2,  @dvNuoc,    3, DATEADD(MINUTE,  600, DATEADD(DAY, -1, @d0))),
        (3,  @dvAnSang,  2, DATEADD(MINUTE,  420, @d0)),
        (4,  @dvHoBoi,   2, DATEADD(MINUTE,  930, @d0)),
        (5,  @dvMinibar, 3, DATEADD(MINUTE, 1260, DATEADD(DAY, -1, @d0))),
        (6,  @dvGiatUi,  4, DATEADD(MINUTE,  780, DATEADD(DAY, -1, @d0))),
        (21, @dvSpa,     1, DATEADD(MINUTE,  960, DATEADD(DAY, -1, @d0))),
        (21, @dvNuoc,    2, DATEADD(MINUTE,  300, @d0))
    ) AS X(MaPLT, MaDV, SoLuong, ThoiGian)
    JOIN dbo.PHIEULUUTRU PLT ON PLT.MaPhieuLuuTru = X.MaPLT
    JOIN dbo.DICHVU DV ON DV.MaDV = X.MaDV;

    -- -----------------------------------------------------------------
    -- 12. GIỮ CỜ 'Đã đặt' CHO PHÒNG CÓ ĐƠN TƯƠNG LAI
    --     Chỉ đổi phòng đang 'Trống'; không đụng 102/201/204 (đang ở/đã đặt)
    -- -----------------------------------------------------------------
    UPDATE dbo.PHONG SET TrangThai = N'Đã đặt'
    WHERE MaPhong IN (@p401, @p404, @p502) AND TrangThai = N'Trống';

    COMMIT TRAN;

    PRINT N'Đã thêm dữ liệu demo thực tế.';
    PRINT N'  - 10 khách mới (5 lẻ + 5 công ty), CCCD bắt đầu bằng 0992...';
    PRINT N'  - A1/A2/A3: Đã xác nhận (401, 102, 201) · B1/B2: Chờ xác nhận (502, 404+204)';
    PRINT N'  - C1/C2: Hoàn thành + hóa đơn đã thu đủ · E1: hóa đơn thu một phần (còn nợ 1.250.000)';
    PRINT N'  - D1: Đã hủy · D2: No-show';
    PRINT N'  - Phòng 106 và 504 vẫn Trống để test nhập tay.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    PRINT N'LỖI: ' + ERROR_MESSAGE();
    THROW;
END CATCH
GO
