using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLDKMH.BUS;
using QLDKMH.Web.Filters;
using QLDKMH.Web.Models;

namespace QLDKMH.Web.Controllers;

public class HomeController : Controller
{
    [RequireScreen("vTrangChu")]
    public IActionResult Index()
    {
        var maVaiTro = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var isSv = string.Equals(maVaiTro, "SINHVIEN", StringComparison.OrdinalIgnoreCase);

        ViewData["Title"] = isSv ? "Tổng quan học tập" : "Tổng quan học vụ";
        ViewData["ActiveScreen"] = "vTrangChu";
        ViewData["BreadcrumbGroup"] = "Trang chủ";
        ViewData["BreadcrumbTitle"] = "Tổng quan";

        var mssv = isSv ? User.FindFirstValue("MSSV") : null;
        var kpi = BaoCaoBUS.Instance.GetDashboardKpi(mssv);
        return View("vTrangChu", kpi);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
