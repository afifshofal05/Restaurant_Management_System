using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Login_Form
{
    public partial class CustomerViewMenuItem : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;Initial Catalog=RestaurantSystemDB;Integrated Security=True;TrustServerCertificate=True");

        Customer customerForm;

        public CustomerViewMenuItem(Customer customer)
        {
            InitializeComponent();
            customerForm = customer;
        }

        private void CustomerViewMenuItem_Load(object sender, EventArgs e)
        {
            DisplayMenuItems();
        }

        void DisplayMenuItems()
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT [Food Id], [Food Name], Price, Quantity, Status FROM AdminManageFoods", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            customerForm.Show();
            this.Close();
        }

        private void CustomerViewMenuItem_FormClosed(object sender, FormClosedEventArgs e)
        {
            customerForm.Show();
        }
    }
}