DECLARE @cvLeTan INT = (SELECT MaChucVu FROM CHUCVU WHERE TenChucVu = N'Lễ tân');
DECLARE @cvBuong INT = (SELECT MaChucVu FROM CHUCVU WHERE TenChucVu = N'Buồng phòng');
DECLARE @cvKeToan INT = (SELECT MaChucVu FROM CHUCVU WHERE TenChucVu = N'Kế toán');

UPDATE NHANVIEN SET MatKhau = 'PBKDF2$100000$xCIpTWsQo5ffxn4vmcMbBQ==$F1YBiAIUtiY79vpjoO1yACeI9gtQnnhT0i2jvY2aG24='
WHERE TenDangNhap = 'letan';

INSERT INTO NHANVIEN (HoTen, GioiTinh, NgaySinh, SDT, Email, TenDangNhap, MatKhau, MaChucVu, TrangThai)
VALUES
 (N'Trần Thị Buồng Phòng', N'Nữ', '1995-08-11', '0900000003', 'buongphong@khachsan.vn', 'buongphong',
  'PBKDF2$100000$4i3kPpHKbxgmoR1hRwYg6w==$RnskLJQJdtw+MYLJPAQzshw60zQuik8IccCXdA8W2Ck=', @cvBuong, N'Hoạt động'),
 (N'Lê Văn Kế Toán', N'Nam', '1988-03-02', '0900000004', 'ketoan@khachsan.vn', 'ketoan',
  'PBKDF2$100000$YnOrUCmehpWUv6nprawsrg==$DJ/4bB2oufy77hzprJ7sV7yihkUvaRdiJI6JHWtc/SE=', @cvKeToan, N'Hoạt động');