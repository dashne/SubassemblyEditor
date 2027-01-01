using NodeGraph.Nodes;
using System.Windows;
using WPFLib.Common;
using Point = System.Windows.Point;

namespace NodeGraph.Editor
{
    public partial class NodeEditorViewModel
    {
        private sealed record Clip(List<NodeVm> Nodes, List<LinkVm> Flow, List<DataLinkVm> Data,
                                   List<ClipGroup> Groups);
        private sealed record ClipGroup(string Title, bool IsFolded, List<int> Nodes, int? Parent);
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
                Insert(new Clip(selected, Links.ToList(), DataLinks.ToList(), GroupsIn(selected)), new Vector(40, 40));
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
            var groups = new List<GroupState>();
            foreach (var g in source.Groups)
                groups.Add(new GroupState(new GroupVm(this, g.Title), g.Nodes.Select(i => copy.Nodes[i]).ToList(),
                                          g.IsFolded, g.Parent is { } p ? groups[p].Group : null));

            _history.Do(
                redo: () =>
                {
                    Restore(copy.Nodes, copy.Flow, data);
                    if (groups.Count > 0) LoadGroups([.. Snapshot(), .. groups]);
                },
                undo: () =>
                {
                    if (groups.Count > 0) LoadGroups(Snapshot().Where(s => !groups.Any(g => g.Group == s.Group)).ToList());
                    foreach (var node in copy.Nodes) RemoveNode(node);
                });
        }

        private void Copy()
        {
            var selected = Nodes.Where(n => n.IsSelected).ToList();
            if (selected.Count > 0)
                _clipboard = Duplicate(selected, Links, DataLinks) with { Groups = GroupsIn(selected) };
        }

        // the groups that are copied completely, as places in the list of copied nodes
        private List<ClipGroup> GroupsIn(List<NodeVm> nodes)
        {
            // outer ones first, so a parent is already in the list
            var copied = Groups.Where(g => g.Live is { Count: > 0 } live && live.All(nodes.Contains)).ToList();
            return copied.Select(g => new ClipGroup(g.Title, g.IsFolded,
                g.Live.Select(n => nodes.IndexOf(n)).ToList(),
                g.Parent != null && copied.Contains(g.Parent) ? copied.IndexOf(g.Parent) : null)).ToList();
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

            return new Clip(nodes.Select(n => map[n]).ToList(), flow, data, []);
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

            bool taken = IsTaken(prefix, first, node.Numbers, node);
            if (!taken) return false;   // free (after Cut)

            node.Title = NextTitle(prefix, copies);
            return true;
        }
    }
}