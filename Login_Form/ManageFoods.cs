using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Login_Form
{
    public partial class ManageFoods : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;Initial Catalog=RestaurantSystemDB;Integrated Security=True;TrustServerCertificate=True");

        int selectedFoodId = 0;
        Admin adminForm;

        public ManageFoods(Admin admin)
        {
            InitializeComponent();
            adminForm = admin;
        }

        private void ManageFoods_Load(object sender, EventArgs e)
        {
            comboStatus.Items.Clear();
            comboStatus.Items.Add("Available");
            comboStatus.Items.Add("Not Available");

            DisplayFoods();
        }

        void DisplayFoods()
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM AdminManageFoods", con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();
        }

        void ClearFields()
        {
            txtFoodName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            comboStatus.SelectedIndex = -1;
            selectedFoodId = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO AdminManageFoods ([Food Name], Price, Quantity, Status) VALUES (@name,@price,@quantity,@status)", con);

            cmd.Parameters.AddWithValue("@name", txtFoodName.Text);
            cmd.Parameters.AddWithValue("@price", txtPrice.Text);
            cmd.Parameters.AddWithValue("@quantity", txtQuantity.Text);
            cmd.Parameters.AddWithValue("@status", comboStatus.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Food Saved Successfully");

            DisplayFoods();
            ClearFields();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            btnSave_Click(sender, e);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedFoodId == 0)
            {
                MessageBox.Show("Please select a food from the table first");
                return;
            }

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE AdminManageFoods SET [Food Name]=@name, Price=@price, Quantity=@quantity, Status=@status WHERE [Food Id]=@id", con);

            cmd.Parameters.AddWithValue("@id", selectedFoodId);
            cmd.Parameters.AddWithValue("@name", txtFoodName.Text);
            cmd.Parameters.AddWithValue("@price", txtPrice.Text);
            cmd.Parameters.AddWithValue("@quantity", txtQuantity.Text);
            cmd.Parameters.AddWithValue("@status", comboStatus.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Food Updated Successfully");

            DisplayFoods();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedFoodId == 0)
            {
                MessageBox.Show("Please select a food from the table first");
                return;
            }

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM AdminManageFoods WHERE [Food Id]=@id", con);

            cmd.Parameters.AddWithValue("@id", selectedFoodId);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Food Deleted Successfully");

            DisplayFoods();
            ClearFields();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedFoodId = Convert.ToInt32(row.Cells["Food Id"].Value);

                txtFoodName.Text = row.Cells["Food Name"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                comboStatus.Text = row.Cells["Status"].Value.ToString();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            adminForm.Show();
            this.Close();
        }

        private void ManageFoods_FormClosed(object sender, FormClosedEventArgs e)
        {
            adminForm.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}