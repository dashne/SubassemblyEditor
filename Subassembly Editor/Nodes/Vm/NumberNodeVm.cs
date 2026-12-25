namespace Subassembly_Editor.Nodes.Vm
{
    public class NumberNodeVm : NodeVm
    {
        private string _value = "3.6";

        public NumberNodeVm() => Title = "Number N1";

        public string Value
        {
            get => _value;
            set { SetProperty(ref _value, value); OnPropertyChanged(nameof(Summary)); }
        }

        public PinVm Output { get; } = new();

        public override bool HasFlow => false;
        public override string Summary => $"= {Value}";
    }
}