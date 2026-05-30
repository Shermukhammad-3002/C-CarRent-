using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using CarRent;

namespace Bookform
{
    public partial class Bookform : Form
    {

        private Form previousForm;
        private Form mainMenuForm;
        private int userId;
        private string username;
        private decimal pricePerDay;

        public Bookform(Form previous, Form mainMenu, int userId, string username, string model, int year, decimal pricePerDay)
        {
            InitializeComponent();
            previousForm = previous;
            mainMenuForm = mainMenu;

            this.userId = userId;
            this.username = username;

            lblModel.Text = model;
            lblYear.Text = year.ToString();
            lblPricePerDay.Text = pricePerDay.ToString("C");
            this.pricePerDay = pricePerDay;

            lblUserId.Text = userId.ToString();
            lblUsername.Text = username;
        }

        public Bookform()
        {
            InitializeComponent();
        }
        private void Backbtn_Click(object sender, EventArgs e)
        {
            if (previousForm != null)
                previousForm.Show();
            else
                MessageBox.Show("No previous page found.");

            this.Close();
        }

        private void Logoutbtn_Click(object sender, EventArgs e)
        {
            if (mainMenuForm != null)
                mainMenuForm.Show();
            else
                MessageBox.Show("Main menu not found.");

            if (previousForm != null)
                previousForm.Close();

            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string car = lblModel.Text;
            DateTime startDate = dtpStartDate.Value;
            DateTime endDate = dtpEndDate.Value;

            if (endDate <= startDate)
            {
                MessageBox.Show("End date must be after start date");
                return;
            }

            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CarRentDB;Integrated Security=True";

            string query = @"INSERT INTO Bookings (Car, UserID, Username, [StartDate], [EndDate], [PricePerDay]) VALUES (@Car, @UserID, @Username, @StartDate, @EndDate, @PricePerDay)";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Add parameters ONCE and with correct names
                        cmd.Parameters.AddWithValue("@Car", car);
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@StartDate", startDate);
                        cmd.Parameters.AddWithValue("@EndDate", endDate);
                        cmd.Parameters.AddWithValue("@PricePerDay", pricePerDay);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Car booked successfully!", "Success");
                previousForm.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Booking failed: " + ex.Message);
            }
        }
    }
}
