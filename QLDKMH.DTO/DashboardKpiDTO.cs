namespace QLDKMH.DTO;

public class DashboardKpiDTO
{
    public int TongSinhVien { get; set; }
    public int TongMonHoc { get; set; }
    public int TongMonHocMo { get; set; }
    public int TongPhieuDK { get; set; }
    public decimal TongTienPhaiDong { get; set; }
    public decimal TongTienDaDong { get; set; }
    public decimal TongDuNo { get; set; }
    public int SoSinhVienConNo { get; set; }
    public string HocKyHienTai { get; set; } = "HK1_2627";
    public bool LaSinhVien { get; set; }
    public int SoTinChiDaDangKy { get; set; }
}
