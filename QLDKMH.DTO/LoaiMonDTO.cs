using System.Data;

namespace QLDKMH.DTO;

public class LoaiMonDTO
{
    public string MaLoaiMon { get; set; } = string.Empty;
    public string TenLoaiMon { get; set; } = string.Empty;
    public int SoTietTrenMotTC { get; set; }

    public decimal DonGiaTinChi { get; set; }

    public LoaiMonDTO() { }

    public LoaiMonDTO(DataRow row)
    {
        MaLoaiMon = DtoRowHelper.GetString(row, "MaLoaiMon");
        TenLoaiMon = DtoRowHelper.GetString(row, "TenLoaiMon");
        SoTietTrenMotTC = DtoRowHelper.GetInt(row, "SoTietTrenMotTC");
        DonGiaTinChi = DtoRowHelper.GetDecimal(row, "DonGiaTinChi");
    }
}
