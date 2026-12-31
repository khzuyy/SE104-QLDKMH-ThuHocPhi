using System.Data;
using Microsoft.Data.SqlClient;
using QLDKMH.DTO;

namespace QLDKMH.DAL;

public class MonHocDAL
{
    private readonly DataProvider _db = DataProvider.Instance;

    public List<MonHocDTO> GetList(string? keyword = null, string? maLoaiMon = null)
    {
        const string sql = @"
            SELECT mh.MaMonHoc, mh.TenMonHoc, mh.MaLoaiMon, mh.SoTiet, mh.SoTinChi, mh.MaMonTienQuyet,
                   lm.TenLoaiMon, lm.SoTietTrenMotTC,
                   tq.TenMonHoc AS TenMonTienQuyet
            FROM dbo.MONHOC mh
            INNER JOIN dbo.LOAIMON lm ON mh.MaLoaiMon = lm.MaLoaiMon
            LEFT JOIN dbo.MONHOC tq   ON mh.MaMonTienQuyet = tq.MaMonHoc
            WHERE (@Keyword = N'' OR mh.MaMonHoc LIKE N'%' + @Keyword + N'%' OR mh.TenMonHoc LIKE N'%' + @Keyword + N'%')
              AND (@MaLoaiMon = '' OR mh.MaLoaiMon = @MaLoaiMon)
            ORDER BY mh.MaMonHoc";

        var dt = _db.ExecuteQuery(sql, new[]
        {
            new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (keyword ?? string.Empty).Trim() },
            new SqlParameter("@MaLoaiMon", SqlDbType.VarChar, 10) { Value = (maLoaiMon ?? string.Empty).Trim() }
        });

        var list = new List<MonHocDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new MonHocDTO(row));
        return list;
    }

    public MonHocDTO? GetById(string maMonHoc)
    {
        const string sql = @"
            SELECT mh.MaMonHoc, mh.TenMonHoc, mh.MaLoaiMon, mh.SoTiet, mh.SoTinChi, mh.MaMonTienQuyet,
                   lm.TenLoaiMon, lm.SoTietTrenMotTC,
                   tq.TenMonHoc AS TenMonTienQuyet
            FROM dbo.MONHOC mh
            INNER JOIN dbo.LOAIMON lm ON mh.MaLoaiMon = lm.MaLoaiMon
            LEFT JOIN dbo.MONHOC tq   ON mh.MaMonTienQuyet = tq.MaMonHoc
            WHERE mh.MaMonHoc = @MaMonHoc";

        var dt = _db.ExecuteQuery(sql, new[] { new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = maMonHoc } });
        return dt.Rows.Count > 0 ? new MonHocDTO(dt.Rows[0]) : null;
    }

    public List<LoaiMonDTO> GetAllLoaiMon()
    {
        var dt = _db.ExecuteQuery("SELECT MaLoaiMon, TenLoaiMon, SoTietTrenMotTC, DonGiaTinChi FROM dbo.LOAIMON ORDER BY MaLoaiMon");
        var list = new List<LoaiMonDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new LoaiMonDTO(row));
        return list;
    }

    public LoaiMonDTO? GetLoaiMonById(string maLoaiMon)
    {
        var dt = _db.ExecuteQuery(
            "SELECT MaLoaiMon, TenLoaiMon, SoTietTrenMotTC, DonGiaTinChi FROM dbo.LOAIMON WHERE MaLoaiMon = @MaLoaiMon",
            new[] { new SqlParameter("@MaLoaiMon", SqlDbType.VarChar, 10) { Value = maLoaiMon } });
        return dt.Rows.Count > 0 ? new LoaiMonDTO(dt.Rows[0]) : null;
    }

    // Courses whose periods do not divide are skipped: the BUS refuses such a norm beforehand.
    public void TinhLaiSoTinChi()
        => _db.ExecuteNonQuery(@"
            UPDATE mh SET SoTinChi = mh.SoTiet / lm.SoTietTrenMotTC
            FROM dbo.MONHOC mh
            INNER JOIN dbo.LOAIMON lm ON lm.MaLoaiMon = mh.MaLoaiMon
            WHERE mh.SoTiet % lm.SoTietTrenMotTC = 0");

    public bool Exists(string maMonHoc)
    {
        var cnt = Convert.ToInt32(_db.ExecuteScalar(
            "SELECT COUNT(*) FROM dbo.MONHOC WHERE MaMonHoc = @MaMonHoc",
            new[] { new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = maMonHoc } }) ?? 0);
        return cnt > 0;
    }

    public bool HasRelatedRecords(string maMonHoc)
    {
        const string sql = @"
            SELECT
                (SELECT COUNT(*) FROM dbo.CHUONGTRINHHOC WHERE MaMonHoc = @MaMonHoc) +
                (SELECT COUNT(*) FROM dbo.DSMONHOCMO WHERE MaMonHoc = @MaMonHoc) +
                (SELECT COUNT(*) FROM dbo.MONHOC WHERE MaMonTienQuyet = @MaMonHoc)";
        var cnt = Convert.ToInt32(_db.ExecuteScalar(sql, new[] { new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = maMonHoc } }) ?? 0);
        return cnt > 0;
    }

    public bool Insert(MonHocDTO mh)
    {
        const string sql = @"
            INSERT INTO dbo.MONHOC (MaMonHoc, TenMonHoc, MaLoaiMon, SoTiet, SoTinChi, MaMonTienQuyet)
            VALUES (@MaMonHoc, @TenMonHoc, @MaLoaiMon, @SoTiet, @SoTinChi, @MaMonTienQuyet)";

        var rows = _db.ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = mh.MaMonHoc },
            new SqlParameter("@TenMonHoc", SqlDbType.NVarChar, 100) { Value = mh.TenMonHoc },
            new SqlParameter("@MaLoaiMon", SqlDbType.VarChar, 10) { Value = mh.MaLoaiMon },
            new SqlParameter("@SoTiet", SqlDbType.Int) { Value = mh.SoTiet },
            new SqlParameter("@SoTinChi", SqlDbType.Int) { Value = mh.SoTinChi },
            new SqlParameter("@MaMonTienQuyet", SqlDbType.VarChar, 10) { Value = (object?)mh.MaMonTienQuyet ?? DBNull.Value }
        });
        return rows > 0;
    }

    public bool Update(MonHocDTO mh)
    {
        const string sql = @"
            UPDATE dbo.MONHOC
            SET TenMonHoc = @TenMonHoc,
                MaLoaiMon = @MaLoaiMon,
                SoTiet = @SoTiet,
                SoTinChi = @SoTinChi,
                MaMonTienQuyet = @MaMonTienQuyet
            WHERE MaMonHoc = @MaMonHoc";

        var rows = _db.ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = mh.MaMonHoc },
            new SqlParameter("@TenMonHoc", SqlDbType.NVarChar, 100) { Value = mh.TenMonHoc },
            new SqlParameter("@MaLoaiMon", SqlDbType.VarChar, 10) { Value = mh.MaLoaiMon },
            new SqlParameter("@SoTiet", SqlDbType.Int) { Value = mh.SoTiet },
            new SqlParameter("@SoTinChi", SqlDbType.Int) { Value = mh.SoTinChi },
            new SqlParameter("@MaMonTienQuyet", SqlDbType.VarChar, 10) { Value = (object?)mh.MaMonTienQuyet ?? DBNull.Value }
        });
        return rows > 0;
    }

    public bool Delete(string maMonHoc)
    {
        var rows = _db.ExecuteNonQuery(
            "DELETE FROM dbo.MONHOC WHERE MaMonHoc = @MaMonHoc",
            new[] { new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = maMonHoc } });
        return rows > 0;
    }
}
