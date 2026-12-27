using Subassembly_Editor.Nodes.Vm;
using Subassembly_Editor.Options;
using Subassembly_Editor.Parameters;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using WPFLib.Common;
using WPFLib.CustomClasses;

namespace Subassembly_Editor.Vm
{
    public partial class NodeEditorViewModel : ViewModelBase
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
        public SideVm Side { get; } = new();
        public PreviewDataVm PreviewData { get; } = new();
        public ParametersVm Parameters { get; } = new();
        private TargetsVm? _targetParameters;
        public TargetsVm TargetParameters => _targetParameters ??= new(() => Parameters.Models.Select(p => p.Name));
        public PreviewSettings PreviewSettings { get; } = PreviewSettings.Load();
        public ObservableCollection<LinkVm> Links { get; } = [];
        public ObservableCollection<DataLinkVm> DataLinks { get; } = [];


        // flow wire being dragged
        public bool PendingIsNo { get; set; }   // set it BEFORE PendingFrom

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
            : PendingIsNo ? node.FlowNoPoint : node.FlowOutPoint;

        // data wire being dragged
        public PinVm? PendingPin
        {
            get => _pendingPin;
            set { SetProperty(ref _pendingPin, value); OnPropertyChanged(nameof(IsDataWiring)); }
        }
        public bool IsDataWiring => PendingPin != null;

        public Point PendingEnd { get => _pendingEnd; set => SetProperty(ref _pendingEnd, value); }

        public RelayCommand ClearSelectionCommand => new(() =>
        {
            foreach (var node in Nodes) node.IsSelected = false;
        });

        private readonly History _history = new();

        public RelayCommand UndoCommand => new(() => Replay(_history.Undo));
        public RelayCommand RedoCommand => new(() => Replay(_history.Redo));

        public RelayCommand DeleteSelectedCommand => new(() =>
        {
            var doomed = Nodes.Where(n => n.IsSelected).ToList();
            if (doomed.Count == 0) return;

            // remember the wires BEFORE they are removed
            var flow = Links.Where(l => doomed.Contains(l.From) || doomed.Contains(l.To)).ToList();
            var data = DataLinks.Select((wire, index) => (wire, index))
                .Where(x => doomed.Contains(x.wire.From.Node) || doomed.Contains(x.wire.To.Node))
                .ToList();

            _history.Do(
                redo: () => { foreach (var node in doomed) RemoveNode(node); },
                undo: () => Restore(doomed, flow, data));
        });

        // where the right-click happened (canvas position)
        public Point MenuPoint { get; set; }

        public RelayCommand<string> AddNodeCommand => new(kind =>
        {
            NodeVm node = kind switch
            {
                "Point" => new PointNodeVm { Title = NextTitle("Point P") },
                "Link" => new LinkNodeVm { Title = NextTitle("Link L") },
                "Number" => new NumberNodeVm { Title = NextTitle("Number N") },
                "Text" => new TextNodeVm { Title = NextTitle("Text T") },
                "Property" => new PropertyNodeVm(),
                "Method" => new MethodNodeVm(),
                "Decision" => new DecisionNodeVm { Title = NextTitle("Decision D") },
                _ => new MathNodeVm()
            };
            node.Location = MenuPoint;

            // select only the new node
            foreach (var other in Nodes) other.IsSelected = false;
            node.IsSelected = true;

            _history.Do(
                redo: () => Nodes.Add(node),
                undo: () => RemoveNode(node));
        });
        // the nodes are already moved; only remember it
        public RelayCommand<Vector> NodesMovedCommand => new(delta =>
        {
            var moved = Nodes.Where(n => n.IsSelected).ToList();

            if (TryDrop(delta)) return;   // dropped on a lit wire

            _history.Add(
                redo: () => Move(moved, delta),
                undo: () => Move(moved, -delta));
        });

        private static void Move(List<NodeVm> nodes, Vector delta)
        {
            foreach (var node in nodes) node.Location += delta;
        }

        // "Point P" gives "Point P5" when the highest one is P4
        private string NextTitle(string prefix, IEnumerable<NodeVm>? more = null)
        {
            // Point P2 makes the link "L2", so points and Link nodes share one row of numbers
            string[] shared = prefix is "Point P" or "Link L" ? ["Point P", "Link L"] : [prefix];

            int last = 0;
            foreach (var node in Nodes.Concat(more ?? []))
                foreach (var start in shared)
                    if (node.Title.StartsWith(start) && int.TryParse(node.Title[start.Length..], out int n))
                        last = Math.Max(last, n);
            return prefix + (last + 1);
        }

        public NodeEditorViewModel()
        {
            Nodes.CollectionChanged += (_, e) =>
            {
                foreach (NodeVm node in e.NewItems ?? Array.Empty<NodeVm>())
                {
                    node.PropertyChanged -= OnNodeChanged;   // redo adds the same node again
                    node.PropertyChanged += OnNodeChanged;
                    RememberValues(node);                    // to know the old value later
                }
            };

            if (DesignerProperties.GetIsInDesignMode(new DependencyObject()))
                AddSampleNodes();

            WatchEdits();        // Side and parameters
            ForgetEdits();       // the undo list starts empty

            _savedText = Serialize();
            Nodes.CollectionChanged += (_, _) => GraphChanged();
            Links.CollectionChanged += (_, _) => GraphChanged();
            Side.PropertyChanged += (_, _) => GraphChanged();
            PreviewData.PropertyChanged += (_, _) => GraphChanged();
            Parameters.Changed += GraphChanged;
            TargetParameters.Changed += GraphChanged;
            WatchTargets();

            DataLinks.CollectionChanged += (_, _) => GraphChanged();
            RequestPreview();
        }

        private void AddSampleNodes()
        {
            // paste the cut lines here
            var p2 = new PointNodeVm { Location = new Point(360, 60) };
            var p3 = new PointNodeVm { Title = "Point P3", Type = "Angle and Distance", Location = new Point(700, 140) };
            var number = new NumberNodeVm { Location = new Point(40, 220) };
            Nodes.Add(p2);
            Nodes.Add(p3);
            Nodes.Add(new PointNodeVm { Title = "Point P4", Location = new Point(1040, 60) });
            Nodes.Add(number);

            Connect(p2, p3);
            ConnectData(number.Output, p2.DxPin);
            Nodes.Add(new TextNodeVm { Location = new Point(40, 400) });
            Nodes.Add(new PropertyNodeVm { Location = new Point(360, 520) });
            Nodes.Add(new MethodNodeVm { Location = new Point(700, 520) });
            Nodes.Add(new PropertyNodeVm { Location = new Point(360, 720) });
            Nodes.Add(new MathNodeVm { Location = new Point(40, 620) });
            Nodes.Add(new MathNodeVm { Location = new Point(700, 720) });
        }

        public void ConnectData(PinVm from, PinVm to)
        {
            if (!from.IsOutput || to.IsOutput || from.Node == to.Node) return;
            if (!to.Accepts(from.Type)) return;
            if (!to.Node.HasFlow && DependsOn(from.Node, to.Node)) return;
            if (!IsInOrder(from.Node, to.Node)) return;

            // text inputs keep many wires; the others keep one
            foreach (var old in DataLinks.Where(l => l.To == to && (to.Type != PinType.Text || l.From == from)).ToList())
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

        private void RemoveData(DataLinkVm wire)
        {
            DataLinks.Remove(wire);
            wire.To.IsConnected = DataLinks.Any(l => l.To == wire.To);
            wire.From.IsConnected = DataLinks.Any(l => l.From == wire.From);

            RefreshSource(wire.To);
            ValidateData();
        }

        // true if 'first' is on EVERY flow path that reaches 'later'
        private bool IsBefore(NodeVm first, NodeVm later)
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
        public void Connect(NodeVm from, NodeVm to, bool isNo = false)
        {
            // refuse loops: 'to' must not already lead back to 'from'
            if (from == to || Reaches(to, from, skip: null)) return;

            // each output has one wire: replace the old one
            foreach (var old in Links.Where(l => l.From == from && l.IsNo == isNo).ToList()) Links.Remove(old);
            Links.Add(new LinkVm(from, to, isNo));

            RefreshFlowPins();
        }

        public void Disconnect(NodeVm node, bool isOutput, bool isNo = false)
        {
            var wires = Links.Where(l => isOutput ? l.From == node && l.IsNo == isNo : l.To == node).ToList();
            foreach (var wire in wires) Links.Remove(wire);
            RefreshFlowPins();
        }

        private void RefreshFlowPins()
        {
            foreach (var node in Nodes)
            {
                node.IsFlowOutConnected = Links.Any(l => l.From == node && !l.IsNo);
                node.IsFlowNoConnected = Links.Any(l => l.From == node && l.IsNo);
                node.IsFlowInConnected = Links.Any(l => l.To == node);
            }
            ValidateData();
            RefreshPoints();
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
            to.IsLiteral = wires.Count > 0 && wires[0].From.Node is TextNodeVm;
            to.SourceType = wires.Count > 0 ? wires[0].From.Type : null;
            to.Source = string.Join(",", wires.Select(l => l.From.Node.TextFor(l.From)));
            _system--;
        }

        private void OnNodeChanged(object? sender, PropertyChangedEventArgs e)
        {
            // FIRST: the wires are still as they were before this value
            if (sender is NodeVm changed) ValueChanged(changed, e.PropertyName);

            if (!ScreenOnly.Contains(e.PropertyName ?? "")) GraphChanged();   // run again and redraw

            if (e.PropertyName == nameof(PointNodeVm.HasLink) && sender is PointNodeVm { HasLink: false } point)
                DisconnectData(point.LinkPin);
            // a new output type drops the wires that no longer fit
            if (sender is PropertyNodeVm property && e.PropertyName == nameof(PropertyNodeVm.Property))
                foreach (var wire in DataLinks.Where(l => l.From == property.Output && !l.To.Accepts(l.From.Type)).ToList())
                    RemoveData(wire);

            if (e.PropertyName != nameof(NodeVm.OutputText)) return;
            foreach (var wire in DataLinks.Where(l => l.From.Node == sender).ToList())
                RefreshSource(wire.To);
        }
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

        private void RefreshPoints()
        {
            var points = Nodes.OfType<PointNodeVm>().ToList();
            foreach (var node in points)
                node.Points = ["Origin", .. points.Where(p => IsBefore(p, node)).Select(p => p.OutputText)];
            foreach (var node in Nodes.OfType<LinkNodeVm>())
                node.Points = ["Origin", .. points.Where(p => IsBefore(p, node)).Select(p => p.OutputText)];
        }

        // light up the wires of the pin under the mouse, fade the others
        public void Highlight(PinVm? pin, NodeVm? node = null, string? flowTag = null)
        {
            bool Flow(LinkVm l) => flowTag == "FlowIn" ? l.To == node
                : flowTag != null && l.From == node && l.IsNo == (flowTag == "FlowNo");
            bool Data(DataLinkVm l) => l.From == pin || l.To == pin;

            bool any = Links.Any(Flow) || DataLinks.Any(Data);

            foreach (var l in Links) { l.IsHighlighted = Flow(l); l.IsDimmed = any && !l.IsHighlighted; }
            foreach (var l in DataLinks) { l.IsHighlighted = Data(l); l.IsDimmed = any && !l.IsHighlighted; }
        }
    }
}