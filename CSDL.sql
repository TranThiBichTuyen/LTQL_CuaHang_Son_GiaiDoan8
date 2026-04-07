Drop Database QLBH_Son;
USE QLBH_Son;
GO

-- 1️⃣ XÓA DỮ LIỆU

DELETE FROM NhatKy_SanPham;
DELETE FROM NhatKy_HoaDon;
DELETE FROM ChiTietPhieuNhap;
DELETE FROM PhieuNhap;
DELETE FROM HoaDon_ChiTiet;
DELETE FROM HoaDon;
DELETE FROM TonKho;
DELETE FROM SanPham;
DELETE FROM HangSanXuat;
DELETE FROM LoaiSanPham;
DELETE FROM TaiKhoan;
DELETE FROM NhanVien;
DELETE FROM KhachHang;
DELETE FROM ThongKe;
DELETE FROM VaiTro;
GO
--------------------------------------------------
-- 2️⃣ RESET IDENTITY (THEO MẪU)
--------------------------------------------------

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'HangSanXuat' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('HangSanXuat', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'LoaiSanPham' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('LoaiSanPham', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'SanPham' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('SanPham', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'NhanVien' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('NhanVien', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'KhachHang' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('KhachHang', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'HoaDon' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('HoaDon', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'HoaDon_ChiTiet' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('HoaDon_ChiTiet', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'PhieuNhap' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('PhieuNhap', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'ChiTietPhieuNhap' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('ChiTietPhieuNhap', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'TaiKhoan' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('TaiKhoan', RESEED, 0);

	IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'ThongKe' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('ThongKe', RESEED, 0);

	IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'TonKho' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('TonKho', RESEED, 0);

	IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'NhatKy_SanPham' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('NhatKy_SanPham', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'NhatKy_HoaDon' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('NhatKy_HoaDon', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns 
           WHERE OBJECT_NAME(OBJECT_ID) = 'VaiTro' 
           AND last_value IS NOT NULL)
    DBCC CHECKIDENT('VaiTro', RESEED, 0);
GO

SET IDENTITY_INSERT VaiTro ON;

INSERT INTO VaiTro(ID, TenVaiTro) VALUES
(1, N'Admin'),
(2, N'Kho'),
(3, N'Ban');

SET IDENTITY_INSERT VaiTro OFF;

SET IDENTITY_INSERT HangSanXuat ON
INSERT INTO HangSanXuat(ID, TenHangSanXuat, SoDienThoai, DiaChi) VALUES
(1, N'3CE', '0281111111', N'TP.Hồ Chí Minh'),
(2, N'MAC', '0282222222', N'Cần Thơ'),
(3, N'Dior', '0283333333', N'Vĩnh Long'),
(4, N'LipIce', '0284444444', N'Bình Dương'),
(5, N'Cocoon', '0285555555', N'Đồng Tháp'),
(6, N'Black Rouge', '0286666666', N'TP.Hồ Chí Minh'),
(7, N'Romand', '0287777777', N'TP.Hồ Chí Minh'),
(8, N'Maybelline', '0288888888', N'Vùng Tàu'),
(9, N'Son Gạo', '0289999999', N'Cần Thơ'),
(10, N'Peripera', '0281010101', N'An Giang'),
(11, N'Etude House', '0281212121', N'TP.Hồ Chí Minh'),
(12, N'Holika Holika', '0281313131', N'TP.Hồ Chí Minh'),
(13, N'Laneige', '0281414141', N'Đồng Tháp'),
(14, N'Hera', '0281515151', N'TP.Hồ Chí Minh'),
(15, N'Clio', '0281616161', N'Cần Thơ'),
(16, N'Gucci Beauty', '0281717171', N'An Giang'),
(17, N'Fenty Beauty', '0281818181', N'Bình Dương'),
(18, N'NARS', '0281919191', N'TP.Hồ Chí Minh'),
(19, N'Bbia', '0282020202', N'Bến Tre'),
(20, N'Shiseido', '0282121212', N'Vĩnh Long'),
(21, N'Colorkey', '0282323232', N'TP.Hồ Chí Minh'),
(22, N'Rare Beauty', '0282222223', N'Vũng Tàu'),
(23, N'Pat McGrath Labs', '0282223333', N'Kiên Giang'),
(24, N'Huda Beauty', '0282224444', N'TP.Hồ Chí Minh'),
(25, N'Charlotte Tilbury', '0282225555', N'Cần Thơ'),
(26, N'Tom Ford Beauty', '0282226666', N'Trà Vinh'),
(27, N'Bobbi Brown', '0282227777', N'TP.Hồ Chí Minh'),
(28, N'Estée Lauder', '0282228888', N'An Giang'),
(29, N'Givenchy Beauty', '0282229999', N'Vĩnh Long'),
(30, N'Burberry Beauty', '0282230000', N'Bến Tre');
SET IDENTITY_INSERT HangSanXuat OFF


SET IDENTITY_INSERT LoaiSanPham ON
INSERT INTO LoaiSanPham(ID, TenLoai) VALUES
(1, N'Son lì'),
(2, N'Son kem'),
(3, N'Son tint'),
(4, N'Son dưỡng'),
(5, N'Son bóng'),
(6, N'Son kem lì'),
(7, N'Son tint nước'),
(8, N'Son tint gel'),
(9, N'Son dưỡng có màu'),
(10, N'Son lì lâu trôi'),

(11, N'Son dưỡng chống nắng'),
(12, N'Son handmade'),
(13, N'Son organic'),
(14, N'Son mini'),
(15, N'Son lì siêu mịn'),
(16, N'Son kem mịn môi'),
(17, N'Son tint lâu trôi'),
(18, N'Son bóng dưỡng ẩm'),
(19, N'Son dưỡng cao cấp'),
(20, N'Son lì không khô môi'),

(21, N'Son nội địa Hàn'),
(22, N'Son cao cấp chính hãng'),
(23, N'Son phiên bản giới hạn'),
(24, N'Son dành cho học sinh'),
(25, N'Son dưỡng ban đêm'),
(26, N'Son chống nứt môi'),
(27, N'Son siêu lì'),
(28, N'Son che khuyết điểm môi'),
(29, N'Son base'),
(30, N'Son đa năng'),

(31, N'Son dưỡng môi khô'),
(32, N'Son có dưỡng collagen'),
(33, N'Son chống thâm môi'),
(34, N'Son lên màu chuẩn'),
(35, N'Son giữ màu lâu'),
(36, N'Son nhẹ môi'),
(37, N'Son không chì'),
(38, N'Son thiên nhiên'),
(39, N'Son dưỡng môi ban ngày'),
(40, N'Son high-end'),

(41, N'Son drugstore'),
(42, N'Son học sinh giá rẻ'),
(43, N'Son lì cao cấp'),
(44, N'Son kem cao cấp'),
(45, N'Son tint cao cấp'),
(46, N'Son dưỡng cao cấp nhập khẩu'),
(47, N'Son lì Hàn Quốc'),
(48, N'Son kem Hàn Quốc'),
(49, N'Son tint Hàn Quốc'),
(50, N'Son dưỡng Hàn Quốc');
SET IDENTITY_INSERT LoaiSanPham OFF

INSERT INTO KhachHang(HoVaTen, DienThoai, DiaChi) VALUES
(N'Nguyễn Văn Anh', '0900000001', N'Cần Thơ'),
(N'Trần Thị Bình', '0900000002', N'Vĩnh Long'),
(N'Lê Văn Công', '0900000003', N'Trà Vinh'),
(N'Phạm Thị Dinh', '0900000004', N'Cần Thơ'),
(N'Hoàng Văn Yến', '0900000005', N'Bến Tre'),
(N'Đặng Thị Thanh', '0900000006', N'Sóc Trăng'),
(N'Võ Văn Giang', '0900000007', N'An Giang'),
(N'Bùi Thị Hạnh', '0900000008', N'Cà Mau'),
(N'Ngô Văn Kim', '0900000009', N'Kiên Giang'),
(N'Dương Thị Khánh', '0900000010', N'Hậu Giang'),
(N'Phan Văn Luân', '0900000011', N'Long An'),
(N'Đinh Thị Minh', '0900000012', N'Tiền Giang'),
(N'Lý Văn Nam', '0900000013', N'Đồng Tháp'),
(N'Chu Thị Kiều', '0900000014', N'Bạc Liêu'),
(N'Tạ Văn Phú', '0900000015', N'Vĩnh Long');


INSERT INTO NhanVien
(HoVaTen, DienThoai, DiaChi, TenDangNhap, MatKhau, NgaySinh, HinhThucLamViec, GioiTinh, VaiTroID)
VALUES
-- ADMIN (nhân viên kho)
(N'Nguyễn Văn An', '0123456888', N'Long Xuyên', 'admin','$2a$11$XGOVk9m4HqzXBlwVvhKN/ur8FS/keV9QyuCwikTL67sL0gqNUupMa','1990-01-01', N'FullTime', N'Nam', 1),

-- USER 1 (nhân viên bán)
(N'Phạm Thị Dung', '0900000004', N'Bến Tre', 'NhanVienbBan', '$2a$11$qv1w5v/gkL0q1xnh3mPuD.GCMHd.3vLmNivPKKNJdRFGsAvwH7mcy','1995-05-10', N'FullTime', N'Nữ', 3),

-- USER 2 (nhân viên kho)
(N'Hoàng Văn En', '0900000005', N'Sóc Trăng','NhanVienKho', '$2a$11$VOVSUWrYAatS.azXpUkYs.9xf4vt3yGF7PgNR5ifU3Syt11Sja5M6', '1998-03-20', N'PartTime', N'Nam', 2)



INSERT INTO TaiKhoan(NhanVienID, TenDangNhap, MatKhau)
VALUES
(1, 'admin', '$2a$11$XGOVk9m4HqzXBlwVvhKN/ur8FS/keV9QyuCwikTL67sL0gqNUupMa'),
(2, 'user1', '$2a$11$qv1w5v/gkL0q1xnh3mPuD.GCMHd.3vLmNivPKKNJdRFGsAvwH7mcy'),
(3, 'user2', '$2a$11$VOVSUWrYAatS.azXpUkYs.9xf4vt3yGF7PgNR5ifU3Syt11Sja5M6');

SET IDENTITY_INSERT SanPham ON
INSERT INTO SanPham(ID, HangSanXuatID, LoaiSanPhamID, TenSanPham, DonGia, SoLuong, HinhAnh, MoTa) VALUES
(1, 2, 1, N'MAC Ruby Woo', 550000, 50, 'mac1.jpg', N'Son lì đỏ cổ điển'),
(2, 6, 6, N'Black Rouge A12', 180000, 100, 'br1.jpg', N'Son kem lì hot trend'),
(3, 7, 3, N'Romand Juicy Tint 06', 200000, 80, 'rom1.jpg', N'Son tint bóng nhẹ'),
(4, 1, 2, N'3CE Velvet Lip Tint', 320000, 70, '3ce1.jpg', N'Son kem mịn'),
(5, 10, 6, N'Peripera Ink Velvet', 170000, 90, 'peri1.jpg', N'Son kem lì'),

(6, 8, 1, N'Maybelline Superstay Matte', 220000, 60, 'may1.jpg', N'Son lì lâu trôi'),
(7, 3, 40, N'Dior Rouge 999', 900000, 40, 'dior1.jpg', N'Son high-end'),
(8, 4, 4, N'LipIce Lip Balm', 120000, 120, 'lipice1.jpg', N'Son dưỡng'),
(9, 5, 13, N'Cocoon Lip Balm', 140000, 100, 'cocoon1.jpg', N'Son thiên nhiên'),
(10, 21, 6, N'Colorkey Air Lip Mud', 150000, 90, 'ck1.jpg', N'Son bùn hot'),

(11, 9, 12, N'Son Gạo Handmade', 130000, 110, 'songao1.jpg', N'Son handmade'),
(12, 11, 2, N'Etude Fixing Tint', 210000, 80, 'etude1.jpg', N'Son kem'),
(13, 12, 6, N'Holika Velvet Lip', 190000, 70, 'holika1.jpg', N'Son kem lì'),
(14, 13, 4, N'Laneige Lip Sleeping Mask', 450000, 50, 'laneige1.jpg', N'Son dưỡng đêm'),
(15, 14, 22, N'Hera Sensual Lip', 800000, 30, 'hera1.jpg', N'Son cao cấp'),

(16, 15, 6, N'Clio Rouge Heel Velvet', 250000, 60, 'clio1.jpg', N'Son kem lì'),
(17, 16, 40, N'Gucci Rouge Lipstick', 1000000, 20, 'gucci1.jpg', N'Son luxury'),
(18, 17, 44, N'Fenty Beauty Stunna Lip', 600000, 40, 'fenty1.jpg', N'Son kem cao cấp'),
(19, 18, 1, N'NARS Velvet Matte', 700000, 35, 'nars1.jpg', N'Son lì'),
(20, 19, 6, N'Bbia Last Velvet Lip', 180000, 90, 'bbia1.jpg', N'Son kem lì'),

(21, 20, 4, N'Shiseido Lip Balm', 350000, 50, 'shiseido1.jpg', N'Son dưỡng'),
(22, 22, 44, N'Rare Beauty Lip Souffle', 500000, 45, 'rare1.jpg', N'Son kem'),
(23, 23, 40, N'Pat McGrath MatteTrance', 950000, 25, 'pat1.jpg', N'Son cao cấp'),
(24, 24, 44, N'Huda Beauty Liquid Matte', 650000, 30, 'huda1.jpg', N'Son kem lì'),
(25, 25, 40, N'Charlotte Tilbury Matte', 850000, 35, 'ct1.jpg', N'Son luxury'),

(26, 26, 40, N'Tom Ford Lip Color', 1200000, 20, 'tf1.jpg', N'Son siêu cao cấp'),
(27, 27, 44, N'Bobbi Brown Crushed Lip', 750000, 30, 'bbrown1.jpg', N'Son kem'),
(28, 28, 40, N'Estée Lauder Pure Color', 800000, 25, 'el1.jpg', N'Son cao cấp'),
(29, 29, 40, N'Givenchy Le Rouge', 900000, 20, 'givenchy1.jpg', N'Son luxury'),
(30, 30, 40, N'Burberry Kisses Lipstick', 850000, 20, 'burberry1.jpg', N'Son cao cấp');
SET IDENTITY_INSERT SanPham OFF

SET IDENTITY_INSERT PhieuNhap ON;

INSERT INTO PhieuNhap(ID, NhanVienID, HangSanXuatID, NgayLap, GhiChuPhieuNhap) VALUES
(1, 1, 2,  '2026-01-01', N'Nhập hàng MAC'),
(2, 2, 6,  '2026-01-05', N'Nhập Black Rouge'),
(3, 3, 7,  '2026-01-10', N'Nhập Romand'),
(4, 2, 1,  '2026-01-15', N'Nhập 3CE'),
(5, 3, 10, '2026-01-20', N'Nhập Peripera');
SET IDENTITY_INSERT PhieuNhap OFF;

SET IDENTITY_INSERT ChiTietPhieuNhap ON;

INSERT INTO ChiTietPhieuNhap(ID, PhieuNhapID, SanPhamID, SoLuongNhap, DonGiaNhap, HanSuDung) VALUES

-- Phiếu 1 (MAC)
(1, 1, 1, 100, 400000,'2027-12-11'),
(2, 1, 6, 80, 180000, '2030-11-12'),

-- Phiếu 2 (Black Rouge)
(3, 2, 2, 150, 120000, '2030-02-12'),
(4, 2, 20, 120, 130000,'2028-10-12'),

-- Phiếu 3 (Romand)
(5, 3, 3, 200, 150000, '2030-11-01'),
(6, 3, 12, 90, 160000,'2030-09-12'),

-- Phiếu 4 (3CE)
(7, 4, 4, 110, 250000, '2029-05-12'),
(8, 4, 13, 95, 170000, '2027-01-02'),

-- Phiếu 5 (Peripera)
(9, 5, 5, 130, 140000, '2026-11-14'),
(10, 5, 10, 100, 120000, '2030-11-06');

SET IDENTITY_INSERT ChiTietPhieuNhap OFF;


SET IDENTITY_INSERT HoaDon ON;
INSERT INTO HoaDon(ID, NhanVienID, KhachHangID, NgayLap, GhiChuHoaDon) VALUES
(1, 2, 1, '2026-03-01', N'Mua son MAC'),
(2, 3, 2, '2026-02-04', N'Mua Black Rouge'),
(3, 2, 3, '2026-06-07', N'Mua Romand'),
(4, 1, 4,  '2026-12-03', N'Mua 3CE'),
(5, 3, 5, '2026-2-14', N'Mua Peripera'),
(6, 3, 6,  '2026-5-01', N'Mua Maybelline'),
(7, 1, 7,  '2026-08-01', N'Mua Dior'),
(8, 3, 8,  '2026-03-01', N'Mua Colorkey'),
(9, 2, 9,  '2026-03-01', N'Mua Laneige'),
(10, 2, 10,  '2026-03-01', N'Mua Fenty Beauty');
SET IDENTITY_INSERT HoaDon OFF;

SET IDENTITY_INSERT HoaDon_ChiTiet ON;
INSERT INTO HoaDon_ChiTiet(ID, HoaDonID, SanPhamID, SoLuongBan, DonGiaBan) VALUES

-- HĐ 1
(1, 1, 1, 2, 550000),
(2, 1, 4, 1, 320000),

-- HĐ 2
(3, 2, 2, 1, 180000),
(4, 2, 20, 2, 180000),

-- HĐ 3
(5, 3, 3, 3, 200000),

-- HĐ 4
(6, 4, 4, 2, 320000),

-- HĐ 5
(7, 5, 5, 1, 170000),
(8, 5, 10, 2, 150000),

-- HĐ 6
(9, 6, 6, 2, 220000),

-- HĐ 7
(10, 7, 7, 1, 900000),

-- HĐ 8
(11, 8, 10, 3, 150000),

-- HĐ 9
(12, 9, 14, 1, 450000),

-- HĐ 10
(13, 10, 18, 2, 600000);

SET IDENTITY_INSERT HoaDon_ChiTiet OFF;

INSERT INTO TonKho (SanPhamID, SoLuongTon, NgayCapNhat, Loai, SoLuongThayDoi)
VALUES
(1, 50, '2026-04-01', N'KhoiTao', 50),
(2, 100, '2026-04-01', N'KhoiTao', 100),
(3, 80, '2026-04-01', N'KhoiTao', 80);

-- Nhập kho (cộng tồn)
UPDATE SanPham
SET SoLuong = SoLuong + 3
WHERE ID = 1;

-- Ghi log nhập kho
INSERT INTO TonKho (SanPhamID, SoLuongTon, NgayCapNhat, Loai, SoLuongThayDoi)
VALUES (1, 51, '2026-04-02', N'Nhap', 3);

--xuat kho
-- Trừ kho
UPDATE SanPham
SET SoLuong = SoLuong - 2
WHERE ID = 1;

-- Ghi log xuất kho
INSERT INTO TonKho (SanPhamID, SoLuongTon, NgayCapNhat, Loai, SoLuongThayDoi)
VALUES (1, 48, '2026-04-03', N'Xuat', -2);

INSERT INTO ThongKe
(
    ThoiGian,
    TongSoHoaDon,
    TongSoSanPhamBan,
    TongDoanhThu,
    TongSoPhieuNhap,
    TongSoSanPhamNhap,
    TongTienNhap,
    TongSanPhamTon
)
SELECT
    '2026-04-05',

    (SELECT COUNT(*) FROM HoaDon),
    (SELECT ISNULL(SUM(SoLuongBan), 0) FROM HoaDon_ChiTiet),
    (SELECT ISNULL(SUM(SoLuongBan * DonGiaBan), 0) FROM HoaDon_ChiTiet),
    (SELECT COUNT(*) FROM PhieuNhap),
    (SELECT ISNULL(SUM(SoLuongNhap), 0) FROM ChiTietPhieuNhap),
    (SELECT ISNULL(SUM(SoLuongNhap * DonGiaNhap), 0) FROM ChiTietPhieuNhap),
    (SELECT ISNULL(SUM(SoLuong), 0) FROM SanPham);

	INSERT INTO NhatKy_SanPham(SanPhamID, TaiKhoanID, HanhDong, ThoiGian, NoiDungCu, NoiDungMoi)VALUES
(1, 1, N'Thêm', '2026-04-01', NULL, N'Tên: MAC Ruby Woo, SL: 50'),
(1, 1, N'Nhập', '2026-04-02', N'SL: 50', N'SL: 250'),
(1, 2, N'Xuất', '2026-04-03', N'SL: 250', N'SL: 248'),
(2, 1, N'Sửa', '2026-04-04', N'Giá: 180000', N'Giá: 200000'),
(3, 1, N'Xóa', '2026-04-05', N'SP Romand tồn tại', NULL);

INSERT INTO NhatKy_HoaDon(HoaDonID, TaiKhoanID, HanhDong, ThoiGian, GhiChu, NoiDungCu, NoiDungMoi)VALUES
(1, 1, N'Thêm', '2026-03-01', N'Tạo hóa đơn', NULL, N'Hóa đơn mới tạo'),
(2, 2, N'Thêm', '2026-03-02', N'Tạo hóa đơn', NULL, N'Hóa đơn mới tạo'),
(1, 1, N'Sửa', '2026-03-03', N'Cập nhật hóa đơn', N'SL=1', N'SL=2'),
(3, 3, N'Thêm', '2026-03-04', N'Bán hàng', NULL, N'Hóa đơn mới'),
(2, 2, N'Xóa', '2026-03-05', N'Hủy hóa đơn', N'Hóa đơn tồn tại', NULL);

--SELECT * FROM NhanVien;
--SELECT * FROM HoaDon;