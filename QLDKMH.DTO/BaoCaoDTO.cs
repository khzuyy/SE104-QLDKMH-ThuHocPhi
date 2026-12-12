using System.Data;

namespace QLDKMH.DTO;

public class BaoCaoDTO
{
    public string MaBaoCao { get; set; } = string.Empty;
    public string MaHocKy { get; set; } = string.Empty;
    public DateTime NgayLapBaoCao { get; set; }
    public string NguoiLap { get; set; } = string.Empty;
    public int TongSoSVNo { get; set; }
    public decimal TongTienNo { get; set; }

    // Thuộc tính JOIN hiển thị
    public string? TenHocKy { get; set; }
    public string? NamHoc { get; set; }
    public List<CTBaoCaoDTO> ChiTiet { get; set; } = new();

    public BaoCaoDTO() { }

    public BaoCaoDTO(DataRow row)
    {
        MaBaoCao = DtoRowHelper.GetString(row, "MaBaoCao");
        MaHocKy = DtoRowHelper.GetString(row, "MaHocKy");
        NgayLapBaoCao = DtoRowHelper.GetDateTime(row, "NgayLapBaoCao");
        NguoiLap = DtoRowHelper.GetString(row, "NguoiLap");
        TongSoSVNo = DtoRowHelper.GetInt(row, "TongSoSVNo");
        TongTienNo = DtoRowHelper.GetDecimal(row, "TongTienNo");

        TenHocKy = DtoRowHelper.GetNullableString(row, "TenHocKy");
        NamHoc = DtoRowHelper.GetNullableString(row, "NamHoc");
    }
}
