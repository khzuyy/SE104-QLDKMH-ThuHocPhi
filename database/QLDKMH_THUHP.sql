-- =============================================================================
-- HỆ THỐNG WEB QUẢN LÝ ĐĂNG KÝ MÔN HỌC VÀ THU HỌC PHÍ CỦA SINH VIÊN (SE104)
-- Nhóm 25 - Lớp SE104.R13 - UIT
-- Hệ quản trị CSDL: Microsoft SQL Server (T-SQL)
-- Đồng bộ 100% với Chương 3 (22 bảng, 2 view, 7 index và 1 filtered unique index, 9 tham số QĐ1–QĐ7)
-- =============================================================================

IF DB_ID(N'QLDKMH_THUHP') IS NULL
BEGIN
    CREATE DATABASE QLDKMH_THUHP;
END
GO

USE QLDKMH_THUHP;
GO

-- Readers see the last committed rows instead of blocking (and deadlocking) with writers.
IF (SELECT is_read_committed_snapshot_on FROM sys.databases WHERE database_id = DB_ID()) = 0
    ALTER DATABASE CURRENT SET READ_COMMITTED_SNAPSHOT ON WITH ROLLBACK IMMEDIATE;
GO

-- Upgrades for a database created by an older version of this script (no-op on a fresh one).
IF OBJECT_ID(N'dbo.HOCKY') IS NOT NULL AND COL_LENGTH(N'dbo.HOCKY', N'NgayMoDangKy') IS NULL
BEGIN
    ALTER TABLE dbo.HOCKY ADD NgayMoDangKy DATE NULL, NgayDongDangKy DATE NULL;
    EXEC(N'UPDATE dbo.HOCKY SET NgayMoDangKy = DATEADD(DAY, -14, NgayBatDau), NgayDongDangKy = DATEADD(DAY, 14, NgayBatDau)');
END
GO

IF OBJECT_ID(N'dbo.PHIEUTHUHP') IS NOT NULL AND COL_LENGTH(N'dbo.PHIEUTHUHP', N'NguoiDuyetDacCach') IS NULL
    ALTER TABLE dbo.PHIEUTHUHP ADD NguoiDuyetDacCach NVARCHAR(50) NULL, LyDoDacCach NVARCHAR(200) NULL;
GO

IF OBJECT_ID(N'dbo.LOAIMON') IS NOT NULL AND COL_LENGTH(N'dbo.LOAIMON', N'DonGiaTinChi') IS NULL
BEGIN
    ALTER TABLE dbo.LOAIMON ADD DonGiaTinChi DECIMAL(18,0) NOT NULL CONSTRAINT DF_LOAIMON_DonGia DEFAULT (27000);
    EXEC(N'ALTER TABLE dbo.LOAIMON ADD CONSTRAINT CK_LOAIMON_DonGia CHECK (DonGiaTinChi > 0)');
    EXEC(N'UPDATE lm SET DonGiaTinChi = TRY_CAST(ts.GiaTri AS DECIMAL(18,0))
           FROM dbo.LOAIMON lm INNER JOIN dbo.THAMSO ts ON ts.TenThamSo = ''DonGiaTinChi'' + lm.MaLoaiMon
           WHERE TRY_CAST(ts.GiaTri AS DECIMAL(18,0)) > 0');
    DELETE FROM dbo.THAMSO WHERE TenThamSo IN ('DonGiaTinChiLT', 'DonGiaTinChiTH');
END
GO

IF OBJECT_ID(N'dbo.DOITUONG') IS NOT NULL AND COL_LENGTH(N'dbo.DOITUONG', N'DoUuTien') IS NULL
BEGIN
    ALTER TABLE dbo.DOITUONG ADD
        DoUuTien INT NOT NULL CONSTRAINT DF_DOITUONG_UuTien DEFAULT (99),       -- 1 = highest priority
        TheoHuyenVungSau BIT NOT NULL CONSTRAINT DF_DOITUONG_VungSau DEFAULT (0);
    -- Old data ranked objects by discount rate and knew the remote-district object by its code.
    EXEC(N'WITH x AS (SELECT DoUuTien, DENSE_RANK() OVER (ORDER BY TiLeGiamHocPhi DESC) AS r FROM dbo.DOITUONG) UPDATE x SET DoUuTien = r;
           UPDATE dbo.DOITUONG SET TheoHuyenVungSau = 1 WHERE MaDoiTuong = ''VSVX'';');
END
GO

IF OBJECT_ID(N'dbo.SINHVIEN') IS NOT NULL AND OBJECT_ID(N'dbo.SINHVIEN_DOITUONG') IS NULL
BEGIN
    CREATE TABLE dbo.SINHVIEN_DOITUONG (
        MSSV        VARCHAR(10) NOT NULL,
        MaDoiTuong  VARCHAR(10) NOT NULL,
        CONSTRAINT PK_SINHVIEN_DOITUONG PRIMARY KEY (MSSV, MaDoiTuong),
        CONSTRAINT FK_SVDT_SINHVIEN FOREIGN KEY (MSSV) REFERENCES dbo.SINHVIEN(MSSV) ON DELETE CASCADE,
        CONSTRAINT FK_SVDT_DOITUONG FOREIGN KEY (MaDoiTuong) REFERENCES dbo.DOITUONG(MaDoiTuong)
    );
    EXEC(N'INSERT INTO dbo.SINHVIEN_DOITUONG (MSSV, MaDoiTuong) SELECT MSSV, MaDoiTuong FROM dbo.SINHVIEN');
END
GO

-- Numbers of cancelled slips, so they are never issued again.
IF OBJECT_ID(N'dbo.PHIEUDKMH') IS NOT NULL AND OBJECT_ID(N'dbo.PHIEUDKMH_DAHUY') IS NULL
CREATE TABLE dbo.PHIEUDKMH_DAHUY (
    SoPhieuDK VARCHAR(15) NOT NULL CONSTRAINT PK_PHIEUDKMH_DAHUY PRIMARY KEY,
    NgayHuy   DATETIME    NOT NULL CONSTRAINT DF_PHIEUHUY_Ngay DEFAULT (GETDATE())
);
GO

-- TuDong = 1: derived from the district or the no-discount default, so it may be removed again.
-- Existing rows count as declared by a user, except the no-discount one.
IF OBJECT_ID(N'dbo.SINHVIEN_DOITUONG') IS NOT NULL AND COL_LENGTH(N'dbo.SINHVIEN_DOITUONG', N'TuDong') IS NULL
BEGIN
    ALTER TABLE dbo.SINHVIEN_DOITUONG ADD TuDong BIT NOT NULL CONSTRAINT DF_SVDT_TuDong DEFAULT (0);
    EXEC(N'UPDATE sd SET TuDong = 1 FROM dbo.SINHVIEN_DOITUONG sd
           INNER JOIN dbo.DOITUONG d ON d.MaDoiTuong = sd.MaDoiTuong WHERE d.TiLeGiamHocPhi = 0');
END
GO

-- District-based objects are never declared by hand: older rows of them become derived.
IF COL_LENGTH(N'dbo.SINHVIEN_DOITUONG', N'TuDong') IS NOT NULL AND COL_LENGTH(N'dbo.DOITUONG', N'TheoHuyenVungSau') IS NOT NULL
    EXEC(N'UPDATE sd SET TuDong = 1 FROM dbo.SINHVIEN_DOITUONG sd
           INNER JOIN dbo.DOITUONG d ON d.MaDoiTuong = sd.MaDoiTuong WHERE d.TheoHuyenVungSau = 1 AND sd.TuDong = 0');
GO

IF OBJECT_ID(N'dbo.CTBAOCAO') IS NOT NULL AND COL_LENGTH(N'dbo.CTBAOCAO', N'HoTen') IS NULL
BEGIN
    ALTER TABLE dbo.CTBAOCAO ADD HoTen NVARCHAR(100) NULL, TenNganh NVARCHAR(100) NULL, TenDoiTuong NVARCHAR(100) NULL;
    -- Older snapshots never stored these: the current values are the best available.
    EXEC(N'UPDATE ct SET HoTen = sv.HoTen, TenNganh = n.TenNganh, TenDoiTuong = dt.TenDoiTuong
           FROM dbo.CTBAOCAO ct INNER JOIN dbo.SINHVIEN sv ON sv.MSSV = ct.MSSV
           INNER JOIN dbo.NGANH n ON n.MaNganh = sv.MaNganh INNER JOIN dbo.DOITUONG dt ON dt.MaDoiTuong = sv.MaDoiTuong');
END
GO

-- New screen: grant it once, so a later permission change by the administrator is kept.
IF OBJECT_ID(N'dbo.PHANQUYENMANHINH') IS NOT NULL -- EXEC: the table does not exist yet on a fresh database
    EXEC(N'IF NOT EXISTS (SELECT 1 FROM dbo.PHANQUYENMANHINH WHERE MaManHinh = ''vDanhMuc'')
               INSERT INTO dbo.PHANQUYENMANHINH (MaVaiTro, MaManHinh)
               SELECT MaVaiTro, ''vDanhMuc'' FROM dbo.PHANQUYEN WHERE MaVaiTro IN (''ADMIN'', ''DAOTAO'')');
GO

-- Re-run guard: if the schema already exists, skip the rest of the script (no data is touched).
IF OBJECT_ID(N'dbo.PHANQUYEN') IS NOT NULL
BEGIN
    PRINT N'QLDKMH_THUHP đã có schema, bỏ qua. Muốn tạo lại từ đầu thì xóa database trước.';
    SET NOEXEC ON;
END
GO

-- =============================================================================
-- PHẦN 1: TẠO 22 BẢNG DỮ LIỆU THEO ĐÚNG THỨ TỰ KHÓA NGOẠI (3NF + TIẾN HÓA)
-- =============================================================================

-- 1. PHANQUYEN
CREATE TABLE dbo.PHANQUYEN (
    MaVaiTro   VARCHAR(10)   NOT NULL,
    TenVaiTro  NVARCHAR(50)  NOT NULL,
    MoTaQuyen  NVARCHAR(200) NULL,
    CONSTRAINT PK_PHANQUYEN PRIMARY KEY (MaVaiTro)
);
GO

-- 2. PHANQUYENMANHINH
CREATE TABLE dbo.PHANQUYENMANHINH (
    MaVaiTro   VARCHAR(10) NOT NULL,
    MaManHinh  VARCHAR(50) NOT NULL,
    CONSTRAINT PK_PHANQUYENMANHINH PRIMARY KEY (MaVaiTro, MaManHinh),
    CONSTRAINT FK_PQMH_PHANQUYEN FOREIGN KEY (MaVaiTro) REFERENCES dbo.PHANQUYEN(MaVaiTro)
);
GO

-- 3. KHOA
CREATE TABLE dbo.KHOA (
    MaKhoa   VARCHAR(10)   NOT NULL,
    TenKhoa  NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_KHOA PRIMARY KEY (MaKhoa)
);
GO

-- 4. NGANH
CREATE TABLE dbo.NGANH (
    MaNganh   VARCHAR(10)   NOT NULL,
    TenNganh  NVARCHAR(100) NOT NULL,
    MaKhoa    VARCHAR(10)   NOT NULL,
    CONSTRAINT PK_NGANH PRIMARY KEY (MaNganh),
    CONSTRAINT FK_NGANH_KHOA FOREIGN KEY (MaKhoa) REFERENCES dbo.KHOA(MaKhoa)
);
GO

-- 5. TINH
CREATE TABLE dbo.TINH (
    MaTinh   VARCHAR(10)   NOT NULL,
    TenTinh  NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_TINH PRIMARY KEY (MaTinh)
);
GO

-- 6. HUYEN
CREATE TABLE dbo.HUYEN (
    MaHuyen        VARCHAR(10)   NOT NULL,
    TenHuyen       NVARCHAR(100) NOT NULL,
    MaTinh         VARCHAR(10)   NOT NULL,
    VungSauVungXa  BIT           NOT NULL CONSTRAINT DF_HUYEN_VSVX DEFAULT (0),
    CONSTRAINT PK_HUYEN PRIMARY KEY (MaHuyen),
    CONSTRAINT FK_HUYEN_TINH FOREIGN KEY (MaTinh) REFERENCES dbo.TINH(MaTinh)
);
GO

-- 7. DOITUONG
CREATE TABLE dbo.DOITUONG (
    MaDoiTuong      VARCHAR(10)   NOT NULL,
    TenDoiTuong     NVARCHAR(100) NOT NULL,
    TiLeGiamHocPhi  DECIMAL(3,2)  NOT NULL,
    DoUuTien        INT           NOT NULL CONSTRAINT DF_DOITUONG_UuTien DEFAULT (99),  -- 1 = highest priority
    TheoHuyenVungSau BIT          NOT NULL CONSTRAINT DF_DOITUONG_VungSau DEFAULT (0),  -- added from HUYEN.VungSauVungXa
    CONSTRAINT PK_DOITUONG PRIMARY KEY (MaDoiTuong),
    CONSTRAINT CK_DOITUONG_TiLeGiam CHECK (TiLeGiamHocPhi >= 0.00 AND TiLeGiamHocPhi <= 1.00)
);
GO

-- 8. SINHVIEN
CREATE TABLE dbo.SINHVIEN (
    MSSV        VARCHAR(10)   NOT NULL,
    HoTen       NVARCHAR(100) NOT NULL,
    NgaySinh    DATE          NOT NULL,
    GioiTinh    NVARCHAR(5)   NOT NULL,
    DiaChi      NVARCHAR(200) NULL,
    MaHuyen     VARCHAR(10)   NOT NULL,
    MaDoiTuong  VARCHAR(10)   NOT NULL,
    MaNganh     VARCHAR(10)   NOT NULL,
    CONSTRAINT PK_SINHVIEN PRIMARY KEY (MSSV),
    CONSTRAINT CK_SINHVIEN_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    CONSTRAINT FK_SINHVIEN_HUYEN FOREIGN KEY (MaHuyen) REFERENCES dbo.HUYEN(MaHuyen),
    CONSTRAINT FK_SINHVIEN_DOITUONG FOREIGN KEY (MaDoiTuong) REFERENCES dbo.DOITUONG(MaDoiTuong),
    CONSTRAINT FK_SINHVIEN_NGANH FOREIGN KEY (MaNganh) REFERENCES dbo.NGANH(MaNganh)
);
GO

-- 8b. SINHVIEN_DOITUONG: every priority object of a student; SINHVIEN.MaDoiTuong is the applied one.
CREATE TABLE dbo.SINHVIEN_DOITUONG (
    MSSV        VARCHAR(10) NOT NULL,
    MaDoiTuong  VARCHAR(10) NOT NULL,
    TuDong      BIT NOT NULL CONSTRAINT DF_SVDT_TuDong DEFAULT (0),  -- 1 = derived, not declared
    CONSTRAINT PK_SINHVIEN_DOITUONG PRIMARY KEY (MSSV, MaDoiTuong),
    CONSTRAINT FK_SVDT_SINHVIEN FOREIGN KEY (MSSV) REFERENCES dbo.SINHVIEN(MSSV) ON DELETE CASCADE,
    CONSTRAINT FK_SVDT_DOITUONG FOREIGN KEY (MaDoiTuong) REFERENCES dbo.DOITUONG(MaDoiTuong)
);
GO

-- 8c. PHIEUDKMH_DAHUY: numbers of cancelled registration slips (never reused).
CREATE TABLE dbo.PHIEUDKMH_DAHUY (
    SoPhieuDK VARCHAR(15) NOT NULL CONSTRAINT PK_PHIEUDKMH_DAHUY PRIMARY KEY,
    NgayHuy   DATETIME    NOT NULL CONSTRAINT DF_PHIEUHUY_Ngay DEFAULT (GETDATE())
);
GO

-- 9. TAIKHOAN (quan hệ 0..1 - 0..1 với SINHVIEN qua Filtered UNIQUE Index)
CREATE TABLE dbo.TAIKHOAN (
    TenDangNhap  VARCHAR(50)   NOT NULL,
    MatKhau      VARCHAR(255)  NOT NULL,
    HoTen        NVARCHAR(100) NOT NULL,
    MaVaiTro     VARCHAR(10)   NOT NULL,
    MSSV         VARCHAR(10)   NULL,
    TrangThai    BIT           NOT NULL CONSTRAINT DF_TAIKHOAN_TrangThai DEFAULT (1),
    CONSTRAINT PK_TAIKHOAN PRIMARY KEY (TenDangNhap),
    CONSTRAINT FK_TAIKHOAN_PHANQUYEN FOREIGN KEY (MaVaiTro) REFERENCES dbo.PHANQUYEN(MaVaiTro),
    CONSTRAINT FK_TAIKHOAN_SINHVIEN FOREIGN KEY (MSSV) REFERENCES dbo.SINHVIEN(MSSV)
);
GO

CREATE UNIQUE NONCLUSTERED INDEX UX_TAIKHOAN_MSSV
    ON dbo.TAIKHOAN(MSSV)
    WHERE MSSV IS NOT NULL;
GO

-- 10. LOAIMON
CREATE TABLE dbo.LOAIMON (
    MaLoaiMon        VARCHAR(10)  NOT NULL,
    TenLoaiMon       NVARCHAR(50) NOT NULL,
    SoTietTrenMotTC  INT          NOT NULL,
    DonGiaTinChi     DECIMAL(18,0) NOT NULL,  -- VND per credit (QD5)
    CONSTRAINT PK_LOAIMON PRIMARY KEY (MaLoaiMon),
    CONSTRAINT CK_LOAIMON_DonGia CHECK (DonGiaTinChi > 0),
    CONSTRAINT CK_LOAIMON_DinhMuc CHECK (SoTietTrenMotTC > 0)
);
GO

-- 11. MONHOC (bao gồm FK tự tham chiếu 0..1 môn tiên quyết - QĐ2-MR)
CREATE TABLE dbo.MONHOC (
    MaMonHoc        VARCHAR(10)   NOT NULL,
    TenMonHoc       NVARCHAR(100) NOT NULL,
    MaLoaiMon       VARCHAR(10)   NOT NULL,
    SoTiet          INT           NOT NULL,
    SoTinChi        INT           NOT NULL,
    MaMonTienQuyet  VARCHAR(10)   NULL,
    CONSTRAINT PK_MONHOC PRIMARY KEY (MaMonHoc),
    CONSTRAINT CK_MONHOC_SoTiet CHECK (SoTiet > 0),
    CONSTRAINT CK_MONHOC_SoTinChi CHECK (SoTinChi > 0),
    CONSTRAINT CK_MONHOC_KhongTuTienQuyet CHECK (MaMonTienQuyet IS NULL OR MaMonTienQuyet <> MaMonHoc),
    CONSTRAINT FK_MONHOC_LOAIMON FOREIGN KEY (MaLoaiMon) REFERENCES dbo.LOAIMON(MaLoaiMon),
    CONSTRAINT FK_MONHOC_TIENQUYET FOREIGN KEY (MaMonTienQuyet) REFERENCES dbo.MONHOC(MaMonHoc)
);
GO

-- 12. CHUONGTRINHHOC
CREATE TABLE dbo.CHUONGTRINHHOC (
    MaCTHoc   INT           IDENTITY(1,1) NOT NULL,
    MaNganh   VARCHAR(10)   NOT NULL,
    MaMonHoc  VARCHAR(10)   NOT NULL,
    HocKyCT   TINYINT       NOT NULL,
    GhiChu    NVARCHAR(200) NULL,
    CONSTRAINT PK_CHUONGTRINHHOC PRIMARY KEY (MaCTHoc),
    CONSTRAINT UQ_CHUONGTRINHHOC_Nganh_Mon UNIQUE (MaNganh, MaMonHoc),
    CONSTRAINT CK_CHUONGTRINHHOC_HocKy CHECK (HocKyCT BETWEEN 1 AND 8),
    CONSTRAINT FK_CTH_NGANH FOREIGN KEY (MaNganh) REFERENCES dbo.NGANH(MaNganh),
    CONSTRAINT FK_CTH_MONHOC FOREIGN KEY (MaMonHoc) REFERENCES dbo.MONHOC(MaMonHoc)
);
GO

-- 13. HOCKY
CREATE TABLE dbo.HOCKY (
    MaHocKy        VARCHAR(10)  NOT NULL,
    TenHocKy       NVARCHAR(50) NOT NULL,
    NamHoc         VARCHAR(20)  NOT NULL,
    NgayBatDau     DATE         NOT NULL,
    NgayKetThuc    DATE         NOT NULL,
    HanDongHocPhi  DATE         NOT NULL,
    LaHocKyChinh   BIT          NOT NULL CONSTRAINT DF_HOCKY_LaChinh DEFAULT (1),
    NgayMoDangKy   DATE         NULL,  -- NULL = registration not open
    NgayDongDangKy DATE         NULL,
    CONSTRAINT PK_HOCKY PRIMARY KEY (MaHocKy),
    CONSTRAINT CK_HOCKY_Ngay CHECK (NgayKetThuc >= NgayBatDau)
);
GO

-- 14. DSMONHOCMO
CREATE TABLE dbo.DSMONHOCMO (
    MaMonMo          VARCHAR(15) NOT NULL,
    MaHocKy          VARCHAR(10) NOT NULL,
    MaMonHoc         VARCHAR(10) NOT NULL,
    SoLuongToiDa     INT         NOT NULL,
    SoLuongDaDangKy  INT         NOT NULL CONSTRAINT DF_DSMM_DaDK DEFAULT (0),
    TrangThaiMo      BIT         NOT NULL CONSTRAINT DF_DSMM_Mo DEFAULT (1),
    CONSTRAINT PK_DSMONHOCMO PRIMARY KEY (MaMonMo),
    CONSTRAINT UQ_DSMONHOCMO_HK_Mon UNIQUE (MaHocKy, MaMonHoc),
    CONSTRAINT CK_DSMONHOCMO_SiSo CHECK (SoLuongToiDa > 0 AND SoLuongDaDangKy >= 0 AND SoLuongDaDangKy <= SoLuongToiDa),
    CONSTRAINT FK_DSMM_HOCKY FOREIGN KEY (MaHocKy) REFERENCES dbo.HOCKY(MaHocKy),
    CONSTRAINT FK_DSMM_MONHOC FOREIGN KEY (MaMonHoc) REFERENCES dbo.MONHOC(MaMonHoc)
);
GO

-- 15. PHIEUDKMH
CREATE TABLE dbo.PHIEUDKMH (
    SoPhieuDK         VARCHAR(15)   NOT NULL,
    MSSV              VARCHAR(10)   NOT NULL,
    MaHocKy           VARCHAR(10)   NOT NULL,
    NgayLap           DATETIME      NOT NULL CONSTRAINT DF_PHIEUDK_Ngay DEFAULT (GETDATE()),
    TongSoTinChi      INT           NOT NULL,
    TongHocPhiGoc     DECIMAL(18,0) NOT NULL,
    TiLeGiamApDung    DECIMAL(3,2)  NOT NULL,
    TongTienPhaiDong  DECIMAL(18,0) NOT NULL,
    SoTienDaDong      DECIMAL(18,0) NOT NULL CONSTRAINT DF_PHIEUDK_DaDong DEFAULT (0),
    SoTienConLai      DECIMAL(18,0) NOT NULL,
    CONSTRAINT PK_PHIEUDKMH PRIMARY KEY (SoPhieuDK),
    CONSTRAINT UQ_PHIEUDKMH_MSSV_HK UNIQUE (MSSV, MaHocKy),
    CONSTRAINT CK_PHIEUDKMH_Values CHECK (
        TongSoTinChi >= 0
        AND TongHocPhiGoc >= 0
        AND TiLeGiamApDung >= 0.00 AND TiLeGiamApDung <= 1.00
        AND TongTienPhaiDong >= 0 AND TongTienPhaiDong <= TongHocPhiGoc
        AND SoTienDaDong >= 0 AND SoTienDaDong <= TongTienPhaiDong
        AND SoTienConLai >= 0
    ),
    CONSTRAINT FK_PHIEUDK_SINHVIEN FOREIGN KEY (MSSV) REFERENCES dbo.SINHVIEN(MSSV),
    CONSTRAINT FK_PHIEUDK_HOCKY FOREIGN KEY (MaHocKy) REFERENCES dbo.HOCKY(MaHocKy)
);
GO

-- 16. CTPHIEUDKMH
CREATE TABLE dbo.CTPHIEUDKMH (
    SoPhieuDK            VARCHAR(15)   NOT NULL,
    MaMonMo              VARCHAR(15)   NOT NULL,
    SoTinChi             INT           NOT NULL,
    DonGiaTaiThoiDiemDK  DECIMAL(18,0) NOT NULL,
    HocPhiMon            DECIMAL(18,0) NOT NULL,
    CONSTRAINT PK_CTPHIEUDKMH PRIMARY KEY (SoPhieuDK, MaMonMo),
    CONSTRAINT CK_CTPHIEUDKMH_Values CHECK (SoTinChi > 0 AND DonGiaTaiThoiDiemDK > 0 AND HocPhiMon >= 0),
    CONSTRAINT FK_CTDK_PHIEUDK FOREIGN KEY (SoPhieuDK) REFERENCES dbo.PHIEUDKMH(SoPhieuDK),
    CONSTRAINT FK_CTDK_DSMM FOREIGN KEY (MaMonMo) REFERENCES dbo.DSMONHOCMO(MaMonMo)
);
GO

-- 17. PHIEUTHUHP
CREATE TABLE dbo.PHIEUTHUHP (
    SoPhieuThu        VARCHAR(15)   NOT NULL,
    SoPhieuDK         VARCHAR(15)   NOT NULL,
    NgayThu           DATETIME      NOT NULL CONSTRAINT DF_PHIEUTHU_Ngay DEFAULT (GETDATE()),
    SoTienThu         DECIMAL(18,0) NOT NULL,
    NguoiThu          NVARCHAR(50)  NOT NULL,
    HinhThucThanhToan NVARCHAR(50)  NOT NULL,
    NguoiDuyetDacCach NVARCHAR(50)  NULL,  -- set only for late ("đặc cách") payments
    LyDoDacCach       NVARCHAR(200) NULL,
    CONSTRAINT PK_PHIEUTHUHP PRIMARY KEY (SoPhieuThu),
    CONSTRAINT CK_PHIEUTHU_Tien CHECK (SoTienThu > 0),
    CONSTRAINT CK_PHIEUTHU_HinhThuc CHECK (HinhThucThanhToan IN (N'Tiền mặt', N'Chuyển khoản')),
    CONSTRAINT FK_PHIEUTHU_PHIEUDK FOREIGN KEY (SoPhieuDK) REFERENCES dbo.PHIEUDKMH(SoPhieuDK)
);
GO

-- 18. BAOCAO
CREATE TABLE dbo.BAOCAO (
    MaBaoCao       VARCHAR(15)   NOT NULL,
    MaHocKy        VARCHAR(10)   NOT NULL,
    NgayLapBaoCao  DATETIME      NOT NULL CONSTRAINT DF_BAOCAO_Ngay DEFAULT (GETDATE()),
    NguoiLap       NVARCHAR(50)  NOT NULL,
    TongSoSVNo     INT           NOT NULL,
    TongTienNo     DECIMAL(18,0) NOT NULL,
    CONSTRAINT PK_BAOCAO PRIMARY KEY (MaBaoCao),
    CONSTRAINT CK_BAOCAO_Values CHECK (TongSoSVNo >= 0 AND TongTienNo >= 0),
    CONSTRAINT FK_BAOCAO_HOCKY FOREIGN KEY (MaHocKy) REFERENCES dbo.HOCKY(MaHocKy)
);
GO

-- 19. CTBAOCAO
CREATE TABLE dbo.CTBAOCAO (
    MaBaoCao          VARCHAR(15)   NOT NULL,
    MSSV              VARCHAR(10)   NOT NULL,
    TongHocPhiGoc     DECIMAL(18,0) NOT NULL,
    TongTienPhaiDong  DECIMAL(18,0) NOT NULL,
    SoTienDaDong      DECIMAL(18,0) NOT NULL,
    SoTienConLai      DECIMAL(18,0) NOT NULL,
    GhiChuXuLy        NVARCHAR(100) NULL,
    HoTen             NVARCHAR(100) NULL,  -- name, major and priority object as of the snapshot
    TenNganh          NVARCHAR(100) NULL,
    TenDoiTuong       NVARCHAR(100) NULL,
    CONSTRAINT PK_CTBAOCAO PRIMARY KEY (MaBaoCao, MSSV),
    CONSTRAINT CK_CTBAOCAO_Values CHECK (
        TongHocPhiGoc >= 0
        AND TongTienPhaiDong >= 0 AND TongTienPhaiDong <= TongHocPhiGoc
        AND SoTienDaDong >= 0
        AND SoTienConLai > 0
    ),
    CONSTRAINT FK_CTBC_BAOCAO FOREIGN KEY (MaBaoCao) REFERENCES dbo.BAOCAO(MaBaoCao),
    CONSTRAINT FK_CTBC_SINHVIEN FOREIGN KEY (MSSV) REFERENCES dbo.SINHVIEN(MSSV)
);
GO

-- 20. THAMSO (chỉ dùng SELECT và UPDATE trong ứng dụng)
CREATE TABLE dbo.THAMSO (
    TenThamSo    VARCHAR(50)   NOT NULL,
    GiaTri       NVARCHAR(100) NOT NULL,
    KieuDuLieu   VARCHAR(20)   NOT NULL,
    DonViTinh    NVARCHAR(30)  NULL,
    NgayCapNhat  DATETIME      NOT NULL CONSTRAINT DF_THAMSO_Ngay DEFAULT (GETDATE()),
    GiaiThich    NVARCHAR(200) NULL,
    CONSTRAINT PK_THAMSO PRIMARY KEY (TenThamSo)
);
GO

-- =============================================================================
-- PHẦN 2: TẠO 7 NON-CLUSTERED INDEX TỐI ƯU HIỆU NĂNG (BẢNG 3.6)
-- =============================================================================

CREATE NONCLUSTERED INDEX IX_SINHVIEN_HoTen
    ON dbo.SINHVIEN(HoTen);
GO

CREATE NONCLUSTERED INDEX IX_SINHVIEN_MaNganh
    ON dbo.SINHVIEN(MaNganh);
GO

CREATE NONCLUSTERED INDEX IX_MONHOC_TenMonHoc
    ON dbo.MONHOC(TenMonHoc);
GO

CREATE NONCLUSTERED INDEX IX_DSMO_HocKy
    ON dbo.DSMONHOCMO(MaHocKy, MaMonHoc);
GO

CREATE NONCLUSTERED INDEX IX_PHIEUDK_MSSV_HK
    ON dbo.PHIEUDKMH(MSSV, MaHocKy);
GO

CREATE NONCLUSTERED INDEX IX_PHIEUDK_SoTienConLai
    ON dbo.PHIEUDKMH(SoTienConLai);
GO

CREATE NONCLUSTERED INDEX IX_PHIEUTHU_SoPhieuDK
    ON dbo.PHIEUTHUHP(SoPhieuDK);
GO

-- =============================================================================
-- PHẦN 3: TẠO 2 KHUNG NHÌN READ-ONLY PHỤC VỤ TRA CỨU (MỤC 3.2.12.8)
-- =============================================================================

CREATE VIEW dbo.v_TraCuuSinhVien
AS
SELECT
    sv.MSSV,
    sv.HoTen,
    sv.NgaySinh,
    sv.GioiTinh,
    sv.DiaChi,
    h.TenHuyen,
    t.TenTinh,
    h.VungSauVungXa,
    n.MaNganh,
    n.TenNganh,
    k.MaKhoa,
    k.TenKhoa,
    dt.MaDoiTuong,
    dt.TenDoiTuong,
    dt.TiLeGiamHocPhi
FROM dbo.SINHVIEN sv
INNER JOIN dbo.HUYEN h     ON sv.MaHuyen = h.MaHuyen
INNER JOIN dbo.TINH t      ON h.MaTinh = t.MaTinh
INNER JOIN dbo.NGANH n     ON sv.MaNganh = n.MaNganh
INNER JOIN dbo.KHOA k      ON n.MaKhoa = k.MaKhoa
INNER JOIN dbo.DOITUONG dt ON sv.MaDoiTuong = dt.MaDoiTuong;
GO

CREATE VIEW dbo.v_TraCuuCongNo
AS
SELECT
    p.SoPhieuDK,
    p.MSSV,
    sv.HoTen,
    n.TenNganh,
    hk.MaHocKy,
    hk.TenHocKy,
    hk.NamHoc,
    hk.HanDongHocPhi,
    p.NgayLap,
    p.TongSoTinChi,
    p.TongHocPhiGoc,
    p.TiLeGiamApDung,
    p.TongTienPhaiDong,
    p.SoTienDaDong,
    p.SoTienConLai
FROM dbo.PHIEUDKMH p
INNER JOIN dbo.SINHVIEN sv ON p.MSSV = sv.MSSV
INNER JOIN dbo.NGANH n     ON sv.MaNganh = n.MaNganh
INNER JOIN dbo.HOCKY hk    ON p.MaHocKy = hk.MaHocKy;
GO

-- =============================================================================
-- PHẦN 4: DỮ LIỆU KHỞI TẠO CHUẨN (9 THAM SỐ, RBAC 14 MÀN HÌNH & DỮ LIỆU MẪU)
-- =============================================================================

-- 4.1. 4 vai trò RBAC
INSERT INTO dbo.PHANQUYEN (MaVaiTro, TenVaiTro, MoTaQuyen) VALUES
('ADMIN',    N'Quản trị viên',     N'Quản lý tài khoản, phân quyền màn hình (UC09) và cấu hình tham số quy định (UC08)'),
('DAOTAO',   N'Nhân viên Giáo vụ', N'Quản lý hồ sơ SV (BM1), môn học (BM2), CTH (BM3), môn mở (BM4) và hỗ trợ ĐKHP (UC05)'),
('TAIVU',    N'Nhân viên Tài vụ',  N'Thu học phí nhiều đợt (BM6) và lập báo cáo sinh viên chưa đóng học phí (BM7)'),
('SINHVIEN', N'Sinh viên',         N'Trực tiếp đăng ký học phần (BM5), xem công nợ và tra cứu thông tin cá nhân');
GO

-- 4.2. Ma trận phân quyền 14 màn hình
INSERT INTO dbo.PHANQUYENMANHINH (MaVaiTro, MaManHinh) VALUES
-- ADMIN (toàn quyền hệ thống)
('ADMIN','vDangNhap'),('ADMIN','vDoiMatKhau'),('ADMIN','vTrangChu'),
('ADMIN','vHoSoSinhVien'),('ADMIN','vDanhSachMonHoc'),('ADMIN','vChuongTrinhHoc'),('ADMIN','vMonHocMo'),
('ADMIN','vPhieuDKHP'),('ADMIN','vPhieuThuHocPhi'),('ADMIN','vTraCuu'),('ADMIN','vBaoCaoChuaDongHP'),
('ADMIN','vQuanLyThamSo'),('ADMIN','vQuanLyTaiKhoan'),('ADMIN','vDanhMuc'),
-- DAOTAO
('DAOTAO','vDangNhap'),('DAOTAO','vDoiMatKhau'),('DAOTAO','vTrangChu'),
('DAOTAO','vHoSoSinhVien'),('DAOTAO','vDanhSachMonHoc'),('DAOTAO','vChuongTrinhHoc'),('DAOTAO','vMonHocMo'),
('DAOTAO','vPhieuDKHP'),('DAOTAO','vTraCuu'),('DAOTAO','vDanhMuc'),
-- TAIVU
('TAIVU','vDangNhap'),('TAIVU','vDoiMatKhau'),('TAIVU','vTrangChu'),
('TAIVU','vPhieuThuHocPhi'),('TAIVU','vTraCuu'),('TAIVU','vBaoCaoChuaDongHP'),
-- SINHVIEN
('SINHVIEN','vDangNhap'),('SINHVIEN','vDoiMatKhau'),('SINHVIEN','vTrangChu'),
('SINHVIEN','vPhieuDKHP'),('SINHVIEN','vTraCuu');
GO

-- 4.3. 9 tham số trong THAMSO (đơn giá tín chỉ nằm ở LOAIMON)
INSERT INTO dbo.THAMSO (TenThamSo, GiaTri, KieuDuLieu, DonViTinh, GiaiThich) VALUES
('TuoiToiThieu',         N'18',    'int',     N'Tuổi',    N'QĐ1-MR: Tuổi tối thiểu khi tiếp nhận hồ sơ sinh viên'),
('TuoiToiDa',            N'25',    'int',     N'Tuổi',    N'QĐ1-MR: Tuổi tối đa khi tiếp nhận hồ sơ sinh viên'),
('SoTCToiThieu',         N'10',    'int',     N'Tín chỉ', N'QĐ5-MR: Tổng số tín chỉ tối thiểu mỗi phiếu ĐKHP trong học kỳ'),
('SoTCToiDa',            N'24',    'int',     N'Tín chỉ', N'QĐ5-MR: Tổng số tín chỉ tối đa mỗi phiếu ĐKHP trong học kỳ'),
('SiSoToiThieuMoLop',    N'15',    'int',     N'SV',      N'QĐ4-MR: Sĩ số tối thiểu cho phép mở lớp học phần'),
('SiSoToiDaMacDinh',     N'80',    'int',     N'SV',      N'QĐ4-MR: Sĩ số tối đa mặc định khi mở lớp học phần'),
('SoHocKyToiDaTrongNam', N'3',     'int',     N'Học kỳ',  N'QĐ4-MR: Tối đa 3 học kỳ trong năm (HK I, HK II, HK Hè)'),
('AD_DKMonNgoaiCTH',     N'0',     'bit',     N'Cờ',      N'QĐ3, QĐ5-MR: 0 = chỉ đăng ký môn thuộc CTH; 1 = cho phép ngoài CTH'),
('SoNgayChoPhepHuyMon',  N'14',    'int',     N'Ngày',    N'QĐ5-MR: Số ngày cho phép hiệu chỉnh/hủy môn kể từ ngày mở ĐK');
GO

-- 4.4. Bảng tham số danh mục còn lại (LOAIMON, DOITUONG - Bảng 3.28 mục 10–12)
INSERT INTO dbo.LOAIMON (MaLoaiMon, TenLoaiMon, SoTietTrenMotTC, DonGiaTinChi) VALUES
('LT', N'Lý thuyết',  15, 27000),
('TH', N'Thực hành',  30, 37000);
GO

INSERT INTO dbo.DOITUONG (MaDoiTuong, TenDoiTuong, TiLeGiamHocPhi, DoUuTien, TheoHuyenVungSau) VALUES
('LS',   N'Con liệt sĩ',                 0.80, 1, 0),
('TB',   N'Con thương binh',             0.50, 2, 0),
('VSVX', N'Sinh viên vùng sâu vùng xa',  0.30, 3, 1),
('KUT',  N'Không thuộc diện ưu tiên',    0.00, 4, 0);
GO

-- 4.5. Danh mục Khoa, Ngành, Tỉnh, Huyện
INSERT INTO dbo.KHOA (MaKhoa, TenKhoa) VALUES
('CNPM', N'Công nghệ Phần mềm'),
('HTTT', N'Hệ thống Thông tin');
GO

INSERT INTO dbo.NGANH (MaNganh, TenNganh, MaKhoa) VALUES
('KTPM', N'Kỹ thuật Phần mềm', 'CNPM'),
('HTTT', N'Hệ thống Thông tin', 'HTTT');
GO

INSERT INTO dbo.TINH (MaTinh, TenTinh) VALUES
('HCM', N'TP. Hồ Chí Minh'),
('BD',  N'Bình Dương'),
('BP',  N'Bình Phước');
GO

INSERT INTO dbo.HUYEN (MaHuyen, TenHuyen, MaTinh, VungSauVungXa) VALUES
('TDC', N'TP. Thủ Đức',     'HCM', 0),
('DA',  N'TP. Dĩ An',       'BD',  0),
('BDG', N'Huyện Bù Đăng',   'BP',  1);
GO

-- 4.6. Sinh viên & Tài khoản mẫu (Nhóm 25 + cán bộ)
INSERT INTO dbo.SINHVIEN (MSSV, HoTen, NgaySinh, GioiTinh, DiaChi, MaHuyen, MaDoiTuong, MaNganh) VALUES
('24520518', N'Vũ Minh Hiếu',      '2006-03-15', N'Nam', N'KTX Khu A, Thủ Đức', 'TDC', 'LS',   'KTPM'),
('24520501', N'Nguyễn Duy Hiếu',   '2006-05-20', N'Nam', N'Xã Đức Liễu, Bù Đăng','BDG', 'VSVX', 'KTPM'),
('24520491', N'Lê Đình Hiếu',      '2006-07-10', N'Nam', N'Phường Đông Hòa',    'DA',  'KUT',  'KTPM'),
('24520370', N'Hà Phan Khánh Duy', '2006-09-18', N'Nam', N'KTX Khu B, Thủ Đức', 'TDC', 'TB',   'KTPM');

INSERT INTO dbo.SINHVIEN_DOITUONG (MSSV, MaDoiTuong, TuDong)
SELECT sv.MSSV, sv.MaDoiTuong, CASE WHEN d.TheoHuyenVungSau = 1 OR d.TiLeGiamHocPhi = 0 THEN 1 ELSE 0 END
FROM dbo.SINHVIEN sv INNER JOIN dbo.DOITUONG d ON d.MaDoiTuong = sv.MaDoiTuong;
GO

-- Lưu ý: Chuỗi MatKhau dưới đây là giá trị placeholder dạng băm SHA256/PBKDF2 minh họa khi khởi tạo
INSERT INTO dbo.TAIKHOAN (TenDangNhap, MatKhau, HoTen, MaVaiTro, MSSV, TrangThai) VALUES
('admin',     '$PBKDF2$100000$DemoSaltAdmin$HashedPlaceholderValue001',   N'Quản trị Hệ thống',  'ADMIN',    NULL,       1),
('daotao01',  '$PBKDF2$100000$DemoSaltDaoTao$HashedPlaceholderValue002',  N'Trần Văn Giáo Vụ',   'DAOTAO',   NULL,       1),
('taivu01',   '$PBKDF2$100000$DemoSaltTaiVu$HashedPlaceholderValue003',   N'Lê Thị Lan',         'TAIVU',    NULL,       1),
('24520501',  '$PBKDF2$100000$DemoSaltSV501$HashedPlaceholderValue004',   N'Nguyễn Duy Hiếu',    'SINHVIEN', '24520501', 1);
GO

-- 4.7. Môn học, Chương trình học, Học kỳ & Môn học mở mẫu (khớp bộ kiểm chứng 418.000đ)
INSERT INTO dbo.MONHOC (MaMonHoc, TenMonHoc, MaLoaiMon, SoTiet, SoTinChi, MaMonTienQuyet) VALUES
('IT003',    N'Cấu trúc dữ liệu và Giải thuật', 'LT', 60, 4, NULL),
('IT004',    N'Cơ sở Dữ liệu',                  'LT', 45, 3, 'IT003'),
('SE104',    N'Nhập môn Công nghệ Phần mềm',    'LT', 45, 3, NULL),
('SE104_TH', N'Thực hành Nhập môn CNPM',        'TH', 60, 2, NULL),
('IT004_TH', N'Thực hành Cơ sở Dữ liệu',        'TH', 60, 2, NULL),
('IT002',    N'Lập trình hướng đối tượng',      'LT', 60, 4, NULL),
('MA006',    N'Giải tích',                      'LT', 60, 4, NULL),
('SS006',    N'Pháp luật đại cương',            'LT', 30, 2, NULL);
GO

INSERT INTO dbo.CHUONGTRINHHOC (MaNganh, MaMonHoc, HocKyCT, GhiChu) VALUES
('KTPM', 'IT003',    3, N'Bắt buộc'),
('KTPM', 'IT004',    4, N'Bắt buộc'),
('KTPM', 'SE104',    5, N'Bắt buộc'),
('KTPM', 'SE104_TH', 5, N'Bắt buộc'),
('KTPM', 'IT004_TH', 4, N'Bắt buộc'),
('KTPM', 'IT002',    2, N'Bắt buộc'),
('KTPM', 'MA006',    1, N'Bắt buộc'),
('KTPM', 'SS006',    1, N'Bắt buộc');
GO

INSERT INTO dbo.HOCKY (MaHocKy, TenHocKy, NamHoc, NgayBatDau, NgayKetThuc, HanDongHocPhi, LaHocKyChinh, NgayMoDangKy, NgayDongDangKy) VALUES
('HK2_2526', N'Học kỳ II', '2025-2026', '2026-02-09', '2026-06-14', '2026-04-10', 1, '2026-01-12', '2026-02-01'),
('HK1_2627', N'Học kỳ I',  '2026-2027', '2026-09-07', '2027-01-10', '2026-10-30', 1, '2026-08-17', '2026-09-20'),
('HK2_2627', N'Học kỳ II', '2026-2027', '2027-01-25', '2027-06-06', '2027-03-15', 1, '2026-12-21', '2027-01-24');
GO

INSERT INTO dbo.DSMONHOCMO (MaMonMo, MaHocKy, MaMonHoc, SoLuongToiDa, SoLuongDaDangKy, TrangThaiMo) VALUES
('HK1_SE104',   'HK1_2627', 'SE104',    80, 1, 1),
('HK1_IT003',   'HK1_2627', 'IT003',    80, 0, 1),
('HK1_IT004',   'HK1_2627', 'IT004',    80, 1, 1),
('HK1_SE104TH', 'HK1_2627', 'SE104_TH', 40, 1, 1),
('HK1_IT004TH', 'HK1_2627', 'IT004_TH', 40, 1, 1),
('HK2_SE104',   'HK2_2627', 'SE104',    80, 0, 1),
('HK2_IT003',   'HK2_2627', 'IT003',    80, 0, 1),
('HK2_IT004',   'HK2_2627', 'IT004',    80, 0, 1),
('HK2_SE104TH', 'HK2_2627', 'SE104_TH', 40, 0, 1),
('HK2_IT004TH', 'HK2_2627', 'IT004_TH', 40, 0, 1),
('HK2_IT002',   'HK2_2627', 'IT002',    80, 0, 1),
('HK1_IT002',   'HK1_2627', 'IT002',    80, 1, 1),
('HK526_IT003', 'HK2_2526', 'IT003',    80, 1, 0),
('HK526_MA006', 'HK2_2526', 'MA006',    80, 1, 0),
('HK526_SS006', 'HK2_2526', 'SS006',    80, 1, 0);
GO

-- 4.8. Giao dịch mẫu chuẩn cho MSSV 24520501 (10 LT + 4 TH = 14 TC = 418.000đ gốc; -30% = 292.600đ)
-- Earlier semester (fully paid): IT003 is taken here, so IT004 in HK1 satisfies its prerequisite.
INSERT INTO dbo.PHIEUDKMH (SoPhieuDK, MSSV, MaHocKy, NgayLap, TongSoTinChi, TongHocPhiGoc, TiLeGiamApDung, TongTienPhaiDong, SoTienDaDong, SoTienConLai) VALUES
('DK2526_0001', '24520501', 'HK2_2526', '2026-01-15T09:00:00', 10, 270000, 0.30, 189000, 189000, 0);

INSERT INTO dbo.CTPHIEUDKMH (SoPhieuDK, MaMonMo, SoTinChi, DonGiaTaiThoiDiemDK, HocPhiMon) VALUES
('DK2526_0001', 'HK526_IT003', 4, 27000, 108000),
('DK2526_0001', 'HK526_MA006', 4, 27000, 108000),
('DK2526_0001', 'HK526_SS006', 2, 27000,  54000);

INSERT INTO dbo.PHIEUTHUHP (SoPhieuThu, SoPhieuDK, NgayThu, SoTienThu, NguoiThu, HinhThucThanhToan) VALUES
('PT2526_0001', 'DK2526_0001', '2026-03-02T10:00:00', 189000, N'Lê Thị Lan', N'Tiền mặt');
GO

INSERT INTO dbo.PHIEUDKMH (SoPhieuDK, MSSV, MaHocKy, NgayLap, TongSoTinChi, TongHocPhiGoc, TiLeGiamApDung, TongTienPhaiDong, SoTienDaDong, SoTienConLai) VALUES
('DK2627_0001', '24520501', 'HK1_2627', '2026-09-12T09:30:00', 14, 418000, 0.30, 292600, 150000, 142600);
GO

INSERT INTO dbo.CTPHIEUDKMH (SoPhieuDK, MaMonMo, SoTinChi, DonGiaTaiThoiDiemDK, HocPhiMon) VALUES
('DK2627_0001', 'HK1_SE104',   3, 27000,  81000),
('DK2627_0001', 'HK1_IT002',   4, 27000, 108000),
('DK2627_0001', 'HK1_IT004',   3, 27000,  81000),
('DK2627_0001', 'HK1_SE104TH', 2, 37000,  74000),
('DK2627_0001', 'HK1_IT004TH', 2, 37000,  74000);
GO

INSERT INTO dbo.PHIEUTHUHP (SoPhieuThu, SoPhieuDK, NgayThu, SoTienThu, NguoiThu, HinhThucThanhToan) VALUES
('PT2627_0001', 'DK2627_0001', '2026-09-15T10:15:00', 150000, N'Lê Thị Lan', N'Chuyển khoản');
GO

SET NOEXEC OFF;
GO
