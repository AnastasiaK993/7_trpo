using System.Windows;
using System.Windows.Controls;

namespace seven.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string id = LoginIdTextBox.Text;
            string password = LoginPasswordBox.Text;

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите id и пароль");
                return;
            }

            var doctor = Doc.LoadFromFile(id);
            if (doctor == null)
            {
                MessageBox.Show("Доктор не найден");
                return;
            }

            if (doctor.Password != password)
            {
                MessageBox.Show("Неверный пароль");
                return;
            }

          
            NavigationService.Navigate(new MainDoctorPage(doctor));
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }
    }
}