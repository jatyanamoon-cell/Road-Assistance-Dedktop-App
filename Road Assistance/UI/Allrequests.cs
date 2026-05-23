using Road_Assistance.BLL;
using Road_Assistance.Models;
using Road_Assistance.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Road_Assistance
{
    public partial class AllRequests : Form
    {
        private User loggedInUser;
        private RequestBLL requestBLL = new RequestBLL();

        public AllRequests(User user)
        {
            InitializeComponent();
            loggedInUser = user;

            // ← یہ line add کرو — event manually attach
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_1;

            LoadRequests();
        }

        private void LoadRequests()
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Id", "ID");
            dataGridView1.Columns.Add("CustomerUsername", "Username");
            dataGridView1.Columns.Add("Name", "Name");
            dataGridView1.Columns.Add("ContactNo", "Contact No");
            dataGridView1.Columns.Add("Location", "Location");
            dataGridView1.Columns.Add("VehicleType", "Vehicle Type");
            dataGridView1.Columns.Add("VehicleIssue", "Vehicle Issue");
            dataGridView1.Columns.Add("Status", "Status");
            dataGridView1.Columns.Add("CreatedAt", "Created At");

            DataGridViewButtonColumn acceptBtn = new DataGridViewButtonColumn();
            acceptBtn.Name = "Accept";
            acceptBtn.HeaderText = "Action";
            acceptBtn.Text = "Accept";
            acceptBtn.UseColumnTextForButtonValue = true;
            dataGridView1.Columns.Add(acceptBtn);

            List<Request> requests = requestBLL.GetAllRequests();
            foreach (var r in requests)
            {
                dataGridView1.Rows.Add(
                    r.Id,
                    r.CustomerUsername,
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

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["Accept"].Index && e.RowIndex >= 0)
            {
                string status = dataGridView1.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

                if (status == "Accepted" || status == "Completed")
                {
                    MessageBox.Show("⚠️ This request is already " + status + "!");
                    return;
                }

                int requestId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["Id"].Value);

                bool success = requestBLL.AcceptRequest(requestId);

                if (success)
                {
                    MessageBox.Show("✅ Request Accepted Successfully!");
                    LoadRequests();
                }
                else
                {
                    MessageBox.Show("❌ Failed to accept request!");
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