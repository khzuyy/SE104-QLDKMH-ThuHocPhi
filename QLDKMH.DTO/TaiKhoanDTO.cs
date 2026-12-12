using System.Data;

namespace QLDKMH.DTO;

public class TaiKhoanDTO
{
    public string TenDangNhap { get; set; } = string.Empty;
    public string MatKhau { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string MaVaiTro { get; set; } = string.Empty;
    public string? MSSV { get; set; }
    public bool TrangThai { get; set; } = true;
    public string? TenVaiTro { get; set; }

    public TaiKhoanDTO() { }

    public TaiKhoanDTO(DataRow row)
    {
        TenDangNhap = DtoRowHelper.GetString(row, "TenDangNhap");
        MatKhau = DtoRowHelper.GetString(row, "MatKhau");
        HoTen = DtoRowHelper.GetString(row, "HoTen");
        MaVaiTro = DtoRowHelper.GetString(row, "MaVaiTro");
        MSSV = DtoRowHelper.GetNullableString(row, "MSSV");
        TrangThai = DtoRowHelper.GetBool(row, "TrangThai", true);
        TenVaiTro = DtoRowHelper.GetNullableString(row, "TenVaiTro");
    }
}
