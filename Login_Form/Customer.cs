using System;
using System.Windows.Forms;

namespace Login_Form
{
    public partial class Customer : Form
    {
        public Customer()
        {
            InitializeComponent();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            CustomerDashboard dashboard = new CustomerDashboard(this);
            this.Hide();
            dashboard.Show();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            CustomerProfile profile = new CustomerProfile(this);
            this.Hide();
            profile.Show();
        }

        private void btnViewMenuItem_Click(object sender, EventArgs e)
        {
            CustomerViewMenuItem menu = new CustomerViewMenuItem(this);
            this.Hide();
            menu.Show();
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            PlaceOrder po = new PlaceOrder(this);
            this.Hide();
            po.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }
    }
}