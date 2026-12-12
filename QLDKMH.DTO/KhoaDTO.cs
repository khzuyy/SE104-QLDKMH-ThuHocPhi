using System.Data;

namespace QLDKMH.DTO;

public class KhoaDTO
{
    public string MaKhoa { get; set; } = string.Empty;
    public string TenKhoa { get; set; } = string.Empty;

    public KhoaDTO() { }

    public KhoaDTO(DataRow row)
    {
        MaKhoa = DtoRowHelper.GetString(row, "MaKhoa");
        TenKhoa = DtoRowHelper.GetString(row, "TenKhoa");
    }
}
