using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace WPFLib.Converters
{
    public class DoubleToStringMultiConverter : MarkupExtension, IMultiValueConverter
    {
        private ObservableCollection<string> ValidChars { get; set; } = [];
        private string? StringFormat { get; set; } = string.Empty;
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if(values.Length ==0) return DependencyProperty.UnsetValue;
            if (values is [double d]) return d.ToString(CultureInfo.InvariantCulture);
            if (values.Length >= 3)
            {
                if (values[2] is IEnumerable<string> list)
                {
                    ValidChars.Clear();
                    foreach (var v in list)
                    {
                        ValidChars.Add(v);
                    }
                }
                if (values[0] is double d1)
                {
                    if (values[1] is string s)
                    {
                        StringFormat = s;
                        return d1.ToString(s);
                    }
                    else return d1.ToString(CultureInfo.InvariantCulture);
                }
            }
            return DependencyProperty.UnsetValue;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            if (value is string str)
            {
                foreach (var v in ValidChars)
                {
                    str = str.Replace(v, "");
                }
                //TODO::because other two parameter are one way
                if (double.TryParse(str, NumberStyles.Any, culture, out var result))
                {
                    return [result]; //, StringFormat, ValidChars]; 
                }
            }
            //TODO::because other two parameter are one way
            return [DependencyProperty.UnsetValue];//, DependencyProperty.UnsetValue, DependencyProperty.UnsetValue];
        }
    }
}
