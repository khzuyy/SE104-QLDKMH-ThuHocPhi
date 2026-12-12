using Microsoft.AspNetCore.Mvc;
using QLDKMH.Web.Filters;

namespace QLDKMH.Web.Controllers;

public class ThamSoController : ModuleBaseController
{
    [RequireScreen("vQuanLyThamSo")]
    public IActionResult Index()
        => RenderModulePlaceholder(
            "vQuanLyThamSo",
            "Quản lý Tham số & Quy định",
            "UC08",
            "QĐ1–QĐ7 (14 tham số động trong THAMSO, LOAIMON, DOITUONG, HOCKY)",
            "Cấu hình động giới hạn tuổi, tín chỉ, đơn giá LT/TH, sĩ số mở lớp, tỷ lệ miễn giảm và hạn đóng học phí.",
            "Tra cứu & Quản trị");
}
