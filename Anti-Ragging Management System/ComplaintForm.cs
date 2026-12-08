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
    public partial class ComplaintForm : Form
    {

        private int _studentId;
        private string _studentName;
        string connectionString = "Server=localhost;Database=anti_ragging_system;Uid=root;Pwd=;";

        public ComplaintForm(int studentId, string studentName)
        {
            InitializeComponent();
            _studentId = studentId;
            _studentName = studentName;
        }


        private void ClearFields()
        {
            cmbType.SelectedIndex = -1;
            txtDescription.Clear();
            txtLocation.Clear();
            dtIncidentDate.Value = DateTime.Now;
        }
        private void btnsubmit_Click(object sender, EventArgs e)
        {
            string type = cmbType.Text.Trim();
            string description = txtDescription.Text.Trim();
            string location = txtLocation.Text.Trim();
            string incidentDate = dtIncidentDate.Value.ToString("yyyy-MM-dd");

            if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(description) || string.IsNullOrWhiteSpace(location))
            {
                MessageBox.Show("Please fill all the fields!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"INSERT INTO complaints (student_id, student_name, complaint_type, description, location, incident_date, status, submitted_at)
                             VALUES (@StudentID, @StudentName, @Type, @Description, @Location, @IncidentDate, 'Pending', NOW())";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                try
                {
                    conn.Open();
                    cmd.Parameters.AddWithValue("@StudentID", _studentId);
                    cmd.Parameters.AddWithValue("@StudentName", _studentName);
                    cmd.Parameters.AddWithValue("@Type", type);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@Location", location);
                    cmd.Parameters.AddWithValue("@IncidentDate", incidentDate);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Complaint submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while submitting complaint: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
