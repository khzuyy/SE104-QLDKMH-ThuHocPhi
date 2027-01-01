using Microsoft.AspNetCore.Mvc;
using QLDKMH.BUS;
using QLDKMH.DTO;
using QLDKMH.Web.Filters;
using QLDKMH.Web.Models;

namespace QLDKMH.Web.Controllers;

public class MonHocMoController : Controller
{
    [RequireScreen("vMonHocMo")]
    public IActionResult Index(string? maHK = null, string? kw = null)
    {
        ViewData["Title"] = "Môn học mở";
        ViewData["ActiveScreen"] = "vMonHocMo";
        ViewData["BreadcrumbGroup"] = "Học vụ & Đào tạo";
        ViewData["BreadcrumbTitle"] = "Môn học mở";

        var hocKys = MonHocMoBUS.Instance.GetAllHocKy();
        var selectedHk = !string.IsNullOrWhiteSpace(maHK)
            ? maHK.Trim()
            : (hocKys.FirstOrDefault()?.MaHocKy ?? string.Empty);

        MonHocMoBUS.Instance.GetGioiHanSiSo(out var minSiSo, out var maxSiSo);

        var vm = new MonHocMoPageViewModel
        {
            MaHocKy = selectedHk,
            Keyword = kw ?? string.Empty,
            MinSiSo = minSiSo,
            MaxSiSo = maxSiSo,
            HocKys = hocKys,
            DanhSach = MonHocMoBUS.Instance.GetList(selectedHk, kw),
            MonHocs = MonHocMoBUS.Instance.GetMonHocCoTheMo()
        };

        return View("vMonHocMo", vm);
    }

    [RequireScreen("vMonHocMo")]
    public IActionResult XuatExcel(string maHK, string? kw = null)
        => File(MonHocMoBUS.Instance.XuatExcel(maHK, kw),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DanhSachMonHocMo_{maHK}_{DateTime.Now:yyyyMMdd}.xlsx");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vMonHocMo")]
    public IActionResult TaoHocKy([FromForm] HocKyDTO model)
    {
        var ok = MonHocMoBUS.Instance.TaoHocKy(model, out var msg);
        return Json(new { success = ok, message = msg });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vMonHocMo")]
    public IActionResult MoLop([FromForm] DSMonHocMoDTO model)
    {
        var ok = MonHocMoBUS.Instance.MoLopHocPhan(model, out var msg);
        return Json(new { success = ok, message = msg });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vMonHocMo")]
    public IActionResult CapNhatLop([FromForm] string maMonMo, [FromForm] int soLuongToiDa, [FromForm] bool trangThaiMo)
    {
        var ok = MonHocMoBUS.Instance.CapNhatLopMo(maMonMo, soLuongToiDa, trangThaiMo, out var msg);
        return Json(new { success = ok, message = msg });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vMonHocMo")]
    public IActionResult XoaLop([FromForm] string maMonMo)
    {
        var ok = MonHocMoBUS.Instance.XoaLopMo(maMonMo, out var msg);
        return Json(new { success = ok, message = msg });
    }
}
