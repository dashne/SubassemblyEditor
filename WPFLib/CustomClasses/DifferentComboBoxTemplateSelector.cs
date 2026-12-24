using System.Windows;
using System.Windows.Controls;
using ComboBox = System.Windows.Controls.ComboBox;

namespace WPFLib.CustomClasses
{
    public class DifferentComboBoxTemplateSelector :DataTemplateSelector
    {
        public DataTemplate? SelectedItemTemplate { get; set; }
        public DataTemplate? ItemTemplate { get; set; }

        public override DataTemplate? SelectTemplate(object? item, DependencyObject container)
        {
            var selected = false;
            if(container is FrameworkElement fe)

            {
                var parent = fe.TemplatedParent;
                if (parent is ComboBox) selected = true;
            }

            return selected ? SelectedItemTemplate : ItemTemplate;
        }
    }
}
