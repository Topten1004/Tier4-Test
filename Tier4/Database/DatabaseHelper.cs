using Microsoft.Data.Sqlite;
using System.IO;

namespace Tier4.Database
{
    public static class DatabaseHelper
    {
        private static string _connectionString = "Data Source=PatientTestManager.db";

        public static string ConnectionString => _connectionString;

        public static void InitializeDatabase()
        {
            // SQLite database file will be created automatically if it doesn't exist
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // Enable foreign key constraints
            using (var command = new SqliteCommand("PRAGMA foreign_keys = ON;", connection))
            {
                command.ExecuteNonQuery();
            }

            // Create Patient table
            string createPatientTable = @"
                CREATE TABLE IF NOT EXISTS Patient (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    DateOfBirth DATE NOT NULL,
                    Gender TEXT NOT NULL
                )";

            using (var command = new SqliteCommand(createPatientTable, connection))
            {
                command.ExecuteNonQuery();
            }

            // Create Test table
            string createTestTable = @"
                CREATE TABLE IF NOT EXISTS Test (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    PatientId INTEGER NOT NULL,
                    TestName TEXT NOT NULL,
                    TestDate DATE NOT NULL,
                    Result NUMERIC NOT NULL,
                    IsWithinThreshold INTEGER NOT NULL,
                    FOREIGN KEY (PatientId) REFERENCES Patient(Id) ON DELETE CASCADE
                )";

            using (var command = new SqliteCommand(createTestTable, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}

