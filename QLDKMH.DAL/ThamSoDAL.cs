using System.Data;
using Microsoft.Data.SqlClient;
using QLDKMH.DTO;

namespace QLDKMH.DAL;

public class ThamSoDAL
{
    private readonly DataProvider _db = DataProvider.Instance;

    public List<ThamSoDTO> GetAllThamSo()
    {
        const string sql = @"
            SELECT TenThamSo, GiaTri, KieuDuLieu, DonViTinh, NgayCapNhat, GiaiThich
            FROM dbo.THAMSO
            ORDER BY TenThamSo";

        var dt = _db.ExecuteQuery(sql);
        var list = new List<ThamSoDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new ThamSoDTO(row));
        return list;
    }

    public string? GetGiaTri(string tenThamSo)
    {
        var obj = _db.ExecuteScalar(
            "SELECT GiaTri FROM dbo.THAMSO WHERE TenThamSo = @TenThamSo",
            new[] { new SqlParameter("@TenThamSo", SqlDbType.VarChar, 50) { Value = tenThamSo } });
        return obj == null || obj == DBNull.Value ? null : Convert.ToString(obj);
    }

    public List<LoaiMonDTO> GetAllLoaiMon()
    {
        var dt = _db.ExecuteQuery("SELECT MaLoaiMon, TenLoaiMon, SoTietTrenMotTC, DonGiaTinChi FROM dbo.LOAIMON ORDER BY MaLoaiMon");
        var list = new List<LoaiMonDTO>(dt.Rows.Count);
        foreach (DataRow r in dt.Rows) list.Add(new LoaiMonDTO(r));
        return list;
    }

    public List<DoiTuongDTO> GetAllDoiTuong()
    {
        var dt = _db.ExecuteQuery("SELECT MaDoiTuong, TenDoiTuong, TiLeGiamHocPhi, DoUuTien, TheoHuyenVungSau FROM dbo.DOITUONG ORDER BY DoUuTien");
        var list = new List<DoiTuongDTO>(dt.Rows.Count);
        foreach (DataRow r in dt.Rows) list.Add(new DoiTuongDTO(r));
        return list;
    }

    public List<HocKyDTO> GetAllHocKy()
    {
        var dt = _db.ExecuteQuery("SELECT MaHocKy, TenHocKy, NamHoc, NgayBatDau, NgayKetThuc, HanDongHocPhi, LaHocKyChinh, NgayMoDangKy, NgayDongDangKy FROM dbo.HOCKY ORDER BY NgayBatDau DESC");
        var list = new List<HocKyDTO>(dt.Rows.Count);
        foreach (DataRow r in dt.Rows) list.Add(new HocKyDTO(r));
        return list;
    }

    public bool SaveAllTransaction(
        IDictionary<string, string> thamSoValues,
        IDictionary<string, int> loaiMonValues,
        IDictionary<string, decimal> doiTuongValues,
        IDictionary<string, DateTime> hanDongValues,
        IDictionary<string, (DateTime Mo, DateTime Dong)>? dangKyValues = null,
        IDictionary<string, decimal>? donGiaValues = null)
    {
        return _db.ExecuteTransaction((conn, trans) =>
        {
            foreach (var (ten, giaTri) in thamSoValues)
            {
                using var cmd = new SqlCommand(
                    "UPDATE dbo.THAMSO SET GiaTri = @GiaTri, NgayCapNhat = GETDATE() WHERE TenThamSo = @TenThamSo",
                    conn, trans);
                cmd.Parameters.Add(new SqlParameter("@GiaTri", SqlDbType.NVarChar, 100) { Value = giaTri });
                cmd.Parameters.Add(new SqlParameter("@TenThamSo", SqlDbType.VarChar, 50) { Value = ten });
                cmd.ExecuteNonQuery();
            }

            foreach (var (maLm, soTiet) in loaiMonValues)
            {
                using var cmd = new SqlCommand(
                    "UPDATE dbo.LOAIMON SET SoTietTrenMotTC = @SoTiet WHERE MaLoaiMon = @MaLoaiMon",
                    conn, trans);
                cmd.Parameters.Add(new SqlParameter("@SoTiet", SqlDbType.Int) { Value = soTiet });
                cmd.Parameters.Add(new SqlParameter("@MaLoaiMon", SqlDbType.VarChar, 10) { Value = maLm });
                cmd.ExecuteNonQuery();
            }

            foreach (var (maLm, donGia) in donGiaValues ?? new Dictionary<string, decimal>())
            {
                using var cmd = new SqlCommand(
                    "UPDATE dbo.LOAIMON SET DonGiaTinChi = @DonGia WHERE MaLoaiMon = @MaLoaiMon",
                    conn, trans);
                cmd.Parameters.Add(new SqlParameter("@DonGia", SqlDbType.Decimal) { Value = donGia });
                cmd.Parameters.Add(new SqlParameter("@MaLoaiMon", SqlDbType.VarChar, 10) { Value = maLm });
                cmd.ExecuteNonQuery();
            }

            foreach (var (maDt, tiLe) in doiTuongValues)
            {
                using var cmd = new SqlCommand(
                    "UPDATE dbo.DOITUONG SET TiLeGiamHocPhi = @TiLe WHERE MaDoiTuong = @MaDoiTuong",
                    conn, trans);
                var pTiLe = new SqlParameter("@TiLe", SqlDbType.Decimal) { Precision = 3, Scale = 2, Value = tiLe };
                cmd.Parameters.Add(pTiLe);
                cmd.Parameters.Add(new SqlParameter("@MaDoiTuong", SqlDbType.VarChar, 10) { Value = maDt });
                cmd.ExecuteNonQuery();
            }

            foreach (var (maHk, hanDong) in hanDongValues)
            {
                using var cmd = new SqlCommand(
                    "UPDATE dbo.HOCKY SET HanDongHocPhi = @HanDong WHERE MaHocKy = @MaHocKy",
                    conn, trans);
                cmd.Parameters.Add(new SqlParameter("@HanDong", SqlDbType.Date) { Value = hanDong.Date });
                cmd.Parameters.Add(new SqlParameter("@MaHocKy", SqlDbType.VarChar, 10) { Value = maHk });
                cmd.ExecuteNonQuery();
            }

            foreach (var (maHk, (mo, dong)) in dangKyValues ?? new Dictionary<string, (DateTime, DateTime)>())
            {
                using var cmd = new SqlCommand(
                    "UPDATE dbo.HOCKY SET NgayMoDangKy = @Mo, NgayDongDangKy = @Dong WHERE MaHocKy = @MaHocKy",
                    conn, trans);
                cmd.Parameters.Add(new SqlParameter("@Mo", SqlDbType.Date) { Value = mo.Date });
                cmd.Parameters.Add(new SqlParameter("@Dong", SqlDbType.Date) { Value = dong.Date });
                cmd.Parameters.Add(new SqlParameter("@MaHocKy", SqlDbType.VarChar, 10) { Value = maHk });
                cmd.ExecuteNonQuery();
            }

            return true;
        });
    }
}
