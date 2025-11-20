using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace prakt8.ValidationRules
{
    public class PhoneValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Номер телефона обязателен для заполнения");
            }

            var cleanPhone = input.Replace("+7", "")
                                 .Replace("(", "")
                                 .Replace(")", "")
                                 .Replace(" ", "")
                                 .Replace("-", "");

            if (cleanPhone.Length != 10)
            {
                return new ValidationResult(false, "Номер телефона должен содержать 10 цифр");
            }

            if (!long.TryParse(cleanPhone, out _))
            {
                return new ValidationResult(false, "Номер телефона должен содержать только цифры");
            }


            return ValidationResult.ValidResult;
        }
    }
}
