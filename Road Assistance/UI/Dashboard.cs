using Road_Assistance.BLL;
using Road_Assistance.Models;
using Road_Assistance.UI;
using System;
using System.Windows.Forms;

namespace Road_Assistance.UI
{
    public partial class Customerdashboard : Form
    {
        private User loggedInUser;
        private UserBLL userBLL = new UserBLL();

        public Customerdashboard(User user)
        {
            InitializeComponent();
            loggedInUser = user;
            SetupDashboard();
            LoadStats();
        }

        private void SetupDashboard()
        {
            if (loggedInUser.Role == "Customer")
            {
                button1.Enabled = true;   // Create Request ✅
                button2.Enabled = true;   // My Requests ✅
                button3.Enabled = false;  // All Requests ❌
                button4.Enabled = false;  // Service Providers ❌
                button5.Enabled = true;   // Logout ✅
            }
            else if (loggedInUser.Role == "Technician")
            {
                button1.Enabled = false;  // Create Request ❌
                button2.Enabled = false;  // My Requests ❌
                button3.Enabled = true;   // All Requests ✅
                button4.Enabled = true;   // Service Providers ✅
                button5.Enabled = true;   // Logout ✅
            }
        }

        private void LoadStats()
        {
            label2.Text = "Total Requests: " + userBLL.GetTotalRequests();
            label3.Text = "Total Customers: " + userBLL.GetTotalCustomers();
            label4.Text = "Total Technicians: " + userBLL.GetTotalTechnicians();
        }

        private void Customerdashboard_Load(object sender, EventArgs e)
        {

        }

      

        

       

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Service Providers!");
        }

      
        

        private void button5_Click_1(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            
        
            AllRequests allRequests = new AllRequests(loggedInUser);
            allRequests.Show();
            this.Close();
        
    }

        private void button1_Click_1(object sender, EventArgs e)
        {
            CreateRequest createRequest = new CreateRequest(loggedInUser);
            createRequest.Show();
            this.Close();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            MyRequests myRequests = new MyRequests(loggedInUser);
            myRequests.Show();
            this.Close();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Serviceprovider serviceprovider = new Serviceprovider(loggedInUser);
            serviceprovider.Show();
            this.Close();
        }
    }
}