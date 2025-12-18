using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml.Linq;


    namespace seven
    {
        public class Patient : INotifyPropertyChanged
        {
            [JsonIgnore]
            private string _id = "p_3333";
            private string _familia = "Фамилия";
            private string _name = "Имя";
            private string _otchestvo = "Отчество";
            private string _birthday = ".";
            private string _lastPohod = ".";
            private string _diagnosss = "Диагноз";
            private string _recom = "рекомендации";
            private string _id_doc = "D_4444";
  public Patient() { }
            public string Id_doc
            {
                get => _id_doc;
                set
                {
                    _id_doc = value; OnPropertyChanged();
                }
            }

            public string Id
            {
                get => _id;
                set 
                { 
                    _id = value; OnPropertyChanged();
                }
            }

            public string Familia
            {
                get => _familia;
                set
                {
                    _familia = value; OnPropertyChanged();
                }
            }

            public string Name
            {
                get => _name;
                set 
                { 
                    _name = value; OnPropertyChanged();
                }
            }

            public string Otchestvo
            {
                get => _otchestvo;
                set 
                {
                    _otchestvo = value; OnPropertyChanged();
                }
            }

            public string Birthday
            {
                get => _birthday;
                set 
                {
                    _birthday = value; OnPropertyChanged(); 
                }
            }

            public string LastPohod
            {
                get => _lastPohod;
                set
                { _lastPohod = value; OnPropertyChanged(); 
                }
            }

            public string Diagnosss
            {
                get => _diagnosss;
                set 
                { 
                    _diagnosss = value; OnPropertyChanged(); 
                }
            }

            public string Recom
            {
                get => _recom;
                set 
                {
                    _recom = value; OnPropertyChanged();
                }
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

            public void ResetFromFile(bool keepAppointmentInfo = true)
            {
                if (string.IsNullOrEmpty(Id)) return;

                var original = LoadFromFile(Id);
                if (original != null)
                {

                    string currentLastAppointment = this.LastPohod;
                    string currentLastDoctorId = this.Id_doc;

                    this.Familia = original.Familia;
                    this.Name = original.Name;
                    this.Otchestvo = original.Otchestvo;
                    this.Birthday = original.Birthday;
                    this.Diagnosss = original.Diagnosss;
                    this.Recom = original.Recom;

                    if (keepAppointmentInfo)
                    {
                        this.LastPohod = currentLastAppointment;
                        this.Id_doc = currentLastDoctorId;
                    }
                    else
                    {
                        this.LastPohod = original.LastPohod;
                        this.Id_doc = original.Id_doc;
                    }
                }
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

            public static int GetTotalFilesCount()
            {
                return Doc.GetCount() + Patient.GetCount();
            }
          

            public event PropertyChangedEventHandler? PropertyChanged;

            protected void OnPropertyChanged([CallerMemberName] string propName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
            }
        }
    }

