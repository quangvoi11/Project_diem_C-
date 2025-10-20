create database diem

use diem

-- Bảng taikhoan
CREATE TABLE taikhoan (
  id INT IDENTITY(1,1) PRIMARY KEY,
  taikhoan NVARCHAR(100) NOT NULL,
  matkhau NVARCHAR(100) NOT NULL,
  quyen NVARCHAR(100) NOT NULL,
  trangthai NVARCHAR(100) NOT NULL,
  gioithieu NVARCHAR(255),
  gioithieu2 NVARCHAR(255)
);

-- Bảng theloai
CREATE TABLE theloai (
  matheloai INT PRIMARY KEY NOT NULL,  
  tentheloai NVARCHAR(100) NOT NULL
);

-- Bảng tinchi
CREATE TABLE tinchi (
  matinchi INT PRIMARY KEY NOT NULL,  
  sotinchi INT NOT NULL
);

-- Bảng phonghoc
CREATE TABLE phonghoc (
    maphonghoc INT PRIMARY KEY NOT NULL,
    tenphong NVARCHAR(50) NOT NULL,
    soluongchongoi INT NOT NULL
);

-- Bảng hedaotao
CREATE TABLE hedaotao (
    mahedaotao INT PRIMARY KEY NOT NULL,
    tenhedaotao NVARCHAR(100) NOT NULL
);

-- Bảng hocky
CREATE TABLE hocky (
    mahocky INT PRIMARY KEY NOT NULL,
    tenhocky NVARCHAR(100) NOT NULL
);

-- Bảng khoa
CREATE TABLE khoa (
    makhoa INT PRIMARY KEY NOT NULL,
    tenkhoa NVARCHAR(100) NOT NULL
);

-- Bảng khoahoc
CREATE TABLE khoahoc (
    makhoahoc INT PRIMARY KEY NOT NULL,
    tenkhoahoc NVARCHAR(100) NOT NULL,
    nambatdau INT NOT NULL,
    namketthuc INT NOT NULL
);

-- Bảng nganh
CREATE TABLE nganh (
    manganh INT PRIMARY KEY NOT NULL,
    tennganh NVARCHAR(100) NOT NULL,
    makhoa INT NOT NULL,
    FOREIGN KEY (makhoa) REFERENCES khoa(makhoa)
);

-- Bảng giảng viên
CREATE TABLE giangvien (
    magiangvien INT PRIMARY KEY NOT NULL,
    hoten NVARCHAR(100) NOT NULL,
    ngaysinh DATE NOT NULL,
    gioitinh NVARCHAR(10) NOT NULL CHECK (gioitinh IN (N'Nam', N'Nữ')),
    diachi NVARCHAR(100) NOT NULL,
    dienthoai NVARCHAR(10) NOT NULL,
    mail NVARCHAR(100) NOT NULL,
    makhoa INT NOT NULL,
    FOREIGN KEY (makhoa) REFERENCES khoa(makhoa)
);

-- Bảng môn học
CREATE TABLE monhoc (
    mamonhoc INT PRIMARY KEY NOT NULL,
    tenmonhoc NVARCHAR(100) NOT NULL,
    matinchi INT NOT NULL,
    matheloai INT NOT NULL,
    FOREIGN KEY (matinchi) REFERENCES tinchi(matinchi),
    FOREIGN KEY (matheloai) REFERENCES theloai(matheloai)
);

-- Bảng lớp
CREATE TABLE lop (
    malop INT PRIMARY KEY NOT NULL,
    tenlop NVARCHAR(100) NOT NULL,
    manganh INT NOT NULL,
    makhoahoc INT NOT NULL,
    mahedaotao INT NOT NULL,
    FOREIGN KEY (manganh) REFERENCES nganh(manganh),
    FOREIGN KEY (makhoahoc) REFERENCES khoahoc(makhoahoc),
    FOREIGN KEY (mahedaotao) REFERENCES hedaotao(mahedaotao)
);

-- Bảng sinh viên
CREATE TABLE sinhvien (
    masinhvien INT PRIMARY KEY NOT NULL,
    hoten NVARCHAR(100) NOT NULL,
    ngaysinh DATE NOT NULL,
    gioitinh NVARCHAR(10) NOT NULL CHECK (gioitinh IN (N'Nam', N'Nữ')),
    diachi NVARCHAR(100) NOT NULL,
    dienthoai NVARCHAR(10) NOT NULL,
    mail NVARCHAR(100) NOT NULL,
    malop INT NOT NULL,
    FOREIGN KEY (malop) REFERENCES lop(malop)
);

-- Bảng phân công giảng dạy
CREATE TABLE phancong (
    maphancong INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    magiangvien INT NOT NULL,
    mamonhoc INT NOT NULL,
    mahocky INT NOT NULL,
    maphonghoc INT NOT NULL,
    FOREIGN KEY (magiangvien) REFERENCES giangvien(magiangvien),
    FOREIGN KEY (mamonhoc) REFERENCES monhoc(mamonhoc),
    FOREIGN KEY (mahocky) REFERENCES hocky(mahocky),
    FOREIGN KEY (maphonghoc) REFERENCES phonghoc(maphonghoc)
);

-- Bảng lịch sử điểm
CREATE TABLE lichsudiem (
    ID INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    masinhvien INT NOT NULL,
    mahocky INT NOT NULL,
    mamonhoc INT NOT NULL,
    diemcu DECIMAL(4,2) NOT NULL CHECK (diemcu BETWEEN 0 AND 10),
    diemmoi DECIMAL(4,2) NOT NULL CHECK (diemmoi BETWEEN 0 AND 10),
    nguoicapnhat NVARCHAR(100) NOT NULL,
    ngaycapnhat DATETIME DEFAULT GETDATE() NOT NULL,
    FOREIGN KEY (masinhvien) REFERENCES sinhvien(masinhvien),
    FOREIGN KEY (mahocky) REFERENCES hocky(mahocky),
    FOREIGN KEY (mamonhoc) REFERENCES monhoc(mamonhoc)
);

-- Bảng khen thưởng
CREATE TABLE khenthuong (
    ID INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    masinhvien INT NOT NULL,
    mahocky INT NOT NULL,
    mamonhoc INT NOT NULL,
    loaikhenthuong NVARCHAR(100) NOT NULL,
    lydo NVARCHAR(255),
    FOREIGN KEY (masinhvien) REFERENCES sinhvien(masinhvien),
    FOREIGN KEY (mahocky) REFERENCES hocky(mahocky),
    FOREIGN KEY (mamonhoc) REFERENCES monhoc(mamonhoc)
);


-- Bảng điểm
CREATE TABLE bangdiem (
    madiem INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
    masinhvien INT NOT NULL,
    mahocky INT NOT NULL,
    mamonhoc INT NOT NULL,
    diemchuyencan DECIMAL(4,2) NOT NULL CHECK (diemchuyencan BETWEEN 0 AND 10),
    diemgiuaky DECIMAL(4,2) NOT NULL CHECK (diemgiuaky BETWEEN 0 AND 10),
    diemketthuc DECIMAL(4,2) CHECK (diemketthuc BETWEEN 0 AND 10),
    diemtongket DECIMAL(4,2), 
    diemchu AS (
        CASE 
            WHEN (diemchuyencan * 0.1 + diemgiuaky * 0.3 + diemketthuc * 0.6) >= 8.5 THEN 'A' 
            WHEN (diemchuyencan * 0.1 + diemgiuaky * 0.3 + diemketthuc * 0.6) >= 8 THEN 'B+'
            WHEN (diemchuyencan * 0.1 + diemgiuaky * 0.3 + diemketthuc * 0.6) >= 7 THEN 'B'
            WHEN (diemchuyencan * 0.1 + diemgiuaky * 0.3 + diemketthuc * 0.6) >= 6.5 THEN 'C+'
            WHEN (diemchuyencan * 0.1 + diemgiuaky * 0.3 + diemketthuc * 0.6) >= 5.5 THEN 'C'
            WHEN (diemchuyencan * 0.1 + diemgiuaky * 0.3 + diemketthuc * 0.6) >= 5 THEN 'D+'
            WHEN (diemchuyencan * 0.1 + diemgiuaky * 0.3 + diemketthuc * 0.6) >= 4 THEN 'D'
            ELSE 'F' 
        END
    ) PERSISTED,
	lanthi INT DEFAULT 1 NOT NULL,
    FOREIGN KEY (masinhvien) REFERENCES sinhvien(masinhvien),
    FOREIGN KEY (mahocky) REFERENCES hocky(mahocky),
    FOREIGN KEY (mamonhoc) REFERENCES monhoc(mamonhoc)
);
ALTER TABLE bangdiem ADD UNIQUE (masinhvien, mamonhoc);

-- Trigger cập nhật diemtongket tự động
CREATE TRIGGER trg_update_diemtongket
ON bangdiem
AFTER INSERT, UPDATE
AS
BEGIN
    UPDATE b
    SET b.diemtongket = i.diemchuyencan * 0.1 + i.diemgiuaky * 0.3 + i.diemketthuc * 0.6
    FROM bangdiem b
    INNER JOIN inserted i ON b.madiem = i.madiem;
END;

-- Thêm dữ liệu vào bảng taikhoan
INSERT INTO taikhoan (taikhoan, matkhau, quyen, trangthai, gioithieu, gioithieu2) 
VALUES 
('admin', '1', 'ADMIN', 'ACTIVE', N'Admin system', N'Admin panel'),
('giangvien1', '1', 'TEACHER', 'ACTIVE', N'GV toán', N'Khoa Toán'),
('giangvien2', '1', 'TEACHER', 'ACTIVE', N'GV lý', N'Khoa Vật lý'),
('sinhvien1', '1', 'STUDENT', 'ACTIVE', N'SV năm nhất', N'Lớp CNTT1'),
('sinhvien2', '1', 'STUDENT', 'ACTIVE', N'SV năm hai', N'Lớp CNTT2');

-- Thêm dữ liệu vào bảng theloai
INSERT INTO theloai (matheloai, tentheloai) 
VALUES 
(1, N'Cơ bản'),
(2, N'Nâng cao'),
(3, N'Chuyên ngành'),
(4, N'Đại cương'),
(5, N'Lý luận');

-- Thêm dữ liệu vào bảng tinchi
INSERT INTO tinchi (matinchi, sotinchi) 
VALUES 
(1, 2),
(2, 3),
(3, 4),
(4, 5),
(5, 3);

-- Thêm dữ liệu vào bảng phonghoc
INSERT INTO phonghoc (maphonghoc, tenphong, soluongchongoi) 
VALUES 
(101, N'Phòng A1', 40),
(102, N'Phòng A2', 35),
(103, N'Phòng B1', 50),
(104, N'Phòng B2', 45),
(105, N'Phòng C1', 60);

-- Thêm dữ liệu vào bảng hedaotao
INSERT INTO hedaotao (mahedaotao, tenhedaotao) 
VALUES 
(1, N'Chính quy'),
(2, N'Tại chức'),
(3, N'Liên thông'),
(4, N'Đào tạo từ xa'),
(5, N'Vừa học vừa làm');

-- Thêm dữ liệu vào bảng hocky
INSERT INTO hocky (mahocky, tenhocky) 
VALUES 
(1, N'Học kỳ 1'),
(2, N'Học kỳ 2'),
(3, N'Học kỳ 3'),
(4, N'Học kỳ 4'),
(5, N'Học kỳ hè');

-- Thêm dữ liệu vào bảng khoa
INSERT INTO khoa (makhoa, tenkhoa) 
VALUES 
(1, N'Khoa CNTT'),
(2, N'Khoa Điện tử'),
(3, N'Khoa Cơ khí'),
(4, N'Khoa Kinh tế'),
(5, N'Khoa Ngoại ngữ');

-- Thêm dữ liệu vào bảng khoahoc
INSERT INTO khoahoc (makhoahoc, tenkhoahoc, nambatdau, namketthuc) 
VALUES 
(1, N'Khóa 2020-2024', 2020, 2024),
(2, N'Khóa 2021-2025', 2021, 2025),
(3, N'Khóa 2022-2026', 2022, 2026),
(4, N'Khóa 2023-2027', 2023, 2027),
(5, N'Khóa 2024-2028', 2024, 2028);

-- Thêm dữ liệu vào bảng nganh
INSERT INTO nganh (manganh, tennganh, makhoa) 
VALUES 
(1, N'Kỹ thuật phần mềm', 1),
(2, N'Khoa học máy tính', 1),
(3, N'Công nghệ thông tin', 1),
(4, N'Hệ thống nhúng', 2),
(5, N'Tài chính ngân hàng', 4);

-- Thêm dữ liệu vào bảng giangvien
INSERT INTO giangvien (magiangvien, hoten, ngaysinh, gioitinh, diachi, dienthoai, mail, makhoa) 
VALUES 
(1, N'Nguyễn Văn A','2002-05-14', 'Nam', N'Hà Nội', '0123456789', 'nguyenvana@gmail.com', 1),
(2, N'Trần Thị B','2002-05-14', 'Nam', N'Hà Nội', '0987654321', 'tranthib@gmail.com', 2),
(3, N'Lê Văn C','2002-05-14', 'Nam', N'Hà Nội', '0934556677', 'levanc@gmail.com', 1),
(4, N'Phạm Thị D','2002-05-14', 'Nam', N'Hà Nội', '0901122334', 'phamthid@gmail.com', 3),
(5, N'Hoàng Văn E','2002-05-14', 'Nam', N'Hà Nội', '0977889900', 'hoangvane@gmail.com', 4);

-- Thêm dữ liệu vào bảng monhoc
INSERT INTO monhoc (mamonhoc, tenmonhoc, matinchi, matheloai) 
VALUES 
(1, N'Lập trình Java', 3, 3),
(2, N'Cấu trúc dữ liệu', 4, 2),
(3, N'Cơ sở dữ liệu', 3, 1),
(4, N'Mạng máy tính', 3, 3),
(5, N'Trí tuệ nhân tạo', 5, 2);

-- Thêm dữ liệu vào bảng lop
INSERT INTO lop (malop, tenlop, manganh, makhoahoc, mahedaotao) 
VALUES 
(1, N'CNTT1', 1, 1, 1),
(2, N'CNTT2', 2, 1, 1),
(3, N'HTTT1', 3, 2, 2),
(4, N'DT1', 4, 3, 3),
(5, N'TC1', 5, 4, 4);

-- Thêm dữ liệu vào bảng sinhvien
INSERT INTO sinhvien (masinhvien, hoten, ngaysinh, gioitinh, diachi, dienthoai, mail, malop) 
VALUES 
(1, N'Nguyễn Văn H', '2002-05-14', N'Nam', N'Hà Nội', '0912345678', 'hnguyen@gmail.com', 1),
(2, N'Trần Thị I', '2003-08-21', N'Nữ', N'TP.HCM', '0934567890', 'itran@gmail.com', 1),
(3, N'Lê Văn J', '2002-02-10', N'Nam', N'Đà Nẵng', '0978899000', 'jle@gmail.com', 1),
(4, N'Phạm Thị K', '2001-09-30', N'Nữ', N'Huế', '0981122334', 'kpham@gmail.com', 1),
(5, N'Hoàng Văn L', '2003-11-05', N'Nam', N'Cần Thơ', '0903344556', 'lhoang@gmail.com', 1),

(6, N'Nguyễn Thị M', '2002-06-10', N'Nữ', N'Bắc Giang', '0912233445', 'mnguyen@gmail.com', 2),
(7, N'Trần Văn N', '2003-09-15', N'Nam', N'Bình Dương', '0933445566', 'ntran@gmail.com', 2),
(8, N'Lê Thị O', '2002-03-20', N'Nữ', N'Quảng Ninh', '0977888999', 'ole@gmail.com', 2),
(9, N'Phạm Văn P', '2001-11-02', N'Nam', N'Tây Ninh', '0988776655', 'ppham@gmail.com', 2),
(10, N'Hoàng Thị Q', '2003-10-11', N'Nữ', N'Vĩnh Long', '0901222333', 'qhoang@gmail.com', 2),

(11, N'Nguyễn Thị R', '2002-07-25', N'Nữ', N'Thái Nguyên', '0912333445', 'rnguyen@gmail.com', 3),
(12, N'Trần Thị S', '2003-05-18', N'Nữ', N'Bến Tre', '0933556677', 'stran@gmail.com', 3),
(13, N'Lê Văn T', '2002-01-13', N'Nam', N'Tuyên Quang', '0978899333', 'tle@gmail.com', 3),
(14, N'Phạm Thị U', '2001-12-03', N'Nữ', N'Lào Cai', '0981222333', 'upham@gmail.com', 3),
(15, N'Hoàng Văn V', '2003-06-22', N'Nam', N'An Giang', '0903344777', 'vhoang@gmail.com', 3),

(16, N'Phạm Thị K', '2001-09-30', N'Nữ', N'Huế', '0981122334', 'kpham@gmail.com', 4),
(17, N'Hoàng Văn L', '2003-11-05', N'Nam', N'Cần Thơ', '0903344556', 'lhoang@gmail.com', 5);

-- Thêm dữ liệu vào bảng phancong
INSERT INTO phancong (magiangvien, mamonhoc, mahocky, maphonghoc) 
VALUES 
(1, 1, 1, 101),
(2, 2, 2, 102),
(3, 3, 3, 103),
(4, 4, 4, 104),
(5, 5, 5, 105);

-- Thêm dữ liệu vào bảng bangdiem
INSERT INTO bangdiem (masinhvien, mahocky, mamonhoc, diemchuyencan, diemgiuaky, diemketthuc, diemtongket) 
VALUES 
(1, 1, 1, 8.0, 7.5, 9.0, 8.3),
(1, 1, 2, 7.5, 8.0, 8.5, 8.0),
(1, 1, 3, 9.0, 8.5, 9.5, 9.1),
(1, 1, 4, 8.5, 7.0, 8.0, 8.2),
(1, 1, 5, 7.0, 6.5, 7.5, 7.3),

(2, 2, 1, 6.5, 7.0, 8.0, 7.2),
(2, 2, 2, 7.0, 6.5, 8.5, 7.3),
(2, 2, 3, 6.0, 6.5, 7.0, 6.5),
(2, 2, 4, 5.5, 6.0, 6.5, 6.1),

(3, 1, 1, 9.0, 8.5, 9.5, 9.1),
(3, 1, 2, 8.5, 8.0, 9.0, 8.8),
(3, 1, 3, 9.0, 9.0, 9.5, 9.2),
(3, 1, 4, 8.5, 8.0, 8.5, 8.7),
(3, 1, 5, 9.0, 8.5, 9.0, 8.8),

(4, 2, 1, 5.5, 6.0, 6.5, 6.1),
(4, 2, 2, 6.0, 6.5, 7.0, 6.5),
(4, 2, 3, 5.5, 5.5, 6.0, 5.7),
(4, 2, 4, 6.5, 6.0, 6.5, 6.3),

(5, 1, 1, 7.0, 7.5, 8.0, 7.6),
(5, 1, 2, 7.5, 7.0, 7.5, 7.7),
(5, 1, 3, 8.0, 7.5, 8.5, 8.0),
(5, 1, 4, 6.5, 6.0, 7.0, 6.5),
(5, 1, 5, 7.0, 7.5, 8.0, 7.5),

(6, 1, 2, 7.5, 8.0, 8.5, 8.0),
(6, 1, 3, 9.0, 8.5, 9.5, 9.1),
(6, 1, 4, 8.5, 7.0, 8.0, 8.2),
(6, 1, 5, 7.0, 6.5, 7.5, 7.3),

(7, 2, 1, 6.5, 7.0, 8.0, 7.2),
(7, 2, 2, 7.0, 6.5, 8.5, 7.3),
(7, 2, 3, 6.0, 6.5, 7.0, 6.5),
(7, 2, 4, 5.5, 6.0, 6.5, 6.1),
(7, 2, 5, 7.0, 7.5, 8.0, 7.5),

(8, 1, 1, 9.0, 8.5, 9.5, 9.1),
(8, 1, 2, 8.5, 8.0, 9.0, 8.8),
(8, 1, 4, 8.5, 8.0, 8.5, 8.7),
(8, 1, 5, 9.0, 8.5, 9.0, 8.8),

(9, 2, 1, 5.5, 6.0, 6.5, 6.1),
(9, 2, 2, 6.0, 6.5, 7.0, 6.5),
(9, 2, 3, 5.5, 5.5, 6.0, 5.7),
(9, 2, 4, 6.5, 6.0, 6.5, 6.3),
(9, 2, 5, 6.0, 5.5, 6.0, 5.8),

(10, 1, 1, 7.0, 7.5, 8.0, 7.6),
(10, 1, 3, 8.0, 7.5, 8.5, 8.0),
(10, 1, 4, 6.5, 6.0, 7.0, 6.5),
(10, 1, 5, 7.0, 7.5, 8.0, 7.5),

(11, 1, 1, 8.0, 7.5, 9.0, 8.3),
(11, 1, 2, 7.5, 8.0, 8.5, 8.0),
(11, 1, 3, 9.0, 8.5, 9.5, 9.1),
(11, 1, 4, 8.5, 7.0, 8.0, 8.2),
(11, 1, 5, 7.0, 6.5, 7.5, 7.3),

(12, 2, 1, 6.5, 7.0, 8.0, 7.2),
(12, 2, 3, 6.0, 6.5, 7.0, 6.5),
(12, 2, 4, 5.5, 6.0, 6.5, 6.1),
(12, 2, 5, 7.0, 7.5, 8.0, 7.5),

(13, 1, 1, 9.0, 8.5, 9.5, 9.1),
(13, 1, 2, 8.5, 8.0, 9.0, 8.8),
(13, 1, 3, 9.0, 9.0, 9.5, 9.2),
(13, 1, 4, 8.5, 8.0, 8.5, 8.7),
(13, 1, 5, 9.0, 8.5, 9.0, 8.8),

(14, 2, 2, 6.0, 6.5, 7.0, 6.5),
(14, 2, 3, 5.5, 5.5, 6.0, 5.7),
(14, 2, 4, 6.5, 6.0, 6.5, 6.3),
(14, 2, 5, 6.0, 5.5, 6.0, 5.8),

(15, 1, 1, 7.0, 7.5, 8.0, 7.6),
(15, 1, 2, 7.5, 7.0, 7.5, 7.7),
(15, 1, 3, 8.0, 7.5, 8.5, 8.0),
(15, 1, 5, 7.0, 7.5, 8.0, 7.5),

(16, 1, 1, 7.0, 7.5, 8.0, 7.6),
(16, 1, 2, 7.5, 7.0, 7.5, 7.7),
(17, 1, 3, 8.0, 7.5, 8.5, 8.0),
(17, 1, 4, 6.5, 6.0, 7.0, 6.5),
(17, 1, 5, 7.0, 7.5, 8.0, 7.5);