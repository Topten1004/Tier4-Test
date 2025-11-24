using System.Windows;
using Tier4.Models;

namespace Tier4.Dialogs
{
    public partial class TestDialog : Window
    {
        public Test? Test { get; private set; }
        public int PatientId { get; set; }
        private bool _isEditMode;

        public TestDialog(int patientId, Test? test = null)
        {
            InitializeComponent();
            PatientId = patientId;
            _isEditMode = test != null;
            Test = test ?? new Test { PatientId = patientId };

            if (_isEditMode)
            {
                Title = "Edit Test";
                TestNameTextBox.Text = Test.TestName;
                TestDatePicker.SelectedDate = Test.TestDate;
                ResultTextBox.Text = Test.Result.ToString();
                IsWithinThresholdCheckBox.IsChecked = Test.IsWithinThreshold;
            }
            else
            {
                Title = "Add Test";
                TestDatePicker.SelectedDate = DateTime.Today;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TestNameTextBox.Text))
            {
                MessageBox.Show("Test Name is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TestDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Test Date is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(ResultTextBox.Text, out decimal result))
            {
                MessageBox.Show("Result must be a valid number.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Test!.PatientId = PatientId;
            Test.TestName = TestNameTextBox.Text.Trim();
            Test.TestDate = TestDatePicker.SelectedDate.Value;
            Test.Result = result;
            Test.IsWithinThreshold = IsWithinThresholdCheckBox.IsChecked ?? false;

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}

