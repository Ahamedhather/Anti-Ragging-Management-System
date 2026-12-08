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
    public partial class Student_InfromationsS : Form
    {
        string connectionString = "Server=localhost;Database=anti_ragging_system;Uid=root;Pwd=;";

        public Student_InfromationsS()
        {
            InitializeComponent();
        }

        private void Student_InfromationsS_Load(object sender, EventArgs e)
        {
            LoadStudentData();
        }

        private void LoadStudentData()
        {
            string query = @"SELECT student_id AS 'Student ID',
                                    full_name AS 'Full Name',
                                    registration_number AS 'Registration No',
                                    nic_number AS 'NIC Number',
                                    phone_number AS 'Phone',
                                    email AS 'Email',
                                    created_at AS 'Registered On'
                             FROM students
                             ORDER BY student_id DESC";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
            {
                try
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvStudents.DataSource = dt;

                    dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvStudents.RowHeadersVisible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading student data: " + ex.Message);
                }
            }
        }
    }
}
