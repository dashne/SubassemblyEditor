using Subassembly_Editor.Options;
using Subassembly_Editor.Preview;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Subassembly_Editor.Controls
{
    /// <summary>Draws a PreviewScene. Wheel = zoom, drag = pan, double-click = fit all.
    /// Targets: drag a line or a surface point. In surface edit mode: Ctrl+click = add a point, Delete = remove it.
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

        private static DependencyProperty Command(string name) =>
            DependencyProperty.Register(name, typeof(ICommand), typeof(PreviewCanvas));

        public static readonly DependencyProperty MoveTargetCommandProperty = Command(nameof(MoveTargetCommand));
        public static readonly DependencyProperty EndTargetDragCommandProperty = Command(nameof(EndTargetDragCommand));
        public static readonly DependencyProperty AddVertexCommandProperty = Command(nameof(AddVertexCommand));
        public static readonly DependencyProperty MoveVertexCommandProperty = Command(nameof(MoveVertexCommand));
        public static readonly DependencyProperty RemoveVertexCommandProperty = Command(nameof(RemoveVertexCommand));

        public ICommand? MoveTargetCommand
        {
            get => (ICommand?)GetValue(MoveTargetCommandProperty);
            set => SetValue(MoveTargetCommandProperty, value);
        }

        public ICommand? EndTargetDragCommand
        {
            get => (ICommand?)GetValue(EndTargetDragCommandProperty);
            set => SetValue(EndTargetDragCommandProperty, value);
        }

        public ICommand? AddVertexCommand
        {
            get => (ICommand?)GetValue(AddVertexCommandProperty);
            set => SetValue(AddVertexCommandProperty, value);
        }

        public ICommand? MoveVertexCommand
        {
            get => (ICommand?)GetValue(MoveVertexCommandProperty);
            set => SetValue(MoveVertexCommandProperty, value);
        }

        public ICommand? RemoveVertexCommand
        {
            get => (ICommand?)GetValue(RemoveVertexCommandProperty);
            set => SetValue(RemoveVertexCommandProperty, value);
        }

        public static readonly DependencyProperty EditSurfaceCommandProperty = Command(nameof(EditSurfaceCommand));
        public static readonly DependencyProperty FinishSurfaceEditCommandProperty = Command(nameof(FinishSurfaceEditCommand));
        public static readonly DependencyProperty EditingSurfaceProperty = DependencyProperty.Register(
            nameof(EditingSurface), typeof(string), typeof(PreviewCanvas),
            new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty PickCommandProperty = Command(nameof(PickCommand));
        public static readonly DependencyProperty FinishPickCommandProperty = Command(nameof(FinishPickCommand));

        public ICommand? PickCommand
        {
            get => (ICommand?)GetValue(PickCommandProperty);
            set => SetValue(PickCommandProperty, value);
        }

        public ICommand? FinishPickCommand
        {
            get => (ICommand?)GetValue(FinishPickCommandProperty);
            set => SetValue(FinishPickCommandProperty, value);
        }

        private PickMode Picking => Scene?.Pick ?? PickMode.None;

        public ICommand? EditSurfaceCommand
        {
            get => (ICommand?)GetValue(EditSurfaceCommandProperty);
            set => SetValue(EditSurfaceCommandProperty, value);
        }

        public ICommand? FinishSurfaceEditCommand
        {
            get => (ICommand?)GetValue(FinishSurfaceEditCommandProperty);
            set => SetValue(FinishSurfaceEditCommandProperty, value);
        }

        public string EditingSurface
        {
            get => (string?)GetValue(EditingSurfaceProperty) ?? "";
            set => SetValue(EditingSurfaceProperty, value);
        }

        private bool IsEditing => EditingSurface.Length > 0;

        // the view: which world point is in the middle, and how many pixels one unit is
        private Point _center;
        private double _scale = 50;
        private bool _userMoved;     // until you zoom or pan, the view follows the drawing
        private Point? _dragFrom;    // panning

        // dragging a target line or a surface point
        private (string Target, bool IsVertical, bool IsSurface, double Position)? _line;
        private (string Target, Guid Id)? _point;
        private (string Target, Guid Id)? _selected;
        private double _grabShift;   // from the mouse to the line's value
        private Point _downAt;
        private bool _moved;         // a click without moving changes nothing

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
            var vertices = scene.Surfaces.SelectMany(s => s.Vertices).ToList();
            var xs = scene.Points.Select(p => p.X).Concat(vertices.Select(v => v.X)).ToList();
            var ys = scene.Points.Select(p => p.Y).Concat(vertices.Select(v => v.Y))
                                 .Concat(scene.Surfaces.Select(s => s.Y)).ToList();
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

        // the surface on the screen; the ends continue with their slope, as the run does
        private List<Point> ProfileOf(PreviewSurface surface)
        {
            if (surface.Vertices.Count < 2)
            {
                double y = ToScreen(0, surface.Y).Y;
                return [new Point(0, y), new Point(ActualWidth, y)];
            }

            var points = surface.Vertices.Select(v => ToScreen(v.X, v.Y)).ToList();
            if (points[0].X > 0) points.Insert(0, Extend(points[0], points[1], 0));
            if (points[^1].X < ActualWidth) points.Add(Extend(points[^1], points[^2], ActualWidth));
            return points;
        }

        private static Point Extend(Point end, Point next, double x) =>
            Math.Abs(next.X - end.X) < 1e-6 ? end
            : new Point(x, end.Y + (end.Y - next.Y) / (end.X - next.X) * (x - end.X));

        private static double Distance(Point p, Point a, Point b)
        {
            var ab = b - a;
            double t = ab.LengthSquared == 0 ? 0 : Math.Clamp(Vector.Multiply(p - a, ab) / ab.LengthSquared, 0, 1);
            return (p - (a + ab * t)).Length;
        }

        // the point of the edited surface under the mouse
        private (string Target, Guid Id)? PointAt(Point mouse)
        {
            foreach (var surface in (Scene ?? PreviewScene.Empty).Surfaces.Where(s => s.Target == EditingSurface))
                foreach (var v in surface.Vertices)
                    if ((ToScreen(v.X, v.Y) - mouse).Length <= 8) return (surface.Target, v.Id);
            return null;
        }

        private PreviewSurface? SurfaceAt(Point mouse)
        {
            foreach (var surface in (Scene ?? PreviewScene.Empty).Surfaces)
            {
                var points = ProfileOf(surface);
                for (int i = 1; i < points.Count; i++)
                    if (Distance(mouse, points[i - 1], points[i]) <= 6) return surface;
            }
            return null;
        }

        private void ShowMenu(Point mouse)
        {
            var menu = new ContextMenu { PlacementTarget = this, Placement = PlacementMode.MousePoint };
            menu.SetResourceReference(StyleProperty, "DarkMenu");   // the look is in FlatControls.xaml

            if (IsEditing)
                menu.Items.Add(new MenuItem { Header = "Finish editing", Command = FinishSurfaceEditCommand });
            else if (SurfaceAt(mouse) is { } surface)
                menu.Items.Add(new MenuItem
                {
                    Header = $"Edit surface {surface.Name}",
                    Command = EditSurfaceCommand,
                    CommandParameter = surface.Target
                });

            if (menu.Items.Count > 0) menu.IsOpen = true;
        }

        // the link within 6 pixels of the mouse ("" = none)
        private string LinkAt(Point mouse) => (Scene ?? PreviewScene.Empty).Links
            .Select(l => (l.Name, Gap: Distance(mouse, ToScreen(l.Start.X, l.Start.Y), ToScreen(l.End.X, l.End.Y))))
            .Where(x => x.Gap <= 6).OrderBy(x => x.Gap).Select(x => x.Name).FirstOrDefault() ?? "";

        // shapes: a solid, see-through fill in the colour of the code; an inner loop makes a hole
        private void DrawShapes(DrawingContext dc, PreviewScene scene, PreviewLook look)
        {
            foreach (var shape in scene.Shapes)
            {
                var area = new StreamGeometry { FillRule = FillRule.EvenOdd };
                using (var draw = area.Open())
                    foreach (var loop in shape.Loops)
                    {
                        draw.BeginFigure(ToScreen(loop[0].X, loop[0].Y), isFilled: true, isClosed: true);
                        draw.PolyLineTo([.. loop.Skip(1).Select(p => ToScreen(p.X, p.Y))], isStroked: false, isSmoothJoin: false);
                    }

                dc.PushOpacity(shape.IsBuilt ? look.HatchOpacity : look.HatchOpacity / 3);
                dc.DrawGeometry(Paint(look.HatchColor(shape.Code)), null, area);
                dc.Pop();

                // the name above the code, both in the middle of the shape
                string name = look.ShowShapeNames ? shape.Name : "";
                string code = look.ShowShapeCodes ? shape.Code : "";
                double height = (name.Length > 0 ? look.NameSize * 1.35 : 0) + (code.Length > 0 ? look.CodeSize : 0);

                var middle = area.Bounds;
                var top = new Point(middle.X + middle.Width / 2, middle.Y + middle.Height / 2 - height / 2);
                if (name.Length > 0)
                {
                    Write(dc, name, top, Paint(look.PointColor), look.NameSize);
                    top.Y += look.NameSize * 1.35;
                }
                if (code.Length > 0) Write(dc, code, top, Paint(look.PointColor), look.CodeSize);
            }
        }

        // the draggable line within 6 pixels of the mouse
        private (string Target, bool IsVertical, bool IsSurface, double Position)? LineAt(Point mouse)
        {
            var scene = Scene ?? PreviewScene.Empty;

            foreach (var guide in scene.Guides.Where(g => g.Target.Length > 0))
            {
                double gap = guide.IsVertical
                    ? mouse.X - ToScreen(guide.Position, 0).X
                    : mouse.Y - ToScreen(0, guide.Position).Y;
                if (Math.Abs(gap) <= 6) return (guide.Target, guide.IsVertical, false, guide.Position);
            }

            foreach (var surface in scene.Surfaces)
            {
                var points = ProfileOf(surface);
                for (int i = 1; i < points.Count; i++)
                    if (Distance(mouse, points[i - 1], points[i]) <= 6)
                        return (surface.Target, false, true, surface.Y);
            }
            return null;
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
            DrawShapes(dc, scene, look);

            var grey = Paint("#5C6473");
            foreach (var link in scene.Links)
            {
                var linkColor = Paint(link.IsAuxiliary ? look.AuxLinkColor : look.LinkColor);
                double width = link.IsAuxiliary ? look.AuxLinkWidth : look.LinkWidth;
                var pen = link.IsBuilt
                    ? new Pen(linkColor, width)
                    : new Pen(grey, 1.5) { DashStyle = DashStyles.Dash };
                // longer gaps than DashStyles.Dash (the numbers are times the line width)
                if (link.IsAuxiliary && link.IsBuilt) pen.DashStyle = new DashStyle([4, 4], 0);
                var a = ToScreen(link.Start.X, link.Start.Y);
                var b = ToScreen(link.End.X, link.End.Y);
                if (link.IsChosen) pen = new Pen(Paint("#FFD24A"), width + 2);
                dc.DrawLine(pen, a, b);

                // the name goes above the line, the code below it, both turned like the line
                var middle = new Point((a.X + b.X) / 2, (a.Y + b.Y) / 2);
                double angle = Math.Atan2(b.Y - a.Y, b.X - a.X) * 180 / Math.PI;
                if (angle > 90) angle -= 180;          // never upside down
                else if (angle <= -90) angle += 180;

                dc.PushTransform(new RotateTransform(angle, middle.X, middle.Y));
                if (look.ShowLinkNames && link.Label.Length > 0 && (a - b).Length > 20)
                    Write(dc, link.Label, new Point(middle.X, middle.Y - look.NameSize * 1.35 - 3),
                          link.IsBuilt ? linkColor : grey, look.NameSize);

                if (look.ShowLinkCodes && link.Code.Length > 0 && (a - b).Length > 50)
                    Write(dc, link.Code, new Point(middle.X, middle.Y + 3), Paint(look.CodeColor), look.CodeSize);
                dc.Pop();
            }

            foreach (var point in scene.Points)
            {
                var at = ToScreen(point.X, point.Y);
                var color = point.IsNew ? Paint("#FFD24A")
                          : point.IsBuilt ? Paint(point.IsAuxiliary ? look.AuxPointColor : look.PointColor)
                          : grey;
                double size = point.IsAuxiliary ? look.AuxPointSize : look.PointSize;
                dc.DrawEllipse(color, new Pen(color, 2), at, size, size);

                if (look.ShowPointNames && point.Name != "Origin")   // everybody knows where 0,0 is
                    Write(dc, point.Name, new Point(at.X, at.Y - size - look.NameSize - 6),
                          color, look.NameSize);
                if (look.ShowPointCodes && point.Code.Length > 0)   // under the point
                    Write(dc, point.Code, new Point(at.X, at.Y + size + 2), Paint(look.CodeColor), look.CodeSize);
            }
        }

        // a surface goes across the whole view: a dashed earth-coloured line with its points and name
        private void DrawSurfaces(DrawingContext dc, PreviewScene scene, PreviewLook look)
        {
            var color = Paint("#C08A52");
            var pen = new Pen(color, 1.8) { DashStyle = new DashStyle([6, 3], 0) };

            foreach (var surface in scene.Surfaces)
            {
                var points = ProfileOf(surface);
                for (int i = 1; i < points.Count; i++)
                    dc.DrawLine(pen, points[i - 1], points[i]);

                // points are shown only for the surface being edited
                foreach (var v in surface.Vertices.Where(_ => surface.Target == EditingSurface))
                {
                    bool chosen = _selected == (surface.Target, v.Id);
                    double size = chosen ? 6 : 4.5;
                    dc.DrawEllipse(chosen ? Brushes.White : color, new Pen(Brushes.White, 1.5), ToScreen(v.X, v.Y), size, size);
                }

                var label = surface.Vertices.Count < 2
                    ? new Point(ActualWidth - 50, points[0].Y)
                    : ToScreen(surface.Vertices[^1].X, surface.Vertices[^1].Y) + new Vector(40, 0);
                Write(dc, surface.Name, new Point(label.X, label.Y - look.CodeSize - 8), color, look.CodeSize);
            }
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

        // minor lines, major lines, then the two axes on top
        private void DrawGrid(DrawingContext dc, PreviewLook look)
        {
            var min = ToWorld(new Point(0, ActualHeight));
            var max = ToWorld(new Point(ActualWidth, 0));

            // lines closer than 6 pixels only make noise
            if (look.ShowGrid && look.MinorSpacing * _scale >= 6)
                DrawLines(dc, look.MinorSpacing, new Pen(Paint(look.MinorColor), 1), min, max);

            double major = look.MajorSpacing;
            while (major * _scale < 20) major *= 5;
            if (look.ShowGrid) DrawLines(dc, major, new Pen(Paint(look.MajorColor), 1), min, max);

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
            Focus();   // for the Delete key
            bool left = e.ChangedButton == MouseButton.Left;
            var mouse = e.GetPosition(this);
            bool ctrl = Keyboard.Modifiers.HasFlag(ModifierKeys.Control);
            // in edit mode a fast second click on a point, or with Ctrl, is editing, not "fit all"
            bool editClick = IsEditing && left && (ctrl || PointAt(mouse) != null);
            if (e.ClickCount == 2 && !editClick && Picking == PickMode.None) { FitAll(); return; }

            var world = ToWorld(mouse);
            _downAt = mouse;
            _moved = false;
            _selected = null;

            if (editClick)
            {
                _userMoved = true;   // the view must not refit while values change
                if (PointAt(mouse) is { } point) _point = _selected = point;
                else
                {
                    var id = Guid.NewGuid();
                    _point = _selected = (EditingSurface, id);
                    AddVertexCommand?.Execute(new SurfaceEdit(EditingSurface, id, world.X, world.Y));
                }
                Cursor = Cursors.SizeAll;
            }
            else if (left && Picking == PickMode.None && LineAt(mouse) is { } line)
            {
                _userMoved = true;
                _line = line;
                _grabShift = line.Position - (line.IsVertical ? world.X : world.Y);
                Cursor = line.IsVertical ? Cursors.SizeWE : Cursors.SizeNS;
            }
            else
            {
                _dragFrom = mouse;
                Cursor = Cursors.ScrollAll;   // same pan cursor as the node editor
            }

            CaptureMouse();
            InvalidateVisual();
            e.Handled = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            var now = e.GetPosition(this);

            if (_line != null || _point != null)
            {
                if (!_moved && (now - _downAt).Length < 3) return;
                _moved = true;
                var world = ToWorld(now);

                if (_point is { } point)
                    MoveVertexCommand?.Execute(new SurfaceEdit(point.Target, point.Id, world.X, world.Y));
                else if (_line is { } line)   // offset: left/right; elevation and surface: up/down
                    MoveTargetCommand?.Execute(new TargetDrag(line.Target, (line.IsVertical ? world.X : world.Y) + _grabShift));
                return;
            }

            if (_dragFrom is not { } from)
            {
                // only hovering: show what can be done here
                if (Picking == PickMode.Area) Cursor = Cursors.Cross;
                else if (Picking == PickMode.Links)
                {
                    if (LinkAt(now).Length > 0) Cursor = Cursors.Hand;
                    else ClearValue(CursorProperty);
                }
                else if (IsEditing)
                {
                    if (PointAt(now) != null) Cursor = Cursors.SizeAll;
                    else if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control)) Cursor = Cursors.Cross;
                    else ClearValue(CursorProperty);
                }
                else if (LineAt(now) is { } over) Cursor = over.IsVertical ? Cursors.SizeWE : Cursors.SizeNS;
                else ClearValue(CursorProperty);
                return;
            }

            if (Picking != PickMode.None && (now - _downAt).Length < 3) return;   // still a click, not a pan

            _center -= new Vector((now.X - from.X) / _scale, -(now.Y - from.Y) / _scale);
            _dragFrom = now;
            _userMoved = true;
            InvalidateVisual();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (IsEditing && (e.Key == Key.Delete || e.Key == Key.Back) && _selected is { } point && _point == null)
            {
                _selected = null;
                RemoveVertexCommand?.Execute(new SurfaceEdit(point.Target, point.Id));
                e.Handled = true;   // or the node editor deletes the selected nodes
                return;
            }
            if (Picking != PickMode.None && e.Key == Key.Escape)
            {
                FinishPickCommand?.Execute(null);
                e.Handled = true;
                return;
            }
            base.OnKeyDown(e);
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            var mouse = e.GetPosition(this);
            bool rightClick = e.ChangedButton == MouseButton.Right && (mouse - _downAt).Length < 3;

            ReleaseMouseCapture();   // OnLostMouseCapture finishes the drag

            // a click (not a pan) while picking
            if (e.ChangedButton == MouseButton.Left && Picking != PickMode.None && (mouse - _downAt).Length < 3)
            {
                var world = ToWorld(mouse);
                PickCommand?.Execute(new PreviewPick(world.X, world.Y, LinkAt(mouse)));
            }
            if (rightClick) ShowMenu(mouse);   // a right drag still pans
            e.Handled = true;
        }

        protected override void OnLostMouseCapture(MouseEventArgs e)
        {
            if (_line != null || _point != null) EndTargetDragCommand?.Execute(null);
            _line = null;
            _point = null;
            _dragFrom = null;
            ClearValue(CursorProperty);
        }
    }
}