using Microsoft.AspNetCore.Mvc;
using QLDKMH.Web.Filters;

namespace QLDKMH.Web.Controllers;

public class PhieuThuHPController : ModuleBaseController
{
    [RequireScreen("vPhieuThuHocPhi")]
    public IActionResult Index()
        => RenderModulePlaceholder(
            "vPhieuThuHocPhi",
            "Quản lý Thu Học phí",
            "UC06",
            "BM6, QĐ6, QĐ6-MR (Thu nhiều đợt, Tiền mặt/Chuyển khoản, Cảnh báo quá hạn)",
            "Nhân viên Tài vụ lập biên lai thu học phí và cập nhật trừ lùi số tiền còn lại trong SqlTransaction.",
            "Đăng ký & Học phí");
}
