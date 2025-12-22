using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace seven.Pages
{
    public partial class MainDoctorPage : Page
    {
        private Doc _currentDoctor;
        public string DoctorInfo { get; set; }
        public ObservableCollection<Patient> Patients { get; set; }
        public Patient SelectedPatient { get; set; }

        public MainDoctorPage(Doc doctor)
        {
            _currentDoctor = doctor;
            DoctorInfo = $"Доктор: {doctor.Familia} {doctor.Name} {doctor.Otchestvo} | {doctor.Prof}";
            Patients = new ObservableCollection<Patient>();

            InitializeComponent();
            DataContext = this;
            LoadPatients();
        }

        private void LoadPatients()
        {
            Patients.Clear();
            var patientIds = Patient.GetAllIds();
            foreach (var id in patientIds)
            {
                var patient = Patient.LoadFromFile(id);
                if (patient != null)
                {
                    Patients.Add(patient);
                }
            }
        }

        private void CreatePatient_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreatePatientPage(_currentDoctor));
        }

        private void StartAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Выберите пациента из списка");
                return;
            }
            NavigationService.Navigate(new AppointmentPage(_currentDoctor, SelectedPatient));
        }

        private void EditPatient_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Выберите пациента из списка");
                return;
            }
            NavigationService.Navigate(new EditPatientPage(_currentDoctor, SelectedPatient));
        }

        private void PatientList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (SelectedPatient != null)
            {
                NavigationService.Navigate(new AppointmentPage(_currentDoctor, SelectedPatient));
            }
        }
    }
}