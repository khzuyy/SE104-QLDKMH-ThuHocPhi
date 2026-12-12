using QLDKMH.DAL;

namespace QLDKMH.BUS;

public sealed class MonHocMoBUS
{
    private static readonly Lazy<MonHocMoBUS> _lazy = new(() => new MonHocMoBUS());
    public static MonHocMoBUS Instance => _lazy.Value;
    private readonly MonHocMoDAL _dal = new();
    private MonHocMoBUS() { }
}
