using System.Data;

namespace QLDKMH.DTO;

public class PhieuDKMHDTO
{
    public string SoPhieuDK { get; set; } = string.Empty;
    public string MSSV { get; set; } = string.Empty;
    public string MaHocKy { get; set; } = string.Empty;
    public DateTime NgayLap { get; set; }
    public int TongSoTinChi { get; set; }
    public decimal TongHocPhiGoc { get; set; }
    public decimal TiLeGiamApDung { get; set; }
    public decimal TongTienPhaiDong { get; set; }
    public decimal SoTienDaDong { get; set; }
    public decimal SoTienConLai { get; set; }

    // Thuộc tính JOIN hiển thị
    public string? HoTen { get; set; }
    public string? TenNganh { get; set; }
    public string? TenHocKy { get; set; }
    public string? NamHoc { get; set; }
    public DateTime HanDongHocPhi { get; set; }
    public List<CTPhieuDKMHDTO> ChiTiet { get; set; } = new();

    public PhieuDKMHDTO() { }

    public PhieuDKMHDTO(DataRow row)
    {
        SoPhieuDK = DtoRowHelper.GetString(row, "SoPhieuDK");
        MSSV = DtoRowHelper.GetString(row, "MSSV");
        MaHocKy = DtoRowHelper.GetString(row, "MaHocKy");
        NgayLap = DtoRowHelper.GetDateTime(row, "NgayLap");
        TongSoTinChi = DtoRowHelper.GetInt(row, "TongSoTinChi");
        TongHocPhiGoc = DtoRowHelper.GetDecimal(row, "TongHocPhiGoc");
        TiLeGiamApDung = DtoRowHelper.GetDecimal(row, "TiLeGiamApDung");
        TongTienPhaiDong = DtoRowHelper.GetDecimal(row, "TongTienPhaiDong");
        SoTienDaDong = DtoRowHelper.GetDecimal(row, "SoTienDaDong");
        SoTienConLai = DtoRowHelper.GetDecimal(row, "SoTienConLai");

        HoTen = DtoRowHelper.GetNullableString(row, "HoTen");
        TenNganh = DtoRowHelper.GetNullableString(row, "TenNganh");
        TenHocKy = DtoRowHelper.GetNullableString(row, "TenHocKy");
        NamHoc = DtoRowHelper.GetNullableString(row, "NamHoc");
        HanDongHocPhi = DtoRowHelper.GetDateTime(row, "HanDongHocPhi");
    }

    public void CapNhatSoDu(decimal soTienMoiThu)
    {
        SoTienDaDong += soTienMoiThu;
        SoTienConLai = Math.Max(0m, TongTienPhaiDong - SoTienDaDong);
    }
}
