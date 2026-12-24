using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WPFLib.Common;
using WPFLib.Extensions;
using WPFLib.Interfaces;

namespace WPFLib.CustomControls
{
    /// <summary>
    /// Interaction logic for DataGridSearch.xaml
    /// </summary>
    public partial class DataGridSearch : UserControl
    {
        private DataGrid? _searchDataGrid;
        public ObservableCollection<string> Headers { get; set; } = new ObservableCollection<string>();
        public string? SelectedHeader { get; set; }
        public string? SearchText { get; set; }
        public NameCondition SelectedSearchMode { get; set; } = NameCondition.Full;
        public string DataGridName
        {
            get => (string)GetValue(DataGridNameProperty);
            set => SetValue(DataGridNameProperty, value);
        }

        public static readonly DependencyProperty DataGridNameProperty =
            DependencyProperty.Register(nameof(DataGridName), typeof(string), typeof(DataGridSearch),
                new PropertyMetadata(default(string), PropertyChangedCallback));


        public GridLength HeaderNameWidth
        {
            get => (GridLength)GetValue(HeaderNameWidthProperty);
            set => SetValue(HeaderNameWidthProperty, value);
        }

        public static readonly DependencyProperty HeaderNameWidthProperty =
            DependencyProperty.Register(nameof(HeaderNameWidth), typeof(GridLength), typeof(DataGridSearch),
                new PropertyMetadata(new GridLength(1, GridUnitType.Star)));

        public GridLength SearchTextWidth
        {
            get => (GridLength)GetValue(SearchTextWidthProperty);
            set => SetValue(SearchTextWidthProperty, value);
        }

        public static readonly DependencyProperty SearchTextWidthProperty =
            DependencyProperty.Register(nameof(SearchTextWidth), typeof(GridLength), typeof(DataGridSearch),
                new PropertyMetadata(new GridLength(1, GridUnitType.Star)));

        public double ButtonSize
        {
            get => (double)GetValue(ButtonSizeProperty);
            set => SetValue(ButtonSizeProperty, value);
        }

        public static readonly DependencyProperty ButtonSizeProperty =
            DependencyProperty.Register(nameof(ButtonSize), typeof(double), typeof(DataGridSearch),
                new PropertyMetadata(25.0));

        
        private static void PropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is DataGridSearch dgs)
            {
                HandleDataGrid(dgs);
            }
        }

        private static void HandleDataGrid(DataGridSearch dgs)
        {

            dgs._searchDataGrid = FindChild<DataGrid>(Window.GetWindow(dgs), dgs.DataGridName);
            if (dgs._searchDataGrid != null)
            {
                dgs.OnSelectedHeaderChanged();  
            }
        }

        void OnSelectedHeaderChanged()
        {
            Headers.Clear();
            if(_searchDataGrid == null) return;
            foreach (var c in _searchDataGrid.Columns)
            {
                if (c.Header is not string header) continue;
                Headers.Add(header);
            }
            SelectedHeader = Headers.Count > 0 ? Headers[0] : null;
        }

        public static T? FindChild<T>(DependencyObject? parent, string childName) where T : DependencyObject
        {
            if (parent == null)
                return null;

            T? foundChild = null;
            var childrenCount = VisualTreeHelper.GetChildrenCount(parent);

            for (var i = 0; i < childrenCount; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is T childType && (!string.IsNullOrEmpty(childName)))
                {
                    if (childType is FrameworkElement frameworkElement && frameworkElement.Name == childName)
                    {
                        foundChild = childType;
                        break;
                    }
                }

                foundChild = FindChild<T>(child, childName);
                if (foundChild != null)
                    break;
            }

            return foundChild;
        }

        public DataGridSearch()
        {
            InitializeComponent();
        }

        private void Selector_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            HandleSearch();
        }

        private void HandleSearch()
        {
            if(string.IsNullOrEmpty(SelectedHeader)) return;
            if(string.IsNullOrEmpty(SearchText)) return;
            if(_searchDataGrid == null) return;
            var items = _searchDataGrid.Items;
            if(items.Count == 0) return;
            if (items[0] is not ICheckableItem) return;
            var column = _searchDataGrid.Columns.FirstOrDefault(q=>q.Header.Equals(SelectedHeader));
            if(column == null) return;
            foreach (var item in _searchDataGrid.Items)
            {
                var row = _searchDataGrid.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                
                if(row == null) continue;
                var content = row.Item.GetType().GetProperty(column.SortMemberPath)?.GetValue(row.Item) as string;
                //var content = _searchDataGrid.Columns[index].GetCellContent(row);
                if(content == null) continue;
                if (content.IsConditionalEqual(SearchText,SelectedSearchMode))
                {
                    if (item is ICheckableItem i)
                    {
                        i.IsChecked = true;
                    }

                }
            }
        }

        private void DataGridSearch_OnLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is DataGridSearch d)
            {
                HandleDataGrid(d);
            }
        }

        private void TextBoxBase_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            HandleSearch();
        }

        private void OnSelectedSearchModeChanged(object sender, SelectionChangedEventArgs e)
        {
            HandleSearch();
        }

        private void OnSelectAll(object sender, RoutedEventArgs e)
        {
            if(_searchDataGrid == null) return;
            foreach (ICheckableItem item in _searchDataGrid.Items)
            {
                item.IsChecked = true;
            }
        }

        private void OnSelectNone(object sender, RoutedEventArgs e)
        {
            if (_searchDataGrid == null) return;
            foreach (ICheckableItem item in _searchDataGrid.Items)
            {
                item.IsChecked = false;
            }
        }
    }
}
