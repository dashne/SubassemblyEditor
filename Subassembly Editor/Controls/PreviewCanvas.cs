using Subassembly_Editor.Preview;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Subassembly_Editor.Controls
{
    /// <summary>Draws a PreviewScene. Wheel = zoom, drag = pan, double-click = fit all.
    /// It draws itself (no child controls), so it stays fast with many points.</summary>
    public class PreviewCanvas : FrameworkElement
    {
        public static readonly DependencyProperty SceneProperty = DependencyProperty.Register(
            nameof(Scene), typeof(PreviewScene), typeof(PreviewCanvas),
            new FrameworkPropertyMetadata(PreviewScene.Empty, FrameworkPropertyMetadataOptions.AffectsRender));

        public PreviewScene? Scene
        {
            get => (PreviewScene?)GetValue(SceneProperty);
            set => SetValue(SceneProperty, value);
        }

        public static readonly RoutedCommand FitCommand = new();

        // the view: which world point is in the middle, and how many pixels one unit is
        private Point _center;
        private double _scale = 50;
        private bool _userMoved;     // until you zoom or pan, the view follows the drawing
        private Point? _dragFrom;

        public PreviewCanvas()
        {
            ClipToBounds = true;
            Focusable = true;
            CommandBindings.Add(new CommandBinding(FitCommand, (_, _) => FitAll()));
        }

        private void FitAll()
        {
            _userMoved = false;
            InvalidateVisual();
        }

        // world (Y up) to screen (Y down)
        private Point ToScreen(double x, double y) =>
            new(ActualWidth / 2 + (x - _center.X) * _scale, ActualHeight / 2 - (y - _center.Y) * _scale);

        private Point ToWorld(Point screen) =>
            new(_center.X + (screen.X - ActualWidth / 2) / _scale, _center.Y - (screen.Y - ActualHeight / 2) / _scale);

        private void Fit(PreviewScene scene)
        {
            if (scene.Points.Count == 0) { _center = default; _scale = 50; return; }

            double left = scene.Points.Min(p => p.X), right = scene.Points.Max(p => p.X);
            double bottom = scene.Points.Min(p => p.Y), top = scene.Points.Max(p => p.Y);

            _center = new Point((left + right) / 2, (bottom + top) / 2);
            double margin = 40;
            double sx = Math.Max(ActualWidth - 2 * margin, 10) / Math.Max(right - left, 1);
            double sy = Math.Max(ActualHeight - 2 * margin, 10) / Math.Max(top - bottom, 1);
            _scale = Math.Min(sx, sy);   // same scale in X and Y: true shape
        }

        protected override void OnRender(DrawingContext dc)
        {
            // a filled background also makes the whole area receive the mouse
            dc.DrawRectangle(Paint("#14171D"), null, new Rect(RenderSize));

            var scene = Scene ?? PreviewScene.Empty;
            if (!_userMoved) Fit(scene);
            DrawGrid(dc);

            var grey = Paint("#5C6473");
            foreach (var link in scene.Links)
            {
                var pen = link.IsBuilt ? new Pen(Paint("#2DD4A7"), 2.5) : new Pen(grey, 1.5) { DashStyle = DashStyles.Dash };
                var a = ToScreen(link.Start.X, link.Start.Y);
                var b = ToScreen(link.End.X, link.End.Y);
                dc.DrawLine(pen, a, b);

                if (link.Code.Length > 0 && (a - b).Length > 50)
                    Write(dc, link.Code, new Point((a.X + b.X) / 2, (a.Y + b.Y) / 2 + 4), Paint("#6B7385"), 11);
            }

            foreach (var point in scene.Points)
            {
                var at = ToScreen(point.X, point.Y);
                var color = point.IsNew ? Paint("#FFD24A") : point.IsBuilt ? Brushes.White : grey;
                dc.DrawEllipse(Paint("#14171D"), new Pen(color, 2), at, 4.5, 4.5);
                Write(dc, point.Name, new Point(at.X, at.Y - 22), color, 12);
            }
        }

        // a line every 1, 2, 5, 10... units, never closer than 25 pixels
        private void DrawGrid(DrawingContext dc)
        {
            double step = Math.Pow(10, Math.Floor(Math.Log10(25 / _scale)));
            if (step * _scale < 25) step *= 2;
            if (step * _scale < 25) step *= 2.5;
            if (step * _scale < 25) step *= 2;

            var thin = new Pen(Paint("#20242E"), 1);
            var axis = new Pen(Paint("#3A4252"), 1);
            var min = ToWorld(new Point(0, ActualHeight));
            var max = ToWorld(new Point(ActualWidth, 0));

            for (double i = Math.Ceiling(min.X / step); i * step <= max.X; i++)
            {
                double x = ToScreen(i * step, 0).X;
                dc.DrawLine(i == 0 ? axis : thin, new Point(x, 0), new Point(x, ActualHeight));
            }
            for (double i = Math.Ceiling(min.Y / step); i * step <= max.Y; i++)
            {
                double y = ToScreen(0, i * step).Y;
                dc.DrawLine(i == 0 ? axis : thin, new Point(0, y), new Point(ActualWidth, y));
            }
        }

        // text centred on 'top'
        private void Write(DrawingContext dc, string text, Point top, Brush color, double size)
        {
            var formatted = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                new Typeface("Segoe UI"), size, color, VisualTreeHelper.GetDpi(this).PixelsPerDip);
            dc.DrawText(formatted, new Point(top.X - formatted.Width / 2, top.Y));
        }

        private static SolidColorBrush Paint(string color)
        {
            var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
            brush.Freeze();
            return brush;
        }

        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            // the world point under the mouse stays under the mouse
            var mouse = e.GetPosition(this);
            var before = ToWorld(mouse);
            _scale = Math.Clamp(_scale * (e.Delta > 0 ? 1.2 : 1 / 1.2), 0.5, 5000);
            var after = ToWorld(mouse);
            _center += before - after;

            _userMoved = true;
            InvalidateVisual();
            e.Handled = true;
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2) { FitAll(); return; }
            _dragFrom = e.GetPosition(this);
            CaptureMouse();
            e.Handled = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_dragFrom is not { } from) return;

            var now = e.GetPosition(this);
            _center -= new Vector((now.X - from.X) / _scale, -(now.Y - from.Y) / _scale);
            _dragFrom = now;
            _userMoved = true;
            InvalidateVisual();
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            _dragFrom = null;
            ReleaseMouseCapture();
        }

        protected override void OnLostMouseCapture(MouseEventArgs e) => _dragFrom = null;
    }
}