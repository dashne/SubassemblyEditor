using WPFLib.Common;

namespace WPFLib.CustomControls
{
    public class SelectionBarViewModel : Bindable
    {
        public Action? OnAllSelect { get; set; }
        public Action? OnNoneSelect { get; set; }
        public Action? OnUpSelect { get; set; }
        public Action? OnDownSelect { get; set; }
        private bool _orientation;

        public bool Orientation
        {
            get => _orientation;
            set => SetProperty(ref _orientation, value);
        }

        public RelayCommand SelectAllCommand  { get; set; }
        public RelayCommand SelectNoneCommand { get; set; }
        public RelayCommand SelectUpCommand   { get; set; }
        public RelayCommand SelectDownCommand { get; set; }

        public SelectionBarViewModel()
        {
            SelectAllCommand = new RelayCommand(OnAllSelect);
            SelectNoneCommand= new RelayCommand(OnNoneSelect);
            SelectUpCommand  = new RelayCommand(OnUpSelect);
            SelectDownCommand = new RelayCommand(OnDownSelect);
        }
    }
}
