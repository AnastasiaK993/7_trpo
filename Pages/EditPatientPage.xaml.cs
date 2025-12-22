using System.Windows;
using System.Windows.Controls;

namespace seven.Pages
{
    public partial class EditPatientPage : Page
    {
        public Patient CurrentPatient { get; set; }

        public EditPatientPage(Doc doctor, Patient patient)
        {
            CurrentPatient = patient;

            InitializeComponent();
            DataContext = this;

       
            if (!string.IsNullOrEmpty(patient.Birthday) &&
                System.DateTime.TryParse(patient.Birthday, out var bd))
            {
                BirthdayDatePicker.SelectedDate = bd;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (BirthdayDatePicker.SelectedDate.HasValue)
            {
                CurrentPatient.Birthday = BirthdayDatePicker.SelectedDate.Value.ToString("dd.MM.yyyy");
            }

            CurrentPatient.SaveToFile();
            MessageBox.Show("Данные сохранены");
            NavigationService.GoBack();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}