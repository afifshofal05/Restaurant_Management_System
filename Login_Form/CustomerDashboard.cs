using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Login_Form
{
    public partial class CustomerDashboard : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;Initial Catalog=RestaurantSystemDB;Integrated Security=True;TrustServerCertificate=True");

        Customer customerForm;

        public CustomerDashboard(Customer cf)
        {
            InitializeComponent();
            customerForm = cf;
        }

        private void CustomerDashboard_Load(object sender, EventArgs e)
        {
            DisplayOrders();

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
        }

        void DisplayOrders()
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT FoodName, Price, OrderQuantity, TotalPrice, OrderDate FROM CustomerOrders WHERE Username=@username", con);

            da.SelectCommand.Parameters.AddWithValue("@username", Form1.loggedInUsername);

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

        private void CustomerDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            customerForm.Show();
        }
    }
}