using System.Data;
using Microsoft.Data.SqlClient;
using QLDKMH.DTO;

namespace QLDKMH.DAL;

public class MonHocMoDAL
{
    private readonly DataProvider _db = DataProvider.Instance;

    public List<HocKyDTO> GetAllHocKy()
    {
        const string sql = @"
            SELECT MaHocKy, TenHocKy, NamHoc, NgayBatDau, NgayKetThuc, HanDongHocPhi, LaHocKyChinh, NgayMoDangKy, NgayDongDangKy
            FROM dbo.HOCKY
            ORDER BY NgayBatDau DESC";
        var dt = _db.ExecuteQuery(sql);
        var list = new List<HocKyDTO>(dt.Rows.Count);
        foreach (DataRow r in dt.Rows) list.Add(new HocKyDTO(r));
        return list;
    }

    public HocKyDTO? GetHocKyById(string maHocKy)
    {
        const string sql = @"
            SELECT MaHocKy, TenHocKy, NamHoc, NgayBatDau, NgayKetThuc, HanDongHocPhi, LaHocKyChinh, NgayMoDangKy, NgayDongDangKy
            FROM dbo.HOCKY
            WHERE MaHocKy = @MaHocKy";
        var dt = _db.ExecuteQuery(sql, new[] { new SqlParameter("@MaHocKy", SqlDbType.VarChar, 10) { Value = maHocKy } });
        return dt.Rows.Count > 0 ? new HocKyDTO(dt.Rows[0]) : null;
    }

    public int CountHocKyInNamHoc(string namHoc)
    {
        return Convert.ToInt32(_db.ExecuteScalar(
            "SELECT COUNT(*) FROM dbo.HOCKY WHERE NamHoc = @NamHoc",
            new[] { new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = namHoc } }) ?? 0);
    }

    public bool InsertHocKy(HocKyDTO hk)
    {
        const string sql = @"
            INSERT INTO dbo.HOCKY (MaHocKy, TenHocKy, NamHoc, NgayBatDau, NgayKetThuc, HanDongHocPhi, LaHocKyChinh, NgayMoDangKy, NgayDongDangKy)
            VALUES (@MaHocKy, @TenHocKy, @NamHoc, @NgayBatDau, @NgayKetThuc, @HanDongHocPhi, @LaHocKyChinh, @NgayMoDangKy, @NgayDongDangKy)";
        var rows = _db.ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@MaHocKy", SqlDbType.VarChar, 10) { Value = hk.MaHocKy },
            new SqlParameter("@TenHocKy", SqlDbType.NVarChar, 50) { Value = hk.TenHocKy },
            new SqlParameter("@NamHoc", SqlDbType.VarChar, 20) { Value = hk.NamHoc },
            new SqlParameter("@NgayBatDau", SqlDbType.Date) { Value = hk.NgayBatDau.Date },
            new SqlParameter("@NgayKetThuc", SqlDbType.Date) { Value = hk.NgayKetThuc.Date },
            new SqlParameter("@HanDongHocPhi", SqlDbType.Date) { Value = hk.HanDongHocPhi.Date },
            new SqlParameter("@LaHocKyChinh", SqlDbType.Bit) { Value = hk.LaHocKyChinh },
            new SqlParameter("@NgayMoDangKy", SqlDbType.Date) { Value = hk.NgayMoDangKy.Date },
            new SqlParameter("@NgayDongDangKy", SqlDbType.Date) { Value = hk.NgayDongDangKy.Date }
        });
        return rows > 0;
    }

    public List<DSMonHocMoDTO> GetList(string? maHocKy = null, string? keyword = null, bool? onlyOpen = null, string? maNganhForCth = null)
    {
        const string sql = @"
            SELECT mm.MaMonMo, mm.MaHocKy, mm.MaMonHoc, mm.SoLuongToiDa, mm.SoLuongDaDangKy, mm.TrangThaiMo,
                   hk.TenHocKy, hk.NamHoc,
                   mh.TenMonHoc, mh.MaLoaiMon, lm.TenLoaiMon, lm.DonGiaTinChi, mh.SoTiet, mh.SoTinChi, mh.MaMonTienQuyet,
                   CAST(CASE WHEN @MaNganh = '' OR EXISTS (
                       SELECT 1 FROM dbo.CHUONGTRINHHOC cth WHERE cth.MaNganh = @MaNganh AND cth.MaMonHoc = mm.MaMonHoc
                   ) THEN 1 ELSE 0 END AS BIT) AS ThuocChuongTrinhHoc
            FROM dbo.DSMONHOCMO mm
            INNER JOIN dbo.HOCKY hk    ON mm.MaHocKy = hk.MaHocKy
            INNER JOIN dbo.MONHOC mh   ON mm.MaMonHoc = mh.MaMonHoc
            INNER JOIN dbo.LOAIMON lm  ON mh.MaLoaiMon = lm.MaLoaiMon
            WHERE (@MaHocKy = '' OR mm.MaHocKy = @MaHocKy)
              AND (@Keyword = N'' OR mm.MaMonMo LIKE N'%' + @Keyword + N'%' OR mm.MaMonHoc LIKE N'%' + @Keyword + N'%' OR mh.TenMonHoc LIKE N'%' + @Keyword + N'%')
              AND (@OnlyOpen IS NULL OR mm.TrangThaiMo = @OnlyOpen)
            ORDER BY hk.NgayBatDau DESC, mm.MaMonHoc";

        var dt = _db.ExecuteQuery(sql, new[]
        {
            new SqlParameter("@MaHocKy", SqlDbType.VarChar, 10) { Value = (maHocKy ?? string.Empty).Trim() },
            new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (keyword ?? string.Empty).Trim() },
            new SqlParameter("@OnlyOpen", SqlDbType.Bit) { Value = onlyOpen.HasValue ? onlyOpen.Value : DBNull.Value },
            new SqlParameter("@MaNganh", SqlDbType.VarChar, 10) { Value = (maNganhForCth ?? string.Empty).Trim() }
        });

        var list = new List<DSMonHocMoDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new DSMonHocMoDTO(row));
        return list;
    }

    public DSMonHocMoDTO? GetById(string maMonMo)
    {
        const string sql = @"
            SELECT mm.MaMonMo, mm.MaHocKy, mm.MaMonHoc, mm.SoLuongToiDa, mm.SoLuongDaDangKy, mm.TrangThaiMo,
                   hk.TenHocKy, hk.NamHoc,
                   mh.TenMonHoc, mh.MaLoaiMon, lm.TenLoaiMon, lm.DonGiaTinChi, mh.SoTiet, mh.SoTinChi, mh.MaMonTienQuyet,
                   CAST(1 AS BIT) AS ThuocChuongTrinhHoc
            FROM dbo.DSMONHOCMO mm
            INNER JOIN dbo.HOCKY hk    ON mm.MaHocKy = hk.MaHocKy
            INNER JOIN dbo.MONHOC mh   ON mm.MaMonHoc = mh.MaMonHoc
            INNER JOIN dbo.LOAIMON lm  ON mh.MaLoaiMon = lm.MaLoaiMon
            WHERE mm.MaMonMo = @MaMonMo";

        var dt = _db.ExecuteQuery(sql, new[] { new SqlParameter("@MaMonMo", SqlDbType.VarChar, 15) { Value = maMonMo } });
        return dt.Rows.Count > 0 ? new DSMonHocMoDTO(dt.Rows[0]) : null;
    }

    public bool Exists(string maHocKy, string maMonHoc)
    {
        var cnt = Convert.ToInt32(_db.ExecuteScalar(
            "SELECT COUNT(*) FROM dbo.DSMONHOCMO WHERE MaHocKy = @MaHK AND MaMonHoc = @MaMH",
            new[]
            {
                new SqlParameter("@MaHK", SqlDbType.VarChar, 10) { Value = maHocKy },
                new SqlParameter("@MaMH", SqlDbType.VarChar, 10) { Value = maMonHoc }
            }) ?? 0);
        return cnt > 0;
    }

    public bool HasRegistrations(string maMonMo)
    {
        var cnt = Convert.ToInt32(_db.ExecuteScalar(
            "SELECT COUNT(*) FROM dbo.CTPHIEUDKMH WHERE MaMonMo = @MaMonMo",
            new[] { new SqlParameter("@MaMonMo", SqlDbType.VarChar, 15) { Value = maMonMo } }) ?? 0);
        return cnt > 0;
    }

    public bool Insert(DSMonHocMoDTO mm)
    {
        const string sql = @"
            INSERT INTO dbo.DSMONHOCMO (MaMonMo, MaHocKy, MaMonHoc, SoLuongToiDa, SoLuongDaDangKy, TrangThaiMo)
            VALUES (@MaMonMo, @MaHocKy, @MaMonHoc, @SoLuongToiDa, 0, @TrangThaiMo)";
        var rows = _db.ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@MaMonMo", SqlDbType.VarChar, 15) { Value = mm.MaMonMo },
            new SqlParameter("@MaHocKy", SqlDbType.VarChar, 10) { Value = mm.MaHocKy },
            new SqlParameter("@MaMonHoc", SqlDbType.VarChar, 10) { Value = mm.MaMonHoc },
            new SqlParameter("@SoLuongToiDa", SqlDbType.Int) { Value = mm.SoLuongToiDa },
            new SqlParameter("@TrangThaiMo", SqlDbType.Bit) { Value = mm.TrangThaiMo }
        });
        return rows > 0;
    }

    public bool Update(string maMonMo, int soLuongToiDa, bool trangThaiMo)
    {
        const string sql = @"
            UPDATE dbo.DSMONHOCMO
            SET SoLuongToiDa = @SoLuongToiDa, TrangThaiMo = @TrangThaiMo
            WHERE MaMonMo = @MaMonMo AND SoLuongDaDangKy <= @SoLuongToiDa";
        var rows = _db.ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@MaMonMo", SqlDbType.VarChar, 15) { Value = maMonMo },
            new SqlParameter("@SoLuongToiDa", SqlDbType.Int) { Value = soLuongToiDa },
            new SqlParameter("@TrangThaiMo", SqlDbType.Bit) { Value = trangThaiMo }
        });
        return rows > 0;
    }

    public bool Delete(string maMonMo)
    {
        var rows = _db.ExecuteNonQuery(
            "DELETE FROM dbo.DSMONHOCMO WHERE MaMonMo = @MaMonMo AND SoLuongDaDangKy = 0",
            new[] { new SqlParameter("@MaMonMo", SqlDbType.VarChar, 15) { Value = maMonMo } });
        return rows > 0;
    }
}
