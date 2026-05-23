using Road_Assistance.DAL;
using Road_Assistance.Models;
using System.Collections.Generic;

namespace Road_Assistance.BLL
{
    public class UserBLL
    {
        private UserDAL userDAL = new UserDAL();

        public void InitializeDatabase()
        {
            userDAL.InitializeDatabase();
        }

        public bool RegisterUser(string username, string password, string role)
        {
            if (string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(role))
                return false;

            if (password.Length < 6)
                return false;

            User user = new User
            {
                Username = username,
                Password = password,
                Role = role
            };

            return userDAL.InsertUser(user);
        }

        public User LoginUser(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return null;

            return userDAL.GetUser(username, password);
        }

        public List<User> GetAllTechnicians()
        {
            return userDAL.GetAllTechnicians();
        }

        public int GetTotalRequests()
        {
            return userDAL.GetTotalRequests();
        }

        public int GetTotalCustomers()
        {
            return userDAL.GetTotalCustomers();
        }

        public int GetTotalTechnicians()
        {
            return userDAL.GetTotalTechnicians();
        }
    }
}