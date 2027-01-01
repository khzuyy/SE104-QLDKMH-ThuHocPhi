using Microsoft.Data.SqlClient;
using QLDKMH.BUS;
using QLDKMH.DAL;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace QLDKMH.Tests;

public class TestDbFixture
{
    // Tests write and delete data: point this variable at a separate test database.
    private static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
        ?? "Server=localhost;Database=QLDKMH_THUHP;Trusted_Connection=True;TrustServerCertificate=True;";

    public TestDbFixture()
    {
        AppConfigBUS.ConfigureDatabase(ConnectionString);
        TaiKhoanBUS.Instance.EnsureDemoPasswordsSeeded();
        // The tests need HK1_2627 running with its registration window open, whatever today is.
        DataProvider.Instance.ExecuteNonQuery(
            "UPDATE HOCKY SET NgayMoDangKy = CAST(GETDATE() AS DATE), NgayDongDangKy = DATEADD(DAY, 1, CAST(GETDATE() AS DATE)), NgayKetThuc = CASE WHEN NgayKetThuc > GETDATE() THEN NgayKetThuc ELSE DATEADD(DAY, 1, CAST(GETDATE() AS DATE)) END WHERE MaHocKy = 'HK1_2627'");
    }

    public static void CleanupTestData()
    {
        DataProvider.Instance.ExecuteNonQuery(
            @"DELETE FROM CTBAOCAO WHERE MSSV LIKE 'TSV99%' OR MaBaoCao IN (SELECT MaBaoCao FROM BAOCAO WHERE NguoiLap = N'xUnit Test');
              DELETE FROM BAOCAO WHERE NguoiLap = N'xUnit Test';
              DELETE FROM PHIEUTHUHP WHERE SoPhieuDK IN (SELECT SoPhieuDK FROM PHIEUDKMH WHERE MSSV LIKE 'TSV99%');
              DELETE FROM CTPHIEUDKMH WHERE SoPhieuDK IN (SELECT SoPhieuDK FROM PHIEUDKMH WHERE MSSV LIKE 'TSV99%') OR MaMonMo LIKE 'TMM%';
              DELETE FROM PHIEUDKMH WHERE MSSV LIKE 'TSV99%';
              DELETE FROM DSMONHOCMO WHERE MaMonMo LIKE 'TMM%' OR MaMonHoc LIKE 'TMH99%';
              DELETE FROM HOCKY WHERE MaHocKy LIKE 'THK99%';
              DELETE FROM CHUONGTRINHHOC WHERE MaMonHoc LIKE 'TMH99%';
              DELETE FROM MONHOC WHERE MaMonHoc LIKE 'TMH99%';
              DELETE FROM TAIKHOAN WHERE TenDangNhap LIKE 'test_%';
              DELETE FROM SINHVIEN WHERE MSSV LIKE 'TSV99%';
              UPDATE DSMONHOCMO
              SET SoLuongDaDangKy = (SELECT COUNT(*) FROM CTPHIEUDKMH WHERE CTPHIEUDKMH.MaMonMo = DSMONHOCMO.MaMonMo);");
    }

    public static int ExecuteScalarInt(string sql, params SqlParameter[] parameters)
    {
        var obj = DataProvider.Instance.ExecuteScalar(sql, parameters);
        return Convert.ToInt32(obj);
    }
}

[CollectionDefinition("SqlServerCollection")]
public class SqlServerCollection : ICollectionFixture<TestDbFixture>
{
}
