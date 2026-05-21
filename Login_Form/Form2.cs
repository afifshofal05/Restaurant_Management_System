using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Login_Form
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void label2_Click(object sender, EventArgs e) { }

        private void radioButton1_CheckedChanged(object sender, EventArgs e) { }

        private void label2_Click_1(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e) { }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string gender = "";

            if (Male.Checked)
                gender = "Male";
            else if (Female.Checked)
                gender = "Female";

            if (txtName.Text == "" ||
                txtUsername.Text == "" ||
                txtEmail.Text == "" ||
                txtPassword.Text == "" ||
                gender == "")
            {
                MessageBox.Show("Please Fill All Fields");
                return;
            }

            SqlConnection con = new SqlConnection(
                @"Data Source=.\SQLEXPRESS;Initial Catalog=RestaurantSystemDB;Integrated Security=True;TrustServerCertificate=True");

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO LoginTable (Username, Password, Name, Email, DateOfBirth, Gender) VALUES (@username, @password, @name, @email, @dob, @gender)", con);

                cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@dob", DateOfBirth.Value.Date);
                cmd.Parameters.AddWithValue("@gender", gender);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Registration Successful");

                con.Close();

                Form1 login = new Form1();
                login.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}