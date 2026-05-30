using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarRent
{
    public partial class AddUserForm : Form
    {
        private Form adminDashboardForm;

        public AddUserForm(Form dashboard)
        {
            InitializeComponent();
            adminDashboardForm = dashboard;
            
        }

        private void btnSave_Click_2(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string gender = rbtnMale.Checked ? "Male" : "Female";
            DateTime birthDate = dtpBirthDate.Value;

            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CarRentDB;Integrated Security=True";

            string query = @"INSERT INTO Users (Username, Email, Password, Gender, BirthDate) VALUES (@Username, @Email, @Password, @Gender, @BirthDate)";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@BirthDate", birthDate);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("User added successfully!", "Success");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding user: " + ex.Message);
            }
        }

        private void btnCancel_Click_2(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
