using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WPFLib.Common;

namespace WPFLib.CustomControls
{
    /// <summary>
    /// Interaction logic for IntegerLabelTextBox.xaml
    /// </summary>
    public partial class IntegerLabelTextBox : UserControl
    {
        public GridLength LabelWidth
        {
            get => (GridLength)GetValue(LabelWidthProperty);
            set => SetValue(LabelWidthProperty, value);
        }

        public static readonly DependencyProperty LabelWidthProperty =
            DependencyProperty.Register("LabelWidth", typeof(GridLength),
                typeof(IntegerLabelTextBox), new PropertyMetadata(new GridLength(1, GridUnitType.Star)));
        public string LabelContent
        {
            get => (string)GetValue(LabelContentProperty);
            set => SetValue(LabelContentProperty, value);
        }

        public static readonly DependencyProperty LabelContentProperty =
            DependencyProperty.Register("LabelContent", typeof(string),
                typeof(IntegerLabelTextBox), new PropertyMetadata(string.Empty));
        
        public string TextBoxText
        {
            get => (string)GetValue(TextBoxTextProperty);
            set => SetValue(TextBoxTextProperty, value);
        }

        public static readonly DependencyProperty TextBoxTextProperty =
            DependencyProperty.Register("TextBoxText", typeof(string),
                typeof(IntegerLabelTextBox), new PropertyMetadata(string.Empty));
        public GridLength TextBoxWidth
        {
            get => (GridLength)GetValue(TextBoxWidthProperty);
            set => SetValue(TextBoxWidthProperty, value);
        }

        public static readonly DependencyProperty TextBoxWidthProperty =
            DependencyProperty.Register("TextBoxWidth", typeof(GridLength),
                typeof(IntegerLabelTextBox), new PropertyMetadata(new GridLength(1, GridUnitType.Star)));


        public ValidationRule Validation
        {
            get => (ValidationRule)GetValue(ValidationProperty);
            set => SetValue(ValidationProperty, value);
        }

        public static readonly DependencyProperty ValidationProperty =
            DependencyProperty.Register("Validation", typeof(ValidationRule),
                typeof(IntegerLabelTextBox));
        public double ButtonWidth
        {
            get => (double)GetValue(ButtonWidthProperty);
            set => SetValue(ButtonWidthProperty, value);
        }

        public static readonly DependencyProperty ButtonWidthProperty =
            DependencyProperty.Register("ButtonWidth", typeof(double),
                typeof(IntegerLabelTextBox), new PropertyMetadata(0.0));
        public ModelWrapper? Wrapper
        {
            get => (ModelWrapper?)GetValue(WrapperProperty);
            set => SetValue(WrapperProperty, value);
        }

        public static readonly DependencyProperty WrapperProperty =
            DependencyProperty.Register(nameof(Wrapper), typeof(ModelWrapper),
                typeof(IntegerLabelTextBox), new PropertyMetadata(default(ModelWrapper?)));

        public ICommand ButtonCommand
        {
            get => (ICommand) GetValue(ButtonCommandProperty);
            set => SetValue(ButtonCommandProperty, value);
        }

        public static readonly DependencyProperty ButtonCommandProperty =
            DependencyProperty.Register(nameof(ButtonCommand), 
                typeof(ICommand), typeof(IntegerLabelTextBox));

        public ButtonSelectionImageType ButtonType
        {
            get => (ButtonSelectionImageType) GetValue(ButtonTypeProperty);
            set => SetValue(ButtonTypeProperty, value);
        }

        public static readonly DependencyProperty ButtonTypeProperty =
            DependencyProperty.Register(nameof(ButtonType), typeof(ButtonSelectionImageType), typeof(IntegerLabelTextBox),
                new PropertyMetadata(ButtonSelectionImageType.BluePick));
        
        
        public IntegerLabelTextBox()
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
    }
}
