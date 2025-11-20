using prakt8.Models;
using prakt8.Pages;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace prakt8
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static Doctor CurrentDoctor { get; set; } = new Doctor();
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());

            MainFrame.Navigated += MainFrame_Navigated; 
        }

        private void ChangeThemeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ThemeHelper.Toggle();
        }
        private void MainFrame_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e) 
        {
            UpdateInfo();
        }
        private void UpdateInfo() {
            int userCount = Directory.GetFiles(".", "D_*.json").Length;
            int patientCount = Directory.GetFiles(".", "P_*.json").Length;
            SystemInfoText.Text = $"Пользователи: {userCount} | Пациенты: {patientCount}";
        }
    }
}