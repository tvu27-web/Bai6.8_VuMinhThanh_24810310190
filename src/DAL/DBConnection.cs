using Microsoft.Data.SqlClient;

namespace DAL;

public static class DBConnection
{
    // Mặc định kết nối tới LocalDB tích hợp sẵn của Visual Studio
    public static string ConnectionString { get; set; } =
        @"Server=(localdb)\MSSQLLocalDB;Database=BilliardsDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;";

    public static SqlConnection GetConnection() => new(ConnectionString);

    public static (bool Ok, string Message) TestConnection()
    {
        try
        {
            using var conn = GetConnection();
            conn.Open();
            return (true, "SQL Server (LocalDB): Đã kết nối BilliardsDB");
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi kết nối CSDL: {ex.Message}");
        }
    }
}
