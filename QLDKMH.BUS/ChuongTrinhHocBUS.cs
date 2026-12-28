using QLDKMH.DAL;
using QLDKMH.DTO;

namespace QLDKMH.BUS;

public sealed class ChuongTrinhHocBUS
{
    private static readonly Lazy<ChuongTrinhHocBUS> _lazy = new(() => new ChuongTrinhHocBUS());
    public static ChuongTrinhHocBUS Instance => _lazy.Value;

    private readonly ChuongTrinhHocDAL _dal = new();
    private readonly MonHocDAL _monHocDAL = new();

    private static readonly string[] GhiChuHopLe = { "Bắt buộc", "Tự chọn" };
    private const string GhiChuKhongHopLe = "Ghi chú chỉ nhận \"Bắt buộc\" hoặc \"Tự chọn\".";

    private ChuongTrinhHocBUS() { }

    public List<ChuongTrinhHocDTO> GetList(string? maKhoa = null, string? maNganh = null, byte? hocKyCT = null, string? keyword = null)
        => _dal.GetList(maKhoa, maNganh, hocKyCT, keyword);

    public bool ThemMonVaoCTH(ChuongTrinhHocDTO cth, out string message)
    {
        cth.MaNganh = (cth.MaNganh ?? string.Empty).Trim();
        cth.MaMonHoc = (cth.MaMonHoc ?? string.Empty).Trim();
        cth.GhiChu = string.IsNullOrWhiteSpace(cth.GhiChu) ? null : cth.GhiChu.Trim();

        if (string.IsNullOrWhiteSpace(cth.MaNganh) || string.IsNullOrWhiteSpace(cth.MaMonHoc))
        {
            message = "Vui lòng chọn đầy đủ Ngành học và Môn học.";
            return false;
        }
        if (cth.HocKyCT < 1 || cth.HocKyCT > 8)
        {
            message = "Học kỳ chương trình phải từ 1 đến 8.";
            return false;
        }
        if (cth.GhiChu != null && !GhiChuHopLe.Contains(cth.GhiChu))
        {
            message = GhiChuKhongHopLe;
            return false;
        }
        if (!_monHocDAL.Exists(cth.MaMonHoc))
        {
            message = $"Không tìm thấy môn học {cth.MaMonHoc}.";
            return false;
        }
        if (_dal.Exists(cth.MaNganh, cth.MaMonHoc))
        {
            message = $"Môn học {cth.MaMonHoc} đã có trong chương trình học của ngành {cth.MaNganh}.";
            return false;
        }

        var ok = _dal.Insert(cth);
        message = ok ? $"Đã thêm môn {cth.MaMonHoc} vào học kỳ {cth.HocKyCT} của ngành {cth.MaNganh}." : "Không thể thêm môn vào chương trình học.";
        return ok;
    }

    public bool CapNhatCTH(int maCTHoc, byte hocKyCT, string? ghiChu, out string message)
    {
        if (hocKyCT < 1 || hocKyCT > 8)
        {
            message = "Học kỳ chương trình phải từ 1 đến 8.";
            return false;
        }
        if (_dal.GetById(maCTHoc) == null)
        {
            message = "Không tìm thấy mục chương trình học cần cập nhật.";
            return false;
        }

        var cleanNote = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim();
        if (cleanNote != null && !GhiChuHopLe.Contains(cleanNote))
        {
            message = GhiChuKhongHopLe;
            return false;
        }

        var ok = _dal.Update(maCTHoc, hocKyCT, cleanNote);
        message = ok ? "Đã cập nhật thông tin môn trong chương trình học." : "Không thể cập nhật chương trình học.";
        return ok;
    }

    public bool XoaMonKhoiCTH(int maCTHoc, out string message)
    {
        var cth = _dal.GetById(maCTHoc);
        if (cth == null)
        {
            message = "Không tìm thấy mục chương trình học cần xóa.";
            return false;
        }
        if (_dal.HasOpenClass(cth.MaMonHoc, DateTime.Today))
        {
            message = $"Không thể xóa: môn {cth.MaMonHoc} đang có lớp mở trong học kỳ chưa kết thúc.";
            return false;
        }

        var ok = _dal.Delete(maCTHoc);
        message = ok ? "Đã xóa môn học khỏi khung chương trình." : "Không thể xóa môn khỏi chương trình học.";
        return ok;
    }
}
