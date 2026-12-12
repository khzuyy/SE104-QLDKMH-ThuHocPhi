using System.Data;

namespace QLDKMH.DTO;

public class ChuongTrinhHocDTO
{
    public int MaCTHoc { get; set; }
    public string MaNganh { get; set; } = string.Empty;
    public string MaMonHoc { get; set; } = string.Empty;
    public byte HocKyCT { get; set; }
    public string? GhiChu { get; set; }

    public ChuongTrinhHocDTO() { }

    public ChuongTrinhHocDTO(DataRow row)
    {
        MaCTHoc = DtoRowHelper.GetInt(row, "MaCTHoc");
        MaNganh = DtoRowHelper.GetString(row, "MaNganh");
        MaMonHoc = DtoRowHelper.GetString(row, "MaMonHoc");
        HocKyCT = DtoRowHelper.GetByte(row, "HocKyCT");
        GhiChu = DtoRowHelper.GetNullableString(row, "GhiChu");
    }
}
