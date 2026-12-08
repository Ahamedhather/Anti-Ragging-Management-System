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
    public partial class complaintS : Form
    {
        private int _studentId;
        private string _studentName;
        string connectionString = "Server=localhost;Database=anti_ragging_system;Uid=root;Pwd=;";

        public complaintS()
        {
        }

        public complaintS(int studentId, string studentName)
        {
            InitializeComponent();
            _studentId = studentId;
            _studentName = studentName;
        }

        private void complaintS_Load(object sender, EventArgs e)
        {
            lblTitle.Text = "Welcome, " + _studentName + "!";
            LoadComplaintStatus();


        }

        private void LoadComplaintStatus()
        {
            string query = @"SELECT complaint_id AS 'Complaint ID',
                                    complaint_type AS 'Type',
                                    description AS 'Description',
                                    location AS 'Location',
                                    incident_date AS 'Date of Incident',
                                    status AS 'Status',
                                    submitted_at AS 'Submitted On'
                             FROM complaints
                             WHERE student_id = @StudentID
                             ORDER BY submitted_at DESC";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
            {
                try
                {
                    DataTable dt = new DataTable();
                    cmd.Parameters.AddWithValue("@StudentID", _studentId);
                    da.Fill(dt);
                    dgvComplaints.DataSource = dt;

                    dgvComplaints.Columns["Description"].Width = 250;
                    dgvComplaints.Columns["Location"].Width = 150;
                    dgvComplaints.Columns["Status"].Width = 100;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading complaint status: " + ex.Message);
                }
            }
        }
    }
}
