-- =====================================================================
-- UPDATE 4 - GHI NHAN TIEN COC CUA PHIẾU LƯU TRÚ (check-in nhanh)
--
-- Van de: man hinh Check-in nhanh (FrmCheckIn) co o "Tien dat coc truoc" nhung
-- khong co cho nao de luu, nen tien mat thu cua khach bi mat dau va man
-- Thanh toan luc nao cung hien coc = 0 (khach bi thu trung tien coc).
--
-- Chang them bang moi, chi them 1 cot tren PHIEULUUTRU:
--   * TienCoc decimal(18,2) DEFAULT 0 : khoan coc thu tai qua check-in nhanh.
-- Phong dan theo don dat phong van giu coc tren DATPHONG.TienCoc (khong doi).
-- Man hinh thanh toan doc: coc cua don dat (neu dan thong qua booking) hoac
-- coc cua chinh phieu luu tru (check-in nhanh).
--
-- Cach chay:
--   sqlcmd -E -C -S .\SQLEXPRESS -d QLKS_TN3 -f 65001 -i Update4_PhieuLuuTru_TienCoc.sql
-- Script chay duoc nhieu lan (idempotent) va bi dung lai neu chay vao database
-- khong phai CSDL khach san.
-- =====================================================================

-- --- Chan chay nham database ---
DECLARE @db sysname = DB_NAME();
IF @db <> N'QLKS_TN3'
BEGIN
    RAISERROR(N'Script Update4 phai chay tren database QLKS_TN3 (dang chay tren %s).', 16, 1, @db);
    SET NOEXEC ON;
END
GO

-- --- Them cot TienCoc ---
IF COL_LENGTH('PHIEULUUTRU', 'TienCoc') IS NULL
BEGIN
    ALTER TABLE PHIEULUUTRU ADD TienCoc decimal(18,2) NOT NULL
        CONSTRAINT DF_PHIEULUUTRU_TienCoc DEFAULT (0);
    PRINT N'Da them cot PHIEULUUTRU.TienCoc.';
END
ELSE
    PRINT N'Cot PHIEULUUTRU.TienCoc da ton tai, bo qua.';
GO

-- --- Coc khong duoc am (dat ten theo eu CK_PLT_* san co) ---
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_PLT_TienCoc')
    ALTER TABLE PHIEULUUTRU
        ADD CONSTRAINT CK_PLT_TienCoc CHECK (TienCoc >= 0);
GO

-- --- Kiem tra ket qua ---
SELECT t.name AS Bang, c.name AS Cot, ty.name AS Kieu, c.is_nullable AS ChoPhepNull,
       ISNULL(dc.definition, N'') AS MacDinh
FROM sys.columns c
JOIN sys.tables t ON t.object_id = c.object_id
JOIN sys.types ty ON ty.user_type_id = c.user_type_id
LEFT JOIN sys.default_constraints dc ON dc.parent_object_id = c.object_id
                                     AND dc.parent_column_id = c.column_id
WHERE t.name = 'PHIEULUUTRU' AND c.name = 'TienCoc';

SELECT COUNT(*) AS SoPhieuDaCoCoc FROM PHIEULUUTRU WHERE TienCoc > 0;
GO

SET NOEXEC OFF;
GO
