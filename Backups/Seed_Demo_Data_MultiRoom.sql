-- =====================================================================
-- DỮ LIỆU MẪU BỔ SUNG: ĐƠN NHIỀU PHÒNG (test "Thêm phòng vào đơn" + "Thanh toán gộp")
-- Chạy:
--   sqlcmd -E -C -S .\SQLEXPRESS -d QLKS_TN3 -f 65001 -b -i Seed_Demo_Data_MultiRoom.sql
-- Đặc điểm:
--   * Chỉ INSERT/UPDATE, KHÔNG xóa dữ liệu đang có; chạy lại sẽ bỏ qua nếu đã tồn tại.
--   * Mọi ngày đều neo theo GETDATE() (D = ngày chạy script) để lúc demo luôn "sống".
--   * Tất cả nằm trong một transaction: lỗi bất kỳ sẽ rollback.
--
-- KỊCH BẢN DEMO:
--   Đơn N1 "Trịnh Gia Kiệt"  — Chờ xác nhận, 1 phòng 504 -> test nút "➕ Thêm phòng vào đơn"
--   Đơn N2 "Đoàn Thị Hồng Nhung" — Đã nhận phòng, 2 phòng đang ở (401 quá hạn, 502 đúng hạn)
--                               -> test nút "💳 Thanh toán gộp" (tổng thu 3.840.000 VNĐ)
--   Đơn N3 "Mai Anh Tuấn"    — Hoàn thành, 2 phòng đã trả, 1 HÓA ĐƠN GỘP lịch sử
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

    IF EXISTS (SELECT 1 FROM dbo.KHACHANG WHERE CCCD = '079214001122')
    BEGIN
        ROLLBACK TRAN;
        PRINT N'Dữ liệu demo nhiều phòng đã tồn tại, không thêm lần nữa.';
        RETURN;
    END

    DECLARE @nvLeTan  INT = (SELECT MaNV FROM dbo.NHANVIEN WHERE TenDangNhap = 'letan');
    DECLARE @nvBuong  INT = (SELECT MaNV FROM dbo.NHANVIEN WHERE TenDangNhap = 'buongphong');
    DECLARE @nvKeToan INT = (SELECT MaNV FROM dbo.NHANVIEN WHERE TenDangNhap = 'ketoan');

    DECLARE @d0 DATE = CAST(GETDATE() AS DATE);
    DECLARE @d0dt DATETIME = CAST(@d0 AS DATETIME);

    -- Các mốc thời gian (phút kể từ 00:00)
    DECLARE @d1n  DATETIME = DATEADD(MINUTE,  840, DATEADD(DAY,  1, @d0dt)); -- D+1 14:00
    DECLARE @d2t  DATETIME = DATEADD(MINUTE,  720, DATEADD(DAY,  2, @d0dt)); -- D+2 12:00
    DECLARE @inA  DATETIME = DATEADD(MINUTE,  840, DATEADD(DAY, -2, @d0dt)); -- D-2 14:00
    DECLARE @hanA DATETIME = DATEADD(MINUTE,  720, DATEADD(DAY, -1, @d0dt)); -- D-1 12:00
    DECLARE @inB  DATETIME = DATEADD(MINUTE,  840, DATEADD(DAY, -1, @d0dt)); -- D-1 14:00
    DECLARE @hanB DATETIME = DATEADD(MINUTE,  720, DATEADD(DAY,  1, @d0dt)); -- D+1 12:00
    DECLARE @n3n  DATETIME = DATEADD(MINUTE,  840, DATEADD(DAY, -7, @d0dt)); -- D-7 14:00
    DECLARE @n3t  DATETIME = DATEADD(MINUTE,  720, DATEADD(DAY, -5, @d0dt)); -- D-5 12:00

    DECLARE @lpSup INT = (SELECT MaLoaiPhong FROM dbo.LOAIPHONG WHERE TenLoaiPhong = N'Superior');
    DECLARE @lpDel INT = (SELECT MaLoaiPhong FROM dbo.LOAIPHONG WHERE TenLoaiPhong = N'Deluxe');

    DECLARE @p205 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '205');
    DECLARE @p401 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '401');
    DECLARE @p502 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '502');
    DECLARE @p504 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '504');

    DECLARE @dvAnSang INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Ăn sáng');
    DECLARE @dvMinibar INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Minibar');
    DECLARE @dvNuoc   INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Nước suối');

    -- -----------------------------------------------------------------
    -- 1. KHÁCH HÀNG MỚI (3 người)
    -- -----------------------------------------------------------------
    INSERT INTO dbo.KHACHANG (HoTen, GioiTinh, CCCD, SDT, Email, QuocTich) VALUES
        (N'Trịnh Gia Kiệt',     N'Nam', '079214001122', '0909112233', 'giakiet@demo.vn',   N'Việt Nam'),
        (N'Đoàn Thị Hồng Nhung', N'Nữ', '052215008765', '0977334455', 'hongnhung@demo.vn', N'Việt Nam'),
        (N'Mai Anh Tuấn',       N'Nam', '048302011223', '0933556677', 'anhtuan@demo.vn',   N'Việt Nam');

    DECLARE @khN1 INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '079214001122');
    DECLARE @khN2 INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '052215008765');
    DECLARE @khN3 INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '048302011223');

    -- -----------------------------------------------------------------
    -- 2. ĐƠN N1: CHỜ XÁC NHẬN, 1 PHÒNG (504) — test "Thêm phòng vào đơn"
    --    (khách sẽ bấm Sửa -> chọn thêm phòng 205/502 -> lưới hiện 2 dòng)
    -- -----------------------------------------------------------------
    DECLARE @dpN1 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@khN1, @nvLeTan, GETDATE(), 0, N'Chờ xác nhận', N'Đặt 1 phòng trước; sẽ bổ sung thêm phòng cho đoàn');
    SET @dpN1 = SCOPE_IDENTITY();

    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpN1, @lpSup, @p504, @d1n, @d2t, 800000);

    -- -----------------------------------------------------------------
    -- 3. ĐƠN N2: ĐÃ NHẬN PHÒNG, 2 PHÒNG ĐANG Ở — test "Thanh toán gộp"
    --    401 (Deluxe): quá hạn trả >= 6 giờ -> phụ thu 100%
    --    502 (Superior): đúng hạn -> không phụ thu
    --    Cọc đơn 1.000.000; dự kiến tổng thu khi gộp: 3.840.000 VNĐ
    -- -----------------------------------------------------------------
    DECLARE @dpN2 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@khN2, @nvLeTan, DATEADD(DAY, -3, GETDATE()), 1000000, N'Đã nhận phòng', N'Đoàn gia đình 2 phòng, nhận cùng ngày');
    SET @dpN2 = SCOPE_IDENTITY();

    DECLARE @ctN2a INT, @ctN2b INT;
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpN2, @lpDel, @p401, @inA, @hanA, 1200000);
    SET @ctN2a = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpN2, @lpSup, @p502, @inB, @hanB, 800000);
    SET @ctN2b = SCOPE_IDENTITY();

    DECLARE @plN2a INT, @plN2b INT;
    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctN2a, @p401, @nvLeTan, NULL, DATEADD(MINUTE, 10, @inA), NULL, 1200000, 2, N'Đang lưu trú', 0);
    SET @plN2a = SCOPE_IDENTITY();
    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctN2b, @p502, @nvLeTan, NULL, DATEADD(MINUTE, 20, @inB), NULL, 800000, 2, N'Đang lưu trú', 0);
    SET @plN2b = SCOPE_IDENTITY();

    INSERT INTO dbo.KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES
        (@plN2a, @khN2, 1),
        (@plN2b, @khN2, 0);

    -- Dịch vụ: 401 dùng Minibar + Ăn sáng (400.000), 502 dùng Nước suối (40.000)
    INSERT INTO dbo.SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV) VALUES
        (@plN2a, @dvMinibar, 2, 80000,  DATEADD(MINUTE, 1210, DATEADD(DAY, -2, @d0dt)), @nvLeTan),
        (@plN2a, @dvAnSang, 2, 120000, DATEADD(MINUTE,  450, DATEADD(DAY, -1, @d0dt)), @nvBuong),
        (@plN2b, @dvNuoc,   2, 20000,  DATEADD(MINUTE,  960, DATEADD(DAY, -1, @d0dt)), @nvBuong);

    -- -----------------------------------------------------------------
    -- 4. ĐƠN N3: HOÀN THÀNH, 2 PHÒNG ĐÃ TRẢ — 1 HÓA ĐƠN GỘP LỊCH SỬ
    --    (1 hóa đơn cho 2 phiếu lưu trú, đã thu đủ 3.200.000)
    -- -----------------------------------------------------------------
    DECLARE @dpN3 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@khN3, @nvLeTan, DATEADD(DAY, -10, GETDATE()), 0, N'Hoàn thành', N'Đoàn 2 phòng đã trả; hóa đơn gộp 1 lần');
    SET @dpN3 = SCOPE_IDENTITY();

    DECLARE @ctN3a INT, @ctN3b INT;
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpN3, @lpSup, @p205, @n3n, @n3t, 800000);
    SET @ctN3a = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpN3, @lpSup, @p504, @n3n, @n3t, 800000);
    SET @ctN3b = SCOPE_IDENTITY();

    DECLARE @plN3a INT, @plN3b INT;
    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctN3a, @p205, @nvLeTan, @nvLeTan, DATEADD(MINUTE, 10, @n3n), DATEADD(MINUTE, 700, DATEADD(DAY, -5, @d0dt)), 800000, 1, N'Đã check-out', 0);
    SET @plN3a = SCOPE_IDENTITY();
    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctN3b, @p504, @nvLeTan, @nvLeTan, DATEADD(MINUTE, 20, @n3n), DATEADD(MINUTE, 705, DATEADD(DAY, -5, @d0dt)), 800000, 1, N'Đã check-out', 0);
    SET @plN3b = SCOPE_IDENTITY();

    INSERT INTO dbo.KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES
        (@plN3a, @khN3, 1),
        (@plN3b, @khN3, 0);

    DECLARE @hdN3 INT;
    INSERT INTO dbo.HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
    VALUES (@dpN3, @nvKeToan, NULL, DATEADD(MINUTE, 710, DATEADD(DAY, -5, @d0dt)), 3200000, 0, 0, 0, 3200000, N'Đã thanh toán');
    SET @hdN3 = SCOPE_IDENTITY();

    INSERT INTO dbo.HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES
        (@hdN3, @plN3a),
        (@hdN3, @plN3b);

    INSERT INTO dbo.THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan, MaGiaoDich) VALUES
        (@hdN3, N'Tiền mặt', 3200000, DATEADD(MINUTE, 712, DATEADD(DAY, -5, @d0dt)), NULL);

    -- -----------------------------------------------------------------
    -- 5. CẬP NHẬT TRẠNG THÁI PHÒNG CHO KHỚP THỰC TẾ
    -- -----------------------------------------------------------------
    UPDATE dbo.PHONG SET TrangThai = N'Đã đặt' WHERE MaPhong = @p504;
    UPDATE dbo.PHONG SET TrangThai = N'Đang ở' WHERE MaPhong = @p401;
    UPDATE dbo.PHONG SET TrangThai = N'Đang ở' WHERE MaPhong = @p502;

    COMMIT TRAN;

    PRINT N'Đã thêm dữ liệu demo nhiều phòng thành công.';
    PRINT N'  - Đơn N1 (Trịnh Gia Kiệt): Chờ xác nhận, phòng 504 -> test Thêm phòng vào đơn.';
    PRINT N'  - Đơn N2 (Đoàn Thị Hồng Nhung): Đã nhận phòng, 401 quá hạn + 502 đúng hạn -> test Thanh toán gộp (thu 3.840.000).';
    PRINT N'  - Đơn N3 (Mai Anh Tuấn): Hoàn thành, hóa đơn gộp 2 phiếu lưu trú (3.200.000).';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    PRINT N'LỖI: ' + ERROR_MESSAGE();
    THROW;
END CATCH
GO
