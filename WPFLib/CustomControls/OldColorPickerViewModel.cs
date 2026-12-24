using System.Windows.Media;
using WPFLib.Common;
using WPFLib.Utilities;

namespace WPFLib.CustomControls
{
    public class OldColorPickerViewModel : Bindable
    {
        private LinearGradientBrush? _gradientBackground;
        public LinearGradientBrush? GradientBackground
        {
            get => _gradientBackground;
            set => SetProperty(ref _gradientBackground , value);
        }

        private double _rmouseX;
        public double RmouseX
        {
            get => _rmouseX;
            set => SetProperty(ref _rmouseX , value);
        }
        private double _rmouseY;
        public double RmouseY
        {
            get => _rmouseY;
            set => SetProperty(ref _rmouseY , value);
        }

        private SolidColorBrush? _backColor;
        public SolidColorBrush? BackColor
        {
            get => _backColor;
            set
            {
                SetProperty(ref _backColor , value);
                UpdateSwatchColor();
            }
        }

        private void UpdateSwatchColor()
        {
            var res = ColorUtils.GetPixelUnder((int)MarkerScreenX, (int)MarkerScreenY);
            SelectedColor = new SolidColorBrush(res);
        }


        private double _markerX;
        public double MarkerX
        {
            get => _markerX;
            set => SetProperty(ref _markerX , value);
        }
        private double _markerY;
        public double MarkerY
        {
            get => _markerY;
            set => SetProperty(ref _markerY , value);
        }
        private SolidColorBrush? _selectedColor;
        public SolidColorBrush? SelectedColor
        {
            get => _selectedColor;
            set => SetProperty(ref _selectedColor , value);
        }
        
        private double _markerScreenX;
        public double MarkerScreenX
        {
            get => _markerScreenX;
            set => SetProperty(ref _markerScreenX , value);
        }
        private double _markerScreenY;
        public double MarkerScreenY
        {
            get => _markerScreenY;
            set => SetProperty(ref _markerScreenY , value);
        }

        public RelayCommand OkCommand { get; set; }
        public Action? DoneAction;
        public OldColorPickerViewModel()
        {
            GradientBackground = ColorPickerUtils.SetupLinearGradientBackground();
            OkCommand=new RelayCommand(OnOk);
        }

        private void OnOk()
        {
            DoneAction?.Invoke();
        }
    }
}
