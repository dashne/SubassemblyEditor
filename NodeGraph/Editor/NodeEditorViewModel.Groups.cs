using NodeGraph.Nodes;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using WPFLib.Common;

namespace NodeGraph.Editor
{
    /// <summary>Groups and their pages. They never change the result of the graph.</summary>
    public partial class NodeEditorViewModel
    {
        private sealed record GroupState(GroupVm Group, List<NodeVm> Members, GroupVm? Parent);

        private GroupVm? _currentGroup;
        private readonly Dictionary<object, Matrix> _views = [];   // the pan and zoom of each page left

        /// <summary>All groups; the outer ones first.</summary>
        public ObservableCollection<GroupVm> Groups { get; } = [];

        /// <summary>The group that is open; null on the main graph.</summary>
        public GroupVm? CurrentGroup
        {
            get => _currentGroup;
            private set
            {
                _currentGroup = value;
                OnPropertyChanged(nameof(CurrentGroup));
                OnPropertyChanged(nameof(IsInGroup));
                OnPropertyChanged(nameof(GroupPath));
                RefreshMenu();
            }
        }

        /// <summary>Another page is shown; the view takes the keyboard back.</summary>
        public event Action? PageChanged;

        public bool IsInGroup => CurrentGroup != null;
        /// <summary>The groups around the open one, such as "Main > Group 1 >".</summary>
        public string GroupPath => string.Concat(PageOf(CurrentGroup).Skip(1).Reverse().Select(g => g.Title + "  >  ")
            .Prepend("Main  >  "));

        private List<GroupVm> SelectedGroups => Groups.Where(g => g.IsShown && g.IsSelected).ToList();
        public bool CanEnterGroup => SelectedGroups.Count == 1;

        internal void RefreshMenu() => OnPropertyChanged(nameof(CanEnterGroup));

        // ---- pages ----

        public RelayCommand EnterGroupCommand => new(() =>
        {
            if (SelectedGroups is [var group]) Enter(group);
        });

        public RelayCommand ExitGroupCommand => new(() =>
        {
            if (CurrentGroup is not { } left) return;
            ShowPage(left.Parent);
            left.IsSelected = true;   // you see where you came from
        });

        internal void Enter(GroupVm group) => ShowPage(group);

        private void ShowPage(GroupVm? group)
        {
            if (group == CurrentGroup) return;
            _views[(object?)CurrentGroup ?? this] = ViewMatrix;

            ClearSelection();
            CurrentGroup = group;
            RefreshPage();

            if (_views.TryGetValue((object?)group ?? this, out var view)) ViewMatrix = view;
            else ShowContent();
            PageChanged?.Invoke();
        }

        // a page opened the first time: its top left goes to the top left of the screen
        private void ShowContent()
        {
            var places = Nodes.Where(n => !n.IsOffPage).Select(n => n.Location)
                .Concat(Groups.Where(g => g.IsShown).Select(g => g.Location)).ToList();
            if (places.Count == 0) return;

            var view = ViewMatrix;   // keep the zoom, only move
            view.OffsetX = 160 - places.Min(p => p.X) * view.M11;
            view.OffsetY = 100 - places.Min(p => p.Y) * view.M22;
            ViewMatrix = view;
        }

        /// <summary>Move and zoom so that every node and box of the open page is on screen.</summary>
        public RelayCommand FrameAllCommand => new(() =>
        {
            var boxes = Nodes.Where(n => !n.IsOffPage)
                .Select(n => (At: n.Location, Size: n.ScreenSize.Width > 0 ? n.ScreenSize : new Size(240, 120)))
                .Concat(Groups.Where(g => g.IsShown).Select(g => (At: g.Location, Size: new Size(240, 60))))
                .ToList();
            if (boxes.Count == 0 || ViewportSize.Width <= 0 || ViewportSize.Height <= 0) return;

            double left = boxes.Min(b => b.At.X), right = boxes.Max(b => b.At.X + b.Size.Width);
            double top = boxes.Min(b => b.At.Y), bottom = boxes.Max(b => b.At.Y + b.Size.Height);

            // room around the graph; a small graph is not made bigger than normal
            const double margin = 40;
            double zoom = Math.Min((ViewportSize.Width - 2 * margin) / (right - left),
                                   (ViewportSize.Height - 2 * margin) / (bottom - top));
            zoom = Math.Clamp(zoom, 0.1, 1);

            ViewMatrix = new Matrix(zoom, 0, 0, zoom,
                ViewportSize.Width / 2 - (left + right) / 2 * zoom,
                ViewportSize.Height / 2 - (top + bottom) / 2 * zoom);
        });

        // the open group and the groups around it, the nearest first
        private static List<GroupVm> PageOf(GroupVm? group)
        {
            var path = new List<GroupVm>();
            for (; group != null; group = group.Parent) path.Add(group);
            return path;
        }

        // after undo or redo the open group may be gone: go out to one that is still there
        private void KeepPage(List<GroupVm> path)
        {
            var page = path.FirstOrDefault(Groups.Contains);
            if (page != CurrentGroup) ShowPage(page);
        }

        /// <summary>Which nodes and boxes are on the open page.</summary>
        internal void RefreshPage()
        {
            foreach (var node in Nodes)
            {
                // the box on this page that has the node inside
                var box = node.Group;
                while (box != null && box != CurrentGroup && box.Parent != CurrentGroup) box = box.Parent;

                if (node.Group == CurrentGroup) node.SetPage(null, false);
                else if (box != null && box != CurrentGroup) node.SetPage(box, false);
                else node.SetPage(null, true);   // outside the open group

                if (node.IsOffPage) node.IsSelected = false;   // keys work on what you see
            }

            foreach (var group in Groups)
            {
                if (!group.IsShown) group.IsSelected = false;
                group.Notify();
            }
            foreach (var link in Links) link.RefreshFold();
            foreach (var wire in DataLinks) wire.RefreshFold();
        }

        // a node made on the open page belongs to that group and to the groups around it
        private static void Join(NodeVm node, GroupVm? page)
        {
            if (page == null) return;
            foreach (var group in PageOf(page)) group.Add(node);
            node.Group = page;
        }

        // the circles of a box stand for the first and the last node inside
        internal NodeVm? GroupEnd(GroupVm group, bool input)
        {
            var inside = group.Live.Where(n => n.HasFlow).ToList();
            var members = inside.ToHashSet();

            var ends = inside.Where(n => !Links.Any(l => input
                ? l.To == n && members.Contains(l.From)
                : l.From == n && members.Contains(l.To))).ToList();

            // an end that already has a wire to the outside wins
            return ends.FirstOrDefault(n => Links.Any(l => input ? l.To == n : l.From == n)) ?? ends.FirstOrDefault();
        }

        // ---- selecting and moving boxes ----

        internal void SelectGroup(GroupVm group, bool add)
        {
            if (add)
            {
                group.IsSelected = !group.IsSelected;
                return;
            }
            ClearSelection();
            group.IsSelected = true;
        }

        private void ClearSelection()
        {
            foreach (var node in Nodes) node.IsSelected = false;
            ClearGroupSelection();
        }

        internal void ClearGroupSelection()
        {
            foreach (var group in Groups) group.IsSelected = false;
        }

        // box selection; 'kept' were selected before (Ctrl)
        internal void SelectGroups(Rect area, IReadOnlyCollection<GroupVm> kept)
        {
            foreach (var group in Groups.Where(g => g.IsShown))
                group.IsSelected = kept.Contains(group)
                    || area.IntersectsWith(new Rect(group.Location.X, group.Location.Y, 240, 60));
        }

        internal List<GroupVm> KeptGroups() => SelectedGroups;

        // nodes are dragged: selected boxes go with them
        internal void MoveSelectedGroups(Vector delta)
        {
            foreach (var group in SelectedGroups) group.Location += delta;
        }

        // a box is dragged: selected nodes go with it
        internal void DragSelected(Vector delta)
        {
            Move(Nodes.Where(n => n.IsSelected).ToList(), delta);
            MoveSelectedGroups(delta);
        }

        // ---- group, ungroup, rename ----

        public RelayCommand GroupCommand => new(() =>   // Ctrl+G
        {
            var nodes = Nodes.Where(n => n.IsSelected).ToList();
            var boxes = SelectedGroups;
            if (nodes.Count == 0 && boxes.Count == 0) return;

            var places = nodes.Select(n => n.Location).Concat(boxes.Select(g => g.Location)).ToList();
            var made = new GroupVm(this, NextGroupTitle(),
                new Point(places.Min(p => p.X), places.Min(p => p.Y)));

            var after = Snapshot()
                .Select(s => boxes.Contains(s.Group) ? s with { Parent = made } : s)
                .ToList();
            after.Add(new(made, nodes.Concat(boxes.SelectMany(g => g.Members)).ToList(), CurrentGroup));

            ChangeGroups(after);
            ClearSelection();
            made.IsSelected = true;
        });

        // takes the nodes of the selected boxes out to this page
        public RelayCommand UngroupCommand => new(() =>   // Ctrl+Shift+G
        {
            var boxes = SelectedGroups;
            if (boxes.Count == 0) return;

            var before = Snapshot();
            var after = before
                .Where(s => !boxes.Contains(s.Group))
                .Select(s => s.Parent != null && boxes.Contains(s.Parent) ? s with { Parent = CurrentGroup } : s)
                .ToList();

            // what was inside goes to where its box was
            var nodes = new List<(NodeVm Node, Vector Move)>();
            var inner = new List<(GroupVm Group, Vector Move)>();
            foreach (var box in boxes)
            {
                var direct = box.Live.Where(n => n.Group == box).ToList();
                var children = Groups.Where(g => g.Parent == box).ToList();
                var places = direct.Select(n => n.Location).Concat(children.Select(g => g.Location)).ToList();
                if (places.Count == 0) continue;

                var move = box.Location - new Point(places.Min(p => p.X), places.Min(p => p.Y));
                nodes.AddRange(direct.Select(n => (n, move)));
                inner.AddRange(children.Select(g => (g, move)));
            }

            _history.Do(
                redo: () =>
                {
                    LoadGroups(after);
                    foreach (var (node, move) in nodes) node.Location += move;
                    foreach (var (group, move) in inner) group.Location += move;
                },
                undo: () =>
                {
                    foreach (var (node, move) in nodes) node.Location -= move;
                    foreach (var (group, move) in inner) group.Location -= move;
                    LoadGroups(before);
                });

            ClearSelection();
            foreach (var (node, _) in nodes) node.IsSelected = true;
            foreach (var (group, _) in inner) group.IsSelected = true;
        });

        internal void RenameGroup(GroupVm group, string title)
        {
            var old = group.Title;
            _history.Do(
                redo: () => group.SetTitle(title),
                undo: () => group.SetTitle(old));
        }

        private string NextGroupTitle()
        {
            int last = 0;
            foreach (var group in Groups)
                if (group.Title.StartsWith("Group ") && int.TryParse(group.Title[6..], out int n))
                    last = Math.Max(last, n);
            return $"Group {last + 1}";
        }

        private List<GroupState> Snapshot() =>
            Groups.Select(g => new GroupState(g, g.Members.ToList(), g.Parent)).ToList();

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

            // outer groups first, so a node keeps the innermost one
            int Depth(GroupState state) => state.Parent is not { } parent ? 0
                : 1 + Depth(states.First(s => s.Group == parent));

            foreach (var state in states.OrderBy(Depth))
            {
                state.Group.Attach(state.Members.ToList(), state.Parent);
                Groups.Add(state.Group);
            }
            RefreshPage();
        }
    }
}