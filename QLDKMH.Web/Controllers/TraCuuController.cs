using Microsoft.AspNetCore.Mvc;
using QLDKMH.Web.Filters;

namespace QLDKMH.Web.Controllers;

public class TraCuuController : ModuleBaseController
{
    [RequireScreen("vTraCuu")]
    public IActionResult Index()
        => RenderModulePlaceholder(
            "vTraCuu",
            "Tra cứu Đa tiêu chí",
            "UC01–UC06",
            "v_TraCuuSinhVien, v_TraCuuCongNo, CTH, Lịch sử thu",
            "Tra cứu thông tin sinh viên, chương trình học, phiếu ĐKHP và tình trạng công nợ học phí theo phân quyền.",
            "Tra cứu & Quản trị");
}
