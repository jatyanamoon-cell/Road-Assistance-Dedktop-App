using System.Data.SQLite;
using Road_Assistance.Models;
using System;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;

namespace Road_Assistance.DAL
{
    public class RequestDAL
    {
        private string dbPath;
        private string connectionString;

        public RequestDAL()
        {
            dbPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "RoadAssistance.db"
            );
            connectionString = $"Data Source={dbPath};Version=3;";
        }

        public bool InsertRequest(Request request)
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Requests 
                                    (CustomerUsername, Name, ContactNo, Location, VehicleType, VehicleIssue, Status, CreatedAt) 
                                    VALUES (@cu, @n, @c, @l, @vt, @vi, @s, @ca)";
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@cu", request.CustomerUsername);
                        cmd.Parameters.AddWithValue("@n", request.Name);
                        cmd.Parameters.AddWithValue("@c", request.ContactNo);
                        cmd.Parameters.AddWithValue("@l", request.Location);
                        cmd.Parameters.AddWithValue("@vt", request.VehicleType);
                        cmd.Parameters.AddWithValue("@vi", request.VehicleIssue);
                        cmd.Parameters.AddWithValue("@s", request.Status);
                        cmd.Parameters.AddWithValue("@ca", request.CreatedAt);
                        cmd.ExecuteNonQuery();
                    }
                }
                SQLiteConnection.ClearAllPools();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB Error: " + ex.Message);
                return false;
            }
        }

        public List<Request> GetAllRequests()
        {
            List<Request> requests = new List<Request>();
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT * FROM Requests 
                                 ORDER BY 
                                 CASE Status
                                     WHEN 'Pending'   THEN 1
                                     WHEN 'Accepted'  THEN 2
                                     WHEN 'Completed' THEN 3
                                     ELSE 4
                                 END, CreatedAt DESC";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            requests.Add(new Request
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                CustomerUsername = reader["CustomerUsername"].ToString(),
                                Name = reader["Name"].ToString(),
                                ContactNo = reader["ContactNo"].ToString(),
                                Location = reader["Location"].ToString(),
                                VehicleType = reader["VehicleType"].ToString(),
                                VehicleIssue = reader["VehicleIssue"].ToString(),
                                Status = reader["Status"].ToString(),
                                CreatedAt = reader["CreatedAt"].ToString()
                            });
                        }
                    }
                }
            }
            SQLiteConnection.ClearAllPools();
            return requests;
        }

        public List<Request> GetMyRequests(string customerUsername)
        {
            List<Request> requests = new List<Request>();
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT * FROM Requests 
                                 WHERE CustomerUsername = @cu
                                 ORDER BY 
                                 CASE Status
                                     WHEN 'Pending'   THEN 1
                                     WHEN 'Accepted'  THEN 2
                                     WHEN 'Completed' THEN 3
                                     ELSE 4
                                 END, CreatedAt DESC";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@cu", customerUsername);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            requests.Add(new Request
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                CustomerUsername = reader["CustomerUsername"].ToString(),
                                Name = reader["Name"].ToString(),
                                ContactNo = reader["ContactNo"].ToString(),
                                Location = reader["Location"].ToString(),
                                VehicleType = reader["VehicleType"].ToString(),
                                VehicleIssue = reader["VehicleIssue"].ToString(),
                                Status = reader["Status"].ToString(),
                                CreatedAt = reader["CreatedAt"].ToString()
                            });
                        }
                    }
                }
            }
            SQLiteConnection.ClearAllPools();
            return requests;
        }

        public bool UpdateRequestStatus(int requestId, string status)
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Requests SET Status=@s WHERE Id=@id";
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@s", status);
                        cmd.Parameters.AddWithValue("@id", requestId);
                        cmd.ExecuteNonQuery();
                    }
                }
                SQLiteConnection.ClearAllPools();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB Error: " + ex.Message);
                return false;
            }
        }

        public int GetTotalRequests()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Requests";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
    }
}