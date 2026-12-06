-- =====================================================================
-- UPDATE 3 - LUẬT ĐÁNH SỐ PHÒNG THEO TẦNG
-- (chỉ tạo trigger + bảng hỏi kiểm tra, KHÔNG sửa dữ liệu đang có)
--
-- Quy tắc nghiệp vụ:  SoPhong = số tầng * 100 + thứ tự phòng trong tầng (01..20)
--   * Tầng 1 nhận 101 -> 120
--   * Tầng 2 nhận 201 -> 220
--   * nhập 105 khi đang chọn Tầng 2 -> sai tầng
--   * nhập 221                     -> vượt giới hạn 20 phòng mỗi tầng
--   * nhập 200, 20, 0101           -> thiếu thứ tự / trùng dạng số 0 đầu
-- Số tầng lấy từ chữ số trong TANG.TenTang ("Tầng 3" -> 3), không cần thêm cột mới.
--
-- Cách chạy:
--   sqlcmd -E -C -S .\SQLEXPRESS -d QLKS_TN3 -f 65001 -i Update3_Phong_DanhSoTheoTang.sql
--   hoặc mở trong SSMS, kiểm tra ô chọn database ở thanh công cụ là CSDL khách sạn rồi Execute.
--
-- Script cố ý KHÔNG có lệnh USE: chạy nhằm database khác sẽ bị chặn ngay ở bước kiểm tra
-- đầu file (NOEXEC bỏ qua các lệnh sau, tránh tạo trigger nhầm chỗ). Chạy nhiều lần được
-- vì dùng CREATE OR ALTER.
-- =====================================================================

-- Chặn chạy nhầm database: phải có đủ bảng PHONG và TANG của mô hình khách sạn
IF OBJECT_ID(N'dbo.PHONG', N'U') IS NULL OR OBJECT_ID(N'dbo.TANG', N'U') IS NULL
BEGIN
    DECLARE @db NVARCHAR(128) = DB_NAME();
    RAISERROR(N'Sai database: "%s" không có bảng PHONG/TANG của mô hình khách sạn.', 16, 1, @db);
    RAISERROR(N'Hãy chọn đúng CSDL quản lý khách sạn rồi chạy lại script này.', 16, 1);
    SET NOEXEC ON;
END
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ---------------------------------------------------------------------
-- 1. TRIGGER KIỂM TRA SỐ PHÒNG KHI THÊM / SỬA PHÒNG
--    Chặn ở tầng dữ liệu nên dù nhập bằng form, bằng SSMS hay bằng script
--    thì số phòng vẫn đúng quy tắc.
-- ---------------------------------------------------------------------
CREATE OR ALTER TRIGGER dbo.TR_PHONG_SoPhongTheoTang
ON dbo.PHONG
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Loi NVARCHAR(1000);

    ;WITH v AS
    (
        SELECT  i.SoPhong,
                T.TenTang,
                TRY_CAST(SUBSTRING(T.TenTang, PATINDEX(N'%[0-9]%', T.TenTang), 10) AS INT) AS SoTang,
                TRY_CAST(LTRIM(RTRIM(i.SoPhong)) AS INT) AS GiaTri
        FROM inserted i
        JOIN dbo.TANG T ON T.MaTang = i.MaTang
    ),
    x AS
    (
        SELECT  SoPhong,
                CASE
                    WHEN SoTang IS NULL THEN
                        N'Tên tầng "' + TenTang + N'" không có chữ số nên không xác định được dãy số phòng hợp lệ. '
                        + N'Đổi tên tầng về dạng có chữ số (VD: Tầng 3) rồi mới thêm phòng.'
                    WHEN GiaTri IS NULL AND SoPhong LIKE N'%[^0-9]%' THEN
                        N'Số phòng "' + SoPhong + N'" phải chỉ gồm chữ số, không có chữ cái hay dấu cách (VD: 205).'
                    WHEN GiaTri IS NULL THEN
                        N'Số phòng "' + SoPhong + N'" vượt ngoài phạm vi kiểu số nguyên, vui lòng kiểm tra lại.'
                    WHEN LTRIM(RTRIM(SoPhong)) <> CAST(GiaTri AS VARCHAR(20)) THEN
                        N'Số phòng "' + SoPhong + N'" không được bắt đầu bằng số 0. '
                        + N'"0101" và "101" là hai chuỗi khác nhau nên sẽ thành hai phòng thật khác nhau.'
                    WHEN GiaTri % 100 = 0 AND GiaTri / 100 = SoTang THEN
                        N'Tầng ' + CAST(SoTang AS NVARCHAR(10)) + N' không có phòng mang số kết thúc bằng 00. '
                        + N'Các số hợp lệ là ' + CAST(SoTang * 100 + 1 AS NVARCHAR(10)) + N' đến '
                        + CAST(SoTang * 100 + 20 AS NVARCHAR(10)) + N'.'
                    WHEN GiaTri / 100 = 0 THEN
                        N'Số phòng "' + SoPhong + N'" thiếu phần tầng đứng trước. Cách đánh số: số tầng ghép '
                        + N'thứ tự phòng, VD ' + CAST(SoTang * 100 + 1 AS NVARCHAR(10))
                        + N' là phòng đầu tiên của "' + TenTang + N'".'
                    WHEN GiaTri / 100 <> SoTang THEN
                        N'Số "' + SoPhong + N'" là phòng của tầng ' + CAST(GiaTri / 100 AS NVARCHAR(10))
                        + N', không thuộc "' + TenTang + N'" (chỉ nhận '
                        + CAST(SoTang * 100 + 1 AS NVARCHAR(10)) + N' đến '
                        + CAST(SoTang * 100 + 20 AS NVARCHAR(10)) + N'). '
                        + N'Nếu đúng là muốn để tầng ' + CAST(GiaTri / 100 AS NVARCHAR(10))
                        + N' thì đổi lại tầng cho phòng.'
                    WHEN GiaTri % 100 > 20 THEN
                        N'Mỗi tầng tối đa 20 phòng nên "' + TenTang + N'" chỉ đến số '
                        + CAST(SoTang * 100 + 20 AS NVARCHAR(10)) + N'. '
                        + N'Số vừa nhập "' + SoPhong + N'" là phòng thứ ' + CAST(GiaTri % 100 AS NVARCHAR(10))
                        + N' của tầng ' + CAST(SoTang AS NVARCHAR(10)) + N'.'
                    ELSE NULL
                END AS ThongBao
        FROM v
    )
    SELECT TOP (1) @Loi = ThongBao
    FROM x
    WHERE ThongBao IS NOT NULL
    ORDER BY SoPhong;

    IF @Loi IS NOT NULL
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR(@Loi, 16, 1);
    END
END
GO

-- ---------------------------------------------------------------------
-- 2. RÀO CẢN DỮ LIỆU CŨ: liệt kê phòng đang tồn tại nhưng chưa theo luật trên.
--    Chỉ SELECT, không xóa/sửa. Phòng nào cột "ViPham" khác NULL nên đổi lại số
--    cho đúng trước khi cho thêm phòng mới vào tầng đó.
-- ---------------------------------------------------------------------
SELECT  P.MaPhong,
        P.SoPhong,
        T.TenTang,
        CASE
            WHEN TRY_CAST(SUBSTRING(T.TenTang, PATINDEX(N'%[0-9]%', T.TenTang), 10) AS INT) IS NULL
                 OR TRY_CAST(LTRIM(RTRIM(P.SoPhong)) AS INT) IS NULL
                THEN N'Không đọc được số phòng / số tầng'
            WHEN P.SoPhong <> CAST(TRY_CAST(LTRIM(RTRIM(P.SoPhong)) AS INT) AS VARCHAR(20))
                THEN N'Có số 0 đứng trước'
            WHEN TRY_CAST(LTRIM(RTRIM(P.SoPhong)) AS INT) / 100
                 <> TRY_CAST(SUBSTRING(T.TenTang, PATINDEX(N'%[0-9]%', T.TenTang), 10) AS INT)
                THEN N'Sai tầng'
            WHEN TRY_CAST(LTRIM(RTRIM(P.SoPhong)) AS INT) % 100 = 0
                 OR TRY_CAST(LTRIM(RTRIM(P.SoPhong)) AS INT) % 100 > 20
                THEN N'Thứ tự phòng vượt 01-20'
            ELSE NULL
        END AS ViPham
FROM dbo.PHONG P
JOIN dbo.TANG T ON T.MaTang = P.MaTang
ORDER BY T.TenTang, P.SoPhong;
GO
