using Microsoft.Data.Sqlite;
using Tier4.Database;
using Tier4.Models;

namespace Tier4.DataAccess
{
    public class TestRepository
    {
        public List<Test> GetTestsByPatientId(int patientId)
        {
            var tests = new List<Test>();
            using var connection = new SqliteConnection(DatabaseHelper.ConnectionString);
            connection.Open();

            string query = "SELECT Id, PatientId, TestName, TestDate, Result, IsWithinThreshold FROM Test WHERE PatientId = @PatientId ORDER BY TestDate DESC";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@PatientId", patientId);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                tests.Add(new Test
                {
                    Id = reader.GetInt32(0),
                    PatientId = reader.GetInt32(1),
                    TestName = reader.GetString(2),
                    TestDate = reader.GetDateTime(3),
                    Result = reader.GetDecimal(4),
                    IsWithinThreshold = reader.GetInt32(5) == 1
                });
            }

            return tests;
        }

        public Test? GetTestById(int id)
        {
            using var connection = new SqliteConnection(DatabaseHelper.ConnectionString);
            connection.Open();

            string query = "SELECT Id, PatientId, TestName, TestDate, Result, IsWithinThreshold FROM Test WHERE Id = @Id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Test
                {
                    Id = reader.GetInt32(0),
                    PatientId = reader.GetInt32(1),
                    TestName = reader.GetString(2),
                    TestDate = reader.GetDateTime(3),
                    Result = reader.GetDecimal(4),
                    IsWithinThreshold = reader.GetInt32(5) == 1
                };
            }

            return null;
        }

        public int AddTest(Test test)
        {
            using var connection = new SqliteConnection(DatabaseHelper.ConnectionString);
            connection.Open();

            string query = "INSERT INTO Test (PatientId, TestName, TestDate, Result, IsWithinThreshold) VALUES (@PatientId, @TestName, @TestDate, @Result, @IsWithinThreshold); SELECT last_insert_rowid();";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@PatientId", test.PatientId);
            command.Parameters.AddWithValue("@TestName", test.TestName);
            command.Parameters.AddWithValue("@TestDate", test.TestDate.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@Result", test.Result);
            command.Parameters.AddWithValue("@IsWithinThreshold", test.IsWithinThreshold ? 1 : 0);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        public void UpdateTest(Test test)
        {
            using var connection = new SqliteConnection(DatabaseHelper.ConnectionString);
            connection.Open();

            string query = "UPDATE Test SET PatientId = @PatientId, TestName = @TestName, TestDate = @TestDate, Result = @Result, IsWithinThreshold = @IsWithinThreshold WHERE Id = @Id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Id", test.Id);
            command.Parameters.AddWithValue("@PatientId", test.PatientId);
            command.Parameters.AddWithValue("@TestName", test.TestName);
            command.Parameters.AddWithValue("@TestDate", test.TestDate.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@Result", test.Result);
            command.Parameters.AddWithValue("@IsWithinThreshold", test.IsWithinThreshold ? 1 : 0);

            command.ExecuteNonQuery();
        }

        public void DeleteTest(int id)
        {
            using var connection = new SqliteConnection(DatabaseHelper.ConnectionString);
            connection.Open();

            string query = "DELETE FROM Test WHERE Id = @Id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            command.ExecuteNonQuery();
        }
    }
}

