-- =====================================================================
-- XÓA DỮ LIỆU DEMO NHIỀU PHÒNG (để chạy lại kịch bản từ đầu)
-- Chạy:
--   sqlcmd -E -C -S .\SQLEXPRESS -d QLKS_TN3 -f 65001 -b -i Reset_Demo_Data_MultiRoom.sql
-- Sau đó chạy lại Seed_Demo_Data_MultiRoom.sql để tạo lại kịch bản mới (neo GETDATE).
-- CHỈ xóa dữ liệu của 3 khách marker (Trịnh Gia Kiệt, Đoàn Thị Hồng Nhung, Mai Anh Tuấn)
-- và các hóa đơn/phiếu/phòng liên quan — không đụng dữ liệu khác.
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

    DECLARE @khs TABLE (MaKH INT PRIMARY KEY);
    INSERT INTO @khs (MaKH)
    SELECT MaKH FROM dbo.KHACHANG WHERE CCCD IN ('079214001122', '052215008765', '048302011223');

    IF NOT EXISTS (SELECT 1 FROM @khs)
    BEGIN
        ROLLBACK TRAN;
        PRINT N'Không tìm thấy dữ liệu demo nhiều phòng, không có gì để xóa.';
        RETURN;
    END

    -- Hóa đơn + thanh toán của các đơn demo
    DELETE T
    FROM dbo.THANHTOAN T
    JOIN dbo.HOADON H ON H.MaHoaDon = T.MaHoaDon
    WHERE H.MaDatPhong IN (SELECT DP.MaDatPhong FROM dbo.DATPHONG DP WHERE DP.MaKH IN (SELECT MaKH FROM @khs));

    DELETE HC
    FROM dbo.HOADON_CHITIET HC
    JOIN dbo.HOADON H ON H.MaHoaDon = HC.MaHoaDon
    WHERE H.MaDatPhong IN (SELECT DP.MaDatPhong FROM dbo.DATPHONG DP WHERE DP.MaKH IN (SELECT MaKH FROM @khs));

    DELETE H
    FROM dbo.HOADON H
    WHERE H.MaDatPhong IN (SELECT DP.MaDatPhong FROM dbo.DATPHONG DP WHERE DP.MaKH IN (SELECT MaKH FROM @khs));

    -- Dịch vụ + khách lưu trú của các phiếu demo
    DELETE SD
    FROM dbo.SUDUNGDICHVU SD
    JOIN dbo.PHIEULUUTRU P ON P.MaPhieuLuuTru = SD.MaPhieuLuuTru
    WHERE P.MaCTDP IN (SELECT CT.MaCTDP FROM dbo.CHITIETDATPHONG CT
                       JOIN dbo.DATPHONG DP ON DP.MaDatPhong = CT.MaDatPhong
                       WHERE DP.MaKH IN (SELECT MaKH FROM @khs));

    DELETE KL
    FROM dbo.KHACHLUUTRU KL
    JOIN dbo.PHIEULUUTRU P ON P.MaPhieuLuuTru = KL.MaPhieuLuuTru
    WHERE P.MaCTDP IN (SELECT CT.MaCTDP FROM dbo.CHITIETDATPHONG CT
                       JOIN dbo.DATPHONG DP ON DP.MaDatPhong = CT.MaDatPhong
                       WHERE DP.MaKH IN (SELECT MaKH FROM @khs));

    DELETE P
    FROM dbo.PHIEULUUTRU P
    WHERE P.MaCTDP IN (SELECT CT.MaCTDP FROM dbo.CHITIETDATPHONG CT
                       JOIN dbo.DATPHONG DP ON DP.MaDatPhong = CT.MaDatPhong
                       WHERE DP.MaKH IN (SELECT MaKH FROM @khs));

    -- Chi tiết đặt phòng + đơn + khách demo
    DELETE CT
    FROM dbo.CHITIETDATPHONG CT
    WHERE CT.MaDatPhong IN (SELECT DP.MaDatPhong FROM dbo.DATPHONG DP WHERE DP.MaKH IN (SELECT MaKH FROM @khs));

    DELETE DP
    FROM dbo.DATPHONG DP
    WHERE DP.MaKH IN (SELECT MaKH FROM @khs);

    DELETE KH
    FROM dbo.KHACHANG KH
    WHERE KH.MaKH IN (SELECT MaKH FROM @khs);

    -- Trả phòng 205/401/502/504 về 'Trống' (chỉ khi không còn khách lưu trú thật)
    UPDATE dbo.PHONG
    SET TrangThai = N'Trống'
    WHERE SoPhong IN ('205', '401', '502', '504')
      AND TrangThai IN (N'Đã đặt', N'Đang ở', N'Đang dọn')
      AND NOT EXISTS (SELECT 1 FROM dbo.PHIEULUUTRU P2
                      WHERE P2.MaPhong = PHONG.MaPhong AND P2.TrangThai = N'Đang lưu trú');

    COMMIT TRAN;

    PRINT N'Đã xóa dữ liệu demo nhiều phòng. Chạy lại Seed_Demo_Data_MultiRoom.sql để tạo kịch bản mới.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    PRINT N'LỖI: ' + ERROR_MESSAGE();
    THROW;
END CATCH
GO
