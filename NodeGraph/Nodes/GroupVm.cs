using NodeGraph.Editor;
using System.Windows;
using WPFLib.Common;

namespace NodeGraph.Nodes
{
    /// <summary>
    /// A group: a box on the graph that you open like a new graph. Its nodes stay ordinary nodes
    /// of the graph, so a group changes only what you see. A group can be inside another group.
    /// </summary>
    public class GroupVm : ViewModelBase
    {
        private readonly NodeEditorViewModel? _editor;
        private List<NodeVm> _members = [];
        private string _title;
        private Point _location;
        private bool _isSelected;

        public GroupVm(NodeEditorViewModel? editor, string title, Point location = default)
        {
            _editor = editor;
            _title = title;
            _location = location;
        }

        // the box calls these while you click and drag it
        public void Open() => _editor?.Enter(this);
        public void Select(bool add) => _editor?.SelectGroup(this, add);
        public void Drag(Vector delta) => _editor?.DragSelected(delta);
        public void Dropped(Vector total) => _editor?.NodesMovedCommand.Execute(total);

        // shown in the Visual Studio designer only
        public static GroupVm Sample { get; } = new(null, "Group 1");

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

        /// <summary>The place of the box. The nodes inside have their own places.</summary>
        public Point Location
        {
            get => _location;
            set
            {
                if (value == _location) return;
                _location = value;
                OnPropertyChanged(nameof(Location));
                _editor?.RefreshPage();   // the wires follow the box
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (value == _isSelected) return;
                _isSelected = value;
                OnPropertyChanged(nameof(IsSelected));
                _editor?.RefreshMenu();
            }
        }

        /// <summary>The group around this one; null for an outer group.</summary>
        public GroupVm? Parent { get; private set; }
        public int Depth => Parent == null ? 0 : Parent.Depth + 1;

        /// <summary>True when the box is on the open page.</summary>
        public bool IsShown => _editor == null || Parent == _editor.CurrentGroup;

        /// <summary>All nodes of this group and of the groups inside it, the deleted ones too
        /// (undo brings them back).</summary>
        internal IReadOnlyList<NodeVm> Members => _members;

        /// <summary>The members that are in the graph now.</summary>
        public List<NodeVm> Live => _editor == null ? [] : _members.Where(_editor.Nodes.Contains).ToList();

        public string CountText => _editor == null ? "3 nodes" : Live.Count == 1 ? "1 node" : $"{Live.Count} nodes";

        /// <summary>The node that takes a wire to the left circle of the box.</summary>
        public NodeVm? Entry => _editor?.GroupEnd(this, input: true);
        /// <summary>The node that gives the wire of the right circle of the box.</summary>
        public NodeVm? Exit => _editor?.GroupEnd(this, input: false);

        internal void Add(NodeVm node)
        {
            if (!_members.Contains(node)) _members.Add(node);
        }

        internal void Attach(List<NodeVm> members, GroupVm? parent)
        {
            _members = members;
            Parent = parent;
            foreach (var node in _members) node.Group = this;   // outer groups attach first
        }

        internal void Detach()
        {
            foreach (var node in _members)
            {
                node.Group = null;
                node.SetPage(null, false);
            }
            _members = [];
            Parent = null;
        }

        internal void Notify()
        {
            foreach (var name in new[] { nameof(IsShown), nameof(CountText), nameof(Entry), nameof(Exit) })
                OnPropertyChanged(name);
        }
    }
}