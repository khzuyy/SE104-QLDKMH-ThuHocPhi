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

    public BaoCaoDTO() { }

    public BaoCaoDTO(DataRow row)
    {
        MaBaoCao = DtoRowHelper.GetString(row, "MaBaoCao");
        MaHocKy = DtoRowHelper.GetString(row, "MaHocKy");
        NgayLapBaoCao = DtoRowHelper.GetDateTime(row, "NgayLapBaoCao");
        NguoiLap = DtoRowHelper.GetString(row, "NguoiLap");
        TongSoSVNo = DtoRowHelper.GetInt(row, "TongSoSVNo");
        TongTienNo = DtoRowHelper.GetDecimal(row, "TongTienNo");
    }
}
