
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Login_Form
{
    public partial class PlaceOrder : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;Initial Catalog=RestaurantSystemDB;Integrated Security=True;TrustServerCertificate=True");

        Customer customerForm;

        int selectedFoodId = 0;
        int selectedPrice = 0;

        public PlaceOrder(Customer cf)
        {
            InitializeComponent();
            customerForm = cf;
        }

        private void PlaceOrder_Load(object sender, EventArgs e)
        {
            DisplayFoods();

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
        }

        void DisplayFoods()
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT [Food Id], [Food Name], Price, Quantity, Status FROM AdminManageFoods WHERE Status='Available'", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedFoodId = Convert.ToInt32(row.Cells["Food Id"].Value);
                txtFoodName.Text = row.Cells["Food Name"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                selectedPrice = Convert.ToInt32(row.Cells["Price"].Value);
            }
        }

        private void txtOrderQuantity_TextChanged(object sender, EventArgs e)
        {
            if (txtOrderQuantity.Text != "")
            {
                int quantity = Convert.ToInt32(txtOrderQuantity.Text);
                txtTotalPrice.Text = (quantity * selectedPrice).ToString();
            }
            else
            {
                txtTotalPrice.Clear();
            }
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (selectedFoodId == 0)
            {
                MessageBox.Show("Please select a food first");
                return;
            }

            if (txtOrderQuantity.Text == "")
            {
                MessageBox.Show("Please enter the quantity");
                return;
            }

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO CustomerOrders " +
                "(Username, FoodName, Price, OrderQuantity, TotalPrice, OrderDate) " +
                "VALUES (@username, @foodname, @price, @quantity, @totalprice, @date)", con);

            cmd.Parameters.AddWithValue("@username", Form1.loggedInUsername);
            cmd.Parameters.AddWithValue("@foodname", txtFoodName.Text);
            cmd.Parameters.AddWithValue("@price", txtPrice.Text);
            cmd.Parameters.AddWithValue("@quantity", txtOrderQuantity.Text);
            cmd.Parameters.AddWithValue("@totalprice", txtTotalPrice.Text);
            cmd.Parameters.AddWithValue("@date", DateTime.Now);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Order Placed Successfully");

            txtFoodName.Clear();
            txtPrice.Clear();
            txtOrderQuantity.Clear();
            txtTotalPrice.Clear();

            selectedFoodId = 0;
            selectedPrice = 0;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            customerForm.Show();
            this.Close();
        }

        private void PlaceOrder_FormClosed(object sender, FormClosedEventArgs e)
        {
            customerForm.Show();
        }
    }
}
