# ĐỒ ÁN PHÂN TÍCH THIẾT KẾ YÊU CẦU — HỆ THỐNG QUẢN LÝ KHÁCH SẠN

> Tài liệu mô tả yêu cầu & thiết kế cho hệ thống **Quản lý Khách sạn (C# WinForms + SQL Server)**.
> Sơ đồ viết bằng **Mermaid** (dán vào https://mermaid.live hoặc VS Code / GitHub để render).

---

## 1. Tổng quan hệ thống

| Mục | Nội dung |
|---|---|
| Tên | Hệ thống Quản lý Khách sạn (Grand Luxury Hotel) |
| Nền tảng | .NET 10, Windows Forms, Guna UI2 |
| CSDL | SQL Server (`QLKS_TN3`), 18 bảng |
| Truy cập | Ứng dụng desktop, đăng nhập bằng tài khoản nhân viên |
| Vai trò (chức vụ) | Quản lý, Lễ tân, Buồng phòng, Kế toán |

### Các phân chức năng chính
1. **Quản lý đặt phòng**: tạo/sửa/hủy đơn, nhận phòng (check-in), No-show, thanh toán gộp theo booking.
2. **Quản lý phòng & sơ đồ phòng**: trạng thái phòng (Trống / Đã đặt / Đang ở / Đang dọn / Bảo trì), luồng buồng phòng.
3. **Quản lý loại phòng (danh mục)**: khai báo tên loại, sức chứa, đơn giá/đêm, mô tả; theo dõi số phòng và đơn đang tham chiếu từng loại.
4. **Khách hàng**: hồ sơ khách (CCCD/hộ chiếu duy nhất) theo dạng danh sách có nút thao tác trên đầu; thêm/sửa/xem chi tiết trên một form riêng (chi tiết hiện thêm số đơn đặt phòng, lượt lưu trú, lần ở gần nhất, tổng đã thanh toán); khách đã có giao dịch thì chỉ sửa, không xóa.
5. **Dịch vụ & sử dụng dịch vụ**: danh mục dịch vụ (tên, đơn vị tính, đơn giá, trạng thái Hoạt động / Ngưng cung cấp) theo dạng danh sách có nút thao tác trên đầu; thêm/sửa/xem chi tiết trên một form riêng (chi tiết hiện lượt sử dụng, tổng doanh thu, lần dùng gần nhất); dịch vụ đã có lượt dùng thì không xóa được mà chuyển sang **Ngưng cung cấp**. Màn **sử dụng dịch vụ** cũng theo dạng danh sách nút thao tác trên đầu: lọc theo phòng đang ở + ô tìm kiếm, tổng tiền hiện ngay trên thanh công cụ; một form riêng chạy 3 chế độ ghi nhận / sửa / chi tiết — ghi nhận chỉ chọn phòng đang có khách lưu trú và dịch vụ đang hoạt động, đơn giá chốt tại thời điểm ghi; sửa chỉ được số lượng.
6. **Thanh toán & công nợ**: hóa đơn (đơn lẻ hoặc gộp nhiều phòng), thanh toán một phần, theo dõi công nợ. Màn **tra cứu hóa đơn** lọc theo khoảng ngày + trạng thái, **số hóa đơn hiển thị đánh lại theo từng ngày** (hóa đơn đầu tiên trong ngày là #1, sang ngày mới reset về #1 — cùng số nhưng khác ngày thì phân biệt bằng ngày lập); nút **Chi tiết** mở một **form riêng chỉ-xem** đầy đủ thông tin hóa đơn (thông tin chung, các khoản tiền, bảng kê phòng/dịch vụ/phụ thu, lịch sử thanh toán) — hóa đơn đã xuất là dữ liệu đã chốt, không sửa được.
7. **Thống kê & báo cáo**: doanh thu theo kỳ (chi tiết hóa đơn / tổng hợp theo ngày - tuần - tháng) kèm so sánh với kỳ trước và **xuất CSV**; báo cáo nâng cao: công suất phòng, doanh thu theo loại phòng/dịch vụ/tháng, phân biệt "ghi nhận" và "đã thu".
8. **Quản lý nhân viên**: hồ sơ cá nhân (ngày sinh, quê quán theo danh mục tỉnh/thành, số CCCD), liên hệ (SĐT, email), tài khoản đăng nhập; xem chi tiết toàn bộ hồ sơ + số liệu nghiệp vụ đã ghi nhận; nhân viên nghỉ thì **ngưng hoạt động** (giữ hồ sơ, mất quyền đăng nhập) chứ không xóa.
9. **Nhật ký hệ thống (audit)**: xem theo **từng ngày** (ô ngày tháng năm + nút ◀ "Ngày trước" / ▶ "Ngày sau" / "Hôm nay"), mũi tên tự nhảy tới ngày gần nhất **có dữ liệu** và tự tắt khi hết lịch sử hai phía; bộ lọc ngày dùng khoảng `[00:00, 00:00 hôm sau)` nên chạy được trên index `IX_NK_ThoiGian`.
10. **Phân quyền** theo chức vụ.

---

## 2. Sơ đồ Use-Case (Bài toán chức năng)

```mermaid
graph LR
  QL[Quản lý]
  LT[Lễ tân]
  BP[Buồng phòng]
  KT[Kế toán]

  subgraph Hệ thống Quản lý Khách sạn
    UC1(Đăng nhập / Đăng xuất)
    UC2(Quản lý đặt phòng)
    UC3(Nhận phòng Check-in)
    UC4(Đánh dấu No-show)
    UC5(Hủy đặt phòng)
    UC6(Thanh toán & trả phòng)
    UC7(Thanh toán gộp theo booking)
    UC8(Quản lý dịch vụ)
    UC9(Ghi nhận sử dụng dịch vụ)
    UC10(Quản lý phòng)
    UC11(Đánh dấu dọn xong / Bảo trì)
    UC12(Quản lý khách hàng)
    UC13(Quản lý nhân viên)
    UC14(Thống kê doanh thu)
    UC15(Tra cứu hóa đơn)
    UC16(Thu công nợ)
    UC17(Xem nhật ký hệ thống)
    UC18(Quản lý loại phòng)
    UC19(Xem chi tiết hồ sơ nhân viên)
    UC20(Ngưng / Kích hoạt nhân viên)
  end

  QL --- UC1
  LT --- UC1
  BP --- UC1
  KT --- UC1

  LT --- UC2
  LT --- UC3
  LT --- UC4
  LT --- UC5
  LT --- UC6
  LT --- UC7
  LT --- UC9
  LT --- UC12
  LT --- UC8

  BP --- UC10
  BP --- UC11

  KT --- UC6
  KT --- UC14
  KT --- UC15
  KT --- UC16
  KT --- UC12

  QL --- UC13
  QL --- UC19
  QL --- UC20
  QL --- UC14
  QL --- UC15
  QL --- UC17
  QL --- UC18
  QL --- UC2
  QL --- UC3
  QL --- UC6
  QL --- UC10
  QL --- UC11
  QL --- UC12
```

Quan hệ `<<include>>` tiêu biểu:
- *Nhận phòng Check-in* → *kiểm tra sức chứa phòng* (bắt buộc).
- *Thanh toán* → *tính tiền phòng (kèm phụ thu quá giờ)* và *trừ tiền cọc*.
- *Hủy đặt phòng / No-show* → *giải phóng phòng đã giữ*.

---

## 3. Sơ đồ luồng dữ liệu (DFD)

### 3.1 Bối cảnh (Context — mức 0)

```mermaid
graph LR
  LE [Lễ tân]
  BP [Buồng phòng]
  KT [Kế toán]
  QL [Quản lý]
  HT((Hệ thống Quản lý Khách sạn))

  LE -->|đặt phòng, check-in, DV, thanh toán| HT
  HT -->|xác nhận, hóa đơn, cảnh báo trùng| LE
  BP -->|cập nhật dọn phòng / bảo trì| HT
  HT -->|danh sách phòng cần dọn| BP
  KT -->|thu công nợ, xem báo cáo| HT
  HT -->|báo cáo doanh thu, công suất| KT
  QL -->|quản lý nhân viên, xem nhật ký| HT
  HT -->|thống kê, nhật ký thao tác| QL
```

### 3.2 Mức 1 (phân rã chức năng)

```mermaid
graph TB
  LE [Lễ tân]
  KT [Kế toán]

  P1((1.0 Quản lý đặt phòng))
  P2((2.0 Check-in / trả phòng))
  P3((3.0 Quản lý dịch vụ))
  P4((4.0 Thanh toán & công nợ))
  P5((5.0 Thống kê & báo cáo))
  P6((6.0 Quản trị hệ thống))

  D1[(D1 Khách hàng)]
  D2[(D2 Phòng / Loại phòng)]
  D3[(D3 Đặt phòng / Chi tiết)]
  D4[(D4 Phiếu lưu trú)]
  D5[(D5 Dịch vụ / Sử dụng)]
  D6[(D6 Hóa đơn / Thanh toán)]
  D7[(D7 Nhân viên / Chức vụ)]
  D8[(D8 Nhật ký thao tác)]

  LE -->|thông tin đặt phòng| P1
  P1 -->|đơn + chi tiết| D3
  P1 -->|giữ phòng Đã đặt| D2
  D1 --> P1
  D2 -->|kiểm tra trống/trùng| P1

  LE -->|yêu cầu nhận phòng| P2
  P2 -->|kiểm tra sức chứa| D2
  P2 -->|tạo phiếu lưu trú| D4
  P2 -->|cập nhật Đang ở| D2

  LE -->|ghi nhận dùng DV| P3
  D5 --> P3
  P3 -->|cộng tiền DV vào phiếu| D4

  LE -->|thanh toán| P4
  KT -->|thu công nợ| P4
  D4 -->|tiền phòng + DV| P4
  D6 --> P4
  P4 -->|lập hóa đơn, ghi nhận trả tiền| D6
  P4 -->|trả phòng Đang dọn| D2

  KT --> P5
  D6 --> P5
  D4 --> P5
  P5 -->|báo cáo doanh thu, công suất| KT

  QL((Quản lý)) -->|đăng nhập, phân quyền| P6
  QL -->|khai báo loại phòng, sức chứa, đơn giá| P6
  P6 -->|quản lý NV| D7
  P6 -->|ghi/nhật ký| D8
  P6 -->|danh mục loại phòng + đơn giá| D2
  D7 -->|xác thực| P6
```

---

## 4. Sơ đồ thực thể - liên kết (ERD)

```mermaid
erDiagram
  CHUCVU ||--o{ NHANVIEN : "phụ trách"
  QUEQUAN ||--o{ NHANVIEN : "sinh sống/quê"
  NHANVIEN ||--o{ DATPHONG : "lập"
  NHANVIEN ||--o{ PHIEULUUTRU : "checkin/checkout"
  NHANVIEN ||--o{ HOADON : "lập"
  NHANVIEN ||--o{ SUDUNGDICHVU : "ghi nhận"
  NHANVIEN ||--o{ NHATKYHOATDONG : "thao tác"

  KHACHANG ||--o{ DATPHONG : "đặt"
  KHACHANG ||--o{ KHACHLUUTRU : "ở"

  TANG ||--o{ PHONG : "chứa"
  LOAIPHONG ||--o{ PHONG : "thuộc loại"
  LOAIPHONG ||--o{ CHITIETDATPHONG : "đặt theo loại"

  DATPHONG ||--|{ CHITIETDATPHONG : "gồm"
  PHONG ||--o| CHITIETDATPHONG : "gán phòng"
  CHITIETDATPHONG ||--o| PHIEULUUTRU : "phát sinh"
  PHONG ||--o{ PHIEULUUTRU : "lưu trú"

  PHIEULUUTRU ||--o{ KHACHLUUTRU : "có khách"
  KHACHANG ||--o{ KHACHLUUTRU : "là"
  PHIEULUUTRU ||--o{ SUDUNGDICHVU : "dùng"
  DICHVU ||--o{ SUDUNGDICHVU : "được dùng"

  DATPHONG ||--o{ HOADON : "gộp hóa đơn"
  KHUYENMAI ||--o{ HOADON : "giảm giá"
  HOADON ||--|{ HOADON_CHITIET : "gồm"
  PHIEULUUTRU ||--o| HOADON_CHITIET : "thuộc HĐ"
  HOADON ||--o{ THANHTOAN : "thanh toán"
```

Ghi chú thiết kế:
- **HOADON ↔ PHIEULUUTRU** là **nhiều-nhiều** (một booking nhiều phòng → một hóa đơn), giải quyết bằng bảng nối **HOADON_CHITIET** (`UNIQUE MaPhieuLuuTru` → mỗi phiếu chỉ thuộc 1 hóa đơn).
- **Snapshot giá**: `CHITIETDATPHONG.DonGiaDat`, `PHIEULUUTRU.DonGiaThucTe`, `SUDUNGDICHVU.DonGia` lưu giá **tại thời điểm phát sinh** → không bị ảnh hưởng khi bảng giá thay đổi.
- **Đặt phòng trước theo loại**: `CHITIETDATPHONG.MaPhong` có thể NULL, gán phòng cụ thể khi check-in.

---

## 5. Sơ đồ tuần tự (Sequence) cho các luồng chính

### 5.1 Đặt phòng trước (giữ phòng)

```mermaid
sequenceDiagram
  participant LT as Lễ tân
  participant HT as Hệ thống
  participant DB as CSDL
  LT->>HT: Nhập KH + loại phòng + ngày + cọc
  HT->>DB: INSERT DATPHONG (Trạng thái 'Chờ xác nhận')
  HT->>DB: INSERT CHITIETDATPHONG (gán MaPhong nếu chọn cụ thể)
  DB->>DB: Trigger chống trùng phòng theo khoảng ngày
  HT->>DB: UPDATE PHONG = 'Đã đặt' (từ 'Trống')
  HT-->>LT: Xác nhận đặt phòng thành công
```

### 5.2 Check-in (nhận phòng)

```mermaid
sequenceDiagram
  participant LT as Lễ tân
  participant HT as Hệ thống
  participant DB as CSDL
  LT->>HT: Chọn đơn 'Chờ xác nhận' + nhập số khách
  HT->>DB: Đọc SoNguoiToiDa của loại phòng
  alt Số khách > sức chứa
    HT-->>LT: Cảnh báo từ chối
  else Hợp lệ
    HT->>DB: BEGIN TRAN
    HT->>DB: INSERT PHIEULUUTRU ('Đang lưu trú', DonGiaThucTe, SoKhachO)
    HT->>DB: INSERT KHACHLUUTRU (đại diện)
    HT->>DB: UPDATE PHONG = 'Đang ở'
    HT->>DB: UPDATE DATPHONG = 'Đã nhận phòng'
    HT->>DB: COMMIT + ghi NHATKYHOATDONG
    HT-->>LT: Check-in thành công
  end
```

### 5.3 Thanh toán & trả phòng (có phụ thu quá giờ)

```mermaid
sequenceDiagram
  participant NV as Lễ tân/Kế toán
  participant HT as Hệ thống
  participant DB as CSDL
  NV->>HT: Chọn phòng, chọn KM/phương thức, số tiền trả
  HT->>HT: Tính tiền = số đêm*đơn giá + phụ thu quá giờ + DV - giảm giá - cọc
  HT-->>NV: Hiển thị bảng kê chi tiết
  NV->>HT: Xác nhận thanh toán
  HT->>DB: BEGIN TRAN
  HT->>DB: INSERT HOADON (MaDatPhong nếu booking, Trạng thái theo số thu)
  HT->>DB: INSERT HOADON_CHITIET (liên kết phiếu lưu trú)
  HT->>DB: INSERT THANHTOAN (nếu số thu > 0)
  HT->>DB: UPDATE PHIEULUUTRU = 'Đã check-out'
  HT->>DB: UPDATE PHONG = 'Đang dọn'
  HT->>DB: COMMIT + ghi NHATKYHOATDONG
  HT-->>NV: Thông báo (kèm số còn nợ nếu thu một phần)
```

### 5.4 Thu công nợ

```mermaid
sequenceDiagram
  participant KT as Kế toán
  participant HT as Hệ thống
  participant DB as CSDL
  KT->>HT: Mở Quản lý công nợ (HĐ Chưa/Một phần)
  KT->>HT: Nhập số tiền thu + phương thức
  HT->>DB: BEGIN TRAN
  HT->>DB: INSERT THANHTOAN
  HT->>DB: UPDATE HOADON.TrangThai (so SUM(THANHTOAN) với TongThanhToan)
  HT->>DB: COMMIT + ghi NHATKYHOATDONG
  HT-->>KT: Đã thu & cập nhật hóa đơn
```

### 5.5 Thêm / ngưng hoạt động nhân viên

```mermaid
sequenceDiagram
  participant QL as Quản lý
  participant HT as Hệ thống
  participant DB as CSDL
  QL->>HT: Mở Quản lý nhân viên, bấm "Thêm nhân viên"
  HT->>DB: Nạp CHUCVU + QUEQUAN (gõ tên tỉnh để lọc)
  QL->>HT: Nhập hồ sơ, chọn quê quán trong danh sách, đặt mật khẩu
  HT->>HT: Kiểm tra đủ 18 tuổi, CCCD 12 số, định dạng email
  HT->>DB: SELECT ... WHERE SDT/Email/CCCD/TenDangNhap = @gt (kiểm tra trùng)
  HT->>DB: INSERT NHANVIEN (MatKhau = PBKDF2) + lấy MaNV
  HT->>DB: INSERT NHATKYHOATDONG
  HT-->>QL: Báo đã tạo và tải lại danh sách

  QL->>HT: Chọn nhân viên, bấm "Ngưng hoạt động"
  HT->>DB: Đọc lại trạng thái + số đơn/hóa đơn đã lập
  alt Trạng thái đã đổi bởi thao tác khác hoặc là chính mình
    HT-->>QL: Từ chối, giải thích lý do
  else Hợp lệ
    HT->>DB: UPDATE NHANVIEN SET TrangThai WHERE MaNV AND TrangThai = giá trị cũ
    HT->>DB: INSERT NHATKYHOATDONG
    HT-->>QL: Đã ngưng hoạt động (hồ sơ vẫn còn, không đăng nhập được)
  end
```

---

## 6. Quy tắc nghiệp vụ (Business Rules)
| # | Quy tắc | Nơi thực thi |
|---|---|---|
| BR1 | Một phòng không thể có 2 booking trùng khoảng ngày còn hiệu lực | Trigger `trg_CHITIETDATPHONG_ChongTrung` |
| BR2 | Một phòng không thể có 2 phiếu 'Đang lưu trú'; không nhận phòng khi buồng 'Đang dọn'/'Bảo trì' | Trigger `trg_PHIEULUUTRU_ChongTrung` |
| BR3 | Số khách lưu trú ≤ `SoNguoiToiDa` của loại phòng | App (check-in) + Trigger `trg_PHIEULUUTRU_SucChua` |
| BR4 | Vòng đời phòng: Trống → Đã đặt → Đang ở → Đang dọn → Trống; Bảo trì ngoài luồng bán | App + ràng buộc CHECK trạng thái |
| BR5 | Không hủy/No-show đơn đã 'Đã nhận phòng'; No-show chỉ khi quá giờ nhận dự kiến | App |
| BR6 | Hủy đơn / No-show → giải phóng phòng 'Đã đặt' về 'Trống' | App (transaction) |
| BR7 | Tiền phòng = số đêm × đơn giá (tối thiểu 1 đêm) + phụ thu quá giờ (12h–18h: 50%, ≥18h: 100%) | `BillingCalculator` |
| BR8 | Khuyến mãi chỉ áp dụng khi đang hoạt động và trong khoảng ngày | Query nạp combo KM |
| BR9 | Tổng thanh toán = tiền phòng + dịch vụ − giảm giá − cọc khấu trừ (≥ 0) | App |
| BR10 | Thu một phần → trạng thái 'Thanh toán một phần'; thu đủ → 'Đã thanh toán' | App + tính SUM(THANHTOAN) |
| BR11 | Mỗi phiếu lưu trú chỉ thuộc đúng MỘT hóa đơn | `HOADON_CHITIET.UNIQUE(MaPhieuLuuTru)` |
| BR12 | Mật khẩu lưu dạng băm PBKDF2, không lưu plaintext | `PasswordHasher` |
| BR13 | Mọi thao tác nhiều bảng chạy trong MỘT transaction | `DatabaseHelper.ExecuteInTransaction` |
| BR14 | Phân quyền theo chức vụ, mặc định từ chối (deny-by-default) | `QuyenHan` |
| BR15 | Ghi nhật ký các thao tác nhạy cảm | `AuditLog` → `NHATKYHOATDONG` |
| BR16 | Lối tắt (nút Dashboard, menu chuột sơ đồ phòng) cũng phải kiểm quyền, không là đường vòng qua menu đã ẩn | `FrmMain.CoQuyen()` |
| BR17 | Các cột UNIQUE (số phòng, CCCD, email, tên đăng nhập, SĐT, tên dịch vụ) phải kiểm tra trùng trước khi ghi; ghi thất bại phải báo lỗi, không báo "thành công" | `ModuleHelper.TrungGiaTri()`, `ModuleHelper.Ghi()` |
| BR18 | Không ghi đè trạng thái buồng bằng thao tác cũ: UPDATE luôn kèm điều kiện trạng thái cũ, 0 dòng bị ảnh hưởng nghĩa là màn hình đã lỗi thời → báo và tải lại | `FrmMain.DoiTrangThaiPhong()` |
| BR19 | Một phiếu lưu trú chỉ được lập hóa đơn MỘT lần: khóa dòng và chặn khi phiếu không còn 'Đang lưu trú' | Transaction trả phòng (`FrmMain.Payment.cs`) |
| BR20 | Tiền thu công nợ không được vượt số còn nợ THỰC TẾ tại thời điểm thu (đọc lại trong transaction, có UPDLOCK/HOLDLOCK) | `FrmCongNo.BtnThu_Click` |
| BR21 | Lỗi cơ sở dữ liệu hiển thị bằng tiếng Việt; lỗi bất ngờ không được làm sập ứng dụng | `ModuleHelper.MoLoi()`, `Program.XuLyLoi()` |
| BR22 | Loại phòng có `SoNguoiToiDa > 0`, `GiaTheoNgay >= 0`, tên UNIQUE; đơn giá sửa chỉ ảnh hưởng phiếu lập sau (giá đã chốt trong `CHITIETDATPHONG`/`PHIEULUUTRU`) | CHECK + UNIQUE `UQ_LOAIPHONG_TenLoaiPhong`, màn hình Loại phòng |
| BR23 | Loại phòng còn phòng hoặc phiếu đặt phòng tham chiếu thì KHÔNG xóa được; màn hình phải kiểm tra và giải thích trước khi gửi lệnh DELETE | `FrmMain.BtnLoaiPhongXoa_Click` + FK `FK_PHONG_LOAIPHONG` |
| BR24 | Nhân viên phải đủ 18 tuổi (và không quá 100 tuổi) mới được nhập vào hệ thống; CCCD nếu có thì đúng 12 chữ số | `FrmNhanVien.NgaySinhHopLe()`, CHECK `CK_NHANVIEN_SoCCCD` |
| BR25 | Email và CCCD cho phép để trống nhưng KHÔNG được trùng giữa các nhân viên; UNIQUE thường coi NULL = NULL nên dùng filtered index | `UQ_NHANVIEN_Email`, `UQ_NHANVIEN_SoCCCD` (`WHERE ... IS NOT NULL`) |
| BR26 | Quê quán lấy từ danh mục `QUEQUAN` (63 tỉnh/thành), form gõ tới đâu lọc tới đó; giá trị ngoài danh mục bị từ chối để không phá danh mục | `FrmNhanVien` (AutoComplete), FK `FK_NHANVIEN_QUEQUAN` |
| BR27 | Nhân viên KHÔNG xóa được (dữ liệu nghiệp vụ đã tham chiếu); chỉ 'Ngưng hoạt động' là mất quyền đăng nhập, hồ sơ và số liệu nghiệp vụ còn nguyên để tra cứu | `FrmMain.BtnNhanVienTrangThai_Click`, `NHANVIEN.TrangThai` |
| BR28 | Không cho nhân viên đang đăng nhập tự ngưng hoạt động / tự đổi trạng thái của chính mình (tự khóa hệ thống) | `FrmMain.BtnNhanVienTrangThai_Click`, `FrmNhanVien` (khóa combo Trạng thái) |
| BR29 | Tiền cọc của đơn đặt phòng là **pool chung** cho cả đơn (nhiều phòng), không phải của từng phòng: mỗi hóa đơn chỉ được trừ phần cọc **chưa bị** các hóa đơn cùng đơn khấu trừ; giá trị này phải đọc lại trong transaction có khóa để không trừ hai lần khi thanh toán song song | `FrmMain.Payment.cs LayTienCocConLai()` (UPDLOCK/HOLDLOCK + đối chiếu trước khi ghi `HOADON`), `FrmMain.Booking.cs` (thanh toán gộp) |
| BR30 | Check-in nhanh (walk-in) có "Tiền đặt cọc trước": phải là số không âm, được lưu vào `PHIEULUUTRU.TienCoc` và được trừ khi lập hóa đơn trả phòng | `FrmCheckIn` + cột `PHIEULUUTRU.TienCoc` (script `Database/Update4_PhieuLuuTru_TienCoc.sql`) |
| BR31 | Xóa vĩnh viễn đơn đặt phòng phải **giải phóng** các phòng còn ở trạng thái 'Đã đặt' của đơn đó về 'Trống' rồi mới xóa; đơn đã có phiếu lưu trú thì không xóa được (báo rõ lý do, không để FK báo lỗi) | `FrmMain.BtnBookingDelete_Click` (một transaction: UPDATE `PHONG` → DELETE `DATPHONG`) + FK `FK_PLT_CTDP` |
| BR32 | Tiền hiển thị và tiền ghi CSDL được làm tròn **về đồng chẵn** (0 chữ số thập phân, 0.5 làm tròn lên) tại mọi bước trung gian, để `Tổng thanh toán` khớp đúng với tổng các lần thu và hóa đơn không treo ở trạng thái 'Thanh toán một phần' mãi mãi | `FrmMain.Payment.cs LamTronTien()` (`MidpointRounding.AwayFromZero`) |
| BR33 | Hóa đơn `Tổng thanh toán <= 0` (khách đã cọc đủ / miễn toàn bộ) là **Đã thanh toán**, không phải 'Chưa thanh toán'; chỉ có hóa đơn 'Đã hủy' bị loại khỏi báo cáo doanh thu, hóa đơn thu một phần vẫn được thống kê kèm cột 'Đã thu' / 'Còn phải thu' | `FrmMain.Payment.cs` (trạng thái HD), `FrmMain.Statistics.cs LapDanhSachHoaDonDoanhThu()` |
| BR34 | CCCD/hộ chiếu và email của khách hàng là duy nhất; khách còn đơn đặt phòng hoặc lượt lưu trú thì **không xóa được** (giữ lịch sử tra cứu) — app đếm và báo rõ số tham chiếu trước khi gửi lệnh DELETE | `FrmKhachHang.BtnLuu_Click` (`ModuleHelper.TrungGiaTri`), `FrmMain.BtnKhachHangXoa_Click` + FK `FK_DATPHONG_KHACHANG`, `FK_KLT_KHACHANG` |
| BR35 | Dịch vụ đã có lượt sử dụng thì **không xóa được** (đơn giá đã chốt nằm trong `SUDUNGDICHVU`, xóa đi là mất căn cứ tính tiền hóa đơn); muốn ngừng bán thì đổi `TrangThai` sang **'Ngưng cung cấp'** — dịch vụ biến mất khỏi màn ghi nhận sử dụng nhưng lịch sử vẫn còn; đơn giá mới chỉ áp dụng cho các lượt dùng sau | `FrmMain.BtnDichVuXoa_Click`, `FrmDichVu.BtnLuu_Click`, FK `FK_SDDV_DICHVU`, `FrmSuDungDichVu` (combo chỉ nạp dịch vụ `TrangThai = N'Hoạt động'`) |
| BR36 | Lượt sử dụng dịch vụ chỉ sửa được **số lượng** (muốn đổi phòng/dịch vụ phải xóa lượt rồi ghi nhận lại); đơn giá **được chốt tại thời điểm ghi** nên đổi bảng giá sau này không ảnh hưởng lượt cũ; mọi thao tác ghi/sửa/xóa chỉ áp dụng cho phiếu `Đang lưu trú` — câu lệnh gửi kèm điều kiện trạng thái nên nếu phòng vừa được trả/thanh toán ở máy khác thì lệnh không tác động gì (0 dòng) và app báo lại | `FrmSuDungDichVu.BtnLuu_Click` (INSERT `CROSS APPLY` chọn phiếu đang lưu trú mới nhất; UPDATE `OUTPUT` kèm `P.TrangThai = N'Đang lưu trú'`), `FrmMain.BtnSuDungXoa_Click` (DELETE `OUTPUT` kèm điều kiện) |
| BR37 | **Số hóa đơn hiển thị được đánh lại theo từng ngày**: hóa đơn đầu tiên trong ngày là #1, các hóa đơn sau trong cùng ngày tăng dần #2, #3…; sang ngày mới (theo `NgayLap`) tự reset về #1 — cùng số #1 nhưng khác ngày được phân biệt bằng ngày lập. Số này tính bằng đếm số hóa đơn **cùng ngày** có `MaHoaDon <= MaHoaDon` hiện tại nên chỉ phụ thuộc dữ liệu gốc, **không đổi theo bộ lọc đang xem**; `MaHoaDon` (IDENTITY) vẫn là khóa kỹ thuật ẩn dùng cho in ấn / xem chi tiết / lịch sử thanh toán | `FrmMain.Invoices.cs`, `FrmChiTietHoaDon.cs`, `InvoicePrinter.cs`, `FrmMain.Statistics.cs` (danh sách chi tiết hóa đơn), `FrmMain.Dashboard.cs`, `FrmCongNo.cs` (cột `[Số HĐ]` + ẩn `MaHoaDon`) |
| BR38 | **Hóa đơn đã xuất là dữ liệu đã chốt — chỉ xem, không sửa**: màn tra cứu và form Chi tiết hóa đơn không có thao tác sửa/xóa hóa đơn (form chi tiết chỉ có Đóng / In hóa đơn); số tiền, bảng kê và lịch sử thanh toán chỉ đọc từ CSDL để đối chiếu | `FrmChiTietHoaDon` (form chỉ-xem), `FrmMain.Invoices.cs` |
| BR39 | **Đăng xuất là quay lại màn đăng nhập, không thoát ứng dụng**: bấm "Đăng xuất" (xác nhận Yes) ghi nhật ký rồi đặt cờ `Session.DangXuat`, đóng form chính và `Program.cs` mở lại màn đăng nhập; chỉ khi người dùng đóng màn đăng nhập hoặc đóng form chính bằng nút X mới thoát hẳn. Ô mật khẩu ở màn đăng nhập có nút ẩn/hiện (mặc định ẩn) | `Program.cs` (vòng lặp đăng nhập → form chính), `Session.DangXuat`, `FrmMain.cs` (nút Đăng xuất), `FrmLogin.Designer.cs` + `FrmLogin.cs` (nút ẩn/hiện mật khẩu) |
| BR40 | **Quên mật khẩu: tự đặt lại bằng tên đăng nhập + số CCCD đã đăng ký** — người dùng mở form "Quên mật khẩu" từ màn đăng nhập; hệ thống chỉ chấp nhận khi tìm thấy nhân viên đang 'Hoạt động' có số CCCD khớp đúng hồ sơ (tài khoản chưa có CCCD thì từ chối, hướng dẫn liên hệ quản lý); mật khẩu mới tối thiểu 6 ký tự, nhập lại phải khớp, lưu dạng hash PBKDF2 (không lưu plaintext); mọi lần đặt lại (kể cả thất bại do sai CCCD) đều ghi `NHATKYHOATDONG` | `FrmQuenMatKhau.DatLaiMatKhau`, `FrmLogin.cs` (link "Quên mật khẩu?"), `PasswordHasher`, `AuditLog` |

---

## 7. Ma trận phân quyền

| Chức năng | Quản lý | Lễ tân | Buồng phòng | Kế toán |
|---|:--:|:--:|:--:|:--:|
| Tổng quan | ✔ | ✔ | ✔ | ✔ |
| Sơ đồ phòng | ✔ | ✔ | ✔ | |
| Quản lý đặt phòng | ✔ | ✔ | | |
| Quản lý phòng | ✔ | ✔ | ✔ | |
| Loại phòng (danh mục, đơn giá) | ✔ | | | |
| Khách hàng | ✔ | ✔ | | ✔ |
| Dịch vụ | ✔ | ✔ | | |
| Sử dụng dịch vụ | ✔ | ✔ | | |
| Thanh toán & Hóa đơn | ✔ | ✔ | | ✔ |
| Tra cứu hóa đơn | ✔ | ✔ | | ✔ |
| Thống kê doanh thu | ✔ | | | ✔ |
| Quản lý nhân viên | ✔ | | | |
| Nhật ký hệ thống | ✔ | | | |

---

## 8. Bảng dữ liệu (18 bảng)

| Bảng | Vai trò |
|---|---|
| CHUCVU | Danh mục chức vụ |
| QUEQUAN | Danh mục 63 tỉnh/thành cho hồ sơ nhân viên |
| NHANVIEN | Nhân viên + tài khoản (mật khẩu băm), quê quán, CCCD, email, trạng thái |
| TANG / LOAIPHONG / PHONG | Cơ sở lưu trú, trạng thái phòng |
| KHACHANG | Hồ sơ khách hàng |
| KHUYENMAI | Chương trình giảm giá |
| DATPHONG / CHITIETDATPHONG | Đơn đặt + chi tiết theo phòng/loại |
| PHIEULUUTRU / KHACHLUUTRU | Phiếu lưu trú (kèm `TienCoc` cho check-in nhanh, `DonGiaThucTe` đã chốt) + khách ở |
| DICHVU / SUDUNGDICHVU | Dịch vụ + lượt sử dụng |
| HOADON / HOADON_CHITIET | Hóa đơn (đơn hoặc gộp) + liên kết phiếu |
| THANHTOAN | Các lần thu tiền theo hóa đơn |
| NHATKYHOATDONG | Nhật ký thao tác (audit) |

Số bảng giữ nguyên 18. Những lần nâng cấp thêm cột/ràng buộc được ghi thành script tăng dần trong `Database/` và **phải chạy theo thứ tự** trên nền `Database/QuanLyKhachSan.sql`: `Update1.sql`, `Update2_NhanVien.sql`, `Update3_Phong_DanhSoTheoTang.sql`, `Update4_PhieuLuuTru_TienCoc.sql` (thêm `PHIEULUUTRU.TienCoc` + CHECK `CK_PLT_TienCoc` theo BR30). Mỗi script đều kiểm tra `COL_LENGTH`/`OBJECT_ID` trước khi thêm nên chạy lại không gây lỗi; `Update3` và `Update4` còn chặn nếu đang nối nhầm sang database khác.

---

## 9. Yêu cầu phi chức năng

- **Toàn vẹn dữ liệu**: transaction + trigger + ràng buộc CHECK/UNIQUE/FK.
- **Bảo mật**: băm mật khẩu PBKDF2 (100.000 vòng), so sánh thời gian không đổi; phân quyền theo chức vụ; connection string ngoài hóa qua `appsettings.json`.
- **Truy vết**: nhật ký ai/lúc nào/thao tác gì.
- **Khả năng bảo trì**: tách `BillingCalculator`, `QuyenHan`, `AuditLog`, `DatabaseHelper`.
- **Yêu cầu môi trường CSDL**: `STRING_AGG` cần SQL Server 2017+; script `Database/QuanLyKhachSan.sql` chạy idempotent (DROP + tạo lại).