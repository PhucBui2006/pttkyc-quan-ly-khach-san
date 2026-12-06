-- =====================================================================
-- SCRIPT TẠO DATABASE QUẢN LÝ KHÁCH SẠN (ĐÃ SỬA LỖI + BỔ SUNG)
-- Chạy trên SQL Server. Tạo DB QLKS_TN3, schema, index, trigger và dữ liệu mẫu.
-- Script này có thể chạy lại nhiều lần (idempotent): nó sẽ XÓA và TẠO lại các bảng.
-- ⚠️ CẢNH BÁO: phần DROP sẽ xóa toàn bộ dữ liệu cũ. Chỉ chạy trên DB thử nghiệm.
-- =====================================================================

USE master;
GO

IF DB_ID('QLKS_TN3') IS NULL
    CREATE DATABASE QLKS_TN3;
GO

USE QLKS_TN3;
GO

-- ---------------------------------------------------------------------
-- DROP theo thứ tự con -> cha để không vướng khóa ngoại
-- ---------------------------------------------------------------------
DROP TRIGGER IF EXISTS trg_CHITIETDATPHONG_ChongTrung;
DROP TRIGGER IF EXISTS trg_PHIEULUUTRU_ChongTrung;
DROP TRIGGER IF EXISTS trg_PHIEULUUTRU_SucChua;
GO

IF OBJECT_ID('THANHTOAN')       IS NOT NULL DROP TABLE THANHTOAN;
IF OBJECT_ID('NHATKYHOATDONG')  IS NOT NULL DROP TABLE NHATKYHOATDONG;
IF OBJECT_ID('HOADON_CHITIET')  IS NOT NULL DROP TABLE HOADON_CHITIET;
IF OBJECT_ID('HOADON')          IS NOT NULL DROP TABLE HOADON;
IF OBJECT_ID('SUDUNGDICHVU')    IS NOT NULL DROP TABLE SUDUNGDICHVU;
IF OBJECT_ID('DICHVU')          IS NOT NULL DROP TABLE DICHVU;
IF OBJECT_ID('KHACHLUUTRU')     IS NOT NULL DROP TABLE KHACHLUUTRU;
IF OBJECT_ID('PHIEULUUTRU')     IS NOT NULL DROP TABLE PHIEULUUTRU;
IF OBJECT_ID('CHITIETDATPHONG') IS NOT NULL DROP TABLE CHITIETDATPHONG;
IF OBJECT_ID('DATPHONG')        IS NOT NULL DROP TABLE DATPHONG;
IF OBJECT_ID('KHUYENMAI')       IS NOT NULL DROP TABLE KHUYENMAI;
IF OBJECT_ID('KHACHANG')        IS NOT NULL DROP TABLE KHACHANG;
IF OBJECT_ID('PHONG')           IS NOT NULL DROP TABLE PHONG;
IF OBJECT_ID('LOAIPHONG')       IS NOT NULL DROP TABLE LOAIPHONG;
IF OBJECT_ID('TANG')            IS NOT NULL DROP TABLE TANG;
IF OBJECT_ID('NHANVIEN')        IS NOT NULL DROP TABLE NHANVIEN;
IF OBJECT_ID('QUEQUAN')         IS NOT NULL DROP TABLE QUEQUAN;
IF OBJECT_ID('CHUCVU')          IS NOT NULL DROP TABLE CHUCVU;
GO

-- =====================================================================
-- 1. BẢNG CHUCVU
-- =====================================================================
CREATE TABLE CHUCVU (
    MaChucVu INT IDENTITY(1,1) CONSTRAINT PK_CHUCVU PRIMARY KEY,
    TenChucVu NVARCHAR(50) NOT NULL CONSTRAINT UQ_CHUCVU_TenChucVu UNIQUE
);
GO

-- =====================================================================
-- 2. BẢNG QUEQUAN (danh mục tỉnh/thành cho hồ sơ nhân viên)
--    Tách thành bảng riêng để thêm/sửa tên tỉnh không phải sửa dữ liệu
--    nhân viên, và để form nhập liệt kê + tự lọc theo từ khóa.
-- =====================================================================
CREATE TABLE QUEQUAN (
    MaQueQuan INT IDENTITY(1,1) CONSTRAINT PK_QUEQUAN PRIMARY KEY,
    TenQueQuan NVARCHAR(100) NOT NULL CONSTRAINT UQ_QUEQUAN_Ten UNIQUE
);
GO

-- =====================================================================
-- 3. BẢNG NHANVIEN
-- =====================================================================
CREATE TABLE NHANVIEN (
    MaNV INT IDENTITY(1,1) CONSTRAINT PK_NHANVIEN PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    GioiTinh NVARCHAR(10) NULL CONSTRAINT CK_NHANVIEN_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    NgaySinh DATE NULL,
    SDT VARCHAR(15) NOT NULL CONSTRAINT UQ_NHANVIEN_SDT UNIQUE,
    -- Email/SoCCCD được phép để trống. Chống trùng xử lý bằng filtered unique
    -- index (xem phần INDEX) vì ràng buộc UNIQUE thường coi NULL = NULL nên
    -- chỉ cho một nhân viên bỏ trống.
    Email VARCHAR(100) NULL,
    SoCCCD VARCHAR(12) NULL,
    MaQueQuan INT NULL,
    TenDangNhap VARCHAR(50) NOT NULL CONSTRAINT UQ_NHANVIEN_TenDangNhap UNIQUE,
    -- MatKhau lưu dạng băm PBKDF2 (chuỗi 'PBKDF2$iterations$salt$hash'), KHÔNG lưu plaintext
    MatKhau VARCHAR(255) NOT NULL,
    MaChucVu INT NOT NULL,
    TrangThai NVARCHAR(20) CONSTRAINT DF_NHANVIEN_TrangThai DEFAULT N'Hoạt động',
    CONSTRAINT FK_NHANVIEN_CHUCVU FOREIGN KEY (MaChucVu) REFERENCES CHUCVU(MaChucVu),
    CONSTRAINT FK_NHANVIEN_QUEQUAN FOREIGN KEY (MaQueQuan) REFERENCES QUEQUAN(MaQueQuan),
    CONSTRAINT CK_NHANVIEN_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Ngưng hoạt động')),
    CONSTRAINT CK_NHANVIEN_SoCCCD CHECK (SoCCCD IS NULL OR (LEN(SoCCCD) = 12 AND SoCCCD NOT LIKE '%[^0-9]%'))
);
GO

-- =====================================================================
-- 4. BẢNG TANG
-- =====================================================================
CREATE TABLE TANG (
    MaTang INT IDENTITY(1,1) CONSTRAINT PK_TANG PRIMARY KEY,
    TenTang NVARCHAR(50) NOT NULL CONSTRAINT UQ_TANG_TenTang UNIQUE
);
GO

-- =====================================================================
-- 5. BẢNG LOAIPHONG
-- =====================================================================
CREATE TABLE LOAIPHONG (
    MaLoaiPhong INT IDENTITY(1,1) CONSTRAINT PK_LOAIPHONG PRIMARY KEY,
    TenLoaiPhong NVARCHAR(100) NOT NULL CONSTRAINT UQ_LOAIPHONG_TenLoaiPhong UNIQUE,
    SoNguoiToiDa INT NOT NULL CONSTRAINT CK_LOAIPHONG_SoNguoi CHECK (SoNguoiToiDa > 0),
    GiaTheoNgay DECIMAL(18,2) NOT NULL CONSTRAINT CK_LOAIPHONG_GiaTheoNgay CHECK (GiaTheoNgay >= 0),
    MoTa NVARCHAR(500) NULL
);
GO

-- =====================================================================
-- 6. BẢNG PHONG
-- =====================================================================
CREATE TABLE PHONG (
    MaPhong INT IDENTITY(1,1) CONSTRAINT PK_PHONG PRIMARY KEY,
    SoPhong VARCHAR(20) NOT NULL CONSTRAINT UQ_PHONG_SoPhong UNIQUE,
    MaTang INT NOT NULL,
    MaLoaiPhong INT NOT NULL,
    TrangThai NVARCHAR(30) CONSTRAINT DF_PHONG_TrangThai DEFAULT N'Trống',
    CONSTRAINT FK_PHONG_TANG FOREIGN KEY (MaTang) REFERENCES TANG(MaTang),
    CONSTRAINT FK_PHONG_LOAIPHONG FOREIGN KEY (MaLoaiPhong) REFERENCES LOAIPHONG(MaLoaiPhong),
    CONSTRAINT CK_PHONG_TrangThai CHECK (TrangThai IN (N'Trống', N'Đã đặt', N'Đang ở', N'Đang dọn', N'Bảo trì'))
);
GO

-- =====================================================================
-- 7. BẢNG KHACHANG
-- =====================================================================
CREATE TABLE KHACHANG (
    MaKH INT IDENTITY(1,1) CONSTRAINT PK_KHACHANG PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    GioiTinh NVARCHAR(10) NULL CONSTRAINT CK_KHACHANG_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    CCCD VARCHAR(20) NOT NULL CONSTRAINT UQ_KHACHANG_CCCD UNIQUE,
    SDT VARCHAR(15) NOT NULL,
    Email VARCHAR(100) NULL,
    QuocTich NVARCHAR(50) CONSTRAINT DF_KHACHANG_QuocTich DEFAULT N'Việt Nam',
    LoaiKhach NVARCHAR(30) CONSTRAINT DF_KHACHANG_LoaiKhach DEFAULT N'Khách lẻ' CONSTRAINT CK_KHACHANG_LoaiKhach CHECK (LoaiKhach IN (N'Khách lẻ', N'Khách công ty')),
    TenDoanhNghiep NVARCHAR(150) NULL,
    MaSoThue VARCHAR(30) NULL,
    DiaChiDoanhNghiep NVARCHAR(250) NULL
);
GO

-- =====================================================================
-- 8. BẢNG KHUYENMAI
-- =====================================================================
CREATE TABLE KHUYENMAI (
    MaKM INT IDENTITY(1,1) CONSTRAINT PK_KHUYENMAI PRIMARY KEY,
    TenKM NVARCHAR(100) NOT NULL,
    PhanTramGiam DECIMAL(5,2) NOT NULL CONSTRAINT CK_KHUYENMAI_PhanTram CHECK (PhanTramGiam >= 0 AND PhanTramGiam <= 100),
    NgayBatDau DATETIME2 NOT NULL,
    NgayKetThuc DATETIME2 NOT NULL,
    TrangThai NVARCHAR(20) CONSTRAINT DF_KHUYENMAI_TrangThai DEFAULT N'Hoạt động',
    CONSTRAINT CK_KHUYENMAI_Ngay CHECK (NgayKetThuc >= NgayBatDau),
    CONSTRAINT CK_KHUYENMAI_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Ngừng áp dụng'))
);
GO

-- =====================================================================
-- 9. BẢNG DATPHONG
-- =====================================================================
CREATE TABLE DATPHONG (
    MaDatPhong INT IDENTITY(1,1) CONSTRAINT PK_DATPHONG PRIMARY KEY,
    MaKH INT NOT NULL,
    MaNV INT NOT NULL,
    NgayDat DATETIME2 CONSTRAINT DF_DATPHONG_NgayDat DEFAULT GETDATE(),
    TienCoc DECIMAL(18,2) NOT NULL CONSTRAINT DF_DATPHONG_TienCoc DEFAULT 0 CONSTRAINT CK_DATPHONG_TienCoc CHECK (TienCoc >= 0),
    TrangThai NVARCHAR(30) CONSTRAINT DF_DATPHONG_TrangThai DEFAULT N'Chờ xác nhận',
    GhiChu NVARCHAR(255) NULL,
    CONSTRAINT FK_DATPHONG_KHACHANG FOREIGN KEY (MaKH) REFERENCES KHACHANG(MaKH),
    CONSTRAINT FK_DATPHONG_NHANVIEN FOREIGN KEY (MaNV) REFERENCES NHANVIEN(MaNV),
    CONSTRAINT CK_DATPHONG_TrangThai CHECK (TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận', N'Đã nhận phòng', N'Đã hủy', N'No-show', N'Hoàn thành'))
);
GO

-- =====================================================================
-- 10. BẢNG CHITIETDATPHONG
-- =====================================================================
CREATE TABLE CHITIETDATPHONG (
    MaCTDP INT IDENTITY(1,1) CONSTRAINT PK_CHITIETDATPHONG PRIMARY KEY,
    MaDatPhong INT NOT NULL,
    MaLoaiPhong INT NOT NULL,
    MaPhong INT NULL,
    NgayNhanDuKien DATETIME2 NOT NULL,
    NgayTraDuKien DATETIME2 NOT NULL,
    DonGiaDat DECIMAL(18,2) NOT NULL CONSTRAINT CK_CTDP_DonGia CHECK (DonGiaDat >= 0),
    CONSTRAINT FK_CTDP_DATPHONG FOREIGN KEY (MaDatPhong) REFERENCES DATPHONG(MaDatPhong) ON DELETE CASCADE,
    CONSTRAINT FK_CTDP_LOAIPHONG FOREIGN KEY (MaLoaiPhong) REFERENCES LOAIPHONG(MaLoaiPhong),
    CONSTRAINT FK_CTDP_PHONG FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong),
    CONSTRAINT CK_CTDP_Ngay CHECK (NgayTraDuKien >= NgayNhanDuKien)
);
GO

-- =====================================================================
-- 11. BẢNG PHIEULUUTRU
-- =====================================================================
CREATE TABLE PHIEULUUTRU (
    MaPhieuLuuTru INT IDENTITY(1,1) CONSTRAINT PK_PHIEULUUTRU PRIMARY KEY,
    MaCTDP INT NULL,
    MaPhong INT NOT NULL,
    MaNVCheckIn INT NOT NULL,
    MaNVCheckOut INT NULL,
    NgayCheckIn DATETIME2 CONSTRAINT DF_PLT_NgayCheckIn DEFAULT GETDATE(),
    NgayCheckOut DATETIME2 NULL,
    DonGiaThucTe DECIMAL(18,2) NOT NULL CONSTRAINT CK_PLT_DonGia CHECK (DonGiaThucTe >= 0),
    -- Số khách thực tế lưu trú (dùng kiểm tra sức chứa so với LOAIPHONG.SoNguoiToiDa)
    SoKhachO INT NOT NULL CONSTRAINT DF_PLT_SoKhach DEFAULT 1 CONSTRAINT CK_PLT_SoKhach CHECK (SoKhachO >= 1),
    TrangThai NVARCHAR(30) CONSTRAINT DF_PLT_TrangThai DEFAULT N'Đang lưu trú',
    CONSTRAINT FK_PLT_CTDP FOREIGN KEY (MaCTDP) REFERENCES CHITIETDATPHONG(MaCTDP),
    CONSTRAINT FK_PLT_PHONG FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong),
    CONSTRAINT FK_PLT_NV_CheckIn FOREIGN KEY (MaNVCheckIn) REFERENCES NHANVIEN(MaNV),
    CONSTRAINT FK_PLT_NV_CheckOut FOREIGN KEY (MaNVCheckOut) REFERENCES NHANVIEN(MaNV),
    CONSTRAINT CK_PLT_TrangThai CHECK (TrangThai IN (N'Đang lưu trú', N'Đã check-out')),
    CONSTRAINT CK_PLT_Ngay CHECK (NgayCheckOut IS NULL OR NgayCheckOut >= NgayCheckIn)
);
GO
CREATE UNIQUE NONCLUSTERED INDEX UQ_PHIEULUUTRU_MaCTDP ON PHIEULUUTRU (MaCTDP) WHERE MaCTDP IS NOT NULL;
GO

-- =====================================================================
-- 12. BẢNG KHACHLUUTRU
-- =====================================================================
CREATE TABLE KHACHLUUTRU (
    MaPhieuLuuTru INT NOT NULL,
    MaKH INT NOT NULL,
    LaNguoiDaiDien BIT CONSTRAINT DF_KLT_DaiDien DEFAULT 0,
    CONSTRAINT PK_KHACHLUUTRU PRIMARY KEY (MaPhieuLuuTru, MaKH),
    CONSTRAINT FK_KLT_PLT FOREIGN KEY (MaPhieuLuuTru) REFERENCES PHIEULUUTRU(MaPhieuLuuTru) ON DELETE CASCADE,
    CONSTRAINT FK_KLT_KHACHANG FOREIGN KEY (MaKH) REFERENCES KHACHANG(MaKH)
);
GO

-- =====================================================================
-- 13. BẢNG DICHVU
-- =====================================================================
CREATE TABLE DICHVU (
    MaDV INT IDENTITY(1,1) CONSTRAINT PK_DICHVU PRIMARY KEY,
    TenDV NVARCHAR(100) NOT NULL CONSTRAINT UQ_DICHVU_TenDV UNIQUE,
    DonViTinh NVARCHAR(30) NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL CONSTRAINT CK_DICHVU_DonGia CHECK (DonGia >= 0),
    TrangThai NVARCHAR(20) CONSTRAINT DF_DICHVU_TrangThai DEFAULT N'Hoạt động',
    CONSTRAINT CK_DICHVU_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Ngưng cung cấp'))
);
GO

-- =====================================================================
-- 14. BẢNG SUDUNGDICHVU
-- =====================================================================
CREATE TABLE SUDUNGDICHVU (
    MaSDDV INT IDENTITY(1,1) CONSTRAINT PK_SUDUNGDICHVU PRIMARY KEY,
    MaPhieuLuuTru INT NOT NULL,
    MaDV INT NOT NULL,
    SoLuong INT NOT NULL CONSTRAINT CK_SDDV_SoLuong CHECK (SoLuong > 0),
    DonGia DECIMAL(18,2) NOT NULL CONSTRAINT CK_SDDV_DonGia CHECK (DonGia >= 0),
    ThoiGian DATETIME2 CONSTRAINT DF_SDDV_ThoiGian DEFAULT GETDATE(),
    MaNV INT NOT NULL,
    CONSTRAINT FK_SDDV_PLT FOREIGN KEY (MaPhieuLuuTru) REFERENCES PHIEULUUTRU(MaPhieuLuuTru),
    CONSTRAINT FK_SDDV_DICHVU FOREIGN KEY (MaDV) REFERENCES DICHVU(MaDV),
    CONSTRAINT FK_SDDV_NHANVIEN FOREIGN KEY (MaNV) REFERENCES NHANVIEN(MaNV)
);
GO

-- =====================================================================
-- 15. BẢNG HOADON
-- Một hóa đơn có thể gộp NHIỀU phiếu lưu trú (nhiều phòng của cùng 1 lần đặt)
-- qua bảng nối HOADON_CHITIET. MaDatPhong NULL với khách lẻ (walk-in).
-- =====================================================================
CREATE TABLE HOADON (
    MaHoaDon INT IDENTITY(1,1) CONSTRAINT PK_HOADON PRIMARY KEY,
    MaDatPhong INT NULL,
    MaNV INT NOT NULL,
    MaKM INT NULL,
    NgayLap DATETIME2 CONSTRAINT DF_HOADON_NgayLap DEFAULT GETDATE(),
    TongTienPhong DECIMAL(18,2) NOT NULL CONSTRAINT DF_HOADON_TienPhong DEFAULT 0 CONSTRAINT CK_HOADON_TienPhong CHECK (TongTienPhong >= 0),
    TongTienDV DECIMAL(18,2) NOT NULL CONSTRAINT DF_HOADON_TienDV DEFAULT 0 CONSTRAINT CK_HOADON_TienDV CHECK (TongTienDV >= 0),
    TienGiam DECIMAL(18,2) NOT NULL CONSTRAINT DF_HOADON_TienGiam DEFAULT 0 CONSTRAINT CK_HOADON_TienGiam CHECK (TienGiam >= 0),
    -- TienCocKtn = tiền cọc đã nộp được khấu trừ vào tổng hóa đơn
    TienCocKtn DECIMAL(18,2) NOT NULL CONSTRAINT DF_HOADON_TienCoc DEFAULT 0 CONSTRAINT CK_HOADON_TienCoc CHECK (TienCocKtn >= 0),
    TongThanhToan DECIMAL(18,2) NOT NULL CONSTRAINT DF_HOADON_TongThanhToan DEFAULT 0 CONSTRAINT CK_HOADON_TongThanhToan CHECK (TongThanhToan >= 0),
    TrangThai NVARCHAR(30) CONSTRAINT DF_HOADON_TrangThai DEFAULT N'Chưa thanh toán',
    CONSTRAINT FK_HOADON_DATPHONG FOREIGN KEY (MaDatPhong) REFERENCES DATPHONG(MaDatPhong),
    CONSTRAINT FK_HOADON_NHANVIEN FOREIGN KEY (MaNV) REFERENCES NHANVIEN(MaNV),
    CONSTRAINT FK_HOADON_KHUYENMAI FOREIGN KEY (MaKM) REFERENCES KHUYENMAI(MaKM),
    CONSTRAINT CK_HOADON_TrangThai CHECK (TrangThai IN (N'Chưa thanh toán', N'Thanh toán một phần', N'Đã thanh toán', N'Đã hủy'))
);
GO

-- =====================================================================
-- 14b. BẢNG HOADON_CHITIET (nối hóa đơn <-> các phiếu lưu trú được gộp)
-- Mỗi phiếu lưu trú chỉ thuộc MỘT hóa đơn (UNIQUE MaPhieuLuuTru).
-- =====================================================================
CREATE TABLE HOADON_CHITIET (
    MaHoaDon INT NOT NULL,
    MaPhieuLuuTru INT NOT NULL,
    CONSTRAINT PK_HOADON_CHITIET PRIMARY KEY (MaHoaDon, MaPhieuLuuTru),
    CONSTRAINT UQ_HDCT_MaPhieuLuuTru UNIQUE (MaPhieuLuuTru),
    CONSTRAINT FK_HDCT_HOADON FOREIGN KEY (MaHoaDon) REFERENCES HOADON(MaHoaDon) ON DELETE CASCADE,
    CONSTRAINT FK_HDCT_PHIEULUUTRU FOREIGN KEY (MaPhieuLuuTru) REFERENCES PHIEULUUTRU(MaPhieuLuuTru)
);
GO

-- =====================================================================
-- 16. BẢNG THANHTOAN (ĐÃ SỬA LỖI CÚ PHÁP 'dDATETIME2' -> 'DATETIME2')
-- =====================================================================
CREATE TABLE THANHTOAN (
    MaThanhToan INT IDENTITY(1,1) CONSTRAINT PK_THANHTOAN PRIMARY KEY,
    MaHoaDon INT NOT NULL,
    PhuongThuc NVARCHAR(50) NOT NULL,
    SoTien DECIMAL(18,2) NOT NULL CONSTRAINT CK_THANHTOAN_SoTien CHECK (SoTien > 0),
    NgayThanhToan DATETIME2 CONSTRAINT DF_THANHTOAN_NgayThanhToan DEFAULT GETDATE(),
    MaGiaoDich VARCHAR(100) NULL,
    CONSTRAINT FK_THANHTOAN_HOADON FOREIGN KEY (MaHoaDon) REFERENCES HOADON(MaHoaDon)
);
GO

-- =====================================================================
-- 17. BẢNG NHATKYHOATDONG (audit log: ai làm gì, lúc nào)
-- =====================================================================
CREATE TABLE NHATKYHOATDONG (
    MaNK INT IDENTITY(1,1) CONSTRAINT PK_NHATKY PRIMARY KEY,
    MaNV INT NULL,
    ThoiGian DATETIME2 CONSTRAINT DF_NK_ThoiGian DEFAULT GETDATE(),
    HanhDong NVARCHAR(100) NOT NULL,
    ChiTiet NVARCHAR(500) NULL,
    CONSTRAINT FK_NK_NHANVIEN FOREIGN KEY (MaNV) REFERENCES NHANVIEN(MaNV)
);
GO

-- =====================================================================
-- INDEX hỗ trợ JOIN / lọc (SQL Server không tự đánh index cho khóa ngoại)
-- =====================================================================
-- Bật QUOTED_IDENTIFIER: bắt buộc để tạo được filtered index (index có WHERE)
-- khi chạy script bằng sqlcmd / SSMS.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

CREATE INDEX IX_NHANVIEN_MaChucVu        ON NHANVIEN(MaChucVu);
CREATE INDEX IX_NHANVIEN_MaQueQuan       ON NHANVIEN(MaQueQuan);
-- Unique "cho phép NULL" cho Email và CCCD: chỉ dòng có giá trị mới bị xét trùng
CREATE UNIQUE INDEX UQ_NHANVIEN_Email    ON NHANVIEN(Email) WHERE Email IS NOT NULL;
CREATE UNIQUE INDEX UQ_NHANVIEN_SoCCCD   ON NHANVIEN(SoCCCD) WHERE SoCCCD IS NOT NULL;
CREATE INDEX IX_PHONG_MaTang             ON PHONG(MaTang);
CREATE INDEX IX_PHONG_MaLoaiPhong        ON PHONG(MaLoaiPhong);
CREATE INDEX IX_PHONG_TrangThai          ON PHONG(TrangThai);
CREATE INDEX IX_DATPHONG_MaKH            ON DATPHONG(MaKH);
CREATE INDEX IX_DATPHONG_MaNV            ON DATPHONG(MaNV);
CREATE INDEX IX_DATPHONG_TrangThai       ON DATPHONG(TrangThai);
CREATE INDEX IX_CTDP_MaDatPhong          ON CHITIETDATPHONG(MaDatPhong);
CREATE INDEX IX_CTDP_MaPhong             ON CHITIETDATPHONG(MaPhong);
CREATE INDEX IX_CTDP_MaLoaiPhong         ON CHITIETDATPHONG(MaLoaiPhong);
CREATE INDEX IX_CTDP_Ngay                ON CHITIETDATPHONG(NgayNhanDuKien, NgayTraDuKien);
CREATE INDEX IX_PLT_MaPhong_TrangThai    ON PHIEULUUTRU(MaPhong, TrangThai);
CREATE INDEX IX_PLT_MaNVCheckIn          ON PHIEULUUTRU(MaNVCheckIn);
CREATE INDEX IX_KHACHLUUTRU_MaKH         ON KHACHLUUTRU(MaKH);
CREATE INDEX IX_SUDUNGDICHVU_MaPLT       ON SUDUNGDICHVU(MaPhieuLuuTru);
CREATE INDEX IX_SUDUNGDICHVU_MaDV        ON SUDUNGDICHVU(MaDV);
CREATE INDEX IX_HOADON_MaNV              ON HOADON(MaNV);
CREATE INDEX IX_HOADON_MaKM              ON HOADON(MaKM);
CREATE INDEX IX_HOADON_MaDatPhong        ON HOADON(MaDatPhong);
CREATE INDEX IX_HOADON_NgayLap           ON HOADON(NgayLap);
CREATE INDEX IX_HOADON_CHITIET_MaPLT     ON HOADON_CHITIET(MaPhieuLuuTru);
CREATE INDEX IX_THANHTOAN_MaHoaDon       ON THANHTOAN(MaHoaDon);
CREATE INDEX IX_NK_MaNV                  ON NHATKYHOATDONG(MaNV);
CREATE INDEX IX_NK_ThoiGian              ON NHATKYHOATDONG(ThoiGian);
-- SĐT/Email phải khác nhau giữa các khách (bỏ qua ô rỗng); UI đã chặn, đây là chốt chặn cuối.
CREATE UNIQUE INDEX UQ_KHACHANG_SDT      ON KHACHANG(SDT)   WHERE SDT <> '';
CREATE UNIQUE INDEX UQ_KHACHANG_Email    ON KHACHANG(Email) WHERE Email IS NOT NULL AND Email <> '';
GO

-- =====================================================================
-- TRIGGER CHỐNG TRÙNG PHÒNG
-- 1) Không cho đặt 1 phòng 2 lần trong khoảng ngày chồng lấn (booking còn hiệu lực)
-- =====================================================================
CREATE OR ALTER TRIGGER trg_CHITIETDATPHONG_ChongTrung
ON CHITIETDATPHONG
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM INSERTED i
        JOIN DATPHONG dNew ON dNew.MaDatPhong = i.MaDatPhong
        JOIN CHITIETDATPHONG ct ON ct.MaPhong = i.MaPhong AND ct.MaCTDP <> i.MaCTDP
        JOIN DATPHONG dOld ON dOld.MaDatPhong = ct.MaDatPhong
        WHERE i.MaPhong IS NOT NULL
          AND dNew.TrangThai NOT IN (N'Đã hủy', N'No-show', N'Hoàn thành')
          AND dOld.TrangThai NOT IN (N'Đã hủy', N'No-show', N'Hoàn thành')
          AND ct.NgayNhanDuKien < i.NgayTraDuKien
          AND ct.NgayTraDuKien  > i.NgayNhanDuKien
    )
    BEGIN
        RAISERROR(N'Phòng này đã được đặt trong khoảng thời gian chồng lấn. Vui lòng chọn phòng hoặc ngày khác.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END
GO

-- 2) Không cho 1 phòng có 2 phiếu lưu trú 'Đang lưu trú' cùng lúc,
--    và không nhận phòng khi buồng chưa sẵn sàng (Đang dọn / Bảo trì).
CREATE OR ALTER TRIGGER trg_PHIEULUUTRU_ChongTrung
ON PHIEULUUTRU
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM INSERTED i
        JOIN PHIEULUUTRU p ON p.MaPhong = i.MaPhong
                          AND p.MaPhieuLuuTru <> i.MaPhieuLuuTru
                          AND p.TrangThai = N'Đang lưu trú'
        WHERE i.TrangThai = N'Đang lưu trú'
    )
    OR EXISTS (
        SELECT 1
        FROM INSERTED i
        JOIN PHONG P ON P.MaPhong = i.MaPhong
        WHERE i.TrangThai = N'Đang lưu trú'
          AND P.TrangThai IN (N'Đang dọn', N'Bảo trì')
    )
    BEGIN
        RAISERROR(N'Phòng này đang có khách lưu trú hoặc chưa sẵn sàng (đang dọn / bảo trì), không thể nhận phòng.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END
GO

-- 3) Không cho số khách lưu trú vượt sức chứa tối đa của loại phòng
CREATE OR ALTER TRIGGER trg_PHIEULUUTRU_SucChua
ON PHIEULUUTRU
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM INSERTED i
        JOIN PHONG P ON P.MaPhong = i.MaPhong
        JOIN LOAIPHONG LP ON LP.MaLoaiPhong = P.MaLoaiPhong
        WHERE i.SoKhachO > LP.SoNguoiToiDa
    )
    BEGIN
        RAISERROR(N'Số khách lưu trú vượt quá sức chứa tối đa của loại phòng này.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END
GO

-- =====================================================================
-- SEED DATA (dữ liệu mẫu)
-- =====================================================================

-- Chức vụ
INSERT INTO CHUCVU (TenChucVu) VALUES
    (N'Quản lý'), (N'Lễ tân'), (N'Buồng phòng'), (N'Kế toán');
GO

-- Quê quán (63 tỉnh/thành theo danh mục hành chính)
INSERT INTO QUEQUAN (TenQueQuan) VALUES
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

-- Nhân viên (mật khẩu đã băm PBKDF2).
-- Tài khoản demo theo từng chức vụ (CHỈ dùng cho môi trường học tập, phải đổi mật khẩu khi dùng thật):
--   admin        / admin123       -> Quản lý
--   letan        / letan123       -> Lễ tân
--   buongphong   / buongphong123  -> Buồng phòng
--   ketoan       / ketoan123      -> Kế toán
DECLARE @cvQuanLy INT = (SELECT MaChucVu FROM CHUCVU WHERE TenChucVu = N'Quản lý');
DECLARE @cvLeTan  INT = (SELECT MaChucVu FROM CHUCVU WHERE TenChucVu = N'Lễ tân');
DECLARE @cvBuong  INT = (SELECT MaChucVu FROM CHUCVU WHERE TenChucVu = N'Buồng phòng');
DECLARE @cvKeToan INT = (SELECT MaChucVu FROM CHUCVU WHERE TenChucVu = N'Kế toán');

INSERT INTO NHANVIEN (HoTen, GioiTinh, NgaySinh, SDT, Email, SoCCCD, MaQueQuan, TenDangNhap, MatKhau, MaChucVu, TrangThai)
VALUES
    (N'Quản Trị Viên', N'Nam', '1990-01-01', '0900000001', 'admin@khachsan.vn', '020190012345',
     (SELECT MaQueQuan FROM QUEQUAN WHERE TenQueQuan = N'TP. Hà Nội'), 'admin',
     'PBKDF2$100000$NIJoSwWX29WAjwg2qkDKxw==$A2NM5MUgqtDtXhE1709kgSIWc19KuieO87KKgxZKXF0=', @cvQuanLy, N'Hoạt động'),
    (N'Nguyễn Thị Lễ Tân', N'Nữ', '1998-05-20', '0900000002', 'letan@khachsan.vn', '087198012346',
     (SELECT MaQueQuan FROM QUEQUAN WHERE TenQueQuan = N'TP. Hồ Chí Minh'), 'letan',
     'PBKDF2$100000$xCIpTWsQo5ffxn4vmcMbBQ==$F1YBiAIUtiY79vpjoO1yACeI9gtQnnhT0i2jvY2aG24=', @cvLeTan, N'Hoạt động'),
    (N'Trần Thị Buồng Phòng', N'Nữ', '1995-08-11', '0900000003', 'buongphong@khachsan.vn', '084195012347',
     (SELECT MaQueQuan FROM QUEQUAN WHERE TenQueQuan = N'Đồng Tháp'), 'buongphong',
     'PBKDF2$100000$4i3kPpHKbxgmoR1hRwYg6w==$RnskLJQJdtw+MYLJPAQzshw60zQuik8IccCXdA8W2Ck=', @cvBuong, N'Hoạt động'),
    (N'Lê Văn Kế Toán', N'Nam', '1988-03-02', '0900000004', 'ketoan@khachsan.vn', '037188012348',
     (SELECT MaQueQuan FROM QUEQUAN WHERE TenQueQuan = N'An Giang'), 'ketoan',
     'PBKDF2$100000$YnOrUCmehpWUv6nprawsrg==$DJ/4bB2oufy77hzprJ7sV7yihkUvaRdiJI6JHWtc/SE=', @cvKeToan, N'Hoạt động');
GO

-- Tầng
INSERT INTO TANG (TenTang) VALUES
    (N'Tầng 1'), (N'Tầng 2'), (N'Tầng 3'), (N'Tầng 4'), (N'Tầng 5');
GO

-- Loại phòng
INSERT INTO LOAIPHONG (TenLoaiPhong, SoNguoiToiDa, GiaTheoNgay, MoTa) VALUES
    (N'Standard',  2, 500000,  N'Phòng tiêu chuẩn, 1 giường đôi'),
    (N'Superior',  2, 800000,  N'Phòng cao cấp, view thành phố'),
    (N'Deluxe',    3, 1200000, N'Phòng sang trọng, diện tích lớn'),
    (N'Suite',     4, 2000000, N'Phòng suite, có phòng khách riêng');
GO

-- Phòng mẫu
DECLARE @t1 INT = (SELECT MaTang FROM TANG WHERE TenTang = N'Tầng 1');
DECLARE @t2 INT = (SELECT MaTang FROM TANG WHERE TenTang = N'Tầng 2');
DECLARE @t3 INT = (SELECT MaTang FROM TANG WHERE TenTang = N'Tầng 3');
DECLARE @lpStd INT = (SELECT MaLoaiPhong FROM LOAIPHONG WHERE TenLoaiPhong = N'Standard');
DECLARE @lpSup INT = (SELECT MaLoaiPhong FROM LOAIPHONG WHERE TenLoaiPhong = N'Superior');
DECLARE @lpDel INT = (SELECT MaLoaiPhong FROM LOAIPHONG WHERE TenLoaiPhong = N'Deluxe');
DECLARE @lpSui INT = (SELECT MaLoaiPhong FROM LOAIPHONG WHERE TenLoaiPhong = N'Suite');

INSERT INTO PHONG (SoPhong, MaTang, MaLoaiPhong, TrangThai) VALUES
    ('101', @t1, @lpStd, N'Trống'),
    ('102', @t1, @lpStd, N'Trống'),
    ('103', @t1, @lpSup, N'Trống'),
    ('201', @t2, @lpSup, N'Trống'),
    ('202', @t2, @lpDel, N'Trống'),
    ('301', @t3, @lpDel, N'Trống'),
    ('302', @t3, @lpSui, N'Trống');
GO

-- Dịch vụ
INSERT INTO DICHVU (TenDV, DonViTinh, DonGia, TrangThai) VALUES
    (N'Giặt ủi',        N'kg',     50000,  N'Hoạt động'),
    (N'Ăn sáng',        N'suất',   120000, N'Hoạt động'),
    (N'Đưa đón sân bay',N'chuyến', 350000, N'Hoạt động'),
    (N'Minibar',        N'món',    80000,  N'Hoạt động'),
    (N'Dọn phòng',      N'lần',    0,      N'Hoạt động');
GO

-- Khuyến mãi
INSERT INTO KHUYENMAI (TenKM, PhanTramGiam, NgayBatDau, NgayKetThuc, TrangThai) VALUES
    (N'Khai trương giảm 10%', 10, GETDATE(), DATEADD(DAY, 90, GETDATE()), N'Hoạt động');
GO

PRINT N'Khởi tạo database QLKS_TN3 hoàn tất.';
PRINT N'Tài khoản demo (4 chức vụ): admin/admin123, letan/letan123, buongphong/buongphong123, ketoan/ketoan123';
GO
