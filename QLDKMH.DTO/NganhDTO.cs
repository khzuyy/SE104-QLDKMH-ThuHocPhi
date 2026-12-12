using System.Data;

namespace QLDKMH.DTO;

public class NganhDTO
{
    public string MaNganh { get; set; } = string.Empty;
    public string TenNganh { get; set; } = string.Empty;
    public string MaKhoa { get; set; } = string.Empty;

    public NganhDTO() { }

    public NganhDTO(DataRow row)
    {
        MaNganh = DtoRowHelper.GetString(row, "MaNganh");
        TenNganh = DtoRowHelper.GetString(row, "TenNganh");
        MaKhoa = DtoRowHelper.GetString(row, "MaKhoa");
    }
}
