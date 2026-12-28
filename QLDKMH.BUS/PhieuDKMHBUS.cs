using QLDKMH.DAL;
using QLDKMH.DTO;

namespace QLDKMH.BUS;

public sealed class PhieuDKMHBUS
{
    private static readonly Lazy<PhieuDKMHBUS> _lazy = new(() => new PhieuDKMHBUS());
    public static PhieuDKMHBUS Instance => _lazy.Value;

    private readonly PhieuDKMHDAL _dal = new();
    private readonly SinhVienDAL _svDAL = new();
    private readonly MonHocMoDAL _mmDAL = new();
    private readonly ChuongTrinhHocDAL _cthDAL = new();
    private readonly ThamSoDAL _tsDAL = new();

    private PhieuDKMHBUS() { }

    public PhieuDKMHDTO? GetByMSSVAndHocKy(string mssv, string maHocKy)
        => _dal.GetByMSSVAndHocKy(mssv, maHocKy);

    public HashSet<string> GetMonHocDaDangKyKyTruoc(string mssv, string maHocKy)
        => _dal.GetPreviousRegisteredMonHocIds(mssv, maHocKy);

    public void GetQuyDinhDangKy(
        out int minTc,
        out int maxTc,
        out decimal donGiaLt,
        out decimal donGiaTh,
        out bool choPhepNgoaiCth,
        out int soNgayHuy)
    {
        minTc = int.TryParse(_tsDAL.GetGiaTri("SoTCToiThieu"), out var mn) ? mn : 10;
        maxTc = int.TryParse(_tsDAL.GetGiaTri("SoTCToiDa"), out var mx) ? mx : 24;
        donGiaLt = decimal.TryParse(_tsDAL.GetGiaTri("DonGiaTinChiLT"), out var lt) ? lt : 27000m;
        donGiaTh = decimal.TryParse(_tsDAL.GetGiaTri("DonGiaTinChiTH"), out var th) ? th : 37000m;
        choPhepNgoaiCth = (_tsDAL.GetGiaTri("AD_DKMonNgoaiCTH") ?? "0") == "1";
        soNgayHuy = int.TryParse(_tsDAL.GetGiaTri("SoNgayChoPhepHuyMon"), out var ng) ? ng : 14;
    }

    private static string NgoaiThoiGianDangKy(HocKyDTO hk)
        => hk.NgayMoDangKy == default
            ? $"{hk.TenHocKy} ({hk.NamHoc}) chưa mở đăng ký học phần."
            : $"Ngoài thời gian đăng ký của {hk.TenHocKy} ({hk.NamHoc}): từ {hk.NgayMoDangKy:dd/MM/yyyy} đến {hk.NgayDongDangKy:dd/MM/yyyy}.";

    public bool HuyPhieuDKMH(string mssv, string maHocKy, out string message)
    {
        var hk = _mmDAL.GetHocKyById((maHocKy ?? string.Empty).Trim());
        var phieu = hk == null ? null : _dal.GetByMSSVAndHocKy((mssv ?? string.Empty).Trim(), hk.MaHocKy);
        if (hk == null || phieu == null)
        {
            message = "Không tìm thấy phiếu đăng ký học phần cần hủy.";
            return false;
        }
        if (!hk.DangMoDangKy)
        {
            message = NgoaiThoiGianDangKy(hk);
            return false;
        }

        GetQuyDinhDangKy(out _, out _, out _, out _, out _, out var soNgayHuy);
        if (QuaHanHuy(hk, soNgayHuy))
        {
            message = $"Đã quá thời hạn cho phép hủy phiếu ({soNgayHuy} ngày kể từ ngày mở đăng ký {hk.NgayMoDangKy:dd/MM/yyyy}).";
            return false;
        }

        if (!_dal.CancelRegistrationTransaction(phieu.SoPhieuDK))
        {
            message = $"Không thể hủy phiếu {phieu.SoPhieuDK} vì đã có khoản học phí được thu.";
            return false;
        }

        message = $"Đã hủy phiếu đăng ký {phieu.SoPhieuDK}.";
        return true;
    }

    private static bool QuaHanHuy(HocKyDTO hk, int soNgayHuy)
        => (DateTime.Today - hk.NgayMoDangKy.Date).TotalDays > soNgayHuy;

    public bool LuuPhieuDKMH(
        string mssv,
        string maHocKy,
        IEnumerable<string> selectedMaMonMos,
        bool isStudentActor,
        out PhieuDKMHDTO? savedPhieu,
        out string message)
    {
        savedPhieu = null;
        mssv = (mssv ?? string.Empty).Trim();
        maHocKy = (maHocKy ?? string.Empty).Trim();

        var sv = _svDAL.GetByMSSV(mssv);
        if (sv == null)
        {
            message = "Không tìm thấy hồ sơ sinh viên.";
            return false;
        }

        var hk = _mmDAL.GetHocKyById(maHocKy);
        if (hk == null)
        {
            message = "Không tìm thấy học kỳ đã chọn.";
            return false;
        }

        if (!hk.DangMoDangKy)
        {
            message = NgoaiThoiGianDangKy(hk);
            return false;
        }

        var distinctIds = (selectedMaMonMos ?? Array.Empty<string>())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (distinctIds.Count == 0)
        {
            message = "Vui lòng chọn ít nhất một lớp học phần để đăng ký.";
            return false;
        }

        GetQuyDinhDangKy(out var minTc, out var maxTc, out var donGiaLt, out var donGiaTh, out var choPhepNgoaiCth, out var soNgayHuy);

        var existing = _dal.GetByMSSVAndHocKy(mssv, maHocKy);
        var isUpdate = existing != null;

        var cthSet = _cthDAL.GetMonHocIdsByNganh(sv.MaNganh);
        var prevMonHocIds = _dal.GetPreviousRegisteredMonHocIds(mssv, maHocKy);

        var selectedClasses = new List<DSMonHocMoDTO>();
        foreach (var maMM in distinctIds)
        {
            var mm = _mmDAL.GetById(maMM);
            if (mm == null || !string.Equals(mm.MaHocKy, maHocKy, StringComparison.OrdinalIgnoreCase))
            {
                message = $"Lớp học phần {maMM} không tồn tại trong học kỳ {maHocKy}.";
                return false;
            }
            if (!choPhepNgoaiCth && !cthSet.Contains(mm.MaMonHoc))
            {
                message = $"Môn học {mm.MaMonHoc} ({mm.TenMonHoc}) không thuộc chương trình đào tạo của ngành {sv.TenNganh}.";
                return false;
            }
            selectedClasses.Add(mm);
        }

        // Prerequisites count only if registered in an earlier semester.
        foreach (var mm in selectedClasses)
        {
            if (!string.IsNullOrWhiteSpace(mm.MaMonTienQuyet) &&
                !prevMonHocIds.Contains(mm.MaMonTienQuyet))
            {
                message = $"Môn {mm.MaMonHoc} ({mm.TenMonHoc}) yêu cầu môn tiên quyết {mm.MaMonTienQuyet} đã đăng ký ở học kỳ trước.";
                return false;
            }
        }

        // Kept lines stay frozen (credits and unit price); only new lines use the current values.
        var oldLines = existing?.ChiTiet.ToDictionary(c => c.MaMonMo, StringComparer.OrdinalIgnoreCase)
            ?? new Dictionary<string, CTPhieuDKMHDTO>(StringComparer.OrdinalIgnoreCase);

        var chiTietMoi = new List<CTPhieuDKMHDTO>(selectedClasses.Count);
        foreach (var mm in selectedClasses)
        {
            if (!oldLines.TryGetValue(mm.MaMonMo, out var line))
            {
                var unitPrice = string.Equals(mm.MaLoaiMon, "TH", StringComparison.OrdinalIgnoreCase) ? donGiaTh : donGiaLt;
                line = new CTPhieuDKMHDTO
                {
                    MaMonMo = mm.MaMonMo,
                    SoTinChi = mm.SoTinChi,
                    DonGiaTaiThoiDiemDK = unitPrice,
                    HocPhiMon = mm.SoTinChi * unitPrice
                };
            }
            chiTietMoi.Add(line);
        }
        var tongGoc = chiTietMoi.Sum(x => x.HocPhiMon);

        var tongTc = chiTietMoi.Sum(x => x.SoTinChi);
        if (tongTc < minTc || tongTc > maxTc)
        {
            message = $"Tổng số tín chỉ đăng ký ({tongTc} TC) phải nằm trong quy định {minTc}–{maxTc} tín chỉ.";
            return false;
        }

        if (isUpdate && existing != null)
        {
            var oldSet = existing.ChiTiet.Select(x => x.MaMonMo).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var hasRemoved = oldSet.Any(oldId => !distinctIds.Contains(oldId, StringComparer.OrdinalIgnoreCase));
            if (hasRemoved && isStudentActor)
            {
                if (QuaHanHuy(hk, soNgayHuy))
                {
                    message = $"Đã quá thời hạn cho phép hủy môn ({soNgayHuy} ngày kể từ ngày mở đăng ký {hk.NgayMoDangKy:dd/MM/yyyy}).";
                    return false;
                }
            }
        }

        var tiLeGiam = isUpdate && existing != null ? existing.TiLeGiamApDung : sv.TiLeGiamHocPhi;
        var tongPhaiDong = Math.Round(tongGoc * (1m - tiLeGiam), 0, MidpointRounding.AwayFromZero);

        if (isUpdate && existing != null && tongPhaiDong < existing.SoTienDaDong)
        {
            message = $"Học phí mới ({tongPhaiDong:N0} đ) nhỏ hơn số tiền đã đóng ({existing.SoTienDaDong:N0} đ). Không thể hủy bớt môn đã thanh toán.";
            return false;
        }

        var phieu = new PhieuDKMHDTO
        {
            SoPhieuDK = existing?.SoPhieuDK ?? string.Empty, // new slips are numbered inside the transaction
            NamHoc = hk.NamHoc,
            MSSV = sv.MSSV,
            MaHocKy = hk.MaHocKy,
            TongSoTinChi = tongTc,
            TongHocPhiGoc = tongGoc,
            TiLeGiamApDung = tiLeGiam,
            TongTienPhaiDong = tongPhaiDong
        };

        if (!_dal.SaveRegistrationTransaction(phieu, chiTietMoi, isUpdate, out var txErr))
        {
            message = string.IsNullOrWhiteSpace(txErr) ? "Không thể lưu phiếu đăng ký học phần." : txErr;
            return false;
        }

        savedPhieu = _dal.GetByMSSVAndHocKy(sv.MSSV, hk.MaHocKy);
        message = isUpdate
            ? $"Đã cập nhật phiếu đăng ký {phieu.SoPhieuDK} ({tongTc} TC, phải đóng {tongPhaiDong:N0} đ)."
            : $"Đã lập phiếu đăng ký {phieu.SoPhieuDK} thành công ({tongTc} TC, phải đóng {tongPhaiDong:N0} đ).";
        return true;
    }
}
