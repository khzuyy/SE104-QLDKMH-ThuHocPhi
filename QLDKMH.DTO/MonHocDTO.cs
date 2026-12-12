using System.Data;

namespace QLDKMH.DTO;

public class MonHocDTO
{
    public string MaMonHoc { get; set; } = string.Empty;
    public string TenMonHoc { get; set; } = string.Empty;
    public string MaLoaiMon { get; set; } = string.Empty;
    public int SoTiet { get; set; }
    public int SoTinChi { get; set; }
    public string? MaMonTienQuyet { get; set; }

    public MonHocDTO() { }

    public MonHocDTO(DataRow row)
    {
        MaMonHoc = DtoRowHelper.GetString(row, "MaMonHoc");
        TenMonHoc = DtoRowHelper.GetString(row, "TenMonHoc");
        MaLoaiMon = DtoRowHelper.GetString(row, "MaLoaiMon");
        SoTiet = DtoRowHelper.GetInt(row, "SoTiet");
        SoTinChi = DtoRowHelper.GetInt(row, "SoTinChi");
        MaMonTienQuyet = DtoRowHelper.GetNullableString(row, "MaMonTienQuyet");
    }
}
