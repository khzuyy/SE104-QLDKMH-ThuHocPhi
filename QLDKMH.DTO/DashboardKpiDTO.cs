namespace QLDKMH.DTO;

public class DashboardMonDaDKItem
{
    public string MaMonHoc { get; set; } = string.Empty;
    public string TenMonHoc { get; set; } = string.Empty;
    public string TenLoaiMon { get; set; } = string.Empty;
    public int SoTinChi { get; set; }
    public decimal DonGia { get; set; }
    public decimal HocPhiMon { get; set; }
}

public class DashboardBienLaiItem
{
    public string SoPhieuThu { get; set; } = string.Empty;
    public DateTime NgayThu { get; set; }
    public decimal SoTienThu { get; set; }
    public string HinhThucThanhToan { get; set; } = string.Empty;
}

public class DashboardCongNoItem
{
    public string MSSV { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string TenNganh { get; set; } = string.Empty;
    public int TongSoTinChi { get; set; }
    public decimal TongTienPhaiDong { get; set; }
    public decimal SoTienDaDong { get; set; }
    public decimal SoTienConLai { get; set; }
}

public class DashboardLopMoItem
{
    public string MaMonMo { get; set; } = string.Empty;
    public string MaMonHoc { get; set; } = string.Empty;
    public string TenMonHoc { get; set; } = string.Empty;
    public int SoLuongDaDangKy { get; set; }
    public int SoLuongToiDa { get; set; }
    public bool TrangThaiMo { get; set; }
}

public class DashboardKpiDTO
{
    public int TongSinhVien { get; set; }
    public int TongKhoa { get; set; }
    public int TongMonHoc { get; set; }
    public int TongMonHocMo { get; set; }
    public int TongPhieuDK { get; set; }
    public decimal TongTienPhaiDong { get; set; }
    public decimal TongTienDaDong { get; set; }
    public decimal TongDuNo { get; set; }
    public int SoSinhVienConNo { get; set; }

    public string HocKyHienTai { get; set; } = "HK1_2627";
    public string TenHocKy { get; set; } = "Học kỳ I";
    public string NamHoc { get; set; } = "2026-2027";
    public DateTime HanDongHocPhi { get; set; } = new(2026, 10, 30);

    public bool LaSinhVien { get; set; }
    public int SoTinChiDaDangKy { get; set; }

    public string TuoiToiThieu { get; set; } = "18";
    public string TuoiToiDa { get; set; } = "25";
    public string SoTCToiThieu { get; set; } = "10";
    public string SoTCToiDa { get; set; } = "24";
    public string SiSoToiThieuMoLop { get; set; } = "15";
    public string SiSoToiDaMacDinh { get; set; } = "80";
    public decimal DonGiaLT { get; set; } = 27000m;
    public decimal DonGiaTH { get; set; } = 37000m;
    public int DinhMucLT { get; set; } = 15;
    public int DinhMucTH { get; set; } = 30;
    public string TomTatMienGiam { get; set; } = "80% / 50% / 30% / 0%";

    public List<DashboardMonDaDKItem> MonDaDangKy { get; set; } = new();
    public List<DashboardBienLaiItem> LichSuBienLai { get; set; } = new();
    public List<DashboardCongNoItem> DanhSachCongNo { get; set; } = new();
    public List<DashboardLopMoItem> DanhSachLopMo { get; set; } = new();
}
