-- Provided tables (adjust database name to your environment)
--Danh mục sản phẩm
CREATE TABLE Rfl_DanhMucSanPham
(ID INT IDENTITY(1,1) PRIMARY KEY,
Masp VARCHAR(20) NOT NULL,
TenSanPham NVARCHAR(100));

--Danh mục khách
CREATE TABLE Rfl_DanhMucKhachHang
(ID INT IDENTITY(1,1) PRIMARY KEY,
Makh VARCHAR(5) NOT NULL, 
Tenkh NVARCHAR(150)
);

--Hợp đồng
CREATE TABLE Rfl_HopDong
(ID INT IDENTITY(1,1) PRIMARY KEY,
SoHopDong VARCHAR(20) NOT NULL,
NgayHD DATETIME,
IDKhachHang INT FOREIGN KEY REFERENCES Rfl_DanhMucKhachHang(ID),
IDSanPham INT FOREIGN KEY REFERENCES Rfl_DanhMucSanPham(ID),
QuiCachDongGoi NVARCHAR(10),
SoLuong FLOAT,
DonGia FLOAT,
GiaTri FLOAT,
ThoiGianGiaoHang DATETIME,
PhuongThucGiaoHang VARCHAR(10)
);

CREATE TABLE Rfl_LichGiaoHang
(ID INT IDENTITY(1,1) PRIMARY KEY,
SI VARCHAR(20),
NgayDongHangDuKien DATETIME,
IDHopDong INT FOREIGN KEY REFERENCES Rfl_HopDong(ID),
Tem VARCHAR(10),
BookingNumber VARCHAR(30),
NgayGioCatMangSIVGM DATETIME,
NgayGioCatMangTaiCang DATETIME,
NgayTauChay DATETIME,
CangDich INT,
ThiTruong VARCHAR(3),
SoLuongXuat FLOAT,
NgayDongHang DATETIME,
KhoDongHang VARCHAR(3),
GiaTriVND FLOAT,
GiaTriUSD FLOAT,
PhuongThucThanhToan VARCHAR(3),
SoToKhai VARCHAR(30),
InvoiceNumber VARCHAR(30),
Tiencoc FLOAT,
Tienconlai FLOAT,
NganHang NVARCHAR(20),
MaVanChuyen  VARCHAR(30),
NgayTienVe DATETIME,
NguoiBan NVARCHAR(10),
Complaint NVARCHAR(150),
NgayTiepNhan DATETIME,
NguoiTiepNhan NVARCHAR(10),
NguyenNhan NVARCHAR(100),
PhuongAnXuLy NVARCHAR(100),
BoPhanXuLy VARCHAR(2),
PhuongAnKhacPhuc NVARCHAR(100),
KetQua NVARCHAR(50),
CreatedOn DATETIME NOT NULL DEFAULT GETDATE(),
CreatedBy VARCHAR(100),
ModifiedOn DATETIME,
ModifiedBy VARCHAR(100),
DeletedOn DATETIME,
DeletedBy VARCHAR(100),
IsDeleted BIT NOT NULL DEFAULT 0,
RowVersionNo ROWVERSION NOT NULL 
);
