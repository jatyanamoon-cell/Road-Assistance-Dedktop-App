using Road_Assistance.DAL;
using Road_Assistance.Models;
using System.Collections.Generic;

namespace Road_Assistance.BLL
{
    public class ServiceProviderBLL
    {
        private ServiceProviderDAL spDAL = new ServiceProviderDAL();

        public void InitializeTable()
        {
            spDAL.InitializeTable();
        }

        public bool AddServiceProvider(string name, string mobileNo, string location, string type, string status)
        {
            if (string.IsNullOrEmpty(name) ||
                string.IsNullOrEmpty(mobileNo) ||
                string.IsNullOrEmpty(location) ||
                string.IsNullOrEmpty(type) ||
                string.IsNullOrEmpty(status))
                return false;

            ServiceProvider sp = new ServiceProvider
            {
                Name = name,
                MobileNo = mobileNo,
                Location = location,
                Type = type,
                Status = status
            };

            return spDAL.InsertServiceProvider(sp);
        }

        public List<ServiceProvider> GetAllServiceProviders()
        {
            return spDAL.GetAllServiceProviders();
        }
    }
}