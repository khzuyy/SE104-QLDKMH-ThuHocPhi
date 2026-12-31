using QLDKMH.DAL;
using QLDKMH.DTO;

namespace QLDKMH.BUS;

public sealed class MonHocBUS
{
    private static readonly Lazy<MonHocBUS> _lazy = new(() => new MonHocBUS());
    public static MonHocBUS Instance => _lazy.Value;

    private readonly MonHocDAL _dal = new();

    private MonHocBUS() { }

    public List<MonHocDTO> GetList(string? keyword = null, string? maLoaiMon = null)
        => _dal.GetList(keyword, maLoaiMon);

    public byte[] XuatExcel(string? keyword, string? maLoaiMon)
        => ExcelBUS.Xuat("Mon hoc",
            new[] { "Mã môn", "Tên môn", "Loại môn", "Số tiết", "Số tín chỉ", "Môn tiên quyết" },
            _dal.GetList(keyword, maLoaiMon).Select(m => new object?[]
            {
                m.MaMonHoc, m.TenMonHoc, m.TenLoaiMon, m.SoTiet, m.SoTinChi, m.MaMonTienQuyet
            }));

    public MonHocDTO? GetById(string maMonHoc) => _dal.GetById(maMonHoc);

    public List<LoaiMonDTO> GetAllLoaiMon() => _dal.GetAllLoaiMon();

    public bool TinhSoTinChi(int soTiet, string maLoaiMon, out int soTinChi, out string error)
    {
        soTinChi = 0;
        error = string.Empty;

        if (soTiet <= 0)
        {
            error = "Số tiết phải lớn hơn 0.";
            return false;
        }

        var loai = _dal.GetLoaiMonById(maLoaiMon);
        if (loai == null || loai.SoTietTrenMotTC <= 0)
        {
            error = "Loại môn học không hợp lệ.";
            return false;
        }

        if (soTiet % loai.SoTietTrenMotTC != 0)
        {
            error = $"Số tiết ({soTiet}) phải chia hết cho định mức của môn {loai.TenLoaiMon} ({loai.SoTietTrenMotTC} tiết/tín chỉ).";
            return false;
        }

        soTinChi = soTiet / loai.SoTietTrenMotTC;
        return true;
    }

    // QD2: a new norm must still divide the periods of every existing course of that type.
    public bool KiemTraDinhMuc(string maLoaiMon, int soTiet, out string message)
    {
        var lech = _dal.GetList(maLoaiMon: maLoaiMon).Where(m => m.SoTiet % soTiet != 0).Select(m => m.MaMonHoc).ToList();
        message = lech.Count == 0
            ? string.Empty
            : $"Không thể đổi định mức loại môn {maLoaiMon} thành {soTiet} tiết/tín chỉ vì số tiết của các môn {string.Join(", ", lech)} không chia hết.";
        return lech.Count == 0;
    }

    private bool CreatesPrerequisiteCycle(string maMonHoc, string? maTienQuyet)
    {
        if (string.IsNullOrWhiteSpace(maTienQuyet))
            return false;
        if (string.Equals(maMonHoc, maTienQuyet, StringComparison.OrdinalIgnoreCase))
            return true;

        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { maMonHoc };
        var currentCode = maTienQuyet;
        for (var hop = 0; hop < 50 && !string.IsNullOrWhiteSpace(currentCode); hop++)
        {
            if (!visited.Add(currentCode))
                return true;

            var parent = _dal.GetById(currentCode);
            currentCode = parent?.MaMonTienQuyet;
        }
        return false;
    }

    private bool ValidateMonHoc(MonHocDTO mh, out string error)
    {
        mh.MaMonHoc = (mh.MaMonHoc ?? string.Empty).Trim().ToUpperInvariant();
        mh.TenMonHoc = (mh.TenMonHoc ?? string.Empty).Trim();
        mh.MaMonTienQuyet = string.IsNullOrWhiteSpace(mh.MaMonTienQuyet) ? null : mh.MaMonTienQuyet.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(mh.MaMonHoc) || mh.MaMonHoc.Length > 10)
        {
            error = "Mã môn học không được để trống và tối đa 10 ký tự.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(mh.TenMonHoc))
        {
            error = "Tên môn học không được để trống.";
            return false;
        }
        if (!TinhSoTinChi(mh.SoTiet, mh.MaLoaiMon, out var soTc, out error))
            return false;

        mh.SoTinChi = soTc;

        if (mh.MaMonTienQuyet != null)
        {
            if (!_dal.Exists(mh.MaMonTienQuyet))
            {
                error = $"Môn tiên quyết {mh.MaMonTienQuyet} không tồn tại.";
                return false;
            }
            if (CreatesPrerequisiteCycle(mh.MaMonHoc, mh.MaMonTienQuyet))
            {
                error = "Môn tiên quyết không hợp lệ (tự tham chiếu hoặc tạo vòng lặp tiên quyết).";
                return false;
            }
        }

        return true;
    }

    public bool ThemMonHoc(MonHocDTO mh, out string message)
    {
        if (!ValidateMonHoc(mh, out message))
            return false;

        if (_dal.Exists(mh.MaMonHoc))
        {
            message = $"Mã môn học {mh.MaMonHoc} đã tồn tại.";
            return false;
        }

        var ok = _dal.Insert(mh);
        message = ok ? $"Đã thêm môn học {mh.MaMonHoc} — {mh.TenMonHoc} ({mh.SoTinChi} tín chỉ)." : "Không thể thêm môn học.";
        return ok;
    }

    public bool CapNhatMonHoc(MonHocDTO mh, out string message)
    {
        if (!ValidateMonHoc(mh, out message))
            return false;

        if (!_dal.Exists(mh.MaMonHoc))
        {
            message = $"Không tìm thấy môn học {mh.MaMonHoc} để cập nhật.";
            return false;
        }

        var ok = _dal.Update(mh);
        message = ok ? $"Đã cập nhật môn học {mh.MaMonHoc} ({mh.SoTinChi} tín chỉ)." : "Không thể cập nhật môn học.";
        return ok;
    }

    public bool XoaMonHoc(string maMonHoc, out string message)
    {
        maMonHoc = (maMonHoc ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(maMonHoc) || !_dal.Exists(maMonHoc))
        {
            message = "Không tìm thấy môn học cần xóa.";
            return false;
        }

        if (_dal.HasRelatedRecords(maMonHoc))
        {
            message = $"Không thể xóa môn học {maMonHoc} vì đang nằm trong chương trình học, lớp mở hoặc làm môn tiên quyết của môn khác.";
            return false;
        }

        var ok = _dal.Delete(maMonHoc);
        message = ok ? $"Đã xóa môn học {maMonHoc}." : "Không thể xóa môn học.";
        return ok;
    }
}
