using NodeGraph.Editor;
using System.ComponentModel;
using System.Windows;
using WPFLib.Common;

namespace NodeGraph.Nodes
{
    /// <summary>
    /// A titled frame around some nodes, and it can be inside another group. The nodes stay ordinary
    /// nodes of the graph, so a group changes only what you see.
    /// </summary>
    public class GroupVm : ViewModelBase
    {
        public const double FoldedWidth = 240, FoldedHeight = 60;
        private const double Space = 16, Header = 34;   // around the nodes, and the title row

        private readonly NodeEditorViewModel? _editor;
        private List<NodeVm> _members = [];
        private string _title;
        private bool _isFolded;
        private double _x, _y, _width = 300, _height = 160;

        public GroupVm(NodeEditorViewModel? editor, string title)
        {
            _editor = editor;
            _title = title;
        }

        // shown in the Visual Studio designer only
        public static GroupVm Sample { get; } = new(null, "Group 1");
        public static GroupVm SampleFolded { get; } =
            new(null, "Group 2") { _isFolded = true, _width = FoldedWidth, _height = FoldedHeight };

        public string Title
        {
            get => _title;
            set
            {
                if (value == _title) return;
                if (_editor == null) SetTitle(value);
                else _editor.RenameGroup(this, value);   // can be undone
            }
        }

        internal void SetTitle(string title)
        {
            _title = title;
            OnPropertyChanged(nameof(Title));
        }

        /// <summary>The group around this one; null for an outer group.</summary>
        public GroupVm? Parent { get; private set; }
        /// <summary>How many groups are around this one.</summary>
        public int Depth => Parent == null ? 0 : Parent.Depth + 1;

        /// <summary>All nodes of this group and of the groups inside it, the deleted ones too
        /// (undo brings them back).</summary>
        internal IReadOnlyList<NodeVm> Members => _members;

        /// <summary>The members that are in the graph now.</summary>
        public List<NodeVm> Live => _editor == null ? [] : _members.Where(_editor.Nodes.Contains).ToList();

        public bool IsFolded => _isFolded;
        public bool HasNodes => _editor == null || Live.Count > 0;
        /// <summary>False when a group around this one is folded.</summary>
        public bool IsShown => HasNodes && !Around().Any(g => g.IsFolded);
        public bool IsSelected => Live is { Count: > 0 } live && live.All(n => n.IsSelected);
        public string CountText => _editor == null ? "3 nodes" : Live.Count == 1 ? "1 node" : $"{Live.Count} nodes";

        public double X => _x;
        public double Y => _y;
        public double Width => _width;
        public double Height => _height;
        public Rect Area => new(X, Y, Width, Height);

        public RelayCommand FoldCommand => new(() => _editor?.ToggleFold(this));

        // the view calls these while you click and drag the title
        public void Select(bool add) => _editor?.SelectGroup(this, add);
        public void Drag(Vector delta) => _editor?.DragSelected(delta);
        public void Dropped(Vector total) => _editor?.NodesMovedCommand.Execute(total);

        /// <summary>The groups around this one, the nearest first.</summary>
        internal IEnumerable<GroupVm> Around()
        {
            for (var group = Parent; group != null; group = group.Parent) yield return group;
        }

        internal void Attach(List<NodeVm> members, bool folded, GroupVm? parent)
        {
            _members = members;
            _isFolded = folded;
            Parent = parent;
            foreach (var node in _members)
            {
                node.Group = this;   // outer groups attach first, so the inner one stays
                node.PropertyChanged += OnMemberChanged;
                node.SizeReported += OnMemberResized;
            }
        }

        internal void Detach()
        {
            foreach (var node in _members)
            {
                node.PropertyChanged -= OnMemberChanged;
                node.SizeReported -= OnMemberResized;
                node.Group = null;
                node.SetFold(null, null);
            }
            _members = [];
            Parent = null;
        }

        private void OnMemberChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(NodeVm.Location)) _editor?.RefreshGroups();
            if (e.PropertyName == nameof(NodeVm.IsSelected)) OnPropertyChanged(nameof(IsSelected));
        }

        private void OnMemberResized() => _editor?.RefreshGroups();

        // the frame goes around its own nodes and around the groups inside it.
        // The inner groups must be measured first
        internal void Measure()
        {
            if (_editor == null) return;
            var inner = _editor.Groups.Where(g => g.Parent == this && g.HasNodes).ToList();

            var parts = Live.Except(inner.SelectMany(g => g.Live))
                // a node that was not measured yet counts as a normal one
                .Select(n => new Rect(n.Location.X, n.Location.Y,
                                      n.ActualSize.Width > 0 ? n.ActualSize.Width : 240,
                                      n.ActualSize.Height > 0 ? n.ActualSize.Height : 100))
                .Concat(inner.Select(g => g.Area))
                .ToList();
            if (parts.Count == 0) return;

            _x = parts.Min(r => r.X) - Space;
            _y = parts.Min(r => r.Y) - Space - Header;
            (_width, _height) = _isFolded ? (FoldedWidth, FoldedHeight)
                : (parts.Max(r => r.Right) + Space - _x, parts.Max(r => r.Bottom) + Space - _y);
        }

        internal void Notify()
        {
            foreach (var name in new[] { nameof(X), nameof(Y), nameof(Width), nameof(Height), nameof(IsFolded),
                                         nameof(HasNodes), nameof(IsShown), nameof(IsSelected), nameof(CountText) })
                OnPropertyChanged(name);
        }
    }
}