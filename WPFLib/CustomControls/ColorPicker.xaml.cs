using System.Windows;
using System.Windows.Media;
using WPFLib.Resources;
using WPFLib.Utilities;

namespace WPFLib.CustomControls
{
    /// <summary>
    /// Interaction logic for OldColorPicker.xaml
    /// </summary>
    public partial class ColorPicker : Window
    {
        public static readonly DependencyProperty RmouseXProperty = DependencyProperty.Register(
            nameof(RmouseX), typeof(double), typeof(ColorPicker), 
            new PropertyMetadata(default(double)));

        public double RmouseX
        {
            get => (double) GetValue(RmouseXProperty);
            set => SetValue(RmouseXProperty, value);
        }

        public static readonly DependencyProperty RmouseYProperty = DependencyProperty.Register(
            nameof(RmouseY), typeof(double), typeof(ColorPicker), new PropertyMetadata(default(double)));

        public double RmouseY
        {
            get => (double) GetValue(RmouseYProperty);
            set => SetValue(RmouseYProperty, value);
        }

        public static readonly DependencyProperty BackColorProperty = DependencyProperty.Register(
            nameof(BackColor), typeof(SolidColorBrush), typeof(ColorPicker), new PropertyMetadata(default(SolidColorBrush)));

        public SolidColorBrush BackColor
        {
            get => (SolidColorBrush) GetValue(BackColorProperty);
            set
            {
                SetValue(BackColorProperty, value);
                UpdateSwatchColor();
            }
        }

        public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
            nameof(SelectedColor), typeof(SolidColorBrush), typeof(ColorPicker), new PropertyMetadata(default(SolidColorBrush)));

        public SolidColorBrush SelectedColor
        {
            get => (SolidColorBrush) GetValue(SelectedColorProperty);
            set => SetValue(SelectedColorProperty, value);
        }

        public static readonly DependencyProperty MarkerXProperty = DependencyProperty.Register(
            nameof(MarkerX), typeof(double), typeof(ColorPicker), new PropertyMetadata(default(double)));

        public double MarkerX
        {
            get => (double) GetValue(MarkerXProperty);
            set => SetValue(MarkerXProperty, value);
        }

        public static readonly DependencyProperty MarkerYProperty = DependencyProperty.Register(
            nameof(MarkerY), typeof(double), typeof(ColorPicker), new PropertyMetadata(default(double)));

        public double MarkerY
        {
            get => (double) GetValue(MarkerYProperty);
            set => SetValue(MarkerYProperty, value);
        }

        public static readonly DependencyProperty MarkerScreenXProperty = DependencyProperty.Register(
            nameof(MarkerScreenX), typeof(double), typeof(ColorPicker), new PropertyMetadata(default(double)));

        public double MarkerScreenX
        {
            get => (double) GetValue(MarkerScreenXProperty);
            set => SetValue(MarkerScreenXProperty, value);
        }

        public static readonly DependencyProperty MarkerScreenYProperty = DependencyProperty.Register(
            nameof(MarkerScreenY), typeof(double), typeof(ColorPicker), new PropertyMetadata(default(double)));

        public double MarkerScreenY
        {
            get => (double) GetValue(MarkerScreenYProperty);
            set => SetValue(MarkerScreenYProperty, value);
        }

        private void UpdateSwatchColor()
        {
            var res = ColorUtils.GetPixelUnder((int)MarkerScreenX, (int)MarkerScreenY);
            SelectedColor = new SolidColorBrush(res);
        }
        public ColorPicker()
        {
            //ThemeManager.Register(this);
            InitializeComponent();
        }

        private void OnOk(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
