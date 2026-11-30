using System;
using System.Drawing;
using System.Windows.Forms;

namespace EmployeeDetails
{
    public partial class frmLogin : Form
    {
        private readonly User _user = new User();

        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                ShowError("Please enter username and password.");
                return;
            }

            try
            {
                int userId = _user.ValidateLogin(username, password);

                if (userId <= 0)
                {
                    MessageBox.Show("Wrong username or password, please try again.",
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtUsername.Clear();
                    txtPassword.Clear();
                    txtUsername.Focus();
                    ShowError("Login failed.");
                    return;
                }

                // Remember who logged in: Emp_details.CreatedBy is stamped from this.
                Session.UserID = userId;
                Session.Username = username;

                frmDashboard dashboard = new frmDashboard();
                dashboard.Show();
                Hide();
            }
            catch (Exception ex)
            {
                ShowError("Database error: " + ex.Message);
                MessageBox.Show("Database error:" + Environment.NewLine + ex.Message,
                    "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (frmRegister register = new frmRegister())
            {
                if (register.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = register.RegisteredUsername;
                    txtPassword.Clear();
                    lblError.ForeColor = Color.SeaGreen;
                    lblError.Text = "Account created successfully. Please log in.";
                    txtPassword.Focus();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            lblError.Text = string.Empty;
            txtUsername.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Closing the login window ends the application (no orphan process).
            Application.Exit();
        }

        private void ShowError(string message)
        {
            lblError.ForeColor = Color.Firebrick;
            lblError.Text = message;
        }
    }
}
