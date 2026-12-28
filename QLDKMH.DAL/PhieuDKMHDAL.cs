using System.Data;
using Microsoft.Data.SqlClient;
using QLDKMH.DTO;

namespace QLDKMH.DAL;

public class PhieuDKMHDAL
{
    private readonly DataProvider _db = DataProvider.Instance;

    public PhieuDKMHDTO? GetByMSSVAndHocKy(string mssv, string maHocKy)
    {
        const string sql = @"
            SELECT p.SoPhieuDK, p.MSSV, p.MaHocKy, p.NgayLap, p.TongSoTinChi, p.TongHocPhiGoc,
                   p.TiLeGiamApDung, p.TongTienPhaiDong, p.SoTienDaDong, p.SoTienConLai,
                   sv.HoTen, n.TenNganh, hk.TenHocKy, hk.NamHoc, hk.HanDongHocPhi
            FROM dbo.PHIEUDKMH p
            INNER JOIN dbo.SINHVIEN sv ON p.MSSV = sv.MSSV
            INNER JOIN dbo.NGANH n     ON sv.MaNganh = n.MaNganh
            INNER JOIN dbo.HOCKY hk    ON p.MaHocKy = hk.MaHocKy
            WHERE p.MSSV = @MSSV AND p.MaHocKy = @MaHocKy";

        var dt = _db.ExecuteQuery(sql, new[]
        {
            new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = mssv },
            new SqlParameter("@MaHocKy", SqlDbType.VarChar, 10) { Value = maHocKy }
        });

        if (dt.Rows.Count == 0)
            return null;

        var phieu = new PhieuDKMHDTO(dt.Rows[0]);
        phieu.ChiTiet = GetChiTietBySoPhieuDK(phieu.SoPhieuDK);
        return phieu;
    }

    public List<CTPhieuDKMHDTO> GetChiTietBySoPhieuDK(string soPhieuDK)
    {
        const string sql = @"
            SELECT ct.SoPhieuDK, ct.MaMonMo, ct.SoTinChi, ct.DonGiaTaiThoiDiemDK, ct.HocPhiMon,
                   mm.MaMonHoc, mh.TenMonHoc, mh.MaLoaiMon, lm.TenLoaiMon
            FROM dbo.CTPHIEUDKMH ct
            INNER JOIN dbo.DSMONHOCMO mm ON ct.MaMonMo = mm.MaMonMo
            INNER JOIN dbo.MONHOC mh     ON mm.MaMonHoc = mh.MaMonHoc
            INNER JOIN dbo.LOAIMON lm    ON mh.MaLoaiMon = lm.MaLoaiMon
            WHERE ct.SoPhieuDK = @SoPhieuDK
            ORDER BY mh.MaMonHoc";

        var dt = _db.ExecuteQuery(sql, new[] { new SqlParameter("@SoPhieuDK", SqlDbType.VarChar, 15) { Value = soPhieuDK } });
        var list = new List<CTPhieuDKMHDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new CTPhieuDKMHDTO(row));
        return list;
    }

    public HashSet<string> GetPreviousRegisteredMonHocIds(string mssv, string maHocKy)
    {
        const string sql = @"
            SELECT DISTINCT mm.MaMonHoc
            FROM dbo.CTPHIEUDKMH ct
            INNER JOIN dbo.PHIEUDKMH p ON ct.SoPhieuDK = p.SoPhieuDK
            INNER JOIN dbo.DSMONHOCMO mm ON ct.MaMonMo = mm.MaMonMo
            INNER JOIN dbo.HOCKY hk ON p.MaHocKy = hk.MaHocKy
            WHERE p.MSSV = @MSSV
              AND hk.NgayBatDau < (SELECT NgayBatDau FROM dbo.HOCKY WHERE MaHocKy = @MaHocKy)";

        var dt = _db.ExecuteQuery(sql, new[]
        {
            new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = mssv },
            new SqlParameter("@MaHocKy", SqlDbType.VarChar, 10) { Value = maHocKy }
        });

        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (DataRow row in dt.Rows)
        {
            var id = Convert.ToString(row["MaMonHoc"]);
            if (!string.IsNullOrWhiteSpace(id)) set.Add(id);
        }
        return set;
    }

    // Cancelled numbers stay taken: a code is never issued twice.
    private const string CacSoPhieuDaCap =
        "(SELECT SoPhieuDK FROM dbo.PHIEUDKMH UNION ALL SELECT SoPhieuDK FROM dbo.PHIEUDKMH_DAHUY) x";

    private static string ExtractYearSuffix(string namHoc)
    {
        var parts = (namHoc ?? string.Empty).Split('-', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 2 && parts[0].Trim().Length == 4 && parts[1].Trim().Length == 4)
            return parts[0].Trim().Substring(2, 2) + parts[1].Trim().Substring(2, 2);
        return DateTime.Now.ToString("yy") + DateTime.Now.AddYears(1).ToString("yy");
    }

    public bool SaveRegistrationTransaction(
        PhieuDKMHDTO phieu,
        List<CTPhieuDKMHDTO> chiTietMoi,
        bool isUpdate,
        out string error)
    {
        string txError = string.Empty;

        var ok = _db.ExecuteTransaction((conn, trans) =>
        {
            using (var findCmd = new SqlCommand(
                "SELECT SoPhieuDK FROM dbo.PHIEUDKMH WHERE MSSV = @MSSV AND MaHocKy = @MaHocKy", conn, trans))
            {
                findCmd.Parameters.Add(new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = phieu.MSSV });
                findCmd.Parameters.Add(new SqlParameter("@MaHocKy", SqlDbType.VarChar, 10) { Value = phieu.MaHocKy });
                if (((string?)findCmd.ExecuteScalar() != null) != isUpdate)
                {
                    txError = "Phiếu đăng ký vừa được thay đổi ở phiên làm việc khác. Vui lòng tải lại trang.";
                    return false;
                }
            }

            if (!isUpdate)
            {
                var prefix = $"DK{ExtractYearSuffix(phieu.NamHoc ?? string.Empty)}_";
                phieu.SoPhieuDK = $"{prefix}{DataProvider.NextNumber(conn, trans, CacSoPhieuDaCap, "SoPhieuDK", prefix):0000}";

                foreach (var item in chiTietMoi)
                {
                    using var incCmd = new SqlCommand(@"
                        UPDATE dbo.DSMONHOCMO
                        SET SoLuongDaDangKy = SoLuongDaDangKy + 1
                        WHERE MaMonMo = @MaMonMo AND TrangThaiMo = 1 AND SoLuongDaDangKy < SoLuongToiDa", conn, trans);
                    incCmd.Parameters.Add(new SqlParameter("@MaMonMo", SqlDbType.VarChar, 15) { Value = item.MaMonMo });
                    if (incCmd.ExecuteNonQuery() == 0)
                    {
                        txError = $"Lớp học phần {item.MaMonMo} đã đủ sĩ số hoặc đã đóng đăng ký.";
                        return false;
                    }
                }

                using (var insPhieu = new SqlCommand(@"
                    INSERT INTO dbo.PHIEUDKMH (SoPhieuDK, MSSV, MaHocKy, NgayLap, TongSoTinChi, TongHocPhiGoc, TiLeGiamApDung, TongTienPhaiDong, SoTienDaDong, SoTienConLai)
                    VALUES (@SoPhieuDK, @MSSV, @MaHocKy, GETDATE(), @TongSoTinChi, @TongHocPhiGoc, @TiLeGiamApDung, @TongTienPhaiDong, 0, @TongTienPhaiDong)", conn, trans))
                {
                    insPhieu.Parameters.Add(new SqlParameter("@SoPhieuDK", SqlDbType.VarChar, 15) { Value = phieu.SoPhieuDK });
                    insPhieu.Parameters.Add(new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = phieu.MSSV });
                    insPhieu.Parameters.Add(new SqlParameter("@MaHocKy", SqlDbType.VarChar, 10) { Value = phieu.MaHocKy });
                    insPhieu.Parameters.Add(new SqlParameter("@TongSoTinChi", SqlDbType.Int) { Value = phieu.TongSoTinChi });
                    insPhieu.Parameters.Add(new SqlParameter("@TongHocPhiGoc", SqlDbType.Decimal) { Value = phieu.TongHocPhiGoc });
                    var pRate = new SqlParameter("@TiLeGiamApDung", SqlDbType.Decimal) { Precision = 3, Scale = 2, Value = phieu.TiLeGiamApDung };
                    insPhieu.Parameters.Add(pRate);
                    insPhieu.Parameters.Add(new SqlParameter("@TongTienPhaiDong", SqlDbType.Decimal) { Value = phieu.TongTienPhaiDong });
                    insPhieu.ExecuteNonQuery();
                }

                foreach (var item in chiTietMoi)
                {
                    InsertDetailRow(conn, trans, phieu.SoPhieuDK, item);
                }
            }
            else
            {
                var oldIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var readCmd = new SqlCommand("SELECT MaMonMo FROM dbo.CTPHIEUDKMH WHERE SoPhieuDK = @SoPhieuDK", conn, trans))
                {
                    readCmd.Parameters.Add(new SqlParameter("@SoPhieuDK", SqlDbType.VarChar, 15) { Value = phieu.SoPhieuDK });
                    using var rdr = readCmd.ExecuteReader();
                    while (rdr.Read())
                        oldIds.Add(rdr.GetString(0));
                }

                var newIds = chiTietMoi.Select(x => x.MaMonMo).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var removed = oldIds.Where(id => !newIds.Contains(id)).ToList();
                var added = chiTietMoi.Where(x => !oldIds.Contains(x.MaMonMo)).ToList();

                foreach (var maMM in removed)
                {
                    using var delCmd = new SqlCommand(
                        "DELETE FROM dbo.CTPHIEUDKMH WHERE SoPhieuDK = @SoPhieuDK AND MaMonMo = @MaMonMo",
                        conn, trans);
                    delCmd.Parameters.Add(new SqlParameter("@SoPhieuDK", SqlDbType.VarChar, 15) { Value = phieu.SoPhieuDK });
                    delCmd.Parameters.Add(new SqlParameter("@MaMonMo", SqlDbType.VarChar, 15) { Value = maMM });
                    delCmd.ExecuteNonQuery();

                    using var decCmd = new SqlCommand(
                        "UPDATE dbo.DSMONHOCMO SET SoLuongDaDangKy = SoLuongDaDangKy - 1 WHERE MaMonMo = @MaMonMo AND SoLuongDaDangKy > 0",
                        conn, trans);
                    decCmd.Parameters.Add(new SqlParameter("@MaMonMo", SqlDbType.VarChar, 15) { Value = maMM });
                    decCmd.ExecuteNonQuery();
                }

                foreach (var item in added)
                {
                    using var incCmd = new SqlCommand(@"
                        UPDATE dbo.DSMONHOCMO
                        SET SoLuongDaDangKy = SoLuongDaDangKy + 1
                        WHERE MaMonMo = @MaMonMo AND TrangThaiMo = 1 AND SoLuongDaDangKy < SoLuongToiDa", conn, trans);
                    incCmd.Parameters.Add(new SqlParameter("@MaMonMo", SqlDbType.VarChar, 15) { Value = item.MaMonMo });
                    if (incCmd.ExecuteNonQuery() == 0)
                    {
                        txError = $"Lớp học phần {item.MaMonMo} đã đủ sĩ số hoặc đã đóng đăng ký.";
                        return false;
                    }

                    InsertDetailRow(conn, trans, phieu.SoPhieuDK, item);
                }

                using var updCmd = new SqlCommand(@"
                    UPDATE dbo.PHIEUDKMH
                    SET TongSoTinChi = @TongSoTinChi,
                        TongHocPhiGoc = @TongHocPhiGoc,
                        TongTienPhaiDong = @TongTienPhaiDong,
                        SoTienConLai = @TongTienPhaiDong - SoTienDaDong
                    WHERE SoPhieuDK = @SoPhieuDK AND @TongTienPhaiDong >= SoTienDaDong", conn, trans);
                updCmd.Parameters.Add(new SqlParameter("@SoPhieuDK", SqlDbType.VarChar, 15) { Value = phieu.SoPhieuDK });
                updCmd.Parameters.Add(new SqlParameter("@TongSoTinChi", SqlDbType.Int) { Value = phieu.TongSoTinChi });
                updCmd.Parameters.Add(new SqlParameter("@TongHocPhiGoc", SqlDbType.Decimal) { Value = phieu.TongHocPhiGoc });
                updCmd.Parameters.Add(new SqlParameter("@TongTienPhaiDong", SqlDbType.Decimal) { Value = phieu.TongTienPhaiDong });
                if (updCmd.ExecuteNonQuery() == 0)
                {
                    txError = "Tổng tiền phải đóng sau hiệu chỉnh không thể nhỏ hơn số tiền sinh viên đã nộp.";
                    return false;
                }
            }

            return true;
        });

        error = txError;
        return ok;
    }

    // Releases the seats and deletes the slip; refused once any money has been collected.
    public bool CancelRegistrationTransaction(string soPhieuDK)
    {
        return _db.ExecuteTransaction((conn, trans) =>
        {
            using var cmd = new SqlCommand(@"
                IF NOT EXISTS (SELECT 1 FROM dbo.PHIEUDKMH WITH (UPDLOCK, HOLDLOCK) WHERE SoPhieuDK = @SoPhieuDK AND SoTienDaDong = 0)
                    RETURN;
                UPDATE mm SET SoLuongDaDangKy = SoLuongDaDangKy - 1
                FROM dbo.DSMONHOCMO mm
                INNER JOIN dbo.CTPHIEUDKMH ct ON ct.MaMonMo = mm.MaMonMo
                WHERE ct.SoPhieuDK = @SoPhieuDK AND mm.SoLuongDaDangKy > 0;
                DELETE FROM dbo.CTPHIEUDKMH WHERE SoPhieuDK = @SoPhieuDK;
                DELETE FROM dbo.PHIEUDKMH WHERE SoPhieuDK = @SoPhieuDK;
                INSERT INTO dbo.PHIEUDKMH_DAHUY (SoPhieuDK) VALUES (@SoPhieuDK);", conn, trans);
            cmd.Parameters.Add(new SqlParameter("@SoPhieuDK", SqlDbType.VarChar, 15) { Value = soPhieuDK });
            // Rows affected is -1 when the guard returned early.
            return cmd.ExecuteNonQuery() > 0;
        });
    }

    private static void InsertDetailRow(SqlConnection conn, SqlTransaction trans, string soPhieuDK, CTPhieuDKMHDTO item)
    {
        using var insCt = new SqlCommand(@"
            INSERT INTO dbo.CTPHIEUDKMH (SoPhieuDK, MaMonMo, SoTinChi, DonGiaTaiThoiDiemDK, HocPhiMon)
            VALUES (@SoPhieuDK, @MaMonMo, @SoTinChi, @DonGia, @HocPhiMon)", conn, trans);
        insCt.Parameters.Add(new SqlParameter("@SoPhieuDK", SqlDbType.VarChar, 15) { Value = soPhieuDK });
        insCt.Parameters.Add(new SqlParameter("@MaMonMo", SqlDbType.VarChar, 15) { Value = item.MaMonMo });
        insCt.Parameters.Add(new SqlParameter("@SoTinChi", SqlDbType.Int) { Value = item.SoTinChi });
        insCt.Parameters.Add(new SqlParameter("@DonGia", SqlDbType.Decimal) { Value = item.DonGiaTaiThoiDiemDK });
        insCt.Parameters.Add(new SqlParameter("@HocPhiMon", SqlDbType.Decimal) { Value = item.HocPhiMon });
        insCt.ExecuteNonQuery();
    }
}
