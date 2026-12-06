-- ============================================================================
-- ĐỒ ÁN: PHẦN MỀM QUẢN LÝ QUÁN CÀ PHÊ T1
-- Script khởi tạo cơ sở dữ liệu SQL Server và chèn dữ liệu mẫu.
-- Script được nhúng vào chương trình và tự chạy ở lần khởi động đầu tiên.
-- Phần trên (trước dấu phân cách) tạo cấu trúc bảng, chạy mỗi lần khởi động.
-- Phần dưới (sau dấu phân cách) chỉ chạy một lần để chèn dữ liệu mẫu.
-- ============================================================================

IF OBJECT_ID(N'dbo.VaiTro', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.VaiTro
    (
        MaVaiTro INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_VaiTro PRIMARY KEY,
        TenVaiTro NVARCHAR(50) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NhanVien
    (
        MaNV INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_NhanVien PRIMARY KEY,
        TenNV NVARCHAR(100) NOT NULL,
        TenDangNhap VARCHAR(50) NOT NULL,
        MatKhau VARCHAR(64) NOT NULL,
        MaVaiTro INT NOT NULL,
        DienThoai VARCHAR(15) NULL,
        DiaChi NVARCHAR(200) NULL,
        NgayVaoLam DATE NULL,
        TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_NhanVien_TrangThai DEFAULT (N'Đang làm'),
        CONSTRAINT FK_NhanVien_VaiTro FOREIGN KEY (MaVaiTro) REFERENCES dbo.VaiTro (MaVaiTro)
    );
    CREATE UNIQUE INDEX UX_NhanVien_TenDangNhap ON dbo.NhanVien (TenDangNhap);
END
GO

IF OBJECT_ID(N'dbo.KhuVuc', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.KhuVuc
    (
        MaKhuVuc INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_KhuVuc PRIMARY KEY,
        TenKhuVuc NVARCHAR(50) NOT NULL,
        MoTa NVARCHAR(200) NULL
    );
    CREATE UNIQUE INDEX UX_KhuVuc_TenKhuVuc ON dbo.KhuVuc (TenKhuVuc);
END
GO

IF OBJECT_ID(N'dbo.Ban', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Ban
    (
        MaBan INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Ban PRIMARY KEY,
        TenBan NVARCHAR(20) NOT NULL,
        MaKhuVuc INT NOT NULL,
        SoCho INT NOT NULL CONSTRAINT DF_Ban_SoCho DEFAULT (4),
        TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_Ban_TrangThai DEFAULT (N'Trống'),
        CONSTRAINT FK_Ban_KhuVuc FOREIGN KEY (MaKhuVuc) REFERENCES dbo.KhuVuc (MaKhuVuc),
        CONSTRAINT UQ_Ban_TenKhuVuc UNIQUE (TenBan, MaKhuVuc)
    );
END
GO

-- Thẻ số: mỗi thẻ gắn với tối đa một bàn đang phục vụ.
IF OBJECT_ID(N'dbo.The', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.The
    (
        MaThe INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_The PRIMARY KEY,
        SoThe INT NOT NULL,
        MaBan INT NULL,
        TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_The_TrangThai DEFAULT (N'Ở quầy'),
        GhiChu NVARCHAR(200) NULL,
        CONSTRAINT UQ_The_SoThe UNIQUE (SoThe),
        CONSTRAINT FK_The_Ban FOREIGN KEY (MaBan) REFERENCES dbo.Ban (MaBan)
    );
    CREATE UNIQUE INDEX UX_The_MaBan ON dbo.The (MaBan) WHERE MaBan IS NOT NULL;
END
GO

IF OBJECT_ID(N'dbo.LoaiMon', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LoaiMon
    (
        MaLoai INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_LoaiMon PRIMARY KEY,
        TenLoai NVARCHAR(50) NOT NULL,
        MoTa NVARCHAR(200) NULL
    );
    CREATE UNIQUE INDEX UX_LoaiMon_TenLoai ON dbo.LoaiMon (TenLoai);
END
GO

IF OBJECT_ID(N'dbo.Mon', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Mon
    (
        MaMon INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Mon PRIMARY KEY,
        TenMon NVARCHAR(100) NOT NULL,
        MaLoai INT NOT NULL,
        Gia DECIMAL(18, 0) NOT NULL,
        GiaNhap DECIMAL(18, 0) NOT NULL CONSTRAINT DF_Mon_GiaNhap DEFAULT (0),
        SoLuongTon INT NOT NULL CONSTRAINT DF_Mon_SoLuongTon DEFAULT (100),
        DonViTinh NVARCHAR(20) NOT NULL CONSTRAINT DF_Mon_DonViTinh DEFAULT (N'Ly'),
        TrangThai BIT NOT NULL CONSTRAINT DF_Mon_TrangThai DEFAULT (1),
        MoTa NVARCHAR(200) NULL,
        -- Đường dẫn tương đối tới file ảnh, ví dụ N'Images/Mon/ca-phe-sua-da.jpg'. NULL = dùng ảnh mặc định.
        HinhAnh NVARCHAR(260) NULL,
        CONSTRAINT FK_Mon_LoaiMon FOREIGN KEY (MaLoai) REFERENCES dbo.LoaiMon (MaLoai)
    );
    CREATE INDEX IX_Mon_MaLoai ON dbo.Mon (MaLoai);
END
GO

-- Nâng cấp an toàn cho cơ sở dữ liệu đã tạo từ phiên bản trước.
IF COL_LENGTH(N'dbo.Mon', N'GiaNhap') IS NULL
    ALTER TABLE dbo.Mon ADD GiaNhap DECIMAL(18, 0) NOT NULL
        CONSTRAINT DF_Mon_GiaNhap DEFAULT (0);
IF COL_LENGTH(N'dbo.Mon', N'SoLuongTon') IS NULL
    ALTER TABLE dbo.Mon ADD SoLuongTon INT NOT NULL
        CONSTRAINT DF_Mon_SoLuongTon DEFAULT (100);
IF COL_LENGTH(N'dbo.Mon', N'HinhAnh') IS NULL
    ALTER TABLE dbo.Mon ADD HinhAnh NVARCHAR(260) NULL;
GO

IF OBJECT_ID(N'dbo.HoaDon', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HoaDon
    (
        MaHD INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_HoaDon PRIMARY KEY,
        MaBan INT NULL,          -- NULL = hóa đơn mang về, không gắn bàn thật
        MaNV INT NOT NULL,
        NgayLap DATETIME NOT NULL CONSTRAINT DF_HoaDon_NgayLap DEFAULT (GETDATE()),
        NgayThanhToan DATETIME NULL,
        TongTien DECIMAL(18, 0) NOT NULL CONSTRAINT DF_HoaDon_TongTien DEFAULT (0),
        GiamGia DECIMAL(18, 0) NOT NULL CONSTRAINT DF_HoaDon_GiamGia DEFAULT (0),
        ThanhTien AS (TongTien - GiamGia) PERSISTED,
        PhuongThucThanhToan NVARCHAR(30) NULL,
        TrangThai NVARCHAR(30) NOT NULL CONSTRAINT DF_HoaDon_TrangThai DEFAULT (N'Chưa thanh toán'),
        GhiChu NVARCHAR(250) NULL,
        MaThe INT NULL,
        CONSTRAINT FK_HoaDon_Ban FOREIGN KEY (MaBan) REFERENCES dbo.Ban (MaBan),
        CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien (MaNV),
        CONSTRAINT FK_HoaDon_The FOREIGN KEY (MaThe) REFERENCES dbo.The (MaThe)
    );
    CREATE INDEX IX_HoaDon_NgayThanhToan ON dbo.HoaDon (NgayThanhToan, TrangThai);
    CREATE INDEX IX_HoaDon_MaBan ON dbo.HoaDon (MaBan, TrangThai);
    CREATE INDEX IX_HoaDon_MaThe ON dbo.HoaDon (MaThe, TrangThai);
END
GO

-- Bổ sung cột thẻ số cho hóa đơn (nâng cấp an toàn cho DB đã có).
IF COL_LENGTH(N'dbo.HoaDon', N'MaThe') IS NULL
    ALTER TABLE dbo.HoaDon ADD MaThe INT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_HoaDon_The')
    ALTER TABLE dbo.HoaDon ADD CONSTRAINT FK_HoaDon_The
        FOREIGN KEY (MaThe) REFERENCES dbo.The (MaThe);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_HoaDon_MaThe')
    CREATE INDEX IX_HoaDon_MaThe ON dbo.HoaDon (MaThe, TrangThai);
GO

-- Cho phép hóa đơn mang về: MaBan được phép NULL (nâng cấp an toàn cho DB đã có).
-- Phải bỏ index trên cột trước khi đổi thuộc tính, sau đó tạo lại.
IF EXISTS (SELECT 1 FROM sys.columns
           WHERE object_id = OBJECT_ID(N'dbo.HoaDon')
             AND name = N'MaBan'
             AND is_nullable = 0)
BEGIN
    IF EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID(N'dbo.HoaDon')
                 AND name = N'IX_HoaDon_MaBan')
        DROP INDEX IX_HoaDon_MaBan ON dbo.HoaDon;

    ALTER TABLE dbo.HoaDon ALTER COLUMN MaBan INT NULL;

    CREATE INDEX IX_HoaDon_MaBan ON dbo.HoaDon (MaBan, TrangThai);
END
GO

IF OBJECT_ID(N'dbo.ChiTietHoaDon', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChiTietHoaDon
    (
        MaCT INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY,
        MaHD INT NOT NULL,
        MaMon INT NOT NULL,
        SoLuong INT NOT NULL,
        DonGia DECIMAL(18, 0) NOT NULL,
        ThanhTien AS (SoLuong * DonGia) PERSISTED,
        GhiChu NVARCHAR(200) NULL,
        CONSTRAINT FK_ChiTietHoaDon_HoaDon FOREIGN KEY (MaHD) REFERENCES dbo.HoaDon (MaHD) ON DELETE CASCADE,
        CONSTRAINT FK_ChiTietHoaDon_Mon FOREIGN KEY (MaMon) REFERENCES dbo.Mon (MaMon)
    );
    CREATE INDEX IX_ChiTietHoaDon_MaHD ON dbo.ChiTietHoaDon (MaHD);
    CREATE INDEX IX_ChiTietHoaDon_MaMon ON dbo.ChiTietHoaDon (MaMon);
END
GO

IF OBJECT_ID(N'dbo.CaiDat', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CaiDat
    (
        Khoa NVARCHAR(50) NOT NULL CONSTRAINT PK_CaiDat PRIMARY KEY,
        GiaTri NVARCHAR(250) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.KhachHang', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.KhachHang
    (
        MaKH INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_KhachHang PRIMARY KEY,
        TenKH NVARCHAR(100) NOT NULL,
        SoDienThoai VARCHAR(15) NULL,
        DiaChi NVARCHAR(200) NULL,
        DiemTichLuy INT NOT NULL CONSTRAINT DF_KhachHang_DiemTichLuy DEFAULT (0),
        TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_KhachHang_TrangThai DEFAULT (N'Đang hoạt động'),
        NgayTao DATETIME NOT NULL CONSTRAINT DF_KhachHang_NgayTao DEFAULT (GETDATE())
    );
    CREATE INDEX IX_KhachHang_TenKH ON dbo.KhachHang (TenKH);
    CREATE INDEX IX_KhachHang_SoDienThoai ON dbo.KhachHang (SoDienThoai);
END
GO

IF OBJECT_ID(N'dbo.NhaCungCap', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NhaCungCap
    (
        MaNCC INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_NhaCungCap PRIMARY KEY,
        TenNCC NVARCHAR(100) NOT NULL,
        DienThoai VARCHAR(15) NULL,
        DiaChi NVARCHAR(200) NULL,
        GhiChu NVARCHAR(250) NULL,
        TrangThai NVARCHAR(20) NOT NULL CONSTRAINT DF_NhaCungCap_TrangThai DEFAULT (N'Đang hợp tác'),
        NgayTao DATETIME NOT NULL CONSTRAINT DF_NhaCungCap_NgayTao DEFAULT (GETDATE())
    );
    CREATE INDEX IX_NhaCungCap_TenNCC ON dbo.NhaCungCap (TenNCC);
END
GO

IF OBJECT_ID(N'dbo.PhieuNhap', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PhieuNhap
    (
        MaPN INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_PhieuNhap PRIMARY KEY,
        MaNCC INT NOT NULL,
        MaNV INT NOT NULL,
        NgayNhap DATETIME NOT NULL CONSTRAINT DF_PhieuNhap_NgayNhap DEFAULT (GETDATE()),
        TongTien DECIMAL(18, 0) NOT NULL CONSTRAINT DF_PhieuNhap_TongTien DEFAULT (0),
        TrangThai NVARCHAR(30) NOT NULL CONSTRAINT DF_PhieuNhap_TrangThai DEFAULT (N'Chờ xác nhận'),
        GhiChu NVARCHAR(250) NULL,
        CONSTRAINT FK_PhieuNhap_NhaCungCap FOREIGN KEY (MaNCC) REFERENCES dbo.NhaCungCap (MaNCC),
        CONSTRAINT FK_PhieuNhap_NhanVien FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien (MaNV)
    );
    CREATE INDEX IX_PhieuNhap_NgayNhap ON dbo.PhieuNhap (NgayNhap, TrangThai);
    CREATE INDEX IX_PhieuNhap_MaNCC ON dbo.PhieuNhap (MaNCC);
END
GO

IF OBJECT_ID(N'dbo.ChiTietPhieuNhap', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChiTietPhieuNhap
    (
        MaCTPN INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_ChiTietPhieuNhap PRIMARY KEY,
        MaPN INT NOT NULL,
        MaMon INT NOT NULL,
        SoLuong INT NOT NULL,
        DonGiaNhap DECIMAL(18, 0) NOT NULL,
        ThanhTien AS (SoLuong * DonGiaNhap) PERSISTED,
        CONSTRAINT FK_ChiTietPhieuNhap_PhieuNhap FOREIGN KEY (MaPN)
            REFERENCES dbo.PhieuNhap (MaPN) ON DELETE CASCADE,
        CONSTRAINT FK_ChiTietPhieuNhap_Mon FOREIGN KEY (MaMon) REFERENCES dbo.Mon (MaMon)
    );
    CREATE INDEX IX_ChiTietPhieuNhap_MaPN ON dbo.ChiTietPhieuNhap (MaPN);
    CREATE INDEX IX_ChiTietPhieuNhap_MaMon ON dbo.ChiTietPhieuNhap (MaMon);
    CREATE UNIQUE INDEX UX_ChiTietPhieuNhap_MaPN_MaMon ON dbo.ChiTietPhieuNhap (MaPN, MaMon);
END
GO

-- Bổ sung khách hàng cho hóa đơn (nâng cấp an toàn cho DB đã có).
IF COL_LENGTH(N'dbo.HoaDon', N'MaKH') IS NULL
    ALTER TABLE dbo.HoaDon ADD MaKH INT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_HoaDon_KhachHang')
    ALTER TABLE dbo.HoaDon ADD CONSTRAINT FK_HoaDon_KhachHang
        FOREIGN KEY (MaKH) REFERENCES dbo.KhachHang (MaKH);
GO

-- Dữ liệu mẫu cho khách hàng / nhà cung cấp: chạy bù nếu bảng còn trống.
IF NOT EXISTS (SELECT 1 FROM dbo.KhachHang)
BEGIN
    INSERT INTO dbo.KhachHang (TenKH, SoDienThoai, DiaChi, DiemTichLuy, TrangThai)
    VALUES
    (N'Nguyễn Thị Hồng', '0909123456', N'25 Pasteur, Quận 1', 120, N'Đang hoạt động'),
    (N'Trần Quốc Bảo', '0918234567', N'88 Võ Văn Tần, Quận 3', 45, N'Đang hoạt động'),
    (N'Lê Thanh Mai', '0927345678', N'12 Lý Tự Trọng, Quận 1', 0, N'Đang hoạt động'),
    (N'Phạm Minh Khoa', '0936456789', N'156 Nguyễn Đình Chiểu, Quận 3', 210, N'Đang hoạt động');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.NhaCungCap)
BEGIN
    INSERT INTO dbo.NhaCungCap (TenNCC, DienThoai, DiaChi, GhiChu, TrangThai)
    VALUES
    (N'Cà phê Trung Nguyên', '02838226788', N'82 Cao Thắng, Quận 3', N'Cung cấp cà phê rang xay', N'Đang hợp tác'),
    (N'Sữa Vinamilk', '02854155555', N'10 Tân Trào, Quận 7', N'Cung cấp sữa tươi và sữa đặc', N'Đang hợp tác'),
    (N'Thực phẩm An Nam', '02873001234', N'45 Nguyễn Văn Linh, Quận 7', N'Bánh ngọt, nguyên liệu pha chế', N'Đang hợp tác');
END
GO

-- Bổ sung đủ 20 thẻ số nếu còn thiếu (chạy bù cho DB cũ).
DECLARE @SoTheMoi INT = 1;
WHILE @SoTheMoi <= 20
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.The WHERE SoThe = @SoTheMoi)
        INSERT INTO dbo.The (SoThe, MaBan, TrangThai) VALUES (@SoTheMoi, NULL, N'Ở quầy');
    SET @SoTheMoi = @SoTheMoi + 1;
END
GO

-- Gán thẻ cho các hóa đơn đang mở còn thiếu thẻ (dữ liệu từ phiên bản trước).
DECLARE @MaHDThieu INT;
DECLARE @MaBanThieu INT;
DECLARE @MaTheGan INT;

WHILE EXISTS (SELECT 1 FROM dbo.HoaDon WHERE MaThe IS NULL AND TrangThai = N'Chưa thanh toán')
BEGIN
    SELECT TOP 1 @MaHDThieu = MaHD, @MaBanThieu = MaBan
    FROM dbo.HoaDon
    WHERE MaThe IS NULL AND TrangThai = N'Chưa thanh toán'
    ORDER BY MaHD;

    SET @MaTheGan = (SELECT TOP 1 MaThe FROM dbo.The
                     WHERE MaBan = @MaBanThieu AND TrangThai = N'Đang sử dụng' ORDER BY SoThe);

    IF @MaTheGan IS NULL
        SET @MaTheGan = (SELECT TOP 1 MaThe FROM dbo.The
                         WHERE MaBan IS NULL AND TrangThai = N'Ở quầy' ORDER BY SoThe);

    IF @MaTheGan IS NULL
        BREAK;

    UPDATE dbo.The SET MaBan = @MaBanThieu, TrangThai = N'Đang sử dụng' WHERE MaThe = @MaTheGan;
    UPDATE dbo.HoaDon SET MaThe = @MaTheGan WHERE MaHD = @MaHDThieu;
    UPDATE dbo.Ban SET TrangThai = N'Đang sử dụng' WHERE MaBan = @MaBanThieu;
    SET @MaTheGan = NULL;
END
GO

-- Giá nhập gợi ý cho món mẫu (chỉ điền khi còn trống).
UPDATE dbo.Mon
SET GiaNhap = CAST(Gia * 0.6 AS DECIMAL(18, 0))
WHERE GiaNhap = 0;
GO

-- Phiên bản cấu trúc CSDL. Tăng số này mỗi khi ScriptDB.sql đổi cấu trúc.
--   1 = bản M1 gốc
--   2 = cho phép hóa đơn mang về (MaBan NULL) + khu vực/bàn "Mang đi"
--   3 = thêm cột Mon.HinhAnh (đường dẫn ảnh món)
IF NOT EXISTS (SELECT 1 FROM dbo.CaiDat WHERE Khoa = N'SchemaVersion')
    INSERT INTO dbo.CaiDat (Khoa, GiaTri) VALUES (N'SchemaVersion', N'3');
ELSE
    UPDATE dbo.CaiDat SET GiaTri = N'3' WHERE Khoa = N'SchemaVersion' AND GiaTri <> N'3';
GO

-- Khu vực và bàn dành cho hóa đơn mang về.
-- Chỉ chạy khi CSDL đã có dữ liệu mẫu; lần khởi tạo đầu tiên thì phần dữ liệu mẫu bên dưới lo.
IF EXISTS (SELECT 1 FROM dbo.CaiDat WHERE Khoa = N'DaKhoiTao')
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.KhuVuc WHERE TenKhuVuc = N'Mang đi')
        INSERT INTO dbo.KhuVuc (TenKhuVuc, MoTa)
        VALUES (N'Mang đi', N'Hóa đơn mang về, không dùng bàn thật');

    IF NOT EXISTS (SELECT 1 FROM dbo.Ban WHERE TenBan = N'Mang đi')
        INSERT INTO dbo.Ban (TenBan, MaKhuVuc, SoCho, TrangThai)
        SELECT N'Mang đi', MaKhuVuc, 0, N'Trống'
        FROM dbo.KhuVuc WHERE TenKhuVuc = N'Mang đi';
END
GO

-- ===== PHAN DU LIEU MAU =====

SET NOCOUNT ON;

DECLARE @VaiTroQuanLy INT;
DECLARE @VaiTroNhanVien INT;
DECLARE @KhuTangTret INT;
DECLARE @KhuSanVuon INT;
DECLARE @KhuTang1 INT;
DECLARE @LoaiCaPheViet INT;
DECLARE @LoaiCaPheY INT;
DECLARE @LoaiTra INT;
DECLARE @LoaiNuocEp INT;
DECLARE @LoaiBanh INT;
DECLARE @Ngay INT;
DECLARE @SoHoaDon INT;
DECLARE @IHoaDon INT;
DECLARE @MaHD INT;
DECLARE @MaBan INT;
DECLARE @MaNV INT;
DECLARE @ThoiDiem DATETIME;
DECLARE @J INT;
DECLARE @SoMon INT;
DECLARE @MaMon INT;
DECLARE @Gia DECIMAL(18, 0);
DECLARE @SoLuong INT;
DECLARE @TongTien DECIMAL(18, 0);
DECLARE @GiamGia DECIMAL(18, 0);

IF NOT EXISTS (SELECT 1 FROM dbo.VaiTro)
BEGIN
    INSERT INTO dbo.VaiTro (TenVaiTro) VALUES (N'Quản lý'), (N'Nhân viên');
END

SET @VaiTroQuanLy = (SELECT TOP 1 MaVaiTro FROM dbo.VaiTro WHERE TenVaiTro = N'Quản lý');
SET @VaiTroNhanVien = (SELECT TOP 1 MaVaiTro FROM dbo.VaiTro WHERE TenVaiTro = N'Nhân viên');

IF NOT EXISTS (SELECT 1 FROM dbo.NhanVien)
BEGIN
    -- Tất cả tài khoản mẫu đều dùng mật khẩu: 123456
    INSERT INTO dbo.NhanVien (TenNV, TenDangNhap, MatKhau, MaVaiTro, DienThoai, DiaChi, NgayVaoLam, TrangThai)
    VALUES
    (N'Hoàng Nghĩa Bảo', 'admin', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', @VaiTroQuanLy, '0901234567', N'12 Nguyễn Huệ, Quận 1', '2024-01-15', N'Đang làm'),
    (N'Đặng Cao Thành Đạt', 'nhanvien', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', @VaiTroNhanVien, '0912345678', N'45 Lê Lợi, Quận 1', '2024-03-01', N'Đang làm'),
    (N'Phạm Tuấn Thành', 'nhanvien2', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', @VaiTroNhanVien, '0923456789', N'78 Hai Bà Trưng, Quận 3', '2025-02-10', N'Đang làm');
END

IF NOT EXISTS (SELECT 1 FROM dbo.KhuVuc)
BEGIN
    INSERT INTO dbo.KhuVuc (TenKhuVuc, MoTa)
    VALUES
    (N'Tầng trệt', N'Khu vực gần quầy pha chế, thuận tiện cho khách đi nhanh'),
    (N'Sân vườn', N'Khu vực ngoài trời, nhiều cây xanh và thoáng mát'),
    (N'Tầng 1', N'Khu vực yên tĩnh, phù hợp làm việc và học nhóm');
END

SET @KhuTangTret = (SELECT TOP 1 MaKhuVuc FROM dbo.KhuVuc WHERE TenKhuVuc = N'Tầng trệt');
SET @KhuSanVuon = (SELECT TOP 1 MaKhuVuc FROM dbo.KhuVuc WHERE TenKhuVuc = N'Sân vườn');
SET @KhuTang1 = (SELECT TOP 1 MaKhuVuc FROM dbo.KhuVuc WHERE TenKhuVuc = N'Tầng 1');

IF NOT EXISTS (SELECT 1 FROM dbo.Ban)
BEGIN
    INSERT INTO dbo.Ban (TenBan, MaKhuVuc, SoCho) VALUES
    (N'B01', @KhuTangTret, 2), (N'B02', @KhuTangTret, 2), (N'B03', @KhuTangTret, 4),
    (N'B04', @KhuTangTret, 4), (N'B05', @KhuTangTret, 4), (N'B06', @KhuTangTret, 6),
    (N'S01', @KhuSanVuon, 4), (N'S02', @KhuSanVuon, 4), (N'S03', @KhuSanVuon, 6), (N'S04', @KhuSanVuon, 8),
    (N'L01', @KhuTang1, 4), (N'L02', @KhuTang1, 6), (N'L03', @KhuTang1, 6), (N'L04', @KhuTang1, 8);
END

IF NOT EXISTS (SELECT 1 FROM dbo.LoaiMon)
BEGIN
    INSERT INTO dbo.LoaiMon (TenLoai, MoTa) VALUES
    (N'Cà phê Việt Nam', N'Các món cà phê pha phin truyền thống'),
    (N'Cà phê Ý', N'Espresso, Latte, Cappuccino và các món pha máy'),
    (N'Trà & Trà sữa', N'Trà trái cây, trà sữa và matcha'),
    (N'Nước ép & Sinh tố', N'Đồ uống từ trái cây tươi'),
    (N'Bánh ngọt', N'Bánh dùng kèm cà phê và trà');
END

SET @LoaiCaPheViet = (SELECT TOP 1 MaLoai FROM dbo.LoaiMon WHERE TenLoai = N'Cà phê Việt Nam');
SET @LoaiCaPheY = (SELECT TOP 1 MaLoai FROM dbo.LoaiMon WHERE TenLoai = N'Cà phê Ý');
SET @LoaiTra = (SELECT TOP 1 MaLoai FROM dbo.LoaiMon WHERE TenLoai = N'Trà & Trà sữa');
SET @LoaiNuocEp = (SELECT TOP 1 MaLoai FROM dbo.LoaiMon WHERE TenLoai = N'Nước ép & Sinh tố');
SET @LoaiBanh = (SELECT TOP 1 MaLoai FROM dbo.LoaiMon WHERE TenLoai = N'Bánh ngọt');

IF NOT EXISTS (SELECT 1 FROM dbo.Mon)
BEGIN
    INSERT INTO dbo.Mon (TenMon, MaLoai, Gia, DonViTinh, TrangThai, MoTa) VALUES
    (N'Cà phê đen đá', @LoaiCaPheViet, 25000, N'Ly', 1, N'Cà phê phin truyền thống, đậm vị'),
    (N'Cà phê sữa đá', @LoaiCaPheViet, 30000, N'Ly', 1, N'Cà phê phin kết hợp sữa đặc'),
    (N'Bạc xỉu', @LoaiCaPheViet, 35000, N'Ly', 1, N'Nhiều sữa, ít cà phê, vị dịu'),
    (N'Cà phê muối', @LoaiCaPheViet, 35000, N'Ly', 1, N'Cà phê kem muối đang được yêu thích'),
    (N'Espresso', @LoaiCaPheY, 35000, N'Ly', 1, N'Cà phê Ý đậm đặc'),
    (N'Americano', @LoaiCaPheY, 40000, N'Ly', 1, N'Espresso pha loãng với nước'),
    (N'Cappuccino', @LoaiCaPheY, 45000, N'Ly', 1, N'Espresso, sữa nóng và bọt sữa'),
    (N'Latte', @LoaiCaPheY, 45000, N'Ly', 1, N'Sữa nóng kết hợp espresso'),
    (N'Mocha', @LoaiCaPheY, 50000, N'Ly', 1, N'Cà phê, sô-cô-la và sữa'),
    (N'Trà đào cam sả', @LoaiTra, 45000, N'Ly', 1, N'Trà đào thơm mát với cam và sả'),
    (N'Trà sữa trân châu', @LoaiTra, 45000, N'Ly', 1, N'Trà sữa béo nhẹ, trân châu dai'),
    (N'Trà xanh matcha', @LoaiTra, 45000, N'Ly', 1, N'Matcha thanh mát'),
    (N'Trà chanh', @LoaiTra, 30000, N'Ly', 1, N'Trà chanh giải nhiệt'),
    (N'Nước cam', @LoaiNuocEp, 40000, N'Ly', 1, N'Cam tươi vắt mỗi ngày'),
    (N'Nước ép dưa hấu', @LoaiNuocEp, 40000, N'Ly', 1, N'Dưa hấu tươi mát'),
    (N'Sinh tố bơ', @LoaiNuocEp, 45000, N'Ly', 1, N'Bơ sáp béo mịn'),
    (N'Sinh tố xoài', @LoaiNuocEp, 45000, N'Ly', 1, N'Xoài chín ngọt tự nhiên'),
    (N'Bánh croissant', @LoaiBanh, 30000, N'Cái', 1, N'Bánh sừng bò bơ Pháp'),
    (N'Tiramisu', @LoaiBanh, 45000, N'Miếng', 1, N'Bánh tiramisu mềm mịn'),
    (N'Bánh mì que', @LoaiBanh, 25000, N'Cái', 1, N'Bánh mì que giòn, dùng kèm cà phê'),
    (N'Cookie bơ', @LoaiBanh, 25000, N'Cái', 1, N'Cookie bơ thơm giòn');
END

-- Sinh hóa đơn mẫu trong 21 ngày gần nhất để phần thống kê có dữ liệu trực quan.
IF NOT EXISTS (SELECT 1 FROM dbo.HoaDon)
BEGIN
    SET @Ngay = 21;
    WHILE @Ngay >= 0
    BEGIN
        SET @SoHoaDon = 4 + ABS(CHECKSUM(NEWID())) % 4;
        SET @IHoaDon = 1;

        WHILE @IHoaDon <= @SoHoaDon
        BEGIN
            SELECT TOP 1 @MaBan = MaBan FROM dbo.Ban ORDER BY NEWID();
            SELECT TOP 1 @MaNV = MaNV FROM dbo.NhanVien WHERE MaVaiTro = @VaiTroNhanVien ORDER BY NEWID();

            IF @Ngay = 0
            BEGIN
                SET @ThoiDiem = DATEADD(MINUTE, -(ABS(CHECKSUM(NEWID())) % 420), GETDATE());
            END
            ELSE
            BEGIN
                SET @ThoiDiem = DATEADD(MINUTE, ABS(CHECKSUM(NEWID())) % 60,
                    DATEADD(HOUR, 7 + ABS(CHECKSUM(NEWID())) % 14,
                    CAST(CAST(DATEADD(DAY, -@Ngay, GETDATE()) AS DATE) AS DATETIME)));
            END

            INSERT INTO dbo.HoaDon (MaBan, MaNV, NgayLap, NgayThanhToan, PhuongThucThanhToan, TrangThai)
            VALUES (@MaBan, @MaNV, @ThoiDiem, @ThoiDiem,
                    CASE WHEN ABS(CHECKSUM(NEWID())) % 2 = 0 THEN N'Tiền mặt' ELSE N'Chuyển khoản' END,
                    N'Đã thanh toán');

            SET @MaHD = CAST(SCOPE_IDENTITY() AS INT);
            SET @SoMon = 1 + ABS(CHECKSUM(NEWID())) % 3;
            SET @J = 1;

            WHILE @J <= @SoMon
            BEGIN
                SELECT TOP 1 @MaMon = MaMon, @Gia = Gia FROM dbo.Mon ORDER BY NEWID();
                SET @SoLuong = 1 + ABS(CHECKSUM(NEWID())) % 3;

                IF NOT EXISTS (SELECT 1 FROM dbo.ChiTietHoaDon WHERE MaHD = @MaHD AND MaMon = @MaMon)
                BEGIN
                    INSERT INTO dbo.ChiTietHoaDon (MaHD, MaMon, SoLuong, DonGia)
                    VALUES (@MaHD, @MaMon, @SoLuong, @Gia);
                END

                SET @J = @J + 1;
            END

            SET @TongTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM dbo.ChiTietHoaDon WHERE MaHD = @MaHD);
            SET @GiamGia = CASE WHEN @TongTien >= 50000 AND ABS(CHECKSUM(NEWID())) % 4 = 0 THEN 5000 ELSE 0 END;

            UPDATE dbo.HoaDon
            SET TongTien = @TongTien, GiamGia = @GiamGia
            WHERE MaHD = @MaHD;

            SET @IHoaDon = @IHoaDon + 1;
        END

        SET @Ngay = @Ngay - 1;
    END
END

IF NOT EXISTS (SELECT 1 FROM dbo.CaiDat)
BEGIN
    INSERT INTO dbo.CaiDat (Khoa, GiaTri) VALUES
    (N'TenQuan', N'Quán cà phê T1'),
    (N'DiaChi', N'123 Đường Cà Phê, Phường Bến Nghé, Quận 1'),
    (N'DienThoai', N'028 1234 5678'),
    (N'LoiChao', N'Cảm ơn quý khách và hẹn gặp lại!');
END

-- Điền giá nhập gợi ý cho các món vừa được tạo ở lần khởi tạo đầu tiên.
UPDATE dbo.Mon
SET GiaNhap = CAST(Gia * 0.6 AS DECIMAL(18, 0))
WHERE GiaNhap = 0;

-- Khu vực và bàn dành cho hóa đơn mang về (hóa đơn không gắn bàn thật).
IF NOT EXISTS (SELECT 1 FROM dbo.KhuVuc WHERE TenKhuVuc = N'Mang đi')
    INSERT INTO dbo.KhuVuc (TenKhuVuc, MoTa)
    VALUES (N'Mang đi', N'Hóa đơn mang về, không dùng bàn thật');

IF NOT EXISTS (SELECT 1 FROM dbo.Ban WHERE TenBan = N'Mang đi')
    INSERT INTO dbo.Ban (TenBan, MaKhuVuc, SoCho, TrangThai)
    SELECT N'Mang đi', MaKhuVuc, 0, N'Trống'
    FROM dbo.KhuVuc WHERE TenKhuVuc = N'Mang đi';
