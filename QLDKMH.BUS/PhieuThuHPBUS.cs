using QLDKMH.DAL;
using QLDKMH.DTO;

namespace QLDKMH.BUS;

public sealed class PhieuThuHPBUS
{
    private static readonly Lazy<PhieuThuHPBUS> _lazy = new(() => new PhieuThuHPBUS());
    public static PhieuThuHPBUS Instance => _lazy.Value;

    private readonly PhieuThuHPDAL _dal = new();

    private PhieuThuHPBUS() { }

    public List<PhieuDKMHDTO> GetCongNoList(string? maHocKy = null, string? keyword = null)
        => _dal.GetCongNoList(maHocKy, keyword);

    public PhieuDKMHDTO? GetPhieuDKBySoPhieu(string soPhieuDK)
        => _dal.GetPhieuDKBySoPhieu(soPhieuDK);

    public List<PhieuThuHPDTO> GetLichSuByPhieuDK(string soPhieuDK)
        => _dal.GetLichSuByPhieuDK(soPhieuDK);

    public bool LapPhieuThu(
        string soPhieuDK,
        decimal soTienThu,
        string hinhThucThanhToan,
        string nguoiThu,
        bool xacNhanDacCach,
        out bool requireOverride,
        out PhieuThuHPDTO? createdReceipt,
        out string message,
        string? lyDoDacCach = null,
        bool laAdmin = false)
    {
        requireOverride = false;
        createdReceipt = null;
        soPhieuDK = (soPhieuDK ?? string.Empty).Trim();
        hinhThucThanhToan = (hinhThucThanhToan ?? string.Empty).Trim();
        nguoiThu = string.IsNullOrWhiteSpace(nguoiThu) ? "Nhân viên Tài vụ" : nguoiThu.Trim();
        if (nguoiThu.Length > 50) nguoiThu = nguoiThu[..50];

        var phieu = _dal.GetPhieuDKBySoPhieu(soPhieuDK);
        if (phieu == null)
        {
            message = "Không tìm thấy phiếu đăng ký học phần.";
            return false;
        }
        if (phieu.SoTienConLai <= 0)
        {
            message = $"Phiếu {phieu.SoPhieuDK} đã hoàn thành đóng học phí.";
            return false;
        }
        if (soTienThu <= 0 || soTienThu != Math.Truncate(soTienThu))
        {
            message = "Số tiền thu phải là số nguyên dương (đồng).";
            return false;
        }
        if (soTienThu > phieu.SoTienConLai)
        {
            message = $"Số tiền thu ({soTienThu:N0} đ) không được vượt quá dư nợ còn lại ({phieu.SoTienConLai:N0} đ).";
            return false;
        }
        if (hinhThucThanhToan != "Tiền mặt" && hinhThucThanhToan != "Chuyển khoản")
        {
            message = "Hình thức thanh toán chỉ nhận 'Tiền mặt' hoặc 'Chuyển khoản'.";
            return false;
        }

        var quaHan = DateTime.Today > phieu.HanDongHocPhi.Date;
        lyDoDacCach = (lyDoDacCach ?? string.Empty).Trim();
        if (lyDoDacCach.Length > 200) lyDoDacCach = lyDoDacCach[..200];

        // QD6-MR: only an administrator may approve a late payment.
        if (quaHan && !laAdmin)
        {
            message = $"Đã quá hạn đóng học phí của {phieu.TenHocKy} ({phieu.HanDongHocPhi:dd/MM/yyyy}). Chỉ Quản trị viên được thu đặc cách.";
            return false;
        }
        if (quaHan && (!xacNhanDacCach || lyDoDacCach.Length == 0))
        {
            requireOverride = true;
            message = $"Đã quá hạn đóng học phí của {phieu.TenHocKy} ({phieu.HanDongHocPhi:dd/MM/yyyy}). Vui lòng xác nhận thu đặc cách quá hạn và ghi rõ lý do.";
            return false;
        }

        var pt = new PhieuThuHPDTO
        {
            SoPhieuDK = phieu.SoPhieuDK,
            NgayThu = DateTime.Now,
            SoTienThu = soTienThu,
            NguoiThu = nguoiThu,
            HinhThucThanhToan = hinhThucThanhToan,
            // The signed-in user who confirms the late payment is recorded as its approver.
            NguoiDuyetDacCach = quaHan ? nguoiThu : null,
            LyDoDacCach = quaHan ? lyDoDacCach : null
        };

        if (!_dal.InsertTransaction(pt, phieu.NamHoc ?? string.Empty, out var txErr))
        {
            message = string.IsNullOrWhiteSpace(txErr) ? "Không thể lập phiếu thu học phí." : txErr;
            return false;
        }

        createdReceipt = _dal.GetLichSuByPhieuDK(phieu.SoPhieuDK).FirstOrDefault(x => x.SoPhieuThu == pt.SoPhieuThu) ?? pt;
        var conLaiSauThu = phieu.SoTienConLai - soTienThu;
        message = $"Đã lập phiếu thu {pt.SoPhieuThu} số tiền {soTienThu:N0} đ. Dư nợ còn lại: {conLaiSauThu:N0} đ.";
        return true;
    }
}
