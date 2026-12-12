using QLDKMH.DAL;

namespace QLDKMH.BUS;

public sealed class TraCuuBUS
{
    private static readonly Lazy<TraCuuBUS> _lazy = new(() => new TraCuuBUS());
    public static TraCuuBUS Instance => _lazy.Value;
    private readonly TraCuuDAL _dal = new();
    private TraCuuBUS() { }
}
