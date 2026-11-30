using System;
using System.Windows.Forms;

namespace EmployeeDetails
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Creates dbCompanyApp + both tables if they are missing (Section 5.3 of the lab manual).
            // If this fails, the real error is shown by the first query.
            Db.EnsureDatabase();

            // The application always starts at login, never at the CRUD form.
            Application.Run(new frmLogin());
        }
    }
}
