using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Login_Form
{
    public partial class AdminProfile : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;Initial Catalog=RestaurantSystemDB;Integrated Security=True;TrustServerCertificate=True");

        Admin adminForm;

        public AdminProfile(Admin ad)
        {
            InitializeComponent();
            adminForm = ad;
        }

        private void AdminProfile_Load(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM LoginTable WHERE Username=@username", con);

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
                    DateOfBirth.Value =
                        Convert.ToDateTime(reader["DateOfBirth"]);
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

        private void btnUpdate_Click(object sender, EventArgs e)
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
                "UPDATE LoginTable SET Name=@name, Email=@email, DateOfBirth=@dob, Gender=@gender, Password=@password WHERE Username=@username", con);

            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@dob", DateOfBirth.Value);
            cmd.Parameters.AddWithValue("@gender", gender);
            cmd.Parameters.AddWithValue("@password", txtPassword.Text);
            cmd.Parameters.AddWithValue("@username", Form1.loggedInUsername);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Profile Updated Successfully");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            adminForm.Show();
            this.Close();
        }

        private void AdminProfile_FormClosed(object sender, FormClosedEventArgs e)
        {
            adminForm.Show();
        }
    }
}