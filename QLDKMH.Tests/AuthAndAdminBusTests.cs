using QLDKMH.BUS;
using QLDKMH.DTO;
using Xunit;

namespace QLDKMH.Tests;

[Collection("SqlServerCollection")]
public class AuthAndAdminBusTests
{
    [Fact]
    public void TC01_PasswordHash_UsesUniqueSaltAndVerifiesCorrectly()
    {
        var hash1 = TaiKhoanBUS.Instance.HashPassword("Test@2026");
        var hash2 = TaiKhoanBUS.Instance.HashPassword("Test@2026");

        Assert.NotEqual(hash1, hash2);
        Assert.StartsWith("$PBKDF2$100000$", hash1);
        Assert.True(TaiKhoanBUS.Instance.VerifyPassword("Test@2026", hash1));
        Assert.False(TaiKhoanBUS.Instance.VerifyPassword("Wrong@2026", hash1));
    }

    [Theory]
    [InlineData("admin", "Admin@123", "ADMIN")]
    [InlineData("daotao01", "Daotao@123", "DAOTAO")]
    [InlineData("taivu01", "Taivu@123", "TAIVU")]
    [InlineData("24520501", "Sv24520501@123", "SINHVIEN")]
    public void TC02_KiemTraDangNhap_ValidCredentials_ReturnsExpectedRole(string user, string pass, string expectedRole)
    {
        var tk = TaiKhoanBUS.Instance.KiemTraDangNhap(user, pass, out var err);

        Assert.NotNull(tk);
        Assert.Equal(expectedRole, tk!.MaVaiTro);
        Assert.Equal(string.Empty, tk.MatKhau);
        Assert.Equal(string.Empty, err);
    }

    [Theory]
    [InlineData("admin", "SaiMatKhau")]
    [InlineData("' OR '1'='1", "' OR '1'='1")]
    [InlineData("", "Admin@123")]
    public void TC03_KiemTraDangNhap_InvalidOrSqlInjection_ReturnsNull(string user, string pass)
    {
        var tk = TaiKhoanBUS.Instance.KiemTraDangNhap(user, pass, out var err);

        Assert.Null(tk);
        Assert.False(string.IsNullOrWhiteSpace(err));
    }

    [Fact]
    public void TC04_KiemTraPhanQuyen_ReturnsExactRoleScreens()
    {
        var adminScreens = TaiKhoanBUS.Instance.KiemTraPhanQuyen("ADMIN");
        var svScreens = TaiKhoanBUS.Instance.KiemTraPhanQuyen("SINHVIEN");

        Assert.Contains("vQuanLyThamSo", adminScreens);
        Assert.Contains("vQuanLyTaiKhoan", adminScreens);
        Assert.Contains("vPhieuDKHP", svScreens);
        Assert.Contains("vTraCuu", svScreens);
        Assert.DoesNotContain("vPhieuThuHocPhi", svScreens);
        Assert.DoesNotContain("vQuanLyTaiKhoan", svScreens);
    }

    [Fact]
    public void TC05_TaiKhoanBUS_CannotSelfLockAndSupportsTempAccountLifecycle()
    {
        TestDbFixture.CleanupTestData();
        try
        {
            var selfLockOk = TaiKhoanBUS.Instance.KhoaMoTaiKhoan("admin", "admin", false, out var selfLockMsg);
            Assert.False(selfLockOk);
            Assert.Contains("tự khóa", selfLockMsg, StringComparison.OrdinalIgnoreCase);

            var added = TaiKhoanBUS.Instance.ThemTaiKhoan(new TaiKhoanDTO
            {
                TenDangNhap = "test_taivu99",
                HoTen = "Tài vụ Kiểm thử",
                MaVaiTro = "TAIVU",
                TrangThai = true
            }, "Test@12345", out var addMsg);
            Assert.True(added, addMsg);

            var locked = TaiKhoanBUS.Instance.KhoaMoTaiKhoan("test_taivu99", "admin", false, out var lockMsg);
            Assert.True(locked, lockMsg);

            var loginLocked = TaiKhoanBUS.Instance.KiemTraDangNhap("test_taivu99", "Test@12345", out var errLocked);
            Assert.Null(loginLocked);
            Assert.Contains("khóa", errLocked, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            TestDbFixture.CleanupTestData();
        }
    }

    [Fact]
    public void TC06_ThamSoBUS_RejectsInvalidBoundaryRanges()
    {
        var ts = ThamSoBUS.Instance.GetAllThamSo().ToDictionary(x => x.TenThamSo, x => x.GiaTri);
        var lm = ThamSoBUS.Instance.GetAllLoaiMon().ToDictionary(x => x.MaLoaiMon, x => x.SoTietTrenMotTC);
        var dt = ThamSoBUS.Instance.GetAllDoiTuong().ToDictionary(x => x.MaDoiTuong, x => x.TiLeGiamHocPhi);
        var hk = ThamSoBUS.Instance.GetAllHocKy().ToDictionary(x => x.MaHocKy, x => x.HanDongHocPhi);

        // TuoiToiThieu >= TuoiToiDa
        var badAge = new Dictionary<string, string>(ts) { ["TuoiToiThieu"] = "26", ["TuoiToiDa"] = "25" };
        Assert.False(ThamSoBUS.Instance.LuuTatCa(badAge, lm, dt, hk, out _));

        // SoTCToiThieu > SoTCToiDa
        var badTc = new Dictionary<string, string>(ts) { ["SoTCToiThieu"] = "25", ["SoTCToiDa"] = "24" };
        Assert.False(ThamSoBUS.Instance.LuuTatCa(badTc, lm, dt, hk, out _));

        // Negative tuition fee
        var badPrice = new Dictionary<string, decimal> { ["LT"] = -1000m };
        Assert.False(ThamSoBUS.Instance.LuuTatCa(ts, lm, dt, hk, out _, donGiaValues: badPrice));
    }
}
