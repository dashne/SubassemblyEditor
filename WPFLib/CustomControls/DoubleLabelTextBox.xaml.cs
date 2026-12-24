using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WPFLib.Common;

namespace WPFLib.CustomControls
{
    /// <summary>
    /// Interaction logic for DoubleLabelTextBox.xaml
    /// </summary>
    public partial class DoubleLabelTextBox : UserControl
    {
        public GridLength LabelWidth
        {
            get => (GridLength)GetValue(LabelWidthProperty);
            set => SetValue(LabelWidthProperty, value);
        }

        public static readonly DependencyProperty LabelWidthProperty =
            DependencyProperty.Register("LabelWidth", typeof(GridLength),
                typeof(DoubleLabelTextBox), new UIPropertyMetadata(new GridLength(1, GridUnitType.Star)));

        public string LabelContent
        {
            get => (string)GetValue(LabelContentProperty);
            set => SetValue(LabelContentProperty, value);
        }

        public static readonly DependencyProperty LabelContentProperty =
            DependencyProperty.Register("LabelContent", typeof(string),
                typeof(DoubleLabelTextBox), new UIPropertyMetadata(string.Empty));

        
        public string TextBoxText
        {
            get => (string)GetValue(TextBoxTextProperty);
            set => SetValue(TextBoxTextProperty, value);
        }

        public static readonly DependencyProperty TextBoxTextProperty =
            DependencyProperty.Register("TextBoxText", typeof(string),
                typeof(DoubleLabelTextBox), new UIPropertyMetadata(string.Empty));
        //[TypeConverter(typeof(LengthConverter))]
        public GridLength TextBoxWidth
        {
            get => (GridLength)GetValue(TextBoxWidthProperty);
            set => SetValue(TextBoxWidthProperty, value);
        }

        public static readonly DependencyProperty TextBoxWidthProperty =
            DependencyProperty.Register("TextBoxWidth", typeof(GridLength),
                typeof(DoubleLabelTextBox), new UIPropertyMetadata(new GridLength(1, GridUnitType.Star)));


        public ValidationRule Validation
        {
            get => (ValidationRule)GetValue(ValidationProperty);
            set => SetValue(ValidationProperty, value);
        }

        public static readonly DependencyProperty ValidationProperty =
            DependencyProperty.Register("Validation", typeof(ValidationRule),
                typeof(DoubleLabelTextBox));
        public double ControlFontSize
        {
            get => (double)GetValue(ControlFontSizeProperty);
            set => SetValue(ControlFontSizeProperty, value);
        }

        public static readonly DependencyProperty ControlFontSizeProperty =
            DependencyProperty.Register("ControlFontSize", typeof(double),
                typeof(DoubleLabelTextBox), new UIPropertyMetadata(16.0));

        public double ButtonWidth
        {
            get => (double)GetValue(ButtonWidthProperty);
            set => SetValue(ButtonWidthProperty, value);
        }

        public static readonly DependencyProperty ButtonWidthProperty =
            DependencyProperty.Register("ButtonWidth", typeof(double),
                typeof(DoubleLabelTextBox), new PropertyMetadata(0.0));

        public static readonly DependencyProperty NegPosButtonWidthProperty = DependencyProperty.Register(nameof(NegPosButtonWidth), 
            typeof(double), typeof(DoubleLabelTextBox), new PropertyMetadata(25.0));

        public double NegPosButtonWidth
        {
            get => (double) GetValue(NegPosButtonWidthProperty);
            set => SetValue(NegPosButtonWidthProperty, value);
        }

        public static readonly DependencyProperty ShowNegPosButtonProperty = DependencyProperty.Register(
            nameof(ShowNegPosButton), typeof(bool), typeof(DoubleLabelTextBox), new PropertyMetadata(false));

        public bool ShowNegPosButton
        {
            get => (bool) GetValue(ShowNegPosButtonProperty);
            set => SetValue(ShowNegPosButtonProperty, value);
        }

        public ModelWrapper? Wrapper
        {
            get => (ModelWrapper?) GetValue(WrapperProperty);
            set => SetValue(WrapperProperty, value);
        }

        public static readonly DependencyProperty WrapperProperty =
            DependencyProperty.Register(nameof(Wrapper), typeof(ModelWrapper), 
                typeof(DoubleLabelTextBox), new PropertyMetadata(default(ModelWrapper?)));

        public ICommand ButtonCommand
        {
            get => (ICommand)GetValue(ButtonCommandProperty);
            set => SetValue(ButtonCommandProperty, value);
        }

        public static readonly DependencyProperty ButtonCommandProperty =
            DependencyProperty.Register(nameof(ButtonCommand),
                typeof(ICommand), typeof(DoubleLabelTextBox));

        // public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register(
        //     nameof(CommandParameter), typeof(object), typeof(DoubleLabelTextBox), new PropertyMetadata(default(object)));
        //
        // public object CommandParameter
        // {
        //     get => (object) GetValue(CommandParameterProperty);
        //     set => SetValue(CommandParameterProperty, value);
        // }

        public ButtonSelectionImageType ButtonType
        {
            get => (ButtonSelectionImageType)GetValue(ButtonTypeProperty);
            set => SetValue(ButtonTypeProperty, value);
        }

        public static readonly DependencyProperty ButtonTypeProperty =
            DependencyProperty.Register(nameof(ButtonType), typeof(ButtonSelectionImageType), typeof(DoubleLabelTextBox),
                new PropertyMetadata(ButtonSelectionImageType.BluePick));
        public DoubleLabelTextBox()
        {
            InitializeComponent();
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (Wrapper == null) return;
            if (sender is not TextBox tb) return;
            var tx = tb.GetBindingExpression(TextBox.TextProperty);
            var v = GetBindingExpression(TextBoxTextProperty);
            if (tx == null || v == null) return;
            var name = v.ParentBinding.Path.Path;
            Wrapper.SetValidationError(name, tx.ValidationError);
        }

        private void OnNegPosClicked(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(TextBoxText, out var v)) return;
            v = -v;
            TextBoxText = v.ToString(CultureInfo.CurrentCulture);
        }
    }
}
