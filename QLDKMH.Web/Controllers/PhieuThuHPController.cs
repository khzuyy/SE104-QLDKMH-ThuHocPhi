using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using QLDKMH.BUS;
using QLDKMH.Web.Filters;
using QLDKMH.Web.Models;

namespace QLDKMH.Web.Controllers;

public class PhieuThuHPController : Controller
{
    [RequireScreen("vPhieuThuHocPhi")]
    public IActionResult Index(string? maHK = null, string? kw = null, string? mssv = null, string? soPhieuDK = null)
    {
        ViewData["Title"] = "Thu học phí";
        ViewData["ActiveScreen"] = "vPhieuThuHocPhi";
        ViewData["BreadcrumbGroup"] = "Đăng ký & Học phí";
        ViewData["BreadcrumbTitle"] = "Thu học phí";

        var hocKys = MonHocMoBUS.Instance.GetAllHocKy();
        var selectedHk = !string.IsNullOrWhiteSpace(maHK)
            ? maHK.Trim()
            : (hocKys.FirstOrDefault()?.MaHocKy ?? string.Empty);

        var listCongNo = PhieuThuHPBUS.Instance.GetCongNoList(selectedHk, kw);

        QLDKMH.DTO.PhieuDKMHDTO? selectedPhieu = null;
        if (!string.IsNullOrWhiteSpace(soPhieuDK))
            selectedPhieu = PhieuThuHPBUS.Instance.GetPhieuDKBySoPhieu(soPhieuDK.Trim());
        else if (!string.IsNullOrWhiteSpace(mssv))
            selectedPhieu = listCongNo.FirstOrDefault(x => string.Equals(x.MSSV, mssv.Trim(), StringComparison.OrdinalIgnoreCase))
                ?? PhieuDKMHBUS.Instance.GetByMSSVAndHocKy(mssv.Trim(), selectedHk);
        else
            selectedPhieu = listCongNo.FirstOrDefault();

        var lichSu = selectedPhieu != null
            ? PhieuThuHPBUS.Instance.GetLichSuByPhieuDK(selectedPhieu.SoPhieuDK)
            : new List<QLDKMH.DTO.PhieuThuHPDTO>();

        var vm = new PhieuThuHPPageViewModel
        {
            SelectedMaHocKy = selectedHk,
            Keyword = kw ?? string.Empty,
            SelectedSoPhieuDK = selectedPhieu?.SoPhieuDK ?? string.Empty,
            HocKys = hocKys,
            DanhSachCongNo = listCongNo,
            PhieuDangChon = selectedPhieu,
            LichSuThu = lichSu
        };

        return View("vPhieuThuHocPhi", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vPhieuThuHocPhi")]
    public IActionResult LapPhieuThu(
        [FromForm] string soPhieuDK,
        [FromForm] string soTienThu,
        [FromForm] string hinhThucThanhToan,
        [FromForm] bool xacNhanDacCach = false,
        [FromForm] string? lyDoDacCach = null)
    {
        // Whole dong, digits only: vi-VN binding would read "100.5" as 1005, invariant parsing "1.000" as 1.
        decimal.TryParse(soTienThu, NumberStyles.None, CultureInfo.InvariantCulture, out var soTien);

        var nguoiThu = User.FindFirstValue("HoTen") ?? User.Identity?.Name ?? "Nhân viên Tài vụ";
        var ok = PhieuThuHPBUS.Instance.LapPhieuThu(
            soPhieuDK,
            soTien,
            hinhThucThanhToan,
            nguoiThu,
            xacNhanDacCach,
            out var requireOverride,
            out var receipt,
            out var msg,
            lyDoDacCach,
            User.IsInRole("ADMIN"));

        return Json(new
        {
            success = ok,
            requireOverride,
            message = msg,
            receipt
        });
    }
}
