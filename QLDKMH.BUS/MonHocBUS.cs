using QLDKMH.DAL;

namespace QLDKMH.BUS;

public sealed class MonHocBUS
{
    private static readonly Lazy<MonHocBUS> _lazy = new(() => new MonHocBUS());
    public static MonHocBUS Instance => _lazy.Value;
    private readonly MonHocDAL _dal = new();
    private MonHocBUS() { }
}
