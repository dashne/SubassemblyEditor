using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace WPFLib.Behaviors
{
    public static class AttachedExtension
    {
        public static bool GetIsFocused(DependencyObject obj) => (bool) obj.GetValue(IsFocusedProperty);
        public static void SetIsFocused(DependencyObject obj, bool value) => obj.SetValue(IsFocusedProperty, value);

        public static readonly DependencyProperty IsFocusedProperty =
            DependencyProperty.RegisterAttached("IsFocused", typeof(bool), 
                typeof(AttachedExtension), new UIPropertyMetadata(false,null,OnIsFocusedPropertyChanged));

        private static object OnIsFocusedPropertyChanged(DependencyObject d, object baseValue)
        {
            if (d is UIElement ui && (bool)baseValue) ui.Focus();
            return (bool) baseValue;
        }

        
        public static double GetHorizontalOffset(DependencyObject obj) => (double) obj.GetValue(HorizontalOffsetProperty);
        public static void SetHorizontalOffset(DependencyObject obj, double value) => obj.SetValue(HorizontalOffsetProperty, value);

        public static readonly DependencyProperty HorizontalOffsetProperty =
            DependencyProperty.RegisterAttached("HorizontalOffset", typeof(double), typeof(AttachedExtension),
                new PropertyMetadata(default(double),OnHorizontalOffsetChanged));

        private static void OnHorizontalOffsetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ScrollViewer sv)
            {
                Debug.Print(("Scroll: "+(double)e.NewValue));
                Debug.Print(("Scroll2: "+sv.HorizontalOffset));
                sv.ScrollToHorizontalOffset((double)e.NewValue);
            }
        }
    }
}
