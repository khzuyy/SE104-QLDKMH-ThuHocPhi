using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using QLDKMH.BUS;

namespace QLDKMH.Web.Filters;

/// <summary>
/// Kiểm tra đăng nhập và phân quyền màn hình dựa trên bảng PHANQUYENMANHINH (RBAC).
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class RequireScreenAttribute : ActionFilterAttribute
{
    public string ScreenCode { get; }

    public RequireScreenAttribute(string screenCode)
    {
        ScreenCode = screenCode;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var user = context.HttpContext.User;
        if (user.Identity is not { IsAuthenticated: true })
        {
            var returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;
            context.Result = new RedirectToActionResult("DangNhap", "TaiKhoan", new { returnUrl });
            return;
        }

        var maVaiTro = user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var allowedScreens = TaiKhoanBUS.Instance.KiemTraPhanQuyen(maVaiTro);
        var activeHocKy = BaoCaoBUS.Instance.GetActiveHocKy();

        context.HttpContext.Items["AllowedScreens"] = allowedScreens;
        context.HttpContext.Items["ActiveHocKy"] = activeHocKy;
        if (context.Controller is Controller controller)
        {
            controller.ViewBag.AllowedScreens = allowedScreens;
            controller.ViewBag.ActiveHocKy = activeHocKy;
        }

        var hasAccess = allowedScreens.Any(s => string.Equals(s, ScreenCode, StringComparison.OrdinalIgnoreCase));
        if (!hasAccess)
        {
            context.Result = new RedirectToActionResult("TuChoiTruyCap", "TaiKhoan", new { screen = ScreenCode });
            return;
        }

        base.OnActionExecuting(context);
    }
}
