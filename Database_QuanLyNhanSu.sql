CREATE DATABASE QuanLyNhanSu;
GO
USE QuanLyNhanSu;
GO

CREATE TABLE PhongBan (
    MaPhongBan INT IDENTITY(1,1) PRIMARY KEY,
    TenPhongBan NVARCHAR(100) NOT NULL UNIQUE,
    MoTa NVARCHAR(250) NULL
);
GO

CREATE TABLE NhanVien (
    MaNhanVien INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(120) NOT NULL,
    NgaySinh DATE NULL,
    GioiTinh NVARCHAR(10) NULL,
    SoDienThoai VARCHAR(20) NULL,
    Email VARCHAR(120) NULL,
    DiaChi NVARCHAR(250) NULL,
    NgayVaoLam DATE NOT NULL DEFAULT GETDATE(),
    MaPhongBan INT NULL,
    ChucVu NVARCHAR(100) NULL,
    LuongCoBan DECIMAL(18,2) NOT NULL DEFAULT 0,
    TrangThai BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_NhanVien_PhongBan FOREIGN KEY (MaPhongBan)
        REFERENCES PhongBan(MaPhongBan)
);
GO

CREATE TABLE TaiKhoan (
    MaTaiKhoan INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau VARCHAR(100) NOT NULL,
    VaiTro NVARCHAR(20) NOT NULL CHECK (VaiTro IN (N'QuanLy', N'NhanVien')),
    MaNhanVien INT NULL,
    TrangThai BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY (MaNhanVien)
        REFERENCES NhanVien(MaNhanVien)
);
GO

CREATE TABLE ChamCong (
    MaChamCong INT IDENTITY(1,1) PRIMARY KEY,
    MaNhanVien INT NOT NULL,
    Ngay DATE NOT NULL,
    GioVao TIME NULL,
    GioRa TIME NULL,
    GhiChu NVARCHAR(250) NULL,
    CONSTRAINT FK_ChamCong_NhanVien FOREIGN KEY (MaNhanVien)
        REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT UQ_ChamCong_NhanVien_Ngay UNIQUE (MaNhanVien, Ngay)
);
GO

CREATE TABLE BangLuong (
    MaBangLuong INT IDENTITY(1,1) PRIMARY KEY,
    MaNhanVien INT NOT NULL,
    Thang INT NOT NULL,
    Nam INT NOT NULL,
    SoCong DECIMAL(5,2) NOT NULL DEFAULT 0,
    LuongCoBan DECIMAL(18,2) NOT NULL DEFAULT 0,
    PhuCap DECIMAL(18,2) NOT NULL DEFAULT 0,
    KhauTru DECIMAL(18,2) NOT NULL DEFAULT 0,
    ThucLanh AS (SoCong * LuongCoBan / 26 + PhuCap - KhauTru) PERSISTED,
    CONSTRAINT FK_BangLuong_NhanVien FOREIGN KEY (MaNhanVien)
        REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT UQ_BangLuong UNIQUE (MaNhanVien, Thang, Nam)
);
GO

INSERT INTO PhongBan(TenPhongBan, MoTa) VALUES
(N'Ban Giám đốc', N'Quản lý và điều hành'),
(N'Phòng Nhân sự', N'Quản lý nhân sự'),
(N'Phòng Kế toán', N'Quản lý tài chính');

INSERT INTO NhanVien(HoTen, GioiTinh, SoDienThoai, Email, MaPhongBan, ChucVu, LuongCoBan)
VALUES (N'Nguyễn Văn Quản Lý', N'Nam', '0900000001', 'admin@company.local', 1, N'Quản lý', 12000000),
       (N'Trần Thị Nhân Viên', N'Nữ', '0900000002', 'staff@company.local', 2, N'Nhân viên', 8000000);

INSERT INTO TaiKhoan(TenDangNhap, MatKhau, VaiTro, MaNhanVien)
VALUES ('admin', 'admin123', N'QuanLy', 1),
       ('nhanvien', 'staff123', N'NhanVien', 2);
GO
