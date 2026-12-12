using System.Data;
using Microsoft.Data.SqlClient;
using QLDKMH.DTO;

namespace QLDKMH.DAL;

public class PhieuThuHPDAL
{
    private readonly DataProvider _db = DataProvider.Instance;

    public List<PhieuDKMHDTO> GetCongNoList(string? maHocKy = null, string? keyword = null)
    {
        const string sql = @"
            SELECT p.SoPhieuDK, p.MSSV, p.MaHocKy, p.NgayLap, p.TongSoTinChi, p.TongHocPhiGoc,
                   p.TiLeGiamApDung, p.TongTienPhaiDong, p.SoTienDaDong, p.SoTienConLai,
                   sv.HoTen, n.TenNganh, hk.TenHocKy, hk.NamHoc, hk.HanDongHocPhi
            FROM dbo.PHIEUDKMH p
            INNER JOIN dbo.SINHVIEN sv ON p.MSSV = sv.MSSV
            INNER JOIN dbo.NGANH n     ON sv.MaNganh = n.MaNganh
            INNER JOIN dbo.HOCKY hk    ON p.MaHocKy = hk.MaHocKy
            WHERE (@MaHocKy = '' OR p.MaHocKy = @MaHocKy)
              AND (@Keyword = N'' OR p.MSSV LIKE N'%' + @Keyword + N'%' OR sv.HoTen LIKE N'%' + @Keyword + N'%' OR p.SoPhieuDK LIKE N'%' + @Keyword + N'%')
            ORDER BY p.SoTienConLai DESC, p.NgayLap DESC";

        var dt = _db.ExecuteQuery(sql, new[]
        {
            new SqlParameter("@MaHocKy", SqlDbType.VarChar, 10) { Value = (maHocKy ?? string.Empty).Trim() },
            new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (keyword ?? string.Empty).Trim() }
        });

        var list = new List<PhieuDKMHDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new PhieuDKMHDTO(row));
        return list;
    }

    public PhieuDKMHDTO? GetPhieuDKBySoPhieu(string soPhieuDK)
    {
        const string sql = @"
            SELECT p.SoPhieuDK, p.MSSV, p.MaHocKy, p.NgayLap, p.TongSoTinChi, p.TongHocPhiGoc,
                   p.TiLeGiamApDung, p.TongTienPhaiDong, p.SoTienDaDong, p.SoTienConLai,
                   sv.HoTen, n.TenNganh, hk.TenHocKy, hk.NamHoc, hk.HanDongHocPhi
            FROM dbo.PHIEUDKMH p
            INNER JOIN dbo.SINHVIEN sv ON p.MSSV = sv.MSSV
            INNER JOIN dbo.NGANH n     ON sv.MaNganh = n.MaNganh
            INNER JOIN dbo.HOCKY hk    ON p.MaHocKy = hk.MaHocKy
            WHERE p.SoPhieuDK = @SoPhieuDK";

        var dt = _db.ExecuteQuery(sql, new[] { new SqlParameter("@SoPhieuDK", SqlDbType.VarChar, 15) { Value = soPhieuDK } });
        return dt.Rows.Count > 0 ? new PhieuDKMHDTO(dt.Rows[0]) : null;
    }

    public List<PhieuThuHPDTO> GetLichSuByPhieuDK(string soPhieuDK)
    {
        const string sql = @"
            SELECT pt.SoPhieuThu, pt.SoPhieuDK, pt.NgayThu, pt.SoTienThu, pt.NguoiThu, pt.HinhThucThanhToan,
                   p.MSSV, sv.HoTen, p.MaHocKy, hk.TenHocKy
            FROM dbo.PHIEUTHUHP pt
            INNER JOIN dbo.PHIEUDKMH p ON pt.SoPhieuDK = p.SoPhieuDK
            INNER JOIN dbo.SINHVIEN sv ON p.MSSV = sv.MSSV
            INNER JOIN dbo.HOCKY hk    ON p.MaHocKy = hk.MaHocKy
            WHERE pt.SoPhieuDK = @SoPhieuDK
            ORDER BY pt.NgayThu DESC";

        var dt = _db.ExecuteQuery(sql, new[] { new SqlParameter("@SoPhieuDK", SqlDbType.VarChar, 15) { Value = soPhieuDK } });
        var list = new List<PhieuThuHPDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new PhieuThuHPDTO(row));
        return list;
    }

    public string GenerateNextSoPhieuThu(string namHoc)
    {
        var parts = (namHoc ?? string.Empty).Split('-', StringSplitOptions.RemoveEmptyEntries);
        var yy = (parts.Length == 2 && parts[0].Trim().Length == 4 && parts[1].Trim().Length == 4)
            ? parts[0].Trim().Substring(2, 2) + parts[1].Trim().Substring(2, 2)
            : DateTime.Now.ToString("yy") + DateTime.Now.AddYears(1).ToString("yy");

        var prefix = $"PT{yy}_";
        var dt = _db.ExecuteQuery(
            "SELECT SoPhieuThu FROM dbo.PHIEUTHUHP WHERE SoPhieuThu LIKE @Prefix + '%'",
            new[] { new SqlParameter("@Prefix", SqlDbType.VarChar, 15) { Value = prefix } });

        var maxNum = 0;
        foreach (DataRow row in dt.Rows)
        {
            var code = Convert.ToString(row["SoPhieuThu"]) ?? string.Empty;
            if (code.Length > prefix.Length && int.TryParse(code[prefix.Length..], out var n) && n > maxNum)
                maxNum = n;
        }
        return $"{prefix}{(maxNum + 1):0000}";
    }

    public bool InsertTransaction(PhieuThuHPDTO pt, out string error)
    {
        string txError = string.Empty;

        var ok = _db.ExecuteTransaction((conn, trans) =>
        {
            using (var updCmd = new SqlCommand(@"
                UPDATE dbo.PHIEUDKMH
                SET SoTienDaDong = SoTienDaDong + @SoTienThu,
                    SoTienConLai = TongTienPhaiDong - (SoTienDaDong + @SoTienThu)
                WHERE SoPhieuDK = @SoPhieuDK
                  AND @SoTienThu > 0
                  AND SoTienConLai >= @SoTienThu", conn, trans))
            {
                updCmd.Parameters.Add(new SqlParameter("@SoPhieuDK", SqlDbType.VarChar, 15) { Value = pt.SoPhieuDK });
                updCmd.Parameters.Add(new SqlParameter("@SoTienThu", SqlDbType.Decimal) { Value = pt.SoTienThu });
                if (updCmd.ExecuteNonQuery() == 0)
                {
                    txError = "Số tiền thu không hợp lệ hoặc vượt quá số dư nợ còn lại của phiếu đăng ký.";
                    return false;
                }
            }

            using (var insCmd = new SqlCommand(@"
                INSERT INTO dbo.PHIEUTHUHP (SoPhieuThu, SoPhieuDK, NgayThu, SoTienThu, NguoiThu, HinhThucThanhToan)
                VALUES (@SoPhieuThu, @SoPhieuDK, GETDATE(), @SoTienThu, @NguoiThu, @HinhThuc)", conn, trans))
            {
                insCmd.Parameters.Add(new SqlParameter("@SoPhieuThu", SqlDbType.VarChar, 15) { Value = pt.SoPhieuThu });
                insCmd.Parameters.Add(new SqlParameter("@SoPhieuDK", SqlDbType.VarChar, 15) { Value = pt.SoPhieuDK });
                insCmd.Parameters.Add(new SqlParameter("@SoTienThu", SqlDbType.Decimal) { Value = pt.SoTienThu });
                insCmd.Parameters.Add(new SqlParameter("@NguoiThu", SqlDbType.NVarChar, 50) { Value = pt.NguoiThu });
                insCmd.Parameters.Add(new SqlParameter("@HinhThuc", SqlDbType.NVarChar, 50) { Value = pt.HinhThucThanhToan });
                insCmd.ExecuteNonQuery();
            }

            return true;
        });

        error = txError;
        return ok;
    }
}
