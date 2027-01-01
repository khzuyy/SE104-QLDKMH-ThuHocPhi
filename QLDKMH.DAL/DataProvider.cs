using System.Data;
using Microsoft.Data.SqlClient;

namespace QLDKMH.DAL;

/// <summary>
/// Lớp hạ tầng quản lý kết nối và thực thi truy vấn SQL Server dùng chung (Singleton).
/// </summary>
public sealed class DataProvider
{
    private static readonly Lazy<DataProvider> _lazy = new(() => new DataProvider());
    public static DataProvider Instance => _lazy.Value;

    private string _connectionString = string.Empty;

    private DataProvider() { }

    public void SetConnectionString(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Chuỗi kết nối CSDL không được để trống.", nameof(connectionString));
        _connectionString = connectionString;
    }

    public SqlConnection CreateConnection()
    {
        if (string.IsNullOrWhiteSpace(_connectionString))
            throw new InvalidOperationException("Chưa cấu hình chuỗi kết nối CSDL trong DataProvider.");
        return new SqlConnection(_connectionString);
    }

    public DataTable ExecuteQuery(string sql, SqlParameter[]? parameters = null)
    {
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters is { Length: > 0 })
            cmd.Parameters.AddRange(parameters);

        using var adapter = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        adapter.Fill(dt);
        return dt;
    }

    public int ExecuteNonQuery(string sql, SqlParameter[]? parameters = null)
    {
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters is { Length: > 0 })
            cmd.Parameters.AddRange(parameters);

        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    public object? ExecuteScalar(string sql, SqlParameter[]? parameters = null)
    {
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters is { Length: > 0 })
            cmd.Parameters.AddRange(parameters);

        conn.Open();
        return cmd.ExecuteScalar();
    }

    // Highest numeric suffix of the codes starting with prefix, plus one. Call inside ExecuteTransaction.
    public static int NextNumber(SqlConnection conn, SqlTransaction trans, string table, string column, string prefix)
    {
        using var cmd = new SqlCommand($"SELECT {column} FROM {table} WHERE {column} LIKE @Prefix + '%'", conn, trans);
        cmd.Parameters.Add(new SqlParameter("@Prefix", SqlDbType.VarChar, 15) { Value = prefix });
        using var rdr = cmd.ExecuteReader();

        var maxNum = 0;
        while (rdr.Read())
        {
            var code = rdr.GetString(0);
            if (code.Length > prefix.Length && int.TryParse(code[prefix.Length..], out var n) && n > maxNum)
                maxNum = n;
        }
        return maxNum + 1;
    }

    public bool ExecuteTransaction(Func<SqlConnection, SqlTransaction, bool> work)
    {
        using var conn = CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            // ponytail: one application lock serialises all multi-table writes, so MAX+1 codes and seat
            // counters cannot race. Lock per semester or use SEQUENCEs if write throughput ever matters.
            using (var lockCmd = new SqlCommand(
                "EXEC sp_getapplock @Resource = 'QLDKMH_GHI', @LockMode = 'Exclusive'", conn, trans))
                lockCmd.ExecuteNonQuery();

            var ok = work(conn, trans);
            if (ok)
                trans.Commit();
            else
                trans.Rollback();
            return ok;
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }
}
