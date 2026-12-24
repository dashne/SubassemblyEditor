using System.Globalization;
using System.Windows.Controls;

namespace WPFLib.ValidationRules
{
    public class DoubleValidationWithMinMax : ValidationRule
    {
        public double MinValue { get; set; }
        public double MaxValue { get; set; }
        public override ValidationResult Validate(object? value, CultureInfo cultureInfo)
        {
            if (value is not string val) return InValidValueError();
            if (string.IsNullOrEmpty(val))
                return RequiredValueError();
            if (!double.TryParse(val, out var res))
                return InValidValueError();
            if (res > MaxValue)
                return UpperLimitValueError();
            return res < MinValue ? LowerLimitValueError() : new ValidationResult(true, null);
        }

        private ValidationResult LowerLimitValueError()
        {
            return new ValidationResult(false, "The Value is smaller than " + MinValue + ".");
        }

        private ValidationResult UpperLimitValueError()
        {
            return new ValidationResult(false, "The Value is greater than " + MaxValue + ".");
        }

        private static ValidationResult InValidValueError()
        {
            return new ValidationResult(false, "Invalid Value is entered.");
        }

        private static ValidationResult RequiredValueError()
        {
            return new ValidationResult(false, "Value is Required for this field.");
        }
    }
}
