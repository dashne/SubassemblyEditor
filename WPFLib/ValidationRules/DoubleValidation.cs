using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Controls;

namespace WPFLib.ValidationRules
{
    public class DoubleValidation : ValidationRule
    {
        public override ValidationResult Validate(object? value, CultureInfo cultureInfo)
        {
            if (value is not string str) return new ValidationResult(false, "Input must be a string.");
            if (string.IsNullOrEmpty(str)) return RequiredValueError();

            var pointCount = str.Count(q => q == '.');
            if (pointCount > 1) return PointValueError();
            return double.TryParse(str, NumberStyles.Float ,cultureInfo, out _)
                ? ValidationResult.ValidResult
                : InValidValueError();

            // return str.Count(q=>q == '.') <= 1 && double.TryParse(str, NumberStyles.Float, cultureInfo, out _)
            //     ? ValidationResult.ValidResult
            //     : InValidValueError();
        }
        private static ValidationResult InValidValueError()
        {
            return new ValidationResult(false, "Invalid Value is entered.");
        }

        private static ValidationResult RequiredValueError()
        {
            return new ValidationResult(false, "Value is Required for this field.");
        }
        private static ValidationResult PointValueError()
        {
            return new ValidationResult(false, "Only one point allowed.");
        }
    }
    public class FormattedDoubleValidation : ValidationRule
    {
        public ObservableCollection<string> ValidStrings { get; set; } = [];
        public override ValidationResult Validate(object? value, CultureInfo cultureInfo)
        {
            if (value is not string str) return new ValidationResult(false, "Input must be a string.");
            if (string.IsNullOrEmpty(str)) return RequiredValueError();
            foreach (var v in ValidStrings)
            {
                str = str.Replace(v, "");
            }

            bool isDecimalOk = str.Count(q => q == '.') <= 1;
            if(!isDecimalOk) return InValidValueError();
            var isParsed = double.TryParse(str, NumberStyles.Float, cultureInfo, out _);
            return  isParsed ? ValidationResult.ValidResult : InValidValueError();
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
