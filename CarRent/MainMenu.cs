using AdminLoginCarRent;
using System;
using System.Windows.Forms;

namespace CarRent
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void SignupBtn_Click(object sender, EventArgs e)
        {
            SignupMenu.Signupmenu signupmenu = new SignupMenu.Signupmenu(this);
            signupmenu.Show();
            this.Hide();
        }

        private void AdminLoginBtn_Click(object sender, EventArgs e)
        {
            AdminLogin Adminlogin = new AdminLogin(this);
            Adminlogin.Show();
            this.Hide();
        }

        private void UserLoginBtn_Click(object sender, EventArgs e)
        {
            UserLogin.UserLogin userLogin = new UserLogin.UserLogin(this);
            userLogin.Show();
            this.Hide();
        }
    }
}
