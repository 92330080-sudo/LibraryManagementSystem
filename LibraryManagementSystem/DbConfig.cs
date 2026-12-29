using Microsoft.Data.SqlClient;

namespace LibraryManagementSystem
{
    // One place for the connection string.
    // It is used by ADO.NET and by Entity Framework Core.
    public static class DbConfig
    {
        // If your server name in SSMS is different, change "localhost\SQLEXPRESS"
        public static string ConnectionString =
            @"Server=localhost\SQLEXPRESS;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // ADO.NET: try to open a connection to check that the database is reachable
        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}