using Homepage;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using CarRent;

namespace SignupMenu
{
    public partial class Signupmenu : Form
    {
        private Form mainMenuForm;
        private int userId;
        private string username;

        public Signupmenu(Form callingForm)
        {
            InitializeComponent();
            mainMenuForm = callingForm;
        }
        public Signupmenu()
        {
            InitializeComponent();
        }

        private void Backtomenu_Click(object sender, EventArgs e)
        {
            mainMenuForm.Show();
            this.Close();
        }

        private void SIgnupbtn_Click(object sender, EventArgs e)
        {
            this.username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string gender = rbtnMale.Checked ? "Male" : "Female";
            DateTime birthDate = dtpBirthDate.Value;

            if (string.IsNullOrEmpty(this.username) ||
                string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            string connectionString =
                @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CarRentDB;Integrated Security=True";

            string query = @"INSERT INTO Users (Username, Email, Password, Gender, BirthDate) 
                            VALUES (@Username, @Email, @Password, @Gender, @BirthDate); SELECT CAST(SCOPE_IDENTITY() AS INT);";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", this.username);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@BirthDate", birthDate);

                        this.userId = (int)cmd.ExecuteScalar();
                    }
                }

                MessageBox.Show("Sign up successful!");
                this.Hide();

                HomePage homeForm =
                    new HomePage(this, mainMenuForm, this.userId, this.username);
                homeForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

    }
}
