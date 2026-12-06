# Sổ tay sửa nhanh khi bảo vệ

Mục tiêu: cô/giao viên yêu cầu mở code sửa tại chỗ → bạn vẫn làm được trong 2 phút, không cần thuộc code.

## Kiến trúc 3 lớp (nói 1 phút nếu cô hỏi "code tổ chức thế nào?")

- **GUI/** — chỉ dựng giao diện và bắt sự kiện; câu SELECT/INSERT trong form là truy vấn đọc/hiển thị riêng của màn hình.
- **BLL/** — luật nghiệp vụ: `BillingCalculator` (giờ trả, phụ thu, giảm giá, tổng thu, làm tròn tiền), `CongNoRules` (hạn nợ, lãi phạt), `ChinhSachCoc` (tỷ lệ cọc), `AuditLog`, máy in.
- **DAL/** — `DatabaseHelper`: mở kết nối, chạy truy vấn tham số hoá.
- **Helpers/ + Security/** — tiện ích kỹ thuật: đọc số tiếng Việt, session, phân quyền, mã hoá mật khẩu.
- **UI/** — theme, màu, biểu đồ dùng chung. **Database/** — script tạo bảng + dữ liệu demo.

Cô hỏi đổi **con số/quy định** → sửa ở BLL (bảng dưới). Cô hỏi đổi **giao diện** → sửa ở GUI.

## Quy trình 3 bước (làm đúng thứ tự)

1. **Ctrl + F** trong Visual Studio, gõ đúng tên hằng số ở bảng dưới → Enter.
2. Sửa **chỉ con số**, không đổi tên biến, không xóa dòng.
3. **Ctrl + Shift + B** (build). Nếu báo 0 Error thì **F5** chạy lại và mở màn hình liên quan để chứng minh.

Câu nói khi bắt đầu: *"Em xác định chỗ sửa trước, sửa một dòng, build lại rồi chạy để cô xem kết quả."*

## Bảng "cô hỏi gì – sửa ở đâu"

| Nếu bị yêu cầu đổi | Mở file | Dòng | Sửa |
|---|---|---|---|
| Tỷ lệ cọc tối thiểu (đang 30%) | `QuanLyKhachSan/BLL/ChinhSachCoc.cs` | 7 | `TiLeToiThieu = 0.30m` |
| Số ngày được nợ trước khi tính phạt (đang 7) | `QuanLyKhachSan/BLL/CongNoRules.cs` | 7 | `SoNgayHanThanhToan = 7` |
| Lãi phạt mỗi ngày (đang 0.05%) | `QuanLyKhachSan/BLL/CongNoRules.cs` | 8 | `TyLePhatMoiNgay = 0.0005m` |
| Giờ trả phòng chuẩn (đang 12:00) | `QuanLyKhachSan/BLL/BillingCalculator.cs` | 7 | `GioTraChuan` |
| Ngưỡng quá hạn tính 100% (đang 6 giờ) | `QuanLyKhachSan/BLL/BillingCalculator.cs` | 8 | `GioNguongPhuThu = 6` |
| Màu xanh chủ đạo của app | `QuanLyKhachSan/UI/UITheme.cs` | 11 | `Primary = Color.FromArgb(...)` |
| Tài khoản demo | `QuanLyKhachSan/Database/QuanLyKhachSan.sql` | 488 | `admin/admin123`, `letan/letan123`, `ketoan/ketoan123` |

Chỉ cần nhớ 3 chỗ hay bị hỏi nhất: **cọc 30%** → `ChinhSachCoc.cs:7`, **nợ 7 ngày + phạt 0.05%** → `CongNoRules.cs:7-8`, **giờ trả 12:00** → `BillingCalculator.cs:7`.

## Nếu bị hỏi "giải thích logic" thay vì sửa

Trả lời theo nghiệp vụ, không theo code:

- **Cọc**: mọi khách cọc tối thiểu 30% tiền phòng, làm tròn lên 1.000đ; đặt cọc 0 → đơn ở trạng thái "Chờ xác nhận".
- **Công nợ**: chỉ khách công ty được nợ; hạn 7 ngày kể từ ngày lập hóa đơn; quá hạn mới tính 0.05%/ngày trên số còn lại; tiền phạt chỉ thành tiền khi thu vượt nợ gốc.
- **Quá giờ**: so với hạn trả của phiếu (mặc định 12:00 ngày trả); quá hạn dưới 6 giờ phụ thu 50% một đêm, từ 6 giờ tính thêm 1 đêm.
- **Trả phòng**: một transaction gồm lập hóa đơn + thu tiền + đổi trạng thái phòng/phiếu, có khóa `UPDLOCK` chống trả phòng 2 lần.

## Nếu bị yêu cầu thêm chức năng lớn (báo cáo, bảng mới, đổi quy trình)

Không sửa live. Nói: *"Việc này cần thêm bảng/quan hệ và sửa nhiều màn hình, em xin trình bày luồng thiết kế trước rồi sửa sau."* Rồi vẽ nhanh luồng dữ liệu ra giấy.

## Trước khi vào bảo vệ (5 phút)

- Mở sẵn solution, build 1 lần, chạy thử đăng nhập.
- Mở sẵn 3 file trong bảng trên (tab đã mở thì Ctrl+F nhanh hơn).
- **Không chạy `DemoData_QLKS.sql`** khi đang demo: file này xóa toàn bộ giao dịch để seed lại (nhật ký hoạt động thì không còn bị xóa, nhưng đơn/hóa đơn sẽ mất).
- Không xóa bảng `NHATKYHOATDONG` — đó là minh chứng nhật ký.
