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

            var admin = new Admin
            {
                UserID = Convert.ToInt32(row["UserID"]),
                FullName = row["FullName"].ToString(),
                Username = row["Username"].ToString()
            };

            this.Hide();
            var main = new frmMain(admin);
            main.FormClosed += (s, args) =>
            {
                if (main.LoggedOut)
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
            };
            main.Show();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
