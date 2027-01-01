using Subassembly_Editor.Debugging;
using WPFLib.Common;
using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>One check box in the list of links to repeat.</summary>
    public class LoopLinkVm(string name, LoopNodeVm? node = null) : ViewModelBase
    {
        public string Name { get; } = name;

        public bool IsChecked
        {
            get => node?.Uses(Name) ?? true;
            set => node?.Choose(Name, value);
        }
    }

    /// <summary>Repeats a chain of links, a number of times or until it meets a surface.</summary>
    public class LoopNodeVm : SubassemblyNodeVm
    {
        private const string None = PointNodeVm.NoTarget;

        private string _links = "", _repetition = "5", _surfaceTarget = None;
        private IReadOnlyList<string> _earlier = [], _surfaces = [None];
        private IReadOnlyList<LoopLinkVm> _choices = [];

        public PinVm LastPointPin { get; }
        public PinVm LinksPin { get; }
        public LoopNodeVm()
        {
            Title = "Loop LO1";
            RepetitionPin = new(this);
            LastPointPin = new(this, isOutput: true, PinTypes.Point);
            LinksPin = new(this, isOutput: true, PinTypes.Links);

            //PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Title)) OnPropertyChanged(nameof(PointNames)); };
            PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Title)) RefreshNames(); };

            RepetitionPin.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(PinVm.Source) or nameof(PinVm.IsConnected))
                    RefreshNames();
            };
        }



        public PinVm RepetitionPin { get; }

        // the chosen links, in the order they were checked: "L1,L4"
        public string Links
        {
            get => _links;
            set
            {
                if (value is null) return;
                SetProperty(ref _links, value);
                RefreshChoices();
                RefreshNames();
            }
        }

        [Formula]
        public string Repetition
        {
            get => _repetition;
            set { SetProperty(ref _repetition, value); RefreshNames(); }
        }

        public IReadOnlyList<string> SurfaceTargets => _surfaces;

        [TargetName]
        public string SurfaceTarget
        {
            get => _surfaceTarget;
            set
            {
                if (value is null) return;
                SetProperty(ref _surfaceTarget, value);
                RefreshNames();
            }
        }

        public IReadOnlyList<LoopLinkVm> LinkChoices => _choices;

        private string[] Chosen => Links.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        public bool Uses(string link) => Chosen.Contains(link);
        public void Choose(string link, bool use)
        {
            if (use == Uses(link)) return;
            Links = string.Join(",", use ? [.. Chosen, link] : Chosen.Where(l => l != link));
        }

        // ---- names: the node is "LO1", its points and links are a block of P and L numbers ----
        // Composer calls the last point "LO1.EndPoint": the .pkt writer changes the name.
        private int _first;
        /// <summary>The number of its first point and link. The editor chooses it.</summary>
        public int First { get => _first; set { SetProperty(ref _first, value); RefreshNames(); } }

        // the repetition when it is a plain number, otherwise null
        private int? Typed => !RepetitionPin.IsConnected && int.TryParse(Repetition, out int n) && n is >= 1 and <= 100 ? n : null;
        /// <summary>False while the typed repetition is not a number.</summary>
        public bool CanRename => RepetitionPin.IsConnected || Typed != null;
        private int PointCount => (Typed ?? 1) * Math.Max(1, Chosen.Length) + 1;

        public override string ReservedName => First > 0 ? $"Point P{First}" : "";
        public override int ReservedNumbers => PointCount;

        private IReadOnlyList<string> AllLinks => [.. Enumerable.Range(First, PointCount - 1).Select(n => $"L{n}")];
        public override string LinkName => Chosen.Length > 0 && First > 0 ? $"L{First}" : "";
        // with a surface target the loop can stop early: the last ones are then not made
        public override IReadOnlyList<string> LinkNames => LinkName.Length == 0 ? [] : AllLinks;
        public override bool MakesLink => LinkName.Length > 0;

        public string EndPointName => First > 0 ? $"P{First + PointCount - 1}" : $"{Id}.EndPoint";
        public override string PointName => EndPointName;
        // later nodes can start from any point the loop makes; the last one is EndPointName
        public override IReadOnlyList<string> PointNames => First > 0 && Chosen.Length > 0
            ? [.. Enumerable.Range(First, PointCount).Select(n => $"P{n}")]
            : [EndPointName];
        public override string OutputText => Id;
        // the point wire gives the end point; the links wire gives the loop itself
        public override string TextFor(PinVm pin) => pin == LastPointPin ? EndPointName : Id;

        private void RefreshNames()
        {
            OnPropertyChanged(nameof(EndPointName));
            OnPropertyChanged(nameof(PointName));
            OnPropertyChanged(nameof(LinkNames));
            OnPropertyChanged(nameof(PointNames));
            OnPropertyChanged(nameof(OutputText));   // wires from the outputs show the new name
            OnPropertyChanged(nameof(Summary));
            RefreshWarning();
        }

        public override void ShowEarlier(IReadOnlyList<string> points, IReadOnlyList<string> links)
        {
            if (_earlier.SequenceEqual(links)) return;
            _earlier = [.. links];
            RefreshChoices();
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

        // a chosen link that is gone stays in the list, so it can be unchecked
        private void RefreshChoices()
        {
            _choices = [.. _earlier.Union(Chosen).Select(name => new LoopLinkVm(name, this))];
            OnPropertyChanged(nameof(LinkChoices));
        }

        public override void Rename(IReadOnlyDictionary<string, string> points, IReadOnlyDictionary<string, string> links) =>
            Links = string.Join(",", Chosen.Select(l => links.GetValueOrDefault(l, l)));

        public override string Summary =>
            $"{Links} \u00d7 {(RepetitionPin.IsConnected ? RepetitionPin.Source : Repetition)}";

        public override string Warning
        {
            get
            {
                if (Chosen.Length == 0) return "Choose at least 1 link";
                var missing = Chosen.Where(l => !_earlier.Contains(l)).ToList();
                if (missing.Count > 0) return $"Not before this node: {string.Join(", ", missing)}";
                return SurfaceTarget == None || _surfaces.Contains(SurfaceTarget) ? "" : $"No surface target: {SurfaceTarget}";
            }
        }

        private void RefreshWarning()
        {
            OnPropertyChanged(nameof(Warning));
            OnPropertyChanged(nameof(HasWarning));
        }

        public override Core.Node ToCore(string? next, string? nextNo) => new Core.LoopGeometryNode
        {
            Id = Id,
            Next = next,
            LoopNumber = Id,
            LoopRepetition = Value(RepetitionPin, Repetition),
            Links = Links,
            SurfaceTarget = SurfaceTarget == None ? null : SurfaceTarget,
            LinkId = $"L{First}",
            // the names, so that Core uses the same ones as the editor
            StartPointName = $"P{First}",
            EndPointName = EndPointName,
            OutputLinkNames = AllLinks,
            InnerPointNames = [.. Enumerable.Range(First + 1, PointCount - 2).Select(n => $"P{n}")]
        };

        // the points this loop made in the last run
        private IEnumerable<string> Made(Core.Result result) =>
            (result.LoopOutputLinkIds.GetValueOrDefault(Id) ?? [])
                .Select(id => result.LinkIds.IndexOf(id))
                .Where(i => i >= 0)
                .SelectMany(i => (string[])[result.Links[i].Start,
                    .. (result.Links[i].PathPoints ?? []).Select(p => p.Name), result.Links[i].End])
                .Append(EndPointName)
                .Distinct();

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline) =>
            $"{result.LoopOutputLinkIds.GetValueOrDefault(Id)?.Count ?? 0} links";

        public override IEnumerable<(string Name, string Text)> DebugPoints(string stepText, Core.Result result, Core.BaselineValues baseline) =>
            Made(result).Select(name => (Name: name, Point: result.Points.LastOrDefault(p => p.Name == name)))
                .Where(x => x.Point != null)
                .Select(x => (x.Name, DebugRun.Describe(x.Point!.X, x.Point.Y, baseline)));

        // only for the designer
        public static IReadOnlyList<LoopLinkVm> SampleChoices { get; } = [new("L1"), new("L4")];
    }
}