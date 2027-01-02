using NodeGraph.Nodes;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using WPFLib.Common;

namespace NodeGraph.Editor
{
    /// <summary>
    /// The node editor itself: nodes, pins, wires, undo, copy, files. It knows nothing about points or .pkt;
    /// a derived class adds that through the "protected virtual" members.
    /// </summary>
    public abstract partial class NodeEditorViewModel : ViewModelBase
    {
        private Matrix _viewMatrix;
        private Rect _selectionBox;
        private bool _isBoxSelecting;
        private NodeVm? _pendingFrom;
        private PinVm? _pendingPin;
        private Point _pendingEnd;

        public Matrix ViewMatrix { get => _viewMatrix; set => SetProperty(ref _viewMatrix, value); }
        public Rect SelectionBox { get => _selectionBox; set => SetProperty(ref _selectionBox, value); }
        public bool IsBoxSelecting { get => _isBoxSelecting; set => SetProperty(ref _isBoxSelecting, value); }

        public ObservableCollection<NodeVm> Nodes { get; } = [];
        public ObservableCollection<LinkVm> Links { get; } = [];
        public ObservableCollection<DataLinkVm> DataLinks { get; } = [];


        // flow wire being dragged
        public int PendingOutput { get; set; }   // set it BEFORE PendingFrom

        public NodeVm? PendingFrom
        {
            get => _pendingFrom;
            set
            {
                SetProperty(ref _pendingFrom, value);
                OnPropertyChanged(nameof(IsWiring));
                OnPropertyChanged(nameof(PendingStart));
            }
        }
        public bool IsWiring => PendingFrom != null;
        public Point PendingStart => PendingFrom is not { } node ? default
            : node.OutPoint(PendingOutput);

        // data wire being dragged
        public PinVm? PendingPin
        {
            get => _pendingPin;
            set { SetProperty(ref _pendingPin, value); OnPropertyChanged(nameof(IsDataWiring)); }
        }
        public bool IsDataWiring => PendingPin != null;

        public Point PendingEnd { get => _pendingEnd; set => SetProperty(ref _pendingEnd, value); }

        public RelayCommand ClearSelectionCommand => new(ClearSelection);

        protected readonly History _history = new();

        public RelayCommand UndoCommand => new(() => Replay(_history.Undo));
        public RelayCommand RedoCommand => new(() => Replay(_history.Redo));

        public RelayCommand DeleteSelectedCommand => new(() =>
        {
            var boxes = SelectedGroups;
            var doomed = Nodes.Where(n => n.IsSelected).Concat(boxes.SelectMany(g => g.Live)).ToList();
            if (doomed.Count == 0 && boxes.Count == 0) return;

            // remember the wires BEFORE they are removed
            var flow = Links.Where(l => doomed.Contains(l.From) || doomed.Contains(l.To)).ToList();
            var data = DataLinks.Select((wire, index) => (wire, index))
                .Where(x => doomed.Contains(x.wire.From.Node) || doomed.Contains(x.wire.To.Node))
                .ToList();

            // a deleted box takes the groups inside it along
            var groups = Snapshot();
            var kept = groups.Where(s => !PageOf(s.Group).Any(boxes.Contains)).ToList();

            _history.Do(
                redo: () =>
                {
                    foreach (var node in doomed) RemoveNode(node);
                    if (kept.Count < groups.Count) LoadGroups(kept);
                },
                undo: () =>
                {
                    Restore(doomed, flow, data);
                    LoadGroups(groups);
                });
        });

        /// <summary>The node types of this editor: menu name, color and how to make one.</summary>
        protected abstract IReadOnlyList<NodeKind> Kinds { get; }

        /// <summary>The same list, for the node views.</summary>
        public IReadOnlyList<NodeKind> MenuKinds => Kinds;

        private string _menuSearch = "";

        /// <summary>The text of the search box on the add-node menu.</summary>
        public string MenuSearch
        {
            get => _menuSearch;
            set
            {
                if (value == _menuSearch) return;
                SetProperty(ref _menuSearch, value);
                OnPropertyChanged(nameof(MenuEntries));
            }
        }

        /// <summary>The add-node menu: Paste and the node types by category, or what the search finds.</summary>
        public IReadOnlyList<MenuEntry> MenuEntries => MenuSearch.Trim().Length > 0 ? Found() :
        [
            .. IsInGroup
                ? [new MenuEntry("Exit Group", "M7,3 L2,8 L7,13 M2,8 L14,8", "#9AA3B2", ExitGroupCommand, LineAfter: true)]
                : Array.Empty<MenuEntry>(),
            new("Paste", "M5,3 L3,3 L3,14 L13,14 L13,3 L11,3 M5,2 L11,2 L11,4.5 L5,4.5 Z", "#9AA3B2",
                PasteAtMenuCommand, IsEnabled: CanPaste, LineAfter: true),
            .. MenuEntry.Of(Kinds, AddNodeCommand)
        ];

        // every typed word must be in the name or the category; names that start with the text come first
        private IReadOnlyList<MenuEntry> Found()
        {
            string text = MenuSearch.Trim();
            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            List<MenuEntry> found =
            [..
                Kinds.Where(k => words.All(w => $"{k.Name} {k.Category}".Contains(w, StringComparison.OrdinalIgnoreCase)))
                    .OrderBy(k => k.Name.StartsWith(text, StringComparison.OrdinalIgnoreCase) ? 0
                        : k.Name.Contains(text, StringComparison.OrdinalIgnoreCase) ? 1 : 2)
                    .Select(k => new MenuEntry(k.Name, k.Icon, k.Color, AddNodeCommand, k.Name))
            ];
            return found.Count > 0 ? found : [new MenuEntry("No node found", IsEnabled: false)];
        }

        // where the right-click happened (canvas position)
        public Point MenuPoint { get; set; }

        public RelayCommand<string> AddNodeCommand => new(kind =>
        {
            var type = Kinds.First(k => k.Name == kind);
            var node = type.Create();
            if (type.Prefix.Length > 0) node.Title = NextTitle(type.Prefix);
            Prepare(node);
            node.Location = Snapped(MenuPoint);

            // select only the new node
            ClearSelection();
            node.IsSelected = true;

            var page = CurrentGroup;
            _history.Do(
                redo: () => { Join(node, page); Nodes.Add(node); },
                undo: () => RemoveNode(node));
        });
        /// <summary>A new node from the menu, before it is added.</summary>
        protected virtual void Prepare(NodeVm node) { }

        private const double GridStep = 20;   // the squares of the grid behind the nodes
        private bool _snapToGrid = true;

        /// <summary>A dragged or new node goes to the nearest grid corner.</summary>
        public bool SnapToGrid { get => _snapToGrid; set => SetProperty(ref _snapToGrid, value); }

        private Point Snapped(Point at) => !SnapToGrid ? at
            : new(Math.Round(at.X / GridStep) * GridStep, Math.Round(at.Y / GridStep) * GridStep);

        // the nodes are already moved; line them up and remember it
        public RelayCommand<Vector> NodesMovedCommand => new(delta =>
        {
            var moved = Nodes.Where(n => n.IsSelected)
                .Select(n => (Node: n, From: n.Location - delta, To: Snapped(n.Location))).ToList();
            var boxes = SelectedGroups
                .Select(g => (Box: g, From: g.Location - delta, To: Snapped(g.Location))).ToList();

            foreach (var m in moved) m.Node.Location = m.To;
            foreach (var b in boxes) b.Box.Location = b.To;

            // dropped on a lit wire? Only one node can be, so its own move counts
            if (TryDrop(moved.Count == 1 ? moved[0].To - moved[0].From : delta)) return;

            if (moved.All(m => m.From == m.To) && boxes.All(b => b.From == b.To)) return;   // it snapped back

            _history.Add(
                redo: () =>
                {
                    foreach (var m in moved) m.Node.Location = m.To;
                    foreach (var b in boxes) b.Box.Location = b.To;
                },
                undo: () =>
                {
                    foreach (var m in moved) m.Node.Location = m.From;
                    foreach (var b in boxes) b.Box.Location = b.From;
                });
        });

        private static void Move(List<NodeVm> nodes, Vector delta)
        {
            foreach (var node in nodes) node.Location += delta;
        }

        // "Math M" gives "Math M5" when the highest one is M4
        protected string NextTitle(string prefix, IEnumerable<NodeVm>? more = null)
        {
            int last = 0;
            foreach (var node in Nodes.Concat(more ?? []))
                foreach (var (first, count) in Held(node, prefix))
                    last = Math.Max(last, first + count - 1);
            return prefix + (last + 1);
        }

        // the numbers a node holds in the row of this name start
        private IEnumerable<(int First, int Count)> Held(NodeVm node, string prefix)
        {
            foreach (var start in NumberedWith(prefix))
                foreach (var (name, count) in new[] { (node.Title, node.Numbers), (node.ReservedName, node.ReservedNumbers) })
                    if (name.StartsWith(start) && int.TryParse(name[start.Length..], out int n))
                        yield return (n, count);
        }

        /// <summary>True when another node already holds one of these numbers.</summary>
        protected bool IsTaken(string prefix, int first, int count, NodeVm self) =>
            Nodes.Any(other => other != self
                && Held(other, prefix).Any(h => h.First < first + count && first < h.First + h.Count));

        /// <summary>The name starts that share one row of numbers with this one.</summary>
        protected virtual IReadOnlyList<string> NumberedWith(string prefix) => [prefix];

        protected NodeEditorViewModel()
        {
            Nodes.CollectionChanged += (_, e) =>
            {
                foreach (NodeVm node in e.NewItems ?? Array.Empty<NodeVm>())
                {
                    node.PropertyChanged -= OnNodeChanged;   // redo adds the same node again
                    node.PropertyChanged += OnNodeChanged;
                    RememberValues(node);                    // to know the old value later
                }
                RefreshPage();
            };
        }

        /// <summary>The derived class calls this in its constructor, after its sample nodes.</summary>
        protected void StartEditing()
        {
            ForgetEdits();       // the undo list starts empty
            _savedText = Serialize();
            Nodes.CollectionChanged += (_, _) => GraphChanged();
            Links.CollectionChanged += (_, _) => GraphChanged();
            DataLinks.CollectionChanged += (_, _) => GraphChanged();
        }

        /// <summary>Something that changes the result was edited.</summary>
        protected virtual void GraphChanged() { }

        public void ConnectData(PinVm from, PinVm to)
        {
            if (!from.IsOutput || to.IsOutput || from.Node == to.Node) return;
            if (!to.Accepts(from.Type)) return;
            if (!to.Node.HasFlow && DependsOn(from.Node, to.Node)) return;
            if (!IsInOrder(from.Node, to.Node)) return;

            // text inputs keep many wires; the others keep one
            foreach (var old in DataLinks.Where(l => l.To == to && (!to.Type.ManyWires || l.From == from)).ToList())
                RemoveData(old);

            DataLinks.Add(new DataLinkVm(from, to));
            from.IsConnected = to.IsConnected = true;

            RefreshSource(to);
            ValidateData();
        }
        // true if 'node' already gets a value from 'other', directly or through other value nodes
        private bool DependsOn(NodeVm node, NodeVm other) => DataLinks.Any(l => l.To.Node == node
            && (l.From.Node == other || (!l.From.Node.HasFlow && DependsOn(l.From.Node, other))));
        private IEnumerable<NodeVm> Sources(NodeVm n) => n.HasFlow
            ? [n] : DataLinks.Where(l => l.To.Node == n).SelectMany(l => Sources(l.From.Node));

        private IEnumerable<NodeVm> Targets(NodeVm n) => n.HasFlow
            ? [n] : DataLinks.Where(l => l.From.Node == n).SelectMany(l => Targets(l.To.Node));

        protected void RemoveData(DataLinkVm wire)
        {
            DataLinks.Remove(wire);
            wire.To.IsConnected = DataLinks.Any(l => l.To == wire.To);
            wire.From.IsConnected = DataLinks.Any(l => l.From == wire.From);

            RefreshSource(wire.To);
            ValidateData();
        }

        // true if 'first' is on EVERY flow path that reaches 'later'
        protected bool IsBefore(NodeVm first, NodeVm later)
        {
            if (first == later || !Reaches(first, later, skip: null)) return false;

            // can any start node reach 'later' without passing 'first'?
            var starts = Nodes.Where(n => n.HasFlow && n != first && !Links.Any(l => l.To == n));
            return !starts.Any(start => Reaches(start, later, skip: first));
        }

        // follow all flow wires from 'from'; do we arrive at 'to'?
        private bool Reaches(NodeVm from, NodeVm to, NodeVm? skip)
        {
            var seen = new HashSet<NodeVm>();
            var todo = new Stack<NodeVm>();
            todo.Push(from);

            while (todo.TryPop(out var node))
                foreach (var link in Links.Where(l => l.From == node))
                {
                    if (link.To == to) return true;
                    if (link.To != skip && seen.Add(link.To)) todo.Push(link.To);
                }
            return false;
        }
        // every flow node that gives the value must be before every flow node that uses it
        private bool IsInOrder(NodeVm from, NodeVm to) =>
            Targets(to).All(t => Sources(from).All(s => IsBefore(s, t)));

        private void ValidateData()
        {
            foreach (var wire in DataLinks)
                wire.IsValid = IsInOrder(wire.From.Node, wire.To.Node);
        }
        public void Connect(NodeVm from, NodeVm to, int output = 0)
        {
            // refuse loops: 'to' must not already lead back to 'from'
            if (from == to || Reaches(to, from, skip: null)) return;

            // each output has one wire: replace the old one
            foreach (var old in Links.Where(l => l.From == from && l.Output == output).ToList()) Links.Remove(old);
            Links.Add(new LinkVm(from, to, output));

            RefreshFlowPins();
        }

        public void Disconnect(NodeVm node, bool isOutput, int output = 0)
        {
            var wires = Links.Where(l => isOutput ? l.From == node && l.Output == output : l.To == node).ToList();
            foreach (var wire in wires) Links.Remove(wire);
            RefreshFlowPins();
        }

        private void RefreshFlowPins()
        {
            foreach (var node in Nodes)
            {
                node.IsFlowOutConnected = Links.Any(l => l.From == node && l.Output == 0);
                foreach (var row in node.Outputs)
                    row.IsConnected = Links.Any(l => l.From == node && l.Output == row.Index);
                node.IsFlowInConnected = Links.Any(l => l.To == node);
            }
            ValidateData();
            RefreshLists();
            foreach (var group in Groups) group.Notify();   // the circles of the boxes
        }

        public void DisconnectData(PinVm pin)
        {
            foreach (var wire in DataLinks.Where(l => l.From == pin || l.To == pin).ToList())
                RemoveData(wire);
        }

        private void RefreshSource(PinVm to)
        {
            var wires = DataLinks.Where(l => l.To == to).ToList();
            _system++;   // what a node changes by itself here is not a typed value
            to.IsLiteral = wires.Count > 0 && wires[0].From.Node.GivesLiteral;
            to.SourceType = wires.Count > 0 ? wires[0].From.Type : null;
            to.Source = string.Join(",", wires.Select(l => l.From.Node.TextFor(l.From)));
            _system--;
        }

        private void OnNodeChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (sender is not NodeVm node || NodeVm.IsPageOnly(e.PropertyName)) return;

            // FIRST: the wires are still as they were before this value
            ValueChanged(node, e.PropertyName);
            NodeChanged(node, e.PropertyName);
            if (e.PropertyName == nameof(NodeVm.Outputs)) RemoveOldOutputs(node);

            if (e.PropertyName != nameof(NodeVm.OutputText)) return;
            foreach (var wire in DataLinks.Where(l => l.From.Node == node).ToList())
                RefreshSource(wire.To);
        }

        // an output was added or removed: its wire goes too (undo brings it back)
        private void RemoveOldOutputs(NodeVm node)
        {
            foreach (var wire in Links.Where(l => l.From == node && !node.OutputIds.Contains(l.Output)).ToList())
                Links.Remove(wire);
            RefreshFlowPins();
        }

        /// <summary>A property of a node changed.</summary>
        protected virtual void NodeChanged(NodeVm node, string? property) { }

        private void RemoveNode(NodeVm node)
        {
            foreach (var wire in Links.Where(l => l.From == node || l.To == node).ToList())
                Links.Remove(wire);
            foreach (var wire in DataLinks.Where(l => l.From.Node == node || l.To.Node == node).ToList())
                RemoveData(wire);
            Nodes.Remove(node);
            RefreshFlowPins();
        }
        private void Restore(List<NodeVm> nodes, List<LinkVm> flow, List<(DataLinkVm Wire, int Index)> data)
        {
            foreach (var node in nodes) Nodes.Add(node);
            foreach (var link in flow) Links.Add(link);

            // put each data wire back in its old place
            foreach (var (wire, index) in data)
            {
                DataLinks.Insert(Math.Min(index, DataLinks.Count), wire);
                wire.From.IsConnected = wire.To.IsConnected = true;
            }
            foreach (var (wire, _) in data) RefreshSource(wire.To);

            RefreshFlowPins();   // this also checks the data wires
        }
        // run a wire change and put it in the history
        public void RecordWires(Action change)
        {
            var flowBefore = Links.ToList();
            var dataBefore = DataLinks.ToList();
            change();
            var flowAfter = Links.ToList();
            var dataAfter = DataLinks.ToList();

            // a refused connection changes nothing, so don't record it
            if (flowBefore.SequenceEqual(flowAfter) && dataBefore.SequenceEqual(dataAfter)) return;

            _history.Add(
                redo: () => LoadWires(flowAfter, dataAfter),
                undo: () => LoadWires(flowBefore, dataBefore));
        }

        private void LoadWires(List<LinkVm> flow, List<DataLinkVm> data)
        {
            var touched = DataLinks.Concat(data).ToList();   // old and new wires

            Links.Clear();
            foreach (var link in flow) Links.Add(link);
            DataLinks.Clear();
            foreach (var wire in data) DataLinks.Add(wire);

            foreach (var wire in touched)
            {
                wire.From.IsConnected = DataLinks.Any(l => l.From == wire.From);
                wire.To.IsConnected = DataLinks.Any(l => l.To == wire.To);
                RefreshSource(wire.To);
            }
            RefreshFlowPins();
        }

        /// <summary>Wires or nodes changed: lists that depend on "what is before me" are old.</summary>
        protected virtual void RefreshLists() { }

        // a start node has no wire coming in; a chain wins over a lonely node, then the selected one
        protected NodeVm? FindStart() => Nodes
            .Where(n => n.HasFlow && !Links.Any(l => l.To == n))
            .OrderByDescending(n => Links.Any(l => l.From == n))
            .ThenByDescending(n => n.IsSelected)
            .FirstOrDefault();

        // light up the wires of the pin under the mouse, fade the others
        public void Highlight(PinVm? pin, NodeVm? node = null, string? flowTag = null, int output = 0)
        {
            bool Flow(LinkVm l) => flowTag == "FlowIn" ? l.To == node
                : flowTag != null && l.From == node && l.Output == output;
            bool Data(DataLinkVm l) => l.From == pin || l.To == pin;

            bool any = Links.Any(Flow) || DataLinks.Any(Data);

            foreach (var l in Links) { l.IsHighlighted = Flow(l); l.IsDimmed = any && !l.IsHighlighted; }
            foreach (var l in DataLinks) { l.IsHighlighted = Data(l); l.IsDimmed = any && !l.IsHighlighted; }
        }
    }
}