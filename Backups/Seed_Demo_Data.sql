-- =====================================================================
-- DỮ LIỆU MẪU BỔ SUNG CHO DEMO / BÁO CÁO
-- Chạy:
--   sqlcmd -E -C -S .\SQLEXPRESS -d QLKS_TN3 -f 65001 -b -i Seed_Demo_Data.sql
-- Đặc điểm:
--   * Chỉ INSERT/UPDATE dữ liệu demo, KHÔNG xóa dữ liệu đang có.
--   * Chạy lại sẽ bỏ qua nếu dữ liệu demo đã tồn tại.
--   * Mọi thao tác nằm trong một transaction: lỗi ở bất kỳ bước nào sẽ rollback.
-- =====================================================================

USE QLKS_TN3;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRAN;

    IF EXISTS (SELECT 1 FROM dbo.KHACHANG WHERE CCCD = '001203004567')
    BEGIN
        ROLLBACK TRAN;
        PRINT N'Dữ liệu demo đã tồn tại, không thêm lần nữa.';
        RETURN;
    END

    DECLARE @nvLeTan  INT = (SELECT MaNV FROM dbo.NHANVIEN WHERE TenDangNhap = 'letan');
    DECLARE @nvBuong  INT = (SELECT MaNV FROM dbo.NHANVIEN WHERE TenDangNhap = 'buongphong');
    DECLARE @nvKeToan INT = (SELECT MaNV FROM dbo.NHANVIEN WHERE TenDangNhap = 'ketoan');

    DECLARE @t1 INT = (SELECT MaTang FROM dbo.TANG WHERE TenTang = N'Tầng 1');
    DECLARE @t2 INT = (SELECT MaTang FROM dbo.TANG WHERE TenTang = N'Tầng 2');
    DECLARE @t3 INT = (SELECT MaTang FROM dbo.TANG WHERE TenTang = N'Tầng 3');
    DECLARE @t4 INT = (SELECT MaTang FROM dbo.TANG WHERE TenTang = N'Tầng 4');
    DECLARE @t5 INT = (SELECT MaTang FROM dbo.TANG WHERE TenTang = N'Tầng 5');

    DECLARE @lpStd INT = (SELECT MaLoaiPhong FROM dbo.LOAIPHONG WHERE TenLoaiPhong = N'Standard');
    DECLARE @lpSup INT = (SELECT MaLoaiPhong FROM dbo.LOAIPHONG WHERE TenLoaiPhong = N'Superior');
    DECLARE @lpDel INT = (SELECT MaLoaiPhong FROM dbo.LOAIPHONG WHERE TenLoaiPhong = N'Deluxe');
    DECLARE @lpSui INT = (SELECT MaLoaiPhong FROM dbo.LOAIPHONG WHERE TenLoaiPhong = N'Suite');

    -- -----------------------------------------------------------------
    -- 1. KHÁCH HÀNG (bổ sung 8, tổng 10)
    -- -----------------------------------------------------------------
    INSERT INTO dbo.KHACHANG (HoTen, GioiTinh, CCCD, SDT, Email, QuocTich) VALUES
        (N'Nguyễn Thu Hà',    N'Nữ',  '001203004567', '0912345673', 'thuha@demo.vn',    N'Việt Nam'),
        (N'Trần Quốc Bảo',    N'Nam', '079204005678', '0912345674', 'quocbao@demo.vn',  N'Việt Nam'),
        (N'Phạm Ngọc Anh',    N'Nữ',  '048205006789', '0912345675', 'ngocanh@demo.vn',  N'Việt Nam'),
        (N'Đỗ Minh Khang',    N'Nam', '031206007890', '0912345676', 'minhkhang@demo.vn',N'Việt Nam'),
        (N'Bùi Thanh Mai',    N'Nữ',  '022207008901', '0912345677', 'thanhmai@demo.vn', N'Việt Nam'),
        (N'Hoàng Văn Nam',    N'Nam', '033208009012', '0912345678', 'vannam@demo.vn',   N'Việt Nam'),
        (N'Võ Thị Hồng',      N'Nữ',  '089209010123', '0912345679', 'thihong@demo.vn',  N'Việt Nam'),
        (N'Ngô Đức Thịnh',    N'Nam', '001210011234', '0912345680', 'ducthinh@demo.vn', N'Việt Nam');

    DECLARE @kh2  INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '035268952412');
    DECLARE @kh3  INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '001203004567');
    DECLARE @kh4  INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '079204005678');
    DECLARE @kh5  INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '048205006789');
    DECLARE @kh6  INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '031206007890');
    DECLARE @kh7  INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '022207008901');
    DECLARE @kh8  INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '033208009012');
    DECLARE @kh9  INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '089209010123');
    DECLARE @kh10 INT = (SELECT MaKH FROM dbo.KHACHANG WHERE CCCD = '001210011234');

    -- -----------------------------------------------------------------
    -- 2. PHÒNG (bổ sung 6, tổng 14 – đủ 5 tầng)
    -- -----------------------------------------------------------------
    INSERT INTO dbo.PHONG (SoPhong, MaTang, MaLoaiPhong, TrangThai) VALUES
        ('104', @t1, @lpStd, N'Trống'),
        ('203', @t2, @lpSup, N'Trống'),
        ('401', @t4, @lpDel, N'Trống'),
        ('402', @t4, @lpSui, N'Trống'),
        ('501', @t5, @lpStd, N'Trống'),
        ('502', @t5, @lpSup, N'Trống');

    DECLARE @p101 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '101');
    DECLARE @p102 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '102');
    DECLARE @p103 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '103');
    DECLARE @p104 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '104');
    DECLARE @p201 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '201');
    DECLARE @p202 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '202');
    DECLARE @p203 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '203');
    DECLARE @p301 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '301');
    DECLARE @p302 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '302');
    DECLARE @p303 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '303');
    DECLARE @p401 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '401');
    DECLARE @p402 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '402');
    DECLARE @p501 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '501');
    DECLARE @p502 INT = (SELECT MaPhong FROM dbo.PHONG WHERE SoPhong = '502');

    -- -----------------------------------------------------------------
    -- 3. ĐẶT PHÒNG + CHI TIẾT ĐẶT PHÒNG
    -- -----------------------------------------------------------------
    DECLARE @dpB2 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh3, @nvLeTan, '2026-10-15T09:20:00', 300000, N'Đã xác nhận', N'Khách đến 14:00, ưu tiên tầng thấp');
    SET @dpB2 = SCOPE_IDENTITY();
    DECLARE @ctB2 INT;
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB2, @lpStd, @p102, '2026-10-17T14:00:00', '2026-10-19T12:00:00', 500000);
    SET @ctB2 = SCOPE_IDENTITY();

    DECLARE @dpB3 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh4, @nvLeTan, '2026-10-16T10:05:00', 800000, N'Đã xác nhận', N'Đoàn 2 phòng, nhận cùng ngày');
    SET @dpB3 = SCOPE_IDENTITY();
    DECLARE @ctB3a INT, @ctB3b INT;
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB3, @lpStd, @p104, '2026-10-20T14:00:00', '2026-10-22T12:00:00', 500000);
    SET @ctB3a = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB3, @lpSup, @p203, '2026-10-20T14:00:00', '2026-10-22T12:00:00', 800000);
    SET @ctB3b = SCOPE_IDENTITY();

    DECLARE @dpB4 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh5, @nvLeTan, '2026-10-17T08:30:00', 0, N'Chờ xác nhận', N'Khách gọi điện giữ phòng cuối ngày');
    SET @dpB4 = SCOPE_IDENTITY();
    DECLARE @ctB4 INT;
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB4, @lpDel, @p401, '2026-10-17T16:00:00', '2026-10-19T12:00:00', 1200000);
    SET @ctB4 = SCOPE_IDENTITY();

    DECLARE @dpB5 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh6, @nvLeTan, '2026-10-17T15:05:00', 400000, N'Đã nhận phòng', N'Walk-in nhận phòng trực tiếp');
    SET @dpB5 = SCOPE_IDENTITY();
    DECLARE @ctB5 INT;
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB5, @lpDel, @p202, '2026-10-17T15:00:00', '2026-10-18T12:00:00', 1200000);
    SET @ctB5 = SCOPE_IDENTITY();

    DECLARE @dpB6 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh5, @nvLeTan, '2026-10-10T11:00:00', 0, N'Đã hủy', N'Khách hủy do thay đổi lịch trình');
    SET @dpB6 = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB6, @lpSui, @p402, '2026-10-15T14:00:00', '2026-10-16T12:00:00', 2000000);

    DECLARE @dpB7 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh7, @nvLeTan, '2026-10-09T16:40:00', 0, N'No-show', N'Khách không đến nhận phòng');
    SET @dpB7 = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB7, @lpSup, @p203, '2026-10-12T14:00:00', '2026-10-13T12:00:00', 800000);

    DECLARE @dpB8 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh2, @nvLeTan, '2026-10-16T14:00:00', 0, N'Đã nhận phòng', N'Khách lưu trú 1 đêm');
    SET @dpB8 = SCOPE_IDENTITY();
    DECLARE @ctB8 INT;
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB8, @lpStd, @p101, '2026-10-16T14:00:00', '2026-10-17T12:00:00', 500000);
    SET @ctB8 = SCOPE_IDENTITY();

    DECLARE @dpB9 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh4, @nvLeTan, '2026-10-15T09:15:00', 300000, N'Đã nhận phòng', N'Khách ở 3 đêm, có người đi cùng');
    SET @dpB9 = SCOPE_IDENTITY();
    DECLARE @ctB9 INT;
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB9, @lpSup, @p103, '2026-10-15T14:00:00', '2026-10-18T12:00:00', 800000);
    SET @ctB9 = SCOPE_IDENTITY();

    DECLARE @dpB10 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh8, @nvLeTan, '2026-10-16T10:30:00', 300000, N'Đã nhận phòng', N'Khách công tác');
    SET @dpB10 = SCOPE_IDENTITY();
    DECLARE @ctB10 INT;
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB10, @lpSup, @p201, '2026-10-16T15:00:00', '2026-10-19T12:00:00', 800000);
    SET @ctB10 = SCOPE_IDENTITY();

    -- Cụm đã trả phòng 01–03/10 (3 phòng)
    DECLARE @dpB11 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh7, @nvLeTan, '2026-09-28T08:45:00', 0, N'Hoàn thành', N'Đoàn 3 phòng, đã trả phòng');
    SET @dpB11 = SCOPE_IDENTITY();
    DECLARE @ctB11a INT, @ctB11b INT, @ctB11c INT;
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB11, @lpDel, @p301, '2026-10-01T14:00:00', '2026-10-03T12:00:00', 1200000);
    SET @ctB11a = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB11, @lpSui, @p302, '2026-10-01T14:00:00', '2026-10-03T12:00:00', 2000000);
    SET @ctB11b = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB11, @lpDel, @p401, '2026-10-01T14:00:00', '2026-10-03T12:00:00', 1200000);
    SET @ctB11c = SCOPE_IDENTITY();

    -- Cụm trả phòng hôm nay 17/10 (3 phòng)
    DECLARE @dpB12 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh8, @nvLeTan, '2026-10-10T09:00:00', 0, N'Hoàn thành', N'Đoàn 3 phòng, trả phòng buổi trưa');
    SET @dpB12 = SCOPE_IDENTITY();
    DECLARE @ctB12a INT, @ctB12b INT, @ctB12c INT;
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB12, @lpSui, @p402, '2026-10-14T14:00:00', '2026-10-17T12:00:00', 2000000);
    SET @ctB12a = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB12, @lpStd, @p501, '2026-10-14T14:00:00', '2026-10-17T12:00:00', 500000);
    SET @ctB12b = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB12, @lpSup, @p502, '2026-10-14T14:00:00', '2026-10-17T12:00:00', 800000);
    SET @ctB12c = SCOPE_IDENTITY();

    -- Cụm tháng 9 (3 phòng)
    DECLARE @dpB13 INT;
    INSERT INTO dbo.DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
    VALUES (@kh9, @nvLeTan, '2026-09-15T15:20:00', 0, N'Hoàn thành', N'Đoàn khách du lịch');
    SET @dpB13 = SCOPE_IDENTITY();
    DECLARE @ctB13a INT, @ctB13b INT, @ctB13c INT;
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB13, @lpStd, @p104, '2026-09-20T14:00:00', '2026-09-22T12:00:00', 500000);
    SET @ctB13a = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB13, @lpSup, @p203, '2026-09-20T14:00:00', '2026-09-22T12:00:00', 800000);
    SET @ctB13b = SCOPE_IDENTITY();
    INSERT INTO dbo.CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
    VALUES (@dpB13, @lpDel, @p303, '2026-09-20T14:00:00', '2026-09-22T12:00:00', 1200000);
    SET @ctB13c = SCOPE_IDENTITY();

    -- -----------------------------------------------------------------
    -- 4. PHIẾU LƯU TRÚ (4 đang ở + 9 đã trả phòng)
    -- -----------------------------------------------------------------
    DECLARE @plA1 INT, @plA2 INT, @plA3 INT, @plA4 INT;
    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctB8, @p101, @nvLeTan, NULL, '2026-10-16T14:05:00', NULL, 500000, 2, N'Đang lưu trú', 0);
    SET @plA1 = SCOPE_IDENTITY();

    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctB9, @p103, @nvLeTan, NULL, '2026-10-15T14:20:00', NULL, 800000, 2, N'Đang lưu trú', 0);
    SET @plA2 = SCOPE_IDENTITY();

    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctB10, @p201, @nvLeTan, NULL, '2026-10-16T15:10:00', NULL, 800000, 1, N'Đang lưu trú', 0);
    SET @plA3 = SCOPE_IDENTITY();

    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctB5, @p202, @nvLeTan, NULL, '2026-10-17T15:20:00', NULL, 1200000, 2, N'Đang lưu trú', 0);
    SET @plA4 = SCOPE_IDENTITY();

    DECLARE @plA5 INT, @plA6 INT, @plA7 INT, @plA8 INT, @plA9 INT;
    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctB11a, @p301, @nvLeTan, @nvLeTan, '2026-10-01T14:10:00', '2026-10-03T11:40:00', 1200000, 1, N'Đã check-out', 0);
    SET @plA5 = SCOPE_IDENTITY();

    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctB11b, @p302, @nvLeTan, @nvLeTan, '2026-10-01T14:15:00', '2026-10-03T11:45:00', 2000000, 1, N'Đã check-out', 0);
    SET @plA6 = SCOPE_IDENTITY();

    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctB11c, @p401, @nvLeTan, @nvLeTan, '2026-10-01T14:18:00', '2026-10-03T11:50:00', 1200000, 1, N'Đã check-out', 0);
    SET @plA7 = SCOPE_IDENTITY();

    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctB12a, @p402, @nvLeTan, @nvLeTan, '2026-10-14T14:10:00', '2026-10-17T11:30:00', 2000000, 1, N'Đã check-out', 0);
    SET @plA8 = SCOPE_IDENTITY();

    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctB12b, @p501, @nvLeTan, @nvLeTan, '2026-10-14T14:20:00', '2026-10-17T11:35:00', 500000, 1, N'Đã check-out', 0);
    SET @plA9 = SCOPE_IDENTITY();

    DECLARE @plA10 INT, @plA11 INT, @plA12 INT, @plA13 INT;
    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctB12c, @p502, @nvLeTan, @nvLeTan, '2026-10-14T14:25:00', '2026-10-17T11:40:00', 800000, 1, N'Đã check-out', 0);
    SET @plA10 = SCOPE_IDENTITY();

    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctB13a, @p104, @nvLeTan, @nvLeTan, '2026-09-20T14:10:00', '2026-09-22T11:30:00', 500000, 1, N'Đã check-out', 0);
    SET @plA11 = SCOPE_IDENTITY();

    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctB13b, @p203, @nvLeTan, @nvLeTan, '2026-09-20T14:15:00', '2026-09-22T11:35:00', 800000, 1, N'Đã check-out', 0);
    SET @plA12 = SCOPE_IDENTITY();

    INSERT INTO dbo.PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut,
                                 DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
    VALUES (@ctB13c, @p303, @nvLeTan, @nvLeTan, '2026-09-20T14:20:00', '2026-09-22T11:40:00', 1200000, 1, N'Đã check-out', 0);
    SET @plA13 = SCOPE_IDENTITY();

    -- -----------------------------------------------------------------
    -- 5. KHÁCH LƯU TRÚ THEO PHIẾU
    -- -----------------------------------------------------------------
    INSERT INTO dbo.KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES
        (@plA1, @kh2, 1), (@plA1, @kh9, 0),
        (@plA2, @kh4, 1), (@plA2, @kh3, 0),
        (@plA3, @kh8, 1),
        (@plA4, @kh6, 1), (@plA4, @kh7, 0),
        (@plA5, @kh7, 1), (@plA6, @kh8, 1), (@plA7, @kh9, 1),
        (@plA8, @kh8, 1), (@plA9, @kh10, 1), (@plA10, @kh3, 1),
        (@plA11, @kh9, 1), (@plA12, @kh4, 1), (@plA13, @kh10, 1);

    -- -----------------------------------------------------------------
    -- 6. DỊCH VỤ (bổ sung 5, tổng 10)
    -- -----------------------------------------------------------------
    INSERT INTO dbo.DICHVU (TenDV, DonViTinh, DonGia, TrangThai) VALUES
        (N'Spa thư giãn',       N'lần',   400000, N'Hoạt động'),
        (N'Thuê xe máy',        N'ngày',  150000, N'Hoạt động'),
        (N'Nước suối',          N'chai',   20000, N'Hoạt động'),
        (N'Giặt hấp',           N'bộ',     70000, N'Hoạt động'),
        (N'Trang trí phòng',    N'lần',   300000, N'Ngưng cung cấp');

    DECLARE @dvGiat   INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Giặt ủi');
    DECLARE @dvAnSang INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Ăn sáng');
    DECLARE @dvAirport INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Đưa đón sân bay');
    DECLARE @dvMinibar INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Minibar');
    DECLARE @dvDonPhong INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Dọn phòng');
    DECLARE @dvSpa      INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Spa thư giãn');
    DECLARE @dvNuoc     INT = (SELECT MaDV FROM dbo.DICHVU WHERE TenDV = N'Nước suối');

    -- -----------------------------------------------------------------
    -- 7. SỬ DỤNG DỊCH VỤ (12 dòng mới)
    -- -----------------------------------------------------------------
    INSERT INTO dbo.SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV) VALUES
        (@plA5,  @dvAnSang,  2, 120000, '2026-10-02T07:30:00', @nvBuong),
        (@plA6,  @dvAirport, 1, 350000, '2026-10-02T09:00:00', @nvLeTan),
        (@plA7,  @dvMinibar, 2,  80000, '2026-10-02T20:15:00', @nvLeTan),
        (@plA8,  @dvGiat,    3,  50000, '2026-10-15T10:00:00', @nvBuong),
        (@plA9,  @dvAnSang,  2, 120000, '2026-10-16T07:20:00', @nvBuong),
        (@plA10, @dvMinibar, 1,  80000, '2026-10-16T21:10:00', @nvLeTan),
        (@plA11, @dvAnSang,  1, 120000, '2026-09-21T07:40:00', @nvBuong),
        (@plA12, @dvMinibar, 1,  80000, '2026-09-21T20:30:00', @nvLeTan),
        (@plA13, @dvDonPhong,1,      0, '2026-09-21T10:00:00', @nvBuong),
        (@plA2,  @dvDonPhong,1,      0, '2026-10-15T16:00:00', @nvBuong),
        (@plA3,  @dvSpa,     1, 400000, '2026-10-16T18:00:00', @nvLeTan),
        (@plA4,  @dvNuoc,    2,  20000, '2026-10-17T16:00:00', @nvLeTan);

    -- -----------------------------------------------------------------
    -- 8. HÓA ĐƠN (9 mới + 1 cũ = 10)
    -- -----------------------------------------------------------------
    DECLARE @hdH2 INT, @hdH3 INT, @hdH4 INT, @hdH5 INT, @hdH6 INT, @hdH7 INT, @hdH8 INT, @hdH9 INT, @hdH10 INT;

    INSERT INTO dbo.HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
    VALUES (@dpB11, @nvKeToan, NULL, '2026-10-03T11:55:00', 2400000, 240000, 0, 0, 2640000, N'Đã thanh toán');
    SET @hdH2 = SCOPE_IDENTITY();

    INSERT INTO dbo.HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
    VALUES (@dpB11, @nvKeToan, NULL, '2026-10-03T11:56:00', 4000000, 350000, 0, 0, 4350000, N'Thanh toán một phần');
    SET @hdH3 = SCOPE_IDENTITY();

    INSERT INTO dbo.HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
    VALUES (@dpB11, @nvKeToan, NULL, '2026-10-03T11:57:00', 2400000, 160000, 0, 0, 2560000, N'Đã thanh toán');
    SET @hdH4 = SCOPE_IDENTITY();

    INSERT INTO dbo.HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
    VALUES (@dpB12, @nvKeToan, NULL, '2026-10-17T11:45:00', 6000000, 150000, 0, 0, 6150000, N'Chưa thanh toán');
    SET @hdH5 = SCOPE_IDENTITY();

    INSERT INTO dbo.HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
    VALUES (@dpB12, @nvKeToan, NULL, '2026-10-17T11:46:00', 1500000, 240000, 0, 0, 1740000, N'Đã thanh toán');
    SET @hdH6 = SCOPE_IDENTITY();

    INSERT INTO dbo.HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
    VALUES (@dpB12, @nvKeToan, NULL, '2026-10-17T11:47:00', 2400000, 80000, 0, 0, 2480000, N'Thanh toán một phần');
    SET @hdH7 = SCOPE_IDENTITY();

    INSERT INTO dbo.HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
    VALUES (@dpB13, @nvKeToan, NULL, '2026-09-22T11:45:00', 1000000, 120000, 0, 0, 1120000, N'Đã thanh toán');
    SET @hdH8 = SCOPE_IDENTITY();

    INSERT INTO dbo.HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
    VALUES (@dpB13, @nvKeToan, NULL, '2026-09-22T11:46:00', 1600000, 80000, 0, 0, 1680000, N'Đã thanh toán');
    SET @hdH9 = SCOPE_IDENTITY();

    INSERT INTO dbo.HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
    VALUES (@dpB13, @nvKeToan, NULL, '2026-09-22T11:47:00', 2400000, 0, 0, 0, 2400000, N'Đã thanh toán');
    SET @hdH10 = SCOPE_IDENTITY();

    INSERT INTO dbo.HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES
        (@hdH2, @plA5), (@hdH3, @plA6), (@hdH4, @plA7),
        (@hdH5, @plA8), (@hdH6, @plA9), (@hdH7, @plA10),
        (@hdH8, @plA11), (@hdH9, @plA12), (@hdH10, @plA13);

    -- -----------------------------------------------------------------
    -- 9. THANH TOÁN (8 mới; H5 chưa thu)
    -- -----------------------------------------------------------------
    INSERT INTO dbo.THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan, MaGiaoDich) VALUES
        (@hdH2,  N'Chuyển khoản',  2640000, '2026-10-03T11:58:00', 'FT261003001'),
        (@hdH3,  N'Tiền mặt',      2000000, '2026-10-03T11:59:00', NULL),
        (@hdH4,  N'Thẻ tín dụng',  2560000, '2026-10-03T12:00:00', 'POS-1003-01'),
        (@hdH6,  N'Chuyển khoản',  1740000, '2026-10-17T11:48:00', 'FT261017001'),
        (@hdH7,  N'Tiền mặt',      1500000, '2026-10-17T11:49:00', NULL),
        (@hdH8,  N'Tiền mặt',      1120000, '2026-09-22T11:48:00', NULL),
        (@hdH9,  N'Ví điện tử',    1680000, '2026-09-22T11:49:00', 'MOMO-2209'),
        (@hdH10, N'Chuyển khoản',  2400000, '2026-09-22T11:50:00', 'FT260922001');

    -- -----------------------------------------------------------------
    -- 10. KHUYẾN MÃI (bổ sung 9, tổng 10)
    -- -----------------------------------------------------------------
    INSERT INTO dbo.KHUYENMAI (TenKM, PhanTramGiam, NgayBatDau, NgayKetThuc, TrangThai) VALUES
        (N'Ưu đãi mùa thu 8%',            8,  '2026-09-01T00:00:00', '2026-09-30T23:59:59', N'Ngừng áp dụng'),
        (N'Cuối tuần vàng 15%',           15, '2026-10-15T00:00:00', '2026-11-15T23:59:59', N'Hoạt động'),
        (N'Đặt sớm 30 ngày 20%',          20, '2026-09-01T00:00:00', '2026-12-31T23:59:59', N'Hoạt động'),
        (N'Khách hàng thân thiết 12%',    12, '2026-01-01T00:00:00', '2026-12-31T23:59:59', N'Hoạt động'),
        (N'Black Friday 30%',             30, '2026-11-20T00:00:00', '2026-11-30T23:59:59', N'Hoạt động'),
        (N'Combo nghỉ dưỡng 10%',         10, '2026-10-01T00:00:00', '2026-12-31T23:59:59', N'Hoạt động'),
        (N'Ưu đãi doanh nghiệp 18%',      18, '2026-10-01T00:00:00', '2026-12-31T23:59:59', N'Hoạt động'),
        (N'Sinh nhật khách hàng 15%',     15, '2026-01-01T00:00:00', '2026-12-31T23:59:59', N'Hoạt động'),
        (N'Lễ Quốc khánh 25%',            25, '2026-08-20T00:00:00', '2026-09-05T23:59:59', N'Ngừng áp dụng');

    -- -----------------------------------------------------------------
    -- 11. CẬP NHẬT TRẠNG THÁI PHÒNG CHO KHỚP THỰC TẾ
    -- -----------------------------------------------------------------
    UPDATE dbo.PHONG
    SET TrangThai = CASE SoPhong
        WHEN '101' THEN N'Đang ở'
        WHEN '102' THEN N'Đã đặt'
        WHEN '103' THEN N'Đang ở'
        WHEN '104' THEN N'Đã đặt'
        WHEN '201' THEN N'Đang ở'
        WHEN '202' THEN N'Đang ở'
        WHEN '203' THEN N'Đã đặt'
        WHEN '301' THEN N'Trống'
        WHEN '302' THEN N'Trống'
        WHEN '303' THEN N'Bảo trì'
        WHEN '401' THEN N'Trống'
        WHEN '402' THEN N'Đang dọn'
        WHEN '501' THEN N'Đang dọn'
        WHEN '502' THEN N'Đang dọn'
        ELSE TrangThai
    END
    WHERE SoPhong IN ('101','102','103','104','201','202','203','301','302','303','401','402','501','502');

    COMMIT TRAN;

    PRINT N'Đã thêm dữ liệu demo thành công.';
    SELECT N'KHACHANG' AS Bang, COUNT(*) AS SoDong FROM dbo.KHACHANG
    UNION ALL SELECT N'PHONG', COUNT(*) FROM dbo.PHONG
    UNION ALL SELECT N'DATPHONG', COUNT(*) FROM dbo.DATPHONG
    UNION ALL SELECT N'CHITIETDATPHONG', COUNT(*) FROM dbo.CHITIETDATPHONG
    UNION ALL SELECT N'PHIEULUUTRU', COUNT(*) FROM dbo.PHIEULUUTRU
    UNION ALL SELECT N'KHACHLUUTRU', COUNT(*) FROM dbo.KHACHLUUTRU
    UNION ALL SELECT N'DICHVU', COUNT(*) FROM dbo.DICHVU
    UNION ALL SELECT N'SUDUNGDICHVU', COUNT(*) FROM dbo.SUDUNGDICHVU
    UNION ALL SELECT N'HOADON', COUNT(*) FROM dbo.HOADON
    UNION ALL SELECT N'HOADON_CHITIET', COUNT(*) FROM dbo.HOADON_CHITIET
    UNION ALL SELECT N'THANHTOAN', COUNT(*) FROM dbo.THANHTOAN
    UNION ALL SELECT N'KHUYENMAI', COUNT(*) FROM dbo.KHUYENMAI;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    PRINT N'LỖI: ' + ERROR_MESSAGE();
    THROW;
END CATCH
GO
