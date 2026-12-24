using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using Binding = System.Windows.Data.Binding;

namespace WPFLib.Converters
{
    public class NameOfExtension:MarkupExtension
    {
        private readonly PropertyPath? _propertyPath;

        public NameOfExtension(Binding binding)
        {
            _propertyPath = binding.Path;
        }

        public override object? ProvideValue(IServiceProvider serviceProvider)
        {
            if (_propertyPath == null) return null;
            var index = _propertyPath.Path.LastIndexOf('.');
            try
            {
                var str = _propertyPath.Path.Substring(index + 1);
                return str;
            }
            catch (Exception)
            {
                return null;
            }
        }

    }
}
