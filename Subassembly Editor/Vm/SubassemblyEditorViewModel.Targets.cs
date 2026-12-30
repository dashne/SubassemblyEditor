using SEdit.Core;
using Subassembly_Editor.Nodes.Vm;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Subassembly_Editor.Vm
{
    public partial class SubassemblyEditorViewModel
    {
        private void WatchTargets()
        {
            Parameters.TargetNames = () => TargetParameters.Models.Select(t => t.Name);
            TargetParameters.Changed += RefreshTargets;
            Nodes.CollectionChanged += (_, _) => RefreshTargets();   // a new node needs the lists
            RefreshTargets();
        }

        private void RefreshTargets()
        {
            string[] Names(TargetParameterType type) =>
                [PointNodeVm.NoTarget, .. TargetParameters.Models.Where(t => t.Type == type).Select(t => t.Name)];

            var offsets = Names(TargetParameterType.Offset);
            var elevations = Names(TargetParameterType.Elevation);
            var surfaces = Names(TargetParameterType.Surface);
            foreach (var node in Nodes.OfType<PointNodeVm>())
            {
                node.OffsetTargets = offsets;
                node.ElevationTargets = elevations;
                node.SurfaceTargets = surfaces;
            }
        }

        // the new name goes into the drop-downs AND into expressions such as Target.Offset
        private List<FieldChange> RenameTargetInNodes(string oldName, string newName)
        {
            // a whole word, not inside "quotes"
            var inFormula = new Regex($@"""[^""]*""|(?<![\w.]){Regex.Escape(oldName)}(?![\w(])", RegexOptions.IgnoreCase);

            var changes = new List<FieldChange>();
            _system++;   // not typed by the user: no undo step of its own
            foreach (var node in Nodes)
                foreach (var field in node.GetType().GetProperties())
                {
                    bool dropDown = field.Name is nameof(PointNodeVm.OffsetTarget) or nameof(PointNodeVm.ElevationTarget)
                        or nameof(PointNodeVm.SurfaceTarget);
                    if (!dropDown && !field.IsDefined(typeof(FormulaAttribute))) continue;

                    var before = (string)field.GetValue(node)!;
                    var after = dropDown
                        ? before == oldName ? newName : before
                        : inFormula.Replace(before, m => m.Value.StartsWith('"') ? m.Value : newName);
                    if (after == before) continue;

                    field.SetValue(node, after);
                    changes.Add(new FieldChange(node, field, before, after));
                }
            _system--;
            return changes;
        }
    }
}