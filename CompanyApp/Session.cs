namespace EmployeeDetails
{
    /// <summary>
    /// Remembers who is logged in, so Emp_details.CreatedBy can be stamped.
    /// </summary>
    internal static class Session
    {
        public static int UserID { get; set; }
        public static string Username { get; set; }

        public static void Clear()
        {
            UserID = 0;
            Username = null;
        }
    }
}
