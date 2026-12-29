using System.Text;
using QLDKMH.DAL;
using QLDKMH.DTO;

namespace QLDKMH.BUS;

public sealed class BaoCaoBUS
{
    private static readonly Lazy<BaoCaoBUS> _lazy = new(() => new BaoCaoBUS());
    public static BaoCaoBUS Instance => _lazy.Value;

    private readonly BaoCaoDAL _baoCaoDAL = new();
    private readonly MonHocMoDAL _mmDAL = new();

    private BaoCaoBUS() { }

    public HocKyDTO? GetActiveHocKy()
        => _baoCaoDAL.GetActiveHocKy();

    public DashboardKpiDTO GetDashboardKpi(string? mssv = null)
        => _baoCaoDAL.GetDashboardKpi(mssv);

    public List<CTBaoCaoDTO> GetDanhSachSinhVienNo(string maHocKy, string? maKhoa = null)
        => string.IsNullOrWhiteSpace(maHocKy) ? new List<CTBaoCaoDTO>() : _baoCaoDAL.GetDanhSachSinhVienNo(maHocKy, maKhoa);

    public List<BaoCaoDTO> GetLichSuBaoCao(string? maHocKy = null)
        => _baoCaoDAL.GetLichSuBaoCao(maHocKy);

    public BaoCaoDTO? GetBaoCaoById(string maBaoCao)
        => _baoCaoDAL.GetBaoCaoById(maBaoCao);

    public bool ChotSoBaoCao(string maHocKy, string nguoiLap, out BaoCaoDTO? created, out string message)
    {
        created = null;
        maHocKy = (maHocKy ?? string.Empty).Trim();
        nguoiLap = string.IsNullOrWhiteSpace(nguoiLap) ? "Nhân viên Tài vụ" : nguoiLap.Trim();
        if (nguoiLap.Length > 50) nguoiLap = nguoiLap[..50];

        var hk = _mmDAL.GetHocKyById(maHocKy);
        if (hk == null)
        {
            message = "Không tìm thấy học kỳ cần chốt báo cáo.";
            return false;
        }

        var listNo = _baoCaoDAL.GetDanhSachSinhVienNo(maHocKy);
        var bc = new BaoCaoDTO
        {
            MaHocKy = maHocKy,
            NgayLapBaoCao = DateTime.Now,
            NguoiLap = nguoiLap,
            TongSoSVNo = listNo.Count,
            TongTienNo = listNo.Sum(x => x.SoTienConLai)
        };

        foreach (var item in listNo)
        {
            item.GhiChuXuLy = item.SoTienDaDong == 0 ? "Chưa đóng" : "Đóng một phần";
        }

        if (!_baoCaoDAL.ChotSoBaoCaoTransaction(bc, listNo, hk.NamHoc))
        {
            message = "Không thể lưu đợt chốt sổ báo cáo.";
            return false;
        }

        created = _baoCaoDAL.GetBaoCaoById(bc.MaBaoCao) ?? bc;
        message = $"Đã chốt báo cáo {bc.MaBaoCao} ({bc.TongSoSVNo} sinh viên còn nợ, tổng {bc.TongTienNo:N0} đ).";
        return true;
    }

    public byte[] XuatExcelBaoCao(string maHocKy, string? maKhoa = null)
        => ExcelBUS.Xuat("BM7",
            new[] { "STT", "MSSV", "Họ tên", "Ngành học", "Đối tượng", "Số tiền đăng ký", "Số tiền phải đóng", "Số tiền đã đóng", "Số tiền còn lại" },
            GetDanhSachSinhVienNo(maHocKy, maKhoa).Select((r, i) => new object?[]
            {
                i + 1, r.MSSV, r.HoTen, r.TenNganh, r.TenDoiTuong,
                r.TongHocPhiGoc, r.TongTienPhaiDong, r.SoTienDaDong, r.SoTienConLai
            }));

    public byte[] XuatCsvBaoCao(string maHocKy, string? maKhoa = null)
    {
        var listNo = GetDanhSachSinhVienNo(maHocKy, maKhoa);
        var sb = new StringBuilder();
        sb.AppendLine("STT,MSSV,HoTen,NganhHoc,DoiTuong,HocPhiGoc,PhaiDong,DaDong,ConLai");
        for (var i = 0; i < listNo.Count; i++)
        {
            var r = listNo[i];
            sb.AppendLine(string.Join(",",
                i + 1,
                EscapeCsv(r.MSSV),
                EscapeCsv(r.HoTen),
                EscapeCsv(r.TenNganh),
                EscapeCsv(r.TenDoiTuong),
                r.TongHocPhiGoc.ToString("0"),
                r.TongTienPhaiDong.ToString("0"),
                r.SoTienDaDong.ToString("0"),
                r.SoTienConLai.ToString("0")));
        }

        var preamble = Encoding.UTF8.GetPreamble();
        var body = Encoding.UTF8.GetBytes(sb.ToString());
        var result = new byte[preamble.Length + body.Length];
        Buffer.BlockCopy(preamble, 0, result, 0, preamble.Length);
        Buffer.BlockCopy(body, 0, result, preamble.Length, body.Length);
        return result;
    }

    private static string EscapeCsv(string? val)
    {
        var s = val ?? string.Empty;
        // Excel runs a cell starting with one of these as a formula; the quote keeps it as text.
        if (s.Length > 0 && "=+-@".Contains(s[0]))
            s = "'" + s;
        if (s.Contains(',') || s.Contains('"') || s.Contains('\n'))
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        return s;
    }
}
