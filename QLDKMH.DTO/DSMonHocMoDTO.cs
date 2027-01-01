using System.Data;

namespace QLDKMH.DTO;

public class DSMonHocMoDTO
{
    public string MaMonMo { get; set; } = string.Empty;
    public string MaHocKy { get; set; } = string.Empty;
    public string MaMonHoc { get; set; } = string.Empty;
    public int SoLuongToiDa { get; set; }
    public int SoLuongDaDangKy { get; set; }
    public bool TrangThaiMo { get; set; } = true;

    // Thuộc tính JOIN hiển thị
    public string? TenHocKy { get; set; }
    public string? NamHoc { get; set; }
    public string? TenMonHoc { get; set; }
    public string? MaLoaiMon { get; set; }
    public string? TenLoaiMon { get; set; }
    public decimal DonGiaTinChi { get; set; }
    public int SoTiet { get; set; }
    public int SoTinChi { get; set; }
    public string? MaMonTienQuyet { get; set; }
    public bool ThuocChuongTrinhHoc { get; set; }

    public DSMonHocMoDTO() { }

    public DSMonHocMoDTO(DataRow row)
    {
        MaMonMo = DtoRowHelper.GetString(row, "MaMonMo");
        MaHocKy = DtoRowHelper.GetString(row, "MaHocKy");
        MaMonHoc = DtoRowHelper.GetString(row, "MaMonHoc");
        SoLuongToiDa = DtoRowHelper.GetInt(row, "SoLuongToiDa");
        SoLuongDaDangKy = DtoRowHelper.GetInt(row, "SoLuongDaDangKy");
        TrangThaiMo = DtoRowHelper.GetBool(row, "TrangThaiMo", true);

        TenHocKy = DtoRowHelper.GetNullableString(row, "TenHocKy");
        NamHoc = DtoRowHelper.GetNullableString(row, "NamHoc");
        TenMonHoc = DtoRowHelper.GetNullableString(row, "TenMonHoc");
        MaLoaiMon = DtoRowHelper.GetNullableString(row, "MaLoaiMon");
        TenLoaiMon = DtoRowHelper.GetNullableString(row, "TenLoaiMon");
        DonGiaTinChi = DtoRowHelper.GetDecimal(row, "DonGiaTinChi");
        SoTiet = DtoRowHelper.GetInt(row, "SoTiet");
        SoTinChi = DtoRowHelper.GetInt(row, "SoTinChi");
        MaMonTienQuyet = DtoRowHelper.GetNullableString(row, "MaMonTienQuyet");
        ThuocChuongTrinhHoc = DtoRowHelper.GetBool(row, "ThuocChuongTrinhHoc");
    }
}
