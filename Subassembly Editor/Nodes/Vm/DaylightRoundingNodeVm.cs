using Subassembly_Editor.Debugging;
using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>Rounds the place where a link meets a surface. It makes the curve's two end points itself.</summary>
    public class DaylightRoundingNodeVm : SubassemblyNodeVm
    {
        private const string None = PointNodeVm.NoTarget;

        private string _link = "", _surfaceTarget = None, _roundOption = "Arc Rounding", _roundBy = "By Radius";
        private string _parameter = "1", _tessellation = "8";
        private string _code = "Top", _startCode = "", _endCode = "";
        private IReadOnlyList<string> _links = [], _surfaces = [None];

        public DaylightRoundingNodeVm()
        {
            Title = "Daylight Rounding L1";
            LinkInPin = new(this, type: PinTypes.Link);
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
            foreach (var pin in new[] { LinkInPin, ParameterPin })
                pin.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName is nameof(PinVm.Source) or nameof(PinVm.IsConnected)) Refresh();
                };
        }

        public PinVm LinkInPin { get; }
        public PinVm ParameterPin { get; }
        public PinVm TessellationPin { get; }
        public PinVm CodePin { get; }
        public PinVm StartCodePin { get; }
        public PinVm EndCodePin { get; }
        public PinVm StartPointPin { get; }
        public PinVm EndPointPin { get; }
        public PinVm LinkPin { get; }

        // the links before this node; the editor fills the list
        public IReadOnlyList<string> Links => _links;
        public IReadOnlyList<string> SurfaceTargets => _surfaces;

        public override void ShowAllLinks(IReadOnlyList<string> links)
        {
            if (_links.SequenceEqual(links)) return;
            _links = [.. links];
            OnPropertyChanged(nameof(Links));
            OnPropertyChanged(nameof(DaylightLink));   // select the value again in the new list
            RefreshWarning();
        }

        public override void ShowTargets(IReadOnlyList<string> offsets, IReadOnlyList<string> elevations,
                                         IReadOnlyList<string> surfaces)
        {
            _surfaces = surfaces;   // "(none)" is already first
            OnPropertyChanged(nameof(SurfaceTargets));
            OnPropertyChanged(nameof(SurfaceTarget));
            RefreshWarning();
        }

        public string DaylightLink
        {
            get => _link;
            set { if (value is null) return; SetProperty(ref _link, value); Refresh(); }
        }

        [TargetName]
        public string SurfaceTarget
        {
            get => _surfaceTarget;
            set { if (value is null) return; SetProperty(ref _surfaceTarget, value); Refresh(); }
        }

        public IReadOnlyList<string> RoundOptions { get; } = Core.DaylightRoundingNode.RoundOptions;
        public string RoundOption
        {
            get => _roundOption;
            set { if (value is null) return; SetProperty(ref _roundOption, value); Refresh(); }
        }

        public IReadOnlyList<string> RoundByOptions { get; } = Core.DaylightRoundingNode.RoundByOptions;
        public string RoundBy
        {
            get => _roundBy;
            set { if (value is null) return; SetProperty(ref _roundBy, value); OnPropertyChanged(nameof(ParameterLabel)); Refresh(); }
        }
        public string ParameterLabel => RoundBy == "By Radius" ? "Radius" : "Length";

        [Formula] public string RoundParameter { get => _parameter; set { SetProperty(ref _parameter, value); Refresh(); } }
        [Formula] public string Tessellation { get => _tessellation; set => SetProperty(ref _tessellation, value); }
        [CodeList] public string Code { get => _code; set => SetProperty(ref _code, value); }
        [CodeList] public string StartPointCode { get => _startCode; set => SetProperty(ref _startCode, value); }
        [CodeList] public string EndPointCode { get => _endCode; set => SetProperty(ref _endCode, value); }

        // ---- names: "Daylight Rounding L3" makes the link L3 and the points P3 and P4 ----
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
            if (links.TryGetValue(DaylightLink, out var link)) DaylightLink = link;
        }

        private string ShownLink => LinkInPin.IsConnected ? LinkInPin.Source : DaylightLink;

        public override string Summary =>
            $"{ShownLink} → {SurfaceTarget} · {ParameterLabel.ToLowerInvariant()} {(ParameterPin.IsConnected ? ParameterPin.Source : RoundParameter)}";

        public override string Warning
        {
            get
            {
                if (ShownLink.Length == 0) return "Choose the daylight link";
                if (!LinkInPin.IsConnected && !Links.Contains(DaylightLink)) return $"Not before this node: {DaylightLink}";
                if (SurfaceTarget == None) return "Choose a surface target";
                return _surfaces.Contains(SurfaceTarget) ? "" : $"No surface target: {SurfaceTarget}";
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

        private static string? OrNone(string code) => code.Length > 0 ? code : null;

        public override Core.Node ToCore(string? next, string? nextNo) => new Core.DaylightRoundingNode
        {
            Id = Id,
            Next = next,
            LinkId = LinkName,   // without it Core picks its own number
            // the run names the problem when nothing is chosen
            DaylightLink = Value(LinkInPin, DaylightLink) is { Length: > 0 } link ? link : "(not chosen)",
            SurfaceTarget = SurfaceTarget == None ? "" : SurfaceTarget,
            RoundOption = RoundOption,
            RoundBy = RoundBy,
            RoundParameter = Value(ParameterPin, RoundParameter),
            Tessellation = Value(TessellationPin, Tessellation),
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