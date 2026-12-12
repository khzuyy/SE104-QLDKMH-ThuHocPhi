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
        ViewData["Title"] = "Bảng điều khiển Tổng quan Học vụ";
        ViewData["ActiveScreen"] = "vTrangChu";
        ViewData["BreadcrumbGroup"] = "Tổng quan";
        ViewData["BreadcrumbTitle"] = "Bảng điều khiển";

        var maVaiTro = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var mssv = string.Equals(maVaiTro, "SINHVIEN", StringComparison.OrdinalIgnoreCase)
            ? User.FindFirstValue("MSSV")
            : null;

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
