using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AcadCore.CustomControls;

namespace WPFLib.CustomControls
{
    /// <summary>
    /// Interaction logic for LabelCombobox.xaml
    /// </summary>
    public partial class LabelCombobox : UserControl
    {
        public IEnumerable ComboSource
        {
            get => (IEnumerable)GetValue(ComboSourceProperty);
            set => SetValue(ComboSourceProperty, value);
        }

        public static readonly DependencyProperty ComboSourceProperty =
            DependencyProperty.Register("ComboSource", typeof(IEnumerable),
                typeof(LabelComboBoxButton));


        public DataTemplate? ComboTemplate
        {
            get => (DataTemplate?)GetValue(ComboTemplateProperty);
            set => SetValue(ComboTemplateProperty, value);
        }

        public static readonly DependencyProperty ComboTemplateProperty =
            DependencyProperty.Register("ComboTemplate", typeof(DataTemplate),
                typeof(LabelComboBoxButton));


        public double LabelWidth
        {
            get => (double)GetValue(LabelWidthProperty);
            set => SetValue(LabelWidthProperty, value);
        }

        public static readonly DependencyProperty LabelWidthProperty =
            DependencyProperty.Register("LabelWidth", typeof(double),
                typeof(LabelComboBoxButton), new PropertyMetadata(120.0));



        public int ComboSelectedIndex
        {
            get => (int)GetValue(ComboSelectedIndexProperty);
            set => SetValue(ComboSelectedIndexProperty, value);
        }

        public static readonly DependencyProperty ComboSelectedIndexProperty =
            DependencyProperty.Register("ComboSelectedIndex", typeof(int),
                typeof(LabelComboBoxButton), new PropertyMetadata(0));


        public ICommand? SelectionChangedCommand
        {
            get => (ICommand?)GetValue(SelectionChangedCommandProperty);
            set => SetValue(SelectionChangedCommandProperty, value);
        }

        public static readonly DependencyProperty SelectionChangedCommandProperty =
            DependencyProperty.Register("SelectionChangedCommand", typeof(ICommand),
                typeof(LabelComboBoxButton));



        public string? LabelContent
        {
            get => (string?)GetValue(LabelContentProperty);
            set => SetValue(LabelContentProperty, value);
        }

        public static readonly DependencyProperty LabelContentProperty =
            DependencyProperty.Register("LabelContent", typeof(string),
                typeof(LabelComboBoxButton), new PropertyMetadata(string.Empty));


        public object? ComboSelectedItem
        {
            get => (object?)GetValue(ComboSelectedItemProperty);
            set => SetValue(ComboSelectedItemProperty, value);
        }

        public static readonly DependencyProperty ComboSelectedItemProperty =
            DependencyProperty.Register("ComboSelectedItem", typeof(object),
                typeof(LabelComboBoxButton), new PropertyMetadata(null));
        //-----------------------------------------------------------------------

        public static readonly RoutedEvent ComboSelectionChangedEvent =
            EventManager.RegisterRoutedEvent("ComboSelectionChanged", RoutingStrategy.Bubble,
                typeof(RoutedEventHandler), typeof(LabelComboBoxButton));
        public event RoutedEventHandler ComboSelectionChanged
        {
            add { AddHandler(ComboSelectionChangedEvent, value); }
            remove { RemoveHandler(ComboSelectionChangedEvent, value); }
        }

        private void ComboSelectionChangedEventHandler(object? sender, RoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(LabelComboBoxButton.ComboSelectionChangedEvent));
        }
        public LabelCombobox()
        {
            InitializeComponent();
        }
    }
}
