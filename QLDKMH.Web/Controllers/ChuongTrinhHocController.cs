using Microsoft.AspNetCore.Mvc;
using QLDKMH.Web.Filters;

namespace QLDKMH.Web.Controllers;

public class ChuongTrinhHocController : ModuleBaseController
{
    [RequireScreen("vChuongTrinhHoc")]
    public IActionResult Index()
        => RenderModulePlaceholder(
            "vChuongTrinhHoc",
            "Quản lý Chương trình học",
            "UC03",
            "BM3, QĐ3 (Khung đào tạo theo Ngành & Học kỳ 1–8)",
            "Phân bổ môn học vào khung chương trình đào tạo của từng Ngành, ngăn trùng môn trong cùng Ngành.",
            "Học vụ & Đào tạo");
}
