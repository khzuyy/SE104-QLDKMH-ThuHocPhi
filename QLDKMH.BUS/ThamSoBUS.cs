using QLDKMH.DAL;

namespace QLDKMH.BUS;

public sealed class ThamSoBUS
{
    private static readonly Lazy<ThamSoBUS> _lazy = new(() => new ThamSoBUS());
    public static ThamSoBUS Instance => _lazy.Value;
    private readonly ThamSoDAL _dal = new();
    private ThamSoBUS() { }
}
