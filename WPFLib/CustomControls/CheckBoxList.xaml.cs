using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using WPFLib.Interfaces;

namespace WPFLib.CustomControls;

/// <summary>
/// Interaction logic for CheckBoxList.xaml
/// </summary>
public partial class CheckBoxList : UserControl
{
    public CheckBoxList()
    {
        InitializeComponent();
    }
    public GridLength ListHeight
    {
        get => (GridLength)GetValue(ListHeightProperty);
        set => SetValue(ListHeightProperty, value);
    }

    public static readonly DependencyProperty ListHeightProperty =
        DependencyProperty.Register(nameof(ListHeight), typeof(GridLength),
            typeof(CheckBoxList), new UIPropertyMetadata(new GridLength(200.0))); //new GridLength(1, GridUnitType.Pixel)
    //------------------------------- SelectionBar-----------------------------------------------------


    public bool ShowSelectionButton
    {
        get => (bool) GetValue(ShowSelectionButtonProperty);
        set => SetValue(ShowSelectionButtonProperty, value);
    }

    public static readonly DependencyProperty ShowSelectionButtonProperty =
        DependencyProperty.Register(nameof(ShowSelectionButton), typeof(bool), typeof(CheckBoxList),
            new PropertyMetadata(true));
    public bool ShowSelectionBar
    {
        get => (bool) GetValue(ShowSelectionBarProperty);
        set => SetValue(ShowSelectionBarProperty, value);
    }

    public static readonly DependencyProperty ShowSelectionBarProperty =
        DependencyProperty.Register(nameof(ShowSelectionBar), typeof(bool),
            typeof(CheckBoxList),
            new PropertyMetadata(true));

    public string Label
    {
        get => (string) GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(CheckBoxList),
            new PropertyMetadata(string.Empty));

    public string SelectionText
    {
        get => (string) GetValue(SelectionTextProperty);
        set => SetValue(SelectionTextProperty, value);
    }

    public static readonly DependencyProperty SelectionTextProperty =
        DependencyProperty.Register(nameof(SelectionText), typeof(string),
            typeof(CheckBoxList),
            new PropertyMetadata(string.Empty));

    public Color SelectionTextColor
    {
        get => (Color) GetValue(SelectionTextColorProperty);
        set => SetValue(SelectionTextColorProperty, value);
    }

    public static readonly DependencyProperty SelectionTextColorProperty =
        DependencyProperty.Register(nameof(SelectionTextColor), typeof(Color),
            typeof(CheckBoxList),
            new PropertyMetadata(Colors.Black));

    public ICommand SelectionCommand
    {
        get => (ICommand) GetValue(SelectionCommandProperty);
        set => SetValue(SelectionCommandProperty, value);
    }

    public static readonly DependencyProperty SelectionCommandProperty =
        DependencyProperty.Register(nameof(SelectionCommand), 
            typeof(ICommand), typeof(CheckBoxList));

    public double ButtonSize
    {
        get => (double) GetValue(ButtonSizeProperty);
        set => SetValue(ButtonSizeProperty, value);
    }

    public static readonly DependencyProperty ButtonSizeProperty =
        DependencyProperty.Register(nameof(ButtonSize), typeof(double),
            typeof(CheckBoxList),
            new PropertyMetadata(25.0));
    //------------------------------- List-------------------------------------------------------------
    public bool ShowSelectionButtons
    {
        get => (bool) GetValue(ShowSelectionButtonsProperty);
        set => SetValue(ShowSelectionButtonsProperty, value);
    }

    public static readonly DependencyProperty ShowSelectionButtonsProperty =
        DependencyProperty.Register(nameof(ShowSelectionButtons), typeof(bool), typeof(CheckBoxList),
            new PropertyMetadata(true));

    public DataTemplate ItemTemplate
    {
        get => (DataTemplate) GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    public static readonly DependencyProperty ItemTemplateProperty =
        DependencyProperty.Register(nameof(ItemTemplate),
            typeof(DataTemplate), typeof(CheckBoxList));

    public IEnumerable<ICheckableItem> ItemsSource
    {
        get => (IEnumerable<ICheckableItem>) GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public static readonly DependencyProperty ItemsSourceProperty =
        DependencyProperty.Register(nameof(ItemsSource), typeof(IEnumerable<ICheckableItem>),
            typeof(CheckBoxList),
            new PropertyMetadata(Enumerable.Empty<ICheckableItem>()));

    public int SelectedIndex
    {
        get => (int) GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    public static readonly DependencyProperty SelectedIndexProperty =
        DependencyProperty.Register(nameof(SelectedIndex), typeof(int), typeof(CheckBoxList),
            new PropertyMetadata(-1));

    public object SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public static readonly DependencyProperty SelectedItemProperty =
        DependencyProperty.Register(nameof(SelectedItem), typeof(object), 
            typeof(CheckBoxList),
            new PropertyMetadata(default(object)));
    //------------------------------- SearchBar--------------------------------------------------------
    public bool ShowSearchBar
    {
        get => (bool) GetValue(ShowSearchBarProperty);
        set => SetValue(ShowSearchBarProperty, value);
    }

    public static readonly DependencyProperty ShowSearchBarProperty =
        DependencyProperty.Register(nameof(ShowSearchBar), typeof(bool), typeof(CheckBoxList),
            new PropertyMetadata(true));

    public string SearchText
    {
        get => (string) GetValue(SearchTextProperty);
        set => SetValue(SearchTextProperty, value);
    }

    public static readonly DependencyProperty SearchTextProperty =
        DependencyProperty.Register(nameof(SearchText), typeof(string), typeof(CheckBoxList),
            new PropertyMetadata(string.Empty));
    //------------------------------- Buttons----------------------------------------------------------
    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrEmpty(SearchText))
        {
            SetChecks();
            return;
        }

        if (SearchText.StartsWith("*") && SearchText.EndsWith("*"))
        {
            var t = SearchText.TrimStart('*').TrimEnd('*');
            if (string.IsNullOrEmpty(t))
            {
                SetChecks();
                return;
            }
            foreach (var c in ItemsSource)
            {
                if (c.Name == null) continue;
                c.IsChecked = c.Name.Contains(t);
            }
            return;
        }
        if (SearchText.StartsWith("*"))
        {
            var t = SearchText.TrimStart('*');
            if (string.IsNullOrEmpty(t))
            {
                SetChecks();
                return;
            }
            foreach (var c in ItemsSource)
            {
                if (c.Name == null) continue;
                c.IsChecked = c.Name.EndsWith(t);
            }
            return;
        }
        if (SearchText.EndsWith("*"))
        {
            var t = SearchText.TrimEnd('*');
            if (string.IsNullOrEmpty(t))
            {
                SetChecks();
                return;
            }
            foreach (var c in ItemsSource)
            {
                if (c.Name == null) continue;
                c.IsChecked = c.Name.StartsWith(t);
            }
            return;
        }
        foreach (var c in ItemsSource)
        {
            if (c.Name == null) continue;
            c.IsChecked = c.Name.Equals(SearchText);
        }
    }

    private void SetChecks(bool isChecked = false)
    {
        foreach (var c in ItemsSource)
        {
            c.IsChecked = isChecked;
        }
    }

    private void OnSelectAll(object sender, RoutedEventArgs e)
    {
        foreach (var c in ItemsSource)
        {
            c.IsChecked = true;
        }
    }

    private void OnSelectNone(object sender, RoutedEventArgs e)
    {
        foreach (var c in ItemsSource)
        {
            c.IsChecked = false;
        }
    }

    private void OnSelectDown(object sender, RoutedEventArgs e)
    {
        if(SelectedIndex == -1) return;
        for (int i = SelectedIndex; i < ItemsSource.Count(); i++)
        {
            ItemsSource.ElementAt(i).IsChecked = true;
        }
    }

    private void OnSelectUp(object sender, RoutedEventArgs e)
    {
        if (SelectedIndex == -1) return;
        for (var i = 0; i <= SelectedIndex; i++)
        {
            ItemsSource.ElementAt(i).IsChecked = true;
        }
    }

    private void OnInverseSelection(object sender, RoutedEventArgs e)
    {
        foreach (var c in ItemsSource)
        {
            c.IsChecked = !c.IsChecked;
        }
    }

    private void OnImportSelection(object sender, RoutedEventArgs e)
    {
        var names = new List<string>();
        var sd = new OpenFileDialog();
        sd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        sd.RestoreDirectory = true;
        sd.DefaultExt = "txt";
        sd.Filter = "txt files (*.txt)|*.txt";
        sd.Title = "Import Selection";
        sd.CheckFileExists = true;
        sd.CheckPathExists = true;
        sd.RestoreDirectory = true;
        var res = sd.ShowDialog();
        if (res == true)
        {
            using (var reader = new StreamReader(sd.FileName))
            {
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    if (string.IsNullOrEmpty(line)) continue;
                    names.Add(line);
                }
            }
        }

        foreach (var f in names.Select(n => ItemsSource.FirstOrDefault(q =>q.Name != null && q.Name.Equals(n))).Where(f => f != null))
        {
            if(f == null) continue;
            f.IsChecked = true;
        }
    }
}