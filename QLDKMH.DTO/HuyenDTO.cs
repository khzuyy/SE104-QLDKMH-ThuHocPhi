using System.Data;

namespace QLDKMH.DTO;

public class HuyenDTO
{
    public string MaHuyen { get; set; } = string.Empty;
    public string TenHuyen { get; set; } = string.Empty;
    public string MaTinh { get; set; } = string.Empty;
    public bool VungSauVungXa { get; set; }

    public HuyenDTO() { }

    public HuyenDTO(DataRow row)
    {
        MaHuyen = DtoRowHelper.GetString(row, "MaHuyen");
        TenHuyen = DtoRowHelper.GetString(row, "TenHuyen");
        MaTinh = DtoRowHelper.GetString(row, "MaTinh");
        VungSauVungXa = DtoRowHelper.GetBool(row, "VungSauVungXa");
    }
}
