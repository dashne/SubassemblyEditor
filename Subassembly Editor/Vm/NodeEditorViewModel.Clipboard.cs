using Subassembly_Editor.Nodes.Vm;
using System.Windows;
using WPFLib.Common;
using WPFLib.CustomClasses;

namespace Subassembly_Editor.Vm
{
    public partial class NodeEditorViewModel
    {
        private sealed record Clip(List<NodeVm> Nodes, List<LinkVm> Flow, List<DataLinkVm> Data);
        private static Clip? _clipboard;

        public Point MousePoint { get; set; }   // canvas position, for paste

        public RelayCommand CopyCommand => new(() => Copy());
        public RelayCommand CutCommand => new(() =>
        {
            Copy();
            DeleteSelectedCommand.Execute(null);
        });

		public RelayCommand PasteCommand => new(() =>
        {
            if (_clipboard is not { } clip) return;

            // the top-left of the group goes to the mouse
            var corner = new Point(clip.Nodes.Min(n => n.Location.X), clip.Nodes.Min(n => n.Location.Y));
            Insert(clip, MousePoint - corner);
        });

        public RelayCommand DuplicateCommand => new(() =>
        {
            var selected = Nodes.Where(n => n.IsSelected).ToList();
            if (selected.Count > 0)
                Insert(new Clip(selected, Links.ToList(), DataLinks.ToList()), new Vector(40, 40));
        });

        // add a copy of the nodes, moved by 'offset', as one undo step
        private void Insert(Clip source, Vector offset)
        {
            var copy = Duplicate(source.Nodes, source.Flow, source.Data);

            foreach (var node in Nodes) node.IsSelected = false;
            foreach (var node in copy.Nodes)
            {
                node.Location += offset;
                node.IsSelected = true;
            }
            Rename(copy.Nodes);

            var data = copy.Data.Select(wire => (wire, int.MaxValue)).ToList();
            _history.Do(
                redo: () => Restore(copy.Nodes, copy.Flow, data),
                undo: () => { foreach (var node in copy.Nodes) RemoveNode(node); });
        }

		private void Copy()
        {
            var selected = Nodes.Where(n => n.IsSelected).ToList();
            if (selected.Count > 0) _clipboard = Duplicate(selected, Links, DataLinks);
        }

        // copies the nodes and the wires BETWEEN them
        private static Clip Duplicate(List<NodeVm> nodes, IEnumerable<LinkVm> links, IEnumerable<DataLinkVm> wires)
        {
            var map = nodes.ToDictionary(n => n, n => n.Clone());

            var flow = links.Where(l => map.ContainsKey(l.From) && map.ContainsKey(l.To))
                .Select(l => new LinkVm(map[l.From], map[l.To], l.IsNo)).ToList();

            var data = wires.Where(w => map.ContainsKey(w.From.Node) && map.ContainsKey(w.To.Node))
                .Select(w => new DataLinkVm(map[w.From.Node].SamePin(w.From), map[w.To.Node].SamePin(w.To)))
                .ToList();

            return new Clip([.. map.Values], flow, data);
        }

        // two nodes can't have the same name
        private void Rename(List<NodeVm> copies)
        {
            var newNames = new Dictionary<string, string>();   // "P2" -> "P5"

            foreach (var node in copies)
            {
                if (!Nodes.Any(n => n.Title == node.Title)) continue;   // free (after Cut)
                var prefix = node.Title.TrimEnd("0123456789".ToCharArray());
                if (prefix == node.Title) continue;                     // "Math" has no number

                var old = node.OutputText;
                node.Title = NextTitle(prefix, copies);
                if (node is PointNodeVm) newNames[old] = node.OutputText;
            }

            // copied points must use the new names of each other
            foreach (var point in copies.OfType<PointNodeVm>())
            {
                if (newNames.TryGetValue(point.From, out var from)) point.From = from;
                if (newNames.TryGetValue(point.ReferencePoint, out var reference)) point.ReferencePoint = reference;
                if (newNames.TryGetValue(point.DestinationPoint, out var to)) point.DestinationPoint = to;
            }
            foreach (var link in copies.OfType<LinkNodeVm>())
            {
                if (newNames.TryGetValue(link.Start, out var start)) link.Start = start;
                if (newNames.TryGetValue(link.End, out var end)) link.End = end;
            }
        }
    }
}