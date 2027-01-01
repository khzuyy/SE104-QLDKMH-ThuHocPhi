namespace QLDKMH.DTO;

public enum KieuCot { Chu, SoNguyen, Tien, PhanTram, CoKhong, ThamChieu }

public record CotDanhMuc(string Cot, string Nhan, KieuCot Kieu = KieuCot.Chu, int DoDai = 100, string? ThamChieu = null);

/// <summary>Metadata of one catalogue table. The first column is the key, the second the display name.</summary>
public record DanhMucDTO(string Ma, string Bang, string TieuDe, bool LaQuyDinh, params CotDanhMuc[] Cot)
{
    // LaQuyDinh: the row carries money rules, so changing it needs the parameter screen permission.
    public static readonly IReadOnlyList<DanhMucDTO> TatCa = new[]
    {
        new DanhMucDTO("tinh", "TINH", "Tỉnh / Thành phố", false,
            new("MaTinh", "Mã tỉnh", DoDai: 10), new("TenTinh", "Tên tỉnh")),
        new DanhMucDTO("huyen", "HUYEN", "Quận / Huyện", false,
            new("MaHuyen", "Mã huyện", DoDai: 10), new("TenHuyen", "Tên huyện"),
            new("MaTinh", "Tỉnh / Thành phố", KieuCot.ThamChieu, ThamChieu: "tinh"),
            new("VungSauVungXa", "Vùng sâu / vùng xa", KieuCot.CoKhong)),
        new DanhMucDTO("khoa", "KHOA", "Khoa", false,
            new("MaKhoa", "Mã khoa", DoDai: 10), new("TenKhoa", "Tên khoa")),
        new DanhMucDTO("nganh", "NGANH", "Ngành học", false,
            new("MaNganh", "Mã ngành", DoDai: 10), new("TenNganh", "Tên ngành"),
            new("MaKhoa", "Khoa", KieuCot.ThamChieu, ThamChieu: "khoa")),
        new DanhMucDTO("doituong", "DOITUONG", "Đối tượng ưu tiên", true,
            new("MaDoiTuong", "Mã đối tượng", DoDai: 10), new("TenDoiTuong", "Tên đối tượng"),
            new("TiLeGiamHocPhi", "Giảm học phí (%)", KieuCot.PhanTram),
            new("DoUuTien", "Độ ưu tiên (1 = cao nhất)", KieuCot.SoNguyen),
            new("TheoHuyenVungSau", "Gán theo huyện vùng sâu/xa", KieuCot.CoKhong)),
        new DanhMucDTO("loaimon", "LOAIMON", "Loại môn", true,
            new("MaLoaiMon", "Mã loại", DoDai: 10), new("TenLoaiMon", "Tên loại môn", DoDai: 50),
            new("SoTietTrenMotTC", "Số tiết / tín chỉ", KieuCot.SoNguyen),
            new("DonGiaTinChi", "Đơn giá 1 tín chỉ (đ)", KieuCot.Tien))
    };

    public static DanhMucDTO? Tim(string? ma) => TatCa.FirstOrDefault(d => d.Ma == ma);
}
