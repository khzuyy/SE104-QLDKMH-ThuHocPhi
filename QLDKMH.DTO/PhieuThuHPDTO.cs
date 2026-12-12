using System.Data;

namespace QLDKMH.DTO;

public class PhieuThuHPDTO
{
    public string SoPhieuThu { get; set; } = string.Empty;
    public string SoPhieuDK { get; set; } = string.Empty;
    public DateTime NgayThu { get; set; }
    public decimal SoTienThu { get; set; }
    public string NguoiThu { get; set; } = string.Empty;
    public string HinhThucThanhToan { get; set; } = "Tiền mặt";

    public PhieuThuHPDTO() { }

    public PhieuThuHPDTO(DataRow row)
    {
        SoPhieuThu = DtoRowHelper.GetString(row, "SoPhieuThu");
        SoPhieuDK = DtoRowHelper.GetString(row, "SoPhieuDK");
        NgayThu = DtoRowHelper.GetDateTime(row, "NgayThu");
        SoTienThu = DtoRowHelper.GetDecimal(row, "SoTienThu");
        NguoiThu = DtoRowHelper.GetString(row, "NguoiThu");
        HinhThucThanhToan = DtoRowHelper.GetString(row, "HinhThucThanhToan", "Tiền mặt");
    }
}
