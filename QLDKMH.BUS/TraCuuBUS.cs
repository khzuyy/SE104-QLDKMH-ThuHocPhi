using QLDKMH.DAL;
using QLDKMH.DTO;

namespace QLDKMH.BUS;

public sealed class TraCuuBUS
{
    private static readonly Lazy<TraCuuBUS> _lazy = new(() => new TraCuuBUS());
    public static TraCuuBUS Instance => _lazy.Value;

    private readonly TraCuuDAL _dal = new();

    private TraCuuBUS() { }

    public List<SinhVienDTO> TraCuuSinhVien(string? keyword = null, string? maNganh = null, string? onlyMssv = null, string? maKhoa = null)
        => _dal.TraCuuSinhVien(keyword, maNganh, onlyMssv, maKhoa);

    public List<ChuongTrinhHocDTO> TraCuuChuongTrinhHoc(string? keyword = null, string? maNganh = null, string? maKhoa = null)
        => _dal.TraCuuChuongTrinhHoc(keyword, maNganh, maKhoa);

    public List<PhieuDKMHDTO> TraCuuPhieuDKHP(string? keyword = null, string? maHocKy = null, string? onlyMssv = null)
        => _dal.TraCuuPhieuDKHP(keyword, maHocKy, onlyMssv);

    public List<PhieuThuHPDTO> TraCuuBienLai(string? keyword = null, string? maHocKy = null, string? onlyMssv = null)
        => _dal.TraCuuBienLai(keyword, maHocKy, onlyMssv);

    public List<PhieuDKMHDTO> TraCuuCongNo(string? keyword = null, string? maHocKy = null, string? onlyMssv = null)
        => _dal.TraCuuCongNo(keyword, maHocKy, onlyMssv);
}
