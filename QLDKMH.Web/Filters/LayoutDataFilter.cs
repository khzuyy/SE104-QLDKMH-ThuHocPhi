using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using QLDKMH.BUS;

namespace QLDKMH.Web.Filters;

/// <summary>
/// Supplies the menu permissions and the active semester to the layout,
/// for views whose action has no [RequireScreen], so views never call BUS.
/// </summary>
public sealed class LayoutDataFilter : IResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not ViewResult) return;
        // Anonymous pages (login, error) must render without touching the database.
        if (context.HttpContext.User.Identity is not { IsAuthenticated: true }) return;

        var items = context.HttpContext.Items;
        var maVaiTro = context.HttpContext.User.FindFirstValue(ClaimTypes.Role);
        if (!items.ContainsKey("AllowedScreens") && !string.IsNullOrEmpty(maVaiTro))
            items["AllowedScreens"] = TaiKhoanBUS.Instance.KiemTraPhanQuyen(maVaiTro);
        if (!items.ContainsKey("ActiveHocKy"))
            items["ActiveHocKy"] = BaoCaoBUS.Instance.GetActiveHocKy();
    }

    public void OnResultExecuted(ResultExecutedContext context) { }
}
