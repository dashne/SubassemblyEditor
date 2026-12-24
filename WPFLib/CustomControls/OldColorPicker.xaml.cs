using System.Windows;
using System.Windows.Media;
using AcadCore.CustomControls;

namespace WPFLib.CustomControls
{
    /// <summary>
    /// Interaction logic for OldColorPicker.xaml
    /// </summary>
    public partial class OldColorPicker : Window
    {
        public SolidColorBrush? SelectedColorBrush;

        private readonly OldColorPickerViewModel? _vm;
        public OldColorPicker()
        {
            InitializeComponent();
            SelectedColorBrush = new SolidColorBrush(Colors.Coral);
            _vm = DataContext as OldColorPickerViewModel;
            if (_vm == null) return;
            _vm.DoneAction = Done;
            SelectedColorBrush = _vm.SelectedColor;
        }

        public void Done()
        {
            DialogResult = true;
            if(_vm != null) SelectedColorBrush = _vm.SelectedColor;
        }
    }
}
