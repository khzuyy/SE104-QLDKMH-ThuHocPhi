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

    public string? NguoiDuyetDacCach { get; set; }
    public string? LyDoDacCach { get; set; }

    // Thuộc tính JOIN hiển thị
    public string? MSSV { get; set; }
    public string? HoTen { get; set; }
    public string? MaHocKy { get; set; }
    public string? TenHocKy { get; set; }

    public PhieuThuHPDTO() { }

    public PhieuThuHPDTO(DataRow row)
    {
        SoPhieuThu = DtoRowHelper.GetString(row, "SoPhieuThu");
        SoPhieuDK = DtoRowHelper.GetString(row, "SoPhieuDK");
        NgayThu = DtoRowHelper.GetDateTime(row, "NgayThu");
        SoTienThu = DtoRowHelper.GetDecimal(row, "SoTienThu");
        NguoiThu = DtoRowHelper.GetString(row, "NguoiThu");
        HinhThucThanhToan = DtoRowHelper.GetString(row, "HinhThucThanhToan", "Tiền mặt");

        NguoiDuyetDacCach = DtoRowHelper.GetNullableString(row, "NguoiDuyetDacCach");
        LyDoDacCach = DtoRowHelper.GetNullableString(row, "LyDoDacCach");
        MSSV = DtoRowHelper.GetNullableString(row, "MSSV");
        HoTen = DtoRowHelper.GetNullableString(row, "HoTen");
        MaHocKy = DtoRowHelper.GetNullableString(row, "MaHocKy");
        TenHocKy = DtoRowHelper.GetNullableString(row, "TenHocKy");
    }
}
