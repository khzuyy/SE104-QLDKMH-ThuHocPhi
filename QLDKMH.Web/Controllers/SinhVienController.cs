using Microsoft.AspNetCore.Mvc;
using QLDKMH.Web.Filters;

namespace QLDKMH.Web.Controllers;

public class SinhVienController : ModuleBaseController
{
    [RequireScreen("vHoSoSinhVien")]
    public IActionResult Index()
        => RenderModulePlaceholder(
            "vHoSoSinhVien",
            "Quản lý Hồ sơ Sinh viên",
            "UC01",
            "BM1, QĐ1, QĐ1-MR (Tuổi 18–25, Huyện VSVX & Đối tượng ưu tiên)",
            "Tiếp nhận, cập nhật và quản lý hồ sơ sinh viên kèm tự động chọn mức miễn giảm học phí cao nhất.",
            "Học vụ & Đào tạo");
}
