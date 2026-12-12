using QLDKMH.DAL;
using QLDKMH.DTO;

namespace QLDKMH.BUS;

public sealed class BaoCaoBUS
{
    private static readonly Lazy<BaoCaoBUS> _lazy = new(() => new BaoCaoBUS());
    public static BaoCaoBUS Instance => _lazy.Value;

    private readonly BaoCaoDAL _baoCaoDAL = new();

    private BaoCaoBUS() { }

    public HocKyDTO? GetActiveHocKy()
        => _baoCaoDAL.GetActiveHocKy();

    public DashboardKpiDTO GetDashboardKpi(string? mssv = null)
        => _baoCaoDAL.GetDashboardKpi(mssv);
}
