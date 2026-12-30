using WPFLib.Common;

namespace Subassembly_Editor.Options
{
    /// <summary>One row of the shape colour list: a code and its colour.</summary>
    public class HatchColorVm(string code, PreviewSettings? settings = null) : ViewModelBase
    {
        public string Code { get; } = code;
        public string Label => Code.Length == 0 ? "No code" : Code;

        public string Color
        {
            get => settings?.Look.HatchColor(Code) ?? "#9CCC65";
            set => settings?.SetHatchColor(Code, value);
        }

        // only a colour that you chose can be removed; "No code" always stays
        public bool CanRemove => Code.Length > 0 && settings?.HasHatchColor(Code) == true;

        public RelayCommand PickCommand => new(() =>
        {
            if (PreviewSettings.AskColor() is { } color) Color = color;
        });

        public RelayCommand RemoveCommand => new(() => settings?.RemoveHatchColor(Code));

        public void Refresh()
        {
            OnPropertyChanged(nameof(Color));
            OnPropertyChanged(nameof(CanRemove));
        }
    }
}