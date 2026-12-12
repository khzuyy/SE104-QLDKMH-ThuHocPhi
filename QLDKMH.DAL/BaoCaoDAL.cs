using System.Data;
using Microsoft.Data.SqlClient;
using QLDKMH.DTO;

namespace QLDKMH.DAL;

public class BaoCaoDAL
{
    private readonly DataProvider _db = DataProvider.Instance;

    public HocKyDTO? GetActiveHocKy()
    {
        const string sql = @"
            SELECT TOP 1 MaHocKy, TenHocKy, NamHoc, NgayBatDau, NgayKetThuc, HanDongHocPhi, LaHocKyChinh
            FROM dbo.HOCKY
            ORDER BY NgayBatDau DESC";

        var dt = _db.ExecuteQuery(sql);
        return dt.Rows.Count > 0 ? new HocKyDTO(dt.Rows[0]) : null;
    }

    public DashboardKpiDTO GetDashboardKpi(string? mssv = null)
    {
        var kpi = new DashboardKpiDTO
        {
            LaSinhVien = !string.IsNullOrWhiteSpace(mssv)
        };

        var activeHk = GetActiveHocKy();
        if (activeHk != null)
        {
            kpi.HocKyHienTai = activeHk.MaHocKy;
            kpi.TenHocKy = activeHk.TenHocKy;
            kpi.NamHoc = activeHk.NamHoc;
            kpi.HanDongHocPhi = activeHk.HanDongHocPhi;
        }

        kpi.TongSinhVien = Convert.ToInt32(_db.ExecuteScalar("SELECT COUNT(*) FROM dbo.SINHVIEN") ?? 0);
        kpi.TongKhoa = Convert.ToInt32(_db.ExecuteScalar("SELECT COUNT(*) FROM dbo.KHOA") ?? 0);
        kpi.TongMonHoc = Convert.ToInt32(_db.ExecuteScalar("SELECT COUNT(*) FROM dbo.MONHOC") ?? 0);
        kpi.TongMonHocMo = Convert.ToInt32(_db.ExecuteScalar(
            "SELECT COUNT(*) FROM dbo.DSMONHOCMO WHERE MaHocKy = @MaHK AND TrangThaiMo = 1",
            new[] { new SqlParameter("@MaHK", SqlDbType.VarChar, 10) { Value = kpi.HocKyHienTai } }) ?? 0);

        if (kpi.LaSinhVien)
        {
            const string sqlSv = @"
                SELECT
                    COUNT(*) AS TongPhieu,
                    ISNULL(SUM(TongSoTinChi), 0) AS TongTC,
                    ISNULL(SUM(TongTienPhaiDong), 0) AS TongPhaiDong,
                    ISNULL(SUM(SoTienDaDong), 0) AS TongDaDong,
                    ISNULL(SUM(SoTienConLai), 0) AS TongConLai
                FROM dbo.PHIEUDKMH
                WHERE MSSV = @MSSV AND MaHocKy = @MaHK";

            var dt = _db.ExecuteQuery(sqlSv, new[]
            {
                new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = mssv! },
                new SqlParameter("@MaHK", SqlDbType.VarChar, 10) { Value = kpi.HocKyHienTai }
            });
            if (dt.Rows.Count > 0)
            {
                var r = dt.Rows[0];
                kpi.TongPhieuDK = Convert.ToInt32(r["TongPhieu"]);
                kpi.SoTinChiDaDangKy = Convert.ToInt32(r["TongTC"]);
                kpi.TongTienPhaiDong = Convert.ToDecimal(r["TongPhaiDong"]);
                kpi.TongTienDaDong = Convert.ToDecimal(r["TongDaDong"]);
                kpi.TongDuNo = Convert.ToDecimal(r["TongConLai"]);
                kpi.SoSinhVienConNo = kpi.TongDuNo > 0 ? 1 : 0;
            }
        }
        else
        {
            const string sqlAll = @"
                SELECT
                    COUNT(*) AS TongPhieu,
                    ISNULL(SUM(TongTienPhaiDong), 0) AS TongPhaiDong,
                    ISNULL(SUM(SoTienDaDong), 0) AS TongDaDong,
                    ISNULL(SUM(SoTienConLai), 0) AS TongConLai,
                    SUM(CASE WHEN SoTienConLai > 0 THEN 1 ELSE 0 END) AS SoSVNo
                FROM dbo.PHIEUDKMH
                WHERE MaHocKy = @MaHK";

            var dt = _db.ExecuteQuery(sqlAll, new[]
            {
                new SqlParameter("@MaHK", SqlDbType.VarChar, 10) { Value = kpi.HocKyHienTai }
            });
            if (dt.Rows.Count > 0)
            {
                var r = dt.Rows[0];
                kpi.TongPhieuDK = Convert.ToInt32(r["TongPhieu"]);
                kpi.TongTienPhaiDong = Convert.ToDecimal(r["TongPhaiDong"]);
                kpi.TongTienDaDong = Convert.ToDecimal(r["TongDaDong"]);
                kpi.TongDuNo = Convert.ToDecimal(r["TongConLai"]);
                kpi.SoSinhVienConNo = r["SoSVNo"] == DBNull.Value ? 0 : Convert.ToInt32(r["SoSVNo"]);
            }
        }

        // Nạp quy định hiện hành từ THAMSO, LOAIMON, DOITUONG
        var dtThamSo = _db.ExecuteQuery("SELECT TenThamSo, GiaTri FROM dbo.THAMSO");
        var tsMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (DataRow row in dtThamSo.Rows)
        {
            var key = Convert.ToString(row["TenThamSo"]);
            var val = Convert.ToString(row["GiaTri"]);
            if (!string.IsNullOrWhiteSpace(key) && val != null)
                tsMap[key] = val;
        }

        if (tsMap.TryGetValue("TuoiToiThieu", out var tMin)) kpi.TuoiToiThieu = tMin;
        if (tsMap.TryGetValue("TuoiToiDa", out var tMax)) kpi.TuoiToiDa = tMax;
        if (tsMap.TryGetValue("SoTCToiThieu", out var tcMin)) kpi.SoTCToiThieu = tcMin;
        if (tsMap.TryGetValue("SoTCToiDa", out var tcMax)) kpi.SoTCToiDa = tcMax;
        if (tsMap.TryGetValue("SiSoToiThieuMoLop", out var ssMin)) kpi.SiSoToiThieuMoLop = ssMin;
        if (tsMap.TryGetValue("SiSoToiDaMacDinh", out var ssMax)) kpi.SiSoToiDaMacDinh = ssMax;
        if (tsMap.TryGetValue("DonGiaTinChiLT", out var dgLtStr) && decimal.TryParse(dgLtStr, out var dgLt))
            kpi.DonGiaLT = dgLt;
        if (tsMap.TryGetValue("DonGiaTinChiTH", out var dgThStr) && decimal.TryParse(dgThStr, out var dgTh))
            kpi.DonGiaTH = dgTh;

        var dtLoaiMon = _db.ExecuteQuery("SELECT MaLoaiMon, SoTietTrenMotTC FROM dbo.LOAIMON");
        foreach (DataRow row in dtLoaiMon.Rows)
        {
            var ma = Convert.ToString(row["MaLoaiMon"]);
            var soTiet = Convert.ToInt32(row["SoTietTrenMotTC"]);
            if (string.Equals(ma, "LT", StringComparison.OrdinalIgnoreCase)) kpi.DinhMucLT = soTiet;
            if (string.Equals(ma, "TH", StringComparison.OrdinalIgnoreCase)) kpi.DinhMucTH = soTiet;
        }

        var dtDoiTuong = _db.ExecuteQuery("SELECT TiLeGiamHocPhi FROM dbo.DOITUONG ORDER BY TiLeGiamHocPhi DESC");
        if (dtDoiTuong.Rows.Count > 0)
        {
            var parts = new List<string>(dtDoiTuong.Rows.Count);
            foreach (DataRow row in dtDoiTuong.Rows)
            {
                var pct = Convert.ToDecimal(row["TiLeGiamHocPhi"]) * 100m;
                parts.Add($"{pct:0}%");
            }
            kpi.TomTatMienGiam = string.Join(" / ", parts);
        }

        return kpi;
    }
}
