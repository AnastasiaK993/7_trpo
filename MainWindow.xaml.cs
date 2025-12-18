
using System;
using System.ComponentModel;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace seven
{


    public partial class MainWindow : Window,INotifyPropertyChanged
    {
        int original = -1;//отсчет для доктора
        int original2 = -1;//отсчет для для пациента
        public MainWindow()
        {
            InitializeComponent();
            CurrentDoctor = new Doc();
            NewDoctor = new Doc();
            CurrentPatient = new Patient();
            NewPatient = new Patient();
            GeneratedDoctorId = "";
            GeneratedPacientId = "";
            UpdateSystemStatus();
            DoctorInfo = "авторизуйтесь";
            DataContext = this;
        }
        private void UpdateSystemStatus()
        {
            
            int doctors = Doc.GetCount();
            int patients = Patient.GetCount();
            int all = doctors + patients;
            SystemStatus = $"Всего файлов: {all}\n Докторов_{doctors} Пациентов_{patients}";
        }

        private void ClearDoctorForm()
        {
            NewDoctor = new Doc();
            ConfirmPassword = "";
            GeneratedDoctorId = "";
        }
        private void ClearPatientForm()
        {
            NewPatient = new Patient();
            GeneratedPacientId = "";
        }

    public event PropertyChangedEventHandler? PropertyChanged;//
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

       

        private void LoginDoctor_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(LoginId) || string.IsNullOrEmpty(LoginPassword))
            {
                MessageBox.Show("Введите id и пароль");
                return;
            }
            var doctor = Doc.LoadFromFile(LoginId);

            if (doctor == null)
            {
                MessageBox.Show("Доктор с таким id не существует :Ж");
                return;
            }

            if (doctor.Password != LoginPassword)
            {
                MessageBox.Show("Неверный пароль", "Ошибка");
                return;
            }

            CurrentDoctor = doctor;

            DoctorInfo = $"{doctor.Familia} {doctor.Name} {doctor.Otchestvo}\n{doctor.Prof}";





            MessageBox.Show($"ЗДравствуйте, {doctor.Otchestvo} {doctor.Name}");

            LoginId = "";
            LoginPassword = "";
            OnPropertyChanged(nameof(LoginId));
            OnPropertyChanged(nameof(LoginPassword));
        }
      
        private Doc _currentDoctor;
        public Doc CurrentDoctor
        {
            get => _currentDoctor;
            set
            {
                _currentDoctor = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsDoctorActive));
            }
        }

        private Doc _newDoctor;
        public Doc NewDoctor
        {
            get => _newDoctor;
            set
            {
                _newDoctor = value;
                OnPropertyChanged();
            }
        }

        private Patient _currentPatient;
        public Patient CurrentPatient
        {
            get => _currentPatient;
            set
            {
                _currentPatient = value;
                OnPropertyChanged();
            }
        }

        private Patient _newPatient;
        public Patient NewPatient
        {
            get => _newPatient;
            set
            {
                _newPatient = value;
                OnPropertyChanged();
            }
        }

        private string _loginId;
        public string LoginId
        {
            get => _loginId;
            set
            {
                _loginId = value;
                OnPropertyChanged();
            }
        }

        private string _loginPassword;
        public string LoginPassword
        {
            get => _loginPassword;
            set
            {
                _loginPassword = value;
                OnPropertyChanged();
            }
        }

        private string _searchPatientId;
        public string SearchPatientId
        {
            get => _searchPatientId;
            set
            {
                _searchPatientId = value;
                OnPropertyChanged();
            }
        }

        private string _confirmPassword;
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                _confirmPassword = value;
                OnPropertyChanged();
            }
        }

        private string _systemStatus;
        public string SystemStatus
        {
            get => _systemStatus;
            set
            {
                _systemStatus = value;
                OnPropertyChanged();
            }
        }

        private string _generatedDoctorId;
        public string GeneratedDoctorId
        {
            get => _generatedDoctorId;
            set
            {
                _generatedDoctorId = value;
                OnPropertyChanged();
            }
        }

        private string _generatedPacientId;
        public string GeneratedPacientId
        {
            get => _generatedPacientId;
            set
            {
                _generatedPacientId = value;
                OnPropertyChanged();
            }
        }
        private string _doctorInfo;
        public string DoctorInfo
        {
            get => _doctorInfo;
            set
            {
                _doctorInfo = value;
                OnPropertyChanged();
            }
        }
        private DateTime? _patientBirthday;
        public DateTime? PatientBirthday
        {
            get => _patientBirthday;
            set
            {
                _patientBirthday = value;
                OnPropertyChanged();
                if (value.HasValue && CurrentPatient != null)
                {
                    CurrentPatient.Birthday = value.Value.ToString("dd.MM.yyyy");
                }
            }
        }
        public bool IsDoctorActive => CurrentDoctor != null && !string.IsNullOrEmpty(CurrentDoctor.Id);//!!
     

        private void AddPatient_Click(object sender, RoutedEventArgs e)
        {
            if (!IsDoctorActive)
            {
                MessageBox.Show("Сначала войдите как доктор");
                return;
            }
            if (string.IsNullOrEmpty(NewPatient.Familia) ||
                string.IsNullOrEmpty(NewPatient.Name) ||
                string.IsNullOrEmpty(NewPatient.Otchestvo))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            if (PatientBirthday.HasValue)
            {
                NewPatient.Birthday = PatientBirthday.Value.ToString("dd.MM.yyyy");
            }

            string newId = GeneratePAtientId();
            NewPatient.Id_doc = CurrentDoctor.Id;
            NewPatient.LastPohod = DateTime.Now.ToString("dd.MM.yyyy");
            NewPatient.Id = newId;

            NewPatient.SaveToFile();
            GeneratedPacientId = $"{newId}";
            MessageBox.Show($"Пациент добавлен {GeneratedPacientId}");
            ClearPatientForm();
            PatientBirthday = null;
            UpdateSystemStatus();
        }

    
        private void Again_Patient_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentPatient == null || string.IsNullOrEmpty(CurrentPatient.Id))
            {
                MessageBox.Show("Сначала найдите пациента");
                return;
            }
            if (!string.IsNullOrEmpty(CurrentPatient.Birthday) &&
       DateTime.TryParse(CurrentPatient.Birthday, out DateTime bd))
            {
                PatientBirthday = bd;
            }
            else
            {
                PatientBirthday = null;
            }
            CurrentPatient.ResetFromFile(true);
            MessageBox.Show("Данные сброшены к исходным из файла.\nИнформация о приеме сохранена", "Изменения");
        }

        private void F_Pacient_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(SearchPatientId))
            {
                MessageBox.Show("Введите id пациента");
                return;
            }

            if (SearchPatientId.Length != 4)
            {
                MessageBox.Show("id пациента 4 цифры");
              
               
                return;
            }
            var patient = Patient.LoadFromFile(SearchPatientId);

            if (patient == null)
            {
                MessageBox.Show("Пациент с таким id не найден");
                return;
            }

            CurrentPatient = patient;
            if (!string.IsNullOrEmpty(patient.Birthday) &&
        DateTime.TryParse(patient.Birthday, out DateTime bd))
            {
                PatientBirthday = bd;
            }
            else
            {
                PatientBirthday = null; 
            }
            MessageBox.Show($"{patient.Otchestvo} {patient.Name}", "Пациент найден");

            SearchPatientId = "";
            OnPropertyChanged(nameof(SearchPatientId));
        }

        private void SafePatient_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentPatient == null || string.IsNullOrEmpty(CurrentPatient.Id))
            {
                MessageBox.Show("Сначала найдите пациента", "Ошибка");
                return;
            }
            CurrentPatient.LastPohod = DateTime.Now.ToString("dd.MM.yyyy");
            CurrentPatient.Id_doc = CurrentDoctor.Id;
            CurrentPatient.SaveToFile();
            MessageBox.Show("Даннные сохранены", "Сохранение");
            UpdateSystemStatus();
        }


private string GenerateDoctorId()
        {
         original++;
            string formattedTemplate = original.ToString("0000");
            return formattedTemplate;
        }
        private string GeneratePAtientId()
        {
            original2++;
            string formattedTemplate = original2.ToString("0000");
            return formattedTemplate;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(NewDoctor.Otchestvo) || string.IsNullOrEmpty(NewDoctor.Name) || string.IsNullOrEmpty(NewDoctor.Otchestvo) || string.IsNullOrEmpty(NewDoctor.Prof) || string.IsNullOrEmpty(NewDoctor.Password))
            {
                MessageBox.Show("Заполните все поля", "Ошибка");
                return;
            }

            if (NewDoctor.Password != ConfirmPassword)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка");
                return;
            }

            string newId = GenerateDoctorId();
            NewDoctor.Id = newId;
            NewDoctor.SaveToFile();
            GeneratedDoctorId = $"{newId}";
            MessageBox.Show($"ID: {newId}\nФайл: D_{newId}.json", "Доктор успешно зарегистрирован");
            ClearDoctorForm();
            UpdateSystemStatus();

        }
    }
}