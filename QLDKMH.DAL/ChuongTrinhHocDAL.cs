using System.Data;
using Microsoft.Data.SqlClient;
using QLDKMH.DTO;

namespace QLDKMH.DAL;

public class ChuongTrinhHocDAL
{
    private readonly DataProvider _db = DataProvider.Instance;

    public List<ChuongTrinhHocDTO> GetList(string? maKhoa = null, string? maNganh = null, byte? hocKyCT = null, string? keyword = null)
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
            WHERE (@MaKhoa = '' OR n.MaKhoa = @MaKhoa)
              AND (@MaNganh = '' OR cth.MaNganh = @MaNganh)
              AND (@HocKyCT = 0 OR cth.HocKyCT = @HocKyCT)
              AND (@Keyword = N'' OR cth.MaMonHoc LIKE N'%' + @Keyword + N'%' OR mh.TenMonHoc LIKE N'%' + @Keyword + N'%')
            ORDER BY cth.MaNganh, cth.HocKyCT, cth.MaMonHoc";

        var dt = _db.ExecuteQuery(sql, new[]
        {
            new SqlParameter("@MaKhoa", SqlDbType.VarChar, 10) { Value = (maKhoa ?? string.Empty).Trim() },
            new SqlParameter("@MaNganh", SqlDbType.VarChar, 10) { Value = (maNganh ?? string.Empty).Trim() },
            new SqlParameter("@HocKyCT", SqlDbType.TinyInt) { Value = hocKyCT ?? 0 },
            new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (keyword ?? string.Empty).Trim() }
        });

        var list = new List<ChuongTrinhHocDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new ChuongTrinhHocDTO(row));
        return list;
    }

    public ChuongTrinhHocDTO? GetById(int maCTHoc)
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
            WHERE cth.MaCTHoc = @MaCTHoc";

        var dt = _db.ExecuteQuery(sql, new[] { new SqlParameter("@MaCTHoc", SqlDbType.Int) { Value = maCTHoc } });
        return dt.Rows.Count > 0 ? new ChuongTrinhHocDTO(dt.Rows[0]) : null;
    }

    public bool Exists(string maNganh, string maMonHoc, int? excludeId = null)
    {
        const string sql = @"
            SELECT COUNT(*) FROM dbo.CHUONGTRINHHOC
            WHERE MaNganh = @MaNganh AND MaMonHoc = @MaMonHoc
              AND (@ExcludeId IS NULL OR MaCTHoc <> @ExcludeId)";
        var cnt = Convert.ToInt32(_db.ExecuteScalar(sql, new[]
        {
            new SqlParameter("@MaNganh", SqlDbType.VarChar, 10) { Value = maNganh },
            new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = maMonHoc },
            new SqlParameter("@ExcludeId", SqlDbType.Int) { Value = (object?)excludeId ?? DBNull.Value }
        }) ?? 0);
        return cnt > 0;
    }

    public HashSet<string> GetMonHocIdsByNganh(string maNganh)
    {
        var dt = _db.ExecuteQuery(
            "SELECT MaMonHoc FROM dbo.CHUONGTRINHHOC WHERE MaNganh = @MaNganh",
            new[] { new SqlParameter("@MaNganh", SqlDbType.VarChar, 10) { Value = maNganh } });

        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (DataRow row in dt.Rows)
        {
            var id = Convert.ToString(row["MaMonHoc"]);
            if (!string.IsNullOrWhiteSpace(id)) set.Add(id);
        }
        return set;
    }

    public bool Insert(ChuongTrinhHocDTO cth)
    {
        const string sql = @"
            INSERT INTO dbo.CHUONGTRINHHOC (MaNganh, MaMonHoc, HocKyCT, GhiChu)
            VALUES (@MaNganh, @MaMonHoc, @HocKyCT, @GhiChu)";

        var rows = _db.ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@MaNganh", SqlDbType.VarChar, 10) { Value = cth.MaNganh },
            new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = cth.MaMonHoc },
            new SqlParameter("@HocKyCT", SqlDbType.TinyInt) { Value = cth.HocKyCT },
            new SqlParameter("@GhiChu", SqlDbType.NVarChar, 200) { Value = (object?)cth.GhiChu ?? DBNull.Value }
        });
        return rows > 0;
    }

    public bool Update(int maCTHoc, byte hocKyCT, string? ghiChu)
    {
        const string sql = @"
            UPDATE dbo.CHUONGTRINHHOC
            SET HocKyCT = @HocKyCT, GhiChu = @GhiChu
            WHERE MaCTHoc = @MaCTHoc";

        var rows = _db.ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@MaCTHoc", SqlDbType.Int) { Value = maCTHoc },
            new SqlParameter("@HocKyCT", SqlDbType.TinyInt) { Value = hocKyCT },
            new SqlParameter("@GhiChu", SqlDbType.NVarChar, 200) { Value = (object?)ghiChu ?? DBNull.Value }
        });
        return rows > 0;
    }

    /// <summary>
    /// Môn có lớp mở trong học kỳ chưa kết thúc.
    /// </summary>
    public bool HasOpenClass(string maMonHoc, DateTime today)
    {
        const string sql = @"
            SELECT COUNT(*) FROM dbo.DSMONHOCMO mm
            INNER JOIN dbo.HOCKY hk ON mm.MaHocKy = hk.MaHocKy
            WHERE mm.MaMonHoc = @MaMonHoc AND hk.NgayKetThuc >= @Today";
        var cnt = Convert.ToInt32(_db.ExecuteScalar(sql, new[]
        {
            new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = maMonHoc },
            new SqlParameter("@Today", SqlDbType.Date) { Value = today.Date }
        }) ?? 0);
        return cnt > 0;
    }

    public bool Delete(int maCTHoc)
    {
        var rows = _db.ExecuteNonQuery(
            "DELETE FROM dbo.CHUONGTRINHHOC WHERE MaCTHoc = @MaCTHoc",
            new[] { new SqlParameter("@MaCTHoc", SqlDbType.Int) { Value = maCTHoc } });
        return rows > 0;
    }
}
