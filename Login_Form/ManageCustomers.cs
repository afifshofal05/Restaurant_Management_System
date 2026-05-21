using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Login_Form
{
    public partial class ManageCustomers : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;Initial Catalog=RestaurantSystemDB;Integrated Security=True;TrustServerCertificate=True");

        Admin adminForm;
        int selectedId = 0;

        public ManageCustomers(Admin admin)
        {
            InitializeComponent();
            adminForm = admin;
        }

        private void ManageCustomers_Load(object sender, EventArgs e)
        {
            DisplayData();
        }

        void DisplayData()
        {
            SqlDataAdapter daCustomer = new SqlDataAdapter(
                "SELECT * FROM LoginTable WHERE Username NOT LIKE 'ad_%'", con);

            DataTable dtCustomer = new DataTable();
            daCustomer.Fill(dtCustomer);

            dataGridViewCustomer.DataSource = dtCustomer;
        }

        void ClearFields()
        {
            txtName.Clear();
            txtUsername.Clear();
            txtEmail.Clear();
            txtPassword.Clear();

            Male.Checked = false;
            Female.Checked = false;

            selectedId = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string gender = "";

            if (Male.Checked)
            {
                gender = "Male";
            }
            else if (Female.Checked)
            {
                gender = "Female";
            }

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO LoginTable (Name, Username, Email, DateOfBirth, Gender, Password) VALUES (@name,@username,@email,@dob,@gender,@password)", con);

            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@username", txtUsername.Text);
            cmd.Parameters.AddWithValue("@email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@dob", DateOfBirth.Value);
            cmd.Parameters.AddWithValue("@gender", gender);
            cmd.Parameters.AddWithValue("@password", txtPassword.Text);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Customer Added Successfully");

            DisplayData();
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a customer first");
                return;
            }

            string gender = "";

            if (Male.Checked)
            {
                gender = "Male";
            }
            else if (Female.Checked)
            {
                gender = "Female";
            }

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE LoginTable SET Name=@name, Username=@username, Email=@email, DateOfBirth=@dob, Gender=@gender, Password=@password WHERE Id=@id", con);

            cmd.Parameters.AddWithValue("@id", selectedId);
            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@username", txtUsername.Text);
            cmd.Parameters.AddWithValue("@email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@dob", DateOfBirth.Value);
            cmd.Parameters.AddWithValue("@gender", gender);
            cmd.Parameters.AddWithValue("@password", txtPassword.Text);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Customer Updated Successfully");

            DisplayData();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a customer first");
                return;
            }

            con.Open();

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM LoginTable WHERE Id=@id", con);

            cmd.Parameters.AddWithValue("@id", selectedId);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Customer Deleted Successfully");

            DisplayData();
            ClearFields();
        }

        void FillFields(DataGridViewRow row)
        {
            selectedId = Convert.ToInt32(row.Cells["Id"].Value);

            txtName.Text = row.Cells["Name"].Value.ToString();
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtPassword.Text = row.Cells["Password"].Value.ToString();

            if (row.Cells["DateOfBirth"].Value != DBNull.Value)
            {
                DateOfBirth.Value = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
            }

            string gender = row.Cells["Gender"].Value.ToString();

            Male.Checked = gender == "Male";
            Female.Checked = gender == "Female";
        }

        private void dataGridViewCustomer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                FillFields(dataGridViewCustomer.Rows[e.RowIndex]);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            adminForm.Show();
            this.Close();
        }

        private void ManageCustomers_FormClosed(object sender, FormClosedEventArgs e)
        {
            adminForm.Show();
        }
    }
}