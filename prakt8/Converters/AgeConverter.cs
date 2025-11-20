using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace prakt8.Converters
{
    public class AgeConverter : IValueConverter
    {
        // Конвертер (для того, чтобы значение DatePicker возраста могло зависить)
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || !(value is DateTime birthDate))
                return "Дата рождения не указана";

            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;

            if (birthDate.Date > today.AddYears(-age))
                age--;

            string ageStatus = age >= 18 ? "совершеннолетний" : "несовершеннолетний";
            return $"Возраст: {age} лет ({ageStatus})";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
