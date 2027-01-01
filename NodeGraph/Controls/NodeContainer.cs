using NodeGraph.Nodes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace NodeGraph.Controls
{
    public class NodeContainer : ContentControl
    {
        public Point Location
        {
            get => (Point)GetValue(LocationProperty);
            set => SetValue(LocationProperty, value);
        }

        public static readonly DependencyProperty LocationProperty =
            DependencyProperty.Register(nameof(Location), typeof(Point), typeof(NodeContainer),
                new FrameworkPropertyMetadata(default(Point),
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    (d, e) => ((NodeContainer)d).Move((Point)e.NewValue)));

        public bool IsSelected
        {
            get => (bool)GetValue(IsSelectedProperty);
            set => SetValue(IsSelectedProperty, value);
        }

        public static readonly DependencyProperty IsSelectedProperty =
            DependencyProperty.Register(nameof(IsSelected), typeof(bool), typeof(NodeContainer),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        private readonly TranslateTransform _position = new();

        private Point? _last;
        private Point _start;
        private bool _moved;

        public NodeContainer() => RenderTransform = _position;

        // the frame of a group needs to know how big its nodes are
        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            (DataContext as NodeVm)?.ReportSize(sizeInfo.NewSize);
        }

        private NodeItemsControl Owner => (NodeItemsControl)ItemsControl.ItemsControlFromItemContainer(this);


        private void Move(Point pos)
        {
            _position.X = pos.X;
            _position.Y = pos.Y;
        }

        // Position in canvas coordinates, so pan and zoom are already handled
        private Point MouseOnCanvas(MouseEventArgs e) => e.GetPosition((IInputElement)VisualTreeHelper.GetParent(this));

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            Focus();   // keys now go to the editor
            e.Handled = true;
            if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            {
                SetCurrentValue(IsSelectedProperty, !IsSelected);
                if (!IsSelected) return;
            }
            else if (!IsSelected)
            {
                Owner.SelectOnly(this);
            }

            _start = MouseOnCanvas(e);
            _last = _start;
            _moved = false;
            CaptureMouse();

        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_last is not { } last) return;
            var pos = MouseOnCanvas(e);
            if (pos == last) return;

            Owner.MoveSelected(pos - last);
            _last = pos;
            _moved = true;
            Owner.DraggingCommand?.Execute(new Rect(Location, RenderSize));   // light the wire under me
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            // A plain click (no drag) on a selected group keeps only this node
            if (_last != null && !_moved && !Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            {
                Owner.SelectOnly(this);
                Owner.ClickedCommand?.Execute(DataContext);   // the debugger jumps to it
            }

            ReleaseMouseCapture();
        }

        // the drag is finished: report the total distance one time
        protected override void OnLostMouseCapture(MouseEventArgs e)
        {
            if (_last is { } end && _moved)
                Owner.MovedCommand?.Execute(end - _start);

            _last = null;
            _moved = false;
        }

    }
}