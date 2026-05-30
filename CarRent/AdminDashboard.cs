using AdminDashboard;
using CarRent;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Admindashboard
{
    public partial class AdminDashboard : Form
    {

        private Form adminLoginForm;
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CarRentDB;Integrated Security=True";

        public AdminDashboard(Form loginForm)
        {
            InitializeComponent();
            adminLoginForm = loginForm;
        }

        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Overviewpanel.BringToFront();

            LoadUsers();
            LoadCars();
            LoadBookings();
            LoadOverview();
        }

        public void LoadUsers()
        {
            string query = "SELECT UserID, Username, Email, Password, Gender, BirthDate FROM Users";
            
            using (var conn = new System.Data.SqlClient.SqlConnection(connectionString))
            {
                var adapter = new System.Data.SqlClient.SqlDataAdapter(query, conn);
                var table = new System.Data.DataTable();
                adapter.Fill(table);
                UsersDataGrid.DataSource = table;
            }
        }

        public void LoadCars()
        {
            string query = "SELECT CarID, Model, Year, PricePerDay FROM Cars"; 

            using (var conn = new System.Data.SqlClient.SqlConnection(connectionString))
            {
                var adapter = new System.Data.SqlClient.SqlDataAdapter(query, conn);
                var table = new System.Data.DataTable();
                adapter.Fill(table);
                CarsDataGrid.DataSource = table;
            }
        }

        public void LoadBookings()
        {
            string query = "SELECT BookingID, Car, UserID, Username, StartDate, EndDate, PricePerDay FROM Bookings";

            using (var conn = new System.Data.SqlClient.SqlConnection(connectionString))
            {
                var adapter = new System.Data.SqlClient.SqlDataAdapter(query, conn);
                var table = new System.Data.DataTable();
                adapter.Fill(table);
                BookingsDataGrid.DataSource = table;
            }
        }

        private void LoadOverview()
        {
            try
            {
                using (var conn = new System.Data.SqlClient.SqlConnection(connectionString))
                {
                    conn.Open();

                    string userQuery = "SELECT COUNT(*) FROM Users";
                    using (var cmd = new System.Data.SqlClient.SqlCommand(userQuery, conn))
                    {
                        int totalUsers = (int)cmd.ExecuteScalar();
                        UsersNumber.Text = totalUsers.ToString();
                    }

                    string carQuery = "SELECT COUNT(*) FROM Cars";
                    using (var cmd = new System.Data.SqlClient.SqlCommand(carQuery, conn))
                    {
                        int totalCars = (int)cmd.ExecuteScalar();
                        CarsNumber.Text = totalCars.ToString();
                    }

                    string bookingQuery = "SELECT COUNT(*) FROM Bookings";
                    using (var cmd = new System.Data.SqlClient.SqlCommand(bookingQuery, conn))
                    {
                        int totalBookings = (int)cmd.ExecuteScalar();
                        BookingsNumber.Text = totalBookings.ToString();
                    }

                    string revenueQuery = "SELECT SUM(PricePerDay) FROM Bookings";
                    using (var cmd = new System.Data.SqlClient.SqlCommand(revenueQuery, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        decimal totalRevenue = (result != DBNull.Value) ? Convert.ToDecimal(result) : 0;
                        RevenueNumber.Text = $"${totalRevenue}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading overview: " + ex.Message);
            }
        }

        private void toolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            Overviewpanel.BringToFront();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Managecarspanel.BringToFront();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Manageuserspanel.BringToFront();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            Managebookingspanel.BringToFront();
        }

        private void Logoutbtn_Click(object sender, EventArgs e)
        {
            adminLoginForm.Show();
            this.Close();
        }

        private void AddCar_Click(object sender, EventArgs e)
        {
            AddCarForm form = null;
            try
            {
                form = new AddCarForm(this);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadCars();
                }
            }
            finally
            {
                if (form != null)
                    form.Dispose();
            }
        }

        private void EditCar_Click(object sender, EventArgs e)
        {
            if (CarsDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to edit.");
                return;
            }

            DataGridViewRow row = CarsDataGrid.SelectedRows[0];

            int carId = Convert.ToInt32(row.Cells["CarID"].Value);
            string model = row.Cells["Model"].Value.ToString();
            int year = Convert.ToInt32(row.Cells["Year"].Value);
            decimal price = Convert.ToDecimal(row.Cells["PricePerDay"].Value);

            EditCarForm form = new EditCarForm(carId, model, year, price);

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadCars();
            }
        }

        private void DeleteCar_Click(object sender, EventArgs e)
        {
            if (CarsDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a car to delete.");
                return;
            }

            DataGridViewRow row = CarsDataGrid.SelectedRows[0];
            int carId = Convert.ToInt32(row.Cells["CarID"].Value);
            string model = row.Cells["Model"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete '{model}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            string query = "DELETE FROM Cars WHERE CarID = @CarID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CarID", carId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            LoadCars();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AddUserForm form = new AddUserForm(this);

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (UsersDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to edit.");
                return;
            }

            DataGridViewRow row = UsersDataGrid.SelectedRows[0];

            int userId = Convert.ToInt32(row.Cells["UserID"].Value);
            string username = row.Cells["Username"].Value.ToString();
            string email = row.Cells["Email"].Value.ToString();
            string password = row.Cells["Password"].Value.ToString();
            string gender = row.Cells["Gender"].Value.ToString();
            DateTime birthDate = Convert.ToDateTime(row.Cells["BirthDate"].Value);

            EditUserForm form = new EditUserForm(userId, username, email, password, gender, birthDate);

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (UsersDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to delete.");
                return;
            }

            DataGridViewRow row = UsersDataGrid.SelectedRows[0];
            int userId = Convert.ToInt32(row.Cells["UserID"].Value);

            var confirm = MessageBox.Show("Are you sure you want to delete this user?", 
                                        "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                string query = "DELETE FROM Users WHERE UserID=@UserID";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@UserID", userId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("User deleted successfully.");
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting user: " + ex.Message);
                }
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            AddBookingForm form = new AddBookingForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadBookings();
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (BookingsDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking to edit.");
                return;
            }

            DataGridViewRow row = BookingsDataGrid.SelectedRows[0];

            int bookingId = Convert.ToInt32(row.Cells["BookingID"].Value);
            string car = row.Cells["Car"].Value.ToString();
            int userId = Convert.ToInt32(row.Cells["UserID"].Value);
            string username = row.Cells["Username"].Value.ToString();
            DateTime startDate = Convert.ToDateTime(row.Cells["StartDate"].Value);
            DateTime endDate = Convert.ToDateTime(row.Cells["EndDate"].Value);
            decimal pricePerDay = Convert.ToDecimal(row.Cells["PricePerDay"].Value);

            EditBookingForm form = new EditBookingForm(
                bookingId, car, userId, username, startDate, endDate, pricePerDay
            );

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadBookings();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (BookingsDataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking to delete.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this booking?",
                "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            int bookingId = Convert.ToInt32(
                BookingsDataGrid.SelectedRows[0].Cells["BookingID"].Value
            );

            string cs = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CarRentDB;Integrated Security=True";

            try
            {
                using (SqlConnection conn = new SqlConnection(cs))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Bookings WHERE BookingID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", bookingId);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadBookings();
                MessageBox.Show("Booking deleted.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting booking: " + ex.Message);
            }
        }
    }
}
