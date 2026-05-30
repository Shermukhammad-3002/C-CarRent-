using System;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CarRent
{
    public partial class EditCarForm : Form
    {
        private int carId;

        private string connectionString =@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CarRentDB;Integrated Security=True";
        public EditCarForm(int carId, string model, int year, decimal pricePerDay)
        {
            InitializeComponent();

            this.carId = carId;

            txtModel.Text = model;
            numYear.Value = year;
            numPricePerDay.Value = pricePerDay;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string model = txtModel.Text.Trim();
            decimal price = numPricePerDay.Value;

            if (model == "")
            {
                MessageBox.Show("Model cannot be empty.");
                return;
            }

            string query = @"UPDATE Cars SET Model = @Model, Year = @Year, PricePerDay = @Price 
                            WHERE CarID = @CarID";


            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Model", txtModel.Text.Trim());
                        cmd.Parameters.AddWithValue("@Year", numYear.Value);
                        cmd.Parameters.AddWithValue("@Price", numPricePerDay.Value);
                        cmd.Parameters.AddWithValue("@CarID", carId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Car updated successfully.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
}
