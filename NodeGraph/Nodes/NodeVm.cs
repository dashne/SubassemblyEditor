using System.Reflection;
using System.Windows;
using WPFLib.Common;

namespace NodeGraph.Nodes
{
    public enum DebugState { None, Done, Now, Error, Next, Skipped }
    public class NodeVm : ViewModelBase
    {
        private string _title = "Node";

        private DebugState _debugState;
        public DebugState DebugState { get => _debugState; set => SetProperty(ref _debugState, value); }

        private string _debugText = "";
        public string DebugText { get => _debugText; set => SetProperty(ref _debugText, value); }

        private Point _location;
        private bool _isSelected;
        private bool _isExpanded = true;

        public string Title { get => _title; set => SetProperty(ref _title, value); }
        public Point Location
        {
            get => _location;
            set
            {
                SetProperty(ref _location, value);
                OnPropertyChanged(nameof(FlowInPoint));
                OnPropertyChanged(nameof(FlowOutPoint));
                OnPropertyChanged(nameof(StubIn));
            }
        }

        public virtual bool HasFlow => true;
        public virtual string OutputText => Title;
        /// <summary>One line shown when the node is collapsed.</summary>
        public virtual string Summary => "";
        /// <summary>How many numbers the title takes: with 2, "... 3" also uses 4.</summary>
        public virtual int Numbers => 1;
        /// <summary>Numbers the node holds in another row than its title's, written like a title ("Point P5"). Empty: none.</summary>
        public virtual string ReservedName => "";
        /// <summary>How many numbers ReservedName takes.</summary>
        public virtual int ReservedNumbers => 1;
        public virtual string TextFor(PinVm pin) => OutputText;
        /// <summary>True when a wired field shows this node's text as written, not as an expression.</summary>
        public virtual bool GivesLiteral => false;

        // wires of a node inside a group box end on the box
        public Point FlowInPoint => FoldBox is { } box ? new(box.X + 1, box.Y + 18.5)
            : new(Location.X + 1, Location.Y + 18.5);
        public Point FlowOutPoint => OutPoint(0);

        /// <summary>Where the wire of this output starts. Named outputs are rows below the title.</summary>
        public Point OutPoint(int output) => FoldBox is { } box ? new(box.X + 239, box.Y + 18.5)
            : new(Location.X + 239, Location.Y + (HasOutputRows ? 48.5 + 26 * Row(output) : 18.5));

        private int Row(int output) => Math.Max(0, OutputIds.ToList().IndexOf(output));
        public bool IsSelected { get => _isSelected; set => SetProperty(ref _isSelected, value); }
        public bool IsExpanded { get => _isExpanded; set => SetProperty(ref _isExpanded, value); }



        private bool _isFlowInConnected, _isFlowOutConnected;

        public bool IsFlowInConnected { get => _isFlowInConnected; set => SetProperty(ref _isFlowInConnected, value); }
        public bool IsFlowOutConnected { get => _isFlowOutConnected; set => SetProperty(ref _isFlowOutConnected, value); }

        public virtual bool HasNoOutput => false;   // true for a node with a "No" output

        /// <summary>The names of the two outputs of a node that has them.</summary>
        public virtual string YesLabel => "True";
        public virtual string NoLabel => "False";

        // ---- flow outputs: a node with its own list of outputs overrides these ----

        /// <summary>The output numbers, from the top row down. A wire keeps the number, not the row.</summary>
        public virtual IReadOnlyList<int> OutputIds => HasNoOutput ? [0, 1] : [0];
        public virtual string OutputName(int output) => output == 0 ? YesLabel : NoLabel;
        public virtual string OutputColor(int output) => output == 0 ? "#6EE787" : "#FF7B7B";

        public bool HasOutputRows => HasNoOutput || OutputIds.Count > 1;

        private IReadOnlyList<FlowOutputVm>? _outputs;
        /// <summary>The output rows of the card; empty for a node with one plain output.</summary>
        public IReadOnlyList<FlowOutputVm> Outputs => _outputs ??= !HasOutputRows ? []
            : OutputIds.Select(id => new FlowOutputVm(this, id)).ToList();

        /// <summary>Call this when the outputs or their names changed.</summary>
        protected void RefreshOutputs()
        {
            if (_outputs != null && _outputs.Select(o => o.Index).SequenceEqual(OutputIds))
            {
                foreach (var row in _outputs) row.Refresh();
                return;
            }
            _outputs = null;
            OnPropertyChanged(nameof(Outputs));        // the editor removes wires of removed outputs
            OnPropertyChanged(nameof(FlowOutPoint));   // the other wires follow their rows
        }

        /// <summary>Length of the short wire to a node that is outside the open group.</summary>
        public const double Stub = 130;
        public Point StubIn => new(FlowInPoint.X - Stub, FlowInPoint.Y);
        public Point StubAfter(int output) => new(OutPoint(output).X + Stub, OutPoint(output).Y);

        // ---- groups: only what you see, never saved with the node ----

        public GroupVm? Group { get; internal set; }

        /// <summary>The box that has the node inside, on the open page.</summary>
        public GroupVm? FoldedIn { get; private set; }
        public Point? FoldBox { get; private set; }
        /// <summary>True when the node is not inside the open group.</summary>
        public bool IsOutside { get; private set; }
        public bool IsOffPage => FoldedIn != null || IsOutside;

        internal void SetPage(GroupVm? box, bool outside)
        {
            if (box == FoldedIn && box?.Location == FoldBox && outside == IsOutside) return;
            FoldedIn = box;
            FoldBox = box?.Location;
            IsOutside = outside;
            foreach (var name in new[] { nameof(IsOutside), nameof(IsOffPage), nameof(FlowInPoint),
                         nameof(FlowOutPoint), nameof(StubIn) })
                OnPropertyChanged(name);
        }

        /// <summary>A change that only moves things on the screen.</summary>
        internal static bool IsPageOnly(string? property) => property is nameof(IsOutside) or nameof(IsOffPage)
            or nameof(StubIn);

        // ---- what each node type answers for itself (override only what you need) ----

        /// <summary>"Point P2" gives "P2".</summary>
        public string Id => Title[(Title.LastIndexOf(' ') + 1)..];

        public virtual string Warning => "";
        public bool HasWarning => Warning.Length > 0;

        // a wired field gives the wired expression, otherwise the typed text
        protected static string Value(PinVm pin, string typed) => pin.IsConnected ? pin.Source : typed;

        // the values that describe a node (for copy and save)
        public IEnumerable<PropertyInfo> SavedProperties() => GetType().GetProperties()
            .Where(p => p.SetMethod is { IsPublic: true } && IsSaved(p.Name));

        /// <summary>The size of the card on screen; the view reports it (for Frame all).</summary>
        public Size ScreenSize { get; set; }

        // false for what only belongs to the screen
        protected virtual bool IsSaved(string property) => property is not ("IsSelected" or "IsFlowInConnected"
            or "IsFlowOutConnected" or "DebugState" or "DebugText"
            or "ScreenSize");

        // a new node of the same type with the same values
        public NodeVm Clone()
        {
            var copy = (NodeVm)Activator.CreateInstance(GetType())!;
            foreach (var p in SavedProperties())
                p.SetValue(copy, p.GetValue(this));
            return copy;
        }

        /// <summary>All pins of this node, in the order they are declared.</summary>
        public IEnumerable<PinVm> Pins => PinProperties().Select(p => (PinVm)p.GetValue(this)!);

        private IEnumerable<PropertyInfo> PinProperties() =>
            GetType().GetProperties().Where(p => p.PropertyType == typeof(PinVm));

        public string PinName(PinVm pin) => PinProperties().First(p => Equals(p.GetValue(this), pin)).Name;

        public PinVm Pin(string name) => (PinVm)PinProperties().First(p => p.Name == name).GetValue(this)!;

        // my pin that matches a pin of the original node
        public PinVm SamePin(PinVm other) => Pin(other.Node.PinName(other));
    }
}