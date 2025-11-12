USE QLBS;

DELETE FROM ChiTietPhieuNhap;
DELETE FROM PhieuNhap;
DELETE FROM ChiTietHoaDon;
DELETE FROM HoaDon;
DELETE FROM Sach;
DELETE FROM TacGia;
DELETE FROM NhaXuatBan;
DELETE FROM TheLoai;
DELETE FROM NhanVien;
DELETE FROM KhachHang;

-- Reset identity
IF EXISTS (SELECT * FROM sys.identity_columns WHERE OBJECT_NAME(OBJECT_ID) = 'ChiTietPhieuNhap' AND last_value IS NOT NULL)
	DBCC CHECKIDENT('ChiTietPhieuNhap', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns WHERE OBJECT_NAME(OBJECT_ID) = 'PhieuNhap' AND last_value IS NOT NULL)
	DBCC CHECKIDENT('PhieuNhap', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns WHERE OBJECT_NAME(OBJECT_ID) = 'ChiTietHoaDon' AND last_value IS NOT NULL)
	DBCC CHECKIDENT('ChiTietHoaDon', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns WHERE OBJECT_NAME(OBJECT_ID) = 'HoaDon' AND last_value IS NOT NULL)
	DBCC CHECKIDENT('HoaDon', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns WHERE OBJECT_NAME(OBJECT_ID) = 'Sach' AND last_value IS NOT NULL)
	DBCC CHECKIDENT('Sach', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns WHERE OBJECT_NAME(OBJECT_ID) = 'TacGia' AND last_value IS NOT NULL)
	DBCC CHECKIDENT('TacGia', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns WHERE OBJECT_NAME(OBJECT_ID) = 'NhaXuatBan' AND last_value IS NOT NULL)
	DBCC CHECKIDENT('NhaXuatBan', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns WHERE OBJECT_NAME(OBJECT_ID) = 'TheLoai' AND last_value IS NOT NULL)
	DBCC CHECKIDENT('TheLoai', RESEED, 0);

IF EXISTS (SELECT * FROM sys.identity_columns WHERE OBJECT_NAME(OBJECT_ID) = 'NhanVien' AND last_value IS NOT NULL)
	DBCC CHECKIDENT('NhanVien', RESEED, 0);
	
IF EXISTS (SELECT * FROM sys.identity_columns WHERE OBJECT_NAME(OBJECT_ID) = 'KhachHang' AND last_value IS NOT NULL)
	DBCC CHECKIDENT('KhachHang', RESEED, 0);

SET IDENTITY_INSERT NhaXuatBan ON
INSERT INTO NhaXuatBan(ID, TenNhaXuatBan, DiaChi) VALUES
(1, N'Nhà xuất bản Trẻ', N'TP Hồ Chí Minh'),
(2, N'Nhà xuất bản Văn học', N'TP Hồ Chí Minh'),
(3, N'Nhà xuất bản Hội Nhà văn', N'Hà Nội'),
(4, N'Nhà xuất bản Kim Đồng', N'Hà Nội'),
(5, N'Nhà xuất bản Phụ nữ Việt Nam', N'Hà Nội'),
(6, N'Nhà xuất bản Lao Động', N'TP Hồ Chí Minh'),
(7, N'Nhà xuất bản Tổng hợp TP.HCM', N'TP Hồ Chí Minh');
SET IDENTITY_INSERT NhaXuatBan OFF

SET IDENTITY_INSERT TacGia ON
INSERT INTO TacGia(ID, TenTacGia, DiaChi) VALUES
(1, N'Nguyễn Nhật Ánh', N'Quảng Nam'),
(2, N'Văn Thùy', N'Quảng Nam'),
(3, N'Vũ Trọng Phụng', N'Hà Nội'),
(4, N'Nguyễn Đình Tú', N'Hà Nội'),
(5, N'Nguyễn Huy Hoàng', N'Hà Nội'),
(6, N'Thái Bá Lợi', N'Nghệ An'),
(7, N'Thạch Lam', N'Hà Nội'),
(8, N'Nam Cao', N'Hà Nam'),
(9, N'Tố Hữu', N'Thừa Thiên Huế'),
(10, N'Nguyễn Khoa Điềm', N'Thừa Thiên Huế'),
(11, N'Tô Hoài', N'Hà Nội'),
(12, N'Nguyễn Dữ', N'Nghệ An'),
(13, N'Nguyên Ngọc', N'Phú Thọ'),
(14, N'Kim Lân', N'Quảng Trị'),
(15, N'Lưu Quang Vũ', N'Phú Thọ'),
(16, N'Nguyễn Du', N'Hà Tĩnh'),
(17, N'Ngô Tất Tố', N'Nghệ An');
SET IDENTITY_INSERT TacGia OFF

SET IDENTITY_INSERT TheLoai ON
INSERT INTO TheLoai(ID, TenTheLoai) VALUES
(1, N'Văn học'),
(2, N'Khoa học'),
(3, N'Giáo trình'),
(4, N'Tham khảo'),
(5, N'Nghệ thuật'),
(6, N'Điện tử'),
(7, N'Tiểu thuyết'),
(8, N'Truyện ngắn'),
(9, N'Thơ'),
(10, N'Kịch'),
(11, N'Khoa học và kỹ thuật'),
(12, N'Lịch sử'),
(13, N'Phóng sự'),
(14, N'Du lịch'),
(15, N'Tiểu sử và tự truyện'),
(16, N'Thiếu nhi');
SET IDENTITY_INSERT TheLoai OFF

INSERT INTO NhanVien(HoVaTen, DienThoai, DiaChi, TenDangNhap, MatKhau, QuyenHan) VALUES
(N'Trần Văn Minh', '0987654321', N'An Giang', 'quantrivien', '$2a$11$nRAupMYri0B7gIFa1k1YHeM/qtXNGbTIvvmCpA0fkbd3XcPP4G4Gm', N'Quản trị viên'),
(N'Nguyễn Thị Thùy', '0987654312', N'Cần Thơ', 'nhanvienqls', '$2a$11$CGEensMfDfYKIFfpDfuLouoW1qtJI/YDpmTBD4If98pe0nIVMiDZG', N'Quản lý sách'),
(N'Lê Thị Bảo Ngọc', '0987652367', N'Đồng tháp', 'nhanvientk', '$2a$11$TvitrKU0QjNwwfZQ0FyfXuKNm1AENnOpW4N7qHUHs9ap5vqqnAEwy', N'Báo cáo thống kê');

INSERT INTO KhachHang(HoVaTen, DienThoai, DiaChi) VALUES
(N'Huỳnh Thị Ngân', '0987654333', N'Long Xuyên'),
(N'Võ Văn Đông', '0987654444', N'Đồng Tháp'),
(N'Trần Thảo My', '0987655555', N'Long An');

SET IDENTITY_INSERT Sach ON
INSERT INTO Sach(ID, TheLoaiID, NhaXuatBanID, TacGiaID,TenSach, SoLuong, DonGia, HinhAnh) VALUES
(1, 7, 1, 1,N'Mắt biếc', 100, 70000, 'no-image.jpg'),
(2, 1, 2, 3,N'Số đỏ', 100, 65000, 'no-image.jpg'),
(3, 2, 3, 4,N'Cánh đồng bất tận', 100, 70000, 'no-image.jpg'),
(4, 5, 4, 8,N'Hồ Quý Ly', 100, 120000, 'no-image.jpg'),
(5, 7, 5, 2,N'Bão táp triều Trần (Tập 1)', 100, 95000, 'no-image.jpg'),
(6, 8, 6, 9,N'Tôi thấy hoa vàng trên cỏ xanh', 100, 75000, 'no-image.jpg'),
(7, 10, 7, 2,N'Ngắn thôi, Sài Gòn ở lại', 100, 60000, 'no-image.jpg'),
(8, 11, 1, 7,N'Giông tố', 100, 70000, 'no-image.jpg'),
(9, 15, 2, 6,N'Mùa hè khắc nghiệt', 100, 85000, 'no-image.jpg'),
(10, 12, 3, 4,N'Áo lụa Hà Đông', 100, 90000, 'no-image.jpg'),
(11, 9, 4, 5,N'Đi qua mùa hạ', 100, 78000, 'no-image.jpg'),
(12, 8, 5, 8,N'Lão Hạc', 100, 45000, 'no-image.jpg'),
(13, 2, 6, 3,N'Cát bụi chân ai', 100, 65000, 'no-image.jpg'),
(14, 4, 7, 11,N'Mẫu Thượng Ngàn', 100, 70000, 'no-image.jpg'),
(15, 2, 3, 14,N'Đất nước đứng lên', 100, 82000, 'no-image.jpg'),
(16, 3, 2, 15,N'Buồn ơi chào mi', 100, 90000, 'no-image.jpg'),
(17, 8, 1, 8,N'Hà Nội băm sáu phố phường', 100, 40000, 'no-image.jpg'),
(18, 10, 5, 6,N'Biển người mênh mông', 100, 85000, 'no-image.jpg'),
(19, 14, 7, 4,N'Những đứa con trong gia đình', 100, 40000, 'no-image.jpg'),
(20, 13, 2, 5,N'Cửa hiệu giặt là', 100, 50000, 'no-image.jpg'),
(21, 5, 4, 14,N'Vợ nhặt', 100, 68000, 'no-image.jpg'),
(22, 2, 1, 3,N'Những ngọn gió Hua Tát', 100, 88000, 'no-image.jpg'),
(23, 1, 2, 16,N'Truyện Kiều', 100, 70000, 'no-image.jpg'),
(24, 7, 6, 7,N'Gánh hàng hoa', 100, 79000, 'no-image.jpg'),
(25, 9, 4, 12,N'Chuyện người con gái Nam Xương', 100, 43000, 'no-image.jpg'),
(26, 10, 5, 17,N'Tắt đèn', 100, 88000, 'no-image.jpg'),
(27, 12, 7, 3,N'Hoa xương rồng', 100, 50000, 'no-image.jpg'),
(28, 16, 2, 11,N'Dế Mèn phiêu lưu ký', 100, 92000, 'no-image.jpg'),
(29, 14, 1, 10,N'Quê nhà', 100, 85000, 'no-image.jpg'),
(30, 10, 4, 11,N'Vợ chồng A Phủ', 100, 83000, 'no-image.jpg');
SET IDENTITY_INSERT Sach OFF

SET IDENTITY_INSERT HoaDon ON
INSERT INTO HoaDon(ID, NhanVienID, KhachHangID, NgayLap) VALUES	
(1, 3, 1, '2025-01-01'),
(2, 2, 2, '2025-01-09'),
(3, 1, 3, '2025-01-15'),
(4, 2, 1, '2025-02-04'),
(5, 1, 2, '2025-02-05'),
(6, 2, 3, '2025-02-06'),
(7, 1, 1, '2025-02-07'),
(8, 2, 2, '2025-02-08'),
(9, 3, 3, '2025-02-09'),
(10, 2, 1, '2025-02-10'),
(11, 1, 2, '2025-02-11'),
(12, 2, 3, '2025-02-12'),
(13, 3, 1, '2025-02-13'),
(14, 2, 2, '2025-02-14'),
(15, 3, 3, '2025-02-15'),
(16, 2, 1, '2025-02-16'),
(17, 1, 2, '2025-02-17'),
(18, 2, 3, '2025-02-18'),
(19, 1, 1, '2025-02-19'),
(20, 2, 2, '2025-02-20'),
(21, 3, 3, '2025-02-21'),
(22, 2, 1, '2025-02-22'),
(23, 1, 2, '2025-02-23'),
(24, 2, 3, '2025-02-24'),
(25, 3, 1, '2025-02-25'),
(26, 2, 2, '2025-02-26'),
(27, 3, 3, '2025-02-27'),
(28, 2, 1, '2025-02-28'),
(29, 3, 2, '2025-03-01'),
(30, 2, 3, '2025-03-02');
SET IDENTITY_INSERT HoaDon OFF

SET IDENTITY_INSERT ChiTietHoaDon ON
INSERT INTO ChiTietHoaDon(ID, HoaDonID, SachID, SoLuongBan, DonGiaBan) VALUES	
(1, 1, 1, 1, 123000),
(2, 2, 2, 2, 222000),
(3, 3, 3, 1, 90000),
(4, 4, 4, 1, 120000),
(5, 5, 5, 2, 130000),
(6, 6, 6, 1, 140000),
(7, 7, 7, 2, 235000),
(8, 8, 8, 1, 432000),
(9, 9, 9, 2, 111000),
(10, 10, 10, 2, 250000),
(11, 11, 11, 1, 78000),
(12, 12, 12, 1, 98000),
(13, 13, 13, 2, 110000),
(14, 14, 14, 1, 220000),
(15, 15, 15, 1, 321000),
(16, 16, 16, 2, 421000),
(17, 17, 17, 1, 250000),
(18, 18, 18, 2, 320000),
(19, 19, 19, 1, 125000),
(20, 20, 20, 2, 245000),
(21, 21, 21, 1, 100000),
(22, 22, 22, 2, 120000),
(23, 23, 23, 1, 130000),
(24, 24, 24, 2, 140000),
(25, 25, 25, 1, 150000),
(26, 26, 26, 1, 190000),
(27, 27, 27, 2, 200000),
(28, 28, 28, 1, 150000),
(29, 29, 29, 2, 165000),
(30, 30, 30, 2, 456000);
SET IDENTITY_INSERT ChiTietHoaDon OFF

SET IDENTITY_INSERT PhieuNhap ON
INSERT INTO PhieuNhap(ID, NhanVienID, NgayNhap) VALUES	
(1, 3, '2025-01-01'),
(2, 2, '2025-01-09'),
(3, 3, '2025-01-15'),
(4, 2, '2025-02-04'),
(5, 1, '2025-02-05'),
(6, 2, '2025-02-06'),
(7, 3, '2025-02-07'),
(8, 2, '2025-03-08'),
(9, 1, '2025-03-09'),
(10, 2, '2025-03-10'),
(11, 3, '2025-03-11'),
(12, 2, '2025-03-12'),
(13, 1, '2025-04-13'),
(14, 2, '2025-04-14'),
(15, 1, '2025-04-15'),
(16, 2, '2025-04-16'),
(17, 3, '2025-04-17'),
(18, 2, '2025-04-18'),
(19, 1, '2025-04-19'),
(20, 2, '2025-04-20'),
(21, 3, '2025-04-21'),
(22, 2, '2025-04-22'),
(23, 1, '2025-05-23'),
(24, 2, '2025-05-24'),
(25, 3, '2025-05-25'),
(26, 2, '2025-05-26'),
(27, 1, '2025-05-27'),
(28, 2, '2025-05-28'),
(29, 3, '2025-05-01'),
(30, 2, '2025-05-02');
SET IDENTITY_INSERT PhieuNhap OFF

SET IDENTITY_INSERT ChiTietPhieuNhap ON
INSERT INTO ChiTietPhieuNhap(ID, PhieuNhapID, SachID, SoLuongNhap, DonGiaNhap) VALUES	
(1, 1, 1, 2, 178000),
(2, 2, 2, 1, 198000),
(3, 3, 3, 3, 180000),
(4, 4, 4, 1, 258000),
(5, 5, 5, 2, 128000),
(6, 6, 6, 3, 150000),
(7, 7, 7, 2, 89000),
(8, 8, 8, 1, 125000),
(9, 9, 9, 4, 220000),
(10, 10, 10, 1, 546000),
(11, 11, 11, 2, 245000),
(12, 12, 12, 2, 675000),
(13, 13, 13, 1, 100000),
(14, 14, 14, 2, 120000),
(15, 15, 15, 1, 234000),
(16, 16, 16, 1, 435000),
(17, 17, 17, 2, 453000),
(18, 18, 18, 1, 132000),
(19, 19, 19, 3, 154000),
(20, 20, 20, 2, 456000),
(21, 21, 21, 1, 90000),
(22, 22, 22, 2, 100000),
(23, 23, 23, 1, 200000),
(24, 24, 24, 2, 300000),
(25, 25, 25, 1, 125000),
(26, 26, 26, 1, 130000),
(27, 27, 27, 3, 230000),
(28, 28, 28, 1, 543000),
(29, 29, 29, 2, 290000),
(30, 30, 30, 1, 180000);
SET IDENTITY_INSERT ChiTietPhieuNhap OFF


