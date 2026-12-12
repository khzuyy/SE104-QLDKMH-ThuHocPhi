using System.Data;

namespace QLDKMH.DTO;

public class PhanQuyenDTO
{
    public string MaVaiTro { get; set; } = string.Empty;
    public string TenVaiTro { get; set; } = string.Empty;
    public string? MoTaQuyen { get; set; }

    public PhanQuyenDTO() { }

    public PhanQuyenDTO(DataRow row)
    {
        MaVaiTro = DtoRowHelper.GetString(row, "MaVaiTro");
        TenVaiTro = DtoRowHelper.GetString(row, "TenVaiTro");
        MoTaQuyen = DtoRowHelper.GetNullableString(row, "MoTaQuyen");
    }
}
