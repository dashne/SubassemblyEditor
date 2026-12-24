using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using WPFLib.Common;
using WPFLib.Extensions;
using WPFLib.Interfaces;

namespace WPFLib.CustomControls
{
    /// <summary>
    /// Interaction logic for FilterControl.xaml
    /// </summary>
    public partial class FilterControl : UserControl
    {
        private NameCondition SearchMode { set; get; } = NameCondition.Full;
        private ICollectionView? FilterCollection { set; get; }
        private StringComparison StrComparison { get; set; } = StringComparison.Ordinal;
        string _searchStr = string.Empty;

        internal string SearchText //{ get; set; } = string.Empty;
        {
            get => (string)GetValue(SearchTextProperty);
            set => SetValue(SearchTextProperty, value);
        }
        
        internal static readonly DependencyProperty SearchTextProperty =
            DependencyProperty.Register(nameof(SearchText), typeof(string), typeof(FilterControl),
                new PropertyMetadata(string.Empty));

        public string DataGridName
        {
            get => (string)GetValue(DataGridNameProperty);
            set => SetValue(DataGridNameProperty, value);
        }

        public static readonly DependencyProperty DataGridNameProperty =
            DependencyProperty.Register(nameof(DataGridName), typeof(string), typeof(FilterControl),
                new PropertyMetadata(default(string)));
        //IEnumerable<ICheckableItem>
        public object? Source
        {
            get => GetValue(SourceProperty);
            set => SetValue(SourceProperty, value);
        }

        public static readonly DependencyProperty SourceProperty =
            DependencyProperty.Register(nameof(Source), typeof(object), typeof(FilterControl),
                new PropertyMetadata(default, OnSourceChanged));

        

        public double ButtonSize
        {
            get => (double)GetValue(ButtonSizeProperty);
            set => SetValue(ButtonSizeProperty, value);
        }

        public static readonly DependencyProperty ButtonSizeProperty =
            DependencyProperty.Register(nameof(ButtonSize), typeof(double), typeof(FilterControl),
                new PropertyMetadata(25.0));

        public FilterControl()
        {
            InitializeComponent();
        }

        private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is FilterControl fc)
            {
                fc.GetDataGrid();
            }
        }

        private void FilterControl_OnLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is FilterControl fc)
            {
                fc.GetDataGrid();
            }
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

        private void GetDataGrid()
        {
            var parent = Window.GetWindow(this);
            var datagrid = FindChild<DataGrid>(parent, DataGridName);
            if(datagrid == null || Source == null) return;
            //TODO::Because BindingList<> not working with ICollectionView Filtering, therefore we always use: Source.ToList()
            FilterCollection = CollectionViewSource.GetDefaultView(Source); 
            if(FilterCollection == null) return;
            FilterCollection.Filter = OnFilter;
            datagrid.ItemsSource = FilterCollection;
        }

        private bool OnFilter(object obj)
        {
            //this should be SearchText, but after this should be searchStr
            if (string.IsNullOrEmpty(SearchText)) return true;
            if (string.IsNullOrEmpty(_searchStr)) return false;
            if (obj is ICheckableItem i)
                return i.Name != null && i.Name.IsConditionalEqual(_searchStr,SearchMode,StrComparison);
            return false;
        }

        private void TextBoxBase_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            SearchMode = GetSearchMode();
            FilterCollection?.Refresh();
        }

        private NameCondition GetSearchMode()
        {
            if (string.IsNullOrEmpty(SearchText)) return NameCondition.Full;
            if (SearchText.StartsWith("*") && SearchText.EndsWith("*") && SearchText.Length > 1)
            {
                _searchStr = SearchText.TrimStart('*').Trim('*');
                return NameCondition.Contains;
            }
            if (SearchText.StartsWith("*"))
            {
                _searchStr = SearchText.TrimStart('*');
                return NameCondition.Suffix;
            }
            if (SearchText.EndsWith("*"))
            {
                _searchStr = SearchText.Trim('*');
                return NameCondition.Prefix;
            }

            _searchStr = SearchText;
            return NameCondition.Full;
        }

        private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
        {
            SearchText = string.Empty;
        }

        private void OnSelectAll(object sender, RoutedEventArgs e)
        {
            if(FilterCollection == null) return;
            foreach (ICheckableItem i in FilterCollection)
            {
                i.IsChecked = true;
            }
        }

        private void OnSelectNone(object sender, RoutedEventArgs e)
        {
            if (FilterCollection == null) return;
            foreach (ICheckableItem i in FilterCollection)
            {
                i.IsChecked = false;
            }
        }

        private void ToggleButton_OnClicked(object sender, RoutedEventArgs e)
        {
            if(sender is not ToggleButton tb) return;
            StrComparison = (tb.IsChecked == null || tb.IsChecked.Value)? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            //Debug.WriteLine("IgnoreCase: " + IgnoreCase);
        }
    }
}
