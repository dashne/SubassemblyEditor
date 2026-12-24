using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Subassembly_Editor.Behaviors
{
    public class NodeEditorPan : Behavior<FrameworkElement>
    {
        public Matrix ViewMatrix
        {
            get => (Matrix)GetValue(ViewMatrixProperty);
            set => SetValue(ViewMatrixProperty, value);
        }

        public static readonly DependencyProperty ViewMatrixProperty =
            DependencyProperty.Register(nameof(ViewMatrix), typeof(Matrix), typeof(NodeEditorPan),
                new FrameworkPropertyMetadata(Matrix.Identity, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        private Point? _last;

        protected override void OnAttached()
        {
            AssociatedObject.MouseDown += OnDown;
            AssociatedObject.MouseMove += OnMove;
            AssociatedObject.MouseUp += OnUp;
            AssociatedObject.LostMouseCapture += OnLost;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.MouseDown -= OnDown;
            AssociatedObject.MouseMove -= OnMove;
            AssociatedObject.MouseUp -= OnUp;
            AssociatedObject.LostMouseCapture -= OnLost;
        }

        private void OnDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Middle) return;
            _last = e.GetPosition(AssociatedObject);
            AssociatedObject.CaptureMouse();
            AssociatedObject.Cursor = Cursors.ScrollAll;   // four-way move cursor
        }

        private void OnMove(object sender, MouseEventArgs e)
        {
            if (_last is not { } last) return;
            var pos = e.GetPosition(AssociatedObject);
            var m = ViewMatrix;
            m.Translate(pos.X - last.X, pos.Y - last.Y);
            ViewMatrix = m;
            _last = pos;
        }

        private void OnUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Middle) AssociatedObject.ReleaseMouseCapture();
        }

        private void OnLost(object sender, MouseEventArgs e)
        {
            _last = null;
            AssociatedObject.ClearValue(FrameworkElement.CursorProperty);
        }
    }
}
