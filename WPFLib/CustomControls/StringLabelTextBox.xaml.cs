using System.Windows;
using System.Windows.Controls;

namespace WPFLib.CustomControls;

/// <summary>
/// Interaction logic for StringLabelTextBox.xaml
/// </summary>
public partial class StringLabelTextBox : UserControl
{
    public GridLength LabelWidth
    {
        get => (GridLength)GetValue(LabelWidthProperty);
        set => SetValue(LabelWidthProperty, value);
    }

    public static readonly DependencyProperty LabelWidthProperty =
        DependencyProperty.Register("LabelWidth", typeof(GridLength),
            typeof(StringLabelTextBox), new UIPropertyMetadata(new GridLength(1, GridUnitType.Star)));

    public string? LabelContent
    {
        get => (string?)GetValue(LabelContentProperty);
        set => SetValue(LabelContentProperty, value);
    }

    public static readonly DependencyProperty LabelContentProperty =
        DependencyProperty.Register("LabelContent", typeof(string),
            typeof(StringLabelTextBox), new UIPropertyMetadata(string.Empty));

    public string? TextBoxText
    {
        get => (string?)GetValue(TextBoxTextProperty);
        set => SetValue(TextBoxTextProperty, value);
    }

    public static readonly DependencyProperty TextBoxTextProperty =
        DependencyProperty.Register("TextBoxText", typeof(string),
            typeof(StringLabelTextBox), new UIPropertyMetadata(string.Empty));
    public GridLength TextBoxWidth
    {
        get => (GridLength)GetValue(TextBoxWidthProperty);
        set => SetValue(TextBoxWidthProperty, value);
    }

    public static readonly DependencyProperty TextBoxWidthProperty =
        DependencyProperty.Register("TextBoxWidth", typeof(GridLength),
            typeof(StringLabelTextBox), new UIPropertyMetadata(new GridLength(1, GridUnitType.Star)));


    public ValidationRule? Validation
    {
        get => (ValidationRule?)GetValue(ValidationProperty);
        set => SetValue(ValidationProperty, value);
    }

    public static readonly DependencyProperty ValidationProperty =
        DependencyProperty.Register("Validation", typeof(ValidationRule),
            typeof(StringLabelTextBox));


    public ValidationError? ValidationError
    {
        get => (ValidationError?)GetValue(ValidationErrorProperty);
        set => SetValue(ValidationErrorProperty, value);
    }

    public static readonly DependencyProperty ValidationErrorProperty =
        DependencyProperty.Register("ValidationError", typeof(ValidationError),
            typeof(StringLabelTextBox), new UIPropertyMetadata(null));


    public string? PropertyName
    {
        get => (string?)GetValue(PropertyNameProperty);
        set => SetValue(PropertyNameProperty, value);
    }

    public static readonly DependencyProperty PropertyNameProperty =
        DependencyProperty.Register("PropertyName", typeof(string),
            typeof(StringLabelTextBox), new UIPropertyMetadata(string.Empty));


    public double LastWidth
    {
        get => (double)GetValue(LastWidthProperty);
        set => SetValue(LastWidthProperty, value);
    }

    public static readonly DependencyProperty LastWidthProperty =
        DependencyProperty.Register("LastWidth", typeof(double),
            typeof(StringLabelTextBox), new UIPropertyMetadata(30.0));
    public StringLabelTextBox()
    {
        InitializeComponent();
    }
}