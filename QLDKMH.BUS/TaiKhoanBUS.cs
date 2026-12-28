using System.Security.Cryptography;
using QLDKMH.DAL;
using QLDKMH.DTO;

namespace QLDKMH.BUS;

public sealed class TaiKhoanBUS
{
    private static readonly Lazy<TaiKhoanBUS> _lazy = new(() => new TaiKhoanBUS());
    public static TaiKhoanBUS Instance => _lazy.Value;

    public const string QuyTacMatKhau = "Mật khẩu phải có ít nhất 8 ký tự, gồm chữ hoa, chữ số và ký tự đặc biệt.";

    public static bool MatKhauDuManh(string? matKhau)
        => matKhau is { Length: >= 8 }
           && matKhau.Any(char.IsUpper)
           && matKhau.Any(char.IsDigit)
           && matKhau.Any(c => !char.IsLetterOrDigit(c));

    private const int Iterations = 100_000;
    private const int SaltSize = 16;
    private const int KeySize = 32;

    private readonly TaiKhoanDAL _taiKhoanDAL = new();
    private readonly SinhVienDAL _sinhVienDAL = new();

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

    // Outside Development no demo password exists, so the first admin password comes from configuration.
    public void KhoiTaoMatKhauAdmin(string? matKhau)
    {
        var tk = _taiKhoanDAL.GetByUsername("admin");
        if (MatKhauDuManh(matKhau) && tk != null && tk.MatKhau.Contains("HashedPlaceholderValue", StringComparison.Ordinal))
            _taiKhoanDAL.UpdatePassword(tk.TenDangNhap, HashPassword(matKhau!));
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

    public bool PhienConHieuLuc(string? tenDangNhap, string? maVaiTro)
    {
        var tk = string.IsNullOrWhiteSpace(tenDangNhap) ? null : _taiKhoanDAL.GetByUsername(tenDangNhap);
        return tk is { TrangThai: true } && string.Equals(tk.MaVaiTro, maVaiTro, StringComparison.OrdinalIgnoreCase);
    }

    public bool DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi, out string error)
    {
        error = string.Empty;
        if (string.IsNullOrWhiteSpace(matKhauCu) || string.IsNullOrWhiteSpace(matKhauMoi))
        {
            error = "Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới.";
            return false;
        }

        if (!MatKhauDuManh(matKhauMoi))
        {
            error = QuyTacMatKhau;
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

    public List<SinhVienDTO> GetSinhVienChuaCoTaiKhoan() => _taiKhoanDAL.GetSinhVienChuaCoTaiKhoan();

    public bool ThemTaiKhoan(TaiKhoanDTO tk, string rawPassword, out string message)
    {
        tk.TenDangNhap = (tk.TenDangNhap ?? string.Empty).Trim();
        tk.HoTen = (tk.HoTen ?? string.Empty).Trim();
        tk.MaVaiTro = (tk.MaVaiTro ?? string.Empty).Trim().ToUpperInvariant();
        tk.MSSV = string.IsNullOrWhiteSpace(tk.MSSV) ? null : tk.MSSV.Trim();

        if (string.IsNullOrWhiteSpace(tk.TenDangNhap) || tk.TenDangNhap.Length > 50)
        {
            message = "Tên đăng nhập không được để trống và tối đa 50 ký tự.";
            return false;
        }
        if (!MatKhauDuManh(rawPassword))
        {
            message = QuyTacMatKhau;
            return false;
        }
        if (_taiKhoanDAL.GetByUsername(tk.TenDangNhap) != null)
        {
            message = $"Tên đăng nhập '{tk.TenDangNhap}' đã tồn tại.";
            return false;
        }

        if (tk.MaVaiTro == "SINHVIEN")
        {
            if (string.IsNullOrWhiteSpace(tk.MSSV))
            {
                message = "Tài khoản vai trò Sinh viên bắt buộc liên kết với một MSSV.";
                return false;
            }
            var sv = _sinhVienDAL.GetByMSSV(tk.MSSV);
            if (sv == null)
            {
                message = $"Không tìm thấy hồ sơ sinh viên có MSSV '{tk.MSSV}'.";
                return false;
            }
            if (_taiKhoanDAL.ExistsByMSSV(tk.MSSV))
            {
                message = $"Sinh viên {tk.MSSV} đã được cấp tài khoản trước đó.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(tk.HoTen))
                tk.HoTen = sv.HoTen;
        }
        else
        {
            tk.MSSV = null;
            if (string.IsNullOrWhiteSpace(tk.HoTen))
            {
                message = "Họ tên người dùng không được để trống.";
                return false;
            }
        }

        tk.MatKhau = HashPassword(rawPassword);
        var ok = _taiKhoanDAL.Insert(tk);
        message = ok ? $"Đã tạo tài khoản '{tk.TenDangNhap}' ({tk.MaVaiTro})." : "Không thể tạo tài khoản.";
        return ok;
    }

    public bool KhoaMoTaiKhoan(string targetUser, string currentUser, bool trangThai, out string message)
    {
        targetUser = (targetUser ?? string.Empty).Trim();
        if (string.Equals(targetUser, currentUser, StringComparison.OrdinalIgnoreCase) && !trangThai)
        {
            message = "Không thể tự khóa tài khoản đang đăng nhập.";
            return false;
        }

        if (_taiKhoanDAL.GetByUsername(targetUser) == null)
        {
            message = "Không tìm thấy tài khoản.";
            return false;
        }

        var ok = _taiKhoanDAL.UpdateTrangThai(targetUser, trangThai);
        message = ok
            ? (trangThai ? $"Đã mở khóa tài khoản '{targetUser}'." : $"Đã khóa tài khoản '{targetUser}'.")
            : "Không thể cập nhật trạng thái tài khoản.";
        return ok;
    }

    public bool DatLaiMatKhau(string targetUser, string newPassword, out string message)
    {
        targetUser = (targetUser ?? string.Empty).Trim();
        if (!MatKhauDuManh(newPassword))
        {
            message = QuyTacMatKhau;
            return false;
        }
        if (_taiKhoanDAL.GetByUsername(targetUser) == null)
        {
            message = "Không tìm thấy tài khoản.";
            return false;
        }

        var ok = _taiKhoanDAL.UpdatePassword(targetUser, HashPassword(newPassword));
        message = ok ? $"Đã đặt lại mật khẩu cho tài khoản '{targetUser}'." : "Không thể đặt lại mật khẩu.";
        return ok;
    }

    public bool CapNhatPhanQuyenManHinh(string maVaiTro, IEnumerable<string> danhSachMaManHinh, out string message)
    {
        maVaiTro = (maVaiTro ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(maVaiTro))
        {
            message = "Vai trò không hợp lệ.";
            return false;
        }

        var normalized = new HashSet<string>(danhSachMaManHinh ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase)
        {
            "vDangNhap",
            "vDoiMatKhau",
            "vTrangChu"
        };

        if (maVaiTro == "ADMIN")
            normalized.Add("vQuanLyTaiKhoan");

        var ok = _taiKhoanDAL.SavePhanQuyen(maVaiTro, normalized);
        message = ok ? $"Đã lưu cấu hình phân quyền cho vai trò {maVaiTro}." : "Không thể lưu phân quyền.";
        return ok;
    }
}
