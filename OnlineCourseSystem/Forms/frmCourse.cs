using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using OnlineCourseSystem.Data;
using OnlineCourseSystem.Models;

namespace OnlineCourseSystem.Forms
{
    public partial class frmCourse : Form
    {
        private readonly CourseRepository _courseRepo = new CourseRepository();
        private readonly LookupRepository _lookupRepo = new LookupRepository();
        private int _selectedId = 0;   // 0 means no course is selected

        public frmCourse()
        {
            InitializeComponent();
        }

        private void frmCourse_Load(object sender, EventArgs e)
        {
            try
            {
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryID";
                cboCategory.DataSource = _lookupRepo.GetCategories();

                cboInstructor.DisplayMember = "FullName";
                cboInstructor.ValueMember = "UserID";
                cboInstructor.DataSource = _lookupRepo.GetInstructors();

                LoadCourses();
                ClearForm();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // ---------- Add / Update / Delete ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _courseRepo.Add(ReadForm());
                LoadCourses();
                ClearForm();
                MessageBox.Show("Course added.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Click a course in the list first.");
                return;
            }
            try
            {
                _courseRepo.Update(ReadForm());
                LoadCourses();
                ClearForm();
                MessageBox.Show("Course updated.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Click a course in the list first.");
                return;
            }
            if (MessageBox.Show("Delete this course?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                _courseRepo.Delete(_selectedId);
                LoadCourses();
                ClearForm();
                MessageBox.Show("Course deleted.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("This course already has enrollments or reviews, so it cannot be deleted.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // ---------- Search ----------

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                dgvCourses.DataSource = keyword.Length == 0
                    ? _courseRepo.GetAll()
                    : _courseRepo.Search(keyword);
                HideIdColumns();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadCourses();
        }

        // ---------- Grid click: copy the row into the input boxes ----------

        private void dgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvCourses.Rows[e.RowIndex];

            _selectedId = Convert.ToInt32(row.Cells["CourseID"].Value);
            txtCourseName.Text = row.Cells["CourseName"].Value.ToString();
            txtDescription.Text = row.Cells["Description"].Value.ToString();
            txtPrice.Text = row.Cells["Price"].Value.ToString();
            cboCategory.SelectedValue = Convert.ToInt32(row.Cells["CategoryID"].Value);
            cboInstructor.SelectedValue = Convert.ToInt32(row.Cells["InstructorID"].Value);
        }

        // ---------- Helpers ----------

        private void LoadCourses()
        {
            dgvCourses.DataSource = _courseRepo.GetAll();
            HideIdColumns();
        }

        private void HideIdColumns()
        {
            if (dgvCourses.Columns["InstructorID"] != null) dgvCourses.Columns["InstructorID"].Visible = false;
            if (dgvCourses.Columns["CategoryID"] != null) dgvCourses.Columns["CategoryID"].Visible = false;
        }

        private Course ReadForm()
        {
            if (string.IsNullOrWhiteSpace(txtCourseName.Text))
                throw new ArgumentException("Course name is required.");

            decimal price;
            if (!decimal.TryParse(txtPrice.Text, out price))
                throw new ArgumentException("Price must be a number.");

            if (cboCategory.SelectedValue == null || cboInstructor.SelectedValue == null)
                throw new ArgumentException("Please choose a category and an instructor.");

            return new Course
            {
                CourseID = _selectedId,
                CourseName = txtCourseName.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Price = price,   // the Course class rejects negative prices
                CategoryID = Convert.ToInt32(cboCategory.SelectedValue),
                InstructorID = Convert.ToInt32(cboInstructor.SelectedValue)
            };
        }

        private void ClearForm()
        {
            _selectedId = 0;
            txtCourseName.Clear();
            txtDescription.Clear();
            txtPrice.Clear();
            cboCategory.SelectedIndex = -1;
            cboInstructor.SelectedIndex = -1;
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvCourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}