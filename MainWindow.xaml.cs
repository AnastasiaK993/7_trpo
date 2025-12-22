using seven.Pages;
using System.Windows;

namespace seven
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Загружаем страницу входа при старте
            MainFrame.Navigate(new LoginPage());
        }
    }
}