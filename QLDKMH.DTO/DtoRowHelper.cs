using System.Data;

namespace QLDKMH.DTO;

internal static class DtoRowHelper
{
    public static string GetString(DataRow row, string col, string defaultValue = "")
        => row.Table.Columns.Contains(col) && row[col] != DBNull.Value
            ? Convert.ToString(row[col]) ?? defaultValue
            : defaultValue;

    public static string? GetNullableString(DataRow row, string col)
        => row.Table.Columns.Contains(col) && row[col] != DBNull.Value
            ? Convert.ToString(row[col])
            : null;

    public static int GetInt(DataRow row, string col, int defaultValue = 0)
        => row.Table.Columns.Contains(col) && row[col] != DBNull.Value
            ? Convert.ToInt32(row[col])
            : defaultValue;

    public static byte GetByte(DataRow row, string col, byte defaultValue = 0)
        => row.Table.Columns.Contains(col) && row[col] != DBNull.Value
            ? Convert.ToByte(row[col])
            : defaultValue;

    public static decimal GetDecimal(DataRow row, string col, decimal defaultValue = 0m)
        => row.Table.Columns.Contains(col) && row[col] != DBNull.Value
            ? Convert.ToDecimal(row[col])
            : defaultValue;

    public static bool GetBool(DataRow row, string col, bool defaultValue = false)
        => row.Table.Columns.Contains(col) && row[col] != DBNull.Value
            ? Convert.ToBoolean(row[col])
            : defaultValue;

    public static DateTime GetDateTime(DataRow row, string col, DateTime? defaultValue = null)
        => row.Table.Columns.Contains(col) && row[col] != DBNull.Value
            ? Convert.ToDateTime(row[col])
            : (defaultValue ?? DateTime.MinValue);
}
