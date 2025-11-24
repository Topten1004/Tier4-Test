namespace Tier4.Models
{
    public class ReportRow
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int TotalTests { get; set; }
        public decimal PercentageWithinThreshold { get; set; }
    }
}

