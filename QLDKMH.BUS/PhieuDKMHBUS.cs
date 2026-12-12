using QLDKMH.DAL;

namespace QLDKMH.BUS;

public sealed class PhieuDKMHBUS
{
    private static readonly Lazy<PhieuDKMHBUS> _lazy = new(() => new PhieuDKMHBUS());
    public static PhieuDKMHBUS Instance => _lazy.Value;
    private readonly PhieuDKMHDAL _dal = new();
    private PhieuDKMHBUS() { }
}
