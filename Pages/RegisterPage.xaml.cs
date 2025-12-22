using System.Windows;
using System.Windows.Controls;

namespace seven.Pages
{
    public partial class RegisterPage : Page
    {
        private static int original = -1;

        public RegisterPage()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(FamiliaTextBox.Text) ||
                string.IsNullOrEmpty(NameTextBox.Text) ||
                string.IsNullOrEmpty(OtchestvoTextBox.Text) ||
                string.IsNullOrEmpty(ProfTextBox.Text) ||
                string.IsNullOrEmpty(PasswordBox.Text))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            if (PasswordBox.Text != ConfirmPasswordBox.Text)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }

            original++;
            string newId = original.ToString("0000");

            var doctor = new Doc
            {
                Id = newId,
                Familia = FamiliaTextBox.Text,
                Name = NameTextBox.Text,
                Otchestvo = OtchestvoTextBox.Text,
                Prof = ProfTextBox.Text,
                Password = PasswordBox.Text
            };

            doctor.SaveToFile();

            MessageBox.Show($"Ваш id: {newId}");
            NavigationService.GoBack();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}