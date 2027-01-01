using NodeGraph.Editor;
using NodeGraph.Nodes;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Xaml.Behaviors;
using NodeGraph.Controls;

namespace NodeGraph.Behaviors
{
    public class NodeEditorBoxSelect : Behavior<FrameworkElement>
    {
        public static readonly DependencyProperty HostProperty = DependencyProperty.Register(
            nameof(Host), typeof(NodeItemsControl), typeof(NodeEditorBoxSelect));

        public NodeItemsControl Host
        {
            get => (NodeItemsControl)GetValue(HostProperty);
            set => SetValue(HostProperty, value);
        }

        private Point? _start;
        private HashSet<NodeContainer> _kept = [];
        private List<GroupVm> _keptGroups = [];
        private NodeEditorViewModel? Vm => AssociatedObject.DataContext as NodeEditorViewModel;

        protected override void OnAttached()
        {
            AssociatedObject.MouseLeftButtonDown += OnDown;
            AssociatedObject.MouseMove += OnMove;
            AssociatedObject.MouseLeftButtonUp += OnUp;
            AssociatedObject.LostMouseCapture += OnLost;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.MouseLeftButtonDown -= OnDown;
            AssociatedObject.MouseMove -= OnMove;
            AssociatedObject.MouseLeftButtonUp -= OnUp;
            AssociatedObject.LostMouseCapture -= OnLost;
        }

        // only reached for empty space: nodes and boxes handle their own clicks
        private void OnDown(object sender, MouseButtonEventArgs e)
        {
            if (Vm is null) return;
            AssociatedObject.Focus();   // so Delete works after box selecting
            _start = e.GetPosition(AssociatedObject);
            _kept = Keyboard.Modifiers.HasFlag(ModifierKeys.Control)
                ? Host.Containers.Where(c => c.IsSelected).ToHashSet()
                : [];
            _keptGroups = Keyboard.Modifiers.HasFlag(ModifierKeys.Control) ? Vm.KeptGroups() : [];
            Update(_start.Value);
            Vm.IsBoxSelecting = true;
            AssociatedObject.CaptureMouse();
        }

        private void OnMove(object sender, MouseEventArgs e)
        {
            if (_start != null) Update(e.GetPosition(AssociatedObject));
        }

        private void Update(Point current)
        {
            var box = new Rect(_start!.Value, current);
            Vm!.SelectionBox = box;                 // screen coordinates, for drawing

            var toCanvas = Vm.ViewMatrix;
            toCanvas.Invert();
            var area = Rect.Transform(box, toCanvas);   // canvas coordinates, for hit testing

            foreach (var c in Host.Containers)
                c.SetCurrentValue(NodeContainer.IsSelectedProperty,
                    _kept.Contains(c) || c.DataContext is NodeVm { IsOffPage: false }
                        && area.IntersectsWith(new Rect(c.Location, c.RenderSize)));
            Vm.SelectGroups(area, _keptGroups);
        }

        private void OnUp(object sender, MouseButtonEventArgs e) => AssociatedObject.ReleaseMouseCapture();

        private void OnLost(object sender, MouseEventArgs e)
        {
            if (!Equals(e.OriginalSource, AssociatedObject) || Vm is null) return;
            _start = null;
            Vm.IsBoxSelecting = false;
        }
    }
}