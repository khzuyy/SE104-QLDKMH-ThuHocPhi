using Microsoft.AspNetCore.Mvc;
using QLDKMH.Web.Filters;

namespace QLDKMH.Web.Controllers;

public class MonHocController : ModuleBaseController
{
    [RequireScreen("vDanhSachMonHoc")]
    public IActionResult Index()
        => RenderModulePlaceholder(
            "vDanhSachMonHoc",
            "Quản lý Danh sách Môn học",
            "UC02",
            "BM2, QĐ2, QĐ2-MR (15 tiết/TC LT, 30 tiết/TC TH, Môn tiên quyết 0..1)",
            "Quản lý danh mục môn học, tự động tính số tín chỉ theo định mức loại môn và thiết lập môn tiên quyết.",
            "Học vụ & Đào tạo");
}
