using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Anti_Ragging_Management_System
{
    public partial class Login_Form : Form
    {
        string connectionString = "Server=localhost;Database=anti_ragging_system;Uid=root;Pwd=;";


        public Login_Form()
        {
            InitializeComponent();
        }


        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            string emailOrUsername = txtEmailOrUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            //if (string.IsNullOrWhiteSpace(emailOrUsername) || string.IsNullOrWhiteSpace(password))
            //{
            //    MessageBox.Show("Please enter both Email/Username and Password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            string hashed = HashPassword(password);

            //// --- Check Admin first ---
            //string adminQuery = "SELECT * FROM admins WHERE username = @username AND password = @password";
            //DataTable dtAdmin = new DataTable();

            //using (MySqlConnection conn = new MySqlConnection(connectionString))
            //using (MySqlCommand cmd = new MySqlCommand(adminQuery, conn))
            //using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
            //{
            //    cmd.Parameters.AddWithValue("@username", emailOrUsername);
            //    cmd.Parameters.AddWithValue("@password", hashed);
            //    da.Fill(dtAdmin);
            //}

            //if (dtAdmin.Rows.Count > 0)
            //{
            //    MessageBox.Show("Admin login successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    this.Hide();
            //    AdminDashboard adminDashboard = new AdminDashboard();
            //    adminDashboard.FormClosed += (s, args) => this.Show();
            //    adminDashboard.Show();
            //    return;
            //}

            if (emailOrUsername == "admin" && password == "password")
            {
                // Open Admin dashboard on successful admin login
                AdminDashboard adminDashboard = new AdminDashboard();
                adminDashboard.Show();
            }

            // --- Check Student login ---
            string studentQuery = "SELECT student_id, full_name FROM students WHERE email = @Email AND password = @Password";
            DataTable dtStudent = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            using (MySqlCommand cmd = new MySqlCommand(studentQuery, conn))
            using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@Email", emailOrUsername);
                cmd.Parameters.AddWithValue("@Password", hashed);
                da.Fill(dtStudent);
            }

            if (dtStudent.Rows.Count > 0)
            {
                int studentId = Convert.ToInt32(dtStudent.Rows[0]["student_id"]);
                string fullName = dtStudent.Rows[0]["full_name"].ToString();

                MessageBox.Show("Login successful! Welcome " + fullName, "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                StudentDashboard dashboard = new StudentDashboard(studentId, fullName);
                dashboard.FormClosed += (s, args) => this.Show();
                dashboard.Show();
            }
            else
            {
                MessageBox.Show("Invalid credentials! Please check your email or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Form1 reg = new Form1();
            reg.ShowDialog();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
