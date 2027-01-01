using QLDKMH.BUS;
using QLDKMH.DTO;
using Xunit;

namespace QLDKMH.Tests;

[Collection("SqlServerCollection")]
public class AcademicBusTests
{
    [Theory]
    [InlineData(17, false)]
    [InlineData(18, true)]
    [InlineData(25, true)]
    [InlineData(26, false)]
    public void TC07_SinhVienBUS_KiemTraTuoiHopLe_BoundaryValues(int exactAge, bool expectedValid)
    {
        var dob = DateTime.Today.AddYears(-exactAge);
        var ok = SinhVienBUS.Instance.KiemTraTuoiHopLe(dob, out var actualAge, out var minTuoi, out var maxTuoi);

        Assert.Equal(exactAge, actualAge);
        Assert.Equal(18, minTuoi);
        Assert.Equal(25, maxTuoi);
        Assert.Equal(expectedValid, ok);
    }

    [Fact]
    public void TC08_SinhVienBUS_AppliesHighestPriorityObjectAndFollowsDistrict()
    {
        TestDbFixture.CleanupTestData();
        try
        {
            var sv = new SinhVienDTO
            {
                MSSV = "TSV99008", HoTen = "Sinh viên đa đối tượng", NgaySinh = DateTime.Today.AddYears(-20),
                GioiTinh = "Nam", MaHuyen = "BDG", MaNganh = "KTPM"
            };
            Assert.True(SinhVienBUS.Instance.ThemSinhVien(sv, out var msg), msg);
            var loaded = SinhVienBUS.Instance.GetByMSSV("TSV99008")!;
            Assert.Equal("VSVX", loaded.MaDoiTuong);
            Assert.Equal(new[] { "VSVX" }, loaded.DsDoiTuong);

            sv.DsDoiTuong = new List<string> { "TB", "LS" };
            Assert.True(SinhVienBUS.Instance.CapNhatSinhVien(sv, out msg), msg);
            loaded = SinhVienBUS.Instance.GetByMSSV("TSV99008")!;
            Assert.Equal("LS", loaded.MaDoiTuong);
            Assert.Equal(3, loaded.DsDoiTuong.Count);

            sv.MaHuyen = "TDC";
            sv.DsDoiTuong = new List<string>();
            sv.MaDoiTuong = string.Empty;
            Assert.True(SinhVienBUS.Instance.CapNhatSinhVien(sv, out msg), msg);
            loaded = SinhVienBUS.Instance.GetByMSSV("TSV99008")!;
            Assert.Equal("KUT", loaded.MaDoiTuong);
            Assert.Equal(new[] { "KUT" }, loaded.DsDoiTuong);

            // A district-based object cannot be declared by hand outside a remote district
            sv.DsDoiTuong = new List<string> { "VSVX" };
            Assert.True(SinhVienBUS.Instance.CapNhatSinhVien(sv, out msg), msg);
            Assert.Equal("KUT", SinhVienBUS.Instance.GetByMSSV("TSV99008")!.MaDoiTuong);
        }
        finally
        {
            TestDbFixture.CleanupTestData();
        }
    }

    [Fact]
    public void TC09_SinhVienBUS_CrudAndForeignKeyDeleteProtection()
    {
        TestDbFixture.CleanupTestData();
        try
        {
            // Seeded student 24520501 has PHIEUDKMH -> delete must be blocked
            Assert.False(SinhVienBUS.Instance.XoaSinhVien("24520501", out var delSeedMsg));
            Assert.False(string.IsNullOrWhiteSpace(delSeedMsg));

            var sv = new SinhVienDTO
            {
                MSSV = "TSV99001",
                HoTen = "Nguyễn Kiểm Thử",
                NgaySinh = DateTime.Today.AddYears(-20),
                GioiTinh = "Nam",
                DiaChi = "KTX Khu A",
                MaHuyen = "BDG",
                MaDoiTuong = "KUT",
                MaNganh = "KTPM"
            };
            Assert.True(SinhVienBUS.Instance.ThemSinhVien(sv, out var addMsg), addMsg);

            var loaded = SinhVienBUS.Instance.GetByMSSV("TSV99001");
            Assert.NotNull(loaded);
            Assert.Equal("VSVX", loaded!.MaDoiTuong);

            Assert.True(SinhVienBUS.Instance.XoaSinhVien("TSV99001", out var delOkMsg), delOkMsg);
        }
        finally
        {
            TestDbFixture.CleanupTestData();
        }
    }

    [Theory]
    [InlineData(45, "LT", true, 3)]
    [InlineData(60, "TH", true, 2)]
    [InlineData(40, "LT", false, 0)]
    [InlineData(45, "TH", false, 0)]
    [InlineData(0, "LT", false, 0)]
    public void TC10_MonHocBUS_TinhSoTinChi_EnforcesQD2Divisibility(int soTiet, string loai, bool expectedOk, int expectedTc)
    {
        var ok = MonHocBUS.Instance.TinhSoTinChi(soTiet, loai, out var tc, out _);
        Assert.Equal(expectedOk, ok);
        if (expectedOk)
            Assert.Equal(expectedTc, tc);
    }

    [Fact]
    public void TC11_MonHocBUS_PreventsSelfPrerequisiteAndReferencedDelete()
    {
        TestDbFixture.CleanupTestData();
        try
        {
            Assert.False(MonHocBUS.Instance.XoaMonHoc("IT003", out _));

            var selfPre = new MonHocDTO
            {
                MaMonHoc = "TMH9901",
                TenMonHoc = "Môn Kiểm Thử",
                MaLoaiMon = "LT",
                SoTiet = 45,
                MaMonTienQuyet = "TMH9901"
            };
            Assert.False(MonHocBUS.Instance.ThemMonHoc(selfPre, out _));
        }
        finally
        {
            TestDbFixture.CleanupTestData();
        }
    }

    [Fact]
    public void TC12_ChuongTrinhHocAndMonHocMo_EnforcesQD3AndQD4Boundaries()
    {
        TestDbFixture.CleanupTestData();
        try
        {
            // Duplicate (MaNganh, MaMonHoc) in CTH -> rejected (QD3)
            var dupCth = new ChuongTrinhHocDTO { MaNganh = "KTPM", MaMonHoc = "IT003", HocKyCT = 3 };
            Assert.False(ChuongTrinhHocBUS.Instance.ThemMonVaoCTH(dupCth, out _));

            // Add temporary course + CTH item + test capacity bounds in MonHocMo (QD4)
            Assert.True(MonHocBUS.Instance.ThemMonHoc(new MonHocDTO
            {
                MaMonHoc = "TMH9902",
                TenMonHoc = "Chuyên đề Kiểm thử",
                MaLoaiMon = "LT",
                SoTiet = 30
            }, out var mhMsg), mhMsg);

            // Course in no curriculum -> cannot be opened (QD3)
            Assert.False(MonHocMoBUS.Instance.MoLopHocPhan(new DSMonHocMoDTO
            {
                MaHocKy = "HK1_2627",
                MaMonHoc = "TMH9902",
                SoLuongToiDa = 60
            }, out _));

            Assert.True(ChuongTrinhHocBUS.Instance.ThemMonVaoCTH(new ChuongTrinhHocDTO
            {
                MaNganh = "KTPM",
                MaMonHoc = "TMH9902",
                HocKyCT = 5,
                GhiChu = "Tự chọn"
            }, out var cthMsg), cthMsg);

            // Course now in CTH: capacity outside [15..80] -> rejected
            Assert.False(MonHocMoBUS.Instance.MoLopHocPhan(new DSMonHocMoDTO
            {
                MaHocKy = "HK1_2627",
                MaMonHoc = "TMH9902",
                SoLuongToiDa = 14
            }, out _));

            Assert.False(MonHocMoBUS.Instance.MoLopHocPhan(new DSMonHocMoDTO
            {
                MaHocKy = "HK1_2627",
                MaMonHoc = "TMH9902",
                SoLuongToiDa = 81
            }, out _));

            // Duplicate already open course in HK1_2627 -> rejected
            Assert.False(MonHocMoBUS.Instance.MoLopHocPhan(new DSMonHocMoDTO
            {
                MaHocKy = "HK1_2627",
                MaMonHoc = "IT003",
                SoLuongToiDa = 60
            }, out _));

            Assert.True(MonHocMoBUS.Instance.MoLopHocPhan(new DSMonHocMoDTO
            {
                MaHocKy = "HK1_2627",
                MaMonHoc = "TMH9902",
                SoLuongToiDa = 15,
                TrangThaiMo = true
            }, out var openMsg), openMsg);
        }
        finally
        {
            TestDbFixture.CleanupTestData();
        }
    }

    [Fact]
    public void TC13_ChuongTrinhHocBUS_RefusesRemovingCourseWithOpenClass()
    {
        TestDbFixture.CleanupTestData();
        try
        {
            Assert.True(MonHocBUS.Instance.ThemMonHoc(new MonHocDTO
            {
                MaMonHoc = "TMH9903",
                TenMonHoc = "Môn Đang Mở Lớp",
                MaLoaiMon = "LT",
                SoTiet = 30
            }, out var mhMsg), mhMsg);

            // In two curricula on purpose: the other one does not allow the removal
            foreach (var maNganh in new[] { "KTPM", "HTTT" })
                Assert.True(ChuongTrinhHocBUS.Instance.ThemMonVaoCTH(new ChuongTrinhHocDTO
                {
                    MaNganh = maNganh,
                    MaMonHoc = "TMH9903",
                    HocKyCT = 5
                }, out var cthMsg), cthMsg);

            Assert.True(MonHocMoBUS.Instance.MoLopHocPhan(new DSMonHocMoDTO
            {
                MaHocKy = "HK1_2627",
                MaMonHoc = "TMH9903",
                SoLuongToiDa = 15,
                TrangThaiMo = true
            }, out var openMsg), openMsg);

            var cth = ChuongTrinhHocBUS.Instance.GetList(maNganh: "KTPM").Single(x => x.MaMonHoc == "TMH9903");
            Assert.False(ChuongTrinhHocBUS.Instance.XoaMonKhoiCTH(cth.MaCTHoc, out _));
        }
        finally
        {
            TestDbFixture.CleanupTestData();
        }
    }
}
