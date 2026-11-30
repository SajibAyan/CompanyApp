using System;
using System.Configuration;
using System.Data.SqlClient;

namespace EmployeeDetails
{
    /// <summary>
    /// Creates the merged database and both tables on first run.
    /// Schema.sql does exactly the same thing in SSMS.
    /// </summary>
    internal static class Db
    {
        private const string DatabaseName = "dbCompanyApp";

        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["connString"].ConnectionString; }
        }

        public static void EnsureDatabase()
        {
            try
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(ConnectionString);
                string database = string.IsNullOrEmpty(builder.InitialCatalog) ? DatabaseName : builder.InitialCatalog;

                builder.InitialCatalog = "master";
                builder.ConnectTimeout = 5;

                using (SqlConnection master = new SqlConnection(builder.ConnectionString))
                {
                    master.Open();

                    using (SqlCommand command = new SqlCommand("IF DB_ID(@name) IS NULL EXEC('CREATE DATABASE [" + database.Replace("]", "]]") + "]')", master))
                    {
                        command.Parameters.AddWithValue("@name", database);
                        command.ExecuteNonQuery();
                    }

                    builder.InitialCatalog = database;
                    builder.ConnectTimeout = 30;

                    using (SqlConnection con = new SqlConnection(builder.ConnectionString))
                    {
                        con.Open();
                        CreateTables(con);
                    }
                }
            }
            catch
            {
                // No database yet / no permission: the first query will show a clear error instead.
            }
        }

        private static void CreateTables(SqlConnection con)
        {
            const string users =
                "IF OBJECT_ID('dbo.Users', 'U') IS NULL " +
                "BEGIN " +
                "    CREATE TABLE dbo.Users " +
                "    ( " +
                "        UserID INT IDENTITY(1,1) NOT NULL, " +
                "        Username NVARCHAR(50) NOT NULL, " +
                "        [Password] NVARCHAR(200) NOT NULL, " +
                "        CreatedAt DATETIME NOT NULL CONSTRAINT DF_Users_Created DEFAULT (GETDATE()), " +
                "        CONSTRAINT PK_Users PRIMARY KEY (UserID), " +
                "        CONSTRAINT UQ_Users_Uname UNIQUE (Username) " +
                "    ); " +
                "END";

            const string employees =
                "IF OBJECT_ID('dbo.Emp_details', 'U') IS NULL " +
                "BEGIN " +
                "    CREATE TABLE dbo.Emp_details " +
                "    ( " +
                "        EmpId NVARCHAR(50) NOT NULL, " +
                "        EmpName NVARCHAR(100) NOT NULL, " +
                "        EmpAge INT NOT NULL, " +
                "        EmpContact NVARCHAR(20) NULL, " +
                "        EmpGender NVARCHAR(10) NULL, " +
                "        CreatedBy INT NULL, " +
                "        CONSTRAINT PK_Emp_details PRIMARY KEY (EmpId) " +
                "    ); " +
                "END";

            const string link =
                "IF COL_LENGTH('dbo.Emp_details', 'CreatedBy') IS NULL " +
                "    ALTER TABLE dbo.Emp_details ADD CreatedBy INT NULL; " +
                "IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Emp_CreatedBy') " +
                "    ALTER TABLE dbo.Emp_details ADD CONSTRAINT FK_Emp_CreatedBy " +
                "    FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserID);";

            using (SqlCommand command = new SqlCommand(users, con)) command.ExecuteNonQuery();
            using (SqlCommand command = new SqlCommand(employees, con)) command.ExecuteNonQuery();
            using (SqlCommand command = new SqlCommand(link, con)) command.ExecuteNonQuery();
        }
    }
}
