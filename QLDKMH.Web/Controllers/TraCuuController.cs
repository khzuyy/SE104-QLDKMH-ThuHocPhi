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

        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var isSv = string.Equals(role, "SINHVIEN", StringComparison.OrdinalIgnoreCase);
        var onlyMssv = isSv ? (User.FindFirstValue("MSSV") ?? User.Identity?.Name ?? string.Empty) : null;

        var activeTab = !string.IsNullOrWhiteSpace(tab)
            ? tab.Trim().ToLowerInvariant()
            : (isSv ? "congno" : "sv");

        var vm = new TraCuuPageViewModel
        {
            LaSinhVien = isSv,
            ActiveTab = activeTab,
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

        return View("vTraCuu", vm);
    }
}
