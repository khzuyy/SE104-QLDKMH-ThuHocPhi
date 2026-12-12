using System.Data;

namespace QLDKMH.DTO;

public class PhieuDKMHDTO
{
    public string SoPhieuDK { get; set; } = string.Empty;
    public string MSSV { get; set; } = string.Empty;
    public string MaHocKy { get; set; } = string.Empty;
    public DateTime NgayLap { get; set; }
    public int TongSoTinChi { get; set; }
    public decimal TongHocPhiGoc { get; set; }
    public decimal TiLeGiamApDung { get; set; }
    public decimal TongTienPhaiDong { get; set; }
    public decimal SoTienDaDong { get; set; }
    public decimal SoTienConLai { get; set; }

    public PhieuDKMHDTO() { }

    public PhieuDKMHDTO(DataRow row)
    {
        SoPhieuDK = DtoRowHelper.GetString(row, "SoPhieuDK");
        MSSV = DtoRowHelper.GetString(row, "MSSV");
        MaHocKy = DtoRowHelper.GetString(row, "MaHocKy");
        NgayLap = DtoRowHelper.GetDateTime(row, "NgayLap");
        TongSoTinChi = DtoRowHelper.GetInt(row, "TongSoTinChi");
        TongHocPhiGoc = DtoRowHelper.GetDecimal(row, "TongHocPhiGoc");
        TiLeGiamApDung = DtoRowHelper.GetDecimal(row, "TiLeGiamApDung");
        TongTienPhaiDong = DtoRowHelper.GetDecimal(row, "TongTienPhaiDong");
        SoTienDaDong = DtoRowHelper.GetDecimal(row, "SoTienDaDong");
        SoTienConLai = DtoRowHelper.GetDecimal(row, "SoTienConLai");
    }

    public void CapNhatSoDu(decimal soTienMoiThu)
    {
        SoTienDaDong += soTienMoiThu;
        SoTienConLai = Math.Max(0m, TongTienPhaiDong - SoTienDaDong);
    }
}
