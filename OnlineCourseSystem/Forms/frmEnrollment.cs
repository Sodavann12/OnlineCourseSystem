using System;
using System.Data;
using System.Windows.Forms;
using OnlineCourseSystem.Data;

namespace OnlineCourseSystem.Forms
{
    public partial class frmEnrollment : Form
    {
        private readonly EnrollmentRepository _enrollmentRepo = new EnrollmentRepository();
        private readonly LookupRepository _lookupRepo = new LookupRepository();
        private int _selectedId = 0;

        public frmEnrollment()
        {
            InitializeComponent();
        }

        private void frmEnrollment_Load(object sender, EventArgs e)
        {
            try
            {
                cboStudent.DisplayMember = "FullName";
                cboStudent.ValueMember = "UserID";
                cboStudent.DataSource = _lookupRepo.GetStudents();

                cboCourse.DisplayMember = "CourseName";
                cboCourse.ValueMember = "CourseID";
                cboCourse.DataSource = _lookupRepo.GetCoursesLookup();

                cboStatus.Items.AddRange(new object[] { "Pending", "Active", "Cancelled" });
                cboPaymentStatus.Items.AddRange(new object[] { "Pending", "Paid", "Failed" });

                LoadEnrollments();
                ClearForm();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // Selecting a course auto-fills the payment amount with that course's price.
        private void cboCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            var row = cboCourse.SelectedItem as DataRowView;
            if (row != null)
            {
                txtAmount.Text = row["Price"].ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                ValidateForm();
                _enrollmentRepo.Add(
                    Convert.ToInt32(cboStudent.SelectedValue),
                    Convert.ToInt32(cboCourse.SelectedValue),
                    cboStatus.SelectedItem.ToString(),
                    decimal.Parse(txtAmount.Text),
                    cboPaymentStatus.SelectedItem.ToString());
                LoadEnrollments();
                ClearForm();
                MessageBox.Show("Enrollment and payment added.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Click an enrollment in the list first.");
                return;
            }
            try
            {
                ValidateForm();
                _enrollmentRepo.Update(
                    _selectedId,
                    cboStatus.SelectedItem.ToString(),
                    decimal.Parse(txtAmount.Text),
                    cboPaymentStatus.SelectedItem.ToString());
                LoadEnrollments();
                ClearForm();
                MessageBox.Show("Enrollment and payment updated.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Click an enrollment in the list first.");
                return;
            }
            if (MessageBox.Show("Delete this enrollment and its payment?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                _enrollmentRepo.Delete(_selectedId);
                LoadEnrollments();
                ClearForm();
                MessageBox.Show("Enrollment deleted.");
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
                dgvEnrollments.DataSource = keyword.Length == 0
                    ? _enrollmentRepo.GetAll()
                    : _enrollmentRepo.Search(keyword);
                HideIdColumns();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadEnrollments();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Student and Course cannot be changed once an enrollment exists,
        // since that would effectively make it a different enrollment.
        private void dgvEnrollments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvEnrollments.Rows[e.RowIndex];

            _selectedId = Convert.ToInt32(row.Cells["EnrollmentID"].Value);
            cboStudent.SelectedValue = Convert.ToInt32(row.Cells["StudentID"].Value);
            cboCourse.SelectedValue = Convert.ToInt32(row.Cells["CourseID"].Value);
            cboStatus.SelectedItem = row.Cells["Status"].Value.ToString();
            txtAmount.Text = row.Cells["Amount"].Value.ToString();
            cboPaymentStatus.SelectedItem = row.Cells["PaymentStatus"].Value.ToString();

            cboStudent.Enabled = false;
            cboCourse.Enabled = false;
        }

        private void LoadEnrollments()
        {
            dgvEnrollments.DataSource = _enrollmentRepo.GetAll();
            HideIdColumns();
        }

        private void HideIdColumns()
        {
            if (dgvEnrollments.Columns["StudentID"] != null) dgvEnrollments.Columns["StudentID"].Visible = false;
            if (dgvEnrollments.Columns["CourseID"] != null) dgvEnrollments.Columns["CourseID"].Visible = false;
            if (dgvEnrollments.Columns["PaymentID"] != null) dgvEnrollments.Columns["PaymentID"].Visible = false;
        }

        private void ValidateForm()
        {
            if (cboStudent.SelectedValue == null) throw new ArgumentException("Please choose a student.");
            if (cboCourse.SelectedValue == null) throw new ArgumentException("Please choose a course.");
            if (cboStatus.SelectedItem == null) throw new ArgumentException("Please choose an enrollment status.");
            if (cboPaymentStatus.SelectedItem == null) throw new ArgumentException("Please choose a payment status.");

            decimal amount;
            if (!decimal.TryParse(txtAmount.Text, out amount) || amount < 0)
                throw new ArgumentException("Amount must be a valid non-negative number.");
        }

        private void ClearForm()
        {
            _selectedId = 0;
            cboStudent.Enabled = true;
            cboCourse.Enabled = true;
            cboStudent.SelectedIndex = -1;
            cboCourse.SelectedIndex = -1;
            cboStatus.SelectedIndex = -1;
            cboPaymentStatus.SelectedIndex = -1;
            txtAmount.Clear();
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
