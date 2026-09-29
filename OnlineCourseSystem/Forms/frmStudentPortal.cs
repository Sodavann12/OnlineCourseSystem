using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using OnlineCourseSystem.Data;
using OnlineCourseSystem.Models;

namespace OnlineCourseSystem.Forms
{
    // Student-facing screen. Maps to the Student class in the UML:
    //   SearchCourse()   -> Browse Courses tab (search box)
    //   PurchaseCourse() -> Purchase button
    //   ViewMyCourse()   -> My Courses tab
    //   ViewLesson()     -> lessons list under My Courses
    public partial class frmStudentPortal : Form
    {
        private readonly Student _student;
        private readonly CourseRepository _courseRepo = new CourseRepository();
        private readonly EnrollmentRepository _enrollmentRepo = new EnrollmentRepository();
        private readonly LessonRepository _lessonRepo = new LessonRepository();

        // Set when the user clicks Logout, so the login screen knows to reappear.
        public bool LoggedOut { get; private set; }

        public frmStudentPortal(Student student)
        {
            InitializeComponent();
            _student = student;

            StyleGrid(dgvCourses);
            StyleGrid(dgvMyCourses);
            StyleGrid(dgvLessons);
        }

        private void frmStudentPortal_Load(object sender, EventArgs e)
        {
            // GetRole() is the polymorphic method from the User hierarchy.
            lblWelcome.Text = "Logged in as " + _student.FullName + " (" + _student.GetRole() + ")";
            ShowBrowse();
        }

        // ---------- Tab switching ----------

        private void btnBrowseTab_Click(object sender, EventArgs e)
        {
            ShowBrowse();
        }

        private void btnMyTab_Click(object sender, EventArgs e)
        {
            ShowMyCourses();
        }

        private void ShowBrowse()
        {
            pnlBrowse.Visible = true;
            pnlMy.Visible = false;
            HighlightTab(btnBrowseTab, true);
            HighlightTab(btnMyTab, false);
            LoadCourses();
        }

        private void ShowMyCourses()
        {
            pnlBrowse.Visible = false;
            pnlMy.Visible = true;
            HighlightTab(btnBrowseTab, false);
            HighlightTab(btnMyTab, true);
            LoadMyCourses();
        }

        private static void HighlightTab(Button b, bool active)
        {
            b.BackColor = active
                ? Color.FromArgb(37, 99, 235)
                : Color.FromArgb(226, 232, 240);
            b.ForeColor = active ? Color.White : Color.FromArgb(30, 41, 59);
        }

        // ---------- Browse / search / purchase ----------

        private void LoadCourses()
        {
            try
            {
                dgvCourses.DataSource = _courseRepo.GetAll();
                HideCourseColumns();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void HideCourseColumns()
        {
            if (dgvCourses.Columns["InstructorID"] != null) dgvCourses.Columns["InstructorID"].Visible = false;
            if (dgvCourses.Columns["CategoryID"] != null) dgvCourses.Columns["CategoryID"].Visible = false;
            if (dgvCourses.Columns["Description"] != null) dgvCourses.Columns["Description"].FillWeight = 200;
            if (dgvCourses.Columns["CourseID"] != null) dgvCourses.Columns["CourseID"].FillWeight = 40;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                dgvCourses.DataSource = keyword.Length == 0
                    ? _courseRepo.GetAll()
                    : _courseRepo.Search(keyword);
                HideCourseColumns();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadCourses();
        }

        private void btnPurchase_Click(object sender, EventArgs e)
        {
            if (dgvCourses.CurrentRow == null)
            {
                MessageBox.Show("Click a course in the list first.");
                return;
            }

            DataGridViewRow row = dgvCourses.CurrentRow;
            int courseId = Convert.ToInt32(row.Cells["CourseID"].Value);
            string courseName = row.Cells["CourseName"].Value.ToString();
            decimal price = Convert.ToDecimal(row.Cells["Price"].Value);

            if (MessageBox.Show(
                    "Purchase \"" + courseName + "\" for $" + price.ToString("0.00") + "?\n\n" +
                    "(Payment is simulated in this system.)",
                    "Confirm purchase", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                // Creates the enrollment and its payment together in one transaction.
                _enrollmentRepo.Add(_student.UserID, courseId, "Active", price, "Paid");
                MessageBox.Show("Purchase complete! You can find it under My Courses.");
                ShowMyCourses();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("You have already purchased this course.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // Implements the Student class's ViewCourseDetail() method from the UML.
        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            OpenDetail();
        }

        private void dgvCourses_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) OpenDetail();
        }

        private void OpenDetail()
        {
            if (dgvCourses.CurrentRow == null)
            {
                MessageBox.Show("Click a course in the list first.");
                return;
            }

            var view = (System.Data.DataRowView)dgvCourses.CurrentRow.DataBoundItem;
            using (var f = new frmCourseDetail(_student.UserID, view.Row))
            {
                f.ShowDialog();
                if (f.Purchased) ShowMyCourses();
            }
        }

        // ---------- My courses and lessons ----------

        private void LoadMyCourses()
        {
            try
            {
                dgvMyCourses.DataSource = _enrollmentRepo.GetByStudent(_student.UserID);
                if (dgvMyCourses.Columns["EnrollmentID"] != null) dgvMyCourses.Columns["EnrollmentID"].Visible = false;
                if (dgvMyCourses.Columns["CourseID"] != null) dgvMyCourses.Columns["CourseID"].Visible = false;

                dgvLessons.DataSource = null;
                lblLessons.Text = "Lessons \u2013 click one of your courses above to see its lessons";
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void dgvMyCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvMyCourses.Rows[e.RowIndex];

            string courseName = row.Cells["CourseName"].Value.ToString();
            string status = row.Cells["Status"].Value.ToString();

            // Lessons are only available while the enrollment is Active.
            if (status != "Active")
            {
                dgvLessons.DataSource = null;
                lblLessons.Text = "Lessons \u2013 not available: this enrollment is " + status;
                return;
            }

            try
            {
                int courseId = Convert.ToInt32(row.Cells["CourseID"].Value);
                dgvLessons.DataSource = _lessonRepo.GetByCourse(courseId);
                if (dgvLessons.Columns["LessonID"] != null) dgvLessons.Columns["LessonID"].Visible = false;
                lblLessons.Text = "Lessons \u2013 " + courseName;
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // ---------- Logout ----------

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Log out?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LoggedOut = true;
                this.Close();
            }
        }

        // ---------- Helpers ----------

        private static void StyleGrid(DataGridView g)
        {
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Color.FromArgb(226, 232, 240);
            g.RowHeadersVisible = false;
            g.RowTemplate.Height = 36;
            g.EnableHeadersVisualStyles = false;

            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 42;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 41, 59);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            g.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            g.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            g.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
