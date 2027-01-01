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

    public bool ExecuteTransaction(Func<SqlConnection, SqlTransaction, bool> work)
    {
        using var conn = CreateConnection();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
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
