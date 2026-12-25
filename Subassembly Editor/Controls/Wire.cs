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