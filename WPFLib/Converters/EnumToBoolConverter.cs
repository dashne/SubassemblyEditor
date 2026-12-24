using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;
using Binding = System.Windows.Data.Binding;

namespace WPFLib.Converters
{
    public class EnumToBoolConverter : MarkupExtension, IValueConverter
    {
        public object? Parameter { get; set; }
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var res = value != null && value.Equals(Parameter);
            return res;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var res = value != null && !value.Equals(true) ? Binding.DoNothing : Parameter;
            return res;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }
    }
}
