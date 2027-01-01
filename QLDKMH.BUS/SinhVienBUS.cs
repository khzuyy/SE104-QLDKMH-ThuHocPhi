using QLDKMH.DAL;
using QLDKMH.DTO;

namespace QLDKMH.BUS;

public sealed class SinhVienBUS
{
    private static readonly Lazy<SinhVienBUS> _lazy = new(() => new SinhVienBUS());
    public static SinhVienBUS Instance => _lazy.Value;

    private readonly SinhVienDAL _dal = new();
    private readonly ThamSoDAL _thamSoDAL = new();

    private SinhVienBUS() { }

    public List<SinhVienDTO> GetList(string? keyword = null, string? maNganh = null, string? maDoiTuong = null)
        => _dal.GetList(keyword, maNganh, maDoiTuong);

    public const int CoTrang = 20;

    public List<SinhVienDTO> GetPage(string? keyword, string? maNganh, string? maDoiTuong, string? maKhoa, int page, out int total)
        => _dal.GetPage(keyword, maNganh, maDoiTuong, maKhoa, Math.Max(1, page), CoTrang, out total);

    public byte[] XuatExcel(string? keyword, string? maNganh, string? maDoiTuong, string? maKhoa)
        => ExcelBUS.Xuat("Sinh vien",
            new[] { "MSSV", "Họ tên", "Ngày sinh", "Giới tính", "Địa chỉ", "Huyện", "Tỉnh", "Ngành", "Khoa", "Đối tượng áp dụng", "Giảm (%)" },
            _dal.GetPage(keyword, maNganh, maDoiTuong, maKhoa, 0, 0, out _).Select(s => new object?[]
            {
                s.MSSV, s.HoTen, s.NgaySinh, s.GioiTinh, s.DiaChi, s.TenHuyen, s.TenTinh, s.TenNganh, s.TenKhoa,
                s.TenDoiTuong, s.TiLeGiamHocPhi * 100m
            }));

    public SinhVienDTO? GetByMSSV(string mssv) => _dal.GetByMSSV(mssv);
    public List<TinhDTO> GetAllTinh() => _dal.GetAllTinh();
    public List<HuyenDTO> GetAllHuyen() => _dal.GetAllHuyen();
    public List<KhoaDTO> GetAllKhoa() => _dal.GetAllKhoa();
    public List<NganhDTO> GetAllNganh() => _dal.GetAllNganh();
    public List<DoiTuongDTO> GetAllDoiTuong() => _dal.GetAllDoiTuong();

    public void GetGioiHanTuoi(out int minTuoi, out int maxTuoi)
    {
        minTuoi = int.TryParse(_thamSoDAL.GetGiaTri("TuoiToiThieu"), out var minVal) ? minVal : 18;
        maxTuoi = int.TryParse(_thamSoDAL.GetGiaTri("TuoiToiDa"), out var maxVal) ? maxVal : 25;
    }

    public bool KiemTraTuoiHopLe(DateTime ngaySinh, out int tuoi, out int minTuoi, out int maxTuoi)
    {
        GetGioiHanTuoi(out minTuoi, out maxTuoi);
        var today = DateTime.Today;
        tuoi = today.Year - ngaySinh.Year;
        if (ngaySinh.Date > today.AddYears(-tuoi))
            tuoi--;

        return tuoi >= minTuoi && tuoi <= maxTuoi;
    }

    private bool ValidateSinhVien(SinhVienDTO sv, bool kiemTraTuoi, out string error)
    {
        error = string.Empty;

        sv.MSSV = (sv.MSSV ?? string.Empty).Trim();
        sv.HoTen = (sv.HoTen ?? string.Empty).Trim();
        sv.DiaChi = string.IsNullOrWhiteSpace(sv.DiaChi) ? null : sv.DiaChi.Trim();

        if (string.IsNullOrWhiteSpace(sv.MSSV) || sv.MSSV.Length > 10)
        {
            error = "MSSV không được để trống và tối đa 10 ký tự.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(sv.HoTen))
        {
            error = "Họ tên sinh viên không được để trống.";
            return false;
        }
        if (sv.GioiTinh != "Nam" && sv.GioiTinh != "Nữ")
        {
            error = "Giới tính chỉ nhận giá trị Nam hoặc Nữ.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(sv.MaHuyen) || string.IsNullOrWhiteSpace(sv.MaNganh))
        {
            error = "Vui lòng chọn đầy đủ Quê quán (Huyện) và Ngành học.";
            return false;
        }
        if (kiemTraTuoi && !KiemTraTuoiHopLe(sv.NgaySinh, out var tuoi, out var minTuoi, out var maxTuoi))
        {
            error = $"Độ tuổi sinh viên ({tuoi} tuổi) không nằm trong quy định hợp lệ ({minTuoi}–{maxTuoi} tuổi).";
            return false;
        }

        var danhMuc = _dal.GetAllDoiTuong();
        var chon = sv.DsDoiTuong.Count > 0 ? sv.DsDoiTuong : new List<string> { sv.MaDoiTuong };
        sv.DsDoiTuong = chon.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (sv.DsDoiTuong.Any(x => !danhMuc.Any(d => string.Equals(d.MaDoiTuong, x, StringComparison.OrdinalIgnoreCase))))
        {
            error = "Đối tượng ưu tiên không tồn tại.";
            return false;
        }
        // Placeholder for the NOT NULL column; the DAL applies the highest priority object after saving.
        // District-based objects follow the student's district only; they cannot be declared by hand.
        sv.DsDoiTuong.RemoveAll(x => danhMuc.Any(d => d.TheoHuyenVungSau && string.Equals(d.MaDoiTuong, x, StringComparison.OrdinalIgnoreCase)));
        sv.MaDoiTuong = sv.DsDoiTuong.FirstOrDefault() ?? danhMuc[^1].MaDoiTuong;

        return true;
    }

    private string GhiChuDoiTuong(string mssv)
    {
        var sv = _dal.GetByMSSV(mssv);
        return sv == null ? string.Empty : $" Đối tượng áp dụng: {sv.TenDoiTuong} (giảm {sv.TiLeGiamHocPhi * 100m:0}%).";
    }

    public bool ThemSinhVien(SinhVienDTO sv, out string message)
    {
        if (!ValidateSinhVien(sv, true, out message))
            return false;

        if (_dal.Exists(sv.MSSV))
        {
            message = $"Mã số sinh viên {sv.MSSV} đã tồn tại trong hệ thống.";
            return false;
        }

        var ok = _dal.Insert(sv);
        message = ok ? $"Đã tiếp nhận hồ sơ sinh viên {sv.HoTen} ({sv.MSSV}).{GhiChuDoiTuong(sv.MSSV)}" : "Không thể lưu hồ sơ sinh viên.";
        return ok;
    }

    public bool CapNhatSinhVien(SinhVienDTO sv, out string message)
    {
        // QĐ1 is an admission rule: re-check the age only when the birth date itself changes.
        var current = _dal.GetByMSSV((sv.MSSV ?? string.Empty).Trim());
        if (!ValidateSinhVien(sv, current?.NgaySinh.Date != sv.NgaySinh.Date, out message))
            return false;

        if (current == null)
        {
            message = $"Không tìm thấy sinh viên {sv.MSSV} để cập nhật.";
            return false;
        }

        var ok = _dal.Update(sv);
        message = ok ? $"Đã cập nhật hồ sơ sinh viên {sv.HoTen} ({current.MSSV}).{GhiChuDoiTuong(current.MSSV)}" : "Không thể cập nhật hồ sơ sinh viên.";
        return ok;
    }

    public bool XoaSinhVien(string mssv, out string message)
    {
        mssv = (mssv ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(mssv) || !_dal.Exists(mssv))
        {
            message = "Không tìm thấy sinh viên cần xóa.";
            return false;
        }

        if (_dal.HasRelatedRecords(mssv))
        {
            message = $"Không thể xóa sinh viên {mssv} vì đã có phiếu đăng ký học phần, tài khoản hoặc báo cáo liên quan.";
            return false;
        }

        var ok = _dal.Delete(mssv);
        message = ok ? $"Đã xóa hồ sơ sinh viên {mssv}." : "Không thể xóa sinh viên.";
        return ok;
    }
}
