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

        public bool ShowGrid { get => _look.ShowGrid; set => Set(_look with { ShowGrid = value }); }
        public bool ShowPointNames { get => _look.ShowPointNames; set => Set(_look with { ShowPointNames = value }); }
        public bool ShowPointCodes { get => _look.ShowPointCodes; set => Set(_look with { ShowPointCodes = value }); }
        public bool ShowLinkNames { get => _look.ShowLinkNames; set => Set(_look with { ShowLinkNames = value }); }
        public bool ShowLinkCodes { get => _look.ShowLinkCodes; set => Set(_look with { ShowLinkCodes = value }); }
        public bool ShowShapeNames { get => _look.ShowShapeNames; set => Set(_look with { ShowShapeNames = value }); }
        public bool ShowShapeCodes { get => _look.ShowShapeCodes; set => Set(_look with { ShowShapeCodes = value }); }
        public double MinorSpacing { get => _look.MinorSpacing; set => Set(_look with { MinorSpacing = value }); }
        public double MajorSpacing { get => _look.MajorSpacing; set => Set(_look with { MajorSpacing = value }); }
        public double LinkWidth { get => _look.LinkWidth; set => Set(_look with { LinkWidth = value }); }
        public double PointSize { get => _look.PointSize; set => Set(_look with { PointSize = value }); }
        public double AuxLinkWidth { get => _look.AuxLinkWidth; set => Set(_look with { AuxLinkWidth = value }); }
        public double AuxPointSize { get => _look.AuxPointSize; set => Set(_look with { AuxPointSize = value }); }
        public string AuxLinkColor { get => _look.AuxLinkColor; set => Set(_look with { AuxLinkColor = value }); }
        public string AuxPointColor { get => _look.AuxPointColor; set => Set(_look with { AuxPointColor = value }); }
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

        public double HatchOpacity { get => _look.HatchOpacity; set => Set(_look with { HatchOpacity = value }); }

        // ----- shape colours -----
        private IReadOnlyList<string> _usedCodes = [];
        private IReadOnlyList<HatchColorVm>? _hatchColors;

        // "No code" first, then the codes you gave a colour and the codes of your shapes
        public IReadOnlyList<HatchColorVm> HatchColors => _hatchColors ??= MakeRows();

        public void ShowUsedCodes(IEnumerable<string> codeLists)
        {
            _usedCodes = [.. codeLists.SelectMany(PreviewLook.Codes)];
            RefreshRows();
        }

        public bool HasHatchColor(string code) => _look.HatchColorByCode.Keys.Any(k => Same(k, code));

        public void SetHatchColor(string code, string color) => Set(_look with
        {
            HatchColorByCode = new Dictionary<string, string>(Without(code)) { [code] = color }
        });

        public void RemoveHatchColor(string code) => Set(_look with { HatchColorByCode = Without(code) });

        private static bool Same(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase);

        private Dictionary<string, string> Without(string code) =>
            _look.HatchColorByCode.Where(x => !Same(x.Key, code)).ToDictionary(x => x.Key, x => x.Value);

        private List<HatchColorVm> MakeRows() =>
            [.. _look.HatchColorByCode.Keys.Concat(_usedCodes).Append("")
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Order(StringComparer.OrdinalIgnoreCase)          // "" sorts first
                    .Select(code => new HatchColorVm(code, this))];

        // the rows are made again only when the codes change
        private void RefreshRows()
        {
            var rows = MakeRows();
            if (_hatchColors == null || !rows.Select(r => r.Code).SequenceEqual(_hatchColors.Select(r => r.Code)))
            {
                _hatchColors = rows;
                OnPropertyChanged(nameof(HatchColors));
            }
            else foreach (var row in _hatchColors) row.Refresh();
        }

        // the colour picker; null when you cancel
        public static string? AskColor()
        {
            SolidColorBrush? brush = null;
            return new ShowColorBox().ShowColorPicker(ref brush) ? brush?.Color.ToString() : null;
        }

        // only for the designer
        public static IReadOnlyList<HatchColorVm> SampleColors { get; } = [new(""), new("Pave"), new("Base")];

        public RelayCommand ResetCommand => new(() => Set(new PreviewLook()));

        // the colour square: the parameter is the property name, such as "LinkColor"
        public RelayCommand<string> PickColorCommand => new(name =>
        {
            if (AskColor() is { } color) GetType().GetProperty(name!)!.SetValue(this, color);
        });

        private void Set(PreviewLook look)
        {
            _look = Checked(look, _look);
            OnPropertyChanged("");   // refresh all boxes; a wrong value goes back to the old one
            RefreshRows();
            Save();
        }

        // a wrong number or colour is replaced by the value from 'old'
        private static PreviewLook Checked(PreviewLook look, PreviewLook old)
        {
            static double Number(double value, double other) =>
                value > 0 && double.IsFinite(value) ? value : other;
            static bool IsColour(string? value) =>
                value != null && Regex.IsMatch(value, "^#([0-9A-Fa-f]{6}|[0-9A-Fa-f]{8})$");
            static string Colour(string? value, string other) => IsColour(value) ? value! : other;

            // every code keeps a good colour, and "No code" is always there
            var hatch = new Dictionary<string, string>();
            foreach (var (code, color) in look.HatchColorByCode ?? old.HatchColorByCode)
                if (IsColour(color)) hatch[code] = color;
                else if (old.HatchColorByCode.TryGetValue(code, out var before)) hatch[code] = before;
            if (!hatch.ContainsKey("")) hatch[""] = old.HatchColorByCode.GetValueOrDefault("", "#9CCC65");

            return look with
            {
                MinorSpacing = Number(look.MinorSpacing, old.MinorSpacing),
                MajorSpacing = Number(look.MajorSpacing, old.MajorSpacing),
                LinkWidth = Number(look.LinkWidth, old.LinkWidth),
                PointSize = Number(look.PointSize, old.PointSize),
                AuxLinkWidth = Number(look.AuxLinkWidth, old.AuxLinkWidth),
                AuxPointSize = Number(look.AuxPointSize, old.AuxPointSize),
                AuxLinkColor = Colour(look.AuxLinkColor, old.AuxLinkColor),
                AuxPointColor = Colour(look.AuxPointColor, old.AuxPointColor),
                NameSize = Number(look.NameSize, old.NameSize),
                CodeSize = Number(look.CodeSize, old.CodeSize),
                BackgroundColor = Colour(look.BackgroundColor, old.BackgroundColor),
                MinorColor = Colour(look.MinorColor, old.MinorColor),
                MajorColor = Colour(look.MajorColor, old.MajorColor),
                XAxisColor = Colour(look.XAxisColor, old.XAxisColor),
                YAxisColor = Colour(look.YAxisColor, old.YAxisColor),
                LinkColor = Colour(look.LinkColor, old.LinkColor),
                PointColor = Colour(look.PointColor, old.PointColor),
                CodeColor = Colour(look.CodeColor, old.CodeColor),
                HatchColorByCode = hatch,
                HatchOpacity = Math.Min(Number(look.HatchOpacity, old.HatchOpacity), 1)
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