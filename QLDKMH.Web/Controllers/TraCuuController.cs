using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using QLDKMH.BUS;
using QLDKMH.Web.Filters;
using QLDKMH.Web.Models;

namespace QLDKMH.Web.Controllers;

public class TraCuuController : Controller
{
    [RequireScreen("vTraCuu")]
    public IActionResult Index(string? tab = null, string? kw = null, string? maNganh = null, string? maHK = null, string? maKhoa = null)
    {
        ViewData["Title"] = "Tra cứu";
        ViewData["ActiveScreen"] = "vTraCuu";
        ViewData["BreadcrumbGroup"] = "Tra cứu & Quản trị";
        ViewData["BreadcrumbTitle"] = "Tra cứu";

        var vm = LayKetQua(kw, maNganh, maHK, maKhoa);
        vm.ActiveTab = !string.IsNullOrWhiteSpace(tab)
            ? tab.Trim().ToLowerInvariant()
            : (vm.LaSinhVien ? "congno" : "sv");

        return View("vTraCuu", vm);
    }

    // Excel of the tab being viewed, with the same filters (a student only gets their own rows).
    [RequireScreen("vTraCuu")]
    public IActionResult XuatExcel(string? tab = null, string? kw = null, string? maNganh = null, string? maHK = null, string? maKhoa = null)
    {
        var vm = LayKetQua(kw, maNganh, maHK, maKhoa);
        var (ten, tieuDe, dong) = (tab ?? (vm.LaSinhVien ? "congno" : "sv")).ToLowerInvariant() switch
        {
            "cth" => ("Chuong trinh hoc",
                new[] { "Ngành học", "Học kỳ", "Mã môn", "Tên môn học", "Loại", "Tín chỉ" },
                vm.KetQuaCTH.Select(c => new object?[] { c.TenNganh, c.HocKyCT, c.MaMonHoc, c.TenMonHoc, c.TenLoaiMon, c.SoTinChi })),
            "dkhp" => ("Phieu dang ky",
                new[] { "Số phiếu", "MSSV", "Họ tên", "Học kỳ", "Năm học", "Ngày lập", "Tổng TC", "Học phí gốc", "Phải đóng" },
                vm.KetQuaPhieuDK.Select(p => new object?[] { p.SoPhieuDK, p.MSSV, p.HoTen, p.TenHocKy, p.NamHoc, p.NgayLap, p.TongSoTinChi, p.TongHocPhiGoc, p.TongTienPhaiDong })),
            "congno" => ("Cong no",
                new[] { "Số phiếu", "MSSV", "Họ tên", "Học kỳ", "Năm học", "Phải đóng", "Đã đóng", "Còn lại" },
                vm.KetQuaCongNo.Select(p => new object?[] { p.SoPhieuDK, p.MSSV, p.HoTen, p.TenHocKy, p.NamHoc, p.TongTienPhaiDong, p.SoTienDaDong, p.SoTienConLai })),
            "bienlai" => ("Bien lai",
                new[] { "Số phiếu thu", "Số phiếu ĐK", "MSSV", "Họ tên", "Học kỳ", "Ngày thu", "Hình thức", "Số tiền" },
                vm.KetQuaBienLai.Select(b => new object?[] { b.SoPhieuThu, b.SoPhieuDK, b.MSSV, b.HoTen, b.TenHocKy, b.NgayThu, b.HinhThucThanhToan, b.SoTienThu })),
            _ => ("Sinh vien",
                new[] { "MSSV", "Họ tên", "Ngày sinh", "Huyện", "Tỉnh", "Khoa", "Ngành", "Đối tượng", "Giảm (%)" },
                vm.KetQuaSinhVien.Select(s => new object?[] { s.MSSV, s.HoTen, s.NgaySinh, s.TenHuyen, s.TenTinh, s.TenKhoa, s.TenNganh, s.TenDoiTuong, s.TiLeGiamHocPhi * 100m }))
        };

        return File(ExcelBUS.Xuat(ten, tieuDe, dong),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"TraCuu_{DateTime.Now:yyyyMMdd}.xlsx");
    }

    private TraCuuPageViewModel LayKetQua(string? kw, string? maNganh, string? maHK, string? maKhoa)
    {
        var isSv = string.Equals(User.FindFirstValue(ClaimTypes.Role), "SINHVIEN", StringComparison.OrdinalIgnoreCase);
        var onlyMssv = isSv ? (User.FindFirstValue("MSSV") ?? User.Identity?.Name ?? string.Empty) : null;

        var vm = new TraCuuPageViewModel
        {
            LaSinhVien = isSv,
            Keyword = kw ?? string.Empty,
            MaNganh = maNganh ?? string.Empty,
            MaHocKy = maHK ?? string.Empty,
            MaKhoa = maKhoa ?? string.Empty,
            Khoas = SinhVienBUS.Instance.GetAllKhoa(),
            Nganhs = SinhVienBUS.Instance.GetAllNganh(),
            HocKys = MonHocMoBUS.Instance.GetAllHocKy(),
            KetQuaSinhVien = TraCuuBUS.Instance.TraCuuSinhVien(kw, maNganh, onlyMssv, maKhoa),
            KetQuaCTH = TraCuuBUS.Instance.TraCuuChuongTrinhHoc(kw, maNganh, maKhoa),
            KetQuaPhieuDK = TraCuuBUS.Instance.TraCuuPhieuDKHP(kw, maHK, onlyMssv),
            KetQuaCongNo = TraCuuBUS.Instance.TraCuuCongNo(kw, maHK, onlyMssv),
            KetQuaBienLai = TraCuuBUS.Instance.TraCuuBienLai(kw, maHK, onlyMssv)
        };

        // Faculty and major also narrow the slip, debt and receipt tabs.
        if (!string.IsNullOrWhiteSpace(maKhoa) || !string.IsNullOrWhiteSpace(maNganh))
        {
            var mssvs = TraCuuBUS.Instance.TraCuuSinhVien(null, maNganh, onlyMssv, maKhoa).Select(s => s.MSSV).ToHashSet();
            vm.KetQuaPhieuDK = vm.KetQuaPhieuDK.Where(p => mssvs.Contains(p.MSSV)).ToList();
            vm.KetQuaCongNo = vm.KetQuaCongNo.Where(p => mssvs.Contains(p.MSSV)).ToList();
            vm.KetQuaBienLai = vm.KetQuaBienLai.Where(b => mssvs.Contains(b.MSSV ?? string.Empty)).ToList();
        }

        return vm;
    }
}
