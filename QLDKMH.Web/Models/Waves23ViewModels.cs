using QLDKMH.DTO;

namespace QLDKMH.Web.Models;

public class ChuongTrinhHocPageViewModel
{
    public string MaKhoa { get; set; } = string.Empty;
    public string MaNganh { get; set; } = string.Empty;
    public byte? HocKyCT { get; set; }
    public string Keyword { get; set; } = string.Empty;

    public List<ChuongTrinhHocDTO> DanhSach { get; set; } = new();
    public List<KhoaDTO> Khoas { get; set; } = new();
    public List<NganhDTO> Nganhs { get; set; } = new();
    public List<MonHocDTO> MonHocs { get; set; } = new();
    // Toàn bộ khung CTH của ngành đang chọn (không theo bộ lọc học kỳ/từ khóa), dùng để in BM3.
    public List<ChuongTrinhHocDTO> KhungIn { get; set; } = new();
}

public class MonHocMoPageViewModel
{
    public string MaHocKy { get; set; } = string.Empty;
    public string Keyword { get; set; } = string.Empty;
    public int MinSiSo { get; set; } = 15;
    public int MaxSiSo { get; set; } = 80;

    public List<HocKyDTO> HocKys { get; set; } = new();
    public List<DSMonHocMoDTO> DanhSach { get; set; } = new();
    public List<MonHocDTO> MonHocs { get; set; } = new();
}

public class PhieuDKMHPageViewModel
{
    public bool LaSinhVien { get; set; }
    public string SelectedMSSV { get; set; } = string.Empty;
    public string SelectedMaHocKy { get; set; } = string.Empty;

    public SinhVienDTO? SinhVien { get; set; }
    public HocKyDTO? HocKy { get; set; }
    public PhieuDKMHDTO? PhieuHienTai { get; set; }
    public HashSet<string> MonDaDangKyKyTruoc { get; set; } = new();

    public int MinTC { get; set; } = 10;
    public int MaxTC { get; set; } = 24;
    public List<LoaiMonDTO> LoaiMons { get; set; } = new();
    public bool ChoPhepNgoaiCTH { get; set; }
    public int SoNgayChoPhepHuy { get; set; } = 14;

    public List<SinhVienDTO> SinhViens { get; set; } = new();
    public List<HocKyDTO> HocKys { get; set; } = new();
    public List<DSMonHocMoDTO> MonHocMos { get; set; } = new();
}

public class PhieuThuHPPageViewModel
{
    public string SelectedMaHocKy { get; set; } = string.Empty;
    public string Keyword { get; set; } = string.Empty;
    public string SelectedSoPhieuDK { get; set; } = string.Empty;

    public List<HocKyDTO> HocKys { get; set; } = new();
    public List<PhieuDKMHDTO> DanhSachCongNo { get; set; } = new();
    public PhieuDKMHDTO? PhieuDangChon { get; set; }
    public List<PhieuThuHPDTO> LichSuThu { get; set; } = new();
}

public class DanhMucPageViewModel
{
    public DanhMucDTO DanhMuc { get; set; } = DanhMucDTO.TatCa[0];
    public System.Data.DataTable DuLieu { get; set; } = new();
    // Referenced catalogue rows per column: key -> display name.
    public Dictionary<string, Dictionary<string, string>> ThamChieu { get; set; } = new();
    public bool DuocSua { get; set; }
}

public class BaoCaoPageViewModel
{
    public string MaKhoa { get; set; } = string.Empty;
    public List<KhoaDTO> Khoas { get; set; } = new();
    public string SelectedMaHocKy { get; set; } = string.Empty;
    public HocKyDTO? HocKy { get; set; }

    public List<HocKyDTO> HocKys { get; set; } = new();
    public List<CTBaoCaoDTO> DanhSachNo { get; set; } = new();
    public List<BaoCaoDTO> LichSuBaoCao { get; set; } = new();
}

public class TraCuuPageViewModel
{
    public bool LaSinhVien { get; set; }
    public string ActiveTab { get; set; } = "sv";
    public string Keyword { get; set; } = string.Empty;
    public string MaNganh { get; set; } = string.Empty;
    public string MaHocKy { get; set; } = string.Empty;
    public string MaKhoa { get; set; } = string.Empty;

    public List<KhoaDTO> Khoas { get; set; } = new();
    public List<NganhDTO> Nganhs { get; set; } = new();
    public List<HocKyDTO> HocKys { get; set; } = new();

    public List<SinhVienDTO> KetQuaSinhVien { get; set; } = new();
    public List<ChuongTrinhHocDTO> KetQuaCTH { get; set; } = new();
    public List<PhieuDKMHDTO> KetQuaPhieuDK { get; set; } = new();
    public List<PhieuDKMHDTO> KetQuaCongNo { get; set; } = new();
    public List<PhieuThuHPDTO> KetQuaBienLai { get; set; } = new();
}
