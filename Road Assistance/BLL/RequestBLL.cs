using Road_Assistance.DAL;
using Road_Assistance.Models;
using System;
using System.Collections.Generic;

namespace Road_Assistance.BLL
{
    public class RequestBLL
    {
        private RequestDAL requestDAL = new RequestDAL();

        public bool SubmitRequest(string customerUsername, string name, string contactNo, string location, string vehicleType, string vehicleIssue)
        {
            if (string.IsNullOrEmpty(name) ||
                string.IsNullOrEmpty(contactNo) ||
                string.IsNullOrEmpty(location) ||
                string.IsNullOrEmpty(vehicleType) ||
                string.IsNullOrEmpty(vehicleIssue))
                return false;

            Request request = new Request
            {
                CustomerUsername = customerUsername,
                Name = name,
                ContactNo = contactNo,
                Location = location,
                VehicleType = vehicleType,
                VehicleIssue = vehicleIssue,
                Status = "Pending",
                CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            return requestDAL.InsertRequest(request);
        }

        public List<Request> GetAllRequests()
        {
            return requestDAL.GetAllRequests();
        }

        public List<Request> GetMyRequests(string customerUsername)
        {
            return requestDAL.GetMyRequests(customerUsername);
        }

        public bool AcceptRequest(int requestId)
        {
            return requestDAL.UpdateRequestStatus(requestId, "Accepted");
        }

        public bool CompleteRequest(int requestId)
        {
            return requestDAL.UpdateRequestStatus(requestId, "Completed");
        }

        public int GetTotalRequests()
        {
            return requestDAL.GetTotalRequests();
        }
    }
}