using Microsoft.Data.Sqlite;
using Tier4.Database;
using Tier4.Models;

namespace Tier4.DataAccess
{
    public class PatientRepository
    {
        public List<Patient> GetAllPatients()
        {
            var patients = new List<Patient>();
            using var connection = new SqliteConnection(DatabaseHelper.ConnectionString);
            connection.Open();

            string query = "SELECT Id, Name, DateOfBirth, Gender FROM Patient ORDER BY Name";
            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                patients.Add(new Patient
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    DateOfBirth = reader.GetDateTime(2),
                    Gender = reader.GetString(3)
                });
            }

            return patients;
        }

        public Patient? GetPatientById(int id)
        {
            using var connection = new SqliteConnection(DatabaseHelper.ConnectionString);
            connection.Open();

            string query = "SELECT Id, Name, DateOfBirth, Gender FROM Patient WHERE Id = @Id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Patient
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    DateOfBirth = reader.GetDateTime(2),
                    Gender = reader.GetString(3)
                };
            }

            return null;
        }

        public int AddPatient(Patient patient)
        {
            using var connection = new SqliteConnection(DatabaseHelper.ConnectionString);
            connection.Open();

            string query = "INSERT INTO Patient (Name, DateOfBirth, Gender) VALUES (@Name, @DateOfBirth, @Gender); SELECT last_insert_rowid();";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Name", patient.Name);
            command.Parameters.AddWithValue("@DateOfBirth", patient.DateOfBirth.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@Gender", patient.Gender);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        public void UpdatePatient(Patient patient)
        {
            using var connection = new SqliteConnection(DatabaseHelper.ConnectionString);
            connection.Open();

            string query = "UPDATE Patient SET Name = @Name, DateOfBirth = @DateOfBirth, Gender = @Gender WHERE Id = @Id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Id", patient.Id);
            command.Parameters.AddWithValue("@Name", patient.Name);
            command.Parameters.AddWithValue("@DateOfBirth", patient.DateOfBirth.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@Gender", patient.Gender);

            command.ExecuteNonQuery();
        }

        public void DeletePatient(int id)
        {
            using var connection = new SqliteConnection(DatabaseHelper.ConnectionString);
            connection.Open();

            string query = "DELETE FROM Patient WHERE Id = @Id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            command.ExecuteNonQuery();
        }
    }
}

