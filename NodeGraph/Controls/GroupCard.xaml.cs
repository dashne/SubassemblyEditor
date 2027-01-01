using NodeGraph.Nodes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace NodeGraph.Controls
{
    public partial class GroupCard : UserControl
    {
        private Point? _last;
        private Point _start;
        private bool _moved;

        public GroupCard() => InitializeComponent();

        private GroupVm? Group => DataContext as GroupVm;

        // the canvas does not move with the group, so measure the mouse on it
        private Point MouseOnCanvas(MouseEventArgs e)
        {
            DependencyObject? parent = this;
            while (parent is not null and not Canvas) parent = VisualTreeHelper.GetParent(parent);
            return e.GetPosition(parent as IInputElement ?? this);
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            if (Group is not { } group) return;
            Focus();   // keys now go to the editor
            e.Handled = true;

            if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            {
                group.Select(add: true);
                if (!group.IsSelected) return;
            }
            else if (!group.IsSelected)
            {
                group.Select(add: false);
            }

            _start = MouseOnCanvas(e);
            _last = _start;
            _moved = false;
            CaptureMouse();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_last is not { } last || Group is not { } group) return;
            var position = MouseOnCanvas(e);
            if (position == last) return;

            group.Drag(position - last);
            _last = position;
            _moved = true;
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            // a plain click on an already selected group keeps only this group
            if (_last != null && !_moved && !Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
                Group?.Select(add: false);
            ReleaseMouseCapture();
        }

        // the drag is finished: one undo step
        protected override void OnLostMouseCapture(MouseEventArgs e)
        {
            if (_last is { } end && _moved) Group?.Dropped(end - _start);
            _last = null;
            _moved = false;
        }

        // the right click menu works on the selected nodes
        protected override void OnPreviewMouseRightButtonDown(MouseButtonEventArgs e)
        {
            if (Group is { IsSelected: false } group) group.Select(add: false);
        }

        private void OnTitleKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            Focus();   // leaving the box keeps the new title
            e.Handled = true;
        }
    }
}