using System.Windows;
using System.Windows.Controls;
using Tier4.DataAccess;
using Tier4.Database;
using Tier4.Dialogs;
using Tier4.Models;

namespace Tier4
{
    public partial class MainWindow : Window
    {
        private readonly PatientRepository _patientRepository;
        private readonly TestRepository _testRepository;
        private Patient? _selectedPatient;

        public MainWindow()
        {
            InitializeComponent();
            _patientRepository = new PatientRepository();
            _testRepository = new TestRepository();

            // Initialize database
            try
            {
                DatabaseHelper.InitializeDatabase();
                LoadPatients();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing database: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadPatients()
        {
            try
            {
                var patients = _patientRepository.GetAllPatients();
                PatientsDataGrid.ItemsSource = patients;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading patients: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadTests(int patientId)
        {
            try
            {
                var tests = _testRepository.GetTestsByPatientId(patientId);
                TestsDataGrid.ItemsSource = tests;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading tests: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PatientsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedPatient = PatientsDataGrid.SelectedItem as Patient;
            
            if (_selectedPatient != null)
            {
                LoadTests(_selectedPatient.Id);
                AddTestButton.IsEnabled = true;
                EditTestButton.IsEnabled = true;
                DeleteTestButton.IsEnabled = true;
            }
            else
            {
                TestsDataGrid.ItemsSource = null;
                AddTestButton.IsEnabled = false;
                EditTestButton.IsEnabled = false;
                DeleteTestButton.IsEnabled = false;
            }
        }

        private void AddPatientButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new PatientDialog();
            if (dialog.ShowDialog() == true && dialog.Patient != null)
            {
                try
                {
                    _patientRepository.AddPatient(dialog.Patient);
                    LoadPatients();
                    MessageBox.Show("Patient added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding patient: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditPatientButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Please select a patient to edit.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new PatientDialog(_selectedPatient);
            if (dialog.ShowDialog() == true && dialog.Patient != null)
            {
                try
                {
                    _patientRepository.UpdatePatient(dialog.Patient);
                    LoadPatients();
                    MessageBox.Show("Patient updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating patient: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeletePatientButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Please select a patient to delete.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete patient '{_selectedPatient.Name}'? This will also delete all associated tests.",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _patientRepository.DeletePatient(_selectedPatient.Id);
                    LoadPatients();
                    _selectedPatient = null;
                    TestsDataGrid.ItemsSource = null;
                    AddTestButton.IsEnabled = false;
                    EditTestButton.IsEnabled = false;
                    DeleteTestButton.IsEnabled = false;
                    MessageBox.Show("Patient deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting patient: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AddTestButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Please select a patient first.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new TestDialog(_selectedPatient.Id);
            if (dialog.ShowDialog() == true && dialog.Test != null)
            {
                try
                {
                    _testRepository.AddTest(dialog.Test);
                    LoadTests(_selectedPatient.Id);
                    MessageBox.Show("Test added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error adding test: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditTestButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Please select a patient first.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (TestsDataGrid.SelectedItem is not Test selectedTest)
            {
                MessageBox.Show("Please select a test to edit.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new TestDialog(_selectedPatient.Id, selectedTest);
            if (dialog.ShowDialog() == true && dialog.Test != null)
            {
                try
                {
                    _testRepository.UpdateTest(dialog.Test);
                    LoadTests(_selectedPatient.Id);
                    MessageBox.Show("Test updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating test: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeleteTestButton_Click(object sender, RoutedEventArgs e)
        {
            if (TestsDataGrid.SelectedItem is not Test selectedTest)
            {
                MessageBox.Show("Please select a test to delete.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete test '{selectedTest.TestName}'?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _testRepository.DeleteTest(selectedTest.Id);
                    if (_selectedPatient != null)
                    {
                        LoadTests(_selectedPatient.Id);
                    }
                    MessageBox.Show("Test deleted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting test: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ReportButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ReportDialog();
            dialog.Owner = this;
            dialog.ShowDialog();
        }
    }
}
