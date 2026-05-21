using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Login_Form
{
    public partial class CustomerProfile : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;Initial Catalog=RestaurantSystemDB;Integrated Security=True;TrustServerCertificate=True");

        Customer customerForm;

        public CustomerProfile(Customer customer)
        {
            InitializeComponent();
            customerForm = customer;
        }

        private void CustomerProfile_Load(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "SELECT * FROM LoginTable WHERE Username=@username";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@username", Form1.loggedInUsername);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtName.Text = reader["Name"].ToString();
                    txtUsername.Text = reader["Username"].ToString();
                    txtEmail.Text = reader["Email"].ToString();
                    txtPassword.Text = reader["Password"].ToString();

                    if (reader["DateOfBirth"] != DBNull.Value)
                    {
                        DateOfBirth.Value = Convert.ToDateTime(reader["DateOfBirth"]);
                    }

                    string gender = reader["Gender"].ToString();

                    if (gender == "Male")
                    {
                        Male.Checked = true;
                    }
                    else if (gender == "Female")
                    {
                        Female.Checked = true;
                    }
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string gender = "";

                if (Male.Checked)
                {
                    gender = "Male";
                }
                else if (Female.Checked)
                {
                    gender = "Female";
                }

                string query = "UPDATE LoginTable SET " +
                               "Name=@name, " +
                               "Email=@email, " +
                               "DateOfBirth=@dob, " +
                               "Gender=@gender, " +
                               "Password=@password " +
                               "WHERE Username=@username";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@dob", DateOfBirth.Value);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                cmd.Parameters.AddWithValue("@username", Form1.loggedInUsername);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Profile Updated Successfully");

                customerForm.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            customerForm.Show();
            this.Close();
        }

        private void CustomerProfile_FormClosed(object sender, FormClosedEventArgs e)
        {
            customerForm.Show();
        }
    }
}