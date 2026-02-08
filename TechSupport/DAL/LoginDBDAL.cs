using Microsoft.Data.SqlClient;
using System.Data;

namespace TechSupport.DBAccess
{
    /// <summary>
    /// Provides database user authentication.
    /// </summary>
    public class LoginDBDAL
    {
        private readonly string _connectionString;

        /// <summary>
        /// Initializes a new instance of the <see cref="LoginDBDAL"/> class.
        /// </summary>
        /// <param name="connectionString">Database connection string.</param>
        public LoginDBDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Authenticates a user using parameterized SQL query.
        /// </summary>
        /// <param name="username">Username.</param>
        /// <param name="password">Password.</param>
        /// <returns>True if authentication succeeds; otherwise false.</returns>
        //public bool Authenticate(string username, string password)
        //{
        //    using var connection = new SqlConnection(_connectionString);
        //    connection.Open();

        //    string query =
        //        "SELECT COUNT(*) FROM Login " +
        //       "WHERE Username = @username AND Password = @password;";

        //   using var command = new SqlCommand(query, connection);

        //   command.Parameters.Add("@username", SqlDbType.VarChar);
        //   command.Parameters["@username"].Value = username;

        //    command.Parameters.Add("@password", SqlDbType.VarChar);
        //   command.Parameters["@password"].Value = password;

        //   int count = Convert.ToInt32(command.ExecuteScalar());

        //  return count == 1;
        //}


        /// <summary>
        /// Authenticates a user using parameterized SQL query.
        /// </summary>
        /// <param name="username">Username.</param>
        /// <param name="password">Password.</param>
        /// <returns>True if authentication succeeds; otherwise false.</returns>

        public bool Authenticate(string username, string password)
        {
            using var connection = DBConnection.GetConnection();
            connection.Open();

            using var command = new SqlCommand("usp_authenticate", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@username", SqlDbType.VarChar).Value = username;
            command.Parameters.Add("@password", SqlDbType.VarChar).Value = password;

            int count = Convert.ToInt32(command.ExecuteScalar());
            return count == 1;
        }

    }
}
