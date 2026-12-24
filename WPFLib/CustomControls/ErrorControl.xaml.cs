using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WPFLib.CustomControls
{
    /// <summary>
    /// Interaction logic for ObjectSelector.xaml
    /// </summary>
    public partial class ErrorControl : UserControl
    {
        public bool WrapText
        {
            get => (bool)GetValue(WrapTextProperty);
            set => SetValue(WrapTextProperty, value);
        }

        public static readonly DependencyProperty WrapTextProperty =
            DependencyProperty.Register(nameof(WrapText), typeof(bool), typeof(ErrorControl),
                new PropertyMetadata(true));
        public Color TextBackground
        {
            get => (Color) GetValue(TextBackgroundProperty);
            set => SetValue(TextBackgroundProperty, value);
        }

        public static readonly DependencyProperty TextBackgroundProperty =
            DependencyProperty.Register(nameof(TextBackground), typeof(Color), typeof(ErrorControl),
                new PropertyMetadata(Colors.Silver));

        public Color TextColor
        {
            get => (Color) GetValue(TextColorProperty);
            set => SetValue(TextColorProperty, value);
        }

        public static readonly DependencyProperty TextColorProperty =
            DependencyProperty.Register(nameof(TextColor), typeof(Color),
                typeof(ErrorControl), new PropertyMetadata(Colors.Red));

        public string ErrorMessages
        {
            get => (string)GetValue(ErrorMessagesProperty);
            set => SetValue(ErrorMessagesProperty, value);
        }

        public static readonly DependencyProperty ErrorMessagesProperty =
            DependencyProperty.Register(nameof(ErrorMessages), typeof(string),
                typeof(ErrorControl), new PropertyMetadata(string.Empty));
        public ErrorControl()
        {
            InitializeComponent();
        }
        
    }
}
