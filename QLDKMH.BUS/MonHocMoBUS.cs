using QLDKMH.DAL;
using QLDKMH.DTO;

namespace QLDKMH.BUS;

public sealed class MonHocMoBUS
{
    private static readonly Lazy<MonHocMoBUS> _lazy = new(() => new MonHocMoBUS());
    public static MonHocMoBUS Instance => _lazy.Value;

    private readonly MonHocMoDAL _dal = new();
    private readonly MonHocDAL _monHocDAL = new();
    private readonly ThamSoDAL _thamSoDAL = new();
    private readonly ChuongTrinhHocDAL _cthDAL = new();

    private MonHocMoBUS() { }

    public List<HocKyDTO> GetAllHocKy() => _dal.GetAllHocKy();
    public HocKyDTO? GetHocKyById(string maHocKy) => _dal.GetHocKyById(maHocKy);

    public List<DSMonHocMoDTO> GetList(string? maHocKy = null, string? keyword = null, bool? onlyOpen = null, string? maNganhForCth = null)
        => _dal.GetList(maHocKy, keyword, onlyOpen, maNganhForCth);

    // BM4: the list shown for one semester, with the same keyword filter as the screen.
    public byte[] XuatExcel(string maHocKy, string? keyword)
        => ExcelBUS.Xuat("BM4",
            new[] { "STT", "Mã môn", "Môn học", "Học kỳ", "Năm học", "Trạng thái" },
            GetList(maHocKy, keyword).Select((m, i) => new object?[]
            {
                i + 1, m.MaMonHoc, m.TenMonHoc, m.TenHocKy, m.NamHoc, m.TrangThaiMo ? "Đang mở" : "Đã đóng"
            }));

    // QD3: only courses that belong to at least one curriculum may be opened.
    public List<MonHocDTO> GetMonHocCoTheMo()
    {
        var trongCth = _cthDAL.GetList().Select(c => c.MaMonHoc).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return _monHocDAL.GetList().Where(m => trongCth.Contains(m.MaMonHoc)).ToList();
    }

    public void GetGioiHanSiSo(out int minSiSo, out int maxSiSo)
    {
        minSiSo = int.TryParse(_thamSoDAL.GetGiaTri("SiSoToiThieuMoLop"), out var minVal) ? minVal : 15;
        maxSiSo = int.TryParse(_thamSoDAL.GetGiaTri("SiSoToiDaMacDinh"), out var maxVal) ? maxVal : 80;
    }

    public bool TaoHocKy(HocKyDTO hk, out string message)
    {
        hk.MaHocKy = (hk.MaHocKy ?? string.Empty).Trim().ToUpperInvariant();
        hk.TenHocKy = (hk.TenHocKy ?? string.Empty).Trim();
        hk.NamHoc = (hk.NamHoc ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(hk.MaHocKy) || hk.MaHocKy.Length > 10)
        {
            message = "Mã học kỳ không được để trống và tối đa 10 ký tự.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(hk.TenHocKy) || string.IsNullOrWhiteSpace(hk.NamHoc))
        {
            message = "Vui lòng nhập đầy đủ Tên học kỳ và Năm học.";
            return false;
        }
        var nam = hk.NamHoc.Split('-');
        if (!System.Text.RegularExpressions.Regex.IsMatch(hk.NamHoc, @"^[0-9]{4}-[0-9]{4}$") || int.Parse(nam[1]) != int.Parse(nam[0]) + 1)
        {
            message = "Năm học phải có dạng YYYY-YYYY với hai năm liên tiếp (ví dụ 2026-2027).";
            return false;
        }
        if (hk.NgayKetThuc.Date < hk.NgayBatDau.Date)
        {
            message = "Ngày kết thúc học kỳ phải lớn hơn hoặc bằng ngày bắt đầu.";
            return false;
        }
        if (!KiemTraThoiGianDangKy(hk.NgayMoDangKy, hk.NgayDongDangKy, hk.NgayKetThuc, out message))
            return false;
        if (!KiemTraHanDongHocPhi(hk.HanDongHocPhi, hk.NgayMoDangKy, hk.NgayKetThuc, out message))
            return false;
        if (_dal.GetHocKyById(hk.MaHocKy) != null)
        {
            message = $"Mã học kỳ '{hk.MaHocKy}' đã tồn tại.";
            return false;
        }

        var maxHkNam = int.TryParse(_thamSoDAL.GetGiaTri("SoHocKyToiDaTrongNam"), out var m) ? m : 3;
        var currentCount = _dal.CountHocKyInNamHoc(hk.NamHoc);
        if (currentCount >= maxHkNam)
        {
            message = $"Năm học {hk.NamHoc} đã đạt giới hạn tối đa {maxHkNam} học kỳ.";
            return false;
        }

        var ok = _dal.InsertHocKy(hk);
        message = ok ? $"Đã tạo {hk.TenHocKy} ({hk.NamHoc})." : "Không thể tạo học kỳ mới.";
        return ok;
    }

    public static bool KiemTraThoiGianDangKy(DateTime ngayMo, DateTime ngayDong, DateTime ngayKetThuc, out string message)
    {
        message = ngayMo == default || ngayDong == default || ngayDong.Date < ngayMo.Date || ngayDong.Date > ngayKetThuc.Date
            ? "Thời gian đăng ký không hợp lệ (yêu cầu Ngày mở ≤ Ngày đóng ≤ Ngày kết thúc học kỳ)."
            : string.Empty;
        return message.Length == 0;
    }

    public static bool KiemTraHanDongHocPhi(DateTime hanDong, DateTime ngayMo, DateTime ngayKetThuc, out string message)
    {
        message = hanDong.Date < ngayMo.Date || hanDong.Date > ngayKetThuc.Date
            ? "Hạn đóng học phí phải nằm từ ngày mở đăng ký đến ngày kết thúc học kỳ."
            : string.Empty;
        return message.Length == 0;
    }

    private string GenerateMaMonMo(string maHocKy, string namHoc, string maMonHoc)
    {
        var hkPrefix = maHocKy.Split('_')[0];
        var cleanMon = maMonHoc.Replace("_", string.Empty);
        // Semester codes repeat every school year, so the code carries the year: HK1_27_SE104.
        var year = namHoc.Trim();
        if (year.Length > 2) year = year[^2..];
        var candidate = $"{hkPrefix}_{year}_{cleanMon}";
        if (candidate.Length > 15) candidate = candidate[..15];

        if (_dal.GetById(candidate) == null)
            return candidate;

        for (var i = 1; i <= 99; i++)
        {
            var suffix = $"_{i}";
            var stem = candidate.Length + suffix.Length > 15
                ? candidate[..(15 - suffix.Length)]
                : candidate;
            var alt = stem + suffix;
            if (_dal.GetById(alt) == null)
                return alt;
        }
        return Guid.NewGuid().ToString("N")[..15].ToUpperInvariant();
    }

    public bool MoLopHocPhan(DSMonHocMoDTO mm, out string message)
    {
        mm.MaHocKy = (mm.MaHocKy ?? string.Empty).Trim();
        mm.MaMonHoc = (mm.MaMonHoc ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(mm.MaHocKy) || string.IsNullOrWhiteSpace(mm.MaMonHoc))
        {
            message = "Vui lòng chọn Học kỳ và Môn học cần mở.";
            return false;
        }
        var hocKy = _dal.GetHocKyById(mm.MaHocKy);
        if (hocKy == null)
        {
            message = "Học kỳ không tồn tại.";
            return false;
        }
        if (!_monHocDAL.Exists(mm.MaMonHoc))
        {
            message = "Môn học không tồn tại.";
            return false;
        }
        if (!GetMonHocCoTheMo().Any(m => m.MaMonHoc.Equals(mm.MaMonHoc, StringComparison.OrdinalIgnoreCase)))
        {
            message = $"Môn học {mm.MaMonHoc} không thuộc chương trình học của ngành nào nên không thể mở lớp.";
            return false;
        }
        if (_dal.Exists(mm.MaHocKy, mm.MaMonHoc))
        {
            message = $"Môn học {mm.MaMonHoc} đã được mở trong học kỳ {mm.MaHocKy}.";
            return false;
        }

        GetGioiHanSiSo(out var minSiSo, out var maxSiSo);
        if (mm.SoLuongToiDa < minSiSo || mm.SoLuongToiDa > maxSiSo)
        {
            message = $"Sĩ số tối đa ({mm.SoLuongToiDa}) phải nằm trong khoảng quy định ({minSiSo}–{maxSiSo} sinh viên).";
            return false;
        }

        mm.MaMonMo = GenerateMaMonMo(mm.MaHocKy, hocKy.NamHoc, mm.MaMonHoc);
        var ok = _dal.Insert(mm);
        message = ok ? $"Đã mở lớp {mm.MaMonHoc} (mã lớp {mm.MaMonMo}, sĩ số {mm.SoLuongToiDa})." : "Không thể mở lớp học phần.";
        return ok;
    }

    public bool CapNhatLopMo(string maMonMo, int soLuongToiDa, bool trangThaiMo, out string message)
    {
        var existing = _dal.GetById(maMonMo);
        if (existing == null)
        {
            message = "Không tìm thấy lớp học phần cần cập nhật.";
            return false;
        }

        GetGioiHanSiSo(out var minSiSo, out var maxSiSo);
        if (soLuongToiDa < minSiSo || soLuongToiDa > maxSiSo)
        {
            message = $"Sĩ số tối đa ({soLuongToiDa}) phải nằm trong khoảng quy định ({minSiSo}–{maxSiSo} sinh viên).";
            return false;
        }
        if (soLuongToiDa < existing.SoLuongDaDangKy)
        {
            message = $"Sĩ số tối đa không thể nhỏ hơn số sinh viên đã đăng ký hiện tại ({existing.SoLuongDaDangKy}).";
            return false;
        }

        var ok = _dal.Update(maMonMo, soLuongToiDa, trangThaiMo);
        message = ok ? $"Đã cập nhật lớp {existing.MaMonHoc} ({soLuongToiDa} SV, {(trangThaiMo ? "Đang mở" : "Đã đóng")})." : "Không thể cập nhật lớp học phần.";
        return ok;
    }

    public bool XoaLopMo(string maMonMo, out string message)
    {
        var existing = _dal.GetById(maMonMo);
        if (existing == null)
        {
            message = "Không tìm thấy lớp học phần cần xóa.";
            return false;
        }
        if (existing.SoLuongDaDangKy > 0 || _dal.HasRegistrations(maMonMo))
        {
            message = $"Không thể xóa lớp {existing.MaMonHoc} vì đã có sinh viên đăng ký.";
            return false;
        }

        var ok = _dal.Delete(maMonMo);
        message = ok ? $"Đã xóa lớp học phần {existing.MaMonHoc}." : "Không thể xóa lớp học phần.";
        return ok;
    }
}
