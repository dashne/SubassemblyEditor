using NodeGraph.Nodes;
using NodeGraph.Controls;
using NodeGraph.Editor;
using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace NodeGraph.Behaviors
{
    public class NodeEditorConnect : Behavior<FrameworkElement>
    {
        private NodeEditorViewModel? Vm => AssociatedObject.DataContext as NodeEditorViewModel;
        private bool _wireClick;   // the right click removed a wire: no menu

        protected override void OnAttached()
        {
            AssociatedObject.PreviewMouseLeftButtonDown += OnDown;
            AssociatedObject.MouseMove += OnMove;
            AssociatedObject.MouseLeftButtonUp += OnUp;
            AssociatedObject.LostMouseCapture += OnLost;
            AssociatedObject.PreviewMouseRightButtonDown += OnRightDown;
            AssociatedObject.PreviewMouseRightButtonUp += OnRightUp;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.PreviewMouseLeftButtonDown -= OnDown;
            AssociatedObject.MouseMove -= OnMove;
            AssociatedObject.MouseLeftButtonUp -= OnUp;
            AssociatedObject.LostMouseCapture -= OnLost;
            AssociatedObject.PreviewMouseRightButtonDown -= OnRightDown;
            AssociatedObject.PreviewMouseRightButtonUp -= OnRightUp;
        }

        // the node of a flow circle, and which of its outputs it is
        private static (NodeVm Node, int Output)? FlowEnd(FrameworkElement circle) => circle.DataContext switch
        {
            FlowOutputVm row => (row.Node, row.Index),
            NodeVm node => (node, 0),
            _ => null
        };

        // screen position -> canvas position (removes pan and zoom)
        private Point ToCanvas(MouseEventArgs e)
        {
            var m = Vm!.ViewMatrix;
            m.Invert();
            return m.Transform(e.GetPosition(AssociatedObject));
        }

        private void OnDown(object sender, MouseButtonEventArgs e)
        {
            // data wire: starts on an output pin
            if (Vm != null && e.OriginalSource is DependencyObject source
                && PinAnchor.GetPin(source) is { IsOutput: true } pin)
            {
                Vm.PendingEnd = ToCanvas(e);
                Vm.PendingPin = pin;
                AssociatedObject.CaptureMouse();
                e.Handled = true;
                return;
            }

            if (Vm is null || e.OriginalSource is not FrameworkElement { Tag: "FlowOut" } circle
                || FlowEnd(circle) is not var (node, output)) return;
            Vm.PendingEnd = ToCanvas(e);
            Vm.PendingOutput = output;
            Vm.PendingFrom = node;
            AssociatedObject.CaptureMouse();
            e.Handled = true;   // don't drag the node
        }

        private void OnMove(object sender, MouseEventArgs e)
        {
            if (Vm != null) Vm.MousePoint = ToCanvas(e);
            if (Vm is { IsWiring: false, IsDataWiring: false }) Hover(e.OriginalSource);
            if (Vm is { IsWiring: true } or { IsDataWiring: true }) Vm.PendingEnd = ToCanvas(e);
        }

        private void Hover(object source)
        {
            var pin = source is DependencyObject d ? PinAnchor.GetPin(d) : null;

            if (source is FrameworkElement { Tag: "FlowIn" or "FlowOut" } circle && FlowEnd(circle) is var (node, output))
                Vm!.Highlight(pin, node, (string)circle.Tag, output);
            else
                Vm!.Highlight(pin);
        }

        private void OnUp(object sender, MouseButtonEventArgs e)
        {
            if (Vm is null || (!Vm.IsWiring && !Vm.IsDataWiring)) return;
            var hit = AssociatedObject.InputHitTest(e.GetPosition(AssociatedObject));

            if (Vm.PendingPin is { } output)
            {
                if (hit is DependencyObject target && PinAnchor.GetPin(target) is { } input)
                    ChangeWires(() => Vm.ConnectData(output, input));
                AssociatedObject.ReleaseMouseCapture();
                return;
            }

            if (Vm.PendingFrom is not { } from) return;
            var port = Vm.PendingOutput;
            if (hit is FrameworkElement { Tag: "FlowIn", DataContext: NodeVm to }) ChangeWires(() => Vm.Connect(from, to, port));
            AssociatedObject.ReleaseMouseCapture();
        }

        private void OnLost(object sender, MouseEventArgs e)
        {
            if (Equals(e.OriginalSource, AssociatedObject) && Vm != null)
            {
                Vm.PendingFrom = null;
                Vm.PendingPin = null;
            }
        }

        private void OnRightDown(object sender, MouseButtonEventArgs e)
        {
            if (Vm is null) return;
            _wireClick = false;
            Vm.MenuPoint = ToCanvas(e);
            Vm.RefreshPaste();
            if (e.OriginalSource is System.Windows.Shapes.Rectangle) AssociatedObject.Focus();
            // data pin: field dot or output ring
            if (e.OriginalSource is DependencyObject source && PinAnchor.GetPin(source) is { } pin)
            {
                ChangeWires(() => Vm.DisconnectData(pin));
                _wireClick = true;
                e.Handled = true;
                return;
            }

            // flow circle
            if (e.OriginalSource is FrameworkElement { Tag: "FlowIn" or "FlowOut" } circle
                && FlowEnd(circle) is var (node, output))
            {
                var tag = (string)circle.Tag;
                ChangeWires(() => Vm.Disconnect(node, tag != "FlowIn", output));
                _wireClick = true;
                e.Handled = true;
                return;
            }

            SelectForMenu(e.OriginalSource as DependencyObject);
        }

        // the menu opens on button up, so a handled "up" stops it
        private void OnRightUp(object sender, MouseButtonEventArgs e)
        {
            if (_wireClick) e.Handled = true;
            _wireClick = false;
        }

        // right click on a node outside the selection selects only that node
        private static void SelectForMenu(DependencyObject? source)
        {
            while (source != null && source is not NodeContainer)
            {
                if (source is TextBoxBase) return;   // a text box has its own menu
                source = source is Visual
                    ? VisualTreeHelper.GetParent(source)
                    : LogicalTreeHelper.GetParent(source);
            }

            if (source is not NodeContainer container) return;
            if (!container.IsSelected)
                ((NodeItemsControl)ItemsControl.ItemsControlFromItemContainer(container)).SelectOnly(container);
            container.Focus();
        }
        private void ChangeWires(Action change)
        {
            AssociatedObject.Focus();   // so Ctrl+Z works right after
            Vm!.RecordWires(change);
        }
    }
}