using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using QLDKMH.BUS;
using QLDKMH.DTO;
using QLDKMH.Web.Filters;
using QLDKMH.Web.Models;

namespace QLDKMH.Web.Controllers;

public class DanhMucController : Controller
{
    [RequireScreen("vDanhMuc")]
    public IActionResult Index(string? loai = null)
    {
        ViewData["Title"] = "Danh mục";
        ViewData["ActiveScreen"] = "vDanhMuc";
        ViewData["BreadcrumbGroup"] = "Học vụ & Đào tạo";
        ViewData["BreadcrumbTitle"] = "Danh mục";

        var dm = DanhMucDTO.Tim(loai) ?? DanhMucDTO.TatCa[0];
        var vm = new DanhMucPageViewModel
        {
            DanhMuc = dm,
            DuLieu = DanhMucBUS.Instance.GetAll(dm),
            ThamChieu = dm.Cot.Where(c => c.ThamChieu != null).ToDictionary(c => c.Cot, c =>
                DanhMucBUS.Instance.GetAll(DanhMucDTO.Tim(c.ThamChieu)!).Rows.Cast<System.Data.DataRow>()
                    .ToDictionary(r => (string)r[0], r => (string)r[1])),
            DuocSua = DuocSua(dm)
        };

        return View("vDanhMuc", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vDanhMuc")]
    public IActionResult Luu([FromForm] string loai, [FromForm] bool isEdit, IFormCollection form)
    {
        var dm = DanhMucDTO.Tim(loai);
        if (dm == null || !DuocSua(dm))
            return Json(new { success = false, message = "Bạn không có quyền thay đổi danh mục này." });

        var values = dm.Cot.ToDictionary(c => c.Cot, c => form[c.Cot].ToString());
        var ok = DanhMucBUS.Instance.Luu(dm, values, isEdit, out var msg);
        return Json(new { success = ok, message = msg });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vDanhMuc")]
    public IActionResult Xoa([FromForm] string loai, [FromForm] string ma)
    {
        var dm = DanhMucDTO.Tim(loai);
        if (dm == null || !DuocSua(dm))
            return Json(new { success = false, message = "Bạn không có quyền thay đổi danh mục này." });

        var ok = DanhMucBUS.Instance.Xoa(dm, ma, out var msg);
        return Json(new { success = ok, message = msg });
    }

    private bool DuocSua(DanhMucDTO dm)
        => !dm.LaQuyDinh || TaiKhoanBUS.Instance.KiemTraPhanQuyen(User.FindFirstValue(ClaimTypes.Role) ?? string.Empty)
            .Contains("vQuanLyThamSo", StringComparer.OrdinalIgnoreCase);
}
