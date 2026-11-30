using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EmployeeDetails
{
    /// <summary>
    /// Employee CRUD data access (from the EmployeeDetails project), extended with
    /// CreatedBy so the two former applications are actually linked by a foreign key.
    /// </summary>
    internal class Employee
    {
        private static readonly string myConn =
            ConfigurationManager.ConnectionStrings["connString"].ConnectionString;

        public string EmpId { get; set; }
        public string EmpName { get; set; }
        public string Age { get; set; }
        public string ContactNo { get; set; }
        public string Gender { get; set; }
        public int CreatedBy { get; set; }

        // LEFT JOIN, not JOIN: rows created before the merge have CreatedBy = NULL.
        private const string SelectQuery =
            "SELECT e.EmpId, e.EmpName, e.EmpAge, e.EmpContact, e.EmpGender, " +
            "       ISNULL(u.Username, '-') AS CreatedBy " +
            "FROM Emp_details e " +
            "LEFT JOIN Users u ON e.CreatedBy = u.UserID " +
            "WHERE e.EmpId LIKE @kw OR e.EmpName LIKE @kw " +
            "ORDER BY e.EmpId";

        private const string ExistsQuery =
            "SELECT COUNT(*) FROM Emp_details WHERE EmpId = @EmpId";

        private const string InsertQuery =
            "Insert Into Emp_details(EmpId, EmpName, EmpAge, EmpContact, EmpGender, CreatedBy) " +
            "Values (@EmpId, @EmpName, @EmpAge, @EmpContact, @EmpGender, @CreatedBy)";

        private const string UpdateQuery =
            "Update Emp_details set EmpName = @EmpName, EmpAge = @EmpAge, " +
            "EmpContact = @EmpContact, EmpGender = @EmpGender where EmpId = @EmpId";

        private const string DeleteQuery =
            "Delete from Emp_details where EmpId = @EmpId";

        public DataTable GetEmployees(string keyword)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(SelectQuery, con))
            {
                com.Parameters.Add("@kw", SqlDbType.NVarChar, 100).Value = "%" + keyword + "%";

                using (SqlDataAdapter adapter = new SqlDataAdapter(com))
                {
                    adapter.Fill(dataTable);
                }
            }

            return dataTable;
        }

        public bool EmployeeExists(string empId)
        {
            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(ExistsQuery, con))
            {
                com.Parameters.Add("@EmpId", SqlDbType.NVarChar, 50).Value = empId;
                con.Open();
                return Convert.ToInt32(com.ExecuteScalar()) > 0;
            }
        }

        public bool InsertEmployee(Employee employee)
        {
            int rows;

            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(InsertQuery, con))
            {
                com.Parameters.Add("@EmpId", SqlDbType.NVarChar, 50).Value = employee.EmpId;
                com.Parameters.Add("@EmpName", SqlDbType.NVarChar, 100).Value = employee.EmpName;
                com.Parameters.Add("@EmpAge", SqlDbType.Int).Value = int.Parse(employee.Age);
                com.Parameters.Add("@EmpContact", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrEmpty(employee.ContactNo) ? (object)DBNull.Value : employee.ContactNo;
                com.Parameters.Add("@EmpGender", SqlDbType.NVarChar, 10).Value =
                    string.IsNullOrEmpty(employee.Gender) ? (object)DBNull.Value : employee.Gender;

                if (employee.CreatedBy > 0)
                    com.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = employee.CreatedBy;
                else
                    com.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = DBNull.Value;

                con.Open();
                rows = com.ExecuteNonQuery();
            }

            return rows > 0;
        }

        public bool UpdateEmployee(Employee employee)
        {
            int rows;

            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(UpdateQuery, con))
            {
                com.Parameters.Add("@EmpName", SqlDbType.NVarChar, 100).Value = employee.EmpName;
                com.Parameters.Add("@EmpAge", SqlDbType.Int).Value = int.Parse(employee.Age);
                com.Parameters.Add("@EmpContact", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrEmpty(employee.ContactNo) ? (object)DBNull.Value : employee.ContactNo;
                com.Parameters.Add("@EmpGender", SqlDbType.NVarChar, 10).Value =
                    string.IsNullOrEmpty(employee.Gender) ? (object)DBNull.Value : employee.Gender;
                com.Parameters.Add("@EmpId", SqlDbType.NVarChar, 50).Value = employee.EmpId;

                con.Open();
                rows = com.ExecuteNonQuery();
            }

            return rows > 0;
        }

        public bool DeleteEmployee(Employee employee)
        {
            int rows;

            using (SqlConnection con = new SqlConnection(myConn))
            using (SqlCommand com = new SqlCommand(DeleteQuery, con))
            {
                com.Parameters.Add("@EmpId", SqlDbType.NVarChar, 50).Value = employee.EmpId;
                con.Open();
                rows = com.ExecuteNonQuery();
            }

            return rows > 0;
        }
    }
}
