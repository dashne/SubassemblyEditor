using Subassembly_Editor.Debugging;
using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>A point where links or slope lines cross.</summary>
    public class IntersectionNodeVm : SubassemblyNodeVm
    {
        public const string TwoLinks = "Intersection: Two Links";
        public const string LinkAndSlope = "Intersection: Link and Point Slope";
        public const string TwoSlopes = "Intersection: Two Point Slopes";

        private string _type = TwoLinks;
        private string _link1 = "", _link2 = "", _link = "";
        private string _point = "", _point1 = "", _point2 = "";
        private string _slope = "-2%", _slope1 = "-2%", _slope2 = "2%", _code = "Crown";
        private bool _extend1, _extend2, _extendLink, _extendSlope, _reverseSlope;
        private bool _extendSlope1, _extendSlope2, _reverseSlope1, _reverseSlope2;

        public IntersectionNodeVm()
        {
            Title = "Intersection P1";
            Link1Pin = new(this, type: PinTypes.Link);
            Link2Pin = new(this, type: PinTypes.Link);
            LinkPin = new(this, type: PinTypes.Link);
            PointPin = new(this, type: PinTypes.Point);
            Point1Pin = new(this, type: PinTypes.Point);
            Point2Pin = new(this, type: PinTypes.Point);
            SlopePin = new(this); Slope1Pin = new(this); Slope2Pin = new(this);
            CodePin = new(this, type: PinType.Text);
            OutPin = new(this, isOutput: true, PinTypes.Point);

            // wires from the output show the new name
            PropertyChanged += (_, e) =>
            {
                if (e.PropertyName != nameof(Title)) return;
                OnPropertyChanged(nameof(PointNames));
                OnPropertyChanged(nameof(OutputText));
            };
            foreach (var pin in new[] { Link1Pin, Link2Pin, LinkPin, PointPin, Point1Pin, Point2Pin, SlopePin, Slope1Pin, Slope2Pin })
                pin.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName is nameof(PinVm.Source) or nameof(PinVm.IsConnected)) Refresh();
                };
        }

        // the auxiliary kind is the same node: no code, AP name
        public bool IsAuxiliary { get; set; }
        public bool UsesCodes => !IsAuxiliary;

        public PinVm Link1Pin { get; }
        public PinVm Link2Pin { get; }
        public PinVm LinkPin { get; }
        public PinVm PointPin { get; }
        public PinVm Point1Pin { get; }
        public PinVm Point2Pin { get; }
        public PinVm SlopePin { get; }
        public PinVm Slope1Pin { get; }
        public PinVm Slope2Pin { get; }
        public PinVm CodePin { get; }
        public PinVm OutPin { get; }

        public IReadOnlyList<string> Types { get; } = Core.AuxiliaryIntersectionNode.IntersectionTypes;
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
        public bool UsesTwoLinks => Type == TwoLinks;
        public bool UsesLinkAndSlope => Type == LinkAndSlope;
        public bool UsesTwoSlopes => Type == TwoSlopes;

        // ---- what exists before this node; the editor fills it ----
        // only real points: Composer does not accept the Origin here
        private IReadOnlyList<string> _points = [], _links = [];
        public IReadOnlyList<string> Points => _points;
        public IReadOnlyList<string> Links => _links;

        public override void ShowEarlier(IReadOnlyList<string> points, IReadOnlyList<string> links)
        {
            IReadOnlyList<string> list = [.. points];
            if (_points.SequenceEqual(list)) return;
            _points = list;
            OnPropertyChanged(nameof(Points));
            // select the values again in the new list
            OnPropertyChanged(nameof(Point));
            OnPropertyChanged(nameof(Point1));
            OnPropertyChanged(nameof(Point2));
            RefreshWarning();
        }

        // an intersection can also use auxiliary links
        public override void ShowAllLinks(IReadOnlyList<string> links)
        {
            if (_links.SequenceEqual(links)) return;
            _links = links;
            OnPropertyChanged(nameof(Links));
            OnPropertyChanged(nameof(Link1));
            OnPropertyChanged(nameof(Link2));
            OnPropertyChanged(nameof(Link));
            RefreshWarning();
        }

        public string Link1 { get => _link1; set => Set(ref _link1, value); }
        public string Link2 { get => _link2; set => Set(ref _link2, value); }
        public string Link { get => _link; set => Set(ref _link, value); }
        public string Point { get => _point; set => Set(ref _point, NoOrigin(value)); }
        public string Point1 { get => _point1; set => Set(ref _point1, NoOrigin(value)); }
        public string Point2 { get => _point2; set => Set(ref _point2, NoOrigin(value)); }
        [Formula] public string Slope { get => _slope; set => Set(ref _slope, value); }
        [Formula] public string Slope1 { get => _slope1; set => Set(ref _slope1, value); }
        [Formula] public string Slope2 { get => _slope2; set => Set(ref _slope2, value); }
        [CodeList] public string Code { get => _code; set => SetProperty(ref _code, value); }

        public bool ExtendLink1 { get => _extend1; set => SetProperty(ref _extend1, value); }
        public bool ExtendLink2 { get => _extend2; set => SetProperty(ref _extend2, value); }
        public bool ExtendLink { get => _extendLink; set => SetProperty(ref _extendLink, value); }
        public bool ExtendSlope { get => _extendSlope; set => SetProperty(ref _extendSlope, value); }
        public bool ReverseSlope { get => _reverseSlope; set => SetProperty(ref _reverseSlope, value); }
        public bool ExtendSlope1 { get => _extendSlope1; set => SetProperty(ref _extendSlope1, value); }
        public bool ExtendSlope2 { get => _extendSlope2; set => SetProperty(ref _extendSlope2, value); }
        public bool ReverseSlope1 { get => _reverseSlope1; set => SetProperty(ref _reverseSlope1, value); }
        public bool ReverseSlope2 { get => _reverseSlope2; set => SetProperty(ref _reverseSlope2, value); }

        // older saved files say "Origin", which is not a point here
        private static string NoOrigin(string value) => value == "Origin" ? "" : value;

        private void Set(ref string field, string value, [System.Runtime.CompilerServices.CallerMemberName] string name = "")
        {
            if (value is null) return;   // a drop-down whose list is changing
            SetProperty(ref field, value, name);
            Refresh();
        }

        public override void Rename(IReadOnlyDictionary<string, string> points, IReadOnlyDictionary<string, string> links)
        {
            if (links.TryGetValue(Link1, out var first)) Link1 = first;
            if (links.TryGetValue(Link2, out var second)) Link2 = second;
            if (links.TryGetValue(Link, out var link)) Link = link;
            if (points.TryGetValue(Point, out var point)) Point = point;
            if (points.TryGetValue(Point1, out var point1)) Point1 = point1;
            if (points.TryGetValue(Point2, out var point2)) Point2 = point2;
        }

        // ---- names: "Intersection P3" makes P3, "AuxIntersection AP3" makes AP3 ----
        public override string OutputText => Id;
        public override string PointName => Id;

        private static string Shown(PinVm pin, string chosen) => pin.IsConnected ? pin.Source : chosen;

        public override string Summary => Type switch
        {
            LinkAndSlope => $"{Shown(LinkPin, Link)} × slope {Shown(SlopePin, Slope)} from {Shown(PointPin, Point)}",
            TwoSlopes => $"{Shown(Point1Pin, Point1)} {Shown(Slope1Pin, Slope1)} × {Shown(Point2Pin, Point2)} {Shown(Slope2Pin, Slope2)}",
            _ => $"{Shown(Link1Pin, Link1)} × {Shown(Link2Pin, Link2)}"
        };

        public override string Warning
        {
            get
            {
                var links = new List<(PinVm Pin, string Name)>();
                var points = new List<(PinVm Pin, string Name)>();
                if (UsesTwoLinks) links.AddRange([(Link1Pin, Link1), (Link2Pin, Link2)]);
                if (UsesLinkAndSlope) { links.Add((LinkPin, Link)); points.Add((PointPin, Point)); }
                if (UsesTwoSlopes) points.AddRange([(Point1Pin, Point1), (Point2Pin, Point2)]);

                if (links.Any(x => Shown(x.Pin, x.Name).Length == 0))
                    return UsesTwoLinks ? "Choose two links" : "Choose a link";
                if (points.Any(x => Shown(x.Pin, x.Name).Length == 0))
                    return UsesTwoSlopes ? "Choose two points" : "Choose a point";

                var missing = links.Where(x => !x.Pin.IsConnected && !Links.Contains(x.Name))
                    .Concat(points.Where(x => !x.Pin.IsConnected && !Points.Contains(x.Name)))
                    .Select(x => x.Name).Distinct().ToList();
                if (missing.Count > 0) return $"Not before this node: {string.Join(", ", missing)}";

                return UsesTwoLinks && Shown(Link1Pin, Link1) == Shown(Link2Pin, Link2) ? "Choose two different links" : "";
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

        // an empty link or point is "not chosen"
        private static string? Chosen(string name) => name.Length > 0 ? name : null;
        private string LinkValue(PinVm pin, string chosen) => Value(pin, chosen);
        // the run then names the problem; an empty name would read as point ''
        private static string PointValue(PinVm pin, string chosen) =>
            Value(pin, chosen) is { Length: > 0 } name ? name : "(not chosen)";
        private string SlopeValue(PinVm pin, string typed) => Percent(Value(pin, typed));

        public override Core.Node ToCore(string? next, string? nextNo)
        {
            var node = new Core.AuxiliaryIntersectionNode
            {
                Id = Id,
                PointId = Id,   // without it Core gives the point another number
                Next = next,
                IntersectionType = Type,
                Link1 = Chosen(LinkValue(Link1Pin, Link1)),
                Link2 = Chosen(LinkValue(Link2Pin, Link2)),
                ExtendLink1 = ExtendLink1,
                ExtendLink2 = ExtendLink2,
                Link = Chosen(LinkValue(LinkPin, Link)),
                Point = PointValue(PointPin, Point),
                IntersectionSlope = SlopeValue(SlopePin, Slope),
                ExtendLink = ExtendLink,
                ExtendSlope = ExtendSlope,
                ReverseSlope = ReverseSlope,
                Point1 = PointValue(Point1Pin, Point1),
                Slope1 = SlopeValue(Slope1Pin, Slope1),
                Point2 = PointValue(Point2Pin, Point2),
                Slope2 = SlopeValue(Slope2Pin, Slope2),
                ExtendSlope1 = ExtendSlope1,
                ExtendSlope2 = ExtendSlope2,
                ReverseSlope1 = ReverseSlope1,
                ReverseSlope2 = ReverseSlope2
            };
            if (IsAuxiliary) return node;

            // the same geometry, as a normal point with a code
            return new Core.IntersectionPointNode
            {
                Id = node.Id,
                PointId = node.PointId,
                Next = node.Next,
                Code = Value(CodePin, Code),
                LinkCode = null,
                IntersectionType = node.IntersectionType,
                Link1 = node.Link1,
                Link2 = node.Link2,
                ExtendLink1 = node.ExtendLink1,
                ExtendLink2 = node.ExtendLink2,
                Link = node.Link,
                Point = node.Point,
                IntersectionSlope = node.IntersectionSlope,
                ExtendLink = node.ExtendLink,
                ExtendSlope = node.ExtendSlope,
                ReverseSlope = node.ReverseSlope,
                Point1 = node.Point1,
                Slope1 = node.Slope1,
                Point2 = node.Point2,
                Slope2 = node.Slope2,
                ExtendSlope1 = node.ExtendSlope1,
                ExtendSlope2 = node.ExtendSlope2,
                ReverseSlope1 = node.ReverseSlope1,
                ReverseSlope2 = node.ReverseSlope2
            };
        }

        private Core.Point? Made(Core.Result result) =>
            (IsAuxiliary ? result.AuxiliaryPoints : result.Points).LastOrDefault(p => p.Name == Id);

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline) =>
            Made(result) is { } p ? DebugRun.Describe(p.X, p.Y, baseline) : "";

        public override IEnumerable<(string Name, string Text)> DebugPoints(string stepText, Core.Result result,
            Core.BaselineValues baseline) => Made(result) is null ? [] : [(Id, stepText)];
    }
}