using System.Data;
using Microsoft.Data.SqlClient;
using QLDKMH.DTO;

namespace QLDKMH.DAL;

public class SinhVienDAL
{
    private readonly DataProvider _db = DataProvider.Instance;

    public List<SinhVienDTO> GetList(string? keyword = null, string? maNganh = null, string? maDoiTuong = null)
    {
        const string sql = @"
            SELECT sv.MSSV, sv.HoTen, sv.NgaySinh, sv.GioiTinh, sv.DiaChi,
                   sv.MaHuyen, sv.MaDoiTuong, sv.MaNganh,
                   h.TenHuyen, h.MaTinh, h.VungSauVungXa, t.TenTinh,
                   dt.TenDoiTuong, dt.TiLeGiamHocPhi,
                   n.TenNganh, n.MaKhoa, k.TenKhoa
            FROM dbo.SINHVIEN sv
            INNER JOIN dbo.HUYEN h     ON sv.MaHuyen = h.MaHuyen
            INNER JOIN dbo.TINH t      ON h.MaTinh = t.MaTinh
            INNER JOIN dbo.DOITUONG dt ON sv.MaDoiTuong = dt.MaDoiTuong
            INNER JOIN dbo.NGANH n     ON sv.MaNganh = n.MaNganh
            INNER JOIN dbo.KHOA k      ON n.MaKhoa = k.MaKhoa
            WHERE (@Keyword = N'' OR sv.MSSV LIKE N'%' + @Keyword + N'%' OR sv.HoTen LIKE N'%' + @Keyword + N'%')
              AND (@MaNganh = '' OR sv.MaNganh = @MaNganh)
              AND (@MaDoiTuong = '' OR sv.MaDoiTuong = @MaDoiTuong)
            ORDER BY sv.MSSV";

        var dt = _db.ExecuteQuery(sql, new[]
        {
            new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (keyword ?? string.Empty).Trim() },
            new SqlParameter("@MaNganh", SqlDbType.VarChar, 10) { Value = (maNganh ?? string.Empty).Trim() },
            new SqlParameter("@MaDoiTuong", SqlDbType.VarChar, 10) { Value = (maDoiTuong ?? string.Empty).Trim() }
        });

        var list = new List<SinhVienDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new SinhVienDTO(row));
        return list;
    }

    public SinhVienDTO? GetByMSSV(string mssv)
    {
        const string sql = @"
            SELECT sv.MSSV, sv.HoTen, sv.NgaySinh, sv.GioiTinh, sv.DiaChi,
                   sv.MaHuyen, sv.MaDoiTuong, sv.MaNganh,
                   h.TenHuyen, h.MaTinh, h.VungSauVungXa, t.TenTinh,
                   dt.TenDoiTuong, dt.TiLeGiamHocPhi,
                   n.TenNganh, n.MaKhoa, k.TenKhoa
            FROM dbo.SINHVIEN sv
            INNER JOIN dbo.HUYEN h     ON sv.MaHuyen = h.MaHuyen
            INNER JOIN dbo.TINH t      ON h.MaTinh = t.MaTinh
            INNER JOIN dbo.DOITUONG dt ON sv.MaDoiTuong = dt.MaDoiTuong
            INNER JOIN dbo.NGANH n     ON sv.MaNganh = n.MaNganh
            INNER JOIN dbo.KHOA k      ON n.MaKhoa = k.MaKhoa
            WHERE sv.MSSV = @MSSV";

        var dt = _db.ExecuteQuery(sql, new[] { new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = mssv } });
        return dt.Rows.Count > 0 ? new SinhVienDTO(dt.Rows[0]) : null;
    }

    public bool Exists(string mssv)
    {
        var cnt = Convert.ToInt32(_db.ExecuteScalar(
            "SELECT COUNT(*) FROM dbo.SINHVIEN WHERE MSSV = @MSSV",
            new[] { new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = mssv } }) ?? 0);
        return cnt > 0;
    }

    public bool HasRelatedRecords(string mssv)
    {
        const string sql = @"
            SELECT
                (SELECT COUNT(*) FROM dbo.PHIEUDKMH WHERE MSSV = @MSSV) +
                (SELECT COUNT(*) FROM dbo.TAIKHOAN WHERE MSSV = @MSSV) +
                (SELECT COUNT(*) FROM dbo.CTBAOCAO WHERE MSSV = @MSSV)";
        var cnt = Convert.ToInt32(_db.ExecuteScalar(sql, new[] { new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = mssv } }) ?? 0);
        return cnt > 0;
    }

    public bool Insert(SinhVienDTO sv)
    {
        const string sql = @"
            INSERT INTO dbo.SINHVIEN (MSSV, HoTen, NgaySinh, GioiTinh, DiaChi, MaHuyen, MaDoiTuong, MaNganh)
            VALUES (@MSSV, @HoTen, @NgaySinh, @GioiTinh, @DiaChi, @MaHuyen, @MaDoiTuong, @MaNganh)";

        var rows = _db.ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = sv.MSSV },
            new SqlParameter("@HoTen", SqlDbType.NVarChar, 100) { Value = sv.HoTen },
            new SqlParameter("@NgaySinh", SqlDbType.Date) { Value = sv.NgaySinh.Date },
            new SqlParameter("@GioiTinh", SqlDbType.NVarChar, 5) { Value = sv.GioiTinh },
            new SqlParameter("@DiaChi", SqlDbType.NVarChar, 200) { Value = (object?)sv.DiaChi ?? DBNull.Value },
            new SqlParameter("@MaHuyen", SqlDbType.VarChar, 10) { Value = sv.MaHuyen },
            new SqlParameter("@MaDoiTuong", SqlDbType.VarChar, 10) { Value = sv.MaDoiTuong },
            new SqlParameter("@MaNganh", SqlDbType.VarChar, 10) { Value = sv.MaNganh }
        });
        return rows > 0;
    }

    public bool Update(SinhVienDTO sv)
    {
        const string sql = @"
            UPDATE dbo.SINHVIEN
            SET HoTen = @HoTen,
                NgaySinh = @NgaySinh,
                GioiTinh = @GioiTinh,
                DiaChi = @DiaChi,
                MaHuyen = @MaHuyen,
                MaDoiTuong = @MaDoiTuong,
                MaNganh = @MaNganh
            WHERE MSSV = @MSSV";

        var rows = _db.ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = sv.MSSV },
            new SqlParameter("@HoTen", SqlDbType.NVarChar, 100) { Value = sv.HoTen },
            new SqlParameter("@NgaySinh", SqlDbType.Date) { Value = sv.NgaySinh.Date },
            new SqlParameter("@GioiTinh", SqlDbType.NVarChar, 5) { Value = sv.GioiTinh },
            new SqlParameter("@DiaChi", SqlDbType.NVarChar, 200) { Value = (object?)sv.DiaChi ?? DBNull.Value },
            new SqlParameter("@MaHuyen", SqlDbType.VarChar, 10) { Value = sv.MaHuyen },
            new SqlParameter("@MaDoiTuong", SqlDbType.VarChar, 10) { Value = sv.MaDoiTuong },
            new SqlParameter("@MaNganh", SqlDbType.VarChar, 10) { Value = sv.MaNganh }
        });
        return rows > 0;
    }

    public bool Delete(string mssv)
    {
        var rows = _db.ExecuteNonQuery(
            "DELETE FROM dbo.SINHVIEN WHERE MSSV = @MSSV",
            new[] { new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = mssv } });
        return rows > 0;
    }

    public List<TinhDTO> GetAllTinh()
    {
        var dt = _db.ExecuteQuery("SELECT MaTinh, TenTinh FROM dbo.TINH ORDER BY TenTinh");
        var list = new List<TinhDTO>(dt.Rows.Count);
        foreach (DataRow r in dt.Rows) list.Add(new TinhDTO(r));
        return list;
    }

    public List<HuyenDTO> GetAllHuyen()
    {
        var dt = _db.ExecuteQuery("SELECT MaHuyen, TenHuyen, MaTinh, VungSauVungXa FROM dbo.HUYEN ORDER BY TenHuyen");
        var list = new List<HuyenDTO>(dt.Rows.Count);
        foreach (DataRow r in dt.Rows) list.Add(new HuyenDTO(r));
        return list;
    }

    public HuyenDTO? GetHuyenById(string maHuyen)
    {
        var dt = _db.ExecuteQuery(
            "SELECT MaHuyen, TenHuyen, MaTinh, VungSauVungXa FROM dbo.HUYEN WHERE MaHuyen = @MaHuyen",
            new[] { new SqlParameter("@MaHuyen", SqlDbType.VarChar, 10) { Value = maHuyen } });
        return dt.Rows.Count > 0 ? new HuyenDTO(dt.Rows[0]) : null;
    }

    public List<KhoaDTO> GetAllKhoa()
    {
        var dt = _db.ExecuteQuery("SELECT MaKhoa, TenKhoa FROM dbo.KHOA ORDER BY TenKhoa");
        var list = new List<KhoaDTO>(dt.Rows.Count);
        foreach (DataRow r in dt.Rows) list.Add(new KhoaDTO(r));
        return list;
    }

    public List<NganhDTO> GetAllNganh()
    {
        var dt = _db.ExecuteQuery("SELECT MaNganh, TenNganh, MaKhoa FROM dbo.NGANH ORDER BY TenNganh");
        var list = new List<NganhDTO>(dt.Rows.Count);
        foreach (DataRow r in dt.Rows) list.Add(new NganhDTO(r));
        return list;
    }

    public List<DoiTuongDTO> GetAllDoiTuong()
    {
        var dt = _db.ExecuteQuery("SELECT MaDoiTuong, TenDoiTuong, TiLeGiamHocPhi FROM dbo.DOITUONG ORDER BY TiLeGiamHocPhi DESC");
        var list = new List<DoiTuongDTO>(dt.Rows.Count);
        foreach (DataRow r in dt.Rows) list.Add(new DoiTuongDTO(r));
        return list;
    }

    public DoiTuongDTO? GetDoiTuongById(string maDoiTuong)
    {
        var dt = _db.ExecuteQuery(
            "SELECT MaDoiTuong, TenDoiTuong, TiLeGiamHocPhi FROM dbo.DOITUONG WHERE MaDoiTuong = @MaDoiTuong",
            new[] { new SqlParameter("@MaDoiTuong", SqlDbType.VarChar, 10) { Value = maDoiTuong } });
        return dt.Rows.Count > 0 ? new DoiTuongDTO(dt.Rows[0]) : null;
    }
}
