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
    public partial class StudentDashboard : Form
    {
        private int _studentId;
        private string _studentName;
        public StudentDashboard(int studentId, string fullName)
        {
            InitializeComponent();
            _studentId = studentId;     
            _studentName = fullName;
        }

        public void loadform(object Form)
        {
            if (this.mainpanel.Controls.Count > 0)
                this.mainpanel.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.mainpanel.Controls.Add(f);
            this.mainpanel.Tag = f;
            f.Show();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            loadform(new Student_Profile(_studentId));
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            loadform(new ComplaintForm(_studentId, _studentName));
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            loadform(new complaintS(_studentId, _studentName));
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Login_Form().Show();
        }

        private void StudentDashboard_Load(object sender, EventArgs e)
        {
            

        }
    }
}
