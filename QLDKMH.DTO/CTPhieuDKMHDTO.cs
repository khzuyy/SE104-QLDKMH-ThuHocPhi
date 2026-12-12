using System.Data;

namespace QLDKMH.DTO;

public class CTPhieuDKMHDTO
{
    public string SoPhieuDK { get; set; } = string.Empty;
    public string MaMonMo { get; set; } = string.Empty;
    public int SoTinChi { get; set; }
    public decimal DonGiaTaiThoiDiemDK { get; set; }
    public decimal HocPhiMon { get; set; }

    // Thuộc tính JOIN hiển thị
    public string? MaMonHoc { get; set; }
    public string? TenMonHoc { get; set; }
    public string? MaLoaiMon { get; set; }
    public string? TenLoaiMon { get; set; }

    public CTPhieuDKMHDTO() { }

    public CTPhieuDKMHDTO(DataRow row)
    {
        SoPhieuDK = DtoRowHelper.GetString(row, "SoPhieuDK");
        MaMonMo = DtoRowHelper.GetString(row, "MaMonMo");
        SoTinChi = DtoRowHelper.GetInt(row, "SoTinChi");
        DonGiaTaiThoiDiemDK = DtoRowHelper.GetDecimal(row, "DonGiaTaiThoiDiemDK");
        HocPhiMon = DtoRowHelper.GetDecimal(row, "HocPhiMon");

        MaMonHoc = DtoRowHelper.GetNullableString(row, "MaMonHoc");
        TenMonHoc = DtoRowHelper.GetNullableString(row, "TenMonHoc");
        MaLoaiMon = DtoRowHelper.GetNullableString(row, "MaLoaiMon");
        TenLoaiMon = DtoRowHelper.GetNullableString(row, "TenLoaiMon");
    }

    public decimal TinhThanhTien() => SoTinChi * DonGiaTaiThoiDiemDK;
}
