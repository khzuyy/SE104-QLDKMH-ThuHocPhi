using System.Data;

namespace QLDKMH.DTO;

public class ThamSoDTO
{
    public string TenThamSo { get; set; } = string.Empty;
    public string GiaTri { get; set; } = string.Empty;
    public string KieuDuLieu { get; set; } = string.Empty;
    public string? DonViTinh { get; set; }
    public DateTime NgayCapNhat { get; set; }
    public string? GiaiThich { get; set; }

    public ThamSoDTO() { }

    public ThamSoDTO(DataRow row)
    {
        TenThamSo = DtoRowHelper.GetString(row, "TenThamSo");
        GiaTri = DtoRowHelper.GetString(row, "GiaTri");
        KieuDuLieu = DtoRowHelper.GetString(row, "KieuDuLieu");
        DonViTinh = DtoRowHelper.GetNullableString(row, "DonViTinh");
        NgayCapNhat = DtoRowHelper.GetDateTime(row, "NgayCapNhat");
        GiaiThich = DtoRowHelper.GetNullableString(row, "GiaiThich");
    }
}
