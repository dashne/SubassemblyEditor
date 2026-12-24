using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Subassembly_Editor.Controls
{
    public class NodeContainer: ContentControl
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
                    (d,e) => ((NodeContainer)d).Move((Point)e.NewValue)));

        private readonly TranslateTransform _position = new();
        private Vector? _grab;   // mouse offset inside the node

        public NodeContainer() => RenderTransform = _position;


        private void Move(Point pos)
        {
            _position.X = pos.X;
            _position.Y = pos.Y;
        }

        // Position in canvas coordinates, so pan and zoom are already handled
        private Point MouseOnCanvas(MouseEventArgs e) =>e.GetPosition((IInputElement)VisualTreeHelper.GetParent(this));

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            _grab = MouseOnCanvas(e) - Location;
            CaptureMouse();
            e.Handled = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (_grab is { } grab)
                SetCurrentValue(LocationProperty, MouseOnCanvas(e) - grab);   // keeps the binding
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e) => ReleaseMouseCapture();

        protected override void OnLostMouseCapture(MouseEventArgs e) => _grab = null;

    }
}
