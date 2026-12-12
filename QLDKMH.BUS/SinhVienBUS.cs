using QLDKMH.DAL;

namespace QLDKMH.BUS;

public sealed class SinhVienBUS
{
    private static readonly Lazy<SinhVienBUS> _lazy = new(() => new SinhVienBUS());
    public static SinhVienBUS Instance => _lazy.Value;
    private readonly SinhVienDAL _dal = new();
    private SinhVienBUS() { }
}
