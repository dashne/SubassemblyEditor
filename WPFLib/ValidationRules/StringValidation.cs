using System.Globalization;
using System.Windows.Controls;

namespace WPFLib.ValidationRules
{
    public class StringValidation:ValidationRule
    {
        public override ValidationResult Validate(object? value, CultureInfo cultureInfo)
        {
            if (value is not string str) return NullValidationMessage();
            return str.Equals(string.Empty) ? EmptyValidationMessage() : new ValidationResult(true,null);
        }

        private ValidationResult NullValidationMessage()
        {
            return new ValidationResult(false,"Null value is entered");
        }
        private ValidationResult EmptyValidationMessage()
        {
            return new ValidationResult(false, "value is required");
        }
    }
}
