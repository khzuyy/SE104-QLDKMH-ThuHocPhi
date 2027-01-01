using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using QLDKMH.BUS;
using QLDKMH.Web.Filters;
using QLDKMH.Web.Models;

namespace QLDKMH.Web.Controllers;

public class PhieuDKMHController : Controller
{
    [RequireScreen("vPhieuDKHP")]
    public IActionResult Index(string? mssv = null, string? maHK = null)
    {
        ViewData["Title"] = "Đăng ký học phần";
        ViewData["ActiveScreen"] = "vPhieuDKHP";
        ViewData["BreadcrumbGroup"] = "Đăng ký & Học phí";
        ViewData["BreadcrumbTitle"] = "Đăng ký học phần";

        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var isSv = string.Equals(role, "SINHVIEN", StringComparison.OrdinalIgnoreCase);

        var hocKys = MonHocMoBUS.Instance.GetAllHocKy();
        var selectedHk = !string.IsNullOrWhiteSpace(maHK)
            ? maHK.Trim()
            : (hocKys.FirstOrDefault()?.MaHocKy ?? string.Empty);

        var allStudents = isSv ? new List<QLDKMH.DTO.SinhVienDTO>() : SinhVienBUS.Instance.GetList();
        var targetMssv = isSv
            ? (User.FindFirstValue("MSSV") ?? User.Identity?.Name ?? string.Empty)
            : (!string.IsNullOrWhiteSpace(mssv) ? mssv.Trim() : (allStudents.FirstOrDefault()?.MSSV ?? string.Empty));

        var sv = string.IsNullOrWhiteSpace(targetMssv) ? null : SinhVienBUS.Instance.GetByMSSV(targetMssv);
        var hk = string.IsNullOrWhiteSpace(selectedHk) ? null : MonHocMoBUS.Instance.GetHocKyById(selectedHk);
        var phieu = (sv != null && hk != null) ? PhieuDKMHBUS.Instance.GetByMSSVAndHocKy(sv.MSSV, hk.MaHocKy) : null;
        var monMos = hk != null
            ? MonHocMoBUS.Instance.GetList(hk.MaHocKy, null, null, sv?.MaNganh)
            : new List<QLDKMH.DTO.DSMonHocMoDTO>();

        PhieuDKMHBUS.Instance.GetQuyDinhDangKy(out var minTc, out var maxTc, out var choNgoaiCth, out var soNgayHuy);

        var vm = new PhieuDKMHPageViewModel
        {
            LaSinhVien = isSv,
            SelectedMSSV = sv?.MSSV ?? targetMssv,
            SelectedMaHocKy = selectedHk,
            SinhVien = sv,
            HocKy = hk,
            PhieuHienTai = phieu,
            MonDaDangKyKyTruoc = (sv != null && hk != null)
                ? PhieuDKMHBUS.Instance.GetMonHocDaDangKyKyTruoc(sv.MSSV, hk.MaHocKy)
                : new HashSet<string>(),
            MinTC = minTc,
            MaxTC = maxTc,
            LoaiMons = MonHocBUS.Instance.GetAllLoaiMon(),
            ChoPhepNgoaiCTH = choNgoaiCth,
            SoNgayChoPhepHuy = soNgayHuy,
            SinhViens = allStudents,
            HocKys = hocKys,
            MonHocMos = monMos
        };

        return View("vPhieuDKHP", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vPhieuDKHP")]
    public IActionResult LuuPhieu([FromForm] string mssv, [FromForm] string maHocKy, [FromForm] List<string>? maMonMos)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var isSv = string.Equals(role, "SINHVIEN", StringComparison.OrdinalIgnoreCase);

        if (isSv)
        {
            mssv = User.FindFirstValue("MSSV") ?? User.Identity?.Name ?? string.Empty;
        }

        var ok = PhieuDKMHBUS.Instance.LuuPhieuDKMH(
            mssv,
            maHocKy,
            maMonMos ?? new List<string>(),
            isSv,
            out var saved,
            out var msg);

        return Json(new
        {
            success = ok,
            message = msg,
            soPhieuDK = saved?.SoPhieuDK
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vPhieuDKHP")]
    public IActionResult HuyPhieu([FromForm] string mssv, [FromForm] string maHocKy)
    {
        var isSv = string.Equals(User.FindFirstValue(ClaimTypes.Role), "SINHVIEN", StringComparison.OrdinalIgnoreCase);
        if (isSv)
            mssv = User.FindFirstValue("MSSV") ?? User.Identity?.Name ?? string.Empty;

        var ok = PhieuDKMHBUS.Instance.HuyPhieuDKMH(mssv, maHocKy, isSv, out var msg);
        return Json(new { success = ok, message = msg });
    }
}
