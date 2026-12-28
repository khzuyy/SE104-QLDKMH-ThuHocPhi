using Microsoft.AspNetCore.Mvc;
using QLDKMH.BUS;
using QLDKMH.DTO;
using QLDKMH.Web.Filters;
using QLDKMH.Web.Models;

namespace QLDKMH.Web.Controllers;

public class ChuongTrinhHocController : Controller
{
    [RequireScreen("vChuongTrinhHoc")]
    public IActionResult Index(string? maKhoa = null, string? maNganh = null, byte? hocKy = null, string? kw = null)
    {
        ViewData["Title"] = "Chương trình học";
        ViewData["ActiveScreen"] = "vChuongTrinhHoc";
        ViewData["BreadcrumbGroup"] = "Học vụ & Đào tạo";
        ViewData["BreadcrumbTitle"] = "Chương trình học";

        var vm = new ChuongTrinhHocPageViewModel
        {
            MaKhoa = maKhoa ?? string.Empty,
            MaNganh = maNganh ?? string.Empty,
            HocKyCT = hocKy,
            Keyword = kw ?? string.Empty,
            DanhSach = ChuongTrinhHocBUS.Instance.GetList(maKhoa, maNganh, hocKy, kw),
            Khoas = SinhVienBUS.Instance.GetAllKhoa(),
            Nganhs = SinhVienBUS.Instance.GetAllNganh(),
            MonHocs = MonHocBUS.Instance.GetList(),
            KhungIn = string.IsNullOrWhiteSpace(maNganh) ? new() : ChuongTrinhHocBUS.Instance.GetList(maNganh: maNganh)
        };

        return View("vChuongTrinhHoc", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vChuongTrinhHoc")]
    public IActionResult ThemMon([FromForm] ChuongTrinhHocDTO model)
    {
        var ok = ChuongTrinhHocBUS.Instance.ThemMonVaoCTH(model, out var msg);
        return Json(new { success = ok, message = msg });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vChuongTrinhHoc")]
    public IActionResult CapNhat([FromForm] int maCTHoc, [FromForm] byte hocKyCT, [FromForm] string? ghiChu)
    {
        var ok = ChuongTrinhHocBUS.Instance.CapNhatCTH(maCTHoc, hocKyCT, ghiChu, out var msg);
        return Json(new { success = ok, message = msg });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vChuongTrinhHoc")]
    public IActionResult XoaMon([FromForm] int maCTHoc)
    {
        var ok = ChuongTrinhHocBUS.Instance.XoaMonKhoiCTH(maCTHoc, out var msg);
        return Json(new { success = ok, message = msg });
    }
}
