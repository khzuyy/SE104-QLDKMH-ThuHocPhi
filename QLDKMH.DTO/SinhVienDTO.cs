using System.Data;

namespace QLDKMH.DTO;

public class SinhVienDTO
{
    public string MSSV { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public DateTime NgaySinh { get; set; }
    public string GioiTinh { get; set; } = "Nam";
    public string? DiaChi { get; set; }
    public string MaHuyen { get; set; } = string.Empty;
    public string MaDoiTuong { get; set; } = string.Empty;
    public string MaNganh { get; set; } = string.Empty;

    public SinhVienDTO() { }

    public SinhVienDTO(DataRow row)
    {
        MSSV = DtoRowHelper.GetString(row, "MSSV");
        HoTen = DtoRowHelper.GetString(row, "HoTen");
        NgaySinh = DtoRowHelper.GetDateTime(row, "NgaySinh");
        GioiTinh = DtoRowHelper.GetString(row, "GioiTinh", "Nam");
        DiaChi = DtoRowHelper.GetNullableString(row, "DiaChi");
        MaHuyen = DtoRowHelper.GetString(row, "MaHuyen");
        MaDoiTuong = DtoRowHelper.GetString(row, "MaDoiTuong");
        MaNganh = DtoRowHelper.GetString(row, "MaNganh");
    }
}
