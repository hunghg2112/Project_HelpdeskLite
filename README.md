# ĐỒ ÁN KẾT THÚC MÔN: HỆ THỐNG QUẢN LÝ SỰ CỐ CNTT (HELPDESKLITE)

## MỤC 1: THÔNG TIN SINH VIÊN THỰC HIỆN

| STT | Họ và tên sinh viên | Mã sinh viên | Lớp |
| :---: | :--- | :---: | :---: |
| **1** | Hoàng Gia Hưng | `24810320102` | D19QTANM1 |
| **2** | Nguyễn Vũ Nhật Minh | `24810320314` | D19QTANM1 |

---

## MỤC 2: HÌNH ẢNH KẾT QUẢ CÁC MÀN HÌNH CHỨC NĂNG

### 1. Màn hình Chính / Tổng quan hệ thống
Giao diện đăng nhập xác thực người dùng và màn hình chính tiếp nhận yêu cầu hỗ trợ kỹ thuật của hệ thống `HelpdeskLite`.

![Màn hình đăng nhập](HelpdeskLite/docs/01-dang-nhap.png)

![Màn hình chính - Gửi yêu cầu hỗ trợ](HelpdeskLite/docs/02-gui-yeu-cau.png)

---

### 2. Màn hình Quản lý Danh mục (CRUD - Thêm/Sửa/Xóa)
Chức năng quản trị danh mục **Loại sự cố** và **Tài khoản người dùng** (kèm cơ chế phân quyền động theo vai trò `Admin`, `IT`, `NhanVien`).

![Màn hình CRUD Loại sự cố](HelpdeskLite/docs/05-loai-su-co.png)

![Màn hình CRUD Tài khoản người dùng](HelpdeskLite/docs/07-tai-khoan.png)

![Phân quyền giao diện theo vai trò Nhân viên](HelpdeskLite/docs/08-phan-quyen-nv.png)

---

### 3. Màn hình Thực thi Nghiệp vụ chính (Tra cứu & Xử lý sự cố kỹ thuật)
Kỹ thuật viên IT tra cứu, lọc phiếu theo trạng thái và thực hiện cập nhật tiến độ xử lý sự cố (sử dụng `SqlTransaction` ghi đồng thời vào bảng `YeuCauHoTro` và `LichSuXuLy`).

![Màn hình Tra cứu phiếu sự cố](HelpdeskLite/docs/03-tra-cuu.png)

![Màn hình Nghiệp vụ xử lý sự cố](HelpdeskLite/docs/04-xu-ly-su-co.png)

---

### 4. Màn hình Báo cáo - Thống kê
Tổng hợp số liệu phiếu yêu cầu hỗ trợ theo trạng thái xử lý, danh mục loại sự cố và mức độ ưu tiên.

![Màn hình Thống kê báo cáo](HelpdeskLite/docs/06-thong-ke.png)

---

### 5. Minh họa An toàn Dữ liệu (Phòng chống SQL Injection / Xử lý lỗi)
Hệ thống sử dụng `SqlParameter` tại tầng truy xuất dữ liệu (`DAL`) để vô hiệu hóa chuỗi truy vấn độc hại (`' OR 1=1 --`), đảm bảo an toàn dữ liệu khi tìm kiếm.

![Minh họa Phòng chống SQL Injection](HelpdeskLite/docs/09-sql-injection.png)

---

## MỤC 3: HƯỚNG DẪN CÀI ĐẶT VÀ CHẠY DỰ ÁN

1. **Khởi tạo CSDL:** Mở file `database/SQLQuery1.sql` trong Visual Studio / SSMS, kết nối tới `(localdb)\MSSQLLocalDB` và bấm **Execute** để tạo database `HelpdeskDB` cùng dữ liệu mẫu (10 tài khoản, 10 loại sự cố, 20 phiếu yêu cầu).
2. **Chạy ứng dụng:** Mở `HelpdeskLite.sln` bằng Visual Studio, nhấn **Ctrl + Shift + B** để Build và nhấn **F5** để chạy chương trình.
3. **Tài khoản đăng nhập mẫu:**
   - **Admin:** `admin` / `123456` (Toàn quyền 6 tab)
   - **Kỹ thuật viên IT:** `it` / `123456` (4 tab nghiệp vụ & thống kê)
   - **Nhân viên:** `nv` / `123456` (2 tab gửi yêu cầu & tra cứu)