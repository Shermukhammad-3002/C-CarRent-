using Admindashboard;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarRent
{
    public partial class AddCarForm : Form
    {

        private Form adminDashboardForm;

        public AddCarForm(Form dashboard)
        {
            InitializeComponent();
            adminDashboardForm = dashboard;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string model = txtModel.Text.Trim();
            int year;
            decimal pricePerDay;

            if (string.IsNullOrEmpty(model) ||
                !int.TryParse(txtYear.Text, out year) ||
                !decimal.TryParse(txtPrice.Text, out pricePerDay))
            {
                MessageBox.Show("Please enter valid values for Model, Year, and Price.");
                return;
            }

            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CarRentDB;Integrated Security=True";

            SqlConnection conn = null;
            SqlCommand cmd = null;

            try
            {
                conn = new SqlConnection(connectionString);
                cmd = new SqlCommand(
                    "INSERT INTO Cars (Model, Year, PricePerDay) VALUES (@Model, @Year, @PricePerDay)",
                    conn);

                cmd.Parameters.AddWithValue("@Model", model);
                cmd.Parameters.AddWithValue("@Year", year);
                cmd.Parameters.AddWithValue("@PricePerDay", pricePerDay);

                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Car added successfully!");

                if (adminDashboardForm != null)
                {
                    ((Admindashboard.AdminDashboard)adminDashboardForm).LoadCars(); 
                }

                this.Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding car: " + ex.Message);
            }
            finally
            {
                if (cmd != null) cmd.Dispose();
                if (conn != null) conn.Dispose();
            }
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}