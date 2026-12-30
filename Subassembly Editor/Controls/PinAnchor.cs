using NodeGraph.Controls;
using System.Windows;
using System.Windows.Media;
using Subassembly_Editor.Nodes.Vm;

namespace Subassembly_Editor.Controls
{
    public static class PinAnchor
    {
        public static readonly DependencyProperty PinProperty = DependencyProperty.RegisterAttached(
            "Pin", typeof(PinVm), typeof(PinAnchor), new PropertyMetadata(null, OnPinChanged));

        public static PinVm? GetPin(DependencyObject o) => (PinVm?)o.GetValue(PinProperty);
        public static void SetPin(DependencyObject o, PinVm? value) => o.SetValue(PinProperty, value);

        private static void OnPinChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not FrameworkElement dot || e.OldValue != null) return;

            EventHandler measure = (_, _) => Measure(dot);
            dot.Loaded += (_, _) => { dot.LayoutUpdated -= measure; dot.LayoutUpdated += measure; };
            dot.Unloaded += (_, _) => dot.LayoutUpdated -= measure;
            if (dot.IsLoaded) dot.LayoutUpdated += measure;
        }

        private static void Measure(FrameworkElement dot)
        {
            if (GetPin(dot) is not { } pin) return;
            if (!pin.Node.IsExpanded) return;   // collapsed: the wire stays on the header

            pin.IsHidden = !dot.IsVisible;
            if (pin.IsHidden) return;

            DependencyObject? parent = dot;
            while (parent is not null and not NodeContainer) parent = VisualTreeHelper.GetParent(parent);
            if (parent is NodeContainer node)
                pin.Offset = dot.TranslatePoint(new Point(dot.ActualWidth / 2, dot.ActualHeight / 2), node);
        }
    }
}