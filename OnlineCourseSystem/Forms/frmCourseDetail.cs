using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using OnlineCourseSystem.Data;

namespace OnlineCourseSystem.Forms
{
    // Shows full details of one course before the student decides to purchase it.
    // Implements the Student class's ViewCourseDetail() method from the UML.
    public partial class frmCourseDetail : Form
    {
        private readonly LessonRepository _lessonRepo = new LessonRepository();
        private readonly EnrollmentRepository _enrollmentRepo = new EnrollmentRepository();

        private readonly int _studentId;
        private readonly int _courseId;
        private readonly decimal _price;

        // Result the caller (frmStudentPortal) checks after ShowDialog() returns,
        // so it knows whether to refresh the "My Courses" list.
        public bool Purchased { get; private set; }

        public frmCourseDetail(int studentId, DataRow courseRow)
        {
            InitializeComponent();

            _studentId = studentId;
            _courseId = Convert.ToInt32(courseRow["CourseID"]);
            _price = Convert.ToDecimal(courseRow["Price"]);

            lblCourseName.Text = courseRow["CourseName"].ToString();
            lblInstructor.Text = "Instructor: " + courseRow["Instructor"].ToString();
            lblCategory.Text = "Category: " + courseRow["Category"].ToString();
            lblPrice.Text = "$" + _price.ToString("0.00");
            txtDescription.Text = courseRow["Description"].ToString();
        }

        private void frmCourseDetail_Load(object sender, EventArgs e)
        {
            try
            {
                dgvLessons.DataSource = _lessonRepo.GetByCourse(_courseId);
                if (dgvLessons.Columns["LessonID"] != null) dgvLessons.Columns["LessonID"].Visible = false;
                if (dgvLessons.Columns["Content"] != null) dgvLessons.Columns["Content"].Visible = false;
                if (dgvLessons.Columns["VideoUrl"] != null) dgvLessons.Columns["VideoUrl"].Visible = false;

                lblLessonCount.Text = dgvLessons.Rows.Count + " lesson(s) included";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPurchase_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                    "Purchase \"" + lblCourseName.Text + "\" for " + lblPrice.Text + "?\n\n" +
                    "(Payment is simulated in this system.)",
                    "Confirm purchase", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _enrollmentRepo.Add(_studentId, _courseId, "Active", _price, "Paid");
                Purchased = true;
                MessageBox.Show("Purchase complete! You can find it under My Courses.");
                this.Close();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("You have already purchased this course.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
