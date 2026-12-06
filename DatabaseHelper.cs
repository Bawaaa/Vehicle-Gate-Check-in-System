using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace GateCheckInSystem
{
    public static class DatabaseHelper
    {
        private static string serverConnString = "Server=localhost;Port=3306;Uid=root;Pwd=;";
        public static string dbConnString = "Server=localhost;Port=3306;Database=vehicle_numbers;Uid=root;Pwd=;";

        public static void InitializeDatabase()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(serverConnString))
                {
                    conn.Open();
                    string createDbQuery = "CREATE DATABASE IF NOT EXISTS vehicle_numbers CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;";
                    using (MySqlCommand cmd = new MySqlCommand(createDbQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                using (MySqlConnection conn = new MySqlConnection(dbConnString))
                {
                    conn.Open();
                    string createTableQuery = @"
                        CREATE TABLE IF NOT EXISTS vehicle_records (
                            id INT AUTO_INCREMENT PRIMARY KEY,
                            vehicle_number VARCHAR(50) NOT NULL,
                            movement_type ENUM('IN', 'OUT') NOT NULL,
                            timestamp DATETIME NOT NULL,
                            status VARCHAR(20) DEFAULT 'Success',
                            INDEX (vehicle_number),
                            INDEX (timestamp)
                        ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;";

                    using (MySqlCommand cmd = new MySqlCommand(createTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not connect to XAMPP MySQL:\n" + ex.Message +
                                "\n\nPlease make sure MySQL is started in XAMPP.",
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}