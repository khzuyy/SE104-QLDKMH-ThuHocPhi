using Microsoft.AspNetCore.Mvc;
using QLDKMH.Web.Filters;

namespace QLDKMH.Web.Controllers;

public class PhieuDKMHController : ModuleBaseController
{
    [RequireScreen("vPhieuDKHP")]
    public IActionResult Index()
        => RenderModulePlaceholder(
            "vPhieuDKHP",
            "Lập Phiếu Đăng ký Học phần",
            "UC05",
            "BM5, QĐ5, QĐ5-MR (10–24 TC, 27.000đ/TC LT, 37.000đ/TC TH)",
            "Sinh viên hoặc Giáo vụ lập/hiệu chỉnh phiếu ĐKHP trong SqlTransaction ACID, đóng băng đơn giá và tỷ lệ miễn giảm.",
            "Đăng ký & Học phí");
}
