namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>A node that gives one value Civil 3D already knows, such as "Baseline.Station".</summary>
    public abstract class SourceNodeVm : NodeVm
    {
        private readonly string _owner;
        private string _property;

        protected SourceNodeVm(string owner, IReadOnlyList<string> properties, string first)
        {
            _owner = owner;
            Properties = properties;
            _property = first;
            Title = owner;
            Output = new(this, isOutput: true, TypeOf(first));
        }

        public PinVm Output { get; }
        public IReadOnlyList<string> Properties { get; }

        public string Property
        {
            get => _property;
            set
            {
                if (value is null || value == _property) return;
                SetProperty(ref _property, value);
                Output.Type = TypeOf(value);
                OnPropertyChanged(nameof(OutputText));
                OnPropertyChanged(nameof(Summary));
                OnPropertyChanged(nameof(Property));   // wires that no longer fit are removed
            }
        }

        private PinType TypeOf(string property) =>
            SEdit.Core.BuiltInValues.IsTrueFalse($"{_owner}.{property}") == true ? PinType.Boolean : PinType.Number;

        public override bool HasFlow => false;
        public override string OutputText => $"{_owner}.{Property}";
        public override string Summary => OutputText;
    }
}