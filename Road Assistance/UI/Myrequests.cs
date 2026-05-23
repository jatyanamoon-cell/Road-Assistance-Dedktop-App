using Road_Assistance.BLL;
using Road_Assistance.Models;
using Road_Assistance.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Road_Assistance
{
    public partial class MyRequests : Form
    {
        private User loggedInUser;
        private RequestBLL requestBLL = new RequestBLL();

        public MyRequests(User user)
        {
            InitializeComponent();
            loggedInUser = user;

            // Event manually attach
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;

            LoadMyRequests();
        }

        private void LoadMyRequests()
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Id", "ID");
            dataGridView1.Columns.Add("Name", "Name");
            dataGridView1.Columns.Add("ContactNo", "Contact No");
            dataGridView1.Columns.Add("Location", "Location");
            dataGridView1.Columns.Add("VehicleType", "Vehicle Type");
            dataGridView1.Columns.Add("VehicleIssue", "Vehicle Issue");
            dataGridView1.Columns.Add("Status", "Status");
            dataGridView1.Columns.Add("CreatedAt", "Created At");

            // Complete Button Column
            DataGridViewButtonColumn completeBtn = new DataGridViewButtonColumn();
            completeBtn.Name = "Complete";
            completeBtn.HeaderText = "Action";
            completeBtn.Text = "Complete";
            completeBtn.UseColumnTextForButtonValue = true;
            dataGridView1.Columns.Add(completeBtn);

            // صرف اس customer کی requests
            List<Request> requests = requestBLL.GetMyRequests(loggedInUser.Username);
            foreach (var r in requests)
            {
                dataGridView1.Rows.Add(
                    r.Id,
                    r.Name,
                    r.ContactNo,
                    r.Location,
                    r.VehicleType,
                    r.VehicleIssue,
                    r.Status,
                    r.CreatedAt
                );
            }

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = false;
            dataGridView1.AllowUserToAddRows = false;

            // Row color Status کے حساب سے
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                string status = row.Cells["Status"].Value?.ToString();
                if (status == "Pending")
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                else if (status == "Accepted")
                    row.DefaultCellStyle.BackColor = Color.LightBlue;
                else if (status == "Completed")
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["Complete"].Index && e.RowIndex >= 0)
            {
                string status = dataGridView1.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

                if (status == "Pending")
                {
                    MessageBox.Show("⚠️ Request is still Pending! Wait for Technician to Accept first.");
                    return;
                }

                if (status == "Completed")
                {
                    MessageBox.Show("⚠️ This request is already Completed!");
                    return;
                }

                int requestId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["Id"].Value);

                bool success = requestBLL.CompleteRequest(requestId);

                if (success)
                {
                    MessageBox.Show("✅ Request Marked as Completed!");
                    LoadMyRequests();
                }
                else
                {
                    MessageBox.Show("❌ Failed to update request!");
                }
            }
        }

       

        private void button1_Click_1(object sender, EventArgs e)
        {
            Customerdashboard dashboard = new Customerdashboard(loggedInUser);
            dashboard.Show();
            this.Close();
        }
    }
}