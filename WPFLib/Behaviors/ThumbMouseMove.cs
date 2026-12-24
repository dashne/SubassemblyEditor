using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Xaml.Behaviors;
using WPFLib.Utilities;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;
using Point = System.Windows.Point;

namespace WPFLib.Behaviors
{
    public class ThumbMouseMove : Behavior<Canvas>
    {


        public SolidColorBrush BgBrush  
        {
            get => (SolidColorBrush)GetValue(BgBrushProperty);
            set => SetValue(BgBrushProperty, value);
        }

        
        public static readonly DependencyProperty BgBrushProperty =DependencyProperty
            .Register("BgBrush", typeof(SolidColorBrush), typeof(ThumbMouseMove), 
            new PropertyMetadata(new SolidColorBrush(Colors.Red)));



        public double MouseX
        {
            get => (double)GetValue(MouseXProperty);
            set => SetValue(MouseXProperty, value);
        }

        
        public static readonly DependencyProperty MouseXProperty =DependencyProperty
            .Register("MouseX", typeof(double), typeof(ThumbMouseMove), 
            new PropertyMetadata(default(double)));


        public double MouseY
        {
            get => (double)GetValue(MouseYProperty);
            set => SetValue(MouseYProperty, value);
        }

        public static readonly DependencyProperty MouseYProperty =DependencyProperty
            .Register("MouseY", typeof(double), typeof(ThumbMouseMove), 
            new PropertyMetadata(default(double)));

        protected override void OnAttached()
        {
            AssociatedObject.MouseMove += OnMouseMove;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.MouseMove -= OnMouseMove;
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            var canvas = AssociatedObject;

            if (e.LeftButton != MouseButtonState.Pressed) return;
            var pos = e.GetPosition(AssociatedObject);
            if (pos.Y > 1 && pos.Y < canvas.ActualHeight-1)
            {
                MouseY = pos.Y;
                Debug.WriteLine(MouseY);
            }
            if (pos.X > 0 && pos.X < canvas.ActualWidth)
            {
                MouseX = pos.X;
                Debug.WriteLine(MouseX);
            }
            var screenPoint = canvas.PointToScreen(new Point(canvas.ActualWidth/2, MouseY));
            var res = ColorUtils.GetPixelUnder((int) screenPoint.X, (int) screenPoint.Y);
            BgBrush = new SolidColorBrush(res);

        }
        
    }
}
