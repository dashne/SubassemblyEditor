using Subassembly_Editor.Debugging;
using WPFLib.Common;
using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>One check box in the list of links to offset.</summary>
    public class OffsetLinkVm(string name, OffsetNodeVm? node = null) : ViewModelBase
    {
        public string Name { get; } = name;

        public bool IsChecked
        {
            get => node?.Uses(Name) ?? true;
            set => node?.Choose(Name, value);
        }
    }

    /// <summary>A copy of straight links at a distance. It makes its own points and links.</summary>
    public class OffsetNodeVm : SubassemblyNodeVm
    {
        private string _links = "", _distance = "0.5", _codes = "Datum";
        private IReadOnlyList<string> _earlier = [], _curved = [];
        private IReadOnlyList<OffsetLinkVm> _choices = [];

        public OffsetNodeVm()
        {
            Title = "Offset L1";
            DistancePin = new(this);
            CodePin = new(this, type: PinType.Text);
            FirstPointPin = new(this, isOutput: true, PinTypes.Point);
            LastPointPin = new(this, isOutput: true, PinTypes.Point);
            LinksPin = new(this, isOutput: true, PinTypes.Links);

            PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Title)) RefreshNames(); };
            DistancePin.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(PinVm.Source) or nameof(PinVm.IsConnected))
                    OnPropertyChanged(nameof(Summary));
            };
        }

        public PinVm DistancePin { get; }
        public PinVm CodePin { get; }
        public PinVm FirstPointPin { get; }
        public PinVm LastPointPin { get; }
        public PinVm LinksPin { get; }

        // the chosen links: "L2,L3"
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

        [Formula] public string Distance { get => _distance; set { SetProperty(ref _distance, value); OnPropertyChanged(nameof(Summary)); } }
        [CodeList] public string Codes { get => _codes; set => SetProperty(ref _codes, value); }

        public IReadOnlyList<OffsetLinkVm> LinkChoices => _choices;

        private string[] Chosen => Links.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        public bool Uses(string link) => Chosen.Contains(link);
        public void Choose(string link, bool use)
        {
            if (use == Uses(link)) return;
            Links = string.Join(",", use ? [.. Chosen, link] : Chosen.Where(l => l != link));
        }

        // ---- names: "Offset L4" with two links makes L4, L5 and P4, P5, P6 ----
        public override int Numbers => Chosen.Length + 1;
        private int Number => int.TryParse(Id.TrimStart('L'), out int n) ? n : 1;
        public override IReadOnlyList<string> LinkNames => [.. Enumerable.Range(Number, Chosen.Length).Select(n => $"L{n}")];
        public override IReadOnlyList<string> PointNames =>
            Chosen.Length == 0 ? [] : [.. Enumerable.Range(Number, Chosen.Length + 1).Select(n => $"P{n}")];
        public override string LinkName => Id;
        public override bool HasAnyLink => Chosen.Length > 0;
        public override bool MakesLink => Chosen.Length > 0;
        public override string OutputText => Id;
        // the point wires give a point; the links wire gives the offset itself
        public override string TextFor(PinVm pin) =>
            pin == FirstPointPin ? $"P{Number}" : pin == LastPointPin ? $"P{Number + Math.Max(1, Chosen.Length)}" : Id;

        public string Makes => Chosen.Length == 0 ? "Choose the links to offset"
            : $"Makes {string.Join(", ", LinkNames)} and {string.Join(", ", PointNames)}";

        private void RefreshNames()
        {
            OnPropertyChanged(nameof(Makes));
            OnPropertyChanged(nameof(LinkNames));
            OnPropertyChanged(nameof(PointNames));
            OnPropertyChanged(nameof(OutputText));   // the wired nodes read the new names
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

        /// <summary>The editor tells which earlier links are not straight.</summary>
        public void ShowCurved(IReadOnlyList<string> curved)
        {
            if (_curved.SequenceEqual(curved)) return;
            _curved = curved;
            RefreshChoices();
            RefreshWarning();
        }

        // curved links are not offered; a chosen one that is gone or curved stays, so it can be unchecked
        private void RefreshChoices()
        {
            _choices = [.. _earlier.Except(_curved).Union(Chosen).Select(name => new OffsetLinkVm(name, this))];
            OnPropertyChanged(nameof(LinkChoices));
        }

        public override void Rename(IReadOnlyDictionary<string, string> points, IReadOnlyDictionary<string, string> links) =>
            Links = string.Join(",", Chosen.Select(l => links.GetValueOrDefault(l, l)));

        private static string Shown(PinVm pin, string typed) => pin.IsConnected ? pin.Source : typed;
        public override string Summary => $"{Links} · {Shown(DistancePin, Distance)}";

        public override string Warning
        {
            get
            {
                if (Chosen.Length == 0) return "Choose at least 1 link";
                var missing = Chosen.Where(l => !_earlier.Contains(l)).ToList();
                if (missing.Count > 0) return $"Not before this node: {string.Join(", ", missing)}";
                var curved = Chosen.Where(_curved.Contains).ToList();
                return curved.Count > 0 ? $"A curved link cannot be offset: {string.Join(", ", curved)}" : "";
            }
        }

        private void RefreshWarning()
        {
            OnPropertyChanged(nameof(Warning));
            OnPropertyChanged(nameof(HasWarning));
        }

        public override Core.Node ToCore(string? next, string? nextNo)
        {
            var points = PointNames;
            return new Core.OffsetGeometryNode
            {
                Id = Id,
                Next = next,
                LinkId = LinkName,
                OffsetNumber = $"{Number}",
                Links = Links,
                OffsetDistance = Value(DistancePin, Distance),
                OffsetCodes = Value(CodePin, Codes),
                // the names, so that Core uses the same ones as the editor
                StartPointName = $"P{Number}",
                EndPointName = $"P{Number + Math.Max(1, Chosen.Length)}",
                Start = $"P{Number}",
                End = $"P{Number + Math.Max(1, Chosen.Length)}",
                OutputLinkNames = LinkNames,
                InnerPointNames = points.Count > 2 ? [.. points.Skip(1).SkipLast(1)] : []
            };
        }

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline) =>
            string.Join(", ", LinkNames);

        // the values panel: one row for each point
        public override IEnumerable<(string Name, string Text)> DebugPoints(string stepText, Core.Result result, Core.BaselineValues baseline) =>
            PointNames.Select(name => (Name: name, Point: result.Points.LastOrDefault(p => p.Name == name)))
                .Where(x => x.Point != null)
                .Select(x => (x.Name, DebugRun.Describe(x.Point!.X, x.Point.Y, baseline)));

        // only for the designer
        public static IReadOnlyList<OffsetLinkVm> SampleChoices { get; } = [new("L2"), new("L3")];
    }
}