using System.Security.Cryptography;
using QLDKMH.DAL;
using QLDKMH.DTO;

namespace QLDKMH.BUS;

public sealed class TaiKhoanBUS
{
    private static readonly Lazy<TaiKhoanBUS> _lazy = new(() => new TaiKhoanBUS());
    public static TaiKhoanBUS Instance => _lazy.Value;

    private const int Iterations = 100_000;
    private const int SaltSize = 16;
    private const int KeySize = 32;

    private readonly TaiKhoanDAL _taiKhoanDAL = new();

    private TaiKhoanBUS() { }

    public string HashPassword(string rawPassword)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            rawPassword,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            KeySize);

        return $"$PBKDF2${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public bool VerifyPassword(string rawPassword, string storedHash)
    {
        if (string.IsNullOrEmpty(rawPassword) || string.IsNullOrEmpty(storedHash))
            return false;

        var parts = storedHash.Split('$', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 4 || parts[0] != "PBKDF2")
            return false;

        if (!int.TryParse(parts[1], out var iterations))
            return false;

        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expectedHash = Convert.FromBase64String(parts[3]);
            var actualHash = Rfc2898DeriveBytes.Pbkdf2(
                rawPassword,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                expectedHash.Length);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public void EnsureDemoPasswordsSeeded()
    {
        var defaults = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["admin"] = "Admin@123",
            ["daotao01"] = "Daotao@123",
            ["taivu01"] = "Taivu@123",
            ["24520501"] = "Sv24520501@123"
        };

        foreach (var (username, rawPassword) in defaults)
        {
            var tk = _taiKhoanDAL.GetByUsername(username);
            if (tk != null && tk.MatKhau.Contains("HashedPlaceholderValue", StringComparison.Ordinal))
            {
                _taiKhoanDAL.UpdatePassword(tk.TenDangNhap, HashPassword(rawPassword));
            }
        }
    }

    public TaiKhoanDTO? KiemTraDangNhap(string tenDangNhap, string matKhau, out string error)
    {
        error = string.Empty;
        if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
        {
            error = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
            return null;
        }

        var tk = _taiKhoanDAL.GetByUsername(tenDangNhap.Trim());
        if (tk == null)
        {
            error = "Tên đăng nhập hoặc mật khẩu không chính xác.";
            return null;
        }

        if (!tk.TrangThai)
        {
            error = "Tài khoản đã bị khóa. Vui lòng liên hệ Quản trị viên.";
            return null;
        }

        if (!VerifyPassword(matKhau, tk.MatKhau))
        {
            error = "Tên đăng nhập hoặc mật khẩu không chính xác.";
            return null;
        }

        tk.MatKhau = string.Empty;
        return tk;
    }

    public bool DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi, out string error)
    {
        error = string.Empty;
        if (string.IsNullOrWhiteSpace(matKhauCu) || string.IsNullOrWhiteSpace(matKhauMoi))
        {
            error = "Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới.";
            return false;
        }

        if (matKhauMoi.Length < 8)
        {
            error = "Mật khẩu mới phải có ít nhất 8 ký tự.";
            return false;
        }

        if (matKhauMoi == matKhauCu)
        {
            error = "Mật khẩu mới phải khác mật khẩu hiện tại.";
            return false;
        }

        var tk = _taiKhoanDAL.GetByUsername(tenDangNhap);
        if (tk == null || !VerifyPassword(matKhauCu, tk.MatKhau))
        {
            error = "Mật khẩu hiện tại không chính xác.";
            return false;
        }

        var updated = _taiKhoanDAL.UpdatePassword(tenDangNhap, HashPassword(matKhauMoi));
        if (!updated)
        {
            error = "Không thể cập nhật mật khẩu. Vui lòng thử lại.";
            return false;
        }

        return true;
    }

    public List<string> KiemTraPhanQuyen(string maVaiTro)
        => string.IsNullOrWhiteSpace(maVaiTro) ? new List<string>() : _taiKhoanDAL.GetManHinhByVaiTro(maVaiTro);

    public List<TaiKhoanDTO> GetAllTaiKhoan() => _taiKhoanDAL.GetAllTaiKhoan();

    public List<PhanQuyenDTO> GetAllVaiTro() => _taiKhoanDAL.GetAllVaiTro();

    public bool CapNhatPhanQuyenManHinh(string maVaiTro, IEnumerable<string> danhSachMaManHinh)
        => _taiKhoanDAL.SavePhanQuyen(maVaiTro, danhSachMaManHinh);
}
