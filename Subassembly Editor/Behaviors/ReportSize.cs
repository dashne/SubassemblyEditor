using Microsoft.Xaml.Behaviors;
using System.Windows;

namespace Subassembly_Editor.Behaviors
{
    /// <summary>Tells the view model how big an element is on screen.</summary>
    public class ReportSize : Behavior<FrameworkElement>
    {
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.Register(nameof(Size), typeof(Size), typeof(ReportSize));

        public Size Size
        {
            get => (Size)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        protected override void OnAttached() => AssociatedObject.SizeChanged += OnSizeChanged;
        protected override void OnDetaching() => AssociatedObject.SizeChanged -= OnSizeChanged;

        private void OnSizeChanged(object sender, SizeChangedEventArgs e) => SetCurrentValue(SizeProperty, e.NewSize);
    }
}