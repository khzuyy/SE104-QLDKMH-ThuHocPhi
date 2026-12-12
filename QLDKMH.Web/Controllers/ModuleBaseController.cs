using Microsoft.AspNetCore.Mvc;
using QLDKMH.Web.Models;

namespace QLDKMH.Web.Controllers;

public abstract class ModuleBaseController : Controller
{
    protected IActionResult RenderModulePlaceholder(
        string maManHinh,
        string tenChucNang,
        string maUseCase,
        string bieuMauQuyDinh,
        string moTa,
        string breadcrumbGroup = "Phân hệ chức năng")
    {
        ViewData["Title"] = tenChucNang;
        ViewData["ActiveScreen"] = maManHinh;
        ViewData["BreadcrumbGroup"] = breadcrumbGroup;
        ViewData["BreadcrumbTitle"] = tenChucNang;

        var model = new ModulePlaceholderViewModel
        {
            MaManHinh = maManHinh,
            TenChucNang = tenChucNang,
            MaUseCase = maUseCase,
            BieuMauQuyDinh = bieuMauQuyDinh,
            MoTa = moTa
        };
        return View("~/Views/Shared/vDangPhatTrien.cshtml", model);
    }
}
