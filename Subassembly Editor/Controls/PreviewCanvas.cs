using Subassembly_Editor.Options;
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

        // colours, sizes and grid spacing, from the settings window
        public static readonly DependencyProperty LookProperty = DependencyProperty.Register(
            nameof(Look), typeof(PreviewLook), typeof(PreviewCanvas),
            new FrameworkPropertyMetadata(new PreviewLook(), FrameworkPropertyMetadataOptions.AffectsRender));

        public PreviewLook? Look
        {
            get => (PreviewLook?)GetValue(LookProperty);
            set => SetValue(LookProperty, value);
        }

        public static readonly RoutedCommand FitCommand = new();

        public static readonly DependencyProperty MoveTargetCommandProperty = DependencyProperty.Register(
    nameof(MoveTargetCommand), typeof(ICommand), typeof(PreviewCanvas));

        public ICommand? MoveTargetCommand
        {
            get => (ICommand?)GetValue(MoveTargetCommandProperty);
            set => SetValue(MoveTargetCommandProperty, value);
        }

        public static readonly DependencyProperty EndTargetDragCommandProperty = DependencyProperty.Register(
            nameof(EndTargetDragCommand), typeof(ICommand), typeof(PreviewCanvas));

        public ICommand? EndTargetDragCommand
        {
            get => (ICommand?)GetValue(EndTargetDragCommandProperty);
            set => SetValue(EndTargetDragCommandProperty, value);
        }

        // the line being dragged
        private (string Target, bool IsVertical)? _grabbed;

        // the draggable line within 6 pixels of the mouse
        private (string Target, bool IsVertical)? LineAt(Point mouse)
        {
            var scene = Scene ?? PreviewScene.Empty;

            foreach (var guide in scene.Guides.Where(g => g.Target.Length > 0))
            {
                double gap = guide.IsVertical
                    ? mouse.X - ToScreen(guide.Position, 0).X
                    : mouse.Y - ToScreen(0, guide.Position).Y;
                if (Math.Abs(gap) <= 6) return (guide.Target, guide.IsVertical);
            }

            foreach (var surface in scene.Surfaces)
                if (Math.Abs(mouse.Y - ToScreen(0, surface.Y).Y) <= 6) return (surface.Target, false);

            return null;
        }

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
            var xs = scene.Points.Select(p => p.X).ToList();
            var ys = scene.Points.Select(p => p.Y).Concat(scene.Surfaces.Select(s => s.Y)).ToList();
            double smallest = 1;

            // no points yet: frame the origin and the targets
            if (scene.Points.Count == 0)
            {
                xs.AddRange(scene.Guides.Where(g => g.IsVertical).Select(g => g.Position).Append(0));
                ys.AddRange(scene.Guides.Where(g => !g.IsVertical).Select(g => g.Position).Append(0));
                smallest = 10;   // do not zoom right into an empty drawing
            }

            double left = xs.Min(), right = xs.Max();
            double bottom = ys.Min(), top = ys.Max();

            _center = new Point((left + right) / 2, (bottom + top) / 2);
            double margin = 40;
            double sx = Math.Max(ActualWidth - 2 * margin, 10) / Math.Max(right - left, smallest);
            double sy = Math.Max(ActualHeight - 2 * margin, 10) / Math.Max(top - bottom, smallest);
            _scale = Math.Min(sx, sy);   // same scale in X and Y: true shape
        }

        protected override void OnRender(DrawingContext dc)
        {
            var look = Look ?? new PreviewLook();
            var back = Paint(look.BackgroundColor);

            // a filled background also makes the whole area receive the mouse
            dc.DrawRectangle(back, null, new Rect(RenderSize));

            var scene = Scene ?? PreviewScene.Empty;
            if (!_userMoved) Fit(scene);
            DrawGrid(dc, look);
            DrawGuides(dc, scene, look);
            DrawSurfaces(dc, scene, look);   // under the links and points

            var grey = Paint("#5C6473");
            foreach (var link in scene.Links)
            {
                var pen = link.IsBuilt
                    ? new Pen(Paint(look.LinkColor), look.LinkWidth)
                    : new Pen(grey, 1.5) { DashStyle = DashStyles.Dash };
                var a = ToScreen(link.Start.X, link.Start.Y);
                var b = ToScreen(link.End.X, link.End.Y);
                dc.DrawLine(pen, a, b);

                if (link.Code.Length > 0 && (a - b).Length > 50)
                    Write(dc, link.Code, new Point((a.X + b.X) / 2, (a.Y + b.Y) / 2 + 4),
                          Paint(look.CodeColor), look.CodeSize);
            }

            foreach (var point in scene.Points)
            {
                var at = ToScreen(point.X, point.Y);
                var color = point.IsNew ? Paint("#FFD24A") : point.IsBuilt ? Paint(look.PointColor) : grey;
                dc.DrawEllipse(back, new Pen(color, 2), at, look.PointSize, look.PointSize);

                if (point.Name != "Origin")   // everybody knows where 0,0 is
                    Write(dc, point.Name, new Point(at.X, at.Y - look.PointSize - look.NameSize - 6),
                          color, look.NameSize);
            }
        }

        // a surface goes across the whole view: a dashed earth-coloured line with its name
        private void DrawSurfaces(DrawingContext dc, PreviewScene scene, PreviewLook look)
        {
            var color = Paint("#C08A52");
            var pen = new Pen(color, 1.8) { DashStyle = new DashStyle([6, 3], 0) };

            foreach (var surface in scene.Surfaces)
            {
                double y = ToScreen(0, surface.Y).Y;
                dc.DrawLine(pen, new Point(0, y), new Point(ActualWidth, y));
                Write(dc, surface.Name, new Point(ActualWidth - 50, y - look.CodeSize - 6), color, look.CodeSize);
            }
        }

        // minor lines, major lines, then the two axes on top
        private void DrawGrid(DrawingContext dc, PreviewLook look)
        {
            var min = ToWorld(new Point(0, ActualHeight));
            var max = ToWorld(new Point(ActualWidth, 0));

            // lines closer than 6 pixels only make noise
            if (look.MinorSpacing * _scale >= 6)
                DrawLines(dc, look.MinorSpacing, new Pen(Paint(look.MinorColor), 1), min, max);

            double major = look.MajorSpacing;
            while (major * _scale < 20) major *= 5;
            DrawLines(dc, major, new Pen(Paint(look.MajorColor), 1), min, max);

            var zero = ToScreen(0, 0);
            dc.DrawLine(new Pen(Paint(look.XAxisColor), 1.2), new Point(0, zero.Y), new Point(ActualWidth, zero.Y));
            dc.DrawLine(new Pen(Paint(look.YAxisColor), 1.2), new Point(zero.X, 0), new Point(zero.X, ActualHeight));
        }

        private void DrawLines(DrawingContext dc, double step, Pen pen, Point min, Point max)
        {
            for (double i = Math.Ceiling(min.X / step); i * step <= max.X; i++)
            {
                double x = ToScreen(i * step, 0).X;
                dc.DrawLine(pen, new Point(x, 0), new Point(x, ActualHeight));
            }
            for (double i = Math.Ceiling(min.Y / step); i * step <= max.Y; i++)
            {
                double y = ToScreen(0, i * step).Y;
                dc.DrawLine(pen, new Point(0, y), new Point(ActualWidth, y));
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
            var mouse = e.GetPosition(this);

            // left button on a line drags the line; anything else pans
            if (e.ChangedButton == MouseButton.Left && LineAt(mouse) is { } line)
            {
                _grabbed = line;
                _userMoved = true;   // the view must not refit while the value changes
                Cursor = line.IsVertical ? Cursors.SizeWE : Cursors.SizeNS;
            }
            else
            {
                _dragFrom = mouse;
                Cursor = Cursors.ScrollAll;   // same pan cursor as the node editor
            }

            CaptureMouse();
            e.Handled = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            var now = e.GetPosition(this);

            if (_grabbed is { } line)
            {
                // offset: only left/right; elevation and surface: only up/down
                var world = ToWorld(now);
                MoveTargetCommand?.Execute(new TargetDrag(line.Target, line.IsVertical ? world.X : world.Y));
                return;
            }

            if (_dragFrom is not { } from)
            {
                // only hovering: show which lines can be dragged
                if (LineAt(now) is { } over) Cursor = over.IsVertical ? Cursors.SizeWE : Cursors.SizeNS;
                else ClearValue(CursorProperty);
                return;
            }

            _center -= new Vector((now.X - from.X) / _scale, -(now.Y - from.Y) / _scale);
            _dragFrom = now;
            _userMoved = true;
            InvalidateVisual();
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            ReleaseMouseCapture();   // OnLostMouseCapture finishes the drag
        }

        protected override void OnLostMouseCapture(MouseEventArgs e)
        {
            if (_grabbed != null) EndTargetDragCommand?.Execute(null);
            _grabbed = null;
            _dragFrom = null;
            ClearValue(CursorProperty);
        }

        private void DrawGuides(DrawingContext dc, PreviewScene scene, PreviewLook look)
        {
            foreach (var guide in scene.Guides)
            {
                var brush = Paint(guide.Color);
                var pen = new Pen(brush, 1.2) { DashStyle = DashStyles.Dash };                

                if (guide.IsVertical)
                {
                    double x = ToScreen(guide.Position, 0).X;
                    dc.DrawLine(pen, new Point(x, 0), new Point(x, ActualHeight));
                    Write(dc, guide.Label, new Point(x, 44), brush, look.NameSize);
                }
                else
                {
                    double y = ToScreen(0, guide.Position).Y;
                    dc.DrawLine(pen, new Point(0, y), new Point(ActualWidth, y));
                    Write(dc, guide.Label, new Point(ActualWidth - 80, y - look.NameSize - 8), brush, look.NameSize);
                }
            }
        }
    }
}