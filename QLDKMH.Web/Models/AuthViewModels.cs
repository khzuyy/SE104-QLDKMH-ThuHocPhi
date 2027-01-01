using System.ComponentModel.DataAnnotations;

namespace QLDKMH.Web.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
    public string TenDangNhap { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [DataType(DataType.Password)]
    public string MatKhau { get; set; } = string.Empty;

    public bool GhiNhoDangNhap { get; set; } = true;

    public string? ReturnUrl { get; set; }
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại.")]
    [DataType(DataType.Password)]
    public string MatKhauCu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
    [MinLength(8, ErrorMessage = "Mật khẩu mới phải có ít nhất 8 ký tự.")]
    [DataType(DataType.Password)]
    public string MatKhauMoi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu mới.")]
    [Compare(nameof(MatKhauMoi), ErrorMessage = "Xác nhận mật khẩu mới không khớp.")]
    [DataType(DataType.Password)]
    public string XacNhanMatKhauMoi { get; set; } = string.Empty;
}

public class ModulePlaceholderViewModel
{
    public string MaManHinh { get; set; } = string.Empty;
    public string TenChucNang { get; set; } = string.Empty;
    public string MaUseCase { get; set; } = string.Empty;
    public string BieuMauQuyDinh { get; set; } = string.Empty;
    public string MoTa { get; set; } = string.Empty;
}
