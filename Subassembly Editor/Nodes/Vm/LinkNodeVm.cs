using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>A line with a code between two points that already exist.</summary>
    public class LinkNodeVm : SubassemblyNodeVm
    {
        public LinkNodeVm()
        {
            Title = "Link L1";
            StartPin = new(this, type: PinTypes.Point);
            EndPin = new(this, type: PinTypes.Point);
            CodePin = new(this, type: PinType.Text);
            LinkPin = new(this, isOutput: true, PinTypes.Link);

            // refresh the collapsed text when a wired point changes
            foreach (var pin in new[] { StartPin, EndPin })
                pin.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName is nameof(PinVm.Source) or nameof(PinVm.IsConnected)) Refresh();
                };
        }

        /// <summary>An auxiliary link: no code. Set when the node is made.</summary>
        public bool IsAuxiliary { get; set; }
        public bool UsesCodes => !IsAuxiliary;

        public PinVm StartPin { get; }
        public PinVm EndPin { get; }
        public PinVm CodePin { get; }
        public PinVm LinkPin { get; }

        // "Origin" + the points before this node; the editor fills it
        private IReadOnlyList<string> _points = ["Origin"];
        public IReadOnlyList<string> Points
        {
            get => _points;
            set
            {
                if (_points.SequenceEqual(value)) return;
                _points = value;
                OnPropertyChanged(nameof(Points));
                OnPropertyChanged(nameof(Ends));
                OnPropertyChanged(nameof(Start));   // select the values again in the new list
                OnPropertyChanged(nameof(End));
                Refresh();
            }
        }

        // a link joins two POINTS: the Origin is not one
        public IReadOnlyList<string> Ends => [.. Points.Where(p => p != "Origin")];

        private string _start = "", _end = "", _code = "Top";

        public string Start
        {
            get => _start;
            set { if (value is null) return; SetProperty(ref _start, value == "Origin" ? "" : value); Refresh(); }
        }
        public string End
        {
            get => _end;
            set { if (value is null) return; SetProperty(ref _end, value == "Origin" ? "" : value); Refresh(); }
        }
        [CodeList] public string Code { get => _code; set => SetProperty(ref _code, value); }

        private static string Shown(PinVm pin, string chosen) => pin.IsConnected ? pin.Source : chosen;

        public override string Summary => $"{Shown(StartPin, Start)} → {Shown(EndPin, End)}";
        public override string OutputText => Id;   // "Link L2" gives "L2"
        public override string LinkName => IsAuxiliary ? "" : OutputText;
        public override bool MakesLink => !IsAuxiliary;   // a Shape cannot use an auxiliary link

        public override void ShowEarlier(IReadOnlyList<string> points, IReadOnlyList<string> links) =>
            Points = ["Origin", .. points];

        public override void Rename(IReadOnlyDictionary<string, string> points, IReadOnlyDictionary<string, string> links)
        {
            if (points.TryGetValue(Start, out var start)) Start = start;
            if (points.TryGetValue(End, out var end)) End = end;
        }

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline)
        {
            var link = (Core.LinkNode)made;
            return $"{(link.Start.Length == 0 ? "Origin" : link.Start)} → {link.End}";
        }

        public override Core.Node ToCore(string? next, string? nextNo)
        {
            var (start, end) = (Value(StartPin, Start), Value(EndPin, End));
            // not finished yet: a link of no length, so the run does not stop (export is blocked by the warning)
            if (start.Length == 0 || end.Length == 0) start = end = "Origin";

            return IsAuxiliary
                ? new Core.AuxiliaryLinkNode { Id = Id, Next = next, Start = start, End = end }
                : new Core.LinkNode { Id = Id, Next = next, Start = start, End = end, Code = Value(CodePin, Code) };
        }

        public override string Warning
        {
            get
            {
                if (Shown(StartPin, Start).Length == 0 || Shown(EndPin, End).Length == 0)
                    return "Choose the Start and End points";

                var missing = new List<string>();
                if (!StartPin.IsConnected && !Ends.Contains(Start)) missing.Add(Start);
                if (!EndPin.IsConnected && !Ends.Contains(End)) missing.Add(End);
                if (missing.Count > 0) return $"Not before this node: {string.Join(", ", missing.Distinct())}";

                return Shown(StartPin, Start) == Shown(EndPin, End) ? "Choose two different points" : "";
            }
        }
        private void Refresh()
        {
            OnPropertyChanged(nameof(Summary));
            OnPropertyChanged(nameof(Warning));
            OnPropertyChanged(nameof(HasWarning));
        }
    }
}