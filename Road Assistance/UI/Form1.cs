using Road_Assistance.BLL;
using Road_Assistance.Models;
using Road_Assistance.UI;
using System;
using System.Windows.Forms;

namespace Road_Assistance
{
    public partial class Form1 : Form
    {
        private UserBLL userBLL = new UserBLL();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            User user = userBLL.LoginUser(username, password);

            if (user != null)
            {
                Customerdashboard dashboard = new Customerdashboard(user);
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("❌ Username or Password is incorrect!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Signup signup = new Signup();
            signup.Show();
            this.Hide();
        }
    }
}