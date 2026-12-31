using Subassembly_Editor.Debugging;
using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>Rounds the corner of two links with an arc. It makes the arc's two end points itself.</summary>
    public class FilletArcNodeVm : SubassemblyNodeVm
    {
        private string _first = "", _second = "", _roundBy = "By Radius";
        private string _parameter = "1", _tessellation = "8";
        private string _code = "Top", _startCode = "", _endCode = "";

        public FilletArcNodeVm()
        {
            Title = "Fillet Arc L1";
            FirstLinkPin = new(this, type: PinTypes.Link);
            SecondLinkPin = new(this, type: PinTypes.Link);
            ParameterPin = new(this);
            TessellationPin = new(this);
            CodePin = new(this, type: PinType.Text);
            StartCodePin = new(this, type: PinType.Text);
            EndCodePin = new(this, type: PinType.Text);
            StartPointPin = new(this, isOutput: true, PinTypes.Point);
            EndPointPin = new(this, isOutput: true, PinTypes.Point);
            LinkPin = new(this, isOutput: true, PinTypes.Link);

            // the automatic point names come from the title
            PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Title)) RefreshNames(); };
            foreach (var pin in new[] { FirstLinkPin, SecondLinkPin, ParameterPin })
                pin.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName is nameof(PinVm.Source) or nameof(PinVm.IsConnected)) Refresh();
                };
        }

        public PinVm FirstLinkPin { get; }
        public PinVm SecondLinkPin { get; }
        public PinVm ParameterPin { get; }
        public PinVm TessellationPin { get; }
        public PinVm CodePin { get; }
        public PinVm StartCodePin { get; }
        public PinVm EndCodePin { get; }
        public PinVm StartPointPin { get; }
        public PinVm EndPointPin { get; }
        public PinVm LinkPin { get; }

        // the links before this node; the editor fills the list
        private IReadOnlyList<string> _links = [];
        public IReadOnlyList<string> Links => _links;

        public override void ShowAllLinks(IReadOnlyList<string> links)
        {
            if (_links.SequenceEqual(links)) return;
            _links = [.. links];
            OnPropertyChanged(nameof(Links));
            // select the values again in the new list
            OnPropertyChanged(nameof(FirstLink));
            OnPropertyChanged(nameof(SecondLink));
            RefreshWarning();
        }

        public IReadOnlyList<string> RoundByOptions { get; } = Core.FilletArcNode.RoundByOptions;
        public string RoundBy
        {
            get => _roundBy;
            set { if (value is null) return; SetProperty(ref _roundBy, value); OnPropertyChanged(nameof(ParameterLabel)); Refresh(); }
        }
        public string ParameterLabel => RoundBy == "By Radius" ? "Radius" : "Length";

        public string FirstLink
        {
            get => _first;
            set { if (value is null) return; SetProperty(ref _first, value); Refresh(); }
        }
        public string SecondLink
        {
            get => _second;
            set { if (value is null) return; SetProperty(ref _second, value); Refresh(); }
        }
        [Formula] public string RoundParameter { get => _parameter; set { SetProperty(ref _parameter, value); Refresh(); } }
        [Formula] public string Tessellation { get => _tessellation; set => SetProperty(ref _tessellation, value); }
        [CodeList] public string Code { get => _code; set => SetProperty(ref _code, value); }
        [CodeList] public string StartPointCode { get => _startCode; set => SetProperty(ref _startCode, value); }
        [CodeList] public string EndPointCode { get => _endCode; set => SetProperty(ref _endCode, value); }

        // ---- names: "Fillet Arc L3" makes the link L3 and the points P3 and P4 ----
        public override int Numbers => 2;
        private int Number => int.TryParse(Id.TrimStart('L'), out int n) ? n : 1;
        public string StartPointName => $"P{Number}";
        public string EndPointName => $"P{Number + 1}";

        private void RefreshNames()
        {
            OnPropertyChanged(nameof(StartPointName));
            OnPropertyChanged(nameof(EndPointName));
            OnPropertyChanged(nameof(PointNames));
            OnPropertyChanged(nameof(OutputText));   // wires from the outputs show the new names
            Refresh();
        }

        // ---- what the editor asks every node ----
        public override IReadOnlyList<string> PointNames => [StartPointName, EndPointName];
        public override string LinkName => Id;
        public override bool HasStraightLinks => false;
        public override bool MakesLink => true;
        public override string OutputText => Id;
        public override string TextFor(PinVm pin) =>
            pin == StartPointPin ? StartPointName : pin == EndPointPin ? EndPointName : LinkName;

        public override void Rename(IReadOnlyDictionary<string, string> points, IReadOnlyDictionary<string, string> links)
        {
            if (links.TryGetValue(FirstLink, out var first)) FirstLink = first;
            if (links.TryGetValue(SecondLink, out var second)) SecondLink = second;
        }

        private static string Shown(PinVm pin, string chosen) => pin.IsConnected ? pin.Source : chosen;

        public override string Summary =>
            $"{Shown(FirstLinkPin, FirstLink)} ⌒ {Shown(SecondLinkPin, SecondLink)} · {ParameterLabel.ToLowerInvariant()} {Shown(ParameterPin, RoundParameter)}";

        public override string Warning
        {
            get
            {
                (PinVm Pin, string Name)[] used = [(FirstLinkPin, FirstLink), (SecondLinkPin, SecondLink)];
                if (used.Any(x => Shown(x.Pin, x.Name).Length == 0)) return "Choose two links";

                var missing = used.Where(x => !x.Pin.IsConnected && !Links.Contains(x.Name))
                    .Select(x => x.Name).Distinct().ToList();
                if (missing.Count > 0) return $"Not before this node: {string.Join(", ", missing)}";

                return Shown(FirstLinkPin, FirstLink) == Shown(SecondLinkPin, SecondLink) ? "Choose two different links" : "";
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

        // the run then names the problem
        private static string LinkValue(PinVm pin, string chosen) =>
            Value(pin, chosen) is { Length: > 0 } name ? name : "(not chosen)";

        private static string? OrNone(string code) => code.Length > 0 ? code : null;

        public override Core.Node ToCore(string? next, string? nextNo) => new Core.FilletArcNode
        {
            Id = Id,
            Next = next,
            LinkId = LinkName,   // without it Core picks its own number
            FirstLink = LinkValue(FirstLinkPin, FirstLink),
            SecondLink = LinkValue(SecondLinkPin, SecondLink),
            Tessellation = Value(TessellationPin, Tessellation),
            RoundBy = RoundBy,
            RoundParameter = Value(ParameterPin, RoundParameter),
            StartPointName = StartPointName,
            EndPointName = EndPointName,
            Start = StartPointName,
            End = EndPointName,
            StartPointCode = OrNone(Value(StartCodePin, StartPointCode)),
            EndPointCode = OrNone(Value(EndCodePin, EndPointCode)),
            Code = Value(CodePin, Code)
        };

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline) =>
            $"{StartPointName} → {EndPointName}";

        // the values panel: one row for each point
        public override IEnumerable<(string Name, string Text)> DebugPoints(string stepText, Core.Result result, Core.BaselineValues baseline) =>
            PointNames.Select(name => (name,
                result.Points.LastOrDefault(p => p.Name == name) is { } p ? DebugRun.Describe(p.X, p.Y, baseline) : ""));
    }
}