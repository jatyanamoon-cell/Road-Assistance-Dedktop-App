using Road_Assistance.BLL;
using Road_Assistance.Models;
using Road_Assistance.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Road_Assistance
{
    public partial class Serviceprovider : Form
    {
        private User loggedInUser;
        private ServiceProviderBLL spBLL = new ServiceProviderBLL();

        public Serviceprovider(User user)
        {
            InitializeComponent();
            loggedInUser = user;
            LoadServiceProviders();
        }

        private void LoadServiceProviders()
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Id", "ID");
            dataGridView1.Columns.Add("Name", "Name");
            dataGridView1.Columns.Add("MobileNo", "Mobile No");
            dataGridView1.Columns.Add("Location", "Location");
            dataGridView1.Columns.Add("Type", "Type");
            dataGridView1.Columns.Add("Status", "Status");

            List<ServiceProvider> list = spBLL.GetAllServiceProviders();
            foreach (var sp in list)
            {
                dataGridView1.Rows.Add(
                    sp.Id,
                    sp.Name,
                    sp.MobileNo,
                    sp.Location,
                    sp.Type,
                    sp.Status
                );
            }

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                string status = row.Cells["Status"].Value?.ToString();
                if (status == "Day Shift" ||
                    status == "Night Shift" ||
                    status == "Full Time")
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                else if (status == "Unavailable")
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();
            string mobileNo = textBox2.Text.Trim();
            string location = textBox3.Text.Trim();
            string type = comboBox1.SelectedItem?.ToString();
            string status = comboBox2.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(name) ||
                string.IsNullOrEmpty(mobileNo) ||
                string.IsNullOrEmpty(location) ||
                string.IsNullOrEmpty(type) ||
                string.IsNullOrEmpty(status))
            {
                MessageBox.Show("⚠️ Please fill all fields!");
                return;
            }

            bool success = spBLL.AddServiceProvider(name, mobileNo, location, type, status);

            if (success)
            {
                MessageBox.Show("✅ Service Provider Added Successfully!");
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                comboBox1.SelectedIndex = -1;
                comboBox2.SelectedIndex = -1;
                LoadServiceProviders();
            }
            else
            {
                MessageBox.Show("❌ Failed to add Service Provider!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Customerdashboard dashboard = new Customerdashboard(loggedInUser);
            dashboard.Show();
            this.Close();
        }
    }
}