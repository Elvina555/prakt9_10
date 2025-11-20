using prakt8.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace prakt8.Converters
{
    public class DaysConverter : IValueConverter
    {
        // Конвертер дней приема пациентов
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || !(value is List<Priem> appointments))
                return "Первый прием в клинике";

            var previousAppointments = appointments
                .OrderByDescending(a => a.Date)
                .ToList();

            if (previousAppointments.Count > 1)
            {
                var lastAppointment = previousAppointments[1];
                var daysSinceLast = (DateTime.Now - lastAppointment.Date).Days;

                return $"С предыдущего приема прошло: {daysSinceLast} дней";
            }
            else if (previousAppointments.Count == 1)
            {
                return "Первый прием в клинике";
            }
            else
            {
                return "Первый прием в клинике";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
