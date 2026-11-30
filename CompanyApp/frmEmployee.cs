using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace EmployeeDetails
{
    public partial class frmEmployee : Form
    {
        private readonly Employee _employee = new Employee();
        private string _selectedEmpId;

        public frmEmployee()
        {
            InitializeComponent();
        }

        private void frmEmployee_Load(object sender, EventArgs e)
        {
            // Never touch the database in the constructor: the VS designer runs it too.
            cboGender.SelectedIndex = 0;
            LoadGrid(string.Empty);
            SetStatus("Logged in as " + Session.Username + " (UserID " + Session.UserID + ").");
        }

        private void LoadGrid(string keyword)
        {
            try
            {
                DataTable table = _employee.GetEmployees(keyword);
                dgvEmployeeDetails.DataSource = table;
                FormatGrid();
                lblCount.Text = "Total employees: " + table.Rows.Count;
                ClearControls();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void FormatGrid()
        {
            if (dgvEmployeeDetails.Columns.Count == 0) return;

            dgvEmployeeDetails.Columns["EmpId"].HeaderText = "Emp ID";
            dgvEmployeeDetails.Columns["EmpName"].HeaderText = "Employee Name";
            dgvEmployeeDetails.Columns["EmpAge"].HeaderText = "Age";
            dgvEmployeeDetails.Columns["EmpContact"].HeaderText = "Contact #";
            dgvEmployeeDetails.Columns["EmpGender"].HeaderText = "Gender";
            dgvEmployeeDetails.Columns["CreatedBy"].HeaderText = "Created By";
        }

        // Bind by column NAME, not by index: adding a column must not shift the fields.
        private void dgvEmployeeDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ShowRow(e.RowIndex);
        }

        private void dgvEmployeeDetails_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            ShowRow(e.RowIndex);
        }

        private void ShowRow(int index)
        {
            if (index < 0 || index >= dgvEmployeeDetails.Rows.Count) return;

            DataGridViewRow row = dgvEmployeeDetails.Rows[index];
            if (row.Cells["EmpId"].Value == null) return;

            txtEmpId.Text = Convert.ToString(row.Cells["EmpId"].Value);
            txtEmpName.Text = Convert.ToString(row.Cells["EmpName"].Value);
            txtAge.Text = Convert.ToString(row.Cells["EmpAge"].Value);
            txtContactNo.Text = Convert.ToString(row.Cells["EmpContact"].Value);
            cboGender.Text = Convert.ToString(row.Cells["EmpGender"].Value);

            _selectedEmpId = txtEmpId.Text;
            SetStatus("Selected " + _selectedEmpId + " - created by " +
                      Convert.ToString(row.Cells["CreatedBy"].Value));
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Employee employee = new Employee();
            if (!ReadControls(employee)) return;

            try
            {
                if (_employee.EmployeeExists(employee.EmpId))
                {
                    Warn("Employee ID '" + employee.EmpId + "' already exists.");
                    return;
                }

                employee.CreatedBy = Session.UserID;   // the foreign key, set from Session

                if (_employee.InsertEmployee(employee))
                {
                    MessageBox.Show("Employee has been added successfully.", "Add",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadGrid(txtSearchEmp.Text.Trim());
                    SetStatus("Added " + employee.EmpId + ".");
                }
                else
                {
                    Warn("The employee could not be added.");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedEmpId == null)
            {
                Warn("Select an employee from the grid first.");
                return;
            }

            Employee employee = new Employee();
            if (!ReadControls(employee)) return;

            try
            {
                employee.EmpId = _selectedEmpId;   // the ID of the selected row, not the textbox

                if (_employee.UpdateEmployee(employee))
                {
                    MessageBox.Show("Employee has been updated successfully.", "Update",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadGrid(txtSearchEmp.Text.Trim());
                    SetStatus("Updated " + _selectedEmpId + ".");
                }
                else
                {
                    Warn("The employee could not be updated.");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedEmpId == null)
            {
                Warn("Select an employee from the grid first.");
                return;
            }

            if (MessageBox.Show("Delete employee '" + _selectedEmpId + "'?", "Confirm delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                Employee employee = new Employee();
                employee.EmpId = _selectedEmpId;

                if (_employee.DeleteEmployee(employee))
                {
                    MessageBox.Show("Employee has been deleted successfully.", "Delete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadGrid(txtSearchEmp.Text.Trim());
                    SetStatus("Deleted " + _selectedEmpId + ".");
                }
                else
                {
                    Warn("The employee could not be deleted.");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
            SetStatus("Fields cleared.");
        }

        private void btnSearchEmp_Click(object sender, EventArgs e)
        {
            LoadGrid(txtSearchEmp.Text.Trim());
            SetStatus("Search: '" + txtSearchEmp.Text.Trim() + "'.");
        }

        private void txtSearchEmp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            btnSearchEmp_Click(sender, EventArgs.Empty);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool ReadControls(Employee employee)
        {
            employee.EmpId = txtEmpId.Text.Trim();
            employee.EmpName = txtEmpName.Text.Trim();
            employee.Age = txtAge.Text.Trim();
            employee.ContactNo = txtContactNo.Text.Trim();
            employee.Gender = cboGender.Text;

            if (employee.EmpId.Length == 0)
            {
                Warn("Employee ID is required.");
                txtEmpId.Focus();
                return false;
            }

            if (employee.EmpId.Length > 50)
            {
                Warn("Employee ID can be at most 50 characters.");
                txtEmpId.Focus();
                return false;
            }

            if (employee.EmpName.Length == 0)
            {
                Warn("Employee name is required.");
                txtEmpName.Focus();
                return false;
            }

            if (employee.EmpName.Length > 100)
            {
                Warn("Employee name can be at most 100 characters.");
                txtEmpName.Focus();
                return false;
            }

            int age;
            if (!int.TryParse(employee.Age, out age) || age <= 0 || age > 120)
            {
                Warn("Age must be a number between 1 and 120.");
                txtAge.Focus();
                return false;
            }

            if (employee.ContactNo.Length > 20)
            {
                Warn("Contact number can be at most 20 characters.");
                txtContactNo.Focus();
                return false;
            }

            if (employee.Gender.Length == 0)
            {
                Warn("Select a gender.");
                cboGender.Focus();
                return false;
            }

            return true;
        }

        private void ClearControls()
        {
            txtEmpId.Clear();
            txtEmpName.Clear();
            txtAge.Clear();
            txtContactNo.Clear();
            cboGender.SelectedIndex = 0;
            _selectedEmpId = null;
            dgvEmployeeDetails.ClearSelection();
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = Color.DimGray;
        }

        private void Warn(string message)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = Color.Firebrick;
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowError(Exception ex)
        {
            lblStatus.Text = "Database error: " + ex.Message;
            lblStatus.ForeColor = Color.Firebrick;
            MessageBox.Show("Database error:" + Environment.NewLine + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
