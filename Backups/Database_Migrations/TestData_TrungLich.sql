/* =====================================================================
   DỮ LIỆU TEST: CẢNH BÁO TRÙNG LỊCH PHÒNG (form Đặt phòng)
   ---------------------------------------------------------------------
   Tạo 1 đơn "Đã xác nhận" cho phòng 306 (loại Single, 300.000 đ/đêm):
       Ngày nhận = NGÀY MAI 14:00
       Ngày trả  = 2 NGÀY SAU 12:00  (2 đêm, cọc 30% = 180.000 đ)
   Các phòng 307 / 308 cùng loại đang trống để chọn thay thế.

   CÁCH THỬ (đăng nhập letan / 123456 hoặc tài khoản bạn đang dùng):
   1. Đặt phòng mới -> Loại phòng: Single -> chọn phòng 306
      (khoảng ngày mặc định hôm nay -> 306 vẫn hiện bình thường).
   2. Đổi Ngày nhận = NGÀY MAI 15:00, Ngày trả = 2 NGÀY SAU 12:00
      -> 306 biến mất khỏi danh sách, nhãn ô phòng chuyển đỏ
         "⚠ Phòng 306 trùng lịch — chọn phòng khác:", viền ô đỏ.
   3. Bấm Lưu khi còn cảnh báo -> bị chặn với hộp thoại đỏ "Trùng lịch phòng".
   4. Chọn phòng 307 (hoặc 308) -> cảnh báo tắt, lưu được.
   5. Đổi ngày ra ngoài khoảng đã đặt (vd. nhận 15/… ) -> 306 xuất hiện lại.

   Chạy lại file nhiều lần được: đầu file tự dọn đơn test cũ.
   ĐỪNG nhận phòng / lập hóa đơn cho đơn test này trước khi xóa,
   vì hóa đơn sẽ tham chiếu tới nó.

   MUỐN XÓA DỮ LIỆU TEST: chạy khối "DỌN DỮ LIỆU TEST" ở cuối file
   (bỏ dấu comment) hoặc nhờ chạy lại script này rồi bảo tôi dọn.
   ===================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRAN;

/* 1. Dọn đơn test cũ (nếu chạy lại) */
DELETE CT
FROM CHITIETDATPHONG CT
JOIN DATPHONG DP ON DP.MaDatPhong = CT.MaDatPhong
WHERE DP.GhiChu LIKE N'\[TEST TRÙNG LỊCH\]%' ESCAPE '\';

DELETE FROM DATPHONG WHERE GhiChu LIKE N'\[TEST TRÙNG LỊCH\]%' ESCAPE '\';

/* 2. Tạo đơn test cho phòng 306 (MaPhong = 45, loại Single = 5) */
DECLARE @nhan datetime2 = DATEADD(HOUR, 14, CAST(CAST(DATEADD(DAY, 1, GETDATE()) AS date) AS datetime2));
DECLARE @tra  datetime2 = DATEADD(HOUR, 12, CAST(CAST(DATEADD(DAY, 3, GETDATE()) AS date) AS datetime2));

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (4, 2, GETDATE(), 180000, N'Đã xác nhận',
        N'[TEST TRÙNG LỊCH] Đơn mẫu phòng 306 để thử cảnh báo trùng lịch — an toàn để xóa.');

DECLARE @maDP int = SCOPE_IDENTITY();

INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@maDP, 5, 45, @nhan, @tra, 300000);

UPDATE PHONG SET TrangThai = N'Đã đặt' WHERE MaPhong = 45 AND TrangThai = N'Trống';

COMMIT;
GO

/* 3. Kiểm tra: đơn test + đếm trùng theo đúng công thức app dùng */
DECLARE @maDP int = (SELECT MAX(MaDatPhong) FROM DATPHONG WHERE GhiChu LIKE N'\[TEST TRÙNG LỊCH\]%' ESCAPE '\');
DECLARE @nhan datetime2, @tra datetime2, @phong int;
SELECT @phong = MaPhong, @nhan = NgayNhanDuKien, @tra = NgayTraDuKien
FROM CHITIETDATPHONG WHERE MaDatPhong = @maDP;

SELECT DP.MaDatPhong, P.SoPhong, DP.TrangThai, FORMAT(DP.TienCoc, 'N0') AS TienCoc,
       CONVERT(varchar(16), @nhan, 103) + ' ' + CONVERT(varchar(5), @nhan, 108) AS NhanDuKien,
       CONVERT(varchar(16), @tra, 103) + ' ' + CONVERT(varchar(5), @tra, 108) AS TraDuKien
FROM DATPHONG DP
JOIN CHITIETDATPHONG C ON C.MaDatPhong = DP.MaDatPhong
JOIN PHONG P ON P.MaPhong = C.MaPhong
WHERE DP.MaDatPhong = @maDP;

DECLARE @sql nvarchar(max) = N'
SELECT COUNT(*) FROM (
    SELECT CT.MaCTDP FROM CHITIETDATPHONG CT
    JOIN DATPHONG DP ON DP.MaDatPhong = CT.MaDatPhong
    WHERE CT.MaPhong = @MaPhong
      AND DP.TrangThai IN (N''Chờ xác nhận'', N''Đã xác nhận'')
      AND CT.NgayNhanDuKien < @DenNgay AND CT.NgayTraDuKien > @TuNgay
    UNION ALL
    SELECT PLT.MaCTDP FROM PHIEULUUTRU PLT
    WHERE PLT.MaPhong = @MaPhong AND PLT.TrangThai = N''Đang lưu trú''
      AND PLT.NgayCheckIn < @DenNgay
      AND ISNULL((SELECT CT2.NgayTraDuKien FROM CHITIETDATPHONG CT2 WHERE CT2.MaCTDP = PLT.MaCTDP), DATEADD(DAY, 1, PLT.NgayCheckIn)) > @TuNgay
) AS T';

DECLARE @den datetime2 = DATEADD(HOUR, -1, @tra);
EXEC sp_executesql @sql, N'@MaPhong int, @TuNgay datetime2, @DenNgay datetime2',
     @MaPhong = 45, @TuNgay = @nhan, @DenNgay = @den;
SELECT 'A: khoang nam trong don test -> mong doi 1 (se bao do)' AS TruongHop;

DECLARE @tu2 datetime2 = DATEADD(HOUR, 1, @tra);
DECLARE @den2 datetime2 = DATEADD(DAY, 1, @tra);
EXEC sp_executesql @sql, N'@MaPhong int, @TuNgay datetime2, @DenNgay datetime2',
     @MaPhong = 45, @TuNgay = @tu2, @DenNgay = @den2;
SELECT 'B: khoang sau khi tra phong -> mong doi 0 (khong bao)' AS TruongHop;
GO

/* =====================================================================
   DỌN DỮ LIỆU TEST — bỏ comment khối dưới rồi chạy khi không cần nữa
   ---------------------------------------------------------------------
BEGIN TRAN;
DELETE CT
FROM CHITIETDATPHONG CT
JOIN DATPHONG DP ON DP.MaDatPhong = CT.MaDatPhong
WHERE DP.GhiChu LIKE N'\[TEST TRÙNG LỊCH\]%' ESCAPE '\';
DELETE FROM DATPHONG WHERE GhiChu LIKE N'\[TEST TRÙNG LỊCH\]%' ESCAPE '\';
UPDATE PHONG SET TrangThai = N'Trống'
WHERE MaPhong = 45 AND TrangThai = N'Đã đặt'
  AND NOT EXISTS (SELECT 1 FROM CHITIETDATPHONG C
                  JOIN DATPHONG D ON D.MaDatPhong = C.MaDatPhong
                  WHERE C.MaPhong = 45 AND D.TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận'));
COMMIT;
   ===================================================================== */
