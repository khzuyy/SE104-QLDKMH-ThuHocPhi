using System.Text;
using Microsoft.Data.SqlClient;
using QLDKMH.BUS;
using QLDKMH.DAL;
using QLDKMH.DTO;
using Xunit;

namespace QLDKMH.Tests;

[Collection("SqlServerCollection")]
public class TuitionAndConcurrencyTests
{
    private static void CreateTempStudent(string mssv, string maDoiTuong = "KUT")
    {
        var ok = SinhVienBUS.Instance.ThemSinhVien(new SinhVienDTO
        {
            MSSV = mssv,
            HoTen = $"Sinh viên {mssv}",
            NgaySinh = DateTime.Today.AddYears(-20),
            GioiTinh = "Nam",
            DiaChi = "Thủ Đức",
            MaHuyen = "TDC",
            MaDoiTuong = maDoiTuong,
            MaNganh = "KTPM"
        }, out var msg);
        Assert.True(ok, msg);
    }

    [Fact]
    public void TC13_PhieuDKMHBUS_EnforcesCreditBoundariesAndCalculatesTuition()
    {
        TestDbFixture.CleanupTestData();
        try
        {
            CreateTempStudent("TSV99010", "VSVX");

            // Under 10 TC (only HK1_IT003 = 4 TC) -> must fail
            var underMin = PhieuDKMHBUS.Instance.LuuPhieuDKMH(
                "TSV99010",
                "HK1_2627",
                new[] { "HK1_IT003" },
                isStudentActor: true,
                out _,
                out var underMsg);
            Assert.False(underMin);
            Assert.Contains("10", underMsg);

            // Missing prerequisite IT003 while selecting IT004 (3+4? Let's pass IT004+IT004TH+SE104+SE104TH = 10 TC without IT003)
            var missingPrereq = PhieuDKMHBUS.Instance.LuuPhieuDKMH(
                "TSV99010",
                "HK1_2627",
                new[] { "HK1_IT004", "HK1_IT004TH", "HK1_SE104", "HK1_SE104TH" },
                isStudentActor: true,
                out _,
                out var prereqMsg);
            Assert.False(missingPrereq);
            Assert.Contains("tiên quyết", prereqMsg, StringComparison.OrdinalIgnoreCase);

            // Valid 14 TC registration (3 LT * 27k = 270k, 2 TH * 37k = 148k -> 418k, 30% discount -> 292,600)
            var validOk = PhieuDKMHBUS.Instance.LuuPhieuDKMH(
                "TSV99010",
                "HK1_2627",
                new[] { "HK1_IT003", "HK1_IT004", "HK1_IT004TH", "HK1_SE104", "HK1_SE104TH" },
                isStudentActor: true,
                out var saved,
                out var saveMsg);
            Assert.True(validOk, saveMsg);
            Assert.NotNull(saved);
            Assert.Equal(14, saved!.TongSoTinChi);
            Assert.Equal(418000m, saved.TongHocPhiGoc);
            Assert.Equal(292600m, saved.TongTienPhaiDong);
            Assert.Equal(292600m, saved.SoTienConLai);
        }
        finally
        {
            TestDbFixture.CleanupTestData();
        }
    }

    [Fact]
    public void TC14_PhieuThuHPBUS_EnforcesPaymentBoundsOverdueOverrideAndInstallments()
    {
        TestDbFixture.CleanupTestData();
        try
        {
            CreateTempStudent("TSV99011", "KUT");
            Assert.True(PhieuDKMHBUS.Instance.LuuPhieuDKMH(
                "TSV99011",
                "HK1_2627",
                new[] { "HK1_IT003", "HK1_IT004", "HK1_IT004TH", "HK1_SE104", "HK1_SE104TH" },
                isStudentActor: false,
                out var phieu,
                out var regMsg), regMsg);
            Assert.NotNull(phieu);

            // Zero or exceeding payment -> rejected
            Assert.False(PhieuThuHPBUS.Instance.LapPhieuThu(
                phieu!.SoPhieuDK, 0m, "Tiền mặt", "Tài vụ", true, out _, out _, out _));
            Assert.False(PhieuThuHPBUS.Instance.LapPhieuThu(
                phieu.SoPhieuDK, 9999999m, "Tiền mặt", "Tài vụ", true, out _, out _, out _));

            // Without overdue override -> requireOverride = true (HK1_2627 deadline is 2026-10-30 < 2026-12-12)
            var noOverrideOk = PhieuThuHPBUS.Instance.LapPhieuThu(
                phieu.SoPhieuDK, 100000m, "Chuyển khoản", "Tài vụ", xacNhanDacCach: false,
                out var requireOverride, out _, out _);
            Assert.False(noOverrideOk);
            Assert.True(requireOverride);

            // With override -> succeeds and decrements SoTienConLai atomically
            var pay1 = PhieuThuHPBUS.Instance.LapPhieuThu(
                phieu.SoPhieuDK, 200000m, "Chuyển khoản", "Tài vụ", xacNhanDacCach: true,
                out _, out var receipt1, out var msg1);
            Assert.True(pay1, msg1);
            Assert.NotNull(receipt1);

            var updatedPhieu = PhieuThuHPBUS.Instance.GetPhieuDKBySoPhieu(phieu.SoPhieuDK);
            Assert.NotNull(updatedPhieu);
            Assert.Equal(200000m, updatedPhieu!.SoTienDaDong);
            Assert.Equal(218000m, updatedPhieu.SoTienConLai);
        }
        finally
        {
            TestDbFixture.CleanupTestData();
        }
    }

    [Fact]
    public async Task TC15_Concurrency_AtomicSeatCheckPreventsOversellingLastSeat()
    {
        TestDbFixture.CleanupTestData();
        try
        {
            CreateTempStudent("TSV99021", "KUT");
            CreateTempStudent("TSV99022", "KUT");

            // Setup 2 auxiliary courses (7 TC + 3 TC? Wait: we only need enough TC for valid registration!
            // Existing IT003(4) + SE104(3) + IT004(3) = 10 TC, PLUS 1 special race class TMH9909 (2 TC) -> 12 TC total!
            Assert.True(MonHocBUS.Instance.ThemMonHoc(new MonHocDTO
            {
                MaMonHoc = "TMH9909",
                TenMonHoc = "Môn Đua Sĩ Số Cuối",
                MaLoaiMon = "LT",
                SoTiet = 30
            }, out var mhMsg), mhMsg);

            Assert.True(ChuongTrinhHocBUS.Instance.ThemMonVaoCTH(new ChuongTrinhHocDTO
            {
                MaNganh = "KTPM",
                MaMonHoc = "TMH9909",
                HocKyCT = 6
            }, out var cthMsg), cthMsg);

            // Insert open class with exactly 1 seat remaining (14 / 15)
            DataProvider.Instance.ExecuteNonQuery(
                @"INSERT INTO DSMONHOCMO (MaMonMo, MaHocKy, MaMonHoc, SoLuongToiDa, SoLuongDaDangKy, TrangThaiMo)
                  VALUES ('TMM_RACE99', 'HK1_2627', 'TMH9909', 15, 14, 1);");

            // Pre-create registration of 10 TC or race directly for [IT003, IT004, SE104, TMM_RACE99] (12 TC)
            var t1 = Task.Run(() =>
            {
                var ok = PhieuDKMHBUS.Instance.LuuPhieuDKMH(
                    "TSV99021", "HK1_2627",
                    new[] { "HK1_IT003", "HK1_IT004", "HK1_SE104", "TMM_RACE99" },
                    true, out _, out _);
                return ok;
            });

            var t2 = Task.Run(() =>
            {
                var ok = PhieuDKMHBUS.Instance.LuuPhieuDKMH(
                    "TSV99022", "HK1_2627",
                    new[] { "HK1_IT003", "HK1_IT004", "HK1_SE104", "TMM_RACE99" },
                    true, out _, out _);
                return ok;
            });

            var results = await Task.WhenAll(t1, t2);
            var winCount = results.Count(x => x);

            Assert.Equal(1, winCount);
            var finalRegistered = TestDbFixture.ExecuteScalarInt(
                "SELECT SoLuongDaDangKy FROM DSMONHOCMO WHERE MaMonMo = 'TMM_RACE99'");
            Assert.Equal(15, finalRegistered);
        }
        finally
        {
            TestDbFixture.CleanupTestData();
        }
    }

    [Fact]
    public void TC16_BaoCaoAndTraCuu_CsvUtf8BomSnapshotAndStudentIsolation()
    {
        TestDbFixture.CleanupTestData();
        try
        {
            var debtors = BaoCaoBUS.Instance.GetDanhSachSinhVienNo("HK1_2627");
            var sv24520501 = debtors.FirstOrDefault(x => x.MSSV == "24520501");
            Assert.NotNull(sv24520501);
            Assert.Equal(142600m, sv24520501!.SoTienConLai);

            var csvBytes = BaoCaoBUS.Instance.XuatCsvBaoCao("HK1_2627");
            Assert.True(csvBytes.Length > 3);
            Assert.Equal(0xEF, csvBytes[0]);
            Assert.Equal(0xBB, csvBytes[1]);
            Assert.Equal(0xBF, csvBytes[2]);
            var csvText = Encoding.UTF8.GetString(csvBytes, 3, csvBytes.Length - 3);
            Assert.Contains("Nguyễn Duy Hiếu", csvText);

            var snapOk = BaoCaoBUS.Instance.ChotSoBaoCao("HK1_2627", "xUnit Test", out var createdBc, out var bcMsg);
            Assert.True(snapOk, bcMsg);
            Assert.NotNull(createdBc);
            Assert.True(createdBc!.TongSoSVNo >= 1);

            // Student data isolation: 24520501 searching for 24520370 must return empty
            var isolatedSv = TraCuuBUS.Instance.TraCuuSinhVien(keyword: "24520370", onlyMssv: "24520501");
            Assert.Empty(isolatedSv);
            var selfSv = TraCuuBUS.Instance.TraCuuSinhVien(onlyMssv: "24520501");
            Assert.Single(selfSv);
            Assert.Equal("24520501", selfSv[0].MSSV);
        }
        finally
        {
            TestDbFixture.CleanupTestData();
        }
    }
}
