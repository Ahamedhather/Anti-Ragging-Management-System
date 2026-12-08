using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;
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
    public partial class ComplaintStatusForm : Form
    {
        string connectionString = "Server=localhost;Database=anti_ragging_system;Uid=root;Pwd=;";


        public ComplaintStatusForm()
        {
            InitializeComponent();
            LoadComplaints();
        }

        private void LoadComplaints()
        {
            string query = @"SELECT complaint_id AS 'Complaint ID',
                                    student_id AS 'Student ID',
                                    complaint_type AS 'Type',
                                    description AS 'Description',
                                    status AS 'Status',
                                    submitted_at AS 'Submitted On'
                             FROM complaints
                             ORDER BY complaint_id DESC";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                try
                {
                    da.Fill(dt);
                    dgvComplaints.DataSource = dt;
                    dgvComplaints.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading complaints: " + ex.Message);
                }
            }
        }

        private void dgvComplaints_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // prevent header click
            {
                DataGridViewRow row = dgvComplaints.Rows[e.RowIndex];
                string currentStatus = row.Cells["Status"].Value.ToString();

                // set combo box to the current status
                cmbStatus.SelectedItem = currentStatus;
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (dgvComplaints.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a complaint to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select a new status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int complaintId = Convert.ToInt32(dgvComplaints.SelectedRows[0].Cells["Complaint ID"].Value);
            string newStatus = cmbStatus.SelectedItem.ToString();

            string updateQuery = "UPDATE complaints SET status = @status WHERE complaint_id = @id";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
            {
                cmd.Parameters.AddWithValue("@status", newStatus);
                cmd.Parameters.AddWithValue("@id", complaintId);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Complaint status updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadComplaints();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating status: " + ex.Message);
                }
            }
        }
    }
}
