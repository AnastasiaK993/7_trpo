using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace seven
{
    public class history_p : INotifyPropertyChanged
    {
        private string _date;
        private string _doctor_id;
        private string _diagnosis;
        private string _recomendations;

        public history_p()
        {
            Date = DateTime.Now.ToString("dd.MM.yyyy");
        }

        public string Date
        {
            get => _date;
            set { _date = value; OnPropertyChanged(); }
        }

        public string Doctor_id
        {
            get => _doctor_id;
            set { _doctor_id = value; OnPropertyChanged(); }
        }

        public string Diagnosis
        {
            get => _diagnosis;
            set { _diagnosis = value; OnPropertyChanged(); }
        }

        public string Recomendations
        {
            get => _recomendations;
            set { _recomendations = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}