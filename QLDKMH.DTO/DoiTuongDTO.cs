using System.Data;

namespace QLDKMH.DTO;

public class DoiTuongDTO
{
    public string MaDoiTuong { get; set; } = string.Empty;
    public string TenDoiTuong { get; set; } = string.Empty;
    public decimal TiLeGiamHocPhi { get; set; }

    public DoiTuongDTO() { }

    public DoiTuongDTO(DataRow row)
    {
        MaDoiTuong = DtoRowHelper.GetString(row, "MaDoiTuong");
        TenDoiTuong = DtoRowHelper.GetString(row, "TenDoiTuong");
        TiLeGiamHocPhi = DtoRowHelper.GetDecimal(row, "TiLeGiamHocPhi");
    }
}
