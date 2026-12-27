using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Subassembly_Editor.Controls
{
    public class Wire : Shape
    {
        private const FrameworkPropertyMetadataOptions Redraw =
            FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender;

        public static readonly DependencyProperty StartProperty = DependencyProperty.Register(
            nameof(Start), typeof(Point), typeof(Wire), new FrameworkPropertyMetadata(default(Point), Redraw));

        public static readonly DependencyProperty EndProperty = DependencyProperty.Register(
            nameof(End), typeof(Point), typeof(Wire), new FrameworkPropertyMetadata(default(Point), Redraw));

        // a short text in the middle of the wire (empty = nothing)
        public static readonly DependencyProperty LabelProperty = DependencyProperty.Register(
            nameof(Label), typeof(string), typeof(Wire),
            new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.AffectsRender));

        public string Label { get => (string)GetValue(LabelProperty); set => SetValue(LabelProperty, value); }

        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);   // the wire itself
            if (string.IsNullOrEmpty(Label)) return;

            var text = new FormattedText(Label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                new Typeface("Segoe UI"), 12, Brushes.White, VisualTreeHelper.GetDpi(this).PixelsPerDip);

            // the middle of the curve is halfway between its two ends
            var middle = new Point((Start.X + End.X) / 2, (Start.Y + End.Y) / 2);
            var box = new Rect(middle.X - text.Width / 2 - 6, middle.Y - text.Height / 2 - 2,
                               text.Width + 12, text.Height + 4);

            drawingContext.DrawRoundedRectangle(Back, new Pen(Stroke, 1), box, 6, 6);
            drawingContext.DrawText(text, new Point(box.X + 6, box.Y + 2));
        }

        private static readonly Brush Back = new SolidColorBrush(Color.FromRgb(0x1A, 0x1D, 0x24));

        public Point Start { get => (Point)GetValue(StartProperty); set => SetValue(StartProperty, value); }
        public Point End { get => (Point)GetValue(EndProperty); set => SetValue(EndProperty, value); }

        protected override Geometry DefiningGeometry
        {
            get
            {
                double bend = Math.Max(50, Math.Abs(End.X - Start.X) / 2);
                var curve = new BezierSegment(new Point(Start.X + bend, Start.Y),
                    new Point(End.X - bend, End.Y), End, true);
                return new PathGeometry([new PathFigure(Start, [curve], false)]);
            }
        }
    }
}