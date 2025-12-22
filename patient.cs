// Patient.cs (обновленный)
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace seven
{
    public class Patient : INotifyPropertyChanged
    {
        private string _id = "p_3333";
        private string _familia = "Фамилия";
        private string _name = "Имя";
        private string _otchestvo = "Отчество";
        private string _birthday = ".";
        private string _phoneNumber = "";
        private ObservableCollection<history_p> _appointmentStories = new ObservableCollection<history_p>();

        public Patient() { }

        public string Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public string Familia
        {
            get => _familia;
            set { _familia = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string Otchestvo
        {
            get => _otchestvo;
            set { _otchestvo = value; OnPropertyChanged(); }
        }

        public string Birthday
        {
            get => _birthday;
            set { _birthday = value; OnPropertyChanged(); }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set { _phoneNumber = value; OnPropertyChanged(); }
        }

        public ObservableCollection<history_p> AppointmentStories
        {
            get => _appointmentStories;
            set { _appointmentStories = value; OnPropertyChanged(); }
        }

        public void AddAppointment(string doctorId, string diagnosis, string recomendations)
        {
            var appointment = new history_p
            {
                Doctor_id = doctorId,
                Diagnosis = diagnosis,
                Recomendations = recomendations
            };
            AppointmentStories.Add(appointment);
        }

        public void SaveToFile()
        {
            if (string.IsNullOrEmpty(Id)) return;

            Directory.CreateDirectory("Patients");
            string fileName = $"P_{Id}.json";
            string filePath = Path.Combine("Patients", fileName);
            string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public static Patient LoadFromFile(string id)
        {
            string fileName = $"P_{id}.json";
            string filePath = Path.Combine("Patients", fileName);

            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                var patient = JsonSerializer.Deserialize<Patient>(json);
                patient.Id = id;
                return patient;
            }
            return null;
        }

        public static bool Exists(string id)
        {
            string fileName = $"P_{id}.json";
            string filePath = Path.Combine("Patients", fileName);
            return File.Exists(filePath);
        }

        public static List<string> GetAllIds()
        {
            Directory.CreateDirectory("Patients");
            var files = Directory.GetFiles("Patients", "P_*.json");
            List<string> ids = new List<string>();

            foreach (var file in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(file);
                string id = fileName.Substring(2);
                ids.Add(id);
            }

            return ids;
        }

        public static int GetCount()
        {
            Directory.CreateDirectory("Patients");
            var files = Directory.GetFiles("Patients", "P_*.json");
            return files.Length;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}