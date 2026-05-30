using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AdminDashboard
{
    public partial class EditUserForm : Form
    {
        private Form adminDashboardForm;
        private int userId;

        public EditUserForm(int userId, string username, string email, string password, string gender, DateTime birthDate)
        {
            InitializeComponent();

            this.userId = userId;
            txtUsername.Text = username;
            txtEmail.Text = email;
            txtPassword.Text = password;
            if (gender == "Male") rbtnMale.Checked = true;
            else rbtnFemale.Checked = true;
            dtpBirthDate.Value = birthDate;
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string gender = rbtnMale.Checked ? "Male" : "Female";
            DateTime birthDate = dtpBirthDate.Value;

            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CarRentDB;Integrated Security=True";

            string query = @"UPDATE Users SET Username=@Username, Email=@Email, Password=@Password, Gender=@Gender, BirthDate=@BirthDate WHERE UserID=@UserID";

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
                        cmd.Parameters.AddWithValue("@UserID", userId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("User updated successfully!", "Success");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating user: " + ex.Message);
            }
        }
        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
