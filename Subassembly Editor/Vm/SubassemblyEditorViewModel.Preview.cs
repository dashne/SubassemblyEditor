using SEdit.Core;
using Subassembly_Editor.Debugging;
using Subassembly_Editor.Preview;
using System.Globalization;
using System.Windows.Controls;
using WPFLib.Common;

namespace Subassembly_Editor.Vm
{
    public partial class SubassemblyEditorViewModel
    {
        private PreviewScene _scene = PreviewScene.Empty;
        private string _previewError = "";
        private int _previewRequest;

        public PreviewScene Scene { get => _scene; private set => SetProperty(ref _scene, value); }
        public string PreviewError { get => _previewError; private set => SetProperty(ref _previewError, value); }

        private bool _isLayoutMode;

        /// <summary>The preview and the debugger run as Composer's Layout mode: no targets. Not saved, not exported.</summary>
        public bool IsLayoutMode
        {
            get => _isLayoutMode;
            set
            {
                if (value == _isLayoutMode) return;
                SetProperty(ref _isLayoutMode, value);
                GraphChanged();   // run and draw again
            }
        }

        // these change only the screen, not the result
        private static readonly HashSet<string> ScreenOnly =
        [
            "Location", "FlowInPoint", "FlowOutPoint", "FlowNoPoint", "IsSelected", "IsExpanded",
            "IsFlowInConnected", "IsFlowOutConnected", "IsFlowNoConnected", "DebugState", "DebugText",
            "Summary", "Points", "ReferencePoints", "Warning", "HasWarning", "CanAddLink", "HasLink","OffsetTargets", "ShowsLinkOutput",
            "ElevationTargets", "SurfaceTargets", "IsFolded",
            "Pick", "PickMessage", "IsPickingArea", "IsPickingLinks", "LinkChoices", "ChosenText",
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
            List<PreviewSurface> list = [.. TargetParameters.Models
                .Where(t => !IsLayoutMode && t.IsEnabled && t.Type == SEdit.Core.TargetParameterType.Surface)
                .Select(t => new PreviewSurface(t.DisplayName is { Length: > 0 } shown ? shown : t.Name, baseline.YOf(t.Value))
                {
                    Target = t.Name,
                    Vertices = [.. (t.SurfaceVertices ?? []).Select(v =>
                        new PreviewVertex(v.Id, v.X - PreviewData.OriginOffset, baseline.YOf(v.Y)))]
                })];
            // the edited surface was deleted or switched off
            if (IsEditingSurface && list.All(s => s.Target != EditingSurface)) EditingSurface = "";
            return list;
        }

        // Core gives the Origin an empty name
        private static string Named(string point) => point.Length == 0 ? "Origin" : point;

        private void UpdatePreview()
        {
            var run = _run;
            if (run == null && FindStart() is { } start) run = Run(start);

            UpdateProblems(run);
            UpdateEvents(run);
            _shown = run?.Result;
            if (_picking != null && !Nodes.Contains(_picking)) _picking.DonePickingCommand.Execute(null);
            PreviewError = run == null ? "" : run.Error.Length > 0 ? run.Error : run.Issues;
            if (run?.Result is not { } result)
            {
                // no points yet (or the run failed): the targets still show
                Scene = PreviewScene.Empty with { Guides = Guides(), Surfaces = Surfaces() };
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
            foreach (var p in result.Points.Concat(result.AuxiliaryPoints))
                points[p.Name] = new(p.Name, left ? -p.X : p.X, p.Y, !debugging || built.Contains(p.Name), p.Name == newest)
                {
                    IsAuxiliary = result.AuxiliaryPoints.Any(aux => aux.Name == p.Name),
                    Code = p.Code ?? ""
                };
            var links = new List<PreviewLink>();
            var bends = new List<PreviewPoint>();   // where a link follows a surface; not drawn as points

            // the straight pieces of a link; a surface link has more than one
            IEnumerable<(PreviewPoint Start, PreviewPoint End, bool Middle)> Pieces(SEdit.Core.Link link)
            {
                if (!points.TryGetValue(Named(link.Start), out var from) || !points.TryGetValue(Named(link.End), out var to))
                    yield break;

                var path = (link.PathPoints ?? [])
                    .Select(p => new PreviewPoint(p.Name, left ? -p.X : p.X, p.Y, from.IsBuilt && to.IsBuilt)).ToList();
                bends.AddRange(path);

                List<PreviewPoint> chain = [from, .. path, to];
                for (int i = 0; i + 1 < chain.Count; i++)
                    yield return (chain[i], chain[i + 1], i == (chain.Count - 2) / 2);
            }

            foreach (var (id, link) in NamedLinks(result))
                foreach (var (a, b, middle) in Pieces(link))
                    links.Add(new(a, b, middle ? link.Code : "", a.IsBuilt && b.IsBuilt)
                    {
                        Name = id,
                        Label = middle ? id : "",
                        IsChosen = _picking?.Uses(id) == true
                    });

            foreach (var (link, i) in result.AuxiliaryLinks.Select((link, i) => (link, i)))   // no code, drawn dashed
                foreach (var (a, b, middle) in Pieces(link))
                    links.Add(new(a, b, "", a.IsBuilt && b.IsBuilt)
                    {
                        IsAuxiliary = true,
                        Label = middle && i < result.AuxiliaryLinkIds.Count ? result.AuxiliaryLinkIds[i] : ""
                    });

            PreviewSettings.ShowUsedCodes(result.Shapes.Select(shape => shape.Code));

            List<PreviewPoint> drawn = [.. points.Values];
            foreach (var bend in bends) points.TryAdd(bend.Name, bend);   // the shapes need them

            Scene = new(drawn, links)
            {
                Guides = Guides(),
                Surfaces = Surfaces(),
                Shapes = Shapes(result, points),
                Pick = _picking?.Pick ?? PickMode.None
            };
        }

        // where the baseline and the targets are, measured from your origin
        private List<PreviewGuide> Guides()
        {
            double offset = PreviewData.OriginOffset;
            double height = PreviewData.Elevation + PreviewData.OriginHeight;

            var guides = new List<PreviewGuide>();
            if (offset != 0) guides.Add(new("Baseline", -offset, true, "#7C8CFF"));

            foreach (var t in TargetParameters.Models
             .Where(t => !IsLayoutMode && t.IsEnabled && t.Type != TargetParameterType.Surface))
            {
                string label = FormattableString.Invariant($"{t.Name} ({t.Value:0.###})");
                guides.Add((t.Type == TargetParameterType.Offset
                        ? new PreviewGuide(label, t.Value - offset, true, "#E0B040")
                        : new PreviewGuide(label, t.Value - height, false, "#E0B040")) with
                { Target = t.Name });
            }
            return guides;
        }

        // the targets as they were when the drag started (null = not dragging)
        private List<TargetParameter>? _beforeDrag;

        // the reverse of Guides(): from the place in the preview back to the target value
        public RelayCommand<TargetDrag> MoveTargetCommand => new(drag =>
        {
            if (TargetParameters.Items.FirstOrDefault(i => i.Name == drag.Target) is not { } row) return;

            double shift = row.Type == TargetParameterType.Offset
                ? PreviewData.OriginOffset
                : PreviewData.Elevation + PreviewData.OriginHeight;
            string value = Math.Round(drag.Position + shift, 3).ToString(CultureInfo.InvariantCulture);
            if (value == row.ValueText) return;

            _beforeDrag ??= _targets;
            row.ValueText = value;

            // draw now: the normal delayed preview would wait until the mouse stops
            _previewRequest++;
            Rerun();
            UpdatePreview();
        });

        // the whole drag is ONE undo step
        public RelayCommand EndTargetDragCommand => new(() =>
        {
            if (_beforeDrag is not { } before) return;
            _beforeDrag = null;

            var after = _targets;
            if (!before.SequenceEqual(after))
                _history.Add(redo: () => LoadTargets(after), undo: () => LoadTargets(before));
        });
    }
}