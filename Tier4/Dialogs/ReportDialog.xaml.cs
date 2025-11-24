using System.Globalization;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using Tier4.DataAccess;
using Tier4.Models;

namespace Tier4.Dialogs
{
    public partial class ReportDialog : Window
    {
        private readonly ReportRepository _reportRepository;

        public ReportDialog()
        {
            InitializeComponent();
            _reportRepository = new ReportRepository();
            FromDatePicker.SelectedDate = DateTime.Today.AddMonths(-1);
            ToDatePicker.SelectedDate = DateTime.Today;
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            if (FromDatePicker.SelectedDate == null || ToDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Please select both From Date and To Date.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (FromDatePicker.SelectedDate > ToDatePicker.SelectedDate)
            {
                MessageBox.Show("From Date must be before or equal to To Date.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var reportData = _reportRepository.GetReport(FromDatePicker.SelectedDate.Value, ToDatePicker.SelectedDate.Value);
                ReportDataGrid.ItemsSource = reportData;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            if (ReportDataGrid.ItemsSource == null)
            {
                MessageBox.Show("Please generate a report first.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                FileName = $"TestReport_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    using var writer = new StreamWriter(saveDialog.FileName);
                    
                    // Write header
                    writer.WriteLine("Patient ID,Patient Name,Total Tests,Percentage Within Threshold");

                    // Write data
                    foreach (ReportRow row in ReportDataGrid.ItemsSource)
                    {
                        writer.WriteLine($"{row.PatientId},{EscapeCsvField(row.PatientName)},{row.TotalTests},{row.PercentageWithinThreshold:F2}");
                    }

                    MessageBox.Show("Report exported successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting report: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return string.Empty;

            if (field.Contains(',') || field.Contains('"') || field.Contains('\n'))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }

            return field;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}

