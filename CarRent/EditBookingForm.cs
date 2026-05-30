using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarRent
{
    public partial class EditBookingForm : Form
    {

        private int bookingId;
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CarRentDB;Integrated Security=True";

        public EditBookingForm(int bookingId, string car, int userId, string username, DateTime startDate, DateTime endDate, decimal pricePerDay)
        {
            InitializeComponent();

            this.bookingId = bookingId;

            txtCar.Text = car;
            txtUserID.Text = userId.ToString();
            txtUsername.Text = username;
            dtpStartDate.Value = startDate;
            dtpEndDate.Value = endDate;
            nudPricePerDay.Value = pricePerDay;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Bookings SET Car = @Car, UserID = @UserID, Username = @Username, StartDate = @StartDate, EndDate = @EndDate, PricePerDay = @PricePerDay WHERE BookingID = @BookingID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Car", txtCar.Text);
                cmd.Parameters.AddWithValue("@UserID", int.Parse(txtUserID.Text));
                cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@StartDate", dtpStartDate.Value);
                cmd.Parameters.AddWithValue("@EndDate", dtpEndDate.Value);
                cmd.Parameters.AddWithValue("@PricePerDay", nudPricePerDay.Value);
                cmd.Parameters.AddWithValue("@BookingID", bookingId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Booking updated successfully!");
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
