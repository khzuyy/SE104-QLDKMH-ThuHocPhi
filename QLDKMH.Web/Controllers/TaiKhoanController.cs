using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLDKMH.BUS;
using QLDKMH.Web.Filters;
using QLDKMH.Web.Models;

namespace QLDKMH.Web.Controllers;

public class TaiKhoanController : ModuleBaseController
{
    [HttpGet]
    [AllowAnonymous]
    public IActionResult DangNhap(string? returnUrl = null)
    {
        if (User.Identity is { IsAuthenticated: true })
            return RedirectToAction("Index", "Home");

        ViewData["Title"] = "Đăng nhập hệ thống";
        return View("vDangNhap", new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangNhap(LoginViewModel model)
    {
        ViewData["Title"] = "Đăng nhập hệ thống";
        if (!ModelState.IsValid)
            return View("vDangNhap", model);

        var tk = TaiKhoanBUS.Instance.KiemTraDangNhap(model.TenDangNhap, model.MatKhau, out var error);
        if (tk == null)
        {
            ModelState.AddModelError(string.Empty, error);
            return View("vDangNhap", model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, tk.TenDangNhap),
            new(ClaimTypes.Name, tk.TenDangNhap),
            new("HoTen", tk.HoTen),
            new(ClaimTypes.Role, tk.MaVaiTro),
            new("TenVaiTro", tk.TenVaiTro ?? tk.MaVaiTro)
        };
        if (!string.IsNullOrWhiteSpace(tk.MSSV))
            claims.Add(new Claim("MSSV", tk.MSSV));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        var authProps = new AuthenticationProperties
        {
            IsPersistent = model.GhiNhoDangNhap
        };
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProps);

        var screens = TaiKhoanBUS.Instance.KiemTraPhanQuyen(tk.MaVaiTro);
        HttpContext.Session.SetString("AllowedScreens", string.Join(",", screens));

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangXuat()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(DangNhap));
    }

    [HttpGet]
    [RequireScreen("vDoiMatKhau")]
    public IActionResult DoiMatKhau()
    {
        ViewData["Title"] = "Đổi mật khẩu tài khoản (UC00)";
        ViewData["ActiveScreen"] = "vDoiMatKhau";
        ViewData["BreadcrumbGroup"] = "Tài khoản";
        ViewData["BreadcrumbTitle"] = "Đổi mật khẩu";
        return View("vDoiMatKhau", new ChangePasswordViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vDoiMatKhau")]
    public async Task<IActionResult> DoiMatKhau(ChangePasswordViewModel model)
    {
        ViewData["Title"] = "Đổi mật khẩu tài khoản (UC00)";
        ViewData["ActiveScreen"] = "vDoiMatKhau";
        ViewData["BreadcrumbGroup"] = "Tài khoản";
        ViewData["BreadcrumbTitle"] = "Đổi mật khẩu";

        if (!ModelState.IsValid)
            return View("vDoiMatKhau", model);

        var username = User.Identity?.Name ?? string.Empty;
        if (!TaiKhoanBUS.Instance.DoiMatKhau(username, model.MatKhauCu, model.MatKhauMoi, out var error))
        {
            ModelState.AddModelError(string.Empty, error);
            return View("vDoiMatKhau", model);
        }

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear();
        TempData["SuccessMessage"] = "Đổi mật khẩu thành công. Vui lòng đăng nhập lại với mật khẩu mới.";
        return RedirectToAction(nameof(DangNhap));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult TuChoiTruyCap(string? screen = null)
    {
        ViewData["Title"] = "Không có quyền truy cập";
        ViewData["BreadcrumbGroup"] = "Hệ thống";
        ViewData["BreadcrumbTitle"] = "Từ chối truy cập";
        ViewData["DeniedScreen"] = screen;
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View("~/Views/Shared/vTuChoiTruyCap.cshtml");
    }

    [HttpGet]
    [RequireScreen("vQuanLyTaiKhoan")]
    public IActionResult QuanLyTaiKhoan()
        => RenderModulePlaceholder(
            "vQuanLyTaiKhoan",
            "Quản lý Tài khoản & Phân quyền (RBAC)",
            "UC09",
            "PHANQUYEN, PHANQUYENMANHINH, TAIKHOAN",
            "Quản trị tài khoản người dùng và cấu hình ma trận phân quyền màn hình theo vai trò (ADMIN, DAOTAO, TAIVU, SINHVIEN).",
            "Tra cứu & Quản trị");
}
