using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Anti_Ragging_Management_System
{
    public partial class Student_Profile : Form
    {

        private int _studentId;
        string connectionString = "Server=localhost;Database=anti_ragging_system;Uid=root;Pwd=;";

        public Student_Profile(int studentId)
        {
            InitializeComponent();
            _studentId = studentId;
        }

        public Student_Profile()
        {
        }

        private void LoadStudentProfile()
        {
            string query = "SELECT full_name, registration_number, nic_number, phone_number, email FROM students WHERE student_id = @ID";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                try
                {
                    conn.Open();
                    cmd.Parameters.AddWithValue("@ID", _studentId);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtFullName.Text = reader["full_name"].ToString();
                        txtRegNumber.Text = reader["registration_number"].ToString();
                        txtNIC.Text = reader["nic_number"].ToString();
                        txtPhone.Text = reader["phone_number"].ToString();
                        txtEmail.Text = reader["email"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Student record not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading profile: " + ex.Message);
                }
            }
        }


        private void guna2Button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Student_Profile_Load(object sender, EventArgs e)
        {
            LoadStudentProfile();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Student_Profile dashboard = new Student_Profile();
            dashboard.Show();    // show next form
            this.Hide();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Login_Form L1 = new Login_Form();
            L1.Show();    // show next form
            this.Hide();
        }
    }
}
