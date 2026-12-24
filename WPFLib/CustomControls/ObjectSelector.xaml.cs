using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WPFLib.Common;

namespace WPFLib.CustomControls
{
    /// <summary>
    /// Interaction logic for ObjectSelector.xaml
    /// </summary>
    public partial class ObjectSelector : UserControl
    {
        public ButtonSelectionImageType ButtonType
        {
            get => (ButtonSelectionImageType)GetValue(ButtonTypeProperty);
            set => SetValue(ButtonTypeProperty, value);
        }

        public static readonly DependencyProperty ButtonTypeProperty =
            DependencyProperty.Register(nameof(ButtonType), typeof(ButtonSelectionImageType), typeof(ObjectSelector),
                new PropertyMetadata(ButtonSelectionImageType.BluePick));
        public double ButtonWidth
        {
            get => (double) GetValue(ButtonWidthProperty);
            set => SetValue(ButtonWidthProperty, value);
        }

        public static readonly DependencyProperty ButtonWidthProperty =
            DependencyProperty.Register(nameof(ButtonWidth), typeof(double), typeof(ObjectSelector),
                new PropertyMetadata(0.0));

        public Color TextBackground
        {
            get => (Color) GetValue(TextBackgroundProperty);
            set => SetValue(TextBackgroundProperty, value);
        }

        public static readonly DependencyProperty TextBackgroundProperty =
            DependencyProperty.Register(nameof(TextBackground), typeof(Color), typeof(ObjectSelector),
                new PropertyMetadata(Colors.Transparent));

        public Color CaptionColor
        {
            get => (Color) GetValue(CaptionColorProperty);
            set => SetValue(CaptionColorProperty, value);
        }

        public static readonly DependencyProperty CaptionColorProperty =
            DependencyProperty.Register(nameof(CaptionColor), typeof(Color), typeof(ObjectSelector),
                new PropertyMetadata(Colors.Black));
        public ICommand? ButtonCommand
        {
            get => (ICommand?)GetValue(ButtonCommandProperty);
            set => SetValue(ButtonCommandProperty, value);
        }

        public static readonly DependencyProperty ButtonCommandProperty =
            DependencyProperty.Register(nameof(ButtonCommand), typeof(ICommand),
                typeof(ObjectSelector));

        public string? Caption
        {
            get => (string?)GetValue(CaptionProperty);
            set => SetValue(CaptionProperty, value);
        }

        public static readonly DependencyProperty CaptionProperty =
            DependencyProperty.Register(nameof(Caption), typeof(string),
                typeof(ObjectSelector),
                new PropertyMetadata(string.Empty));

        public Color TextColor
        {
            get => (Color) GetValue(TextColorProperty);
            set => SetValue(TextColorProperty, value);
        }

        public static readonly DependencyProperty TextColorProperty =
            DependencyProperty.Register(nameof(TextColor), typeof(Color),
                typeof(ObjectSelector), new PropertyMetadata(Colors.Black));

        public string? TextOneWay
        {
            get => (string?)GetValue(TextOneWayProperty);
            set => SetValue(TextOneWayProperty, value);
        }

        public static readonly DependencyProperty TextOneWayProperty =
            DependencyProperty.Register(nameof(TextOneWay), typeof(string),
                typeof(ObjectSelector), new PropertyMetadata(string.Empty));
        public ObjectSelector()
        {
            InitializeComponent();
        }
        
    }
}
