using System.Windows;
using WPFLib.Common;

namespace WPFLib.CustomControls
{
    /// <summary>
    /// Interaction logic for TextPortionSearch.xaml
    /// </summary>
    public partial class TextPortionSearch
    {
        public GridLength TextBoxLabelWidth
        {
            get => (GridLength)GetValue(TextBoxLabelWidthProperty);
            set => SetValue(TextBoxLabelWidthProperty, value);
        }

        public static readonly DependencyProperty TextBoxLabelWidthProperty =
            DependencyProperty.Register(nameof(TextBoxLabelWidth), typeof(GridLength), typeof(TextPortionSearch),
                new PropertyMetadata(new GridLength(1, GridUnitType.Auto)));

        public GridLength TextBoxWidth
        {
            get => (GridLength)GetValue(TextBoxWidthProperty);
            set => SetValue(TextBoxWidthProperty, value);
        }

        public static readonly DependencyProperty TextBoxWidthProperty =
            DependencyProperty.Register(nameof(TextBoxWidth), typeof(GridLength), typeof(TextPortionSearch),
                new PropertyMetadata(new GridLength(1, GridUnitType.Star)));

        public GridLength ComboboxLabelWidth
        {
            get => (GridLength)GetValue(ComboboxLabelWidthProperty);
            set => SetValue(ComboboxLabelWidthProperty, value);
        }

        public static readonly DependencyProperty ComboboxLabelWidthProperty =
            DependencyProperty.Register(nameof(ComboboxLabelWidth), typeof(GridLength), typeof(TextPortionSearch),
                new PropertyMetadata(new GridLength(1, GridUnitType.Auto)));

        public GridLength ComboboxWidth
        {
            get => (GridLength)GetValue(ComboboxWidthProperty);
            set => SetValue(ComboboxWidthProperty, value);
        }

        public static readonly DependencyProperty ComboboxWidthProperty =
            DependencyProperty.Register(nameof(ComboboxWidth), typeof(GridLength), typeof(TextPortionSearch),
                new PropertyMetadata(new GridLength(1, GridUnitType.Star)));

        public string? TextBoxLabel
        {
            get => (string?)GetValue(TextBoxLabelProperty);
            set => SetValue(TextBoxLabelProperty, value);
        }

        public static readonly DependencyProperty TextBoxLabelProperty =
            DependencyProperty.Register(nameof(TextBoxLabel), typeof(string), typeof(TextPortionSearch),
                new PropertyMetadata(string.Empty));

        public string? TextPortion
        {
            get => (string?)GetValue(TextPortionProperty);
            set => SetValue(TextPortionProperty, value);
        }

        public static readonly DependencyProperty TextPortionProperty =
            DependencyProperty.Register(nameof(TextPortion), typeof(string), typeof(TextPortionSearch),
                new PropertyMetadata(default(string?)));

        public string? ComboboxLabel
        {
            get => (string?)GetValue(ComboboxLabelProperty);
            set => SetValue(ComboboxLabelProperty, value);
        }

        public static readonly DependencyProperty ComboboxLabelProperty =
            DependencyProperty.Register(nameof(ComboboxLabel), typeof(string), typeof(TextPortionSearch),
                new PropertyMetadata(string.Empty));

        public NameCondition SelectedNameCondition
        {
            get => (NameCondition)GetValue(SelectedNameConditionProperty);
            set => SetValue(SelectedNameConditionProperty, value);
        }

        public static readonly DependencyProperty SelectedNameConditionProperty =
            DependencyProperty.Register(nameof(SelectedNameCondition), typeof(NameCondition), typeof(TextPortionSearch),
                new PropertyMetadata(NameCondition.Prefix));

        public bool IgnoreCase
        {
            get => (bool)GetValue(IgnoreCaseProperty);
            set => SetValue(IgnoreCaseProperty, value);
        }

        public static readonly DependencyProperty IgnoreCaseProperty =
            DependencyProperty.Register(nameof(IgnoreCase), typeof(bool), typeof(TextPortionSearch),
                new PropertyMetadata(default(bool)));

        public bool ShowIgnoreCaseCheckBox
        {
            get => (bool)GetValue(ShowIgnoreCaseCheckBoxProperty);
            set => SetValue(ShowIgnoreCaseCheckBoxProperty, value);
        }

        public static readonly DependencyProperty ShowIgnoreCaseCheckBoxProperty =
            DependencyProperty.Register(nameof(ShowIgnoreCaseCheckBox), typeof(bool), typeof(TextPortionSearch),
                new PropertyMetadata(true));
        public TextPortionSearch()
        {
            InitializeComponent();
        }
    }
}
