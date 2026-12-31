using NodeGraph.Nodes;
using System.Windows;
using WPFLib.Common;
using Point = System.Windows.Point;

namespace NodeGraph.Editor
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

        public RelayCommand PasteCommand => new(() => Paste(MousePoint));   // Ctrl+V
        public RelayCommand PasteAtMenuCommand => new(() => Paste(MenuPoint));

        public bool CanPaste => _clipboard != null;
        public void RefreshPaste()   // when a menu opens
        {
            OnPropertyChanged(nameof(CanPaste));
            OnPropertyChanged(nameof(MenuEntries));
        }

        // the top-left of the group goes to 'point'
        private void Paste(Point point)
        {
            if (_clipboard is not { } clip) return;

            var corner = new Point(clip.Nodes.Min(n => n.Location.X), clip.Nodes.Min(n => n.Location.Y));
            Insert(clip, point - corner);
        }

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
        protected virtual void Rename(List<NodeVm> copies)
        {
            foreach (var node in copies) Renumber(node, copies);
        }

        // true if the name was taken and the node got a new number
        protected bool Renumber(NodeVm node, List<NodeVm> copies)
        {
            var prefix = node.Title.TrimEnd("0123456789".ToCharArray());
            if (!int.TryParse(node.Title[prefix.Length..], out int first)) return false;   // "Math" has no number

            bool taken = Nodes.Any(other => NumberedWith(prefix).Any(start =>
                other.Title.StartsWith(start) && int.TryParse(other.Title[start.Length..], out int n)
                && n < first + node.Numbers && first < n + other.Numbers));
            if (!taken) return false;   // free (after Cut)

            node.Title = NextTitle(prefix, copies);
            return true;
        }
    }
}