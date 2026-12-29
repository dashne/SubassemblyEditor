using WPFLib.Common;
using Core = SEdit.Core;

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
    public class ShapeNodeVm : NodeVm
    {
        private string _links = "", _code = "Pave";
        private IReadOnlyList<string> _earlier = [];
        private IReadOnlyList<LinkChoiceVm> _choices = [];

        public ShapeNodeVm()
        {
            Title = "Shape S1";
            CodePin = new(this, type: PinType.Text);
        }

        public PinVm CodePin { get; }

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

        // only for the designer
        public static IReadOnlyList<LinkChoiceVm> SampleChoices { get; } = [new("L2"), new("L3"), new("L4")];

        private string[] Chosen => Links.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        public bool Uses(string link) => Chosen.Contains(link);

        public void Choose(string link, bool use)
        {
            if (use == Uses(link)) return;
            Links = string.Join(",", use ? [.. Chosen, link] : Chosen.Where(l => l != link));
        }

        public override string Summary => Links;
        public override string OutputText => Id;

        public override string Warning
        {
            get
            {
                var missing = Chosen.Where(l => !_earlier.Contains(l)).ToList();
                if (missing.Count > 0) return $"Not before this node: {string.Join(", ", missing)}";
                return Chosen.Length < 2 ? "Choose at least 2 links" : "";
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

        public override Core.Node ToCore(string? next, string? nextNo) => new Core.ShapeNode
        {
            Id = Id,
            Next = next,
            Links = Links,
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
            OnPropertyChanged(nameof(Warning));
            OnPropertyChanged(nameof(HasWarning));
        }
    }
}