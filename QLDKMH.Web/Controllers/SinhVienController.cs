using Microsoft.AspNetCore.Mvc;
using QLDKMH.BUS;
using QLDKMH.DTO;
using QLDKMH.Web.Filters;
using QLDKMH.Web.Models;

namespace QLDKMH.Web.Controllers;

public class SinhVienController : Controller
{
    [RequireScreen("vHoSoSinhVien")]
    public IActionResult Index(string? kw = null, string? maNganh = null, string? maDoiTuong = null, int page = 1, string? maKhoa = null)
    {
        ViewData["Title"] = "Hồ sơ sinh viên";
        ViewData["ActiveScreen"] = "vHoSoSinhVien";
        ViewData["BreadcrumbGroup"] = "Học vụ & Đào tạo";
        ViewData["BreadcrumbTitle"] = "Hồ sơ sinh viên";

        SinhVienBUS.Instance.GetGioiHanTuoi(out var minTuoi, out var maxTuoi);

        page = Math.Max(1, page);
        var danhSach = SinhVienBUS.Instance.GetPage(kw, maNganh, maDoiTuong, maKhoa, page, out var total);
        if (danhSach.Count == 0 && page > 1) // e.g. the last row of the last page was deleted
            return RedirectToAction(nameof(Index), new { kw, maNganh, maDoiTuong, maKhoa });

        var vm = new SinhVienPageViewModel
        {
            Keyword = kw ?? string.Empty,
            MaNganh = maNganh ?? string.Empty,
            MaDoiTuong = maDoiTuong ?? string.Empty,
            MinTuoi = minTuoi,
            MaxTuoi = maxTuoi,
            DanhSach = danhSach,
            Trang = page,
            MaKhoa = maKhoa ?? string.Empty,
            TongSo = total,
            Tinhs = SinhVienBUS.Instance.GetAllTinh(),
            Huyens = SinhVienBUS.Instance.GetAllHuyen(),
            Khoas = SinhVienBUS.Instance.GetAllKhoa(),
            Nganhs = SinhVienBUS.Instance.GetAllNganh(),
            DoiTuongs = SinhVienBUS.Instance.GetAllDoiTuong()
        };

        return View("vHoSoSinhVien", vm);
    }

    [RequireScreen("vHoSoSinhVien")]
    public IActionResult XuatExcel(string? kw = null, string? maNganh = null, string? maDoiTuong = null, string? maKhoa = null)
        => File(SinhVienBUS.Instance.XuatExcel(kw, maNganh, maDoiTuong, maKhoa),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DanhSachSinhVien_{DateTime.Now:yyyyMMdd}.xlsx");

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vHoSoSinhVien")]
    public IActionResult LuuHoSo([FromForm] SinhVienDTO model, [FromForm] bool isEdit = false)
    {
        if (model == null)
            return Json(new { success = false, message = "Dữ liệu gửi lên không hợp lệ." });

        var ok = isEdit
            ? SinhVienBUS.Instance.CapNhatSinhVien(model, out var msg)
            : SinhVienBUS.Instance.ThemSinhVien(model, out msg);

        return Json(new { success = ok, message = msg });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vHoSoSinhVien")]
    public IActionResult XoaHoSo([FromForm] string mssv)
    {
        var ok = SinhVienBUS.Instance.XoaSinhVien(mssv, out var msg);
        return Json(new { success = ok, message = msg });
    }
}
