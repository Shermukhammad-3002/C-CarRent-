using Homepage;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using CarRent;

namespace UserLogin
{
    public partial class UserLogin : Form
    {

        private Form mainMenuForm;
        private int userId;
        private string username;

        public UserLogin(Form mainMenu)
        {
            InitializeComponent();
            mainMenuForm = mainMenu;
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            string inputUsername = txtUsername.Text;
            string password = txtPassword.Text;

            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CarRentDB;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT UserID, Username FROM Users WHERE Username=@username AND Password=@password";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", inputUsername);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            this.userId = reader.GetInt32(0);
                            this.username = reader.GetString(1);

                            MessageBox.Show("Login successful!");

                            HomePage home = new HomePage(this, mainMenuForm, this.userId, this.username);
                            home.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.");
                        }
                    }
                }
            }
        }

        private void Backtomenu_Click(object sender, EventArgs e)
        {
            mainMenuForm.Show();
            this.Close();
        }
    }
}
