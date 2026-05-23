using System.Data.SQLite;
using Road_Assistance.Models;
using System;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;

namespace Road_Assistance.DAL
{
    public class ServiceProviderDAL
    {
        private string dbPath;
        private string connectionString;

        public ServiceProviderDAL()
        {
            dbPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "RoadAssistance.db"
            );
            connectionString = $"Data Source={dbPath};Version=3;";
        }

        public void InitializeTable()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = @"CREATE TABLE IF NOT EXISTS ServiceProviders (
                    Id       INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name     TEXT NOT NULL,
                    MobileNo TEXT NOT NULL,
                    Location TEXT NOT NULL,
                    Type     TEXT NOT NULL,
                    Status   TEXT NOT NULL
                )";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            SQLiteConnection.ClearAllPools();
        }

        public bool InsertServiceProvider(ServiceProvider sp)
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO ServiceProviders 
                                    (Name, MobileNo, Location, Type, Status) 
                                    VALUES (@n, @m, @l, @t, @s)";
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@n", sp.Name);
                        cmd.Parameters.AddWithValue("@m", sp.MobileNo);
                        cmd.Parameters.AddWithValue("@l", sp.Location);
                        cmd.Parameters.AddWithValue("@t", sp.Type);
                        cmd.Parameters.AddWithValue("@s", sp.Status);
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

        public List<ServiceProvider> GetAllServiceProviders()
        {
            List<ServiceProvider> list = new List<ServiceProvider>();
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM ServiceProviders ORDER BY Name";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new ServiceProvider
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString(),
                                MobileNo = reader["MobileNo"].ToString(),
                                Location = reader["Location"].ToString(),
                                Type = reader["Type"].ToString(),
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }
            SQLiteConnection.ClearAllPools();
            return list;
        }
    }
}