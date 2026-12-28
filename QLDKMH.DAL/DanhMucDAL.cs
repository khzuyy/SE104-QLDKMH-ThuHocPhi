using System.Data;
using Microsoft.Data.SqlClient;
using QLDKMH.DTO;

namespace QLDKMH.DAL;

/// <summary>Generic access to the catalogue tables. Table and column names only come from DanhMucDTO.TatCa.</summary>
public class DanhMucDAL
{
    private readonly DataProvider _db = DataProvider.Instance;

    public DataTable GetAll(DanhMucDTO dm)
        => _db.ExecuteQuery($"SELECT {string.Join(", ", dm.Cot.Select(c => c.Cot))} FROM dbo.{dm.Bang} ORDER BY {dm.Cot[0].Cot}");

    public bool Insert(DanhMucDTO dm, object[] giaTri)
        => _db.ExecuteNonQuery(
            $"INSERT INTO dbo.{dm.Bang} ({string.Join(", ", dm.Cot.Select(c => c.Cot))}) VALUES ({string.Join(", ", dm.Cot.Select(c => "@" + c.Cot))})",
            Tham(dm, giaTri)) > 0;

    public bool Update(DanhMucDTO dm, object[] giaTri)
        => _db.ExecuteNonQuery(
            $"UPDATE dbo.{dm.Bang} SET {string.Join(", ", dm.Cot.Skip(1).Select(c => $"{c.Cot} = @{c.Cot}"))} WHERE {dm.Cot[0].Cot} = @{dm.Cot[0].Cot}",
            Tham(dm, giaTri)) > 0;

    public bool Delete(DanhMucDTO dm, string ma)
        => _db.ExecuteNonQuery($"DELETE FROM dbo.{dm.Bang} WHERE {dm.Cot[0].Cot} = @Ma",
            new[] { new SqlParameter("@Ma", SqlDbType.VarChar, 10) { Value = ma } }) > 0;

    private static SqlParameter[] Tham(DanhMucDTO dm, object[] giaTri)
        => dm.Cot.Select((c, i) => new SqlParameter("@" + c.Cot, giaTri[i])).ToArray();
}
