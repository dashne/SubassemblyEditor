using SEdit.Core;
using Subassembly_Editor.Debugging;
using Subassembly_Editor.Preview;

namespace Subassembly_Editor.Vm
{
    public partial class NodeEditorViewModel
    {
        private PreviewScene _scene = PreviewScene.Empty;
        private string _previewError = "";
        private int _previewRequest;

        public PreviewScene Scene { get => _scene; private set => SetProperty(ref _scene, value); }
        public string PreviewError { get => _previewError; private set => SetProperty(ref _previewError, value); }

        // these change only the screen, not the result
        private static readonly HashSet<string> ScreenOnly =
        [
            "Location", "FlowInPoint", "FlowOutPoint", "FlowNoPoint", "IsSelected", "IsExpanded",
            "IsFlowInConnected", "IsFlowOutConnected", "IsFlowNoConnected", "DebugState", "DebugText",
            "Summary", "Points", "ReferencePoints", "Warning", "HasWarning", "CanAddLink", "HasLink","OffsetTargets",
            "ElevationTargets", "SurfaceTargets",
        ];

        // wait until the changes stop, then run and draw once
        private async void RequestPreview()
        {
            int mine = ++_previewRequest;

            // no UI thread (tests): do it at once
            if (SynchronizationContext.Current != null)
                await Task.Delay(_run != null && !_stale ? 1 : 250);   // debug steps must feel instant

            if (mine != _previewRequest) return;   // a newer request wins
            Rerun();                               // only does something after an edit while debugging
            UpdatePreview();
        }

        // the surface targets that are switched on, at the same height the run uses
        private List<PreviewSurface> Surfaces()
        {
            var baseline = Baseline();
            return [.. TargetParameters.Models
                .Where(t => t.IsEnabled && t.Type == SEdit.Core.TargetParameterType.Surface)
                .Select(t => new PreviewSurface(t.DisplayName is { Length: > 0 } shown ? shown : t.Name, baseline.YOf(t.Value)))];
        }

        // Core gives the Origin an empty name
        private static string Named(string point) => point.Length == 0 ? "Origin" : point;

        private void UpdatePreview()
        {
            var run = _run;
            if (run == null && FindStart() is { } start) run = Run(start);

            UpdateProblems(run);
            PreviewError = run == null ? "" : run.Error.Length > 0 ? run.Error : run.Issues;
            if (run?.Result is not { } result)
            {
                Scene = PreviewScene.Empty;
                return;
            }

            // while debugging, only the points up to the current step are "built"
            var values = DebugValues;
            bool debugging = _run != null && _step >= 0;
            var built = values.Select(v => v.Name).ToHashSet();
            var newest = values.FirstOrDefault(v => v.IsNew)?.Name;

            var points = new Dictionary<string, PreviewPoint>(StringComparer.OrdinalIgnoreCase)
            {
                ["Origin"] = new("Origin", 0, 0)
            };
            bool left = Side.Value == SEdit.Core.SASide.Left;
            foreach (var p in result.Points)
                points[p.Name] = new(p.Name, left ? -p.X : p.X, p.Y, !debugging || built.Contains(p.Name), p.Name == newest);
            var links = new List<PreviewLink>();
            foreach (var link in result.Links)
                if (points.TryGetValue(Named(link.Start), out var from) && points.TryGetValue(Named(link.End), out var to))
                    links.Add(new(from, to, link.Code, from.IsBuilt && to.IsBuilt));

            //Scene = new([.. points.Values], links) { Surfaces = Surfaces() };
            Scene = PreviewScene.Empty with { Guides = Guides() };
        }

        // where the baseline and the targets are, measured from your origin
        private List<PreviewGuide> Guides()
        {
            double offset = PreviewData.OriginOffset;
            double height = PreviewData.Elevation + PreviewData.OriginHeight;

            var guides = new List<PreviewGuide>();
            if (offset != 0) guides.Add(new("Baseline", -offset, true, "#7C8CFF"));

            foreach (var t in TargetParameters.Models.Where(t => t.IsEnabled))
            {
                string label = FormattableString.Invariant($"{t.Name} ({t.Value:0.###})");
                guides.Add(t.Type switch
                {
                    TargetParameterType.Offset => new(label, t.Value - offset, true, "#E0B040"),
                    TargetParameterType.Elevation => new(label, t.Value - height, false, "#E0B040"),
                    //_ => new(label, t.Value - height, false, "#48C4AD")   // flat surface
                    _ => new(label, t.Value - height, false, "#48C4AD", IsSurface: true)   // flat surface
                });
            }
            return guides;
        }
    }
}