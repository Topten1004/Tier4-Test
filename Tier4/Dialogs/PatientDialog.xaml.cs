using System.Windows;
using Tier4.Models;

namespace Tier4.Dialogs
{
    public partial class PatientDialog : Window
    {
        public Patient? Patient { get; private set; }
        private bool _isEditMode;

        public PatientDialog(Patient? patient = null)
        {
            InitializeComponent();
            _isEditMode = patient != null;
            Patient = patient ?? new Patient();

            if (_isEditMode)
            {
                Title = "Edit Patient";
                NameTextBox.Text = Patient.Name;
                DateOfBirthPicker.SelectedDate = Patient.DateOfBirth;
                GenderComboBox.SelectedItem = GenderComboBox.Items.Cast<System.Windows.Controls.ComboBoxItem>()
                    .FirstOrDefault(item => item.Content.ToString() == Patient.Gender) ?? GenderComboBox.Items[0];
            }
            else
            {
                Title = "Add Patient";
                DateOfBirthPicker.SelectedDate = DateTime.Today;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Name is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DateOfBirthPicker.SelectedDate == null)
            {
                MessageBox.Show("Date of Birth is required.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Patient!.Name = NameTextBox.Text.Trim();
            Patient.DateOfBirth = DateOfBirthPicker.SelectedDate.Value;
            Patient.Gender = ((System.Windows.Controls.ComboBoxItem)GenderComboBox.SelectedItem).Content.ToString() ?? "Other";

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

