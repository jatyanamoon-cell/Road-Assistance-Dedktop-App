using Road_Assistance.BLL;
using System;
using System.Windows.Forms;

namespace Road_Assistance
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            UserBLL bll = new UserBLL();
            bll.InitializeDatabase();

            // ServiceProviders table بناؤ
            ServiceProviderBLL spBLL = new ServiceProviderBLL();
            spBLL.InitializeTable();

            Application.Run(new Form1());
        }
    }
}