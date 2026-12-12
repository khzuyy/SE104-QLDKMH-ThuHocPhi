using QLDKMH.DAL;

namespace QLDKMH.BUS;

public sealed class ChuongTrinhHocBUS
{
    private static readonly Lazy<ChuongTrinhHocBUS> _lazy = new(() => new ChuongTrinhHocBUS());
    public static ChuongTrinhHocBUS Instance => _lazy.Value;
    private readonly ChuongTrinhHocDAL _dal = new();
    private ChuongTrinhHocBUS() { }
}
