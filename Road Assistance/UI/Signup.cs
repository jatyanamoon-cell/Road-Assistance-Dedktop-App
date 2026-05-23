using Road_Assistance.BLL;
using System;
using System.Windows.Forms;

namespace Road_Assistance
{
    public partial class Signup : Form
    {
        private UserBLL userBLL = new UserBLL();

        public Signup()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            string role = comboBox1.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Please select a role!");
                return;
            }

            try
            {
                bool success = userBLL.RegisterUser(username, password, role);

                if (success)
                    MessageBox.Show("✅ Account created! Please login.");
                 
                    
                else
                    MessageBox.Show("❌ Failed! Try different username or password more than 6 characters.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }

        private void Signup_Load(object sender, EventArgs e)
        {

        }
    }
}