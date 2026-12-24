using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace WPFLib.Converters
{
    public class FormatDoubleConverter : MarkupExtension,IValueConverter
    {
        public override object? ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null || parameter == null)
                return value;

            string? format = parameter.ToString();
            return format == null ? DependencyProperty.UnsetValue : string.Format(format, value);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return double.TryParse((string?)value,out var d) ? d : DependencyProperty.UnsetValue;
            //throw new NotImplementedException();
        }
    }
}
