using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Xaml.Behaviors;

namespace Subassembly_Editor.Behaviors
{
    public class NodeEditorZoom : Behavior<FrameworkElement>
    {
        public Matrix ViewMatrix
        {
            get => (Matrix)GetValue(ViewMatrixProperty);
            set => SetValue(ViewMatrixProperty, value);
        }

        public static readonly DependencyProperty ViewMatrixProperty =
            DependencyProperty.Register(nameof(ViewMatrix), typeof(Matrix), typeof(NodeEditorZoom),
                new FrameworkPropertyMetadata(Matrix.Identity, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public double MinZoom { get; set; } = 0.2;
        public double MaxZoom { get; set; } = 5.0;

        protected override void OnAttached()
        {
            AssociatedObject.MouseWheel += OnMouseWheel;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.MouseWheel -= OnMouseWheel;
            base.OnDetaching();
        }

        private void OnMouseWheel(object sender, MouseWheelEventArgs e)
        {
            var m = ViewMatrix;
            double zoom = Math.Clamp(m.M11 * Math.Pow(1.0015, e.Delta), MinZoom, MaxZoom);
            var factor = zoom / m.M11;
            var p = e.GetPosition(AssociatedObject);
            m.ScaleAt(factor, factor,p.X,p.Y);
            ViewMatrix = m;
            e.Handled = true;
        }
    }
}
