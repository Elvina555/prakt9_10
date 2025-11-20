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
    /// Логика взаимодействия для Edit.xaml
    /// </summary>
    public partial class Edit : Page
    {
        private Patient newPatient = new Patient();

        public Edit(Patient selectedPatient)
        {
            InitializeComponent();
            newPatient = selectedPatient;
            DataContext = newPatient;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            BirthDateErrorItemsControl.Visibility = Visibility.Collapsed;
            if (Validation.GetHasError(LastNameTextBox) ||
                Validation.GetHasError(FirstNameTextBox) ||
                Validation.GetHasError(MiddleNameTextBox) ||
                Validation.GetHasError(PhoneTextBox))
            {
                MessageBox.Show("Исправьте ошибки в форме перед сохранением");
                return;
            }
            if (!ValidateBirthDate())
            {
                return;
            }
            newPatient.SaveToFile();
            MessageBox.Show("Информация обновлена!");
        }

        private bool ValidateBirthDate()
        {
            if (BirthDatePicker.SelectedDate == null)
            {
                ShowBirthDateError("Дата рождения обязательна для заполнения");
                return false;
            }

            var selectedDate = BirthDatePicker.SelectedDate.Value;
            var today = DateTime.Today;

            if (selectedDate > today)
            {
                ShowBirthDateError("Дата рождения не может быть в будущем");
                return false;
            }

            if (selectedDate < today.AddYears(-123))
            {
                ShowBirthDateError("Дата рождения не может быть более 123 лет назад");
                return false;
            }
            BirthDateErrorItemsControl.Visibility = Visibility.Collapsed;
            return true;
        }

        private void ShowBirthDateError(string message)
        {
            BirthDateErrorItemsControl.ItemsSource = new[] { message };
            BirthDateErrorItemsControl.Visibility = Visibility.Visible;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}

