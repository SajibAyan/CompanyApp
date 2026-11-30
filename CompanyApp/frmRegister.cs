using System;
using System.Drawing;
using System.Windows.Forms;

namespace EmployeeDetails
{
    public partial class frmRegister : Form
    {
        private readonly User _user = new User();

        public string RegisteredUsername { get; private set; }

        public frmRegister()
        {
            InitializeComponent();
            RegisteredUsername = string.Empty;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConPassword.Text;

            // The original app used && here, so it only complained when ALL boxes were empty.
            if (username.Length == 0 || password.Length == 0 || confirm.Length == 0)
            {
                ShowError("All fields are required.");
                return;
            }

            if (username.Contains(" "))
            {
                ShowError("Username cannot contain spaces.");
                return;
            }

            if (username.Length > 50 || password.Length > 200)
            {
                ShowError("Username or password is too long.");
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtConPassword.Clear();
                txtPassword.Focus();
                ShowError("Passwords do not match.");
                return;
            }

            try
            {
                if (_user.UsernameExists(username))
                {
                    MessageBox.Show("Username already exists. Choose another.", "Registration Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ShowError("Username already exists.");
                    return;
                }

                _user.RegisterUser(username, password);
            }
            catch (Exception ex)
            {
                ShowError("Database error: " + ex.Message);
                MessageBox.Show("Database error:" + Environment.NewLine + ex.Message,
                    "Register", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Account created successfully! Please log in.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            RegisteredUsername = username;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtConPassword.Clear();
            lblError.Text = string.Empty;
            txtUsername.Focus();
        }

        private void ShowError(string message)
        {
            lblError.ForeColor = Color.Firebrick;
            lblError.Text = message;
        }
    }
}
