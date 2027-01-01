using System.Data;
using Microsoft.Data.SqlClient;
using QLDKMH.DTO;

namespace QLDKMH.DAL;

public class SinhVienDAL
{
    private readonly DataProvider _db = DataProvider.Instance;

    // page = 0 returns every match; total counts all matches of the filter.
    public List<SinhVienDTO> GetList(string? keyword = null, string? maNganh = null, string? maDoiTuong = null)
        => GetPage(keyword, maNganh, maDoiTuong, null, 0, 0, out _);

    public List<SinhVienDTO> GetPage(string? keyword, string? maNganh, string? maDoiTuong, string? maKhoa, int page, int pageSize, out int total)
    {
        const string sql = @"
            SELECT sv.MSSV, sv.HoTen, sv.NgaySinh, sv.GioiTinh, sv.DiaChi,
                   sv.MaHuyen, sv.MaDoiTuong, sv.MaNganh,
                   h.TenHuyen, h.MaTinh, h.VungSauVungXa, t.TenTinh,
                   dt.TenDoiTuong, dt.TiLeGiamHocPhi,
                   n.TenNganh, n.MaKhoa, k.TenKhoa,
                   (SELECT STRING_AGG(sd.MaDoiTuong, ',') FROM dbo.SINHVIEN_DOITUONG sd WHERE sd.MSSV = sv.MSSV) AS DsDoiTuong,
                   (SELECT STRING_AGG(sd.MaDoiTuong, ',') FROM dbo.SINHVIEN_DOITUONG sd WHERE sd.MSSV = sv.MSSV AND sd.TuDong = 0) AS DsKhaiBao,
                   COUNT(*) OVER() AS Tong
            FROM dbo.SINHVIEN sv
            INNER JOIN dbo.HUYEN h     ON sv.MaHuyen = h.MaHuyen
            INNER JOIN dbo.TINH t      ON h.MaTinh = t.MaTinh
            INNER JOIN dbo.DOITUONG dt ON sv.MaDoiTuong = dt.MaDoiTuong
            INNER JOIN dbo.NGANH n     ON sv.MaNganh = n.MaNganh
            INNER JOIN dbo.KHOA k      ON n.MaKhoa = k.MaKhoa
            WHERE (@Keyword = N'' OR sv.MSSV LIKE N'%' + @Keyword + N'%' OR sv.HoTen LIKE N'%' + @Keyword + N'%')
              AND (@MaNganh = '' OR sv.MaNganh = @MaNganh)
              AND (@MaKhoa = '' OR n.MaKhoa = @MaKhoa)
              AND (@MaDoiTuong = '' OR EXISTS (SELECT 1 FROM dbo.SINHVIEN_DOITUONG f WHERE f.MSSV = sv.MSSV AND f.MaDoiTuong = @MaDoiTuong))
            ORDER BY sv.MSSV
            OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY";

        var dt = _db.ExecuteQuery(sql, new[]
        {
            new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (keyword ?? string.Empty).Trim() },
            new SqlParameter("@MaNganh", SqlDbType.VarChar, 10) { Value = (maNganh ?? string.Empty).Trim() },
            new SqlParameter("@MaDoiTuong", SqlDbType.VarChar, 10) { Value = (maDoiTuong ?? string.Empty).Trim() },
            new SqlParameter("@MaKhoa", SqlDbType.VarChar, 10) { Value = (maKhoa ?? string.Empty).Trim() },
            new SqlParameter("@Skip", SqlDbType.Int) { Value = page > 0 ? (page - 1) * pageSize : 0 },
            new SqlParameter("@Take", SqlDbType.Int) { Value = page > 0 ? pageSize : int.MaxValue }
        });

        total = dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["Tong"]) : 0;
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
                   n.TenNganh, n.MaKhoa, k.TenKhoa,
                   (SELECT STRING_AGG(sd.MaDoiTuong, ',') FROM dbo.SINHVIEN_DOITUONG sd WHERE sd.MSSV = sv.MSSV) AS DsDoiTuong,
                   (SELECT STRING_AGG(sd.MaDoiTuong, ',') FROM dbo.SINHVIEN_DOITUONG sd WHERE sd.MSSV = sv.MSSV AND sd.TuDong = 0) AS DsKhaiBao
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

    // QD1: keeps the object list in step with the district flag and applies the highest priority one.
    // @MSSV = '' recomputes every student (after a district or priority object changes).
    private const string SqlApDungDoiTuong = @"
        -- TuDong = 1 rows are derived (district, or the no-discount default) and rebuilt here;
        -- rows declared by a user (TuDong = 0) are never removed.
        DELETE FROM dbo.SINHVIEN_DOITUONG WHERE TuDong = 1 AND (@MSSV = '' OR MSSV = @MSSV);

        INSERT INTO dbo.SINHVIEN_DOITUONG (MSSV, MaDoiTuong, TuDong)
        SELECT sv.MSSV, d.MaDoiTuong, 1 FROM dbo.SINHVIEN sv
        INNER JOIN dbo.HUYEN h ON h.MaHuyen = sv.MaHuyen AND h.VungSauVungXa = 1
        CROSS JOIN dbo.DOITUONG d
        WHERE d.TheoHuyenVungSau = 1 AND (@MSSV = '' OR sv.MSSV = @MSSV)
          AND NOT EXISTS (SELECT 1 FROM dbo.SINHVIEN_DOITUONG x WHERE x.MSSV = sv.MSSV AND x.MaDoiTuong = d.MaDoiTuong);

        INSERT INTO dbo.SINHVIEN_DOITUONG (MSSV, MaDoiTuong, TuDong)
        SELECT sv.MSSV, m.MaDoiTuong, 1 FROM dbo.SINHVIEN sv
        CROSS JOIN (SELECT TOP 1 MaDoiTuong FROM dbo.DOITUONG WHERE TheoHuyenVungSau = 0 ORDER BY TiLeGiamHocPhi, DoUuTien DESC) m
        WHERE (@MSSV = '' OR sv.MSSV = @MSSV)
          AND NOT EXISTS (SELECT 1 FROM dbo.SINHVIEN_DOITUONG x WHERE x.MSSV = sv.MSSV);

        UPDATE sv SET MaDoiTuong = a.MaDoiTuong FROM dbo.SINHVIEN sv
        CROSS APPLY (SELECT TOP 1 d.MaDoiTuong FROM dbo.SINHVIEN_DOITUONG sd
                     INNER JOIN dbo.DOITUONG d ON d.MaDoiTuong = sd.MaDoiTuong
                     WHERE sd.MSSV = sv.MSSV ORDER BY d.DoUuTien, d.TiLeGiamHocPhi DESC, d.MaDoiTuong) a
        WHERE @MSSV = '' OR sv.MSSV = @MSSV;";

    public void ApDungDoiTuong(string mssv = "")
        => _db.ExecuteTransaction((conn, trans) =>
        {
            ApDungDoiTuong(conn, trans, mssv);
            return true;
        });

    private static void ApDungDoiTuong(SqlConnection conn, SqlTransaction trans, string mssv)
    {
        using var cmd = new SqlCommand(SqlApDungDoiTuong, conn, trans);
        cmd.Parameters.Add(new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = mssv });
        cmd.ExecuteNonQuery();
    }

    public bool Insert(SinhVienDTO sv) => Save(sv, @"
            INSERT INTO dbo.SINHVIEN (MSSV, HoTen, NgaySinh, GioiTinh, DiaChi, MaHuyen, MaDoiTuong, MaNganh)
            VALUES (@MSSV, @HoTen, @NgaySinh, @GioiTinh, @DiaChi, @MaHuyen, @MaDoiTuong, @MaNganh)");

    public bool Update(SinhVienDTO sv) => Save(sv, @"
            UPDATE dbo.SINHVIEN
            SET HoTen = @HoTen,
                NgaySinh = @NgaySinh,
                GioiTinh = @GioiTinh,
                DiaChi = @DiaChi,
                MaHuyen = @MaHuyen,
                MaDoiTuong = @MaDoiTuong,
                MaNganh = @MaNganh
            WHERE MSSV = @MSSV;
            -- The linked account keeps a copy of the name.
            UPDATE dbo.TAIKHOAN SET HoTen = @HoTen WHERE MSSV = @MSSV;");

    private bool Save(SinhVienDTO sv, string sql)
        => _db.ExecuteTransaction((conn, trans) =>
        {
            using (var cmd = new SqlCommand(sql, conn, trans))
            {
                cmd.Parameters.AddRange(new[]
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
                if (cmd.ExecuteNonQuery() == 0)
                    return false;
            }

            using (var del = new SqlCommand("DELETE FROM dbo.SINHVIEN_DOITUONG WHERE MSSV = @MSSV", conn, trans))
            {
                del.Parameters.Add(new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = sv.MSSV });
                del.ExecuteNonQuery();
            }
            foreach (var maDt in sv.DsDoiTuong)
            {
                using var ins = new SqlCommand(@"
                    INSERT INTO dbo.SINHVIEN_DOITUONG (MSSV, MaDoiTuong, TuDong)
                    SELECT @MSSV, MaDoiTuong, CASE WHEN TiLeGiamHocPhi = 0 THEN 1 ELSE 0 END
                    FROM dbo.DOITUONG d WHERE MaDoiTuong = @MaDoiTuong
                      AND NOT EXISTS (SELECT 1 FROM dbo.SINHVIEN_DOITUONG x WHERE x.MSSV = @MSSV AND x.MaDoiTuong = d.MaDoiTuong)", conn, trans);
                ins.Parameters.Add(new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = sv.MSSV });
                ins.Parameters.Add(new SqlParameter("@MaDoiTuong", SqlDbType.VarChar, 10) { Value = maDt });
                ins.ExecuteNonQuery();
            }

            ApDungDoiTuong(conn, trans, sv.MSSV);
            return true;
        });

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

    public bool CoKhaiBao(string maDoiTuong)
        => Convert.ToInt32(_db.ExecuteScalar(
            "SELECT COUNT(*) FROM dbo.SINHVIEN_DOITUONG WHERE MaDoiTuong = @Ma AND TuDong = 0",
            new[] { new SqlParameter("@Ma", SqlDbType.VarChar, 10) { Value = maDoiTuong } })) > 0;

    public List<DoiTuongDTO> GetAllDoiTuong()
    {
        var dt = _db.ExecuteQuery("SELECT MaDoiTuong, TenDoiTuong, TiLeGiamHocPhi, DoUuTien, TheoHuyenVungSau FROM dbo.DOITUONG ORDER BY DoUuTien");
        var list = new List<DoiTuongDTO>(dt.Rows.Count);
        foreach (DataRow r in dt.Rows) list.Add(new DoiTuongDTO(r));
        return list;
    }


}
