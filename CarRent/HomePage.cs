using System;
using System.Windows.Forms;
using CarRent;

namespace Homepage
{
    public partial class HomePage : Form
    {

        private Form loginForm;
        private Form mainMenuForm;
        private int userId;
        private string username;

        public HomePage(Form loginForm, Form mainMenu, int userId, string username)
        {
            InitializeComponent();
            this.loginForm = loginForm;
            this.mainMenuForm = mainMenu;
            this.userId = userId;
            this.username = username;
        }

        private void Logoutbtn_Click(object sender, EventArgs e)
        {
            if (mainMenuForm != null)
                mainMenuForm.Show(); 
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Fullcarlist.Fullcarlist fullListForm = new Fullcarlist.Fullcarlist(this, mainMenuForm, userId, username);
            fullListForm.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Fullcarlist.Fullcarlist fullListForm = new Fullcarlist.Fullcarlist(this, mainMenuForm, userId, username);
            fullListForm.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Fullcarlist.Fullcarlist fullListForm = new Fullcarlist.Fullcarlist(this, mainMenuForm, userId, username);
            fullListForm.Show();
            this.Hide();
        }
    }
}
