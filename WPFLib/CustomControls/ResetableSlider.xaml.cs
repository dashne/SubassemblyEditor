using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace WPFLib.CustomControls
{
    /// <summary>
    /// Interaction logic for ResetableSlider.xaml
    /// </summary>
    public partial class ResetableSlider : UserControl
    {
        public GridLength LabelWidth
        {
            get => (GridLength)GetValue(LabelWidthProperty);
            set => SetValue(LabelWidthProperty, value);
        }

        public static readonly DependencyProperty LabelWidthProperty =
            DependencyProperty.Register(nameof(LabelWidth), typeof(GridLength), typeof(ResetableSlider),
                new PropertyMetadata(GridLength.Auto));

        public GridLength ValueTextWidth
        {
            get => (GridLength)GetValue(ValueTextWidthProperty);
            set => SetValue(ValueTextWidthProperty, value);
        }

        public static readonly DependencyProperty ValueTextWidthProperty =
            DependencyProperty.Register(nameof(ValueTextWidth), typeof(GridLength), typeof(ResetableSlider),
                new PropertyMetadata(GridLength.Auto));

        public GridLength SliderWidth
        {
            get => (GridLength)GetValue(SliderWidthProperty);
            set => SetValue(SliderWidthProperty, value);
        }

        public static readonly DependencyProperty SliderWidthProperty =
            DependencyProperty.Register(nameof(SliderWidth), typeof(GridLength), typeof(ResetableSlider),
                new PropertyMetadata(new GridLength(1, GridUnitType.Star)));

        public double OverAllValue
        {
            get => (double)GetValue(OverAllValueProperty);
            set => SetValue(OverAllValueProperty, value);
        }

        public static readonly DependencyProperty OverAllValueProperty =
            DependencyProperty.Register(nameof(OverAllValue), typeof(double), typeof(ResetableSlider),
                new PropertyMetadata(0.0));

        public string? LabelContent
        {
            get => (string?)GetValue(LabelContentProperty);
            set => SetValue(LabelContentProperty, value);
        }

        public static readonly DependencyProperty LabelContentProperty =
            DependencyProperty.Register(nameof(LabelContent), typeof(string), typeof(ResetableSlider),
                new PropertyMetadata(string.Empty));

        public double SliderTotalRange
        {
            get => (double)GetValue(SliderTotalRangeProperty);
            set => SetValue(SliderTotalRangeProperty, value);
        }

        public static readonly DependencyProperty SliderTotalRangeProperty =
            DependencyProperty.Register(nameof(SliderTotalRange), typeof(double), typeof(ResetableSlider),
                new PropertyMetadata(default(double), PropertyChangedCallback));

        public bool ShowResetButton
        {
            get => (bool)GetValue(ShowResetButtonProperty);
            set => SetValue(ShowResetButtonProperty, value);
        }

        public static readonly DependencyProperty ShowResetButtonProperty =
            DependencyProperty.Register(nameof(ShowResetButton), typeof(bool), typeof(ResetableSlider),
                new PropertyMetadata(true));

        private static void PropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ResetableSlider r)
            {
                if (r.SliderTotalRange == 0.0)
                {
                    r.TheSlider.Maximum = 10.0;
                    r.TheSlider.Minimum = -10.0;
                }
                else
                {
                    var a = Math.Abs(r.SliderTotalRange) / 2;
                    r.TheSlider.Maximum = a;
                    r.TheSlider.Minimum = -a;

                }
            }
        }

        private bool _isDragCompleted;
        public ResetableSlider()
        {
            InitializeComponent();
        }

        private void TheSlider_OnDragCompleted(object? sender, DragCompletedEventArgs e)
        {
            _isDragCompleted = true;
            TheSlider.Value = 0.0;
        }

        private void TheSlider_OnValueChanged(object? sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isDragCompleted)
            {
                _isDragCompleted = false;
                return;
            }
            
            OverAllValue += e.NewValue - e.OldValue;
        }

        private void ResetButtonClick(object? sender, RoutedEventArgs e)
        {
            OverAllValue = 0.0;
        }
    }
}
