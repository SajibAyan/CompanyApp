using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace EmployeeDetails
{
    public partial class frmDashboard : Form
    {
        private readonly Employee _employee = new Employee();

        public frmDashboard()
        {
            InitializeComponent();
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            lblUser.Text = "Logged in as: " + Session.Username;
            LoadEmployees(string.Empty);
        }

        private void LoadEmployees(string keyword)
        {
            try
            {
                DataTable table = _employee.GetEmployees(keyword);
                dgvSearchResult.DataSource = table;
                FormatGrid();
                lblCount.Text = "Total employees: " + table.Rows.Count;
                SetStatus("Showing results for '" + keyword + "'.");
            }
            catch (Exception ex)
            {
                SetStatus("Database error: " + ex.Message);
                MessageBox.Show("Database error:" + Environment.NewLine + ex.Message,
                    "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            if (dgvSearchResult.Columns.Count == 0) return;

            dgvSearchResult.Columns["EmpId"].HeaderText = "Emp ID";
            dgvSearchResult.Columns["EmpName"].HeaderText = "Employee Name";
            dgvSearchResult.Columns["EmpAge"].HeaderText = "Age";
            dgvSearchResult.Columns["EmpContact"].HeaderText = "Contact";
            dgvSearchResult.Columns["EmpGender"].HeaderText = "Gender";
            dgvSearchResult.Columns["CreatedBy"].HeaderText = "Created By";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadEmployees(txtSearch.Text.Trim());
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadEmployees(string.Empty);
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            btnSearch_Click(sender, EventArgs.Empty);
        }

        // True while Logout is opening a fresh login form, so closing the
        // dashboard does not shut the whole application down.
        private bool _loggingOut;

        private void btnManageEmployee_Click(object sender, EventArgs e)
        {
            // Modal: the dashboard waits, then reloads so new rows appear immediately.
            using (frmEmployee employeeForm = new frmEmployee())
            {
                employeeForm.ShowDialog(this);
            }

            LoadEmployees(txtSearch.Text.Trim());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Logout",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            Session.Clear();

            _loggingOut = true;   // tell FormClosed not to kill the new login form

            frmLogin login = new frmLogin();
            login.Show();
            Close();   // closes the dashboard only, not the application
        }

        private void frmDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Closing the dashboard with X or Alt+F4 must end the program.
            // The real main form is the hidden login window, so without this
            // the process would stay alive with no window on screen.
            if (_loggingOut)
                return;

            Application.Exit();
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = Color.DimGray;
        }
    }
}
