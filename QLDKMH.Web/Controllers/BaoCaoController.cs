using Microsoft.AspNetCore.Mvc;
using QLDKMH.Web.Filters;

namespace QLDKMH.Web.Controllers;

public class BaoCaoController : ModuleBaseController
{
    [RequireScreen("vBaoCaoChuaDongHP")]
    public IActionResult Index()
        => RenderModulePlaceholder(
            "vBaoCaoChuaDongHP",
            "Báo cáo Sinh viên Chưa đóng Học phí",
            "UC07",
            "BM7, QĐ7, QĐ7-MR (Snapshot BAOCAO & CTBAOCAO)",
            "Thống kê danh sách sinh viên còn nợ học phí theo học kỳ, chốt sổ snapshot báo cáo và xuất Excel.",
            "Tra cứu & Quản trị");
}
