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
        private sealed record ClipGroup(string Title, List<int> Nodes, int? Parent, Point Location);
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
            RefreshMenu();
        }

        // the top-left of what was copied goes to 'point'
        private void Paste(Point point)
        {
            if (_clipboard is not { } clip) return;

            var inner = clip.Groups.SelectMany(g => g.Nodes).ToHashSet();
            var places = clip.Nodes.Where((_, i) => !inner.Contains(i)).Select(n => n.Location)
                .Concat(clip.Groups.Where(g => g.Parent == null).Select(g => g.Location)).ToList();
            if (places.Count == 0) return;

            Insert(clip, point - new Point(places.Min(p => p.X), places.Min(p => p.Y)));
        }

        public RelayCommand DuplicateCommand => new(() =>
        {
            if (Selected() is { } clip) Insert(clip, new Vector(40, 40));
        });

        // add a copy of the clip to the open page, moved by 'offset', as one undo step
        private void Insert(Clip source, Vector offset)
        {
            var copy = Duplicate(source.Nodes, source.Flow, source.Data);
            var inner = source.Groups.SelectMany(g => g.Nodes).ToHashSet();

            // only what is on the page moves; inside a box everything stays as it was
            var shown = copy.Nodes.Where((_, i) => !inner.Contains(i)).ToList();
            foreach (var node in shown) node.Location += offset;
            Rename(copy.Nodes);

            var page = CurrentGroup;
            var groups = new List<GroupState>();
            var boxes = new List<GroupVm>();
            foreach (var g in source.Groups)
            {
                var group = new GroupVm(this, g.Title, g.Parent == null ? g.Location + offset : g.Location);
                if (g.Parent == null) boxes.Add(group);
                groups.Add(new GroupState(group, g.Nodes.Select(i => copy.Nodes[i]).ToList(),
                                          g.Parent is { } p ? groups[p].Group : page));
            }

            ClearSelection();
            var data = copy.Data.Select(wire => (wire, int.MaxValue)).ToList();

            _history.Do(
                redo: () =>
                {
                    foreach (var node in copy.Nodes) Join(node, page);
                    if (groups.Count > 0) LoadGroups([.. Snapshot(), .. groups]);
                    Restore(copy.Nodes, copy.Flow, data);
                },
                undo: () =>
                {
                    foreach (var node in copy.Nodes) RemoveNode(node);
                    if (groups.Count > 0) LoadGroups(Snapshot().Where(s => !groups.Any(g => g.Group == s.Group)).ToList());
                });

            foreach (var node in shown) node.IsSelected = true;
            foreach (var box in boxes) box.IsSelected = true;
        }

        private void Copy()
        {
            if (Selected() is { } clip) _clipboard = clip;
        }

        // a copy of the selected nodes and boxes; null when nothing is selected
        private Clip? Selected()
        {
            var boxes = SelectedGroups;
            var picked = Nodes.Where(n => n.IsSelected).Concat(boxes.SelectMany(g => g.Live)).ToList();
            if (picked.Count == 0 && boxes.Count == 0) return null;

            // the boxes and every group inside them; outer ones first
            var copied = Groups.Where(g => PageOf(g).Any(boxes.Contains)).ToList();
            var groups = copied.Select(g => new ClipGroup(g.Title,
                g.Live.Select(n => picked.IndexOf(n)).ToList(),
                boxes.Contains(g) ? null : copied.IndexOf(g.Parent!), g.Location)).ToList();

            return Duplicate(picked, Links, DataLinks) with { Groups = groups };
        }

        // copies the nodes and the wires BETWEEN them
        private static Clip Duplicate(List<NodeVm> nodes, IEnumerable<LinkVm> links, IEnumerable<DataLinkVm> wires)
        {
            var map = nodes.ToDictionary(n => n, n => n.Clone());

            var flow = links.Where(l => map.ContainsKey(l.From) && map.ContainsKey(l.To))
                .Select(l => new LinkVm(map[l.From], map[l.To], l.Output)).ToList();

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