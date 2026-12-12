using System.Data;
using Microsoft.Data.SqlClient;
using QLDKMH.DTO;

namespace QLDKMH.DAL;

public class BaoCaoDAL
{
    private readonly DataProvider _db = DataProvider.Instance;

    public DashboardKpiDTO GetDashboardKpi(string? mssv = null)
    {
        var kpi = new DashboardKpiDTO
        {
            LaSinhVien = !string.IsNullOrWhiteSpace(mssv)
        };

        var hkObj = _db.ExecuteScalar("SELECT TOP 1 MaHocKy FROM dbo.HOCKY ORDER BY NgayBatDau DESC");
        if (hkObj != null && hkObj != DBNull.Value)
            kpi.HocKyHienTai = Convert.ToString(hkObj) ?? "HK1_2627";

        kpi.TongSinhVien = Convert.ToInt32(_db.ExecuteScalar("SELECT COUNT(*) FROM dbo.SINHVIEN") ?? 0);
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

        return kpi;
    }
}
