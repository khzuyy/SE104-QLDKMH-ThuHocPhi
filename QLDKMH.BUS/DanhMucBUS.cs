using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;
using QLDKMH.DAL;
using QLDKMH.DTO;

namespace QLDKMH.BUS;

public sealed class DanhMucBUS
{
    private static readonly Lazy<DanhMucBUS> _lazy = new(() => new DanhMucBUS());
    public static DanhMucBUS Instance => _lazy.Value;

    private readonly DanhMucDAL _dal = new();
    private readonly SinhVienDAL _svDAL = new();
    private readonly MonHocDAL _monHocDAL = new();

    private DanhMucBUS() { }

    public DataTable GetAll(DanhMucDTO dm) => _dal.GetAll(dm);

    // giaTri holds the raw form values by column name.
    public bool Luu(DanhMucDTO dm, IDictionary<string, string> giaTri, bool laSua, out string message)
    {
        var values = new object[dm.Cot.Length];
        for (var i = 0; i < dm.Cot.Length; i++)
        {
            var cot = dm.Cot[i];
            var raw = giaTri.TryGetValue(cot.Cot, out var v) ? v.Trim() : string.Empty;
            // Whole numbers take digits only: invariant parsing would read "27.000" as 27.
            var laSo = decimal.TryParse(raw, cot.Kieu == KieuCot.PhanTram ? NumberStyles.Number : NumberStyles.None, CultureInfo.InvariantCulture, out var so);
            switch (cot.Kieu)
            {
                case KieuCot.CoKhong:
                    values[i] = raw is "true" or "1";
                    continue;
                case KieuCot.SoNguyen:
                case KieuCot.Tien:
                    if (!laSo || so <= 0 || so != decimal.Truncate(so) || so > int.MaxValue)
                    {
                        message = $"{cot.Nhan} phải là số nguyên lớn hơn 0.";
                        return false;
                    }
                    values[i] = cot.Kieu == KieuCot.Tien ? so : (int)so;
                    continue;
                case KieuCot.PhanTram:
                    if (!laSo || so < 0 || so > 100)
                    {
                        message = $"{cot.Nhan} phải nằm trong khoảng 0 đến 100.";
                        return false;
                    }
                    values[i] = Math.Round(so / 100m, 2);
                    continue;
                default:
                    if (raw.Length == 0 || raw.Length > cot.DoDai)
                    {
                        message = $"{cot.Nhan} không được để trống và tối đa {cot.DoDai} ký tự.";
                        return false;
                    }
                    values[i] = raw;
                    continue;
            }
        }

        if (laSua && dm.Bang == "DOITUONG" && !ConDoiTuongMacDinh((string)values[0],
                (decimal)values[Cot(dm, "TiLeGiamHocPhi")], (bool)values[Cot(dm, "TheoHuyenVungSau")]))
        {
            message = MatMacDinh;
            return false;
        }

        if (laSua && dm.Bang == "DOITUONG" && (bool)values[Cot(dm, "TheoHuyenVungSau")] && _svDAL.CoKhaiBao((string)values[0]))
        {
            message = "Đối tượng đang được khai cho sinh viên nên không thể chuyển sang gán theo huyện.";
            return false;
        }

        if (laSua && dm.Bang == "LOAIMON" &&
            !MonHocBUS.Instance.KiemTraDinhMuc((string)values[0], Convert.ToInt32(values[Cot(dm, "SoTietTrenMotTC")]), out message))
            return false;

        try
        {
            var ok = laSua ? _dal.Update(dm, values) : _dal.Insert(dm, values);
            if (ok) ApDungLaiDoiTuong(dm);
            if (ok && dm.Bang == "LOAIMON") _monHocDAL.TinhLaiSoTinChi();
            message = ok ? $"Đã lưu {dm.TieuDe.ToLower()} {values[0]}." : $"Không tìm thấy {values[0]} để cập nhật.";
            return ok;
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            message = $"Mã {values[0]} đã tồn tại.";
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            message = "Dữ liệu tham chiếu không hợp lệ.";
        }
        return false;
    }

    public bool Xoa(DanhMucDTO dm, string ma, out string message)
    {
        if (dm.Bang == "DOITUONG" && !ConDoiTuongMacDinh((ma ?? string.Empty).Trim(), null, false))
        {
            message = MatMacDinh;
            return false;
        }

        try
        {
            var ok = _dal.Delete(dm, (ma ?? string.Empty).Trim());
            message = ok ? $"Đã xóa {ma}." : "Không tìm thấy bản ghi cần xóa.";
            return ok;
        }
        catch (SqlException ex) when (ex.Number == 547) // foreign key: the row is still referenced
        {
            message = $"Không thể xóa {ma} vì đang được dữ liệu khác tham chiếu.";
            return false;
        }
    }

    public const string MatMacDinh = "Phải luôn còn một đối tượng giảm 0% không gán theo huyện để làm mặc định cho sinh viên không thuộc diện ưu tiên.";

    private static int Cot(DanhMucDTO dm, string cot) => Array.FindIndex(dm.Cot, c => c.Cot == cot);

    // Students without any priority object get a 0% object, so one must survive the change.
    // tiLe = null means the object is being deleted.
    private bool ConDoiTuongMacDinh(string ma, decimal? tiLe, bool theoHuyen)
        => (tiLe == 0 && !theoHuyen) || _svDAL.GetAllDoiTuong().Any(d =>
            d.TiLeGiamHocPhi == 0 && !d.TheoHuyenVungSau && !string.Equals(d.MaDoiTuong, ma, StringComparison.OrdinalIgnoreCase));

    // A district's remote flag or an object's priority decides which object each student gets.
    private void ApDungLaiDoiTuong(DanhMucDTO dm)
    {
        if (dm.Bang is "HUYEN" or "DOITUONG")
            _svDAL.ApDungDoiTuong();
    }
}
