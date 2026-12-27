using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows.Media;
using WPFLib.Common;

namespace Subassembly_Editor.Options
{
    /// <summary>The view model of the preview settings window. Every change is saved.</summary>
    public class PreviewSettings : ViewModelBase
    {
        private PreviewLook _look = new();
        public PreviewLook Look => _look;

        public double MinorSpacing { get => _look.MinorSpacing; set => Set(_look with { MinorSpacing = value }); }
        public double MajorSpacing { get => _look.MajorSpacing; set => Set(_look with { MajorSpacing = value }); }
        public double LinkWidth { get => _look.LinkWidth; set => Set(_look with { LinkWidth = value }); }
        public double PointSize { get => _look.PointSize; set => Set(_look with { PointSize = value }); }
        public double NameSize { get => _look.NameSize; set => Set(_look with { NameSize = value }); }
        public double CodeSize { get => _look.CodeSize; set => Set(_look with { CodeSize = value }); }

        public string BackgroundColor { get => _look.BackgroundColor; set => Set(_look with { BackgroundColor = value }); }
        public string MinorColor { get => _look.MinorColor; set => Set(_look with { MinorColor = value }); }
        public string MajorColor { get => _look.MajorColor; set => Set(_look with { MajorColor = value }); }
        public string XAxisColor { get => _look.XAxisColor; set => Set(_look with { XAxisColor = value }); }
        public string YAxisColor { get => _look.YAxisColor; set => Set(_look with { YAxisColor = value }); }
        public string LinkColor { get => _look.LinkColor; set => Set(_look with { LinkColor = value }); }
        public string PointColor { get => _look.PointColor; set => Set(_look with { PointColor = value }); }
        public string CodeColor { get => _look.CodeColor; set => Set(_look with { CodeColor = value }); }

        public RelayCommand ResetCommand => new(() => Set(new PreviewLook()));

        // the colour square: the parameter is the property name, such as "LinkColor"
        public RelayCommand<string> PickColorCommand => new(name =>
        {
            SolidColorBrush? brush = null;
            if (!new ShowColorBox().ShowColorPicker(ref brush) || brush == null) return;
            GetType().GetProperty(name!)!.SetValue(this, brush.Color.ToString());
        });

        private void Set(PreviewLook look)
        {
            _look = Checked(look, _look);
            OnPropertyChanged("");   // refresh all boxes; a wrong value goes back to the old one
            Save();
        }

        // a wrong number or colour is replaced by the value from 'old'
        private static PreviewLook Checked(PreviewLook look, PreviewLook old)
        {
            static double Number(double value, double other) =>
                value > 0 && double.IsFinite(value) ? value : other;
            static string Colour(string? value, string other) =>
                value != null && Regex.IsMatch(value, "^#([0-9A-Fa-f]{6}|[0-9A-Fa-f]{8})$") ? value : other;

            return look with
            {
                MinorSpacing = Number(look.MinorSpacing, old.MinorSpacing),
                MajorSpacing = Number(look.MajorSpacing, old.MajorSpacing),
                LinkWidth = Number(look.LinkWidth, old.LinkWidth),
                PointSize = Number(look.PointSize, old.PointSize),
                NameSize = Number(look.NameSize, old.NameSize),
                CodeSize = Number(look.CodeSize, old.CodeSize),
                BackgroundColor = Colour(look.BackgroundColor, old.BackgroundColor),
                MinorColor = Colour(look.MinorColor, old.MinorColor),
                MajorColor = Colour(look.MajorColor, old.MajorColor),
                XAxisColor = Colour(look.XAxisColor, old.XAxisColor),
                YAxisColor = Colour(look.YAxisColor, old.YAxisColor),
                LinkColor = Colour(look.LinkColor, old.LinkColor),
                PointColor = Colour(look.PointColor, old.PointColor),
                CodeColor = Colour(look.CodeColor, old.CodeColor)
            };
        }

        // ----- the file -----
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SubassemblyEditor", "preview.json");

        public static PreviewSettings Load()
        {
            var settings = new PreviewSettings();
            if (!File.Exists(FilePath)) return settings;   // first start: defaults
            try
            {
                if (JsonSerializer.Deserialize<PreviewLook>(File.ReadAllText(FilePath)) is { } saved)
                    settings._look = Checked(saved, new PreviewLook());
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                // a broken file: keep the defaults
            }
            return settings;
        }

        private void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                File.WriteAllText(FilePath, JsonSerializer.Serialize(_look));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // the settings still work until the app is closed
            }
        }
    }
}