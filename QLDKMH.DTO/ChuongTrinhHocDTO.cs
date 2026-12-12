using System.Data;

namespace QLDKMH.DTO;

public class ChuongTrinhHocDTO
{
    public int MaCTHoc { get; set; }
    public string MaNganh { get; set; } = string.Empty;
    public string MaMonHoc { get; set; } = string.Empty;
    public byte HocKyCT { get; set; }
    public string? GhiChu { get; set; }

    // Thuộc tính JOIN hiển thị
    public string? TenNganh { get; set; }
    public string? MaKhoa { get; set; }
    public string? TenKhoa { get; set; }
    public string? TenMonHoc { get; set; }
    public string? MaLoaiMon { get; set; }
    public string? TenLoaiMon { get; set; }
    public int SoTiet { get; set; }
    public int SoTinChi { get; set; }

    public ChuongTrinhHocDTO() { }

    public ChuongTrinhHocDTO(DataRow row)
    {
        MaCTHoc = DtoRowHelper.GetInt(row, "MaCTHoc");
        MaNganh = DtoRowHelper.GetString(row, "MaNganh");
        MaMonHoc = DtoRowHelper.GetString(row, "MaMonHoc");
        HocKyCT = DtoRowHelper.GetByte(row, "HocKyCT");
        GhiChu = DtoRowHelper.GetNullableString(row, "GhiChu");

        TenNganh = DtoRowHelper.GetNullableString(row, "TenNganh");
        MaKhoa = DtoRowHelper.GetNullableString(row, "MaKhoa");
        TenKhoa = DtoRowHelper.GetNullableString(row, "TenKhoa");
        TenMonHoc = DtoRowHelper.GetNullableString(row, "TenMonHoc");
        MaLoaiMon = DtoRowHelper.GetNullableString(row, "MaLoaiMon");
        TenLoaiMon = DtoRowHelper.GetNullableString(row, "TenLoaiMon");
        SoTiet = DtoRowHelper.GetInt(row, "SoTiet");
        SoTinChi = DtoRowHelper.GetInt(row, "SoTinChi");
    }
}
