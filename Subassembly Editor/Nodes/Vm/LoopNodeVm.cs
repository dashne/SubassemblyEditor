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
            PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(Title))
                {
                    OnPropertyChanged(nameof(EndPointName));
                    OnPropertyChanged(nameof(PointName));
                    OnPropertyChanged(nameof(PointNames));
                }
            };

            RepetitionPin.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(PinVm.Source) or nameof(PinVm.IsConnected))
                    OnPropertyChanged(nameof(Summary));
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
                OnPropertyChanged(nameof(Summary));
                RefreshWarning();
            }
        }

        [Formula]
        public string Repetition
        {
            get => _repetition;
            set { SetProperty(ref _repetition, value); OnPropertyChanged(nameof(Summary)); }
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
                RefreshWarning();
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

        // ---- "LO1": later nodes can start from "LO1.EndPoint" ----
        //private string EndPoint => $"{Id}.EndPoint";
        //public override IReadOnlyList<string> PointNames => [EndPoint];

        // the last point has a normal point name ("P5"); the editor gives the number.
        // Composer calls it "LO1.EndPoint": the .pkt writer changes the name.
        private int _endNumber;
        public int EndNumber
        {
            get => _endNumber;
            set
            {
                if (_endNumber == value) return;
                SetProperty(ref _endNumber, value);
                OnPropertyChanged(nameof(EndPointName));
                OnPropertyChanged(nameof(PointName));
                OnPropertyChanged(nameof(OutputText));   // wires from the outputs show the new name
                OnPropertyChanged(nameof(PointNames));
            }
        }
        public string EndPointName => EndNumber > 0 ? $"P{EndNumber}" : $"{Id}.EndPoint";
        public override string ReservedName => EndNumber > 0 ? $"Point P{EndNumber}" : "";
        public override string PointName => EndPointName;
        public override IReadOnlyList<string> PointNames => [EndPointName];
        public override string OutputText => Id;
        // the point wire gives the end point; the links wire gives the loop itself
        public override string TextFor(PinVm pin) => pin == LastPointPin ? EndPointName : Id;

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
            StartPointName = $"{Id}.StartPoint",
            //EndPointName = EndPoint
            EndPointName = EndPointName
        };

        // the points this loop made in the last run
        private IEnumerable<string> Made(Core.Result result) =>
            (result.LoopOutputLinkIds.GetValueOrDefault(Id) ?? [])
                .Select(id => result.LinkIds.IndexOf(id))
                .Where(i => i >= 0)
                .SelectMany(i => (string[])[result.Links[i].Start,
                    .. (result.Links[i].PathPoints ?? []).Select(p => p.Name), result.Links[i].End])
                //.Append(EndPoint)
                .Append(EndPointName)
                .Distinct();

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline) =>
            $"{result.LoopOutputLinkIds.GetValueOrDefault(Id)?.Count ?? 0} repeats";

        public override IEnumerable<(string Name, string Text)> DebugPoints(string stepText, Core.Result result, Core.BaselineValues baseline) =>
            Made(result).Select(name => (Name: name, Point: result.Points.LastOrDefault(p => p.Name == name)))
                .Where(x => x.Point != null)
                .Select(x => (x.Name, DebugRun.Describe(x.Point!.X, x.Point.Y, baseline)));

        // only for the designer
        public static IReadOnlyList<LoopLinkVm> SampleChoices { get; } = [new("L1"), new("L4")];
    }
}