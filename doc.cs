using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace seven
{
    public class Doc : INotifyPropertyChanged
    {
        private string _id = "d_3333";
        private string _familia = "Фамилия";
        private string _name = "Имя";
        private string _otchestvo = "Отчество";
        private string _prof = "Работа";
        private string _password = "44444";
     
       


        public Doc(string id, string familia, string name, string otchestvo, string prof, string password)
        {
            Id = id;
            Familia = familia;
            Name = name;
            Otchestvo = otchestvo;
            Prof = prof;
            Password = password;
        }
        public Doc()
        {         
        }

        public string Id
        {
            get => _id;
            set {
                _id = value; OnPropertyChanged(); 
            }
        }

        public string Familia
        {
            get => _familia;
            set { 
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
            set { 
                _otchestvo = value; OnPropertyChanged();
                }
        }

        public string Prof
        {
            get => _prof;
            set {
                _prof = value; OnPropertyChanged();
                }
        }

        public string Password
        {
            get => _password;
            set {
                _password = value; OnPropertyChanged();
                }
        }


        public void SaveToFile()
        {
            if (string.IsNullOrEmpty(Id)) return;

            Directory.CreateDirectory("Doctors");
            string fileName = $"D_{Id}.json";
            string filePath = Path.Combine("Doctors", fileName);
            string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public static Doc LoadFromFile(string id)
        {
            string fileName = $"D_{id}.json";
            string filePath = Path.Combine("Doctors", fileName);

            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                var doctor = JsonSerializer.Deserialize<Doc>(json);
                doctor.Id = id;
                return doctor;
            }
            return null;
        }

        public static bool Exists(string id)
        {
            string fileName = $"D_{id}.json";
            string filePath = Path.Combine("Doctors", fileName);
            return File.Exists(filePath);
        }

        public static List<string> GetAllIds()
        {
            Directory.CreateDirectory("Doctors");
            var files = Directory.GetFiles("Doctors", "D_*.json");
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
            Directory.CreateDirectory("Doctors");
            var files = Directory.GetFiles("Doctors", "D_*.json");
            return files.Length;
        }


        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}

