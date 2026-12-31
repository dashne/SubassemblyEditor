using WPFLib.Common;
using Core = SEdit.Core;
using Subassembly_Editor.Preview;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>One check box in the list of links.</summary>
    public class LinkChoiceVm(string name, ShapeNodeVm? shape = null) : ViewModelBase
    {
        public string Name { get; } = name;

        public bool IsChecked
        {
            get => shape?.Uses(Name) ?? true;
            set => shape?.Choose(Name, value);
        }

        public void Refresh() => OnPropertyChanged(nameof(IsChecked));
    }

    /// <summary>A closed area made from links, with a code.</summary>
    public class ShapeNodeVm : SubassemblyNodeVm
    {
        private string _links = "", _code = "Pave";
        private IReadOnlyList<string> _earlier = [];
        private IReadOnlyList<LinkChoiceVm> _choices = [];

        public ShapeNodeVm()
        {
            Title = "Shape S1";
            CodePin = new(this, type: PinType.Text);
            LinksPin = new(this, type: PinTypes.Links);
            LinksPin.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(PinVm.Source) or nameof(PinVm.IsConnected)) RefreshChoices();
            };
        }

        public PinVm CodePin { get; }
        public PinVm LinksPin { get; }   // the links of a loop or offset, added to the chosen ones

        public string LinksFrom => LinksPin.IsConnected ? $"All links of {LinksPin.Source}" : "Wire a loop or offset here";

        // the chosen links: "L2,L3,L4"
        public string Links
        {
            get => _links;
            set
            {
                if (value is null) return;
                SetProperty(ref _links, value);
                RefreshChoices();
            }
        }

        [CodeList] public string Code { get => _code; set => SetProperty(ref _code, value); }

        public IReadOnlyList<LinkChoiceVm> LinkChoices => _choices;

        // the links this shape may use
        public IReadOnlyList<string> Earlier => _earlier;

        public string ChosenText => Chosen.Length == 0 ? "No links yet" : string.Join(", ", Chosen);

        public RelayCommand SelectAllCommand => new(() => Links = string.Join(",", _earlier));
        public RelayCommand ClearAllCommand => new(() => Links = "");

        // ---- picking in the preview ----
        private PickMode _pick;
        private string _pickMessage = "";

        public PickMode Pick
        {
            get => _pick;
            private set
            {
                SetProperty(ref _pick, value);
                OnPropertyChanged(nameof(IsPickingArea));
                OnPropertyChanged(nameof(IsPickingLinks));
            }
        }
        public bool IsPickingArea => Pick == PickMode.Area;
        public bool IsPickingLinks => Pick == PickMode.Links;

        // what happened at the last click
        public string PickMessage { get => _pickMessage; private set => SetProperty(ref _pickMessage, value); }
        public void Report(string message) => PickMessage = message;

        public RelayCommand PickAreaCommand => new(() => StartPick(PickMode.Area, "Click inside a closed area"));
        public RelayCommand PickLinksCommand => new(() => StartPick(PickMode.Links, "Click a link to add or remove it"));
        public RelayCommand DonePickingCommand => new(() => StartPick(PickMode.None, ""));

        private void StartPick(PickMode mode, string message)
        {
            PickMessage = message;
            Pick = Pick == mode ? PickMode.None : mode;   // a second click on the button stops
        }

        // only for the designer
        public static IReadOnlyList<LinkChoiceVm> SampleChoices { get; } = [new("L2"), new("L3"), new("L4")];

        private string[] Chosen => Links.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        public bool Uses(string link) => Chosen.Contains(link);

        public void Choose(string link, bool use)
        {
            if (use == Uses(link)) return;
            Links = string.Join(",", use ? [.. Chosen, link] : Chosen.Where(l => l != link));
        }

        public override string Summary =>
            !LinksPin.IsConnected ? Links : Links.Length == 0 ? LinksPin.Source : $"{Links},{LinksPin.Source}";
        public override string OutputText => Id;

        public override string Warning
        {
            get
            {
                var missing = Chosen.Where(l => !_earlier.Contains(l)).ToList();
                if (missing.Count > 0) return $"Not before this node: {string.Join(", ", missing)}";
                return Chosen.Length < 2 && !LinksPin.IsConnected ? "Choose at least 2 links" : "";
            }
        }

        public override void ShowEarlier(IReadOnlyList<string> points, IReadOnlyList<string> links)
        {
            if (_earlier.SequenceEqual(links)) return;
            _earlier = links;
            RefreshChoices();
        }

        public override void Rename(IReadOnlyDictionary<string, string> points, IReadOnlyDictionary<string, string> links) =>
            Links = string.Join(",", Chosen.Select(l => links.GetValueOrDefault(l, l)));

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline) =>
            ((Core.ShapeNode)made).Links;

        public override Core.Node ToCore(string? next, string? nextNo) => new Core.ShapeNode
        {
            Id = Id,
            Next = next,
            // one link alone would stop the run, so send none (the warning blocks export)
            Links = Chosen.Length < 2 && !LinksPin.IsConnected ? "" : Links,
            DataInputs = LinksPin.IsConnected ? new() { ["Links"] = LinksPin.Source } : null,
            DataInputPorts = !LinksPin.IsConnected ? null : new()
            {
                ["Links"] = LinksPin.Source.StartsWith("LO") ? Core.LoopGeometryNode.LinksOutputPin : Core.OffsetGeometryNode.LinksOutputPin
            },
            Code = Value(CodePin, Code)
        };

        // a chosen link that is gone stays in the list, so it can be unchecked
        private void RefreshChoices()
        {
            List<string> names = [.. _earlier.Union(Chosen)];
            if (!names.SequenceEqual(_choices.Select(c => c.Name)))
            {
                _choices = [.. names.Select(n => new LinkChoiceVm(n, this))];
                OnPropertyChanged(nameof(LinkChoices));
            }
            foreach (var choice in _choices) choice.Refresh();

            OnPropertyChanged(nameof(Summary));
            OnPropertyChanged(nameof(ChosenText));
            OnPropertyChanged(nameof(LinksFrom));
            OnPropertyChanged(nameof(Warning));
            OnPropertyChanged(nameof(HasWarning));
        }
    }
}