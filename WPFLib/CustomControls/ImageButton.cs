using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WPFLib.CustomControls
{
    public enum ImageLocation
    {
        Left,
        Top,
        Right,
        Bottom,
        Center
    }
    public class ImageButton : Button
    {
        static ImageButton()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ImageButton), new FrameworkPropertyMetadata(typeof(ImageButton)));
        }

        public ImageButton()
        {
            this.SetCurrentValue(LocationProperty, ImageLocation.Left);
        }

        //public int ImageWidth
        //{
        //    get => (int)GetValue(ImageWidthProperty);
        //    set => SetValue(ImageWidthProperty, value);
        //}

        //public static readonly DependencyProperty ImageWidthProperty =
        //    DependencyProperty.Register(nameof(ImageWidth), typeof(int), typeof(ImageButton),
        //        new PropertyMetadata(25));

        //public int ImageHeight
        //{
        //    get => (int)GetValue(ImageHeightProperty);
        //    set => SetValue(ImageHeightProperty, value);
        //}

        //public static readonly DependencyProperty ImageHeightProperty =
        //    DependencyProperty.Register(nameof(ImageHeight), typeof(int), typeof(ImageButton),
        //        new PropertyMetadata(25));

        public ImageLocation? Location
        {
            get => (ImageLocation?)GetValue(LocationProperty);
            set => SetValue(LocationProperty, value);
        }

        public static readonly DependencyProperty LocationProperty =
            DependencyProperty.Register(nameof(ImageLocation), typeof(ImageLocation?), typeof(ImageButton),
                new PropertyMetadata(null, OnImageLocationChanged));

        private static void OnImageLocationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var imageButton = (ImageButton)d;
            var newLocation = (ImageLocation?)e.NewValue ?? ImageLocation.Left;

            switch (newLocation)
            {
                case ImageLocation.Left:
                    imageButton.SetCurrentValue(RowIndexProperty, 1);
                    imageButton.SetCurrentValue(ColumnIndexProperty, 0);
                    break;
                case ImageLocation.Top:
                    imageButton.SetCurrentValue(RowIndexProperty, 0);
                    imageButton.SetCurrentValue(ColumnIndexProperty, 1);
                    break;
                case ImageLocation.Right:
                    imageButton.SetCurrentValue(RowIndexProperty, 1);
                    imageButton.SetCurrentValue(ColumnIndexProperty, 2);
                    break;
                case ImageLocation.Bottom:
                    imageButton.SetCurrentValue(RowIndexProperty, 2);
                    imageButton.SetCurrentValue(ColumnIndexProperty, 1);
                    break;
                case ImageLocation.Center:
                    imageButton.SetCurrentValue(RowIndexProperty, 1);
                    imageButton.SetCurrentValue(ColumnIndexProperty, 1);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public ImageSource Icon
        {
            get => (ImageSource)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(nameof(Icon), typeof(ImageSource), typeof(ImageButton),
                new PropertyMetadata(null));

        public int RowIndex
        {
            get => (int)GetValue(RowIndexProperty);
            private set => SetValue(RowIndexProperty, value);
        }

        private static readonly DependencyProperty RowIndexProperty =
            DependencyProperty.Register(nameof(RowIndex), typeof(int), typeof(ImageButton),
                new PropertyMetadata(default(int)));

        public int ColumnIndex
        {
            get => (int)GetValue(ColumnIndexProperty);
            private set => SetValue(ColumnIndexProperty, value);
        }

        private static readonly DependencyProperty ColumnIndexProperty =
            DependencyProperty.Register(nameof(ColumnIndex), typeof(int), typeof(ImageButton),
                new PropertyMetadata(default(int)));

        public bool IsCloseButton
        {
            get => (bool)GetValue(IsCloseButtonProperty);
            set => SetValue(IsCloseButtonProperty, value);
        }

        public static readonly DependencyProperty IsCloseButtonProperty =
            DependencyProperty.Register(nameof(IsCloseButton), typeof(bool), typeof(ImageButton),
                new PropertyMetadata(false));

        protected override void OnClick()
        {
            if (IsCloseButton)
            {
                if(Window.GetWindow(this) is { } w)
                    w.Close();
            }
            else 
                base.OnClick();
        }
    }
}
