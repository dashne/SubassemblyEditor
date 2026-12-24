using System.Windows;
using System.Windows.Controls;

namespace WPFLib.CustomControls
{
    /// <summary>
    /// Interaction logic for PanTool.xaml
    /// </summary>
    public partial class PanTool : UserControl
    {

        public double VPanValue
        {
            get => (double)GetValue(VPanValueProperty);
            set => SetValue(VPanValueProperty, value);
        }

        public static readonly DependencyProperty VPanValueProperty =
            DependencyProperty.Register(nameof(VPanValue), typeof(double), typeof(PanTool),
                new PropertyMetadata(0.0));

        public double HPanValue
        {
            get => (double)GetValue(HPanValueProperty);
            set => SetValue(HPanValueProperty, value);
        }

        public static readonly DependencyProperty HPanValueProperty =
            DependencyProperty.Register(nameof(HPanValue), typeof(double), typeof(PanTool),
                new PropertyMetadata(0.0));

        public double HSliderTotalRange
        {
            get => (double)GetValue(HSliderTotalRangeProperty);
            set => SetValue(HSliderTotalRangeProperty, value);
        }

        public static readonly DependencyProperty HSliderTotalRangeProperty =
            DependencyProperty.Register(nameof(HSliderTotalRange), typeof(double), typeof(PanTool),
                new PropertyMetadata(20.0));

        public double VSliderTotalRange
        {
            get => (double)GetValue(VSliderTotalRangeProperty);
            set => SetValue(VSliderTotalRangeProperty, value);
        }

        public static readonly DependencyProperty VSliderTotalRangeProperty =
            DependencyProperty.Register(nameof(VSliderTotalRange), typeof(double), typeof(PanTool),
                new PropertyMetadata(20.0));


        public PanTool()
        {
            InitializeComponent();
        }
    }
}
