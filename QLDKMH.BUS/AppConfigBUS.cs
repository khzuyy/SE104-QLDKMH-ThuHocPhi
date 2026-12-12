using QLDKMH.DAL;

namespace QLDKMH.BUS;

public static class AppConfigBUS
{
    public static void ConfigureDatabase(string connectionString)
    {
        DataProvider.Instance.SetConnectionString(connectionString);
    }
}
