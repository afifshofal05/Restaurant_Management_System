using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Login_Form
{
    public partial class AdminDashboard : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;Initial Catalog=RestaurantSystemDB;Integrated Security=True;TrustServerCertificate=True");

        Admin adminForm;

        public AdminDashboard(Admin a)
        {
            InitializeComponent();
            adminForm = a;
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            LoadDailySales();
        }

        void LoadDailySales()
        {
            try
            {
                con.Open();

                string query = @"
                SELECT 
                    OrderDate,
                    SUM(TotalPrice) AS TotalSell
                FROM CustomerOrders
                GROUP BY OrderDate
                ORDER BY OrderDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSales.DataSource = dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                con.Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            adminForm.Show();
            this.Close();
        }

        private void AdminDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            adminForm.Show();
        }

        private void dgvSales_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}