using System.Data.SQLite;
using Road_Assistance.Models;
using System;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;

namespace Road_Assistance.DAL
{
    public class UserDAL
    {
        private string dbPath;
        private string connectionString;

        public UserDAL()
        {
            dbPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "RoadAssistance.db"
            );
            connectionString = $"Data Source={dbPath};Version=3;";
        }

        public void InitializeDatabase()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string usersTable = @"CREATE TABLE IF NOT EXISTS Users (
                    Id       INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL,
                    Role     TEXT NOT NULL
                )";
                using (var cmd = new SQLiteCommand(usersTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                string requestsTable = @"CREATE TABLE IF NOT EXISTS Requests (
                    Id               INTEGER PRIMARY KEY AUTOINCREMENT,
                    CustomerUsername TEXT NOT NULL,
                    Name             TEXT NOT NULL,
                    ContactNo        TEXT NOT NULL,
                    Location         TEXT NOT NULL,
                    VehicleType      TEXT NOT NULL,
                    VehicleIssue     TEXT NOT NULL,
                    Status           TEXT NOT NULL DEFAULT 'Pending',
                    CreatedAt        TEXT NOT NULL
                )";
                using (var cmd = new SQLiteCommand(requestsTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            SQLiteConnection.ClearAllPools();
        }

        public bool InsertUser(User user)
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Users 
                                    (Username, Password, Role) 
                                    VALUES (@u, @p, @r)";
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", user.Username);
                        cmd.Parameters.AddWithValue("@p", user.Password);
                        cmd.Parameters.AddWithValue("@r", user.Role);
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

        public User GetUser(string username, string password)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT * FROM Users 
                                 WHERE Username=@u AND Password=@p";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Username = reader["Username"].ToString(),
                                Password = reader["Password"].ToString(),
                                Role = reader["Role"].ToString()
                            };
                        }
                    }
                }
            }
            SQLiteConnection.ClearAllPools();
            return null;
        }

        public List<User> GetAllTechnicians()
        {
            List<User> technicians = new List<User>();
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Role='Technician' ORDER BY Username";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            technicians.Add(new User
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Username = reader["Username"].ToString(),
                                Role = reader["Role"].ToString()
                            });
                        }
                    }
                }
            }
            SQLiteConnection.ClearAllPools();
            return technicians;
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

        public int GetTotalCustomers()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Role='Customer'";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int GetTotalTechnicians()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Role='Technician'";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
    }
}