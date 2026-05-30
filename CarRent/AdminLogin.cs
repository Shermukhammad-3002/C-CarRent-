using Admindashboard;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using CarRent;

namespace AdminLoginCarRent
{
    public partial class AdminLogin : Form
    {
        private Form mainMenuForm;

        public AdminLogin(Form callingForm)
        {
            InitializeComponent();
            mainMenuForm = callingForm;
        }

        public AdminLogin()
        {
            InitializeComponent();
        }

        private void Loginbtn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text; 
            string password = txtPassword.Text; 

            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CarRentDB;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Admins WHERE Username=@username AND Password=@password";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    int result = (int)cmd.ExecuteScalar();

                    if (result > 0)
                    {
                        MessageBox.Show("Login successful!");
                        this.Hide();
                        Admindashboard.AdminDashboard dashboard = new Admindashboard.AdminDashboard(this);
                        dashboard.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.");
                    }
                }
            }
        }

        private void Backtomenu_Click(object sender, EventArgs e)
        {
            if (mainMenuForm != null)
                mainMenuForm.Show();

            this.Close();
        }
    }
}
