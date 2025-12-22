using System.Windows;
using System.Windows.Controls;

namespace seven.Pages
{
    public partial class CreatePatientPage : Page
    {
        private Doc _currentDoctor;
        private static int original2 = -1;

        public CreatePatientPage(Doc doctor)
        {
            _currentDoctor = doctor;
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(FamiliaTextBox.Text) ||
                string.IsNullOrEmpty(NameTextBox.Text) ||
                string.IsNullOrEmpty(OtchestvoTextBox.Text) ||
                string.IsNullOrEmpty(PhoneTextBox.Text))
            {
                MessageBox.Show("Заполните все обязательные поля");
                return;
            }

            original2++;
            string newId = original2.ToString("0000");

            var patient = new Patient
            {
                Id = newId,
                Familia = FamiliaTextBox.Text,
                Name = NameTextBox.Text,
                Otchestvo = OtchestvoTextBox.Text,
                PhoneNumber = PhoneTextBox.Text
            };

            if (BirthdayDatePicker.SelectedDate.HasValue)
            {
                patient.Birthday = BirthdayDatePicker.SelectedDate.Value.ToString("dd.MM.yyyy");
            }

            patient.SaveToFile();

            MessageBox.Show($"Пациент создан!\nID: {newId}");
            NavigationService.GoBack();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}