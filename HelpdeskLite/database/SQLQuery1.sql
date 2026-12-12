CREATE DATABASE HelpdeskDB;
GO
USE HelpdeskDB;
GO

-- 1. Bảng Người dùng
CREATE TABLE NguoiDung (
    MaND INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    TenDangNhap VARCHAR(50) UNIQUE NOT NULL,
    MatKhau VARCHAR(100) NOT NULL,
    VaiTro NVARCHAR(20) NOT NULL -- 'Admin', 'IT', 'NhanVien'
);

-- 2. Bảng Loại sự cố
CREATE TABLE LoaiSuCo (
    MaLoai INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL
);

-- 3. Bảng Phiếu yêu cầu hỗ trợ
CREATE TABLE YeuCauHoTro (
    MaTicket INT IDENTITY(1,1) PRIMARY KEY,
    TieuDe NVARCHAR(200) NOT NULL,
    MoTa NVARCHAR(500),
    MaLoai INT FOREIGN KEY REFERENCES LoaiSuCo(MaLoai),
    NguoiGuiID INT FOREIGN KEY REFERENCES NguoiDung(MaND),
    MucDoUuTien NVARCHAR(20), -- 'Cao', 'Trung bình', 'Thấp'
    TrangThai NVARCHAR(30),   -- 'Mới tiếp nhận', 'Đang xử lý', 'Hoàn thành'
    NgayTao DATETIME DEFAULT GETDATE()
);

-- 4. Bảng Lịch sử xử lý (Dùng để chứng minh SqlTransaction thao tác 2 bảng)
CREATE TABLE LichSuXuLy (
    MaLog INT IDENTITY(1,1) PRIMARY KEY,
    MaTicket INT FOREIGN KEY REFERENCES YeuCauHoTro(MaTicket),
    NoiDung NVARCHAR(200),
    ThoiGian DATETIME DEFAULT GETDATE()
);
GO

-- =========================================================================
-- DỮ LIỆU MẪU BÁO CÁO (10 TÀI KHOẢN - 10 LOẠI SỰ CỐ - 20 YÊU CẦU HỖ TRỢ)
-- =========================================================================

-- 1. Thêm 10 Tài khoản người dùng 
INSERT INTO NguoiDung (HoTen, TenDangNhap, MatKhau, VaiTro) VALUES
(N'Hoàng Gia Hưng', 'admin', '123456', N'Admin'),
(N'Nguyễn Minh Tuấn', 'it', '123456', N'IT'),
(N'Trần Thu Hà', 'nv', '123456', N'NhanVien'),
(N'Lê Quốc Bảo', 'it_bao', '123456', N'IT'),
(N'Phạm Thùy Linh', 'linhpt', '123456', N'NhanVien'),
(N'Đỗ Đức Anh', 'anhdd', '123456', N'NhanVien'),
(N'Vũ Ngọc Mai', 'maivn', '123456', N'NhanVien'),
(N'Bùi Thanh Tùng', 'tungbt', '123456', N'NhanVien'),
(N'Đặng Phương Thảo', 'thaodp', '123456', N'NhanVien'),
(N'Nguyễn Vũ Nhật Minh', 'minhnvn', '123456', N'Admin');
GO

-- 2. Thêm 10 Loại sự cố thực tế trong doanh nghiệp
INSERT INTO LoaiSuCo (TenLoai) VALUES
(N'Sự cố Mạng / Internet'),
(N'Lỗi Phần cứng (Máy tính, Máy in)'),
(N'Lỗi Phần mềm / Cài đặt'),
(N'Cảnh báo Bảo mật / Virus'),
(N'Tài khoản & Phân quyền truy cập'),
(N'Hệ thống Email & Lịch họp'),
(N'Phần mềm Kế toán / ERP / CRM'),
(N'Thiết bị Hội nghị & Máy chiếu'),
(N'Sao lưu & Khôi phục dữ liệu'),
(N'Yêu cầu Cấp phát thiết bị mới');
GO

-- 3. Thêm 20 Phiếu yêu cầu hỗ trợ đa dạng người gửi, mức độ ưu tiên và trạng thái
INSERT INTO YeuCauHoTro (TieuDe, MoTa, MaLoai, NguoiGuiID, MucDoUuTien, TrangThai, NgayTao) VALUES
(N'Mất kết nối mạng LAN phòng kế toán', N'Toàn bộ dãy bàn kế toán không vào được mạng nội bộ từ 8h sáng', 1, 3, N'Cao', N'Hoàn thành', DATEADD(DAY, -10, GETDATE())),
(N'Cài đặt phần mềm diệt virus Kaspersky', N'Máy tính mới nhận chưa có bản quyền phần mềm bảo vệ', 4, 5, N'Trung bình', N'Hoàn thành', DATEADD(DAY, -9, GETDATE())),
(N'Máy in tầng 2 bị kẹt giấy liên tục', N'In hợp đồng bị kẹt ở khay giấy chính và báo đèn đỏ', 2, 6, N'Cao', N'Hoàn thành', DATEADD(DAY, -8, GETDATE())),
(N'Cấp quyền truy cập thư mục dùng chung', N'Cần quyền đọc/ghi folder Dự án Q4 trên File Server', 5, 7, N'Trung bình', N'Hoàn thành', DATEADD(DAY, -8, GETDATE())),
(N'Không gửi được email đính kèm file lớn', N'Báo lỗi vượt quá dung lượng 25MB khi gửi báo cáo cho khách hàng', 6, 8, N'Thấp', N'Hoàn thành', DATEADD(DAY, -7, GETDATE())),
(N'Lỗi không đăng nhập được phần mềm MISA', N'Báo sai mật khẩu hoặc mất kết nối máy chủ dữ liệu kế toán', 7, 3, N'Cao', N'Hoàn thành', DATEADD(DAY, -6, GETDATE())),
(N'Cài đặt bộ Office 365 và Unikey', N'Cài mới bộ công cụ văn phòng cho nhân sự thử việc', 3, 9, N'Thấp', N'Hoàn thành', DATEADD(DAY, -6, GETDATE())),
(N'Khôi phục file Excel báo cáo bị xóa nhầm', N'Nhờ IT khôi phục bản backup ngày hôm qua trên ổ mạng', 9, 5, N'Cao', N'Hoàn thành', DATEADD(DAY, -5, GETDATE())),
(N'Wifi khu vực phòng họp A chập chờn', N'Sóng yếu và tự ngắt kết nối khi họp trực tuyến', 1, 6, N'Trung bình', N'Đang xử lý', DATEADD(DAY, -4, GETDATE())),
(N'Màn hình máy tính bị nhấp nháy sọc ngang', N'Màn hình Dell 24 inch bị chớp liên tục khi mở nhiều tab', 2, 7, N'Trung bình', N'Đang xử lý', DATEADD(DAY, -4, GETDATE())),
(N'Cảnh báo truy cập lạ từ IP nước ngoài', N'Hệ thống firewall cảnh báo đăng nhập bất thường vào tài khoản VPN', 4, 2, N'Cao', N'Đang xử lý', DATEADD(DAY, -3, GETDATE())),
(N'Quên mật khẩu tài khoản ERP nội bộ', N'Nhập sai quá 5 lần nên tài khoản bị khóa tạm thời', 5, 8, N'Cao', N'Đang xử lý', DATEADD(DAY, -3, GETDATE())),
(N'Cập nhật phiên bản mới cho phần mềm CRM', N'Nâng cấp lên bản v4.2 để đồng bộ dữ liệu khách hàng', 7, 4, N'Trung bình', N'Đang xử lý', DATEADD(DAY, -2, GETDATE())),
(N'Máy chiếu phòng họp lớn không nhận tín hiệu HDMI', N'Cắm cáp laptop nhưng màn chiếu chỉ báo No Signal', 8, 9, N'Cao', N'Đang xử lý', DATEADD(DAY, -2, GETDATE())),
(N'Cấp phát thêm chuột không dây và bàn phím', N'Chuột cũ bị liệt nút trái, đề nghị cấp mới để làm việc', 10, 3, N'Thấp', N'Mới tiếp nhận', DATEADD(DAY, -1, GETDATE())),
(N'Không đồng bộ được lịch họp trên Outlook', N'Lịch mời họp từ trưởng phòng không hiển thị thông báo', 6, 5, N'Trung bình', N'Mới tiếp nhận', DATEADD(DAY, -1, GETDATE())),
(N'Máy tính chạy chậm và đầy ổ đĩa C', N'Khởi động mất hơn 5 phút, cần dọn rác hoặc nâng cấp RAM', 2, 6, N'Thấp', N'Mới tiếp nhận', DATEADD(HOUR, -18, GETDATE())),
(N'Cài đặt phần mềm Adobe Photoshop & Illustrator', N'Phục vụ thiết kế ấn phẩm truyền thông nội bộ', 3, 7, N'Trung bình', N'Mới tiếp nhận', DATEADD(HOUR, -10, GETDATE())),
(N'Thiết lập sao lưu tự động dữ liệu phòng nhân sự', N'Cấu hình backup định kỳ hàng tuần lên NAS công ty', 9, 8, N'Trung bình', N'Mới tiếp nhận', DATEADD(HOUR, -5, GETDATE())),
(N'Đề xuất cấp laptop mới cho nhân viên mới', N'Chuẩn bị sẵn máy cấu hình văn phòng trước ngày nhận việc thứ Hai', 10, 1, N'Cao', N'Mới tiếp nhận', DATEADD(HOUR, -2, GETDATE()));
GO

-- 4. Thêm Lịch sử xử lý tương ứng cho toàn bộ 20 phiếu
INSERT INTO LichSuXuLy (MaTicket, NoiDung, ThoiGian)
SELECT MaTicket, N'Tạo yêu cầu hỗ trợ mới', NgayTao FROM YeuCauHoTro;

INSERT INTO LichSuXuLy (MaTicket, NoiDung, ThoiGian)
SELECT MaTicket, N'Đổi trạng thái thành: Đang xử lý', DATEADD(HOUR, 2, NgayTao)
FROM YeuCauHoTro WHERE TrangThai IN (N'Đang xử lý', N'Hoàn thành');

INSERT INTO LichSuXuLy (MaTicket, NoiDung, ThoiGian)
SELECT MaTicket, N'Đổi trạng thái thành: Hoàn thành', DATEADD(HOUR, 5, NgayTao)
FROM YeuCauHoTro WHERE TrangThai = N'Hoàn thành';
GO