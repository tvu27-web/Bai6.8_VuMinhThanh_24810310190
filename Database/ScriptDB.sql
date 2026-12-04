-- =====================================================================
-- BÀI TẬP 6.8: HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ
-- Cơ sở dữ liệu: BilliardsDB (SQL Server / LocalDB)
-- Sinh viên: Vũ Minh Thành - 24810310190
-- =====================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'BilliardsDB')
BEGIN
    CREATE DATABASE BilliardsDB;
END
GO

USE BilliardsDB;
GO

-- Xóa bảng cũ nếu chạy lại script (theo đúng thứ tự khóa ngoại)
IF OBJECT_ID('dbo.ChiTietHoaDon', 'U') IS NOT NULL DROP TABLE dbo.ChiTietHoaDon;
IF OBJECT_ID('dbo.HoaDon', 'U') IS NOT NULL DROP TABLE dbo.HoaDon;
IF OBJECT_ID('dbo.MenuDichVu', 'U') IS NOT NULL DROP TABLE dbo.MenuDichVu;
IF OBJECT_ID('dbo.BanBida', 'U') IS NOT NULL DROP TABLE dbo.BanBida;
GO

-- 1.1. Bảng BanBida (Danh sách bàn chơi)
CREATE TABLE dbo.BanBida (
    MaBan       INT IDENTITY(1,1) PRIMARY KEY,
    TenBan      NVARCHAR(50)   NOT NULL,
    LoaiBan     NVARCHAR(30)   NOT NULL, -- Pool (Lỗ), Carom (Phăng), Snooker
    GiaTheoGio  DECIMAL(18,2)  NOT NULL CHECK (GiaTheoGio >= 0),
    TrangThai   NVARCHAR(20)   NOT NULL DEFAULT N'Trống'
                CHECK (TrangThai IN (N'Trống', N'Đang chơi', N'Bảo trì'))
);
GO

-- 1.2. Bảng MenuDichVu (Đồ ăn, nước uống, phụ kiện)
CREATE TABLE dbo.MenuDichVu (
    MaDV    INT IDENTITY(1,1) PRIMARY KEY,
    TenDV   NVARCHAR(100)  NOT NULL,
    LoaiDV  NVARCHAR(30)   NOT NULL, -- Đồ uống, Đồ ăn, Phụ kiện
    DonGia  DECIMAL(18,2)  NOT NULL CHECK (DonGia >= 0),
    TonKho  INT            NOT NULL DEFAULT 0 CHECK (TonKho >= 0)
);
GO

-- 1.3. Bảng HoaDon (Hóa đơn tính tiền)
CREATE TABLE dbo.HoaDon (
    MaHD        INT IDENTITY(1,1) PRIMARY KEY,
    MaBan       INT            NOT NULL FOREIGN KEY REFERENCES dbo.BanBida(MaBan),
    GioBatDau   DATETIME       NOT NULL DEFAULT GETDATE(),
    GioKetThuc  DATETIME       NULL,
    TienGioChoi DECIMAL(18,2)  NOT NULL DEFAULT 0,
    TienDichVu  DECIMAL(18,2)  NOT NULL DEFAULT 0,
    GiamGia     DECIMAL(18,2)  NOT NULL DEFAULT 0,
    TrangThai   BIT            NOT NULL DEFAULT 0 -- 0: Chưa thanh toán, 1: Đã thanh toán
);
GO

-- 1.4. Bảng ChiTietHoaDon (Chi tiết dịch vụ gọi thêm)
CREATE TABLE dbo.ChiTietHoaDon (
    MaHD    INT           NOT NULL FOREIGN KEY REFERENCES dbo.HoaDon(MaHD),
    MaDV    INT           NOT NULL FOREIGN KEY REFERENCES dbo.MenuDichVu(MaDV),
    SoLuong INT           NOT NULL CHECK (SoLuong > 0),
    DonGia  DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHD, MaDV)
);
GO

-- =====================================================================
-- DỮ LIỆU MẪU BAN ĐẦU
-- =====================================================================

-- 10 Bàn Bida (Pool, Carom, Snooker)
INSERT INTO dbo.BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai) VALUES
(N'Bàn Lỗ 01',          N'Pool (Lỗ)',     60000,  N'Đang chơi'),
(N'Bàn Lỗ 02',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Lỗ 03',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Lỗ 04',          N'Pool (Lỗ)',     65000,  N'Trống'),
(N'Bàn Carom 01',       N'Carom (Phăng)', 80000,  N'Đang chơi'),
(N'Bàn Carom 02',       N'Carom (Phăng)', 80000,  N'Trống'),
(N'Bàn Carom 03',       N'Carom (Phăng)', 85000,  N'Trống'),
(N'Bàn Carom 04',       N'Carom (Phăng)', 85000,  N'Bảo trì'),
(N'Bàn Snooker VIP 01', N'Snooker',       120000, N'Trống'),
(N'Bàn Snooker VIP 02', N'Snooker',       120000, N'Trống');
GO

-- 10 Dịch vụ & Đồ ăn/Đồ uống/Phụ kiện (có vài món TonKho <= 10 để test Cảnh báo tồn kho)
INSERT INTO dbo.MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES
(N'Nước tăng lực Sting Dâu', N'Đồ uống',  15000, 4),
(N'Bò húc (RedBull Thái)',   N'Đồ uống',  18000, 7),
(N'Nước suối Aquafina',      N'Đồ uống',  10000, 48),
(N'Trà chanh mật ong',       N'Đồ uống',  20000, 25),
(N'Mì xào bò trứng',         N'Đồ ăn',    35000, 5),
(N'Khoai tây chiên bơ',      N'Đồ ăn',    30000, 9),
(N'Khô gà lá chanh',         N'Đồ ăn',    40000, 22),
(N'Khăn lạnh cao cấp',       N'Đồ uống',  5000,  8),
(N'Thuê gậy Carbon Pro',     N'Phụ kiện', 50000, 15),
(N'Phấn bida cao cấp (Viên)',N'Phụ kiện', 15000, 30);
GO

-- 2 Hóa đơn ĐANG MỞ (TrangThai = 0) tương ứng Bàn 1 & Bàn 5
INSERT INTO dbo.HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1, DATEADD(MINUTE, -42, GETDATE()), NULL, 0, 0, 0, 0),
(5, DATEADD(MINUTE, -25, GETDATE()), NULL, 0, 0, 0, 0);

INSERT INTO dbo.ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
(1, 1, 2, 15000),
(1, 5, 1, 35000),
(1, 9, 1, 50000),
(2, 2, 2, 18000),
(2, 6, 1, 30000);
GO

-- Dữ liệu lịch sử Hóa đơn ĐÃ THANH TOÁN (7 ngày gần nhất) để hiển thị Báo cáo & Biểu đồ đẹp ngay
DECLARE @Today DATE = CAST(GETDATE() AS DATE);

INSERT INTO dbo.HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
-- Ngày -6
(1, DATEADD(HOUR, 9,  CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), DATEADD(HOUR, 11, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), 120000, 95000,  0,     1),
(5, DATEADD(HOUR, 14, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), DATEADD(HOUR, 17, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), 240000, 140000, 10000, 1),
(9, DATEADD(HOUR, 19, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), DATEADD(HOUR, 22, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), 360000, 210000, 20000, 1),
-- Ngày -5
(2, DATEADD(HOUR, 10, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), DATEADD(HOUR, 12, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), 120000, 80000,  0,     1),
(6, DATEADD(HOUR, 15, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), DATEADD(HOUR, 18, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), 240000, 165000, 0,     1),
(3, DATEADD(HOUR, 20, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), DATEADD(HOUR, 23, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), 180000, 155000, 15000, 1),
-- Ngày -4
(1, DATEADD(HOUR, 13, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), DATEADD(HOUR, 16, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), 180000, 120000, 0,     1),
(9, DATEADD(HOUR, 18, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), DATEADD(HOUR, 21, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), 360000, 240000, 30000, 1),
(4, DATEADD(HOUR, 20, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), DATEADD(HOUR, 23, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), 195000, 110000, 0,     1),
-- Ngày -3
(2, DATEADD(HOUR, 9,  CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), DATEADD(HOUR, 12, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), 180000, 105000, 0,     1),
(5, DATEADD(HOUR, 16, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), DATEADD(HOUR, 19, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), 240000, 190000, 0,     1),
(10,DATEADD(HOUR, 19, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), DATEADD(HOUR, 22, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), 360000, 225000, 20000, 1),
-- Ngày -2
(1, DATEADD(HOUR, 14, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), DATEADD(HOUR, 17, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), 180000, 150000, 0,     1),
(7, DATEADD(HOUR, 18, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), DATEADD(HOUR, 22, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), 340000, 210000, 15000, 1),
(9, DATEADD(HOUR, 20, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), DATEADD(HOUR, 23, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), 360000, 260000, 0,     1),
-- Ngày -1
(2, DATEADD(HOUR, 10, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), DATEADD(HOUR, 13, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), 180000, 135000, 0,     1),
(5, DATEADD(HOUR, 15, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), DATEADD(HOUR, 18, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), 240000, 175000, 10000, 1),
(3, DATEADD(HOUR, 19, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), DATEADD(HOUR, 22, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), 180000, 185000, 0,     1),
(9, DATEADD(HOUR, 19, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), DATEADD(HOUR, 23, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), 480000, 290000, 30000, 1),
-- Hôm nay (đã thanh toán sáng sớm)
(3, DATEADD(HOUR, 8,  CAST(@Today AS DATETIME)),                   DATEADD(HOUR, 10, CAST(@Today AS DATETIME)),                   120000, 85000,  0,     1);
GO

-- Chi tiết dịch vụ cho các hóa đơn lịch sử (MaHD từ 3 đến 22)
INSERT INTO dbo.ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
(3,  1, 3, 15000), (3,  9, 1, 50000),
(4,  1, 4, 15000), (4,  5, 2, 35000), (4,  3, 1, 10000),
(5,  2, 5, 18000), (5,  5, 2, 35000), (5,  9, 1, 50000),
(6,  1, 2, 15000), (6,  9, 1, 50000),
(7,  1, 5, 15000), (7,  6, 3, 30000),
(8,  2, 5, 18000), (8,  5, 1, 35000), (8,  6, 1, 30000),
(9,  1, 4, 15000), (9,  6, 2, 30000),
(10, 2, 6, 18000), (10, 5, 2, 35000), (10, 4, 3, 20000),
(11, 1, 4, 15000), (11, 9, 1, 50000),
(12, 1, 3, 15000), (12, 6, 2, 30000),
(13, 2, 5, 18000), (13, 9, 2, 50000),
(14, 1, 6, 15000), (14, 5, 3, 35000), (14, 6, 1, 30000),
(15, 1, 4, 15000), (15, 6, 3, 30000),
(16, 2, 5, 18000), (16, 5, 2, 35000), (16, 9, 1, 50000),
(17, 1, 6, 15000), (17, 5, 4, 35000), (17, 6, 1, 30000),
(18, 1, 5, 15000), (18, 6, 2, 30000),
(19, 2, 5, 18000), (19, 5, 1, 35000), (19, 9, 1, 50000),
(20, 1, 5, 15000), (20, 5, 2, 35000), (20, 7, 1, 40000),
(21, 2, 8, 18000), (21, 5, 3, 35000), (21, 7, 1, 40000),
(22, 1, 3, 15000), (22, 7, 1, 40000);
GO

PRINT N'Khởi tạo CSDL BilliardsDB và dữ liệu mẫu thành công!';
GO
