using System;
using System.Windows.Forms;
using OnlineCourseSystem.Data;
using OnlineCourseSystem.Models;

namespace OnlineCourseSystem.Forms
{
    public partial class frmLogin : Form
    {
        private readonly AuthRepository _authRepo = new AuthRepository();

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblStatus.Text = "Please enter username and password.";
                return;
            }

            string hash = PasswordHelper.Hash(password);
            var row = _authRepo.Login(username, hash);

            if (row == null)
            {
                lblStatus.Text = "Invalid username or password.";
                txtPassword.Clear();
                return;
            }

            // Build the right subclass of User for this account's role.
            User user;
            if (row["Role"].ToString() == "Admin")
                user = new Admin();
            else
                user = new Student();

            user.UserID = Convert.ToInt32(row["UserID"]);
            user.FullName = row["FullName"].ToString();
            user.Username = row["Username"].ToString();

            this.Hide();

            // Polymorphism: GetRole() returns a different value for each subclass,
            // and decides which screen opens.
            if (user.GetRole() == "Admin")
            {
                var main = new frmMain((Admin)user);
                main.FormClosed += (s, args) => OnMainClosed(main.LoggedOut);
                main.Show();
            }
            else
            {
                var portal = new frmStudentPortal((Student)user);
                portal.FormClosed += (s, args) => OnMainClosed(portal.LoggedOut);
                portal.Show();
            }
        }

        // Logout returns to the login screen; closing the window with X exits the app.
        private void OnMainClosed(bool loggedOut)
        {
            if (loggedOut)
            {
                txtUsername.Clear();
                txtPassword.Clear();
                lblStatus.Text = "";
                this.Show();
                txtUsername.Focus();
            }
            else
            {
                this.Close();
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }
    }
}
