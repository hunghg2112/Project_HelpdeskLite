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

-- Dữ liệu mẫu
INSERT INTO NguoiDung (HoTen, TenDangNhap, MatKhau, VaiTro) VALUES
(N'Hoàng Gia Hưng', 'admin', '123456', N'Admin'),
(N'Nguyễn Minh Tuấn', 'it', '123456', N'IT'),
(N'Trần Thu Hà', 'nv', '123456', N'NhanVien');

INSERT INTO LoaiSuCo (TenLoai) VALUES
(N'Sự cố Mạng / Internet'),
(N'Lỗi Phần cứng (Máy tính, Máy in)'),
(N'Lỗi Phần mềm / Cài đặt'),
(N'Cảnh báo Bảo mật / Virus');

INSERT INTO YeuCauHoTro (TieuDe, MoTa, MaLoai, NguoiGuiID, MucDoUuTien, TrangThai) VALUES
(N'Mất kết nối mạng LAN phòng kế toán', N'Không vào được mạng nội bộ từ sáng', 1, 3, N'Cao', N'Mới tiếp nhận'),
(N'Cài đặt phần mềm diệt virus', N'Máy mới nhận chưa có phần mềm bảo vệ', 4, 3, N'Trung bình', N'Đang xử lý');