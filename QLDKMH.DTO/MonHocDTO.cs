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

    // Thuộc tính mở rộng khi JOIN LOAIMON / MONHOC tiên quyết
    public string? TenLoaiMon { get; set; }
    public int SoTietTrenMotTC { get; set; }
    public string? TenMonTienQuyet { get; set; }

    public MonHocDTO() { }

    public MonHocDTO(DataRow row)
    {
        MaMonHoc = DtoRowHelper.GetString(row, "MaMonHoc");
        TenMonHoc = DtoRowHelper.GetString(row, "TenMonHoc");
        MaLoaiMon = DtoRowHelper.GetString(row, "MaLoaiMon");
        SoTiet = DtoRowHelper.GetInt(row, "SoTiet");
        SoTinChi = DtoRowHelper.GetInt(row, "SoTinChi");
        MaMonTienQuyet = DtoRowHelper.GetNullableString(row, "MaMonTienQuyet");

        TenLoaiMon = DtoRowHelper.GetNullableString(row, "TenLoaiMon");
        SoTietTrenMotTC = DtoRowHelper.GetInt(row, "SoTietTrenMotTC");
        TenMonTienQuyet = DtoRowHelper.GetNullableString(row, "TenMonTienQuyet");
    }
}
