using QLDKMH.DTO;

namespace QLDKMH.Web.Models;

public class SinhVienPageViewModel
{
    public string Keyword { get; set; } = string.Empty;
    public string MaNganh { get; set; } = string.Empty;
    public string MaDoiTuong { get; set; } = string.Empty;
    public int MinTuoi { get; set; } = 18;
    public int MaxTuoi { get; set; } = 25;

    public List<SinhVienDTO> DanhSach { get; set; } = new();
    public string MaKhoa { get; set; } = string.Empty;
    public int Trang { get; set; } = 1;
    public int TongSo { get; set; }
    public List<TinhDTO> Tinhs { get; set; } = new();
    public List<HuyenDTO> Huyens { get; set; } = new();
    public List<KhoaDTO> Khoas { get; set; } = new();
    public List<NganhDTO> Nganhs { get; set; } = new();
    public List<DoiTuongDTO> DoiTuongs { get; set; } = new();
}

public class MonHocPageViewModel
{
    public string Keyword { get; set; } = string.Empty;
    public string MaLoaiMon { get; set; } = string.Empty;

    public List<MonHocDTO> DanhSach { get; set; } = new();
    public List<MonHocDTO> TatCaMonHoc { get; set; } = new();
    public List<LoaiMonDTO> LoaiMons { get; set; } = new();
}

public class ThamSoPageViewModel
{
    public List<ThamSoDTO> ThamSos { get; set; } = new();
    public List<LoaiMonDTO> LoaiMons { get; set; } = new();
    public List<DoiTuongDTO> DoiTuongs { get; set; } = new();
    public List<HocKyDTO> HocKys { get; set; } = new();

    public string GetVal(string key, string fallback = "")
        => ThamSos.FirstOrDefault(x => string.Equals(x.TenThamSo, key, StringComparison.OrdinalIgnoreCase))?.GiaTri ?? fallback;
}

public record ScreenOptionItem(string MaManHinh, string TenHienThi, string Nhom);

public class TaiKhoanPageViewModel
{
    public string Keyword { get; set; } = string.Empty;
    public string MaVaiTro { get; set; } = string.Empty;

    public List<TaiKhoanDTO> DanhSachTaiKhoan { get; set; } = new();
    public List<PhanQuyenDTO> VaiTros { get; set; } = new();
    public List<SinhVienDTO> SinhVienChuaCoTK { get; set; } = new();
    public Dictionary<string, List<string>> MaTranQuyen { get; set; } = new();
    public List<ScreenOptionItem> ManHinhKhaDung { get; set; } = new();
}
