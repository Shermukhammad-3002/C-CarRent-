using System;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CarRent
{
    public partial class AddBookingForm : Form
    {

        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CarRentDB;Integrated Security=True";
        public AddBookingForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO Bookings (Car, UserID, Username, StartDate, EndDate, PricePerDay) VALUES (@Car, @UserID, @Username, @StartDate, @EndDate, @PricePerDay)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Car", txtCar.Text);
                cmd.Parameters.AddWithValue("@UserID", int.Parse(txtUserID.Text));
                cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@StartDate", dtpStartDate.Value);
                cmd.Parameters.AddWithValue("@EndDate", dtpEndDate.Value);
                cmd.Parameters.AddWithValue("@PricePerDay", nudPricePerDay.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Booking added successfully!");
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
