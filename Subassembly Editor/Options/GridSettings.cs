using System.IO;
using System.Text.Json;
using WPFLib.Common;

namespace Subassembly_Editor.Options
{
    /// <summary>Grid spacing of the preview and of the node editor. Saved for the next start.</summary>
    public class GridSettings : ViewModelBase
    {
        // preview: in drawing units
        private double _previewMinor = 1, _previewMajor = 5;
        // node editor: in pixels at 100% zoom
        private double _nodeMinor = 20, _nodeMajor = 100;

        public double PreviewMinor { get => _previewMinor; set => Change(ref _previewMinor, value, nameof(PreviewMinor)); }
        public double PreviewMajor { get => _previewMajor; set => Change(ref _previewMajor, value, nameof(PreviewMajor)); }
        public double NodeMinor { get => _nodeMinor; set => Change(ref _nodeMinor, value, nameof(NodeMinor)); }
        public double NodeMajor { get => _nodeMajor; set => Change(ref _nodeMajor, value, nameof(NodeMajor)); }

        // only numbers above zero; a wrong one puts the old value back in the box
        private void Change(ref double field, double value, string name)
        {
            if (!IsGood(value)) { OnPropertyChanged(name); return; }
            SetProperty(ref field, value, name);
            Save();
        }

        private static bool IsGood(double value) => value > 0 && double.IsFinite(value);

        // ----- the file -----
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SubassemblyEditor", "settings.json");

        private sealed record Data(double PreviewMinor, double PreviewMajor, double NodeMinor, double NodeMajor);

        public static GridSettings Load()
        {
            var settings = new GridSettings();
            if (!File.Exists(FilePath)) return settings;   // first start: normal values
            try
            {
                if (JsonSerializer.Deserialize<Data>(File.ReadAllText(FilePath)) is { } d)
                {
                    // fields, not properties: loading must not save
                    if (IsGood(d.PreviewMinor)) settings._previewMinor = d.PreviewMinor;
                    if (IsGood(d.PreviewMajor)) settings._previewMajor = d.PreviewMajor;
                    if (IsGood(d.NodeMinor)) settings._nodeMinor = d.NodeMinor;
                    if (IsGood(d.NodeMajor)) settings._nodeMajor = d.NodeMajor;
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                // a broken file: keep the normal values
            }
            return settings;
        }

        private void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                File.WriteAllText(FilePath,
                    JsonSerializer.Serialize(new Data(PreviewMinor, PreviewMajor, NodeMinor, NodeMajor)));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // the settings still work until the app is closed
            }
        }
    }
}