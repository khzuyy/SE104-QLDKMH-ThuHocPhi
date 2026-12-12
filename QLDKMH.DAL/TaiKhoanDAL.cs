using System.Data;
using Microsoft.Data.SqlClient;
using QLDKMH.DTO;

namespace QLDKMH.DAL;

public class TaiKhoanDAL
{
    private readonly DataProvider _db = DataProvider.Instance;

    public TaiKhoanDTO? GetByUsername(string tenDangNhap)
    {
        const string sql = @"
            SELECT tk.TenDangNhap, tk.MatKhau, tk.HoTen, tk.MaVaiTro, tk.MSSV, tk.TrangThai, pq.TenVaiTro
            FROM dbo.TAIKHOAN tk
            INNER JOIN dbo.PHANQUYEN pq ON tk.MaVaiTro = pq.MaVaiTro
            WHERE tk.TenDangNhap = @TenDangNhap";

        var dt = _db.ExecuteQuery(sql, new[] { new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = tenDangNhap } });
        return dt.Rows.Count > 0 ? new TaiKhoanDTO(dt.Rows[0]) : null;
    }

    public List<TaiKhoanDTO> GetAllTaiKhoan()
    {
        const string sql = @"
            SELECT tk.TenDangNhap, tk.MatKhau, tk.HoTen, tk.MaVaiTro, tk.MSSV, tk.TrangThai, pq.TenVaiTro
            FROM dbo.TAIKHOAN tk
            INNER JOIN dbo.PHANQUYEN pq ON tk.MaVaiTro = pq.MaVaiTro
            ORDER BY tk.MaVaiTro, tk.TenDangNhap";

        var dt = _db.ExecuteQuery(sql);
        var list = new List<TaiKhoanDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new TaiKhoanDTO(row));
        return list;
    }

    public bool ExistsByMSSV(string mssv)
    {
        var cnt = Convert.ToInt32(_db.ExecuteScalar(
            "SELECT COUNT(*) FROM dbo.TAIKHOAN WHERE MSSV = @MSSV",
            new[] { new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = mssv } }) ?? 0);
        return cnt > 0;
    }

    public List<SinhVienDTO> GetSinhVienChuaCoTaiKhoan()
    {
        const string sql = @"
            SELECT sv.MSSV, sv.HoTen, sv.NgaySinh, sv.GioiTinh, sv.DiaChi, sv.MaHuyen, sv.MaDoiTuong, sv.MaNganh
            FROM dbo.SINHVIEN sv
            WHERE NOT EXISTS (SELECT 1 FROM dbo.TAIKHOAN tk WHERE tk.MSSV = sv.MSSV)
            ORDER BY sv.MSSV";

        var dt = _db.ExecuteQuery(sql);
        var list = new List<SinhVienDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new SinhVienDTO(row));
        return list;
    }

    public bool UpdatePassword(string tenDangNhap, string newHashedPassword)
    {
        const string sql = @"UPDATE dbo.TAIKHOAN SET MatKhau = @MatKhau WHERE TenDangNhap = @TenDangNhap";
        var rows = _db.ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@MatKhau", SqlDbType.VarChar, 255) { Value = newHashedPassword },
            new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = tenDangNhap }
        });
        return rows > 0;
    }

    public List<string> GetManHinhByVaiTro(string maVaiTro)
    {
        const string sql = @"SELECT MaManHinh FROM dbo.PHANQUYENMANHINH WHERE MaVaiTro = @MaVaiTro ORDER BY MaManHinh";
        var dt = _db.ExecuteQuery(sql, new[] { new SqlParameter("@MaVaiTro", SqlDbType.VarChar, 10) { Value = maVaiTro } });
        var list = new List<string>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            var val = Convert.ToString(row["MaManHinh"]);
            if (!string.IsNullOrWhiteSpace(val))
                list.Add(val);
        }
        return list;
    }

    public List<PhanQuyenDTO> GetAllVaiTro()
    {
        const string sql = @"SELECT MaVaiTro, TenVaiTro, MoTaQuyen FROM dbo.PHANQUYEN ORDER BY MaVaiTro";
        var dt = _db.ExecuteQuery(sql);
        var list = new List<PhanQuyenDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
            list.Add(new PhanQuyenDTO(row));
        return list;
    }

    public bool SavePhanQuyen(string maVaiTro, IEnumerable<string> danhSachMaManHinh)
    {
        return _db.ExecuteTransaction((conn, trans) =>
        {
            using (var delCmd = new SqlCommand("DELETE FROM dbo.PHANQUYENMANHINH WHERE MaVaiTro = @MaVaiTro", conn, trans))
            {
                delCmd.Parameters.Add(new SqlParameter("@MaVaiTro", SqlDbType.VarChar, 10) { Value = maVaiTro });
                delCmd.ExecuteNonQuery();
            }

            foreach (var maMH in danhSachMaManHinh.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                using var insCmd = new SqlCommand("INSERT INTO dbo.PHANQUYENMANHINH (MaVaiTro, MaManHinh) VALUES (@MaVaiTro, @MaManHinh)", conn, trans);
                insCmd.Parameters.Add(new SqlParameter("@MaVaiTro", SqlDbType.VarChar, 10) { Value = maVaiTro });
                insCmd.Parameters.Add(new SqlParameter("@MaManHinh", SqlDbType.VarChar, 50) { Value = maMH });
                insCmd.ExecuteNonQuery();
            }
            return true;
        });
    }

    public bool Insert(TaiKhoanDTO tk)
    {
        const string sql = @"
            INSERT INTO dbo.TAIKHOAN (TenDangNhap, MatKhau, HoTen, MaVaiTro, MSSV, TrangThai)
            VALUES (@TenDangNhap, @MatKhau, @HoTen, @MaVaiTro, @MSSV, @TrangThai)";

        var rows = _db.ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = tk.TenDangNhap },
            new SqlParameter("@MatKhau", SqlDbType.VarChar, 255) { Value = tk.MatKhau },
            new SqlParameter("@HoTen", SqlDbType.NVarChar, 100) { Value = tk.HoTen },
            new SqlParameter("@MaVaiTro", SqlDbType.VarChar, 10) { Value = tk.MaVaiTro },
            new SqlParameter("@MSSV", SqlDbType.VarChar, 10) { Value = (object?)tk.MSSV ?? DBNull.Value },
            new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = tk.TrangThai }
        });
        return rows > 0;
    }

    public bool UpdateTrangThai(string tenDangNhap, bool trangThai)
    {
        const string sql = @"UPDATE dbo.TAIKHOAN SET TrangThai = @TrangThai WHERE TenDangNhap = @TenDangNhap";
        var rows = _db.ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = trangThai },
            new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = tenDangNhap }
        });
        return rows > 0;
    }
}
