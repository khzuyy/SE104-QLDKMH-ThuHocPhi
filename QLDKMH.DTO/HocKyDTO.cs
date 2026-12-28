using System.Data;

namespace QLDKMH.DTO;

public class HocKyDTO
{
    public string MaHocKy { get; set; } = string.Empty;
    public string TenHocKy { get; set; } = string.Empty;
    public string NamHoc { get; set; } = string.Empty;
    public DateTime NgayBatDau { get; set; }
    public DateTime NgayKetThuc { get; set; }
    public DateTime HanDongHocPhi { get; set; }
    public bool LaHocKyChinh { get; set; } = true;
    public DateTime NgayMoDangKy { get; set; }
    public DateTime NgayDongDangKy { get; set; }

    public bool DangMoDangKy => DateTime.Today >= NgayMoDangKy.Date && DateTime.Today <= NgayDongDangKy.Date;

    public HocKyDTO() { }

    public HocKyDTO(DataRow row)
    {
        MaHocKy = DtoRowHelper.GetString(row, "MaHocKy");
        TenHocKy = DtoRowHelper.GetString(row, "TenHocKy");
        NamHoc = DtoRowHelper.GetString(row, "NamHoc");
        NgayBatDau = DtoRowHelper.GetDateTime(row, "NgayBatDau");
        NgayKetThuc = DtoRowHelper.GetDateTime(row, "NgayKetThuc");
        HanDongHocPhi = DtoRowHelper.GetDateTime(row, "HanDongHocPhi");
        LaHocKyChinh = DtoRowHelper.GetBool(row, "LaHocKyChinh", true);
        NgayMoDangKy = DtoRowHelper.GetDateTime(row, "NgayMoDangKy");
        NgayDongDangKy = DtoRowHelper.GetDateTime(row, "NgayDongDangKy");
    }
}
