CREATE DATABASE QuanLySinhVien;
GO
USE QuanLySinhVien;
GO

-- Tạo bảng Khoa
CREATE TABLE Khoa (
    MaKhoa NVARCHAR(10) PRIMARY KEY,
    TenKhoa NVARCHAR(100)
);

-- Tạo bảng Lớp
CREATE TABLE Lop (
    MaLop NVARCHAR(10) PRIMARY KEY,
    TenLop NVARCHAR(100),
    MaKhoa NVARCHAR(10),
    FOREIGN KEY (MaKhoa) REFERENCES Khoa(MaKhoa)
);

-- Tạo bảng SinhVien
CREATE TABLE SinhVien (
    MaSV CHAR(5) PRIMARY KEY,
    HoTen NVARCHAR(100),
    NgaySinh DATE,
    GioiTinh NVARCHAR(5),
    DiaChi NVARCHAR(200),
    SoDT NVARCHAR(15),
    Email NVARCHAR(100),
    MaLop NVARCHAR(10),
    FOREIGN KEY (MaLop) REFERENCES Lop(MaLop)
);

-- Dữ liệu Khoa
INSERT INTO Khoa VALUES
('CNTT', N'Công nghệ thông tin'),
('QTKD', N'Quản trị kinh doanh'),
('DTVT', N'Điện tử viễn thông');

-- Dữ liệu Lớp
INSERT INTO Lop VALUES
('CNTT01', N'Lớp CNTT 01', 'CNTT'),
('CNTT02', N'Lớp CNTT 02', 'CNTT'),
('QTKD01', N'Lớp QTKD 01', 'QTKD'),
('QTKD02', N'Lớp QTKD 02', 'QTKD'),
('DTVT01', N'Lớp ĐTVT 01', 'DTVT'),
('DTVT02', N'Lớp ĐTVT 02', 'DTVT');

------------------------------------------------------
-- Sinh viên CNTT01 (10001 - 10010)
------------------------------------------------------
INSERT INTO SinhVien VALUES
('10001', N'Nguyễn Văn An', '2002-05-12', N'Nam', N'Hà Nội', '0912345678', 'an01@gmail.com', 'CNTT01'),
('10002', N'Trần Thị Bình', '2003-03-22', N'Nữ', N'Hải Phòng', '0912345679', 'binh02@gmail.com', 'CNTT01'),
('10003', N'Lê Văn Cường', '2002-11-05', N'Nam', N'Nam Định', '0912345680', 'cuong03@gmail.com', 'CNTT01'),
('10004', N'Hoàng Thị Dung', '2002-07-18', N'Nữ', N'Thanh Hóa', '0912345681', 'dung04@gmail.com', 'CNTT01'),
('10005', N'Phạm Văn Hùng', '2003-09-09', N'Nam', N'Nghệ An', '0912345682', 'hung05@gmail.com', 'CNTT01'),
('10006', N'Ngô Thị Hoa', '2002-01-29', N'Nữ', N'Hà Nội', '0912345683', 'hoa06@gmail.com', 'CNTT01'),
('10007', N'Bùi Văn Khánh', '2003-02-14', N'Nam', N'Hà Nam', '0912345684', 'khanh07@gmail.com', 'CNTT01'),
('10008', N'Đỗ Thị Lan', '2002-12-01', N'Nữ', N'Hưng Yên', '0912345685', 'lan08@gmail.com', 'CNTT01'),
('10009', N'Trịnh Văn Minh', '2002-06-30', N'Nam', N'Hà Nội', '0912345686', 'minh09@gmail.com', 'CNTT01'),
('10010', N'Lưu Thị Nga', '2003-10-25', N'Nữ', N'Hải Dương', '0912345687', 'nga10@gmail.com', 'CNTT01');

------------------------------------------------------
-- Sinh viên CNTT02 (10011 - 10020)
------------------------------------------------------
INSERT INTO SinhVien VALUES
('10011', N'Nguyễn Văn Phúc', '2002-08-08', N'Nam', N'Hà Nội', '0912345688', 'phuc11@gmail.com', 'CNTT02'),
('10012', N'Trần Thị Quỳnh', '2003-01-17', N'Nữ', N'Hà Nội', '0912345689', 'quynh12@gmail.com', 'CNTT02'),
('10013', N'Lê Văn Sơn', '2002-04-04', N'Nam', N'Ninh Bình', '0912345690', 'son13@gmail.com', 'CNTT02'),
('10014', N'Hoàng Thị Trang', '2002-09-12', N'Nữ', N'Hải Phòng', '0912345691', 'trang14@gmail.com', 'CNTT02'),
('10015', N'Phạm Văn Tuấn', '2003-07-23', N'Nam', N'Hà Nội', '0912345692', 'tuan15@gmail.com', 'CNTT02'),
('10016', N'Ngô Thị Vân', '2002-02-11', N'Nữ', N'Hải Dương', '0912345693', 'van16@gmail.com', 'CNTT02'),
('10017', N'Bùi Văn Việt', '2002-03-27', N'Nam', N'Hưng Yên', '0912345694', 'viet17@gmail.com', 'CNTT02'),
('10018', N'Đỗ Thị Yến', '2003-06-06', N'Nữ', N'Hà Nam', '0912345695', 'yen18@gmail.com', 'CNTT02'),
('10019', N'Trịnh Văn Hoàng', '2002-12-20', N'Nam', N'Hà Nội', '0912345696', 'hoang19@gmail.com', 'CNTT02'),
('10020', N'Lưu Thị Mai', '2002-05-15', N'Nữ', N'Hà Nội', '0912345697', 'mai20@gmail.com', 'CNTT02');

------------------------------------------------------
-- Sinh viên QTKD01 (10021 - 10030)
------------------------------------------------------
INSERT INTO SinhVien VALUES
('10021', N'Nguyễn Hữu Lâm', '2002-03-19', N'Nam', N'Hà Nội', '0912345698', 'lam21@gmail.com', 'QTKD01'),
('10022', N'Trần Thị Hạnh', '2003-07-28', N'Nữ', N'Hải Phòng', '0912345699', 'hanh22@gmail.com', 'QTKD01'),
('10023', N'Lê Văn Hòa', '2002-11-15', N'Nam', N'Hà Nam', '0912345700', 'hoa23@gmail.com', 'QTKD01'),
('10024', N'Hoàng Minh Đức', '2002-09-05', N'Nam', N'Hà Nội', '0912345701', 'duc24@gmail.com', 'QTKD01'),
('10025', N'Phạm Thị Thảo', '2003-04-01', N'Nữ', N'Hà Nội', '0912345702', 'thao25@gmail.com', 'QTKD01'),
('10026', N'Ngô Văn Tài', '2002-10-14', N'Nam', N'Nghệ An', '0912345703', 'tai26@gmail.com', 'QTKD01'),
('10027', N'Bùi Thị Phương', '2003-06-07', N'Nữ', N'Thanh Hóa', '0912345704', 'phuong27@gmail.com', 'QTKD01'),
('10028', N'Đỗ Văn Long', '2002-02-25', N'Nam', N'Hà Nội', '0912345705', 'long28@gmail.com', 'QTKD01'),
('10029', N'Trịnh Thị Thu', '2003-08-19', N'Nữ', N'Hải Dương', '0912345706', 'thu29@gmail.com', 'QTKD01'),
('10030', N'Lưu Văn Nam', '2002-12-30', N'Nam', N'Hà Nội', '0912345707', 'nam30@gmail.com', 'QTKD01');

------------------------------------------------------
-- Sinh viên QTKD02 (10031 - 10040)
------------------------------------------------------
INSERT INTO SinhVien VALUES
('10031', N'Nguyễn Văn Thắng', '2002-01-10', N'Nam', N'Hà Nội', '0912345708', 'thang31@gmail.com', 'QTKD02'),
('10032', N'Trần Thị Liên', '2003-03-21', N'Nữ', N'Hà Nội', '0912345709', 'lien32@gmail.com', 'QTKD02'),
('10033', N'Lê Văn Giang', '2002-07-12', N'Nam', N'Hà Nam', '0912345710', 'giang33@gmail.com', 'QTKD02'),
('10034', N'Hoàng Thị Ngọc', '2002-09-23', N'Nữ', N'Thanh Hóa', '0912345711', 'ngoc34@gmail.com', 'QTKD02'),
('10035', N'Phạm Văn Thái', '2003-05-03', N'Nam', N'Hà Nội', '0912345712', 'thai35@gmail.com', 'QTKD02'),
('10036', N'Ngô Thị Huyền', '2002-11-18', N'Nữ', N'Hà Nội', '0912345713', 'huyen36@gmail.com', 'QTKD02'),
('10037', N'Bùi Văn Hải', '2003-06-22', N'Nam', N'Hải Dương', '0912345714', 'hai37@gmail.com', 'QTKD02'),
('10038', N'Đỗ Thị Thuỷ', '2002-04-14', N'Nữ', N'Hải Phòng', '0912345715', 'thuy38@gmail.com', 'QTKD02'),
('10039', N'Trịnh Văn Khôi', '2003-02-28', N'Nam', N'Hà Nội', '0912345716', 'khoi39@gmail.com', 'QTKD02'),
('10040', N'Lưu Thị Lan Anh', '2002-08-08', N'Nữ', N'Ninh Bình', '0912345717', 'lananh40@gmail.com', 'QTKD02');

------------------------------------------------------
-- Sinh viên DTVT01 (10041 - 10050)
------------------------------------------------------
INSERT INTO SinhVien VALUES
('10041', N'Nguyễn Văn Kiên', '2002-05-09', N'Nam', N'Hà Nội', '0912345718', 'kien41@gmail.com', 'DTVT01'),
('10042', N'Trần Thị Hồng', '2003-07-30', N'Nữ', N'Hải Phòng', '0912345719', 'hong42@gmail.com', 'DTVT01'),
('10043', N'Lê Văn Lực', '2002-03-11', N'Nam', N'Hà Nam', '0912345720', 'luc43@gmail.com', 'DTVT01'),
('10044', N'Hoàng Thị Nhung', '2002-09-15', N'Nữ', N'Thanh Hóa', '0912345721', 'nhung44@gmail.com', 'DTVT01'),
('10045', N'Phạm Văn Đạt', '2003-01-22', N'Nam', N'Hà Nội', '0912345722', 'dat45@gmail.com', 'DTVT01'),
('10046', N'Ngô Thị Thúy', '2002-11-07', N'Nữ', N'Hà Nội', '0912345723', 'thuy46@gmail.com', 'DTVT01'),
('10047', N'Bùi Văn Hào', '2003-06-16', N'Nam', N'Hải Dương', '0912345724', 'hao47@gmail.com', 'DTVT01'),
('10048', N'Đỗ Văn Toàn', '2002-02-03', N'Nam', N'Hưng Yên', '0912345725', 'toan48@gmail.com', 'DTVT01'),
('10049', N'Trịnh Thị Hòa', '2003-08-29', N'Nữ', N'Hà Nội', '0912345726', 'hoa49@gmail.com', 'DTVT01'),
('10050', N'Lưu Văn Cảnh', '2002-12-12', N'Nam', N'Ninh Bình', '0912345727', 'canh50@gmail.com', 'DTVT01');

------------------------------------------------------
-- Sinh viên DTVT02 (10051 - 10060)
------------------------------------------------------
INSERT INTO SinhVien VALUES
('10051', N'Nguyễn Văn Tùng', '2002-07-21', N'Nam', N'Hà Nội', '0912345728', 'tung51@gmail.com', 'DTVT02'),
('10052', N'Trần Thị Mai', '2003-03-14', N'Nữ', N'Hải Phòng', '0912345729', 'mai52@gmail.com', 'DTVT02'),
('10053', N'Lê Văn Dũng', '2002-11-01', N'Nam', N'Hà Nam', '0912345730', 'dung53@gmail.com', 'DTVT02'),
('10054', N'Hoàng Thị Thanh', '2002-09-25', N'Nữ', N'Hà Nội', '0912345731', 'thanh54@gmail.com', 'DTVT02'),
('10055', N'Phạm Văn Nam', '2003-02-12', N'Nam', N'Thanh Hóa', '0912345732', 'nam55@gmail.com', 'DTVT02'),
('10056', N'Ngô Thị Yến', '2002-10-19', N'Nữ', N'Hải Dương', '0912345733', 'yen56@gmail.com', 'DTVT02'),
('10057', N'Bùi Văn Quân', '2003-06-03', N'Nam', N'Ninh Bình', '0912345734', 'quan57@gmail.com', 'DTVT02'),
('10058', N'Đỗ Văn Bình', '2002-04-27', N'Nam', N'Hưng Yên', '0912345735', 'binh58@gmail.com', 'DTVT02'),
('10059', N'Trịnh Thị Hằng', '2003-05-17', N'Nữ', N'Hà Nội', '0912345736', 'hang59@gmail.com', 'DTVT02'),
('10060', N'Lưu Văn Sơn', '2002-08-05', N'Nam', N'Hà Nội', '0912345737', 'son60@gmail.com', 'DTVT02');
