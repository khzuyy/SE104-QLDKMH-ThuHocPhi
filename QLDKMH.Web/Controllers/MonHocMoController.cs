using Microsoft.AspNetCore.Mvc;
using QLDKMH.Web.Filters;

namespace QLDKMH.Web.Controllers;

public class MonHocMoController : ModuleBaseController
{
    [RequireScreen("vMonHocMo")]
    public IActionResult Index()
        => RenderModulePlaceholder(
            "vMonHocMo",
            "Quản lý Danh sách Môn học mở",
            "UC04",
            "BM4, QĐ4, QĐ4-MR (Tối đa 3 HK/năm, Sĩ số 15–80)",
            "Mở lớp học phần theo học kỳ chính/hè và kiểm soát sĩ số tối đa, sĩ số đã đăng ký.",
            "Học vụ & Đào tạo");
}
