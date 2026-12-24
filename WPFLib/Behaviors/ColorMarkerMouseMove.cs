using System.Diagnostics;
using System.Globalization;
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
    public class ColorMarkerMouseMove : Behavior<Canvas>
    {

        
        public double MarkerScreenX
        {
            get => (double)GetValue(MarkerScreenXProperty);
            set => SetValue(MarkerScreenXProperty, value);
        }

        
        public static readonly DependencyProperty MarkerScreenXProperty = DependencyProperty
            .Register("MarkerScreenX", typeof(double), typeof(ColorMarkerMouseMove), 
            new PropertyMetadata(default(double)));


        public double MarkerScreenY
        {
            get => (double)GetValue(MarkerScreenYProperty);
            set => SetValue(MarkerScreenYProperty, value);
        }

        
        public static readonly DependencyProperty MarkerScreenYProperty = DependencyProperty
            .Register("MarkerScreenY", typeof(double), typeof(ColorMarkerMouseMove), 
            new PropertyMetadata(default(double)));



        public SolidColorBrush SelectedColor
        {
            get => (SolidColorBrush)GetValue(SelectedColorProperty);
            set => SetValue(SelectedColorProperty, value);
        }

        
        public static readonly DependencyProperty SelectedColorProperty =DependencyProperty
            .Register("SelectedColor", typeof(SolidColorBrush), 
            typeof(ColorMarkerMouseMove), new PropertyMetadata(new SolidColorBrush(Colors.White)));


        public double MarkerX
        {
            get => (double)GetValue(MarkerXProperty);
            set => SetValue(MarkerXProperty, value);
        }

        // Using a DependencyProperty as the backing store for MarkerX.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MarkerXProperty =DependencyProperty
            .Register("MarkerX", typeof(double), typeof(ColorMarkerMouseMove), 
            new PropertyMetadata(default(double)));



        public double MarkerY
        {
            get => (double)GetValue(MarkerYProperty);
            set => SetValue(MarkerYProperty, value);
        }

        // Using a DependencyProperty as the backing store for MarkerY.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MarkerYProperty = DependencyProperty
            .Register("MarkerY", typeof(double), typeof(ColorMarkerMouseMove), 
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
            if (pos.Y > 5 && pos.Y < canvas.ActualHeight - 5)
            {
                MarkerY = pos.Y-5;
                Debug.WriteLine(MarkerY.ToString(CultureInfo.InvariantCulture));
            }
            if (pos.X > 5 && pos.X < canvas.ActualWidth-5)
            {
                MarkerX = pos.X-5;
                Debug.WriteLine(MarkerX.ToString(CultureInfo.InvariantCulture));
            }
            var screenPoint = canvas.PointToScreen(new Point(MarkerX, MarkerY));
            MarkerScreenX = screenPoint.X;
            MarkerScreenY = screenPoint.Y;
            var res = ColorUtils.GetPixelUnder((int)screenPoint.X, (int)screenPoint.Y);
            SelectedColor = new SolidColorBrush(res);

        }

    }
}
