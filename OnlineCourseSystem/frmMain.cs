using System;
using System.Windows.Forms;
using OnlineCourseSystem.Models;

namespace OnlineCourseSystem.Forms
{
    public partial class frmMain : Form
    {
        private readonly Admin _currentUser;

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

        // TODO: wire these up once the matching forms are built by teammates
        private void btnStudents_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Student management form is not built yet.");
        }

        private void btnInstructors_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Instructor management form is not built yet.");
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
                this.Close();
            }
        }
    }
}
