using System.Data;

namespace QLDKMH.DTO;

public class TinhDTO
{
    public string MaTinh { get; set; } = string.Empty;
    public string TenTinh { get; set; } = string.Empty;

    public TinhDTO() { }

    public TinhDTO(DataRow row)
    {
        MaTinh = DtoRowHelper.GetString(row, "MaTinh");
        TenTinh = DtoRowHelper.GetString(row, "TenTinh");
    }
}
