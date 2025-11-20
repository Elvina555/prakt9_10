using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace prakt8.ValidationRules
{
    public class NameValidRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Поле обязательно для заполнения");
            }

            if (input.Length < 2)
            {
                return new ValidationResult(false, "Должно быть не менее 2 символов");
            }

            if (input.Length > 50)
            {
                return new ValidationResult(false, "Должно быть не более 50 символов");
            }

            if (!input.All(c => char.IsLetter(c) || c == '-'))
            {
                return new ValidationResult(false, "Допустимы только буквы, дефисы");
            }

            if (input.Contains("--") || input.Contains("  "))
            {
                return new ValidationResult(false, "Нельзя использовать двойные дефисы или пробелы");
            }

            if (input.StartsWith("-") || input.StartsWith(" ") ||
                input.EndsWith("-") || input.EndsWith(" "))
            {
                return new ValidationResult(false, "Нельзя начинать или заканчивать дефисом/пробелом");
            }

            return ValidationResult.ValidResult;
        }
    }
}
