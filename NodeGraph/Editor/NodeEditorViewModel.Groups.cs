using NodeGraph.Nodes;
using System.Collections.ObjectModel;
using System.Windows;
using WPFLib.Common;

namespace NodeGraph.Editor
{
    /// <summary>Groups: frames around nodes. They never change the result of the graph.</summary>
    public partial class NodeEditorViewModel
    {
        private sealed record GroupState(GroupVm Group, List<NodeVm> Members, bool IsFolded, GroupVm? Parent);

        /// <summary>The outer groups are first, so the inner ones are drawn on top of them.</summary>
        public ObservableCollection<GroupVm> Groups { get; } = [];

        public RelayCommand GroupCommand => new(() =>   // Ctrl+G
        {
            var selected = Nodes.Where(n => n.IsSelected).ToList();
            var used = Groups.Where(g => g.HasNodes).ToList();
            if (selected.Count < 2
                || used.Any(g => g.Live.Count == selected.Count && g.Live.All(selected.Contains))) return;

            bool Inside(GroupVm g) => g.Live.All(selected.Contains);      // goes into the new group
            bool Holds(GroupVm g) => selected.All(g.Live.Contains);       // goes around the new group

            var made = new GroupVm(this, NextGroupTitle());
            var after = new List<GroupState>();
            foreach (var state in Snapshot().Where(s => used.Contains(s.Group)))
            {
                var group = state.Group;
                if (Inside(group))
                    after.Add(group.Parent != null && Inside(group.Parent) ? state : state with { Parent = made });
                else if (Holds(group))
                    after.Add(state);
                else   // only some of its nodes are selected: they leave this group
                {
                    var left = state.Members.Except(selected).ToList();
                    if (left.Any(Nodes.Contains)) after.Add(state with { Members = left });
                }
            }

            var around = used.Where(g => !Inside(g) && Holds(g)).MaxBy(g => g.Depth);
            after.Add(new(made, selected, false, around));
            ChangeGroups(after);
        });

        // removes the selected group; the groups inside it stay
        public RelayCommand UngroupCommand => new(() =>   // Ctrl+Shift+G
        {
            var picked = Groups.Where(g => g.IsSelected).ToList();
            picked.RemoveAll(g => g.Around().Any(picked.Contains));   // only the outer one

            // no whole group is selected: take the group of each selected node
            if (picked.Count == 0)
                picked = Nodes.Where(n => n.IsSelected && n.Group != null).Select(n => n.Group!).Distinct().ToList();
            if (picked.Count == 0) return;

            // a group inside a removed one moves one level out
            GroupVm? Outside(GroupVm? group) => group != null && picked.Contains(group) ? Outside(group.Parent) : group;

            ChangeGroups(Snapshot()
                .Where(s => !picked.Contains(s.Group))
                .Select(s => s with { Parent = Outside(s.Parent) })
                .ToList());
        });

        internal void ToggleFold(GroupVm group) => ChangeGroups(Snapshot()
            .Select(s => s.Group == group ? s with { IsFolded = !s.IsFolded } : s)
            .ToList());

        // open every folded group around this node
        private void OpenGroups(NodeVm node)
        {
            var around = new List<GroupVm>();
            for (var group = node.Group; group != null; group = group.Parent) around.Add(group);
            ChangeGroups(Snapshot()
                .Select(s => around.Contains(s.Group) ? s with { IsFolded = false } : s)
                .ToList());
        }

        internal void RenameGroup(GroupVm group, string title)
        {
            var old = group.Title;
            _history.Do(
                redo: () => group.SetTitle(title),
                undo: () => group.SetTitle(old));
        }

        // click on the title of a group: select its nodes (with Ctrl: add or remove them)
        internal void SelectGroup(GroupVm group, bool add)
        {
            var members = group.Live;
            bool select = !add || !group.IsSelected;

            if (!add)
                foreach (var node in Nodes.Except(members)) node.IsSelected = false;
            foreach (var node in members) node.IsSelected = select;
        }

        internal void DragSelected(Vector delta) => Move(Nodes.Where(n => n.IsSelected).ToList(), delta);

        private string NextGroupTitle()
        {
            int last = 0;
            foreach (var group in Groups.Where(g => g.HasNodes))
                if (group.Title.StartsWith("Group ") && int.TryParse(group.Title[6..], out int n))
                    last = Math.Max(last, n);
            return $"Group {last + 1}";
        }

        private List<GroupState> Snapshot() =>
            Groups.Select(g => new GroupState(g, g.Members.ToList(), g.IsFolded, g.Parent)).ToList();

        // one undo step
        private void ChangeGroups(List<GroupState> after)
        {
            var before = Snapshot();
            _history.Do(
                redo: () => LoadGroups(after),
                undo: () => LoadGroups(before));
        }

        private void LoadGroups(List<GroupState> states)
        {
            foreach (var group in Groups) group.Detach();   // first all: a node can change its group
            Groups.Clear();

            // outer groups first
            int Depth(GroupState state) => state.Parent is not { } parent ? 0
                : 1 + Depth(states.First(s => s.Group == parent));

            foreach (var state in states.OrderBy(Depth))
            {
                state.Group.Attach(state.Members.ToList(), state.IsFolded, state.Parent);
                Groups.Add(state.Group);
            }
            RefreshGroups();
            RefreshFoldedWires();
        }

        // a wire between two nodes of one folded group is not drawn
        private void RefreshFoldedWires()
        {
            foreach (var link in Links) link.RefreshFold();
            foreach (var wire in DataLinks) wire.RefreshFold();
        }

        // nodes moved, appeared or disappeared: the frames follow
        internal void RefreshGroups()
        {
            foreach (var group in Groups.Reverse()) group.Measure();   // inner ones first

            foreach (var node in Groups.SelectMany(g => g.Live).Distinct().ToList())
            {
                // the OUTER folded group hides the node
                GroupVm? fold = null;
                for (var group = node.Group; group != null; group = group.Parent)
                    if (group.IsFolded) fold = group;
                node.SetFold(fold, fold == null ? null : new Point(fold.X, fold.Y));
            }

            foreach (var group in Groups) group.Notify();
        }
    }
}