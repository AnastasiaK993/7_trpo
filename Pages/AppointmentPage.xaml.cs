using System.Windows;
using System.Windows.Controls;

namespace seven.Pages
{
    public partial class AppointmentPage : Page
    {
        private Doc _currentDoctor;
        public Patient CurrentPatient { get; set; }
        public string PatientInfo { get; set; }

        public AppointmentPage(Doc doctor, Patient patient)
        {
            _currentDoctor = doctor;
            CurrentPatient = patient;
            PatientInfo = $"{patient.Familia} {patient.Name} {patient.Otchestvo}";

            InitializeComponent();
            DataContext = this;
        }

        private void SaveAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(DiagnosisTextBox.Text))
            {
                MessageBox.Show("Введите диагноз");
                return;
            }

            CurrentPatient.AddAppointment(
                _currentDoctor.Id,
                DiagnosisTextBox.Text,
                RecomTextBox.Text
            );

            CurrentPatient.SaveToFile();

            MessageBox.Show("Прием сохранён");
            DiagnosisTextBox.Text = "";
            RecomTextBox.Text = "";
        }

        private void EditInfo_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditPatientPage(_currentDoctor, CurrentPatient));
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}