using Microsoft.Data.SqlClient;

namespace TechSupport.DBAccess
{
    /// <summary>
    /// Provides SQL Server database connections.
    /// </summary>
    public static class DBConnection
    {
        private static readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=TechSupport;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
