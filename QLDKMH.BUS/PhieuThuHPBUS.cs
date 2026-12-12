using QLDKMH.DAL;

namespace QLDKMH.BUS;

public sealed class PhieuThuHPBUS
{
    private static readonly Lazy<PhieuThuHPBUS> _lazy = new(() => new PhieuThuHPBUS());
    public static PhieuThuHPBUS Instance => _lazy.Value;
    private readonly PhieuThuHPDAL _dal = new();
    private PhieuThuHPBUS() { }
}
