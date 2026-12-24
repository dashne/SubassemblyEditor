using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WPFLib.CustomControls
{
    /// <summary>
    /// Interaction logic for LabelCombobox.xaml
    /// </summary>
    public partial class NavigationControl : UserControl
    {
        public static readonly DependencyProperty ButtonswidthProperty = DependencyProperty.Register(
            "Buttonswidth", typeof(double), typeof(NavigationControl), 
            new PropertyMetadata(25.0));

        public double Buttonswidth
        {
            get => (double) GetValue(ButtonswidthProperty);
            set => SetValue(ButtonswidthProperty, value);
        }

        public ICollection? ComboSource
        {
            get => (ICollection?)GetValue(ComboSourceProperty);
            set => SetValue(ComboSourceProperty, value);
        }

        public static readonly DependencyProperty ComboSourceProperty =
            DependencyProperty.Register("ComboSource", typeof(ICollection),
                typeof(NavigationControl));


        public DataTemplate? ComboTemplate
        {
            get => (DataTemplate?)GetValue(ComboTemplateProperty);
            set => SetValue(ComboTemplateProperty, value);
        }

        public static readonly DependencyProperty ComboTemplateProperty =
            DependencyProperty.Register("ComboTemplate", typeof(DataTemplate),
                typeof(NavigationControl));


        public int ComboSelectedIndex
        {
            get => (int)GetValue(ComboSelectedIndexProperty);
            set => SetValue(ComboSelectedIndexProperty, value);
        }

        public static readonly DependencyProperty ComboSelectedIndexProperty =
            DependencyProperty.Register("ComboSelectedIndex", typeof(int),
                typeof(NavigationControl), new PropertyMetadata(0));


        public ICommand? SelectionChangedCommand
        {
            get => (ICommand?)GetValue(SelectionChangedCommandProperty);
            set => SetValue(SelectionChangedCommandProperty, value);
        }

        public static readonly DependencyProperty SelectionChangedCommandProperty =
            DependencyProperty.Register("SelectionChangedCommand", typeof(ICommand),
                typeof(NavigationControl));



        public object? ComboSelectedItem
        {
            get => (object?)GetValue(ComboSelectedItemProperty);
            set => SetValue(ComboSelectedItemProperty, value);
        }

        public static readonly DependencyProperty ComboSelectedItemProperty =
            DependencyProperty.Register("ComboSelectedItem", typeof(object),
                typeof(NavigationControl), new PropertyMetadata(null));
        //-----------------------------------------------------------------------

        public static readonly RoutedEvent ComboSelectionChangedEvent =
            EventManager.RegisterRoutedEvent("ComboSelectionChanged", RoutingStrategy.Bubble,
                typeof(RoutedEventHandler), typeof(NavigationControl));
        public event RoutedEventHandler ComboSelectionChanged
        {
            add => AddHandler(ComboSelectionChangedEvent, value);
            remove => RemoveHandler(ComboSelectionChangedEvent, value);
        }

        private void ComboSelectionChangedEventHandler(object? sender, RoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(NavigationControl.ComboSelectionChangedEvent));
        }
        public NavigationControl()
        {
            InitializeComponent();
        }

        private void OnFirstClicked(object sender, RoutedEventArgs e)
        {
            if(!PreCheck(out _,out _)) return;

            ComboSelectedIndex = 0;
        }

        private void OnPreviousClicked(object sender, RoutedEventArgs e)
        {
            if (!PreCheck(out var index,out _)) return;

            index -= 1;
            if(index < 0) return;
            ComboSelectedIndex = index;
        }

        private bool PreCheck(out int index,out int count)
        {
            index = -1;
            count = 0;
            if (ComboSource == null) return false;
            index = Combo.SelectedIndex;
            if (index == -1) return false;
            count = ComboSource.Count;
            return  count > 0 && index < count;
        }

        private void OnNextClicked(object sender, RoutedEventArgs e)
        {
            if(!PreCheck(out var i,out _)) return;

            i += 1;
            if(ComboSource != null && i >= ComboSource.Count) return;
            ComboSelectedIndex = i;
        }

        private void OnLastClicked(object sender, RoutedEventArgs e)
        {
            if (!PreCheck(out _,out var count)) return;
            ComboSelectedIndex = count-1;
        }
    }
}
