/* ============================================================
   DỮ LIỆU MẪU DEMO - QLKS_TN3 (khách sạn Grand Luxury)
   ------------------------------------------------------------
   CÁCH DÙNG:
   1. Chạy script này NGAY TRƯỚC buổi demo (trong vòng 1-2 tiếng
      trước khi thuyết trình cho giảng viên).
   2. Mọi mốc thời gian tính tương đối theo GETDATE() lúc chạy,
      nên dữ liệu luôn "hợp lý" đúng lúc demo.
   3. Chạy bằng SSMS hoặc lệnh:
      sqlcmd -S localhost\SQLEXPRESS -C -d QLKS_TN3 -i "D:\N3K1\PTTKYC\BanThuNghiem5\DemoData_QLKS.sql" -f 65001

   NỘI DUNG DEMO (luồng đặt phòng - thanh toán - công nợ):
   - 6 phòng ĐANG Ở: 304 (quá hạn ~1h -> phụ thu 50%), 305 (quá
     hạn 9h -> 100%), 402 (đúng hạn, khách công ty, cọc 2tr),
     101 (walk-in), 202 (ở dài ngày, đúng hạn), 201 (đúng hạn).
   - ĐƠN ĐẶT PHÒNG (28 đơn) đủ mọi trạng thái:
     + Chờ xác nhận (2): 204, 102 - chưa cọc.
     + Đã xác nhận (6): 301+302 (1 đơn 2 phòng, cọc 1tr), 501
       (cọc 300k), 403 (cọc 600k), 103 (nhận 3 ngày nữa),
       206 (khách đến hôm nay, cọc 300k), đoàn 3 phòng
       104+203+205 (công ty Masan, đến sau 2 ngày, cọc 1,5tr).
     + Đã hủy (2): 104 (hủy sau hạn nhận), 105 (hủy trước ngày nhận).
     + No-show (1): 203 (khách không đến).
     + Đã nhận phòng (6): các phòng đang ở ở trên.
     + Hoàn thành (11): 9 đơn lẻ (phòng 103, 205, 105, 107, 203,
       401, 502, 404, 504) + 1 đơn gộp 2 phòng 106+401 + 1 đơn
       phòng 404 trả bằng thẻ tín dụng.
   - HÓA ĐƠN (11): 6 đã thanh toán (103 giảm 10%, 205 phụ thu
     50%, 105 phụ thu 100%, 107 phụ thu 50%, hóa đơn gộp đoàn
     giảm 18%, hóa đơn trả thẻ), 3 thanh toán 1 phần, 2 chưa
     thanh toán. 105/107 trả gần đây -> doanh thu hôm nay.
   - CÔNG NỢ (5 - TẤT CẢ ĐỀU LÀ KHÁCH CÔNG TY, đúng quy định
     chỉ doanh nghiệp mới được ghi nợ): 203 (trả 1 phần, quá hạn
     3 ngày), 401 (chưa trả, quá hạn 1 ngày), 502 (trả 1 phần,
     trong hạn), 404 (trả 1 phần, quá hạn 6 ngày),
     504 (chưa trả, trong hạn).
   - KHÁCH ĐẾN HÔM NAY: 206 (đã xác nhận, cọc 300k) -> demo
     màn Check-in ngay trong buổi báo cáo.
   - TRẠNG THÁI PHÒNG đủ 5 loại: Trống / Đã đặt / Đang ở /
     Đang dọn (105, 107 vừa trả phòng hôm nay) / Bảo trì.
   - ĐẶT NHIỀU PHÒNG: đơn 2 phòng 301+302 (sắp đến), đơn đoàn
     3 phòng 104+203+205 (công ty Masan, đến sau 2 ngày), và
     1 đơn 2 phòng đã trả + hóa đơn gộp (106+401).
   - GIA HẠN: phòng 202 đã gia hạn thêm 1 đêm (có ghi chú);
     phòng 201 còn 3 giờ là đến hạn -> demo gia hạn trực tiếp.
   - NHẬT KÝ HOẠT ĐỘNG: 10 dòng mốc thời gian gần nhất -> màn
     Dashboard có dữ liệu "hoạt động gần đây".
   ============================================================ */

USE [QLKS_TN3];
GO
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;

DECLARE @now DATETIME2 = GETDATE();
-- Các mốc cố định theo ngày (không phụ thuộc giờ chạy)
DECLARE @midnight DATETIME2 = CONVERT(DATETIME2, CAST(@now AS DATE));
DECLARE @y10 DATETIME2 = DATEADD(HOUR, 10, DATEADD(DAY, -1, @midnight));
DECLARE @y12 DATETIME2 = DATEADD(HOUR, 12, DATEADD(DAY, -1, @midnight));
DECLARE @d2ago13 DATETIME2 = DATEADD(HOUR, 13, DATEADD(DAY, -2, @midnight));
DECLARE @d2ago14 DATETIME2 = DATEADD(HOUR, 14, DATEADD(DAY, -2, @midnight));

/* ============ 1. XÓA DỮ LIỆU GIAO DỊCH CŨ ============ */
DELETE FROM THANHTOAN;
DELETE FROM HOADON_CHITIET;
DELETE FROM SUDUNGDICHVU;
DELETE FROM KHACHLUUTRU;
DELETE FROM PHIEULUUTRU;
DELETE FROM HOADON;
DELETE FROM CHITIETDATPHONG;
DELETE FROM DATPHONG;

-- Nhật ký hoạt động (NHATKYHOATDONG) KHÔNG bị xóa: đây là bằng chứng khi bảo vệ đồ án
-- và là dữ liệu kiểm toán, chạy lại seed chỉ ghi thêm dòng mới.

DBCC CHECKIDENT('THANHTOAN', RESEED, 0);
DBCC CHECKIDENT('HOADON', RESEED, 0);
DBCC CHECKIDENT('SUDUNGDICHVU', RESEED, 0);
DBCC CHECKIDENT('PHIEULUUTRU', RESEED, 0);
DBCC CHECKIDENT('CHITIETDATPHONG', RESEED, 0);
DBCC CHECKIDENT('DATPHONG', RESEED, 0);

/* ============ 1b. KHÁCH CÔNG NỢ PHẢI LÀ DOANH NGHIỆP ============
   Quy định: chỉ khách công ty có hợp đồng bảo lãnh mới được ghi nợ
   (app chặn ghi nợ khách lẻ ở màn Thanh toán). 5 hóa đơn công nợ
   trong demo đều thuộc khách doanh nghiệp:
   - HĐ 203 -> KH 12 (Công ty TNHH Du lịch Khải Hoàn)
   - HĐ 401 -> KH 13 (Tập đoàn Vingroup)
   - HĐ 502 -> KH 14 (Vietnam Airlines)
   - HĐ 404 -> KH 25 (Công ty CP Vận tải Hòa Hải)
   - HĐ 504 -> KH 26 (Công ty TNHH Xây dựng Tấn Phát) */
UPDATE KHACHANG SET LoaiKhach = N'Khách công ty',
                    TenDoanhNghiep = N'Công ty TNHH Du lịch Khải Hoàn',
                    MaSoThue = N'0316789452',
                    DiaChiDoanhNghiep = N'128 Nguyễn Huệ, Quận 1, TP.HCM'
WHERE MaKH = 12;
UPDATE KHACHANG SET LoaiKhach = N'Khách công ty',
                    TenDoanhNghiep = N'Công ty CP Vận tải Hòa Hải',
                    MaSoThue = N'0314455667',
                    DiaChiDoanhNghiep = N'45 Lê Lợi, TP. Vinh, Nghệ An'
WHERE MaKH = 25;
UPDATE KHACHANG SET LoaiKhach = N'Khách công ty',
                    TenDoanhNghiep = N'Công ty TNHH Xây dựng Tấn Phát',
                    MaSoThue = N'0109876543',
                    DiaChiDoanhNghiep = N'22 Trần Hưng Đạo, Hoàn Kiếm, Hà Nội'
WHERE MaKH = 26;

/* ============ 2. TRẠNG THÁI PHÒNG ============ */
UPDATE PHONG SET TrangThai = N'Trống';
UPDATE PHONG SET TrangThai = N'Đang ở'  WHERE MaPhong IN (1, 5, 33, 34, 18, 4);            -- 101, 202, 304, 305, 402, 201
UPDATE PHONG SET TrangThai = N'Đã đặt'  WHERE MaPhong IN (6, 7, 19, 2, 3, 31, 35, 41);     -- 301, 302, 501, 102, 103, 204, 403, 206 (khách đến hôm nay)
UPDATE PHONG SET TrangThai = N'Đang dọn' WHERE MaPhong IN (30, 39);           -- 105, 107 vừa trả phòng hôm nay
UPDATE PHONG SET TrangThai = N'Bảo trì' WHERE MaPhong IN (14, 37);            -- 303, 503

/* ============ 3. ĐƠN ĐẶT PHÒNG (DATPHONG) ============ */
DECLARE @d304 INT, @d305 INT, @d402 INT, @d101 INT, @d202 INT,
        @dFut1 INT, @dFut2 INT, @d103 INT, @d205 INT, @d105 INT,
        @d107 INT, @d203 INT, @d401 INT, @d502 INT,
        @dCC1 INT, @dCC2 INT, @dXN3 INT, @dXN4 INT, @dHuy1 INT,
        @dHuy2 INT, @dNS1 INT, @d201 INT, @d404 INT, @d504 INT, @dToday INT;

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (1, 1, DATEADD(DAY, -3, @now), 500000, N'Đã nhận phòng', N'Đặt trước qua điện thoại');
SET @d304 = SCOPE_IDENTITY();

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (2, 1, DATEADD(DAY, -2, @now), 0, N'Đã nhận phòng', NULL);
SET @d305 = SCOPE_IDENTITY();

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (3, 1, DATEADD(DAY, -4, @now), 2000000, N'Đã nhận phòng', N'Khách công ty FPT - cần xuất hóa đơn đỏ');
SET @d402 = SCOPE_IDENTITY();

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (4, 1, DATEADD(HOUR, -2, @now), 0, N'Đã nhận phòng', N'Khách lẻ nhận phòng ngay');
SET @d101 = SCOPE_IDENTITY();

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (5, 1, DATEADD(DAY, -5, @now), 0, N'Đã nhận phòng', NULL);
SET @d202 = SCOPE_IDENTITY();

-- Đơn đặt trước TƯƠNG LAI: 1 đơn 2 phòng (301 + 302)
-- (Trạng thái 'Đã xác nhận' - CK_DATPHONG_TrangThai không cho phép 'Đã đặt')
INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (6, 1, DATEADD(DAY, -1, @now), 1000000, N'Đã xác nhận', N'Đoàn khách 2 phòng, nhận phòng ngày mai');
SET @dFut1 = SCOPE_IDENTITY();

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (7, 1, DATEADD(HOUR, -6, @now), 300000, N'Đã xác nhận', N'Đặt trước 2 ngày');
SET @dFut2 = SCOPE_IDENTITY();

-- Đơn CHỜ XÁC NHẬN (chưa cọc)
INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (17, 1, DATEADD(HOUR, -3, @now), 0, N'Chờ xác nhận', N'Khách để lại SĐT, đợi xác nhận');
SET @dCC1 = SCOPE_IDENTITY();

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (18, 1, DATEADD(HOUR, -5, @now), 0, N'Chờ xác nhận', NULL);
SET @dCC2 = SCOPE_IDENTITY();

-- Đơn ĐÃ XÁC NHẬN bổ sung (có cọc)
INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (19, 1, DATEADD(DAY, -2, @now), 600000, N'Đã xác nhận', N'Đoàn nghỉ dưỡng, đã cọc');
SET @dXN3 = SCOPE_IDENTITY();

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (20, 1, DATEADD(DAY, -1, @now), 400000, N'Đã xác nhận', NULL);
SET @dXN4 = SCOPE_IDENTITY();

-- Đơn ĐÃ HỦY
INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (21, 1, DATEADD(DAY, -3, @now), 0, N'Đã hủy', N'Khách hủy do đổi lịch bay');
SET @dHuy1 = SCOPE_IDENTITY();

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (22, 1, DATEADD(DAY, -2, @now), 0, N'Đã hủy', N'Khách tìm được khách sạn khác gần hơn');
SET @dHuy2 = SCOPE_IDENTITY();

-- Đơn NO-SHOW
INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (23, 1, DATEADD(DAY, -2, @now), 0, N'No-show', N'Khách không đến, không báo trước');
SET @dNS1 = SCOPE_IDENTITY();

-- Phòng 201 đang ở (đúng hạn, có dịch vụ ăn sáng)
INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (24, 1, DATEADD(DAY, -2, @now), 0, N'Đã nhận phòng', N'Khách đoàn du lịch');
SET @d201 = SCOPE_IDENTITY();

-- Khách ĐẾN HÔM NAY (đã xác nhận + đã cọc): demo thao tác nhận phòng
INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (29, 2, DATEADD(DAY, -1, @now), 300000, N'Đã xác nhận', N'Khách đến chiều nay, đã cọc 300k');
SET @dToday = SCOPE_IDENTITY();

-- Đơn HOÀN THÀNH bổ sung (dùng cho công nợ)
INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (25, 1, DATEADD(DAY, -16, @now), 0, N'Hoàn thành', NULL);
SET @d404 = SCOPE_IDENTITY();

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (26, 1, DATEADD(DAY, -4, @now), 0, N'Hoàn thành', NULL);
SET @d504 = SCOPE_IDENTITY();

-- Các đơn đã trả phòng (lịch sử + công nợ)
INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (8, 1, DATEADD(DAY, -7, @now), 0, N'Hoàn thành', NULL);
SET @d103 = SCOPE_IDENTITY();

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (9, 1, DATEADD(DAY, -4, @now), 0, N'Hoàn thành', NULL);
SET @d205 = SCOPE_IDENTITY();

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (10, 1, DATEADD(DAY, -2, @now), 0, N'Hoàn thành', NULL);
SET @d105 = SCOPE_IDENTITY();

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (11, 1, DATEADD(DAY, -2, @now), 0, N'Hoàn thành', NULL);
SET @d107 = SCOPE_IDENTITY();

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (12, 1, DATEADD(DAY, -13, @now), 0, N'Hoàn thành', NULL);
SET @d203 = SCOPE_IDENTITY();

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (13, 1, DATEADD(DAY, -10, @now), 0, N'Hoàn thành', NULL);
SET @d401 = SCOPE_IDENTITY();

INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (14, 1, DATEADD(DAY, -6, @now), 0, N'Hoàn thành', NULL);
SET @d502 = SCOPE_IDENTITY();

/* ============ 4. CHI TIẾT ĐẶT PHÒNG (CHITIETDATPHONG) ============ */
DECLARE @c304 INT, @c305 INT, @c402 INT, @c101 INT, @c202 INT,
        @c301 INT, @c302 INT, @c501 INT, @c103 INT, @c205 INT,
        @c105 INT, @c107 INT, @c203 INT, @c401 INT, @c502 INT,
        @cCC1 INT, @cCC2 INT, @cXN3 INT, @cXN4 INT, @cHuy1 INT,
        @cHuy2 INT, @cNS1 INT, @c201 INT, @c404 INT, @c504 INT, @cToday INT;

-- 304: nhận 50h trước, hạn trả cách đây 1h -> quá hạn ~1h (phụ thu 50%)
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@d304, 3, 33, DATEADD(HOUR, -50, @now), DATEADD(HOUR, -1, @now), 1200000);
SET @c304 = SCOPE_IDENTITY();

-- 305: nhận hôm qua, hạn trả cách đây 9h -> quá hạn 9h (phụ thu 100%)
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@d305, 3, 34, DATEADD(HOUR, -(DATEPART(HOUR, @now) + 2), @now), DATEADD(HOUR, -9, @now), 1200000);
SET @c305 = SCOPE_IDENTITY();

-- 402: ở 3 đêm, hạn trả chiều nay -> đúng hạn, khách công ty
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@d402, 4, 18, DATEADD(DAY, -3, DATEADD(HOUR, -2, @now)), DATEADD(HOUR, 4, @now), 2000000);
SET @c402 = SCOPE_IDENTITY();

-- 101: walk-in sáng nay
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@d101, 1, 1, DATEADD(HOUR, -2, @now), DATEADD(HOUR, 22, @now), 500000);
SET @c101 = SCOPE_IDENTITY();

-- 202: ở dài ngày (4 đêm), hạn trả ngày mai -> đúng hạn
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@d202, 3, 5, DATEADD(DAY, -4, DATEADD(HOUR, -3, @now)), DATEADD(DAY, 1, DATEADD(HOUR, 2, @now)), 1200000);
SET @c202 = SCOPE_IDENTITY();

-- Đặt trước tương lai: 301 (Deluxe) + 302 (Suite) nhận ngày mai
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dFut1, 3, 6, DATEADD(DAY, 1, DATEADD(HOUR, 2, @now)), DATEADD(DAY, 3, DATEADD(HOUR, -2, @now)), 1200000);
SET @c301 = SCOPE_IDENTITY();

INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dFut1, 4, 7, DATEADD(DAY, 1, DATEADD(HOUR, 2, @now)), DATEADD(DAY, 3, DATEADD(HOUR, -2, @now)), 2000000);
SET @c302 = SCOPE_IDENTITY();

-- 501 đặt trước 2 ngày nữa
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dFut2, 1, 19, DATEADD(DAY, 2, DATEADD(HOUR, 1, @now)), DATEADD(DAY, 4, DATEADD(HOUR, -2, @now)), 500000);
SET @c501 = SCOPE_IDENTITY();

-- Chờ xác nhận: 204 nhận ngày kia, 102 nhận 3 ngày nữa
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dCC1, 2, 31, DATEADD(HOUR, 14, DATEADD(DAY, 2, @midnight)), DATEADD(HOUR, 12, DATEADD(DAY, 4, @midnight)), 800000);
SET @cCC1 = SCOPE_IDENTITY();

INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dCC2, 1, 2, DATEADD(HOUR, 15, DATEADD(DAY, 3, @midnight)), DATEADD(HOUR, 11, DATEADD(DAY, 4, @midnight)), 500000);
SET @cCC2 = SCOPE_IDENTITY();

-- Đã xác nhận: 403 nhận 4 ngày nữa, 103 nhận 3 ngày nữa
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dXN3, 3, 35, DATEADD(HOUR, 14, DATEADD(DAY, 4, @midnight)), DATEADD(HOUR, 12, DATEADD(DAY, 6, @midnight)), 1200000);
SET @cXN3 = SCOPE_IDENTITY();

INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dXN4, 2, 3, DATEADD(HOUR, 13, DATEADD(DAY, 3, @midnight)), DATEADD(HOUR, 11, DATEADD(DAY, 4, @midnight)), 800000);
SET @cXN4 = SCOPE_IDENTITY();

-- Đã hủy: 104 (đã qua ngày nhận), 105 (hủy trước ngày nhận)
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dHuy1, 1, 15, @y12, DATEADD(HOUR, 12, @midnight), 500000);
SET @cHuy1 = SCOPE_IDENTITY();

INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dHuy2, 1, 30, DATEADD(HOUR, 13, DATEADD(DAY, 1, @midnight)), DATEADD(HOUR, 11, DATEADD(DAY, 2, @midnight)), 500000);
SET @cHuy2 = SCOPE_IDENTITY();

-- No-show: 203 khách không đến
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dNS1, 2, 16, DATEADD(HOUR, 14, DATEADD(DAY, -1, @midnight)), DATEADD(HOUR, 12, @midnight), 800000);
SET @cNS1 = SCOPE_IDENTITY();

-- 201: ở 2 đêm, hạn trả sau 3h nữa -> đúng hạn
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@d201, 2, 4, @d2ago14, DATEADD(HOUR, 3, @now), 800000);
SET @c201 = SCOPE_IDENTITY();

-- 206: khách đến hôm nay (dự kiến +45 phút), ở 2 đêm -> phòng đang 'Đã đặt'
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dToday, 1, 41, DATEADD(MINUTE, 45, @now), DATEADD(HOUR, 12, DATEADD(DAY, 2, @midnight)), 500000);
SET @cToday = SCOPE_IDENTITY();

-- 404: ở 2 đêm Suite, trả trước hạn -> 0% (công nợ quá hạn 6 ngày)
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@d404, 4, 36, DATEADD(HOUR, 14, DATEADD(DAY, -15, @midnight)), DATEADD(HOUR, 12, DATEADD(DAY, -13, @midnight)), 2000000);
SET @c404 = SCOPE_IDENTITY();

-- 504: ở 1 đêm, trả trước hạn -> 0% (công nợ trong hạn)
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@d504, 2, 38, DATEADD(HOUR, 14, DATEADD(DAY, -4, @midnight)), DATEADD(HOUR, 13, DATEADD(DAY, -3, @midnight)), 800000);
SET @c504 = SCOPE_IDENTITY();

-- Lịch sử đã trả phòng
-- 103: 4 đêm, trả trước hạn 30 phút -> 0%
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@d103, 2, 3, DATEADD(DAY, -6, DATEADD(HOUR, -2, @now)), DATEADD(DAY, -2, DATEADD(MINUTE, 30, @now)), 800000);
SET @c103 = SCOPE_IDENTITY();

-- 205: 2 đêm, trả quá hạn 5h -> phụ thu 50%
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@d205, 2, 32, DATEADD(DAY, -3, DATEADD(HOUR, -1, @now)), DATEADD(DAY, -1, DATEADD(HOUR, -1, @now)), 800000);
SET @c205 = SCOPE_IDENTITY();

-- 105: nhận 13h hôm kia, hạn trả 12h hôm qua, trả cách đây 1h
--      -> quá hạn >= 18h (100%): 2 đêm x 500k + phụ thu 500k = 1.500.000
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@d105, 1, 30, @d2ago13, @y12, 500000);
SET @c105 = SCOPE_IDENTITY();

-- 107: nhận 10h hôm qua, hạn trả cách đây 2h, trả cách đây 30 phút -> quá 1h30 (50%)
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@d107, 5, 39, @y10, DATEADD(HOUR, -2, @now), 300000);
SET @c107 = SCOPE_IDENTITY();

-- 203: trả quá hạn 8h -> phụ thu 100% (công nợ 1 phần)
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@d203, 2, 16, DATEADD(DAY, -12, DATEADD(HOUR, -2, @now)), DATEADD(DAY, -10, DATEADD(HOUR, -2, @now)), 800000);
SET @c203 = SCOPE_IDENTITY();

-- 401: trả trước hạn -> 0% (công nợ chưa trả)
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@d401, 3, 17, DATEADD(DAY, -9, DATEADD(HOUR, -1, @now)), DATEADD(DAY, -8, DATEADD(HOUR, 2, @now)), 1200000);
SET @c401 = SCOPE_IDENTITY();

-- 502: trả trước hạn -> 0% (công nợ 1 phần, trong hạn)
INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@d502, 2, 20, DATEADD(DAY, -5, DATEADD(HOUR, -2, @now)), DATEADD(DAY, -4, DATEADD(HOUR, 4, @now)), 800000);
SET @c502 = SCOPE_IDENTITY();

/* ============ 5. PHIẾU LƯU TRÚ (PHIEULUUTRU) ============ */
DECLARE @p304 INT, @p305 INT, @p402 INT, @p101 INT, @p202 INT,
        @p103 INT, @p205 INT, @p105 INT, @p107 INT, @p203 INT,
        @p401 INT, @p502 INT, @p201 INT, @p404 INT, @p504 INT;

-- ĐANG LƯU TRÚ
INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@c304, 33, 1, DATEADD(HOUR, -50, @now), NULL, 1200000, 2, N'Đang lưu trú', 500000);
SET @p304 = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@c305, 34, 1, DATEADD(HOUR, -(DATEPART(HOUR, @now) + 2), @now), NULL, 1200000, 2, N'Đang lưu trú', 0);
SET @p305 = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@c402, 18, 1, DATEADD(DAY, -3, DATEADD(HOUR, -2, @now)), NULL, 2000000, 2, N'Đang lưu trú', 2000000);
SET @p402 = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@c101, 1, 1, DATEADD(HOUR, -2, @now), NULL, 500000, 1, N'Đang lưu trú', 0);
SET @p101 = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@c202, 5, 1, DATEADD(DAY, -4, DATEADD(HOUR, -3, @now)), NULL, 1200000, 2, N'Đang lưu trú', 0);
SET @p202 = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@c201, 4, 1, @d2ago14, NULL, 800000, 2, N'Đang lưu trú', 0);
SET @p201 = SCOPE_IDENTITY();

-- ĐÃ CHECK-OUT
INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@c103, 3, 1, 1, DATEADD(DAY, -6, DATEADD(HOUR, -2, @now)), DATEADD(DAY, -2, DATEADD(HOUR, -1, @now)), 800000, 2, N'Đã check-out', 0);
SET @p103 = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@c205, 32, 1, 1, DATEADD(DAY, -3, DATEADD(HOUR, -1, @now)), DATEADD(DAY, -1, DATEADD(HOUR, 4, @now)), 800000, 2, N'Đã check-out', 0);
SET @p205 = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@c105, 30, 1, 1, @d2ago13, DATEADD(HOUR, -1, @now), 500000, 1, N'Đã check-out', 0);
SET @p105 = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@c107, 39, 1, 1, @y10, DATEADD(MINUTE, -30, @now), 300000, 1, N'Đã check-out', 0);
SET @p107 = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@c203, 16, 1, 1, DATEADD(DAY, -12, DATEADD(HOUR, -2, @now)), DATEADD(DAY, -10, DATEADD(HOUR, 6, @now)), 800000, 2, N'Đã check-out', 0);
SET @p203 = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@c401, 17, 1, 1, DATEADD(DAY, -9, DATEADD(HOUR, -1, @now)), DATEADD(DAY, -8, DATEADD(HOUR, -1, @now)), 1200000, 1, N'Đã check-out', 0);
SET @p401 = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@c502, 20, 1, 1, DATEADD(DAY, -5, DATEADD(HOUR, -2, @now)), DATEADD(DAY, -4, DATEADD(HOUR, -2, @now)), 800000, 2, N'Đã check-out', 0);
SET @p502 = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@c404, 36, 1, 1, DATEADD(HOUR, 14, DATEADD(DAY, -15, @midnight)), DATEADD(HOUR, 10, DATEADD(DAY, -13, @midnight)), 2000000, 2, N'Đã check-out', 0);
SET @p404 = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@c504, 38, 1, 1, DATEADD(HOUR, 14, DATEADD(DAY, -4, @midnight)), DATEADD(HOUR, 12, DATEADD(DAY, -3, @midnight)), 800000, 1, N'Đã check-out', 0);
SET @p504 = SCOPE_IDENTITY();

/* ============ 6. KHÁCH LƯU TRÚ ============ */
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p304, 1, 1);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p304, 15, 0);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p305, 2, 1);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p402, 3, 1);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p101, 4, 1);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p202, 5, 1);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p202, 16, 0);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p103, 8, 1);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p205, 9, 1);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p105, 10, 1);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p107, 11, 1);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p203, 12, 1);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p401, 13, 1);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p502, 14, 1);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p201, 24, 1);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p201, 27, 0);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p404, 25, 1);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@p504, 26, 1);

/* ============ 7. SỬ DỤNG DỊCH VỤ ============ */
-- 304: ăn sáng x2 + nước suối x4
INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
VALUES (@p304, 2, 2, 120000, DATEADD(DAY, -1, DATEADD(HOUR, 7, @now)), 1);
INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
VALUES (@p304, 8, 4, 20000, DATEADD(DAY, -1, DATEADD(HOUR, 21, @now)), 1);
-- 305: spa x1
INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
VALUES (@p305, 6, 1, 400000, DATEADD(DAY, -1, DATEADD(HOUR, 2, @now)), 1);
-- 402: đưa đón sân bay x1
INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
VALUES (@p402, 3, 1, 350000, DATEADD(DAY, -3, @now), 1);
-- 101: minibar x2
INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
VALUES (@p101, 4, 2, 80000, DATEADD(HOUR, -1, @now), 1);
-- 202: giặt ủi 3kg
INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
VALUES (@p202, 1, 3, 50000, DATEADD(DAY, -1, DATEADD(HOUR, 3, @now)), 1);
-- 103: ăn sáng x2
INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
VALUES (@p103, 2, 2, 120000, DATEADD(DAY, -3, DATEADD(HOUR, 8, @now)), 1);
-- 205: nước suối x2
INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
VALUES (@p205, 8, 2, 20000, DATEADD(DAY, -2, DATEADD(HOUR, 20, @now)), 1);
-- 107: minibar x1
INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
VALUES (@p107, 4, 1, 80000, DATEADD(HOUR, -1, @now), 1);
-- 203: thuê xe máy 2 ngày
INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
VALUES (@p203, 7, 2, 150000, DATEADD(DAY, -11, DATEADD(HOUR, 2, @now)), 1);
-- 502: nước suối x1
INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
VALUES (@p502, 8, 1, 20000, DATEADD(DAY, -4, DATEADD(HOUR, -1, @now)), 1);
-- 201: ăn sáng x2
INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
VALUES (@p201, 2, 2, 120000, DATEADD(HOUR, 7, @midnight), 1);
-- 404: spa x1
INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
VALUES (@p404, 6, 1, 400000, DATEADD(HOUR, 20, DATEADD(DAY, -14, @midnight)), 1);
-- 504: nước suối x2
INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
VALUES (@p504, 8, 2, 20000, DATEADD(HOUR, 22, DATEADD(DAY, -3, @midnight)), 1);

/* ============ 8. HÓA ĐƠN + THANH TOÁN ============ */
DECLARE @h103 INT, @h205 INT, @h105 INT, @h107 INT, @h203 INT, @h401 INT, @h502 INT, @h404 INT, @h504 INT;

-- HĐ 103: 4 đêm x 800k = 3.200.000 + DV 240k, KM 10% -> giảm 344k, đã thanh toán đủ
INSERT INTO HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
VALUES (@d103, 1, 1, DATEADD(DAY, -2, DATEADD(HOUR, -1, @now)), 3200000, 240000, 344000, 0, 3096000, N'Đã thanh toán');
SET @h103 = SCOPE_IDENTITY();

-- HĐ 205: 2 đêm x 800k = 1.600.000 + phụ thu 50% (400k) + DV 40k -> 2.040.000
INSERT INTO HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
VALUES (@d205, 1, NULL, DATEADD(DAY, -1, DATEADD(HOUR, 4, @now)), 2000000, 40000, 0, 0, 2040000, N'Đã thanh toán');
SET @h205 = SCOPE_IDENTITY();

-- HĐ 105: 2 đêm x 500k = 1.000.000 + phụ thu 100% (500k) -> 1.500.000 (trả cách đây 1 giờ)
INSERT INTO HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
VALUES (@d105, 1, NULL, DATEADD(HOUR, -1, @now), 1500000, 0, 0, 0, 1500000, N'Đã thanh toán');
SET @h105 = SCOPE_IDENTITY();

-- HĐ 107: 1 đêm 300k + phụ thu 50% (150k) + minibar 80k -> 530.000 (trả cách đây 30 phút)
INSERT INTO HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
VALUES (@d107, 1, NULL, DATEADD(MINUTE, -25, @now), 450000, 80000, 0, 0, 530000, N'Đã thanh toán');
SET @h107 = SCOPE_IDENTITY();

-- HĐ 203 (CÔNG NỢ - trả 1 phần): 2 đêm x 800k = 1.600.000 + phụ thu 100% (800k) + DV 300k -> 2.700.000
INSERT INTO HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
VALUES (@d203, 1, NULL, DATEADD(DAY, -10, DATEADD(HOUR, 6, @now)), 2400000, 300000, 0, 0, 2700000, N'Thanh toán một phần');
SET @h203 = SCOPE_IDENTITY();

-- HĐ 401 (CÔNG NỢ - chưa trả): 1 đêm 1.200.000
INSERT INTO HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
VALUES (@d401, 1, NULL, DATEADD(DAY, -8, DATEADD(HOUR, -1, @now)), 1200000, 0, 0, 0, 1200000, N'Chưa thanh toán');
SET @h401 = SCOPE_IDENTITY();

-- HĐ 502 (CÔNG NỢ - trả 1 phần, trong hạn): 1 đêm 800k + nước 20k -> 820.000
INSERT INTO HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
VALUES (@d502, 1, NULL, DATEADD(DAY, -4, DATEADD(HOUR, -2, @now)), 800000, 20000, 0, 0, 820000, N'Thanh toán một phần');
SET @h502 = SCOPE_IDENTITY();

-- HĐ 404 (CÔNG NỢ - trả 1 phần, quá hạn nhiều): 2 đêm x 2tr = 4.000.000 + spa 400k
--      KM 10% (giảm 440k) -> 3.960.000, mới trả 2.000.000, còn 1.960.000
INSERT INTO HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
VALUES (@d404, 1, 1, DATEADD(HOUR, 10, DATEADD(DAY, -13, @midnight)), 4000000, 400000, 440000, 0, 3960000, N'Thanh toán một phần');
SET @h404 = SCOPE_IDENTITY();

-- HĐ 504 (CÔNG NỢ - chưa trả, trong hạn): 1 đêm 800k + nước 40k = 840.000
INSERT INTO HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
VALUES (@d504, 1, NULL, DATEADD(HOUR, 12, DATEADD(DAY, -3, @midnight)), 800000, 40000, 0, 0, 840000, N'Chưa thanh toán');
SET @h504 = SCOPE_IDENTITY();

-- Chi tiết hóa đơn
INSERT INTO HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@h103, @p103);
INSERT INTO HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@h205, @p205);
INSERT INTO HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@h105, @p105);
INSERT INTO HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@h107, @p107);
INSERT INTO HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@h203, @p203);
INSERT INTO HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@h401, @p401);
INSERT INTO HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@h502, @p502);
INSERT INTO HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@h404, @p404);
INSERT INTO HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@h504, @p504);

-- Thanh toán
INSERT INTO THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan, MaGiaoDich)
VALUES (@h103, N'Chuyển khoản', 3096000, DATEADD(DAY, -2, @now), N'CK20261101');
INSERT INTO THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan, MaGiaoDich)
VALUES (@h205, N'Tiền mặt', 2040000, DATEADD(DAY, -1, DATEADD(HOUR, 5, @now)), NULL);
INSERT INTO THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan, MaGiaoDich)
VALUES (@h105, N'Tiền mặt', 1500000, DATEADD(MINUTE, -45, @now), NULL);
INSERT INTO THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan, MaGiaoDich)
VALUES (@h107, N'Thẻ tín dụng', 530000, DATEADD(MINUTE, -20, @now), NULL);
-- 203: mới trả 1.200.000, còn 1.500.000
INSERT INTO THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan, MaGiaoDich)
VALUES (@h203, N'Chuyển khoản', 1200000, DATEADD(DAY, -9, @now), N'CK20261102');
-- 502: mới trả 500.000, còn 320.000
INSERT INTO THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan, MaGiaoDich)
VALUES (@h502, N'Tiền mặt', 500000, DATEADD(DAY, -4, DATEADD(HOUR, -1, @now)), NULL);
-- 404: mới trả 2.000.000, còn 1.960.000
INSERT INTO THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan, MaGiaoDich)
VALUES (@h404, N'Chuyển khoản', 2000000, DATEADD(HOUR, 9, DATEADD(DAY, -12, @midnight)), N'CK20261028');

/* ============ 8b. BỔ SUNG: ĐOÀN NHIỀU PHÒNG + GIA HẠN ============ */
DECLARE @dGrp3 INT, @dGrpDone INT, @dCard INT,
        @cGrp3a INT, @cGrp3b INT, @cGrp3c INT,
        @cGrpDoneA INT, @cGrpDoneB INT, @cCard INT,
        @pGrpDoneA INT, @pGrpDoneB INT, @pCard INT,
        @hGrpDone INT, @hCard INT;

-- (1) Đoàn 3 phòng công ty Masan, đến sau 2 ngày (demo đặt nhiều phòng)
INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (18, 2, DATEADD(DAY, -1, @now), 1500000, N'Đã xác nhận', N'Đoàn 3 phòng công ty Masan, nhận phòng sau 2 ngày');
SET @dGrp3 = SCOPE_IDENTITY();

INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dGrp3, 1, 15, DATEADD(HOUR, 15, DATEADD(DAY, 2, @midnight)), DATEADD(HOUR, 12, DATEADD(DAY, 4, @midnight)), 500000);
SET @cGrp3a = SCOPE_IDENTITY();

INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dGrp3, 2, 16, DATEADD(HOUR, 15, DATEADD(DAY, 2, @midnight)), DATEADD(HOUR, 12, DATEADD(DAY, 4, @midnight)), 800000);
SET @cGrp3b = SCOPE_IDENTITY();

INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dGrp3, 2, 32, DATEADD(HOUR, 15, DATEADD(DAY, 2, @midnight)), DATEADD(HOUR, 12, DATEADD(DAY, 4, @midnight)), 800000);
SET @cGrp3c = SCOPE_IDENTITY();

UPDATE PHONG SET TrangThai = N'Đã đặt' WHERE MaPhong IN (15, 16, 32);

-- (2) Đoàn 2 phòng công ty đã trả, xuất 1 hóa đơn gộp (demo gộp hóa đơn)
INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (16, 1, DATEADD(DAY, -6, @now), 0, N'Hoàn thành', N'Đoàn 2 phòng công ty FPT Software, xuất 1 hóa đơn gộp');
SET @dGrpDone = SCOPE_IDENTITY();

INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dGrpDone, 1, 40, DATEADD(HOUR, 14, DATEADD(DAY, -5, @midnight)), DATEADD(HOUR, 12, DATEADD(DAY, -3, @midnight)), 500000);
SET @cGrpDoneA = SCOPE_IDENTITY();

INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dGrpDone, 3, 17, DATEADD(HOUR, 14, DATEADD(DAY, -5, @midnight)), DATEADD(HOUR, 12, DATEADD(DAY, -3, @midnight)), 1200000);
SET @cGrpDoneB = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@cGrpDoneA, 40, 1, 1, DATEADD(HOUR, 14, DATEADD(DAY, -5, @midnight)), DATEADD(HOUR, 12, DATEADD(DAY, -3, @midnight)), 500000, 1, N'Đã check-out', 0);
SET @pGrpDoneA = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@cGrpDoneB, 17, 1, 1, DATEADD(HOUR, 14, DATEADD(DAY, -5, @midnight)), DATEADD(HOUR, 12, DATEADD(DAY, -3, @midnight)), 1200000, 1, N'Đã check-out', 0);
SET @pGrpDoneB = SCOPE_IDENTITY();

INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@pGrpDoneA, 16, 1);
INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@pGrpDoneB, 17, 1);

INSERT INTO SUDUNGDICHVU (MaPhieuLuuTru, MaDV, SoLuong, DonGia, ThoiGian, MaNV)
VALUES (@pGrpDoneA, 2, 4, 120000, DATEADD(HOUR, 7, DATEADD(DAY, -4, @midnight)), 3);

-- Hóa đơn gộp: 2 đêm x (500k + 1,2tr) = 3,4tr + DV 480k, KM doanh nghiệp 18%
INSERT INTO HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
VALUES (@dGrpDone, 4, 8, DATEADD(HOUR, 12, DATEADD(MINUTE, 30, DATEADD(DAY, -3, @midnight))), 3400000, 480000, 698400, 0, 3181600, N'Đã thanh toán');
SET @hGrpDone = SCOPE_IDENTITY();

INSERT INTO HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@hGrpDone, @pGrpDoneA);
INSERT INTO HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@hGrpDone, @pGrpDoneB);

INSERT INTO THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan, MaGiaoDich)
VALUES (@hGrpDone, N'Chuyển khoản', 1500000, DATEADD(HOUR, 16, DATEADD(DAY, -4, @midnight)), N'CK-DOAN-FPT-01');
INSERT INTO THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan, MaGiaoDich)
VALUES (@hGrpDone, N'Chuyển khoản', 1681600, DATEADD(HOUR, 12, DATEADD(MINUTE, 30, DATEADD(DAY, -3, @midnight))), N'CK-DOAN-FPT-02');

-- (3) Khách lẻ ở 1 đêm, thanh toán thẻ (đa dạng phương thức)
INSERT INTO DATPHONG (MaKH, MaNV, NgayDat, TienCoc, TrangThai, GhiChu)
VALUES (20, 2, DATEADD(DAY, -2, @now), 0, N'Hoàn thành', NULL);
SET @dCard = SCOPE_IDENTITY();

INSERT INTO CHITIETDATPHONG (MaDatPhong, MaLoaiPhong, MaPhong, NgayNhanDuKien, NgayTraDuKien, DonGiaDat)
VALUES (@dCard, 4, 36, DATEADD(HOUR, 15, DATEADD(DAY, -2, @midnight)), DATEADD(HOUR, 11, DATEADD(DAY, -1, @midnight)), 2000000);
SET @cCard = SCOPE_IDENTITY();

INSERT INTO PHIEULUUTRU (MaCTDP, MaPhong, MaNVCheckIn, MaNVCheckOut, NgayCheckIn, NgayCheckOut, DonGiaThucTe, SoKhachO, TrangThai, TienCoc)
VALUES (@cCard, 36, 2, 2, DATEADD(HOUR, 15, DATEADD(DAY, -2, @midnight)), DATEADD(HOUR, 11, DATEADD(DAY, -1, @midnight)), 2000000, 1, N'Đã check-out', 0);
SET @pCard = SCOPE_IDENTITY();

INSERT INTO KHACHLUUTRU (MaPhieuLuuTru, MaKH, LaNguoiDaiDien) VALUES (@pCard, 20, 1);

INSERT INTO HOADON (MaDatPhong, MaNV, MaKM, NgayLap, TongTienPhong, TongTienDV, TienGiam, TienCocKtn, TongThanhToan, TrangThai)
VALUES (@dCard, 2, NULL, DATEADD(HOUR, 11, DATEADD(MINUTE, 10, DATEADD(DAY, -1, @midnight))), 2000000, 0, 0, 0, 2000000, N'Đã thanh toán');
SET @hCard = SCOPE_IDENTITY();

INSERT INTO HOADON_CHITIET (MaHoaDon, MaPhieuLuuTru) VALUES (@hCard, @pCard);

INSERT INTO THANHTOAN (MaHoaDon, PhuongThuc, SoTien, NgayThanhToan, MaGiaoDich)
VALUES (@hCard, N'Thẻ tín dụng', 2000000, DATEADD(HOUR, 11, DATEADD(MINUTE, 10, DATEADD(DAY, -1, @midnight))), N'POS-404-01');

-- (4) Gia hạn: phòng 202 đã được duyệt thêm 1 đêm
--     (ghi chú trên đơn đúng định dạng màn "Gia hạn phòng" của app)
DECLARE @traCu202 DATETIME2 = (SELECT NgayTraDuKien FROM CHITIETDATPHONG WHERE MaCTDP = @c202);
UPDATE DATPHONG
SET GhiChu = ISNULL(GhiChu, N'') + CHAR(13) + CHAR(10) +
    N'[Gia hạn lúc ' + CONVERT(CHAR(10), DATEADD(MINUTE, -110, @now), 103) + N' ' +
    LEFT(CONVERT(CHAR(8), DATEADD(MINUTE, -110, @now), 108), 5) + N'] Phòng 202 gia hạn đến ' +
    CONVERT(CHAR(10), DATEADD(DAY, 1, @traCu202), 103) + N' ' +
    LEFT(CONVERT(CHAR(8), DATEADD(DAY, 1, @traCu202), 108), 5) + N' (cũ: ' +
    CONVERT(CHAR(10), @traCu202, 103) + N' ' + LEFT(CONVERT(CHAR(8), @traCu202, 108), 5) + N')'
WHERE MaDatPhong = @d202;
UPDATE CHITIETDATPHONG SET NgayTraDuKien = DATEADD(DAY, 1, NgayTraDuKien) WHERE MaCTDP = @c202;

/* ============ 9. NHẬT KÝ HOẠT ĐỘNG (Dashboard) ============ */
INSERT INTO NHATKYHOATDONG (MaNV, ThoiGian, HanhDong, ChiTiet) VALUES
(1, DATEADD(MINUTE, -150, @now), N'Đăng nhập',       N'Tài khoản admin đăng nhập thành công (Quản lý).'),
(2, DATEADD(MINUTE, -120, @now), N'Nhận phòng',      N'Khách Lê Minh Trung nhận phòng 101 (đơn đặt trước).'),
(2, DATEADD(MINUTE, -110, @now), N'Gia hạn phòng',
    N'Phòng 202 (Đơn #' + CONVERT(VARCHAR(10), @d202) + N', Phiếu #' + CONVERT(VARCHAR(10), @p202) +
    N') được gia hạn từ ' + CONVERT(CHAR(10), @traCu202, 103) + N' ' + LEFT(CONVERT(CHAR(8), @traCu202, 108), 5) +
    N' đến ' + CONVERT(CHAR(10), DATEADD(DAY, 1, @traCu202), 103) + N' ' + LEFT(CONVERT(CHAR(8), DATEADD(DAY, 1, @traCu202), 108), 5)),
(3, DATEADD(MINUTE, -95,  @now), N'Sử dụng dịch vụ', N'Phòng 202 dùng giặt ủi 3kg.'),
(1, DATEADD(MINUTE, -85,  @now), N'Đặt phòng',       N'Tạo đơn đoàn 3 phòng (104, 203, 205) cho Công ty Masan, nhận phòng sau 2 ngày.'),
(2, DATEADD(MINUTE, -70,  @now), N'Đặt phòng',       N'Tạo đơn đặt phòng 206 cho khách đến chiều nay.'),
(4, DATEADD(MINUTE, -45,  @now), N'Thanh toán',      N'Thu tiền mặt 1.500.000 đ cho hóa đơn phòng 105.'),
(4, DATEADD(MINUTE, -20,  @now), N'Thanh toán',      N'Thu thẻ tín dụng 530.000 đ cho hóa đơn phòng 107.'),
(3, DATEADD(MINUTE, -15,  @now), N'Cập nhật phòng',  N'Phòng 105, 107 chuyển sang Đang dọn sau khi trả phòng.'),
(1, DATEADD(MINUTE, -5,   @now), N'Đăng nhập',       N'Tài khoản admin đăng nhập thành công (Quản lý).');

PRINT N'>>> Da nap du lieu demo xong. Cac muc gio deu neo theo GETDATE() luc chay script.';
GO
