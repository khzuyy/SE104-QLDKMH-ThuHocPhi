using System.Globalization;
using QLDKMH.DAL;
using QLDKMH.DTO;

namespace QLDKMH.BUS;

public sealed class ThamSoBUS
{
    private static readonly Lazy<ThamSoBUS> _lazy = new(() => new ThamSoBUS());
    public static ThamSoBUS Instance => _lazy.Value;

    private readonly ThamSoDAL _dal = new();
    private readonly SinhVienDAL _svDAL = new();
    private readonly MonHocDAL _monHocDAL = new();

    private ThamSoBUS() { }

    public List<ThamSoDTO> GetAllThamSo() => _dal.GetAllThamSo();
    public List<LoaiMonDTO> GetAllLoaiMon() => _dal.GetAllLoaiMon();
    public List<DoiTuongDTO> GetAllDoiTuong() => _dal.GetAllDoiTuong();
    public List<HocKyDTO> GetAllHocKy() => _dal.GetAllHocKy();

    public string? GetGiaTri(string tenThamSo) => _dal.GetGiaTri(tenThamSo);

    public bool LuuTatCa(
        IDictionary<string, string> thamSoValues,
        IDictionary<string, int> loaiMonValues,
        IDictionary<string, decimal> doiTuongValues,
        IDictionary<string, DateTime> hanDongValues,
        out string message,
        IDictionary<string, (DateTime Mo, DateTime Dong)>? dangKyValues = null,
        IDictionary<string, decimal>? donGiaValues = null)
    {
        if (!TryGetInt(thamSoValues, "TuoiToiThieu", out var tMin) ||
            !TryGetInt(thamSoValues, "TuoiToiDa", out var tMax) ||
            tMin <= 0 || tMin >= tMax)
        {
            message = "Độ tuổi nhập học không hợp lệ (yêu cầu 0 < Tuổi tối thiểu < Tuổi tối đa).";
            return false;
        }

        if (!TryGetInt(thamSoValues, "SoTCToiThieu", out var tcMin) ||
            !TryGetInt(thamSoValues, "SoTCToiDa", out var tcMax) ||
            tcMin <= 0 || tcMin > tcMax)
        {
            message = "Giới hạn tín chỉ không hợp lệ (yêu cầu 0 < Tín chỉ tối thiểu ≤ Tín chỉ tối đa).";
            return false;
        }

        if (!TryGetInt(thamSoValues, "SiSoToiThieuMoLop", out var ssMin) ||
            !TryGetInt(thamSoValues, "SiSoToiDaMacDinh", out var ssMax) ||
            ssMin <= 0 || ssMin > ssMax)
        {
            message = "Sĩ số lớp học phần không hợp lệ (yêu cầu 0 < Sĩ số tối thiểu ≤ Sĩ số tối đa).";
            return false;
        }

        if (donGiaValues?.Values.Any(g => g <= 0 || g != decimal.Truncate(g)) == true)
        {
            message = "Đơn giá tín chỉ phải là số nguyên lớn hơn 0.";
            return false;
        }

        if (!TryGetInt(thamSoValues, "SoHocKyToiDaTrongNam", out var soHk) || soHk < 1 || soHk > 4)
        {
            message = "Số học kỳ tối đa trong năm phải từ 1 đến 4.";
            return false;
        }

        if (!TryGetInt(thamSoValues, "SoNgayChoPhepHuyMon", out var soNgayHuy) || soNgayHuy < 0)
        {
            message = "Số ngày cho phép hủy môn phải lớn hơn hoặc bằng 0.";
            return false;
        }

        if (!thamSoValues.TryGetValue("AD_DKMonNgoaiCTH", out var dkNgoai) || (dkNgoai != "0" && dkNgoai != "1"))
        {
            message = "Cờ cho phép đăng ký ngoài chương trình học chỉ nhận 0 hoặc 1.";
            return false;
        }

        foreach (var (maLm, soTiet) in loaiMonValues)
        {
            if (soTiet <= 0)
            {
                message = $"Định mức số tiết/tín chỉ của loại môn {maLm} phải lớn hơn 0.";
                return false;
            }
            if (!MonHocBUS.Instance.KiemTraDinhMuc(maLm, soTiet, out message))
                return false;
        }

        foreach (var (maDt, tiLe) in doiTuongValues)
        {
            if (tiLe < 0m || tiLe > 1m)
            {
                message = $"Tỷ lệ miễn giảm của đối tượng {maDt} phải nằm trong khoảng 0% đến 100%.";
                return false;
            }
        }

        if (!_dal.GetAllDoiTuong().Any(d => !d.TheoHuyenVungSau &&
                (doiTuongValues.TryGetValue(d.MaDoiTuong, out var moi) ? moi : d.TiLeGiamHocPhi) == 0))
        {
            message = DanhMucBUS.MatMacDinh;
            return false;
        }

        var hocKys = _dal.GetAllHocKy();
        foreach (var (maHk, (mo, dong)) in dangKyValues ?? new Dictionary<string, (DateTime, DateTime)>())
        {
            var hk = hocKys.FirstOrDefault(x => string.Equals(x.MaHocKy, maHk, StringComparison.OrdinalIgnoreCase));
            if (hk == null || !MonHocMoBUS.KiemTraThoiGianDangKy(mo, dong, hk.NgayKetThuc, out _))
            {
                message = $"Thời gian đăng ký học kỳ {maHk} không hợp lệ (yêu cầu Ngày mở ≤ Ngày đóng ≤ Ngày kết thúc học kỳ).";
                return false;
            }
        }

        // Only changed deadlines are validated, so an old row does not block saving the other settings.
        foreach (var (maHk, hanDong) in hanDongValues)
        {
            var hk = hocKys.FirstOrDefault(x => string.Equals(x.MaHocKy, maHk, StringComparison.OrdinalIgnoreCase));
            if (hk == null)
            {
                message = $"Không tìm thấy học kỳ {maHk}.";
                return false;
            }
            if (hk.HanDongHocPhi.Date == hanDong.Date)
                continue;
            var ngayMo = dangKyValues != null && dangKyValues.TryGetValue(maHk, out var dk) ? dk.Mo : hk.NgayMoDangKy;
            if (!MonHocMoBUS.KiemTraHanDongHocPhi(hanDong, ngayMo, hk.NgayKetThuc, out var loi))
            {
                message = $"Học kỳ {maHk}: {loi}";
                return false;
            }
        }

        var ok = _dal.SaveAllTransaction(thamSoValues, loaiMonValues, doiTuongValues, hanDongValues, dangKyValues, donGiaValues);
        // QD1: rates break priority ties and pick the default object.
        if (ok) _svDAL.ApDungDoiTuong();
        if (ok) _monHocDAL.TinhLaiSoTinChi();
        message = ok ? "Đã cập nhật toàn bộ quy định và tham số hệ thống." : "Không thể lưu cấu hình tham số.";
        return ok;
    }

    public bool KhoiPhucMacDinh(out string message)
    {
        var ts = new Dictionary<string, string>
        {
            ["TuoiToiThieu"] = "18",
            ["TuoiToiDa"] = "25",
            ["SoTCToiThieu"] = "10",
            ["SoTCToiDa"] = "24",
            ["SiSoToiThieuMoLop"] = "15",
            ["SiSoToiDaMacDinh"] = "80",
            ["SoHocKyToiDaTrongNam"] = "3",
            ["AD_DKMonNgoaiCTH"] = "0",
            ["SoNgayChoPhepHuyMon"] = "14"
        };
        var lm = new Dictionary<string, int>
        {
            ["LT"] = 15,
            ["TH"] = 30
        };
        var dt = new Dictionary<string, decimal>
        {
            ["LS"] = 0.80m,
            ["TB"] = 0.50m,
            ["VSVX"] = 0.30m,
            ["KUT"] = 0.00m
        };
        foreach (var (maLm, soTiet) in lm)
        {
            if (!MonHocBUS.Instance.KiemTraDinhMuc(maLm, soTiet, out message))
                return false;
        }
        // Semester dates are operating data, not rule defaults: leave them untouched.
        var ok = _dal.SaveAllTransaction(ts, lm, dt, new Dictionary<string, DateTime>(), donGiaValues:
            new Dictionary<string, decimal> { ["LT"] = 27000m, ["TH"] = 37000m });
        if (ok) _svDAL.ApDungDoiTuong();
        if (ok) _monHocDAL.TinhLaiSoTinChi();
        message = ok ? "Đã khôi phục toàn bộ tham số về giá trị mặc định chuẩn." : "Không thể khôi phục tham số mặc định.";
        return ok;
    }

    private static bool TryGetInt(IDictionary<string, string> map, string key, out int value)
    {
        value = 0;
        return map.TryGetValue(key, out var raw) && int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
    }

    private static bool TryGetDecimal(IDictionary<string, string> map, string key, out decimal value)
    {
        value = 0m;
        return map.TryGetValue(key, out var raw) && decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }
}
