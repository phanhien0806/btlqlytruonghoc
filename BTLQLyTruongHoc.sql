USE master;
GO

IF DB_ID(N'QuanLyTruongHocDb') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyTruongHocDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyTruongHocDb;
END
GO

CREATE DATABASE QuanLyTruongHocDb;
GO

USE QuanLyTruongHocDb;
GO

/* =====================================================================
   1. XÁC THỰC & PHÂN QUYỀN (RBAC)
   ===================================================================== */

CREATE TABLE VaiTro (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Ten  NVARCHAR(50) NOT NULL UNIQUE          -- Admin / GiaoVien / PhuHuynh
);

CREATE TABLE Quyen (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Ma        VARCHAR(100) NOT NULL UNIQUE,    -- vd: HocSinh.Xem
    ManHinh   VARCHAR(50)  NOT NULL,
    HanhDong  VARCHAR(30)  NOT NULL            -- Xem, Them, Sua, Xoa, Xuat
);

CREATE TABLE VaiTroQuyen (
    VaiTroId INT NOT NULL REFERENCES VaiTro(Id),
    QuyenId  INT NOT NULL REFERENCES Quyen(Id),
    PRIMARY KEY (VaiTroId, QuyenId)
);

CREATE TABLE NguoiDung (
    Id               INT IDENTITY(1,1) PRIMARY KEY,
    Email            NVARCHAR(256) NOT NULL,
    MatKhauHash      NVARCHAR(500) NOT NULL,
    HoTen            NVARCHAR(150) NOT NULL,
    SoDienThoai      VARCHAR(20)   NULL,
    BatXacThuc2Buoc  BIT NOT NULL DEFAULT 0,   -- 2FA (tuỳ chọn)
    KhoaBiMat2Buoc   NVARCHAR(200) NULL,
    HoatDong         BIT NOT NULL DEFAULT 1,
    NgayTao          DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    NgayCapNhat      DATETIME2 NULL,
    DaXoa            BIT NOT NULL DEFAULT 0    -- soft-delete
);
CREATE UNIQUE INDEX UX_NguoiDung_Email ON NguoiDung(Email) WHERE DaXoa = 0;

CREATE TABLE NguoiDungVaiTro (
    NguoiDungId INT NOT NULL REFERENCES NguoiDung(Id),
    VaiTroId    INT NOT NULL REFERENCES VaiTro(Id),
    PRIMARY KEY (NguoiDungId, VaiTroId)
);

CREATE TABLE TokenLamMoi (                     -- JWT refresh token
    Id          BIGINT IDENTITY(1,1) PRIMARY KEY,
    NguoiDungId INT NOT NULL REFERENCES NguoiDung(Id),
    Token       NVARCHAR(500) NOT NULL UNIQUE,
    HetHanLuc   DATETIME2 NOT NULL
);

CREATE TABLE TokenDatLaiMatKhau (
    Id          BIGINT IDENTITY(1,1) PRIMARY KEY,
    NguoiDungId INT NOT NULL REFERENCES NguoiDung(Id),
    TokenHash   NVARCHAR(200) NOT NULL,
    HetHanLuc   DATETIME2 NOT NULL,
    DaDungLuc   DATETIME2 NULL
);

/* =====================================================================
   2. NGHIỆP VỤ LÕI
   ===================================================================== */

CREATE TABLE LopHoc (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    TenLop     NVARCHAR(100) NOT NULL,
    CapHoc     VARCHAR(10) NOT NULL CHECK (CapHoc IN ('MamNon','TieuHoc')),
    NamHoc     VARCHAR(20) NOT NULL,
    GiaoVienId INT NOT NULL REFERENCES NguoiDung(Id),   -- GV chủ nhiệm
    DaXoa      BIT NOT NULL DEFAULT 0
);

CREATE TABLE HocSinh (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    MaHocSinh     VARCHAR(50) NOT NULL UNIQUE,
    LopHocId      INT NOT NULL REFERENCES LopHoc(Id),
    HoTen         NVARCHAR(150) NOT NULL,
    NgaySinh      DATE NOT NULL,
    GioiTinh      NVARCHAR(10) NOT NULL,
    GhiChuSucKhoe NVARCHAR(MAX) NULL,
    CheDoAn       NVARCHAR(MAX) NULL,
    SoPhienBan    INT NOT NULL DEFAULT 1,       -- versioning
    NgayTao       DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    NgayCapNhat   DATETIME2 NULL,
    NguoiCapNhat  INT NULL REFERENCES NguoiDung(Id),
    DaXoa         BIT NOT NULL DEFAULT 0
);

CREATE TABLE LichSuPhienBanHocSinh (
    Id            BIGINT IDENTITY(1,1) PRIMARY KEY,
    HocSinhId     INT NOT NULL REFERENCES HocSinh(Id),
    SoPhienBan    INT NOT NULL,
    GhiChuSucKhoe NVARCHAR(MAX) NULL,
    CheDoAn       NVARCHAR(MAX) NULL,
    LopHocId      INT NOT NULL,
    ThayDoiLuc    DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    NguoiThayDoi  INT NULL REFERENCES NguoiDung(Id)
);

CREATE TABLE PhuHuynhHocSinh (
    PhuHuynhId INT NOT NULL REFERENCES NguoiDung(Id),
    HocSinhId  INT NOT NULL REFERENCES HocSinh(Id),
    QuanHe     NVARCHAR(50) NOT NULL,
    PRIMARY KEY (PhuHuynhId, HocSinhId)
);

CREATE TABLE DiemDanh (
    Id            BIGINT IDENTITY(1,1) PRIMARY KEY,
    HocSinhId     INT NOT NULL REFERENCES HocSinh(Id),
    Ngay          DATE NOT NULL,
    TrangThai     VARCHAR(20) NOT NULL DEFAULT 'CoMat'
                  CHECK (TrangThai IN ('CoMat','NghiCoPhep','NghiKhongPhep')),
    LyDoNghi      NVARCHAR(300) NULL,
    NguoiDiemDanh INT NULL REFERENCES NguoiDung(Id),
    CONSTRAINT UQ_DiemDanh_HocSinh_Ngay UNIQUE (HocSinhId, Ngay)
);

-- Đơn xin nghỉ phép: phụ huynh gửi, giáo viên duyệt
CREATE TABLE DonXinNghi (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    HocSinhId    INT NOT NULL REFERENCES HocSinh(Id),
    PhuHuynhId   INT NOT NULL REFERENCES NguoiDung(Id),
    TuNgay       DATE NOT NULL,
    DenNgay      DATE NOT NULL,
    LyDo         NVARCHAR(300) NOT NULL,
    TrangThai    VARCHAR(10) NOT NULL DEFAULT 'ChoDuyet'
                 CHECK (TrangThai IN ('ChoDuyet','DaDuyet','TuChoi')),
    NguoiDuyetId INT NULL REFERENCES NguoiDung(Id),
    NgayTao      DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CHECK (DenNgay >= TuNgay)
);

-- Kết quả học tập: tiểu học có điểm, mầm non chỉ có nhận xét
CREATE TABLE KetQuaHocTap (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    HocSinhId  INT NOT NULL REFERENCES HocSinh(Id),
    KyHoc      NVARCHAR(50)  NOT NULL,
    MonHoc     NVARCHAR(100) NOT NULL,
    DiemSo     DECIMAL(4,2) NULL,
    NhanXet    NVARCHAR(MAX) NULL,
    GiaoVienId INT NOT NULL REFERENCES NguoiDung(Id)
);

CREATE TABLE LienLacPhuHuynh (
    Id          BIGINT IDENTITY(1,1) PRIMARY KEY,
    NguoiGuiId  INT NOT NULL REFERENCES NguoiDung(Id),
    NguoiNhanId INT NOT NULL REFERENCES NguoiDung(Id),
    HocSinhId   INT NULL REFERENCES HocSinh(Id),
    NoiDung     NVARCHAR(MAX) NOT NULL,
    DaDoc       BIT NOT NULL DEFAULT 0,
    NgayGui     DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE SuKien (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    TieuDe      NVARCHAR(200) NOT NULL,
    NoiDung     NVARCHAR(MAX) NULL,
    NgayDienRa  DATETIME2 NOT NULL,
    LopHocId    INT NULL REFERENCES LopHoc(Id)  -- NULL = toàn trường
);

/* =====================================================================
   3. THÔNG BÁO, JOB, AUDIT LOG
   ===================================================================== */

CREATE TABLE ThongBao (
    Id          BIGINT IDENTITY(1,1) PRIMARY KEY,
    NguoiDungId INT NOT NULL REFERENCES NguoiDung(Id),
    KenhGui     VARCHAR(10) NOT NULL CHECK (KenhGui IN ('Email','SMS','InApp')),
    TieuDe      NVARCHAR(200) NOT NULL,
    NoiDung     NVARCHAR(MAX) NULL,
    DaDoc       BIT NOT NULL DEFAULT 0,
    NgayTao     DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE CongViecNen (
    Id           BIGINT IDENTITY(1,1) PRIMARY KEY,
    LoaiCongViec VARCHAR(50) NOT NULL,          -- GuiSMS, GuiEmail, XuatPhieuDiemPDF
    DuLieu       NVARCHAR(MAX) NULL,            -- JSON
    TrangThai    VARCHAR(15) NOT NULL DEFAULT 'XepHang',  -- XepHang/DangChay/HoanThanh/Loi
    SoLanThu     INT NOT NULL DEFAULT 0,
    LenLichLuc   DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Loi          NVARCHAR(MAX) NULL
);

CREATE TABLE NhatKyHeThong (
    Id          BIGINT IDENTITY(1,1) PRIMARY KEY,
    NguoiDungId INT NULL REFERENCES NguoiDung(Id),
    HanhDong    VARCHAR(30)  NOT NULL,          -- Them/Sua/Xoa
    TenThucThe  VARCHAR(100) NOT NULL,
    ThucTheId   VARCHAR(50)  NULL,
    GiaTriCu    NVARCHAR(MAX) NULL,
    GiaTriMoi   NVARCHAR(MAX) NULL,
    NgayTao     DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

/* =====================================================================
   4. INDEX
   ===================================================================== */
CREATE INDEX IX_HocSinh_LopHoc     ON HocSinh(LopHocId) WHERE DaXoa = 0;
CREATE INDEX IX_HocSinh_TimKiem    ON HocSinh(HoTen, MaHocSinh) WHERE DaXoa = 0;
CREATE INDEX IX_DiemDanh_Ngay      ON DiemDanh(Ngay, TrangThai);
CREATE INDEX IX_KetQua_HocSinh     ON KetQuaHocTap(HocSinhId, KyHoc);
CREATE INDEX IX_LienLac_NguoiNhan  ON LienLacPhuHuynh(NguoiNhanId, DaDoc, NgayGui DESC);
CREATE INDEX IX_ThongBao_NguoiDung ON ThongBao(NguoiDungId, DaDoc, NgayTao DESC);
CREATE INDEX IX_NhatKy_ThucThe     ON NhatKyHeThong(TenThucThe, ThucTheId, NgayTao DESC);
GO

/* =====================================================================
   5. TRIGGER
   ===================================================================== */

-- 5.1 Versioning: lưu bản cũ khi sửa sức khỏe / chế độ ăn / lớp
CREATE TRIGGER trg_HocSinh_PhienBan ON HocSinh
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL() > 1 RETURN;

    INSERT INTO LichSuPhienBanHocSinh (HocSinhId, SoPhienBan, GhiChuSucKhoe, CheDoAn, LopHocId, NguoiThayDoi)
    SELECT d.Id, d.SoPhienBan, d.GhiChuSucKhoe, d.CheDoAn, d.LopHocId, i.NguoiCapNhat
    FROM deleted d JOIN inserted i ON i.Id = d.Id
    WHERE ISNULL(i.GhiChuSucKhoe,'') <> ISNULL(d.GhiChuSucKhoe,'')
       OR ISNULL(i.CheDoAn,'')       <> ISNULL(d.CheDoAn,'')
       OR i.LopHocId <> d.LopHocId;

    UPDATE s SET SoPhienBan = s.SoPhienBan + 1, NgayCapNhat = SYSUTCDATETIME()
    FROM HocSinh s
    JOIN inserted i ON i.Id = s.Id
    JOIN deleted  d ON d.Id = s.Id
    WHERE ISNULL(i.GhiChuSucKhoe,'') <> ISNULL(d.GhiChuSucKhoe,'')
       OR ISNULL(i.CheDoAn,'')       <> ISNULL(d.CheDoAn,'')
       OR i.LopHocId <> d.LopHocId;
END;
GO

-- 5.2 Điểm danh "Nghỉ không phép" -> tự tạo thông báo in-app + job gửi SMS cho phụ huynh
CREATE TRIGGER trg_DiemDanh_CanhBaoNghi ON DiemDanh
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO ThongBao (NguoiDungId, KenhGui, TieuDe, NoiDung)
    SELECT phh.PhuHuynhId, 'InApp', N'Cảnh báo nghỉ học',
           CONCAT(N'Học sinh ', hs.HoTen, N' nghỉ không phép ngày ', CONVERT(NVARCHAR(10), i.Ngay, 103))
    FROM inserted i
    JOIN HocSinh hs ON hs.Id = i.HocSinhId
    JOIN PhuHuynhHocSinh phh ON phh.HocSinhId = i.HocSinhId
    WHERE i.TrangThai = 'NghiKhongPhep';

    INSERT INTO CongViecNen (LoaiCongViec, DuLieu)
    SELECT 'GuiSMS',
           CONCAT(N'{"phone":"', nd.SoDienThoai, N'","msg":"',
                  STRING_ESCAPE(CONCAT(N'Hoc sinh ', hs.HoTen, N' nghi hoc khong phep ngay ',
                                       CONVERT(NVARCHAR(10), i.Ngay, 103)), 'json'), N'"}')
    FROM inserted i
    JOIN HocSinh hs ON hs.Id = i.HocSinhId
    JOIN PhuHuynhHocSinh phh ON phh.HocSinhId = i.HocSinhId
    JOIN NguoiDung nd ON nd.Id = phh.PhuHuynhId
    WHERE i.TrangThai = 'NghiKhongPhep' AND nd.SoDienThoai IS NOT NULL;
END;
GO

/* =====================================================================
   6. VIEW: DASHBOARD CHUYÊN CẦN
   ===================================================================== */
CREATE VIEW vw_BaoCaoChuyenCanLop AS
WITH SiSo AS (
    SELECT LopHocId, COUNT(*) AS TongSiSo
    FROM HocSinh WHERE DaXoa = 0
    GROUP BY LopHocId
)
SELECT
    l.Id AS LopHocId,
    l.TenLop,
    dd.Ngay,
    s.TongSiSo,
    SUM(CASE WHEN dd.TrangThai = 'CoMat'         THEN 1 ELSE 0 END) AS SoCoMat,
    SUM(CASE WHEN dd.TrangThai = 'NghiCoPhep'    THEN 1 ELSE 0 END) AS SoNghiCoPhep,
    SUM(CASE WHEN dd.TrangThai = 'NghiKhongPhep' THEN 1 ELSE 0 END) AS SoNghiKhongPhep,
    CAST(100.0 * SUM(CASE WHEN dd.TrangThai = 'CoMat' THEN 1 ELSE 0 END) / s.TongSiSo AS DECIMAL(5,2)) AS TiLeChuyenCan
FROM LopHoc l
JOIN SiSo s      ON s.LopHocId = l.Id
JOIN HocSinh hs  ON hs.LopHocId = l.Id AND hs.DaXoa = 0
JOIN DiemDanh dd ON dd.HocSinhId = hs.Id
WHERE l.DaXoa = 0
GROUP BY l.Id, l.TenLop, dd.Ngay, s.TongSiSo;
GO

/* =====================================================================
   7. STORED PROCEDURE: TÌM KIẾM / LỌC / SẮP XẾP / PHÂN TRANG
   ===================================================================== */
CREATE PROCEDURE sp_TimKiemHocSinh
    @TuKhoa         NVARCHAR(200) = NULL,
    @LopHocId       INT = NULL,
    @SapXep         VARCHAR(20) = 'HoTen',      -- HoTen | MaHocSinh | NgaySinh
    @TangDan        BIT = 1,
    @SoTrang        INT = 1,
    @KichThuocTrang INT = 20
AS
BEGIN
    SET NOCOUNT ON;

    SELECT COUNT(*) AS TongSoBanGhi
    FROM HocSinh hs
    WHERE hs.DaXoa = 0
      AND (@TuKhoa IS NULL OR hs.HoTen LIKE N'%' + @TuKhoa + N'%' OR hs.MaHocSinh LIKE N'%' + @TuKhoa + N'%')
      AND (@LopHocId IS NULL OR hs.LopHocId = @LopHocId);

    SELECT hs.Id, hs.MaHocSinh, hs.HoTen, hs.NgaySinh, hs.GioiTinh,
           l.TenLop, hs.GhiChuSucKhoe, hs.CheDoAn
    FROM HocSinh hs
    JOIN LopHoc l ON l.Id = hs.LopHocId
    WHERE hs.DaXoa = 0
      AND (@TuKhoa IS NULL OR hs.HoTen LIKE N'%' + @TuKhoa + N'%' OR hs.MaHocSinh LIKE N'%' + @TuKhoa + N'%')
      AND (@LopHocId IS NULL OR hs.LopHocId = @LopHocId)
    ORDER BY
        CASE WHEN @SapXep = 'HoTen'     AND @TangDan = 1 THEN hs.HoTen     END ASC,
        CASE WHEN @SapXep = 'HoTen'     AND @TangDan = 0 THEN hs.HoTen     END DESC,
        CASE WHEN @SapXep = 'MaHocSinh' AND @TangDan = 1 THEN hs.MaHocSinh END ASC,
        CASE WHEN @SapXep = 'MaHocSinh' AND @TangDan = 0 THEN hs.MaHocSinh END DESC,
        CASE WHEN @SapXep = 'NgaySinh'  AND @TangDan = 1 THEN hs.NgaySinh  END ASC,
        CASE WHEN @SapXep = 'NgaySinh'  AND @TangDan = 0 THEN hs.NgaySinh  END DESC,
        hs.Id
    OFFSET (@SoTrang - 1) * @KichThuocTrang ROWS FETCH NEXT @KichThuocTrang ROWS ONLY;
END;
GO

/* =====================================================================
   8. SEED DỮ LIỆU MẪU (> 2.000 bản ghi)
   ===================================================================== */
SET NOCOUNT ON;

SELECT TOP (5000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
INTO #So
FROM sys.all_objects a CROSS JOIN sys.all_objects b;

-- Vai trò
INSERT INTO VaiTro (Ten) VALUES (N'Admin'), (N'GiaoVien'), (N'PhuHuynh');

-- Quyền: 8 màn hình x 5 hành động
INSERT INTO Quyen (Ma, ManHinh, HanhDong)
SELECT m.v + '.' + h.v, m.v, h.v
FROM (VALUES ('HocSinh'),('DiemDanh'),('DonXinNghi'),('KetQua'),('LienLac'),('BaoCao'),('SuKien'),('NguoiDung')) m(v)
CROSS JOIN (VALUES ('Xem'),('Them'),('Sua'),('Xoa'),('Xuat')) h(v);

-- Admin: toàn quyền
INSERT INTO VaiTroQuyen SELECT 1, Id FROM Quyen;

-- Giáo viên
INSERT INTO VaiTroQuyen SELECT 2, Id FROM Quyen WHERE Ma IN (
    'HocSinh.Xem','HocSinh.Sua',
    'DiemDanh.Xem','DiemDanh.Them','DiemDanh.Sua',
    'DonXinNghi.Xem','DonXinNghi.Sua',
    'KetQua.Xem','KetQua.Them','KetQua.Sua','KetQua.Xuat',
    'LienLac.Xem','LienLac.Them',
    'BaoCao.Xem','BaoCao.Xuat',
    'SuKien.Xem');

-- Phụ huynh (chỉ xem dữ liệu con mình - lọc ở tầng ứng dụng)
INSERT INTO VaiTroQuyen SELECT 3, Id FROM Quyen WHERE Ma IN (
    'HocSinh.Xem','DiemDanh.Xem',
    'DonXinNghi.Xem','DonXinNghi.Them',
    'KetQua.Xem','KetQua.Xuat',
    'LienLac.Xem','LienLac.Them',
    'BaoCao.Xem','SuKien.Xem');

-- Người dùng (IDENTITY chạy liên tục: Admin=1, GV=2..51, PH=52..1051)
DECLARE @hash NVARCHAR(500) = N'AQAAAAEAACcQAAAAEPLACEHOLDERHASHxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx==';

INSERT INTO NguoiDung (Email, MatKhauHash, HoTen) VALUES (N'admin@truong.edu.vn', @hash, N'Ban Giám Hiệu');
INSERT INTO NguoiDungVaiTro VALUES (1, 1);

INSERT INTO NguoiDung (Email, MatKhauHash, HoTen, SoDienThoai)
SELECT N'giaovien' + CAST(n AS NVARCHAR(5)) + N'@truong.edu.vn', @hash, N'Giáo viên ' + CAST(n AS NVARCHAR(5)),
       '098' + RIGHT('0000000' + CAST(n AS VARCHAR(7)), 7)
FROM #So WHERE n <= 50;
INSERT INTO NguoiDungVaiTro SELECT Id, 2 FROM NguoiDung WHERE Id BETWEEN 2 AND 51;

INSERT INTO NguoiDung (Email, MatKhauHash, HoTen, SoDienThoai)
SELECT N'phuhuynh' + CAST(n AS NVARCHAR(5)) + N'@gmail.com', @hash, N'Phụ huynh ' + CAST(n AS NVARCHAR(5)),
       '090' + RIGHT('0000000' + CAST(n AS VARCHAR(7)), 7)
FROM #So WHERE n <= 1000;
INSERT INTO NguoiDungVaiTro SELECT Id, 3 FROM NguoiDung WHERE Id BETWEEN 52 AND 1051;

-- Lớp: 20 lớp mầm non + 30 lớp tiểu học
INSERT INTO LopHoc (TenLop, CapHoc, NamHoc, GiaoVienId)
SELECT CASE WHEN n <= 20 THEN N'Lớp Mầm ' ELSE N'Lớp Tiểu học ' END + CAST(n AS NVARCHAR(5)),
       CASE WHEN n <= 20 THEN 'MamNon' ELSE 'TieuHoc' END,
       '2025-2026', n + 1
FROM #So WHERE n <= 50;

-- Học sinh: 2.500
INSERT INTO HocSinh (MaHocSinh, LopHocId, HoTen, NgaySinh, GioiTinh, GhiChuSucKhoe, CheDoAn)
SELECT 'HS' + RIGHT('00000' + CAST(n AS VARCHAR(6)), 5),
       (n % 50) + 1,
       N'Học sinh ' + CAST(n AS NVARCHAR(5)),
       DATEADD(DAY, -(2000 + (n % 1000)), GETDATE()),
       CASE WHEN n % 2 = 0 THEN N'Nam' ELSE N'Nữ' END,
       CASE WHEN n % 20 = 0 THEN N'Dị ứng đậu phộng' WHEN n % 35 = 0 THEN N'Suyễn' ELSE N'Bình thường' END,
       CASE WHEN n % 30 = 0 THEN N'Không ăn thịt bò' ELSE N'Bình thường' END
FROM #So WHERE n <= 2500;

-- Phụ huynh - học sinh
INSERT INTO PhuHuynhHocSinh (PhuHuynhId, HocSinhId, QuanHe)
SELECT 52 + (n % 1000), n, CASE WHEN n % 2 = 0 THEN N'Mẹ' ELSE N'Bố' END
FROM #So WHERE n <= 2500;

-- Điểm danh hôm nay (trigger tự sinh ThongBao + CongViecNen cho ca nghỉ không phép)
INSERT INTO DiemDanh (HocSinhId, Ngay, TrangThai, LyDoNghi)
SELECT n, CAST(GETDATE() AS DATE),
       CASE WHEN n % 15 = 0 THEN 'NghiCoPhep' WHEN n % 40 = 0 THEN 'NghiKhongPhep' ELSE 'CoMat' END,
       CASE WHEN n % 15 = 0 THEN N'Sốt nhẹ' END
FROM #So WHERE n <= 2500;

-- Đơn xin nghỉ: 200
INSERT INTO DonXinNghi (HocSinhId, PhuHuynhId, TuNgay, DenNgay, LyDo, TrangThai)
SELECT n, 52 + (n % 1000),
       DATEADD(DAY, n % 5, CAST(GETDATE() AS DATE)),
       DATEADD(DAY, (n % 5) + 1, CAST(GETDATE() AS DATE)),
       N'Con bị ốm',
       CASE n % 3 WHEN 0 THEN 'ChoDuyet' WHEN 1 THEN 'DaDuyet' ELSE 'TuChoi' END
FROM #So WHERE n <= 200;

-- Kết quả học tập HK1: 3 môn x 2.500 học sinh = 7.500 dòng
INSERT INTO KetQuaHocTap (HocSinhId, KyHoc, MonHoc, DiemSo, NhanXet, GiaoVienId)
SELECT hs.Id, N'Học kỳ 1', m.ten,
       CASE WHEN l.CapHoc = 'TieuHoc' THEN CAST(5.0 + ((hs.Id * 3 + m.stt * 7) % 51) / 10.0 AS DECIMAL(4,2)) END,
       CASE WHEN l.CapHoc = 'MamNon'  THEN N'Bé ngoan, hòa đồng' ELSE N'Hoàn thành tốt' END,
       l.GiaoVienId
FROM HocSinh hs
JOIN LopHoc l ON l.Id = hs.LopHocId
CROSS JOIN (VALUES (1, N'Toán'), (2, N'Tiếng Việt'), (3, N'Tiếng Anh')) m(stt, ten);

-- Liên lạc phụ huynh -> giáo viên chủ nhiệm: 500
INSERT INTO LienLacPhuHuynh (NguoiGuiId, NguoiNhanId, HocSinhId, NoiDung)
SELECT TOP (500) phh.PhuHuynhId, l.GiaoVienId, hs.Id, N'Xin hỏi tình hình học tập của con ạ.'
FROM PhuHuynhHocSinh phh
JOIN HocSinh hs ON hs.Id = phh.HocSinhId
JOIN LopHoc l   ON l.Id = hs.LopHocId
ORDER BY hs.Id;

-- Sự kiện
INSERT INTO SuKien (TieuDe, NoiDung, NgayDienRa, LopHocId) VALUES
 (N'Họp phụ huynh đầu năm', N'Họp tại phòng học', DATEADD(DAY, 7,  SYSUTCDATETIME()), NULL),
 (N'Ngày hội thể thao',     N'Toàn trường tham gia', DATEADD(DAY, 20, SYSUTCDATETIME()), NULL),
 (N'Dã ngoại lớp Mầm 1',    N'Tham quan công viên',  DATEADD(DAY, 30, SYSUTCDATETIME()), 1);
 -- Tạo sẵn 1 phiên bản lịch sử khám sức khỏe đầu năm cho toàn bộ 2.500 học sinh
INSERT INTO LichSuPhienBanHocSinh (HocSinhId, SoPhienBan, GhiChuSucKhoe, CheDoAn, LopHocId, NguoiThayDoi)
SELECT Id, 1, N'Khám sức khỏe đầu năm: Bình thường', N'Chế độ ăn tiêu chuẩn', LopHocId, 1
FROM HocSinh;

DROP TABLE #So;
GO

/* =====================================================================
   9. KIỂM TRA SỐ LƯỢNG
   ===================================================================== */
SELECT 'NguoiDung' AS TenBang, COUNT(*) AS TongSo FROM NguoiDung UNION ALL
SELECT 'LopHoc',          COUNT(*) FROM LopHoc          UNION ALL
SELECT 'HocSinh',         COUNT(*) FROM HocSinh         UNION ALL
SELECT 'PhuHuynhHocSinh', COUNT(*) FROM PhuHuynhHocSinh UNION ALL
SELECT 'DiemDanh',        COUNT(*) FROM DiemDanh        UNION ALL
SELECT 'KetQuaHocTap',    COUNT(*) FROM KetQuaHocTap    UNION ALL
SELECT 'DonXinNghi',      COUNT(*) FROM DonXinNghi      UNION ALL
SELECT 'LienLacPhuHuynh', COUNT(*) FROM LienLacPhuHuynh UNION ALL
SELECT 'ThongBao',        COUNT(*) FROM ThongBao        UNION ALL
SELECT 'CongViecNen',     COUNT(*) FROM CongViecNen;
GO

SELECT * FROM DiemDanh;
SELECT * FROM LopHoc;
SELECT * FROM DonXinNghi;
SELECT * FROM HocSinh;
SELECT * FROM KetQuaHocTap;
SELECT * FROM LienLacPhuHuynh;
SELECT * FROM vw_BaoCaoChuyenCanLop;
SELECT * FROM LichSuPhienBanHocSinh;
SELECT * FROM NguoiDung;
SELECT * FROM SuKien;


