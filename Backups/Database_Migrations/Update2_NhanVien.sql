-- =====================================================================
-- UPDATE 2 - BO SUNG HO SO NHAN VIEN
-- Them bang QUEQUAN (danh muc tinh/thanh) va 2 cot vao NHANVIEN:
--   * SoCCCD    : ma the CCCD 12 so, de trong duoc, khong trung nhau
--   * MaQueQuan : ngoai key -> QUEQUAN
-- Kich: sqlcmd -E -C -S .\SQLEXPRESS -d QLKS_TN3 -i Update2_NhanVien.sql
-- Script chay nhieu lan duoc (idempotent). KHONG xoa du lieu cu.
-- =====================================================================

USE QLKS_TN3;
GO

-- Bật QUOTED_IDENTIFIER: bat buoc de tao duoc filtered index (index co menh de WHERE)
-- khi chay script bang sqlcmd / SSMS.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- ---------------------------------------------------------------------
-- 1. BANG QUEQUAN
-- ---------------------------------------------------------------------
IF OBJECT_ID(N'dbo.QUEQUAN', N'U') IS NULL
BEGIN
    CREATE TABLE QUEQUAN (
        MaQueQuan  INT IDENTITY(1,1) CONSTRAINT PK_QUEQUAN PRIMARY KEY,
        TenQueQuan NVARCHAR(100) NOT NULL CONSTRAINT UQ_QUEQUAN_Ten UNIQUE
    );
    PRINT N'- Da tao bang QUEQUAN';
END
ELSE
    PRINT N'- Bang QUEQUAN da ton tai, giu nguyen';
GO

-- Seed 63 tinh/thanh (danh muc hanh chinh truong bo 2025, dung cho form nhap)
IF NOT EXISTS (SELECT 1 FROM dbo.QUEQUAN)
INSERT INTO dbo.QUEQUAN (TenQueQuan) VALUES
    (N'An Giang'), (N'Bà Rịa - Vũng Tàu'), (N'Bắc Giang'), (N'Bắc Kạn'), (N'Bạc Liêu'),
    (N'Bắc Ninh'), (N'Bến Tre'), (N'Bình Định'), (N'Bình Dương'), (N'Bình Phước'),
    (N'Bình Thuận'), (N'Cà Mau'), (N'Cao Bằng'), (N'Đắk Lắk'), (N'Đắk Nông'),
    (N'Điện Biên'), (N'Đồng Nai'), (N'Đồng Tháp'), (N'Gia Lai'), (N'Hà Giang'),
    (N'Hà Nam'), (N'Hà Tĩnh'), (N'Hải Dương'), (N'Hậu Giang'), (N'Hòa Bình'),
    (N'Hưng Yên'), (N'Khánh Hòa'), (N'Kiên Giang'), (N'Kon Tum'), (N'Lai Châu'),
    (N'Lâm Đồng'), (N'Lạng Sơn'), (N'Lào Cai'), (N'Long An'), (N'Nam Định'),
    (N'Nghệ An'), (N'Ninh Bình'), (N'Ninh Thuận'), (N'Phú Thọ'), (N'Phú Yên'),
    (N'Quảng Bình'), (N'Quảng Nam'), (N'Quảng Ngãi'), (N'Quảng Ninh'), (N'Quảng Trị'),
    (N'Sóc Trăng'), (N'Sơn La'), (N'Tây Ninh'), (N'Thái Bình'), (N'Thái Nguyên'),
    (N'Thanh Hóa'), (N'Thừa Thiên Huế'), (N'Tiền Giang'), (N'Trà Vinh'), (N'Tuyên Quang'),
    (N'Vĩnh Long'), (N'Vĩnh Phúc'), (N'Yên Bái'), (N'TP. Cần Thơ'), (N'TP. Đà Nẵng'),
    (N'TP. Hà Nội'), (N'TP. Hải Phòng'), (N'TP. Hồ Chí Minh');
GO

-- ---------------------------------------------------------------------
-- 2. COT MOI TRONG NHANVIEN
-- ---------------------------------------------------------------------
IF COL_LENGTH(N'dbo.NHANVIEN', N'SoCCCD') IS NULL
BEGIN
    ALTER TABLE dbo.NHANVIEN ADD SoCCCD VARCHAR(12) NULL;
    PRINT N'- Da them cot NHANVIEN.SoCCCD';
END
GO

IF COL_LENGTH(N'dbo.NHANVIEN', N'MaQueQuan') IS NULL
BEGIN
    ALTER TABLE dbo.NHANVIEN ADD MaQueQuan INT NULL;
    PRINT N'- Da them cot NHANVIEN.MaQueQuan';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_NHANVIEN_QUEQUAN')
ALTER TABLE dbo.NHANVIEN
    ADD CONSTRAINT FK_NHANVIEN_QUEQUAN
    FOREIGN KEY (MaQueQuan) REFERENCES dbo.QUEQUAN(MaQueQuan);
GO

-- CCCD phai dung 12 chu so (neu co nhap)
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_NHANVIEN_SoCCCD')
ALTER TABLE dbo.NHANVIEN
    ADD CONSTRAINT CK_NHANVIEN_SoCCCD
    CHECK (SoCCCD IS NULL OR (LEN(SoCCCD) = 12 AND SoCCCD NOT LIKE N'%[^0-9]%'));
GO

-- ---------------------------------------------------------------------
-- 3. UNIQUE DUNG CACH CHO COT NULL DUOC
--    Rang buoc UNIQUE truyen thong coi NULL = NULL nen chi cho mot
--    nhan vien bo trong Email/CCCD. Dung filtered index de chi so khong
--    null moi bi chong trung.
-- ---------------------------------------------------------------------
IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = N'UQ_NHANVIEN_Email')
BEGIN
    ALTER TABLE dbo.NHANVIEN DROP CONSTRAINT UQ_NHANVIEN_Email;
    PRINT N'- Da bo rang buoc UQ_NHANVIEN_Email (chuyen sang filtered index)';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_NHANVIEN_Email' AND object_id = OBJECT_ID(N'dbo.NHANVIEN'))
CREATE UNIQUE INDEX UQ_NHANVIEN_Email ON dbo.NHANVIEN(Email) WHERE Email IS NOT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_NHANVIEN_SoCCCD' AND object_id = OBJECT_ID(N'dbo.NHANVIEN'))
CREATE UNIQUE INDEX UQ_NHANVIEN_SoCCCD ON dbo.NHANVIEN(SoCCCD) WHERE SoCCCD IS NOT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_NHANVIEN_MaQueQuan')
CREATE INDEX IX_NHANVIEN_MaQueQuan ON dbo.NHANVIEN(MaQueQuan);
GO

-- ---------------------------------------------------------------------
-- 4. DIEN HO SO 4 TAI KHOAN MAU (chi khi chua co du lieu)
--    Bang (VALUES) giup tra ma que quan theo ten tinh trong cung mot lenh.
-- ---------------------------------------------------------------------
UPDATE NV
SET NV.SoCCCD = Q.SoCCCD,
    NV.MaQueQuan = QQ.MaQueQuan
FROM dbo.NHANVIEN NV
JOIN (VALUES
    ('admin',       '020190012345', N'TP. Hà Nội'),
    ('letan',       '087198012346', N'TP. Hồ Chí Minh'),
    ('buongphong',  '084195012347', N'Đồng Tháp'),
    ('ketoan',      '037188012348', N'An Giang')
) Q(TenDangNhap, SoCCCD, TenQueQuan) ON NV.TenDangNhap = Q.TenDangNhap
LEFT JOIN dbo.QUEQUAN QQ ON QQ.TenQueQuan = Q.TenQueQuan
WHERE NV.SoCCCD IS NULL;
GO

-- PRINT khong duoc dung subquery truc tiep nen lay so lieu vao bien truoc
DECLARE @soTinh INT = (SELECT COUNT(*) FROM dbo.QUEQUAN);
DECLARE @soNhanVien INT = (SELECT COUNT(*) FROM dbo.NHANVIEN);
DECLARE @soNhanVienCoCCCD INT = (SELECT COUNT(*) FROM dbo.NHANVIEN WHERE SoCCCD IS NOT NULL);

PRINT N'Update 2 (ho so nhan vien) da chay xong.';
PRINT N'- QUEQUAN: ' + CAST(@soTinh AS NVARCHAR(10)) + N' tinh/thanh.';
PRINT N'- NHANVIEN: ' + CAST(@soNhanVien AS NVARCHAR(10)) + N' nhan vien, '
    + CAST(@soNhanVienCoCCCD AS NVARCHAR(10)) + N' da co CCCD.';
GO
