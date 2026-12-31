using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>A curved link between two points: an arc or a parabola.</summary>
    public class CurveNodeVm : SubassemblyNodeVm
    {
        public const string ArcCenter = "Arc: General";
        public const string ArcThreePoints = "Arc: Three Points";
        public const string Parabola = "Parabola: General";

        private string _type = ArcCenter;
        private string _start = "", _end = "", _center = "", _arcPoint = "";
        private string _tessellation = "12", _midOrdinate = "0.5", _code = "Top";

        public CurveNodeVm()
        {
            Title = "Curve L1";
            StartPin = new(this, type: PinTypes.Point);
            EndPin = new(this, type: PinTypes.Point);
            CenterPin = new(this, type: PinTypes.Point);
            ArcPointPin = new(this, type: PinTypes.Point);
            MidOrdinatePin = new(this);
            TessellationPin = new(this);
            CodePin = new(this, type: PinType.Text);
            LinkPin = new(this, isOutput: true, PinTypes.Link);

            foreach (var pin in new[] { StartPin, EndPin, CenterPin, ArcPointPin, MidOrdinatePin })
                pin.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName is nameof(PinVm.Source) or nameof(PinVm.IsConnected)) Refresh();
                };
        }

        // the auxiliary kind is the same node: no code, AL name
        public bool IsAuxiliary { get; set; }
        public bool UsesCodes => !IsAuxiliary;

        public PinVm StartPin { get; }
        public PinVm EndPin { get; }
        public PinVm CenterPin { get; }
        public PinVm ArcPointPin { get; }
        public PinVm MidOrdinatePin { get; }
        public PinVm TessellationPin { get; }
        public PinVm CodePin { get; }
        public PinVm LinkPin { get; }

        public IReadOnlyList<string> Types { get; } = Core.AuxiliaryCurveNode.CreationTypes;
        public string Type
        {
            get => _type;
            set
            {
                if (value is null) return;
                SetProperty(ref _type, value);
                OnPropertyChanged("");   // the visible rows depend on the type
            }
        }
        public bool UsesCenter => Type == ArcCenter;
        public bool UsesArcPoint => Type == ArcThreePoints;
        public bool UsesMidOrdinate => Type == Parabola;

        // only real points: the Origin is not one. The editor fills the list
        private IReadOnlyList<string> _points = [];
        public IReadOnlyList<string> Points => _points;

        public override void ShowEarlier(IReadOnlyList<string> points, IReadOnlyList<string> links)
        {
            if (_points.SequenceEqual(points)) return;
            _points = [.. points];
            OnPropertyChanged(nameof(Points));
            // select the values again in the new list
            OnPropertyChanged(nameof(Start));
            OnPropertyChanged(nameof(End));
            OnPropertyChanged(nameof(Center));
            OnPropertyChanged(nameof(ArcPoint));
            RefreshWarning();
        }

        public string Start { get => _start; set => Set(ref _start, value); }
        public string End { get => _end; set => Set(ref _end, value); }
        public string Center { get => _center; set => Set(ref _center, value); }
        public string ArcPoint { get => _arcPoint; set => Set(ref _arcPoint, value); }
        [Formula] public string MidOrdinate { get => _midOrdinate; set => Set(ref _midOrdinate, value); }
        [Formula] public string Tessellation { get => _tessellation; set => Set(ref _tessellation, value); }
        [CodeList] public string Code { get => _code; set => SetProperty(ref _code, value); }

        private void Set(ref string field, string value, [System.Runtime.CompilerServices.CallerMemberName] string name = "")
        {
            if (value is null) return;   // a drop-down whose list is changing
            SetProperty(ref field, value, name);
            Refresh();
        }

        public override void Rename(IReadOnlyDictionary<string, string> points, IReadOnlyDictionary<string, string> links)
        {
            if (points.TryGetValue(Start, out var start)) Start = start;
            if (points.TryGetValue(End, out var end)) End = end;
            if (points.TryGetValue(Center, out var center)) Center = center;
            if (points.TryGetValue(ArcPoint, out var arc)) ArcPoint = arc;
        }

        // ---- names: "Curve L3" makes L3, "AuxCurve AL3" makes AL3 ----
        public override string OutputText => Id;
        public override string LinkName => Id;
        public override bool HasStraightLinks => false;
        public override bool MakesLink => !IsAuxiliary;   // a Shape cannot use an auxiliary link

        private static string Shown(PinVm pin, string chosen) => pin.IsConnected ? pin.Source : chosen;

        public override string Summary
        {
            get
            {
                string ends = $"{Shown(StartPin, Start)} → {Shown(EndPin, End)}";
                if (UsesCenter) return $"{ends}, center {Shown(CenterPin, Center)}";
                if (UsesArcPoint) return $"{ends} through {Shown(ArcPointPin, ArcPoint)}";
                return $"{ends}, mid {Shown(MidOrdinatePin, MidOrdinate)}";
            }
        }

        public override string Warning
        {
            get
            {
                var used = new List<(PinVm Pin, string Name)> { (StartPin, Start), (EndPin, End) };
                if (UsesCenter) used.Add((CenterPin, Center));
                if (UsesArcPoint) used.Add((ArcPointPin, ArcPoint));

                if (used.Any(x => Shown(x.Pin, x.Name).Length == 0))
                    return UsesCenter ? "Choose Start, End and Center"
                         : UsesArcPoint ? "Choose Start, End and Arc point" : "Choose the Start and End points";

                var missing = used.Where(x => !x.Pin.IsConnected && !Points.Contains(x.Name))
                    .Select(x => x.Name).Distinct().ToList();
                if (missing.Count > 0) return $"Not before this node: {string.Join(", ", missing)}";

                return used.Select(x => Shown(x.Pin, x.Name)).Distinct().Count() < used.Count
                    ? "Choose different points" : "";
            }
        }

        private void Refresh()
        {
            OnPropertyChanged(nameof(Summary));
            RefreshWarning();
        }
        private void RefreshWarning()
        {
            OnPropertyChanged(nameof(Warning));
            OnPropertyChanged(nameof(HasWarning));
        }

        // the run then names the problem; an empty name would read as point ''
        private static string PointValue(PinVm pin, string chosen) =>
            Value(pin, chosen) is { Length: > 0 } name ? name : "(not chosen)";

        public override Core.Node ToCore(string? next, string? nextNo)
        {
            var (start, end) = (PointValue(StartPin, Start), PointValue(EndPin, End));
            // only the fields this type uses
            string center = UsesCenter ? PointValue(CenterPin, Center) : "";
            string arc = UsesArcPoint ? PointValue(ArcPointPin, ArcPoint) : "";
            string mid = UsesMidOrdinate ? Value(MidOrdinatePin, MidOrdinate) : "0";
            string tessellation = Value(TessellationPin, Tessellation);

            return IsAuxiliary
                ? new Core.AuxiliaryCurveNode
                {
                    Id = Id,
                    Next = next,
                    CreationType = Type,
                    Start = start,
                    End = end,
                    StartPoint = start,
                    EndPoint = end,
                    CenterPoint = center,
                    ArcPoint = arc,
                    MidOrdinate = mid,
                    ArcTessellation = tessellation
                }
                : new Core.CurveNode
                {
                    Id = Id,
                    Next = next,
                    CreationType = Type,
                    LinkId = Id,   // without it Core picks its own number
                    Start = start,
                    End = end,
                    StartPoint = start,
                    EndPoint = end,
                    CenterPoint = center,
                    ArcPoint = arc,
                    MidOrdinate = mid,
                    ArcTessellation = tessellation,
                    Code = Value(CodePin, Code)
                };
        }

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline) =>
            $"{Shown(StartPin, Start)} → {Shown(EndPin, End)}";
    }
}