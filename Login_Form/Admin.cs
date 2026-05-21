using System;
using System.Windows.Forms;

namespace Login_Form
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            AdminProfile profile = new AdminProfile(this);
            this.Hide();
            profile.Show();
        }

        private void btnManageFoods_Click(object sender, EventArgs e)
        {
            ManageFoods mf = new ManageFoods(this);
            this.Hide();
            mf.Show();
        }

        private void btnManageCustomers_Click(object sender, EventArgs e)
        {
            ManageCustomers mc = new ManageCustomers(this);
            this.Hide();
            mc.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            try
            {
                AdminDashboard ad = new AdminDashboard(this);
                this.Hide();
                ad.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Dashboard: " + ex.Message);
            }
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }
    }
}