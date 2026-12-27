using SEdit.Core;
using Subassembly_Editor.Nodes.Vm;

namespace Subassembly_Editor.Vm
{
    public partial class NodeEditorViewModel
    {
        private void WatchTargets()
        {
            TargetParameters.Renamed += RenameTargetInNodes;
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
            foreach (var node in Nodes.OfType<PointNodeVm>())
            {
                node.OffsetTargets = offsets;
                node.ElevationTargets = elevations;
            }
        }

        private void RenameTargetInNodes(string oldName, string newName)
        {
            _system++;   // not typed by the user: no undo step of its own
            foreach (var node in Nodes.OfType<PointNodeVm>())
            {
                if (node.OffsetTarget == oldName) node.OffsetTarget = newName;
                if (node.ElevationTarget == oldName) node.ElevationTarget = newName;
            }
            _system--;
        }
    }
}