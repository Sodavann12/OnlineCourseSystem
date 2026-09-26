using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using OnlineCourseSystem.Data;
using OnlineCourseSystem.Models;

namespace OnlineCourseSystem.Forms
{
    public partial class frmPerson : Form
    {
        private readonly PersonRepository _personRepo = new PersonRepository();
        private int _selectedId = 0;

        // Which role this form starts on when opened from the dashboard.
        // The user can still switch roles with the radio buttons once it's open.
        private readonly string _initialRole;

        public frmPerson(string initialRole)
        {
            InitializeComponent();
            _initialRole = initialRole;
        }

        private void frmPerson_Load(object sender, EventArgs e)
        {
            if (_initialRole == "Instructor")
                rbInstructor.Checked = true;
            else
                rbStudent.Checked = true;

            LoadGrid();
            ClearForm();
        }

        private string CurrentRole
        {
            get { return rbInstructor.Checked ? "Instructor" : "Student"; }
        }

        private void rbRole_CheckedChanged(object sender, EventArgs e)
        {
            bool isStudent = CurrentRole == "Student";
            lblPhone.Visible = isStudent;
            txtPhone.Visible = isStudent;
            lblEmail.Visible = isStudent;
            txtEmail.Visible = isStudent;
            lblSpecialty.Visible = !isStudent;
            txtSpecialty.Visible = !isStudent;

            lblFormTitle.Text = isStudent ? "Student details" : "Instructor details";
            LoadGrid();
            ClearForm();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFullName.Text)) throw new ArgumentException("Full name is required.");
                if (string.IsNullOrWhiteSpace(txtUsername.Text)) throw new ArgumentException("Username is required.");
                if (string.IsNullOrWhiteSpace(txtPassword.Text)) throw new ArgumentException("Password is required for a new account.");

                string hash = PasswordHelper.Hash(txtPassword.Text);
                _personRepo.Add(CurrentRole, txtFullName.Text.Trim(), txtUsername.Text.Trim(), hash,
                    txtPhone.Text.Trim(), txtEmail.Text.Trim(), txtSpecialty.Text.Trim());

                LoadGrid();
                ClearForm();
                MessageBox.Show(CurrentRole + " added.");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("That username is already taken. Please choose another.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Click a row in the list first.");
                return;
            }
            try
            {
                if (string.IsNullOrWhiteSpace(txtFullName.Text)) throw new ArgumentException("Full name is required.");
                if (string.IsNullOrWhiteSpace(txtUsername.Text)) throw new ArgumentException("Username is required.");

                // Leave the password unchanged unless the box was filled in.
                string newHash = string.IsNullOrWhiteSpace(txtPassword.Text)
                    ? null
                    : PasswordHelper.Hash(txtPassword.Text);

                _personRepo.Update(_selectedId, txtFullName.Text.Trim(), txtUsername.Text.Trim(),
                    txtPhone.Text.Trim(), txtEmail.Text.Trim(), txtSpecialty.Text.Trim(), newHash);

                LoadGrid();
                ClearForm();
                MessageBox.Show(CurrentRole + " updated.");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("That username is already taken. Please choose another.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Click a row in the list first.");
                return;
            }
            if (MessageBox.Show("Delete this " + CurrentRole.ToLower() + "?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                _personRepo.Delete(_selectedId);
                LoadGrid();
                ClearForm();
                MessageBox.Show(CurrentRole + " deleted.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("This " + CurrentRole.ToLower() +
                    " still has related records (courses, enrollments or reviews), so they cannot be deleted.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                dgvPeople.DataSource = keyword.Length == 0
                    ? _personRepo.GetByRole(CurrentRole)
                    : _personRepo.SearchByRole(CurrentRole, keyword);
                HideIdColumns();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadGrid();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvPeople_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvPeople.Rows[e.RowIndex];

            _selectedId = Convert.ToInt32(row.Cells["UserID"].Value);
            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtSpecialty.Text = row.Cells["Specialty"].Value.ToString();
            txtPassword.Clear(); // leave blank = keep existing password on Update
        }

        private void LoadGrid()
        {
            dgvPeople.DataSource = _personRepo.GetByRole(CurrentRole);
            HideIdColumns();
        }

        private void HideIdColumns()
        {
            // Only show the columns relevant to the currently selected role.
            bool isStudent = CurrentRole == "Student";
            if (dgvPeople.Columns["Phone"] != null) dgvPeople.Columns["Phone"].Visible = isStudent;
            if (dgvPeople.Columns["Email"] != null) dgvPeople.Columns["Email"].Visible = isStudent;
            if (dgvPeople.Columns["Specialty"] != null) dgvPeople.Columns["Specialty"].Visible = !isStudent;
        }

        private void ClearForm()
        {
            _selectedId = 0;
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtSpecialty.Clear();
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
