namespace Subassembly_Editor.Nodes.Vm
{
    public class NumberNodeVm : NodeVm
    {
        private string _value = "3.6";

        public NumberNodeVm()
        {
            Title = "Number N1";
            Output = new(this, isOutput: true);
        }

        public PinVm Output { get; }

        [Formula]
        public string Value
        {
            get => _value;
            set { SetProperty(ref _value, value); OnPropertyChanged(nameof(Summary)); OnPropertyChanged(nameof(OutputText)); }
        }


        public override bool HasFlow => false;
        public override string Summary => $"= {Value}";
        public override string OutputText => Value;
    }
}