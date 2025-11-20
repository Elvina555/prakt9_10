using prakt8.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace prakt8.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        private LoginViewModel _viewModel; 

        public LoginPage()
        {
            InitializeComponent();
            _viewModel = new LoginViewModel();
            DataContext = _viewModel; 
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            PasswordErrorItemsControl.Visibility = Visibility.Collapsed;
            if (Validation.GetHasError(IdTextBox))
            {
                MessageBox.Show("Исправьте ошибки в поле ID перед входом");
                return;
            }

            if (string.IsNullOrEmpty(PasswordBox.Password))
            {
                ShowPasswordError("Пароль обязателен для заполнения");
                return;
            }

            if (int.TryParse(IdTextBox.Text, out int doctorId))
            {
                Doctor doctorLoader = new Doctor();
                Doctor loadedDoctor = doctorLoader.LoadFromFile(doctorId);

                if (loadedDoctor != null && loadedDoctor.Password == PasswordBox.Password)
                {
                    MainWindow.CurrentDoctor = loadedDoctor;
                    NavigationService.Navigate(new HomePage());
                }
                else
                {
                    ShowPasswordError("Неверный ID или пароль");
                }
            }
            else
            {
                MessageBox.Show("ID должен быть числом");
            }

        }

        private void ShowPasswordError(string message)
        {
            PasswordErrorItemsControl.ItemsSource = new[] { message };
            PasswordErrorItemsControl.Visibility = Visibility.Visible;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Registrasion());
        }
    }

    public class LoginViewModel
    {
        public string DoctorId { get; set; }
    }

}
