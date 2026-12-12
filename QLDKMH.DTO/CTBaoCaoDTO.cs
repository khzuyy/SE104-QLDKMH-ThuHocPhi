using System.Data;

namespace QLDKMH.DTO;

public class CTBaoCaoDTO
{
    public string MaBaoCao { get; set; } = string.Empty;
    public string MSSV { get; set; } = string.Empty;
    public decimal TongHocPhiGoc { get; set; }
    public decimal TongTienPhaiDong { get; set; }
    public decimal SoTienDaDong { get; set; }
    public decimal SoTienConLai { get; set; }
    public string? GhiChuXuLy { get; set; }

    // Thuộc tính JOIN hiển thị
    public string? HoTen { get; set; }
    public string? TenNganh { get; set; }
    public string? TenDoiTuong { get; set; }
    public decimal TiLeGiamHocPhi { get; set; }
    public string? SoPhieuDK { get; set; }

    public CTBaoCaoDTO() { }

    public CTBaoCaoDTO(DataRow row)
    {
        MaBaoCao = DtoRowHelper.GetString(row, "MaBaoCao");
        MSSV = DtoRowHelper.GetString(row, "MSSV");
        TongHocPhiGoc = DtoRowHelper.GetDecimal(row, "TongHocPhiGoc");
        TongTienPhaiDong = DtoRowHelper.GetDecimal(row, "TongTienPhaiDong");
        SoTienDaDong = DtoRowHelper.GetDecimal(row, "SoTienDaDong");
        SoTienConLai = DtoRowHelper.GetDecimal(row, "SoTienConLai");
        GhiChuXuLy = DtoRowHelper.GetNullableString(row, "GhiChuXuLy");

        HoTen = DtoRowHelper.GetNullableString(row, "HoTen");
        TenNganh = DtoRowHelper.GetNullableString(row, "TenNganh");
        TenDoiTuong = DtoRowHelper.GetNullableString(row, "TenDoiTuong");
        TiLeGiamHocPhi = DtoRowHelper.GetDecimal(row, "TiLeGiamHocPhi");
        SoPhieuDK = DtoRowHelper.GetNullableString(row, "SoPhieuDK");
    }
}
