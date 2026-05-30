using System;
using System.Windows.Forms;
using CarRent;

namespace Fullcarlist
{
    public partial class Fullcarlist : Form
    {

        private Form previousForm;
        private Form mainMenuForm;
        private int userId;
        private string username;

        public Fullcarlist(Form previous, Form mainMenu, int userId, string username)
        {
            InitializeComponent();

            this.previousForm = previous;
            this.mainMenuForm = mainMenu;
            this.userId = userId;
            this.username = username;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string model = lblGTModel.Text;        
            int year = int.Parse(lblGTYear.Text); 
            decimal price = decimal.Parse(lblGTPricePerDay.Text.Replace("$", ""));

            Bookform.Bookform bookForm = new Bookform.Bookform(this, mainMenuForm, userId, username, model, year, price);

            bookForm.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string model = lbl720SModel.Text;        
            int year = int.Parse(lbl720SYear.Text); 
            decimal price = decimal.Parse(lbl720SPricePerDay.Text.Replace("$", ""));

            Bookform.Bookform bookForm = new Bookform.Bookform(this, mainMenuForm, userId, username, model, year, price);

            bookForm.Show();
            this.Hide();
        }

        private void Backbtn_Click(object sender, EventArgs e)
        {
            if (previousForm != null)
            {
                previousForm.Show();
            }
            else
            {
                MessageBox.Show("No previous page found.");
            }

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

        private void button4_Click(object sender, EventArgs e)
        {
            string model = lblBMWModel.Text;        
            int year = int.Parse(lblBMWYear.Text); 
            decimal price = decimal.Parse(lblBMWPricePerDay.Text.Replace("$", ""));

            Bookform.Bookform bookForm = new Bookform.Bookform(this, mainMenuForm, userId, username, model, year, price);

            bookForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string model = lblMercedesModel.Text;        
            int year = int.Parse(lblMercedesYear.Text); 
            decimal price = decimal.Parse(lblMercedesPricePerDay.Text.Replace("$", ""));

            Bookform.Bookform bookForm = new Bookform.Bookform(this, mainMenuForm, userId, username, model, year, price);

            bookForm.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string model = lblC5Model.Text;        
            int year = int.Parse(lblC5Year.Text); 
            decimal price = decimal.Parse(lblC5PricePerDay.Text.Replace("$", ""));

            Bookform.Bookform bookForm = new Bookform.Bookform(this, mainMenuForm, userId, username, model, year, price);

            bookForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string model = lblEscaladeModel.Text;       
            int year = int.Parse(lblEscaladeYear.Text); 
            decimal price = decimal.Parse(lblEscaladePricePerDay.Text.Replace("$", ""));

            Bookform.Bookform bookForm = new Bookform.Bookform(this, mainMenuForm, userId, username, model, year, price);

            bookForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string model = lblNSXModel.Text;        
            int year = int.Parse(lblNSXYear.Text); 
            decimal price = decimal.Parse(lblNSXPricePerDay.Text.Replace("$", ""));

            Bookform.Bookform bookForm = new Bookform.Bookform(this, mainMenuForm, userId, username, model, year, price);

            bookForm.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string model = lblShelbyModel.Text;        
            int year = int.Parse(lblShelbyYear.Text);
            decimal price = decimal.Parse(lblShelbyPricePerDay.Text.Replace("$", ""));

            Bookform.Bookform bookForm = new Bookform.Bookform(this, mainMenuForm, userId, username, model, year, price);

            bookForm.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            string model = lblVModel.Text;      
            int year = int.Parse(lblVYear.Text); 
            decimal price = decimal.Parse(lblVPricePerDay.Text.Replace("$", ""));

            Bookform.Bookform bookForm = new Bookform.Bookform(this, mainMenuForm, userId, username, model, year, price);

            bookForm.Show();
            this.Hide();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            string model = lblT6Model.Text;        
            int year = int.Parse(lblT6Year.Text); 
            decimal price = decimal.Parse(lblT6PricePerDay.Text.Replace("$", ""));

            Bookform.Bookform bookForm = new Bookform.Bookform(this, mainMenuForm, userId, username, model, year, price);

            bookForm.Show();
            this.Hide();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            string model = lblVitoModel.Text;       
            int year = int.Parse(lblVitoYear.Text); 
            decimal price = decimal.Parse(lblVitoPricePerDay.Text.Replace("$", ""));

            Bookform.Bookform bookForm = new Bookform.Bookform(this, mainMenuForm, userId, username, model, year, price);

            bookForm.Show();
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string model = lblKIAModel.Text;        
            int year = int.Parse(lblKIAYear.Text); 
            decimal price = decimal.Parse(lblKIAPricePerDay.Text.Replace("$", ""));

            Bookform.Bookform bookForm = new Bookform.Bookform(this, mainMenuForm, userId, username, model, year, price);

            bookForm.Show();
            this.Hide();
        }
    }
}
