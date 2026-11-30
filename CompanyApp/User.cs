using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EmployeeDetails
{
    /// <summary>
    /// Login / registration data access, migrated from OleDb (Access) to SqlClient (SQL Server).
    /// Every query is parameterized and every connection is inside a using block.
    /// </summary>
    internal class User
    {
        private static readonly string myConn =
            ConfigurationManager.ConnectionStrings["connString"].ConnectionString;

        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        private const string LoginQuery =
            "SELECT UserID FROM Users WHERE Username = @Username AND [Password] = @Password";
        private const string ExistsQuery =
            "SELECT COUNT(*) FROM Users WHERE Username = @Username";
        private const string RegisterQuery =
            "INSERT INTO Users (Username, [Password]) VALUES (@Username, @Password)";

        /// <summary>Returns the UserID on success, or 0 when the credentials are wrong.</summary>
        public int ValidateLogin(string username, string password)
        {
            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(LoginQuery, con))
            {
                com.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                com.Parameters.Add("@Password", SqlDbType.NVarChar, 200).Value = password;
                con.Open();
                object result = com.ExecuteScalar();
                return (result == null) ? 0 : Convert.ToInt32(result);
            }
        }

        public bool UsernameExists(string username)
        {
            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(ExistsQuery, con))
            {
                com.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                con.Open();
                return Convert.ToInt32(com.ExecuteScalar()) > 0;
            }
        }

        public bool RegisterUser(string username, string password)
        {
            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(RegisterQuery, con))
            {
                com.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                com.Parameters.Add("@Password", SqlDbType.NVarChar, 200).Value = password;
                con.Open();
                return com.ExecuteNonQuery() > 0;
            }
        }
    }
}
