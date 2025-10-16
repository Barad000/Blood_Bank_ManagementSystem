using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace Blood_Bank_ManagementSystem
{
    public static class DatabaseHelper
    {
        private static readonly string DbFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "BloodBank.mdf");
        private static readonly string ConnectionString = $"Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename={DbFile};Integrated Security=True;Connect Timeout=30;";

        public static void EnsureDatabase()
        {
            if (!File.Exists(DbFile))
            {
                throw new InvalidOperationException($"Database file not found at '{DbFile}'. Place your BloodBank.mdf in the Data folder and set it to Copy if newer.");
            }
            EnsureTables();
        }

        private static void EnsureTables()
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Open();

                if (!TableExists(connection, "Donor"))
                {
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = @"CREATE TABLE Donor (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    FatherName NVARCHAR(100),
    MotherName NVARCHAR(100),
    DateOfBirth DATE,
    Email NVARCHAR(100),
    Mobile NVARCHAR(20),
    Gender NVARCHAR(20),
    City NVARCHAR(100),
    BloodGroup NVARCHAR(10),
    Address NVARCHAR(200)
)";
                        cmd.ExecuteNonQuery();
                    }
                }

                if (!TableExists(connection, "Stock"))
                {
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = @"CREATE TABLE Stock (
    BloodGroup NVARCHAR(10) PRIMARY KEY,
    Units INT
)";
                        cmd.ExecuteNonQuery();
                    }
                }

                // Ensure all blood groups exist in Stock
                string[] groups = { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
                foreach (var g in groups)
                {
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = "SELECT COUNT(*) FROM Stock WHERE BloodGroup = @g";
                        cmd.Parameters.AddWithValue("@g", g);
                        var count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count == 0)
                        {
                            using (var ins = connection.CreateCommand())
                            {
                                ins.CommandText = "INSERT INTO Stock (BloodGroup, Units) VALUES (@g, @u)";
                                ins.Parameters.AddWithValue("@g", g);
                                ins.Parameters.AddWithValue("@u", 0);
                                ins.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
        }

        private static bool TableExists(SqlConnection connection, string tableName)
        {
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @name";
                cmd.Parameters.AddWithValue("@name", tableName);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
