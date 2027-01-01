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

    // All priority objects of the student; MaDoiTuong is the applied (highest priority) one.
    public List<string> DsDoiTuong { get; set; } = new();
    // Only the ones declared by a user; the edit form ticks these.
    public List<string> DsKhaiBao { get; set; } = new();

    // Thuộc tính mở rộng khi JOIN danh mục
    public string? TenHuyen { get; set; }
    public string? MaTinh { get; set; }
    public string? TenTinh { get; set; }
    public bool VungSauVungXa { get; set; }
    public string? TenDoiTuong { get; set; }
    public decimal TiLeGiamHocPhi { get; set; }
    public string? MaKhoa { get; set; }
    public string? TenKhoa { get; set; }
    public string? TenNganh { get; set; }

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

        DsDoiTuong = DtoRowHelper.GetString(row, "DsDoiTuong").Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
        DsKhaiBao = DtoRowHelper.GetString(row, "DsKhaiBao").Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

        TenHuyen = DtoRowHelper.GetNullableString(row, "TenHuyen");
        MaTinh = DtoRowHelper.GetNullableString(row, "MaTinh");
        TenTinh = DtoRowHelper.GetNullableString(row, "TenTinh");
        VungSauVungXa = DtoRowHelper.GetBool(row, "VungSauVungXa");
        TenDoiTuong = DtoRowHelper.GetNullableString(row, "TenDoiTuong");
        TiLeGiamHocPhi = DtoRowHelper.GetDecimal(row, "TiLeGiamHocPhi");
        MaKhoa = DtoRowHelper.GetNullableString(row, "MaKhoa");
        TenKhoa = DtoRowHelper.GetNullableString(row, "TenKhoa");
        TenNganh = DtoRowHelper.GetNullableString(row, "TenNganh");
    }
}
