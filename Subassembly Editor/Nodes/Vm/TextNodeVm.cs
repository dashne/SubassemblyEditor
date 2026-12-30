namespace Subassembly_Editor.Nodes.Vm
{
    public class TextNodeVm : NodeVm
    {
        private string _value = "Crown";

        public TextNodeVm()
        {
            Title = "Text T1";
            Output = new(this, isOutput: true, PinType.Text);
        }

        public PinVm Output { get; }
        [CodeList]
        public string Value
        {
            get => _value;
            set { SetProperty(ref _value, value); OnPropertyChanged(nameof(Summary)); OnPropertyChanged(nameof(OutputText)); }
        }
        public override bool HasFlow => false;
        public override bool GivesLiteral => true;
        public override string Summary => Value;
        public override string OutputText => Value;
    }
}