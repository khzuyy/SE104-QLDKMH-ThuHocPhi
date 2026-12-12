using System.Data;

namespace QLDKMH.DTO;

public class DSMonHocMoDTO
{
    public string MaMonMo { get; set; } = string.Empty;
    public string MaHocKy { get; set; } = string.Empty;
    public string MaMonHoc { get; set; } = string.Empty;
    public int SoLuongToiDa { get; set; }
    public int SoLuongDaDangKy { get; set; }
    public bool TrangThaiMo { get; set; } = true;

    public DSMonHocMoDTO() { }

    public DSMonHocMoDTO(DataRow row)
    {
        MaMonMo = DtoRowHelper.GetString(row, "MaMonMo");
        MaHocKy = DtoRowHelper.GetString(row, "MaHocKy");
        MaMonHoc = DtoRowHelper.GetString(row, "MaMonHoc");
        SoLuongToiDa = DtoRowHelper.GetInt(row, "SoLuongToiDa");
        SoLuongDaDangKy = DtoRowHelper.GetInt(row, "SoLuongDaDangKy");
        TrangThaiMo = DtoRowHelper.GetBool(row, "TrangThaiMo", true);
    }
}
