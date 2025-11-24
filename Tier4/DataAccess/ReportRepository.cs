using Microsoft.Data.Sqlite;
using Tier4.Database;
using Tier4.Models;

namespace Tier4.DataAccess
{
    public class ReportRepository
    {
        public List<ReportRow> GetReport(DateTime fromDate, DateTime toDate)
        {
            var reportRows = new List<ReportRow>();
            using var connection = new SqliteConnection(DatabaseHelper.ConnectionString);
            connection.Open();

            string query = @"
                SELECT 
                    p.Id AS PatientId,
                    p.Name AS PatientName,
                    COUNT(t.Id) AS TotalTests,
                    CASE 
                        WHEN COUNT(t.Id) > 0 THEN 
                            CAST(SUM(CASE WHEN t.IsWithinThreshold = 1 THEN 1 ELSE 0 END) AS REAL) * 100.0 / COUNT(t.Id)
                        ELSE 0
                    END AS PercentageWithinThreshold
                FROM Patient p
                LEFT JOIN Test t ON p.Id = t.PatientId 
                    AND t.TestDate >= @FromDate 
                    AND t.TestDate <= @ToDate
                GROUP BY p.Id, p.Name
                HAVING COUNT(t.Id) > 0
                ORDER BY p.Name";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@FromDate", fromDate.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@ToDate", toDate.ToString("yyyy-MM-dd"));
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                reportRows.Add(new ReportRow
                {
                    PatientId = reader.GetInt32(0),
                    PatientName = reader.GetString(1),
                    TotalTests = reader.GetInt32(2),
                    PercentageWithinThreshold = reader.GetDecimal(3)
                });
            }

            return reportRows;
        }
    }
}

