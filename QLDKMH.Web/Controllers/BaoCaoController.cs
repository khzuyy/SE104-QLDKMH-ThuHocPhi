using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using QLDKMH.BUS;
using QLDKMH.Web.Filters;
using QLDKMH.Web.Models;

namespace QLDKMH.Web.Controllers;

public class BaoCaoController : Controller
{
    [RequireScreen("vBaoCaoChuaDongHP")]
    public IActionResult Index(string? maHK = null, string? maKhoa = null)
    {
        ViewData["Title"] = "Báo cáo công nợ";
        ViewData["ActiveScreen"] = "vBaoCaoChuaDongHP";
        ViewData["BreadcrumbGroup"] = "Tra cứu & Quản trị";
        ViewData["BreadcrumbTitle"] = "Báo cáo công nợ";

        var hocKys = MonHocMoBUS.Instance.GetAllHocKy();
        var selectedHk = !string.IsNullOrWhiteSpace(maHK)
            ? maHK.Trim()
            : (hocKys.FirstOrDefault()?.MaHocKy ?? string.Empty);

        var vm = new BaoCaoPageViewModel
        {
            SelectedMaHocKy = selectedHk,
            HocKy = string.IsNullOrWhiteSpace(selectedHk) ? null : MonHocMoBUS.Instance.GetHocKyById(selectedHk),
            HocKys = hocKys,
            DanhSachNo = BaoCaoBUS.Instance.GetDanhSachSinhVienNo(selectedHk, maKhoa),
            MaKhoa = maKhoa ?? string.Empty,
            Khoas = SinhVienBUS.Instance.GetAllKhoa(),
            LichSuBaoCao = BaoCaoBUS.Instance.GetLichSuBaoCao(selectedHk)
        };

        return View("vBaoCaoChuaDongHP", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vBaoCaoChuaDongHP")]
    public IActionResult ChotSo([FromForm] string maHocKy)
    {
        var nguoiLap = User.FindFirstValue("HoTen") ?? User.Identity?.Name ?? "Nhân viên Tài vụ";
        var ok = BaoCaoBUS.Instance.ChotSoBaoCao(maHocKy, nguoiLap, out var created, out var msg);
        return Json(new
        {
            success = ok,
            message = msg,
            maBaoCao = created?.MaBaoCao
        });
    }

    [HttpGet]
    [RequireScreen("vBaoCaoChuaDongHP")]
    public IActionResult ChiTietBaoCao(string maBaoCao)
    {
        var bc = BaoCaoBUS.Instance.GetBaoCaoById(maBaoCao);
        if (bc == null)
            return Json(new { success = false, message = "Không tìm thấy đợt báo cáo." });
        return Json(new { success = true, data = bc });
    }

    [HttpGet]
    [RequireScreen("vBaoCaoChuaDongHP")]
    public IActionResult XuatExcel(string maHK, string? maKhoa = null)
        => File(BaoCaoBUS.Instance.XuatExcelBaoCao(maHK, maKhoa),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"BaoCaoCongNo_{maHK}_{DateTime.Now:yyyyMMdd}.xlsx");

    [HttpGet]
    [RequireScreen("vBaoCaoChuaDongHP")]
    public IActionResult XuatCsv(string maHK, string? maKhoa = null)
    {
        var bytes = BaoCaoBUS.Instance.XuatCsvBaoCao(maHK, maKhoa);
        var fileName = $"BaoCaoCongNo_{maHK}_{DateTime.Now:yyyyMMdd}.csv";
        return File(bytes, "text/csv; charset=utf-8", fileName);
    }
}
