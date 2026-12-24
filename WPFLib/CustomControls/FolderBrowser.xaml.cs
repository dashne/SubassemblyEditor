using System.Windows;
using System.Windows.Controls;
using AcadCore.CustomControls;

namespace WPFLib.CustomControls
{
    /// <summary>
    /// Interaction logic for FolderBrowser.xaml
    /// </summary>
    public partial class FolderBrowser : Window
    {
        public FolderBrowserViewModel Vm { get; set; }
        public FolderBrowser()
        {
            InitializeComponent();
            Vm = (FolderBrowserViewModel)DataContext;
        }
        private void DirectoriesList_OnSelectedItemChanged(object sender,
            RoutedPropertyChangedEventArgs<object> e)
        {
            var tree = (TreeView)sender;
            tree.Focus();
        }

        private void OkBtn_OnClick(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}
