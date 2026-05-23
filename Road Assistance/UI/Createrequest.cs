using Road_Assistance.BLL;
using Road_Assistance.Models;
using Road_Assistance.UI;
using System;
using System.Windows.Forms;

namespace Road_Assistance
{
    public partial class CreateRequest : Form
    {
        private User loggedInUser;
        private RequestBLL requestBLL = new RequestBLL();

        public CreateRequest(User user)
        {
            InitializeComponent();
            loggedInUser = user;
        }

        //private void button1_Click(object sender, EventArgs e)
        //{
           
        //}

       

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();
            string contactNo = textBox2.Text.Trim();
            string location = textBox3.Text.Trim();
            string vehicleType = comboBox1.SelectedItem?.ToString();
            string vehicleIssue = comboBox2.SelectedItem?.ToString();

            // Check all fields
            if (string.IsNullOrEmpty(name) ||
                string.IsNullOrEmpty(contactNo) ||
                string.IsNullOrEmpty(location) ||
                string.IsNullOrEmpty(vehicleType) ||
                string.IsNullOrEmpty(vehicleIssue))
            {
                MessageBox.Show("⚠️ Please fill all fields!");
                return;
            }

            bool success = requestBLL.SubmitRequest(
                loggedInUser.Username,
                name,
                contactNo,
                location,
                vehicleType,
                vehicleIssue
            );

            if (success)
            {
                MessageBox.Show("✅ Request submitted successfully!");
                // Dashboard کھولو اور update کرو
                Customerdashboard dashboard = new Customerdashboard(loggedInUser);
                dashboard.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("❌ Failed to submit request!");
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Customerdashboard dashboard = new Customerdashboard(loggedInUser);
            dashboard.Show();
            this.Close();
        }
    }
}