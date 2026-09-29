using System;
using System.Windows.Forms;
using OnlineCourseSystem.Models;

namespace OnlineCourseSystem.Forms
{
    public partial class frmMain : Form
    {
        private readonly Admin _currentUser;

        // Set when the user clicks Logout, so the login screen knows to reappear.
        public bool LoggedOut { get; private set; }

        public frmMain(Admin admin)
        {
            InitializeComponent();
            _currentUser = admin;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Logged in as " + _currentUser.FullName + " (Admin)";
        }

        private void btnCourses_Click(object sender, EventArgs e)
        {
            using (var f = new frmCourse())
            {
                f.ShowDialog();
            }
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            using (var f = new frmCategory())
            {
                f.ShowDialog();
            }
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            using (var f = new frmPerson("Student"))
            {
                f.ShowDialog();
            }
        }

        private void btnInstructors_Click(object sender, EventArgs e)
        {
            using (var f = new frmPerson("Instructor"))
            {
                f.ShowDialog();
            }
        }

        private void btnEnrollments_Click(object sender, EventArgs e)
        {
            using (var f = new frmEnrollment())
            {
                f.ShowDialog();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Log out?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LoggedOut = true;
                this.Close();
            }
        }
    }
}