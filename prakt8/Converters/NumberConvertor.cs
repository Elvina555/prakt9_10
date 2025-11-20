using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace prakt8.Converters
{
    public class NumberConvertor : IValueConverter
    {
        // Конвертор строки в число
        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (string.IsNullOrEmpty(value?.ToString()))
                return 0L;

            string phone = value.ToString();
            string cleanPhone = new string(phone.Where(char.IsDigit).ToArray());

            if (long.TryParse(cleanPhone, out long result))
            {
                return result;
            }

            return 0L;
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value?.ToString();
        }
    }
}
