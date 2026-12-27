using System.Windows;
using System.Windows.Media;

namespace Subassembly_Editor.Controls
{
    /// <summary>The node editor background: minor and major lines that follow pan and zoom.</summary>
    public class NodeGrid : FrameworkElement
    {
        public static readonly DependencyProperty ViewMatrixProperty = DependencyProperty.Register(
            nameof(ViewMatrix), typeof(Matrix), typeof(NodeGrid),
            new FrameworkPropertyMetadata(Matrix.Identity, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty MinorSpacingProperty = DependencyProperty.Register(
            nameof(MinorSpacing), typeof(double), typeof(NodeGrid),
            new FrameworkPropertyMetadata(20.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty MajorSpacingProperty = DependencyProperty.Register(
            nameof(MajorSpacing), typeof(double), typeof(NodeGrid),
            new FrameworkPropertyMetadata(100.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public Matrix ViewMatrix
        {
            get => (Matrix)GetValue(ViewMatrixProperty);
            set => SetValue(ViewMatrixProperty, value);
        }

        public double MinorSpacing
        {
            get => (double)GetValue(MinorSpacingProperty);
            set => SetValue(MinorSpacingProperty, value);
        }

        public double MajorSpacing
        {
            get => (double)GetValue(MajorSpacingProperty);
            set => SetValue(MajorSpacingProperty, value);
        }

        private static readonly Brush Back = Paint("#1E1E1E");
        private static readonly Pen Minor = Line("#2A2A2A");
        private static readonly Pen Major = Line("#404040");

        protected override void OnRender(DrawingContext dc)
        {
            // the background also makes the empty space receive the mouse
            dc.DrawRectangle(Back, null, new Rect(RenderSize));

            var view = ViewMatrix;
            double minor = MinorSpacing * view.M11;   // distance on the screen
            double major = MajorSpacing * view.M11;

            if (minor >= 6) Draw(dc, minor, view, Minor);   // too close: hide them

            if (major <= 0) return;
            while (major < 20) major *= 5;
            Draw(dc, major, view, Major);
        }

        private void Draw(DrawingContext dc, double step, Matrix view, Pen pen)
        {
            // the first line inside the window
            double x = view.OffsetX % step, y = view.OffsetY % step;
            if (x < 0) x += step;
            if (y < 0) y += step;

            for (; x <= ActualWidth; x += step) dc.DrawLine(pen, new Point(x, 0), new Point(x, ActualHeight));
            for (; y <= ActualHeight; y += step) dc.DrawLine(pen, new Point(0, y), new Point(ActualWidth, y));
        }

        private static Brush Paint(string color)
        {
            var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
            brush.Freeze();
            return brush;
        }

        private static Pen Line(string color)
        {
            var pen = new Pen(Paint(color), 1);
            pen.Freeze();
            return pen;
        }
    }
}