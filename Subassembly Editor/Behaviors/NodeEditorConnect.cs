using Microsoft.Xaml.Behaviors;
using Subassembly_Editor.Controls;
using Subassembly_Editor.Nodes.Vm;
using Subassembly_Editor.Vm;
using System.Windows;
using System.Windows.Input;

namespace Subassembly_Editor.Behaviors
{
    public class NodeEditorConnect : Behavior<FrameworkElement>
    {
        private NodeEditorViewModel? Vm => AssociatedObject.DataContext as NodeEditorViewModel;

        protected override void OnAttached()
        {
            AssociatedObject.PreviewMouseLeftButtonDown += OnDown;
            AssociatedObject.MouseMove += OnMove;
            AssociatedObject.MouseLeftButtonUp += OnUp;
            AssociatedObject.LostMouseCapture += OnLost;
            AssociatedObject.PreviewMouseRightButtonDown += OnRightDown;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.PreviewMouseLeftButtonDown -= OnDown;
            AssociatedObject.MouseMove -= OnMove;
            AssociatedObject.MouseLeftButtonUp -= OnUp;
            AssociatedObject.LostMouseCapture -= OnLost;
            AssociatedObject.PreviewMouseRightButtonDown -= OnRightDown;
        }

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

            if (Vm is null || e.OriginalSource is not FrameworkElement { Tag: "FlowOut" or "FlowNo", DataContext: NodeVm node } circle) return;
            Vm.PendingEnd = ToCanvas(e);
            Vm.PendingIsNo = (string)circle.Tag == "FlowNo";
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

            if (source is FrameworkElement { Tag: "FlowIn" or "FlowOut" or "FlowNo", DataContext: NodeVm node } circle)
                Vm!.Highlight(pin, node, (string)circle.Tag);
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
            var isNo = Vm.PendingIsNo;
            if (hit is FrameworkElement { Tag: "FlowIn", DataContext: NodeVm to }) ChangeWires(() => Vm.Connect(from, to, isNo));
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
            Vm.MenuPoint = ToCanvas(e);
            if (e.OriginalSource is System.Windows.Shapes.Rectangle) AssociatedObject.Focus();
            // data pin: field dot or output ring
            if (e.OriginalSource is DependencyObject source && PinAnchor.GetPin(source) is { } pin)
            {
                ChangeWires(() => Vm.DisconnectData(pin));
                e.Handled = true;
                return;
            }

            // flow circle
            if (e.OriginalSource is FrameworkElement { DataContext: NodeVm node, Tag: "FlowIn" or "FlowOut" or "FlowNo" } circle)
            {
                var tag = (string)circle.Tag;
                ChangeWires(() => Vm.Disconnect(node, tag != "FlowIn", tag == "FlowNo"));
                e.Handled = true;
            }
        }
        private void ChangeWires(Action change)
        {
            AssociatedObject.Focus();   // so Ctrl+Z works right after
            Vm!.RecordWires(change);
        }
    }
}