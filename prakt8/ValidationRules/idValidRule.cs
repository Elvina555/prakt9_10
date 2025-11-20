using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace prakt8.ValidationRules
{
    public class idValidRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Идентификатор не может быть пустым");
            }

            if (!int.TryParse(input, out int id))
            {
                return new ValidationResult(false, "Идентификатор - число!");
            }

            if (id < 10000 || id > 99999)
            {
                return new ValidationResult(false, "Идентификатор - число от 10000 до 99999");
            }


            return ValidationResult.ValidResult;
        }
    }
}

