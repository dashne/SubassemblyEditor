using SEdit.Core;
using Subassembly_Editor.Nodes.Vm;
using Subassembly_Editor.Preview;
using System.Windows.Controls;
using WPFLib.Common;

namespace Subassembly_Editor.Vm
{
    /// <summary>Shapes in the preview: hatching, and picking their links.</summary>
    public partial class SubassemblyEditorViewModel
    {
        private ShapeNodeVm? _picking;   // the shape that is picking links now
        private Result? _shown;          // the run that the preview draws

        public bool IsPickingShape => _picking != null;

        public RelayCommand FinishPickCommand => new(() => _picking?.DonePickingCommand.Execute(null));

        private void PickChanged(ShapeNodeVm shape)
        {
            if (shape.Pick != PickMode.None)
            {
                if (_picking != shape) _picking?.DonePickingCommand.Execute(null);   // only one at a time
                _picking = shape;
                EditingSurface = "";
            }
            else if (_picking == shape) _picking = null;

            OnPropertyChanged(nameof(IsPickingShape));
            _previewRequest++;
            UpdatePreview();
        }

        // a click in the preview while picking
        public RelayCommand<PreviewPick> PickCommand => new(pick =>
        {
            if (_picking is not { } shape || pick == null) return;

            if (shape.Pick == PickMode.Links)
            {
                if (shape.Earlier.Contains(pick.Link)) shape.Choose(pick.Link, !shape.Uses(pick.Link));
                else if (pick.Link.Length > 0) shape.Report($"{pick.Link} is not before this shape");
            }
            else if (_shown is { } result)
            {
                double x = Side.Value == SASide.Left ? -pick.X : pick.X;   // the preview is mirrored
                var links = NamedLinks(result).Where(l => shape.Earlier.Contains(l.Id)).ToList();
                var found = ShapeAreaPicker.PickBoundary(links, PointsByName(result), x, pick.Y);

                if (found.Status == ShapeAreaPicker.PickStatus.Found)
                {
                    shape.Links = string.Join(",", found.LinkIds);
                    shape.Report($"Found: {string.Join(", ", found.LinkIds)}");
                }
                else shape.Report(found.Status == ShapeAreaPicker.PickStatus.NoClosedArea
                    ? "The links do not close any area" : "Click inside a closed area");
            }

            _previewRequest++;
            Rerun();
            UpdatePreview();
        });

        private static List<(string Id, Link Link)> NamedLinks(Result result) =>
            [.. result.Links.Select((link, i) => (i < result.LinkIds.Count ? result.LinkIds[i] : "", link))];

        private static Dictionary<string, SEdit.Core.Point> PointsByName(Result result) =>
            result.Points.Concat(result.AuxiliaryLinkPoints)
                .Concat(result.Links.SelectMany(l => l.PathPoints ?? []))   // the points inside a curve
                .GroupBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Last(), StringComparer.OrdinalIgnoreCase);

        // the closed loops of every shape, as preview points
        private static List<PreviewShape> Shapes(Result result, Dictionary<string, PreviewPoint> points)
        {
            var list = new List<PreviewShape>();
            var byName = PointsByName(result);

            foreach (var shape in result.Shapes)
            {
                var faces = ShapeAreaPicker.FindClosedBoundaries(
                        [.. shape.Links.Select((link, i) => (i.ToString(), link))], byName)
                    .OrderByDescending(f => f.Area).ToList();

                // areas side by side also give their common outline: leave it out
                if (faces.Count > 2 && Math.Abs(faces[0].Area - faces.Skip(1).Sum(f => f.Area)) < 1e-6)
                    faces.RemoveAt(0);

                List<IReadOnlyList<PreviewPoint>> loops =
                    [.. faces.Select(f => (IReadOnlyList<PreviewPoint>)[.. f.Points.Select(p => points[p.Name])])];
                if (loops.Count > 0)
                    list.Add(new(shape.Code, loops, loops.All(l => l.All(p => p.IsBuilt))) { Name = shape.Name });
            }
            return list;
        }
    }
}