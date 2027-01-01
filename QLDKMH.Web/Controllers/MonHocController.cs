using Microsoft.AspNetCore.Mvc;
using QLDKMH.BUS;
using QLDKMH.DTO;
using QLDKMH.Web.Filters;
using QLDKMH.Web.Models;

namespace QLDKMH.Web.Controllers;

public class MonHocController : Controller
{
    [RequireScreen("vDanhSachMonHoc")]
    public IActionResult Index(string? kw = null, string? maLoaiMon = null)
    {
        ViewData["Title"] = "Danh mục môn học";
        ViewData["ActiveScreen"] = "vDanhSachMonHoc";
        ViewData["BreadcrumbGroup"] = "Học vụ & Đào tạo";
        ViewData["BreadcrumbTitle"] = "Danh mục môn học";

        var vm = new MonHocPageViewModel
        {
            Keyword = kw ?? string.Empty,
            MaLoaiMon = maLoaiMon ?? string.Empty,
            DanhSach = MonHocBUS.Instance.GetList(kw, maLoaiMon),
            TatCaMonHoc = MonHocBUS.Instance.GetList(),
            LoaiMons = MonHocBUS.Instance.GetAllLoaiMon()
        };

        return View("vDanhSachMonHoc", vm);
    }

    [RequireScreen("vDanhSachMonHoc")]
    public IActionResult XuatExcel(string? kw = null, string? maLoaiMon = null)
        => File(MonHocBUS.Instance.XuatExcel(kw, maLoaiMon),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DanhSachMonHoc_{DateTime.Now:yyyyMMdd}.xlsx");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vDanhSachMonHoc")]
    public IActionResult LuuMonHoc([FromForm] MonHocDTO model, [FromForm] bool isEdit = false)
    {
        if (model == null)
            return Json(new { success = false, message = "Dữ liệu môn học không hợp lệ." });

        var ok = isEdit
            ? MonHocBUS.Instance.CapNhatMonHoc(model, out var msg)
            : MonHocBUS.Instance.ThemMonHoc(model, out msg);

        return Json(new { success = ok, message = msg });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vDanhSachMonHoc")]
    public IActionResult XoaMonHoc([FromForm] string maMonHoc)
    {
        var ok = MonHocBUS.Instance.XoaMonHoc(maMonHoc, out var msg);
        return Json(new { success = ok, message = msg });
    }
}
