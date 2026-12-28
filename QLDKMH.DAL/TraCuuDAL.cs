using System.Data;
using Microsoft.Data.SqlClient;
using QLDKMH.DTO;

namespace QLDKMH.DAL;

public class TraCuuDAL
{
    private readonly DataProvider _db = DataProvider.Instance;

    public List<SinhVienDTO> TraCuuSinhVien(string? keyword = null, string? maNganh = null, string? onlyMssv = null, string? maKhoa = null)
    {
        const string sql = @"
            SELECT MSSV, HoTen, NgaySinh, GioiTinh, DiaChi,
                   TenHuyen, VungSauVungXa, TenTinh,
                   MaNganh, TenNganh, MaKhoa, TenKhoa,
                   MaDoiTuong, TenDoiTuong, TiLeGiamHocPhi
            FROM dbo.v_TraCuuSinhVien
            WHERE (@OnlyMssv = '' OR MSSV = @OnlyMssv)
              AND (@MaNganh = '' OR MaNganh = @MaNganh)
              AND (@MaKhoa = '' OR MaKhoa = @MaKhoa)
              AND (@Keyword = N'' OR MSSV LIKE N'%' + @Keyword + N'%' OR HoTen LIKE N'%' + @Keyword + N'%' OR TenHuyen LIKE N'%' + @Keyword + N'%')
            ORDER BY MSSV";

        var dt = _db.ExecuteQuery(sql, new[]
        {
            new SqlParameter("@OnlyMssv", SqlDbType.VarChar, 10) { Value = (onlyMssv ?? string.Empty).Trim() },
            new SqlParameter("@MaKhoa", SqlDbType.VarChar, 10) { Value = (maKhoa ?? string.Empty).Trim() },
            new SqlParameter("@MaNganh", SqlDbType.VarChar, 10) { Value = (maNganh ?? string.Empty).Trim() },
            new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (keyword ?? string.Empty).Trim() }
        });

        var list = new List<SinhVienDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new SinhVienDTO(row));
        return list;
    }

    public List<ChuongTrinhHocDTO> TraCuuChuongTrinhHoc(string? keyword = null, string? maNganh = null, string? maKhoa = null)
    {
        const string sql = @"
            SELECT cth.MaCTHoc, cth.MaNganh, cth.MaMonHoc, cth.HocKyCT, cth.GhiChu,
                   n.TenNganh, n.MaKhoa, k.TenKhoa,
                   mh.TenMonHoc, mh.MaLoaiMon, lm.TenLoaiMon, mh.SoTiet, mh.SoTinChi
            FROM dbo.CHUONGTRINHHOC cth
            INNER JOIN dbo.NGANH n   ON cth.MaNganh = n.MaNganh
            INNER JOIN dbo.KHOA k    ON n.MaKhoa = k.MaKhoa
            INNER JOIN dbo.MONHOC mh ON cth.MaMonHoc = mh.MaMonHoc
            INNER JOIN dbo.LOAIMON lm ON mh.MaLoaiMon = lm.MaLoaiMon
            WHERE (@MaNganh = '' OR cth.MaNganh = @MaNganh)
              AND (@MaKhoa = '' OR n.MaKhoa = @MaKhoa)
              AND (@Keyword = N'' OR cth.MaMonHoc LIKE N'%' + @Keyword + N'%' OR mh.TenMonHoc LIKE N'%' + @Keyword + N'%' OR n.TenNganh LIKE N'%' + @Keyword + N'%')
            ORDER BY n.TenNganh, cth.HocKyCT, cth.MaMonHoc";

        var dt = _db.ExecuteQuery(sql, new[]
        {
            new SqlParameter("@MaKhoa", SqlDbType.VarChar, 10) { Value = (maKhoa ?? string.Empty).Trim() },
            new SqlParameter("@MaNganh", SqlDbType.VarChar, 10) { Value = (maNganh ?? string.Empty).Trim() },
            new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (keyword ?? string.Empty).Trim() }
        });

        var list = new List<ChuongTrinhHocDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new ChuongTrinhHocDTO(row));
        return list;
    }

    public List<PhieuDKMHDTO> TraCuuPhieuDKHP(string? keyword = null, string? maHocKy = null, string? onlyMssv = null)
    {
        const string sql = @"
            SELECT p.SoPhieuDK, p.MSSV, p.MaHocKy, p.NgayLap, p.TongSoTinChi, p.TongHocPhiGoc,
                   p.TiLeGiamApDung, p.TongTienPhaiDong, p.SoTienDaDong, p.SoTienConLai,
                   sv.HoTen, n.TenNganh, hk.TenHocKy, hk.NamHoc, hk.HanDongHocPhi
            FROM dbo.PHIEUDKMH p
            INNER JOIN dbo.SINHVIEN sv ON p.MSSV = sv.MSSV
            INNER JOIN dbo.NGANH n     ON sv.MaNganh = n.MaNganh
            INNER JOIN dbo.HOCKY hk    ON p.MaHocKy = hk.MaHocKy
            WHERE (@OnlyMssv = '' OR p.MSSV = @OnlyMssv)
              AND (@MaHocKy = '' OR p.MaHocKy = @MaHocKy)
              AND (@Keyword = N'' OR p.SoPhieuDK LIKE N'%' + @Keyword + N'%' OR p.MSSV LIKE N'%' + @Keyword + N'%' OR sv.HoTen LIKE N'%' + @Keyword + N'%')
            ORDER BY p.NgayLap DESC";

        var dt = _db.ExecuteQuery(sql, new[]
        {
            new SqlParameter("@OnlyMssv", SqlDbType.VarChar, 10) { Value = (onlyMssv ?? string.Empty).Trim() },
            new SqlParameter("@MaHocKy", SqlDbType.VarChar, 10) { Value = (maHocKy ?? string.Empty).Trim() },
            new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (keyword ?? string.Empty).Trim() }
        });

        var list = new List<PhieuDKMHDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new PhieuDKMHDTO(row));
        return list;
    }

    public List<PhieuThuHPDTO> TraCuuBienLai(string? keyword = null, string? maHocKy = null, string? onlyMssv = null)
    {
        const string sql = @"
            SELECT pt.SoPhieuThu, pt.SoPhieuDK, pt.NgayThu, pt.SoTienThu, pt.NguoiThu, pt.HinhThucThanhToan,
                   p.MSSV, sv.HoTen, p.MaHocKy, hk.TenHocKy + N' · ' + hk.NamHoc AS TenHocKy
            FROM dbo.PHIEUTHUHP pt
            INNER JOIN dbo.PHIEUDKMH p ON pt.SoPhieuDK = p.SoPhieuDK
            INNER JOIN dbo.SINHVIEN sv ON p.MSSV = sv.MSSV
            INNER JOIN dbo.HOCKY hk    ON p.MaHocKy = hk.MaHocKy
            WHERE (@OnlyMssv = '' OR p.MSSV = @OnlyMssv)
              AND (@MaHocKy = '' OR p.MaHocKy = @MaHocKy)
              AND (@Keyword = N'' OR pt.SoPhieuThu LIKE N'%' + @Keyword + N'%' OR pt.SoPhieuDK LIKE N'%' + @Keyword + N'%' OR p.MSSV LIKE N'%' + @Keyword + N'%' OR sv.HoTen LIKE N'%' + @Keyword + N'%')
            ORDER BY pt.NgayThu DESC";

        var dt = _db.ExecuteQuery(sql, new[]
        {
            new SqlParameter("@OnlyMssv", SqlDbType.VarChar, 10) { Value = (onlyMssv ?? string.Empty).Trim() },
            new SqlParameter("@MaHocKy", SqlDbType.VarChar, 10) { Value = (maHocKy ?? string.Empty).Trim() },
            new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (keyword ?? string.Empty).Trim() }
        });

        var list = new List<PhieuThuHPDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new PhieuThuHPDTO(row));
        return list;
    }

    public List<PhieuDKMHDTO> TraCuuCongNo(string? keyword = null, string? maHocKy = null, string? onlyMssv = null)
    {
        const string sql = @"
            SELECT SoPhieuDK, MSSV, HoTen, TenNganh, MaHocKy, TenHocKy, NamHoc, HanDongHocPhi,
                   NgayLap, TongSoTinChi, TongHocPhiGoc, TiLeGiamApDung, TongTienPhaiDong, SoTienDaDong, SoTienConLai
            FROM dbo.v_TraCuuCongNo
            WHERE (@OnlyMssv = '' OR MSSV = @OnlyMssv)
              AND (@MaHocKy = '' OR MaHocKy = @MaHocKy)
              AND (@Keyword = N'' OR SoPhieuDK LIKE N'%' + @Keyword + N'%' OR MSSV LIKE N'%' + @Keyword + N'%' OR HoTen LIKE N'%' + @Keyword + N'%')
            ORDER BY SoTienConLai DESC, NgayLap DESC";

        var dt = _db.ExecuteQuery(sql, new[]
        {
            new SqlParameter("@OnlyMssv", SqlDbType.VarChar, 10) { Value = (onlyMssv ?? string.Empty).Trim() },
            new SqlParameter("@MaHocKy", SqlDbType.VarChar, 10) { Value = (maHocKy ?? string.Empty).Trim() },
            new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (keyword ?? string.Empty).Trim() }
        });

        var list = new List<PhieuDKMHDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new PhieuDKMHDTO(row));
        return list;
    }
}
