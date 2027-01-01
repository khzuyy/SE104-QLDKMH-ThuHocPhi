using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLDKMH.BUS;
using QLDKMH.DTO;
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

        ViewData["Title"] = "Đăng nhập";
        return View("vDangNhap", new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DangNhap(LoginViewModel model)
    {
        ViewData["Title"] = "Đăng nhập";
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
        ViewData["Title"] = "Đổi mật khẩu";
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
        ViewData["Title"] = "Đổi mật khẩu";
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
        TempData["SuccessMessage"] = "Đổi mật khẩu thành công. Vui lòng đăng nhập lại.";
        return RedirectToAction(nameof(DangNhap));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult TuChoiTruyCap(string? screen = null)
    {
        ViewData["Title"] = "Không có quyền truy cập";
        ViewData["BreadcrumbGroup"] = "Hệ thống";
        ViewData["BreadcrumbTitle"] = "Không có quyền truy cập";
        ViewData["DeniedScreen"] = screen;
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View("~/Views/Shared/vTuChoiTruyCap.cshtml");
    }

    [HttpGet]
    [RequireScreen("vQuanLyTaiKhoan")]
    public IActionResult QuanLyTaiKhoan(string? kw = null, string? maVaiTro = null)
    {
        ViewData["Title"] = "Quản lý tài khoản";
        ViewData["ActiveScreen"] = "vQuanLyTaiKhoan";
        ViewData["BreadcrumbGroup"] = "Tra cứu & Quản trị";
        ViewData["BreadcrumbTitle"] = "Quản lý tài khoản";

        var allAccounts = TaiKhoanBUS.Instance.GetAllTaiKhoan();
        var filtered = allAccounts.Where(tk =>
            (string.IsNullOrWhiteSpace(kw) ||
             tk.TenDangNhap.Contains(kw.Trim(), StringComparison.OrdinalIgnoreCase) ||
             tk.HoTen.Contains(kw.Trim(), StringComparison.OrdinalIgnoreCase) ||
             (tk.MSSV != null && tk.MSSV.Contains(kw.Trim(), StringComparison.OrdinalIgnoreCase))) &&
            (string.IsNullOrWhiteSpace(maVaiTro) ||
             string.Equals(tk.MaVaiTro, maVaiTro.Trim(), StringComparison.OrdinalIgnoreCase))
        ).ToList();

        var roles = TaiKhoanBUS.Instance.GetAllVaiTro();
        var matrix = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var r in roles)
            matrix[r.MaVaiTro] = TaiKhoanBUS.Instance.KiemTraPhanQuyen(r.MaVaiTro);

        var vm = new TaiKhoanPageViewModel
        {
            Keyword = kw ?? string.Empty,
            MaVaiTro = maVaiTro ?? string.Empty,
            DanhSachTaiKhoan = filtered,
            VaiTros = roles,
            SinhVienChuaCoTK = TaiKhoanBUS.Instance.GetSinhVienChuaCoTaiKhoan(),
            MaTranQuyen = matrix,
            ManHinhKhaDung = new List<ScreenOptionItem>
            {
                new("vTrangChu", "Trang chủ tổng quan", "Chung"),
                new("vDoiMatKhau", "Đổi mật khẩu cá nhân", "Chung"),
                new("vHoSoSinhVien", "Quản lý hồ sơ sinh viên", "Học vụ & Đào tạo"),
                new("vDanhSachMonHoc", "Quản lý danh mục môn học", "Học vụ & Đào tạo"),
                new("vChuongTrinhHoc", "Quản lý chương trình học", "Học vụ & Đào tạo"),
                new("vMonHocMo", "Quản lý môn học mở", "Học vụ & Đào tạo"),
                new("vDanhMuc", "Quản lý danh mục", "Học vụ & Đào tạo"),
                new("vPhieuDKHP", "Đăng ký học phần", "Đăng ký & Học phí"),
                new("vPhieuThuHocPhi", "Thu học phí", "Đăng ký & Học phí"),
                new("vTraCuu", "Tra cứu đa tiêu chí", "Tra cứu & Quản trị"),
                new("vBaoCaoChuaDongHP", "Báo cáo công nợ học phí", "Tra cứu & Quản trị"),
                new("vQuanLyThamSo", "Cài đặt quy định & tham số", "Tra cứu & Quản trị"),
                new("vQuanLyTaiKhoan", "Quản lý tài khoản & phân quyền", "Tra cứu & Quản trị")
            }
        };

        return View("vQuanLyTaiKhoan", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vQuanLyTaiKhoan")]
    public IActionResult ThemTaiKhoan([FromForm] TaiKhoanDTO model, [FromForm] string matKhau)
    {
        var ok = TaiKhoanBUS.Instance.ThemTaiKhoan(model, matKhau, out var msg);
        return Json(new { success = ok, message = msg });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vQuanLyTaiKhoan")]
    public IActionResult KhoaMo([FromForm] string tenDangNhap, [FromForm] bool trangThai)
    {
        var current = User.Identity?.Name ?? string.Empty;
        var ok = TaiKhoanBUS.Instance.KhoaMoTaiKhoan(tenDangNhap, current, trangThai, out var msg);
        return Json(new { success = ok, message = msg });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vQuanLyTaiKhoan")]
    public IActionResult DatLaiMatKhau([FromForm] string tenDangNhap, [FromForm] string matKhauMoi)
    {
        var ok = TaiKhoanBUS.Instance.DatLaiMatKhau(tenDangNhap, matKhauMoi, out var msg);
        return Json(new { success = ok, message = msg });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequireScreen("vQuanLyTaiKhoan")]
    public IActionResult LuuPhanQuyen([FromForm] string maVaiTro, [FromForm] List<string>? dsManHinh)
    {
        var ok = TaiKhoanBUS.Instance.CapNhatPhanQuyenManHinh(maVaiTro, dsManHinh ?? new List<string>(), out var msg);
        return Json(new { success = ok, message = msg });
    }
}
