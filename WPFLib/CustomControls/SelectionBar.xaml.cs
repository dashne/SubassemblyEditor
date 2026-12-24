using System.Windows;
using System.Windows.Controls;
using WPFLib.Common;
using WPFLib.Interfaces;

namespace WPFLib.CustomControls
{
    /// <summary>
    /// Interaction logic for SelectionBar.xaml
    /// </summary>
    public partial class SelectionBar : UserControl
    {
        // public RelayCommand? SelectAllCommand
        // {
        //     get => (RelayCommand?)GetValue(SelectAllCommandProperty);
        //     set => SetValue(SelectAllCommandProperty, value);
        // }
        //
        // public static readonly DependencyProperty SelectAllCommandProperty =
        //     DependencyProperty.Register("SelectAllCommand", typeof(RelayCommand),
        //         typeof(SelectionBar));
        //
        // public RelayCommand? SelectNoneCommand
        // {
        //     get => (RelayCommand?)GetValue(SelectNoneCommandProperty);
        //     set => SetValue(SelectNoneCommandProperty, value);
        // }
        //
        // public static readonly DependencyProperty SelectNoneCommandProperty =
        //     DependencyProperty.Register("SelectNoneCommand", typeof(RelayCommand),
        //         typeof(SelectionBar));
        //
        // public RelayCommand? SelectUpCommand
        // {
        //     get => (RelayCommand?)GetValue(SelectUpCommandProperty);
        //     set => SetValue(SelectUpCommandProperty, value);
        // }
        //
        // public static readonly DependencyProperty SelectUpCommandProperty =
        //     DependencyProperty.Register("SelectUpCommand", typeof(RelayCommand),
        //         typeof(SelectionBar));
        //
        // public RelayCommand? SelectDownCommand
        // {
        //     get => (RelayCommand?)GetValue(SelectDownCommandProperty);
        //     set => SetValue(SelectDownCommandProperty, value);
        // }
        //
        // public static readonly DependencyProperty SelectDownCommandProperty =
        //     DependencyProperty.Register("SelectDownCommand", typeof(RelayCommand),
        //         typeof(SelectionBar));

        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register("Orientation", typeof(Orientation),
                typeof(SelectionBar), 
                new PropertyMetadata(Orientation.Horizontal));

        public double ButtonWidth
        {
            get => (double)GetValue(ButtonWidthProperty);
            set => SetValue(ButtonWidthProperty, value);
        }

        public static readonly DependencyProperty ButtonWidthProperty =
            DependencyProperty.Register("ButtonWidth", typeof(double),
                typeof(SelectionBar),new PropertyMetadata(30.0));

        public double ButtonHeight
        {
            get => (double)GetValue(ButtonHeightProperty);
            set => SetValue(ButtonHeightProperty, value);
        }

        public static readonly DependencyProperty ButtonHeightProperty =
            DependencyProperty.Register("ButtonHeight", typeof(double),
                typeof(SelectionBar),new PropertyMetadata(30.0));

        public IEnumerable<ICheckableItem> ItemSource
        {
            get => (IEnumerable<ICheckableItem>)GetValue(ItemSourceProperty);
            set => SetValue(ItemSourceProperty, value);
        }

        public static readonly DependencyProperty ItemSourceProperty =
            DependencyProperty.Register(nameof(ItemSource), typeof(IEnumerable<ICheckableItem>), typeof(SelectionBar),
                new PropertyMetadata(Enumerable.Empty<ICheckableItem>()));

        public int SelectedIndex
        {
            get => (int)GetValue(SelectedIndexProperty);
            set => SetValue(SelectedIndexProperty, value);
        }

        public static readonly DependencyProperty SelectedIndexProperty =
            DependencyProperty.Register(nameof(SelectedIndex), typeof(int), typeof(SelectionBar),
                new PropertyMetadata(-1));
        public SelectionBar()
        {
            InitializeComponent();
        }

        private void OnSelectAll(object sender, RoutedEventArgs e)
        {
            foreach (var i in ItemSource)
            {
                i.IsChecked = true;
            }
        }

        private void OnSelectNone(object sender, RoutedEventArgs e)
        {
            foreach (var i in ItemSource)
            {
                i.IsChecked = false;
            }

        }

        private void OnSelectDown(object sender, RoutedEventArgs e)
        {
            if (SelectedIndex == -1) return;
            for (int i = SelectedIndex; i < ItemSource.Count(); i++)
            {
                ItemSource.ElementAt(i).IsChecked = true;
            }
        }

        private void OnSelectUp(object sender, RoutedEventArgs e)
        {
            if (SelectedIndex == -1) return;
            for (var i = 0; i <= SelectedIndex; i++)
            {
                ItemSource.ElementAt(i).IsChecked = true;
            }
        }
    }
}
