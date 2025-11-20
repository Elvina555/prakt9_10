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
    /// Логика взаимодействия для Registrasion.xaml
    /// </summary>
    public partial class Registrasion : Page
    {
        private Doctor newDoctor = new Doctor();

        public Registrasion()
        {
            InitializeComponent();
            DataContext = newDoctor;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            ClearPasswordErrors();
            if (Validation.GetHasError(LastNameTextBox) ||
                Validation.GetHasError(NameTextBox) ||
                Validation.GetHasError(MidnameTextBox) ||
                Validation.GetHasError(SpecTextBox))
            {
                MessageBox.Show("Исправьте ошибки в форме перед регистрацией");
                return;
            }
            if (!ValidatePassword())
            {
                return;
            }
            if (!ValidateConfirmPassword())
            {
                return;
            }
            newDoctor.Password = PasswordBox.Password;
            newDoctor.Id = newDoctor.GenerateDoctorId();
            newDoctor.SaveToFile();

            MessageBox.Show($"Успешно! ID: {newDoctor.Id}");
            ClearForm();
        }

        private bool ValidatePassword() 
        {
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(password))
            {
                ShowPasswordError("Пароль обязателен для заполнения");
                return false;
            }

            if (password.Length < 6)
            {
                ShowPasswordError("Пароль должен содержать не менее 6 символов");
                return false;
            }

            if (!password.Any(char.IsDigit))
            {
                ShowPasswordError("Пароль должен содержать хотя бы одну цифру");
                return false;
            }

            if (!password.Any(char.IsLetter))
            {
                ShowPasswordError("Пароль должен содержать хотя бы одну букву");
                return false;
            }

            PasswordErrorText.Visibility = Visibility.Collapsed;
            return true;
        }

        private bool ValidateConfirmPassword() 
        {
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            if (string.IsNullOrEmpty(confirmPassword))
            {
                ShowConfirmPasswordError("Подтверждение пароля обязательно");
                return false;
            }

            if (password != confirmPassword)
            {
                ShowConfirmPasswordError("Пароли не совпадают");
                return false;
            }

            ConfirmPasswordErrorText.Visibility = Visibility.Collapsed; 
            return true;
        }

        private void ShowPasswordError(string message) 
        {
            PasswordErrorText.ItemsSource = new[] { message }; 
            PasswordErrorText.Visibility = Visibility.Visible;
        }

        private void ShowConfirmPasswordError(string message)
        {
            ConfirmPasswordErrorText.ItemsSource = new[] { message };
            ConfirmPasswordErrorText.Visibility = Visibility.Visible;
        }

        private void ClearPasswordErrors()
        {
            PasswordErrorText.Visibility = Visibility.Collapsed;
            ConfirmPasswordErrorText.Visibility = Visibility.Collapsed;
        }

        private void ClearForm() 
        {
            newDoctor.LastName = string.Empty;
            newDoctor.FirstName = string.Empty;
            newDoctor.MiddleName = string.Empty;
            newDoctor.Specialty = string.Empty;
            PasswordBox.Password = string.Empty;
            ConfirmPasswordBox.Password = string.Empty;
            ClearPasswordErrors();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
