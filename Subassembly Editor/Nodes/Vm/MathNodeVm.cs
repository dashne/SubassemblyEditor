namespace Subassembly_Editor.Nodes.Vm
{
    public class MathNodeVm : NodeVm
    {
        private string _operation = "Add", _a = "0", _b = "0";

        public MathNodeVm()
        {
            Title = "Math";
            APin = new(this);
            BPin = new(this);
            Output = new(this, isOutput: true);
            APin.PropertyChanged += (_, _) => Refresh();
            BPin.PropertyChanged += (_, _) => Refresh();
        }

        public PinVm APin { get; }
        public PinVm BPin { get; }
        public PinVm Output { get; }

        public IReadOnlyList<string> Operations { get; } =
            ["Add", "Subtract", "Multiply", "Divide", "Modulo", "Min", "Max", "Pow"];

        public string Operation { get => _operation; set { SetProperty(ref _operation, value); Refresh(); } }
        public string A { get => _a; set { SetProperty(ref _a, value); Refresh(); } }
        public string B { get => _b; set { SetProperty(ref _b, value); Refresh(); } }

        public override bool HasFlow => false;
        public override string Summary => OutputText;

        public override string OutputText
        {
            get
            {
                string a = APin.IsConnected ? APin.Source : A;
                string b = BPin.IsConnected ? BPin.Source : B;
                return Operation switch
                {
                    "Add" => $"{Group(a)} + {Group(b)}",
                    "Subtract" => $"{Group(a)} - {Group(b)}",
                    "Multiply" => $"{Group(a)} * {Group(b)}",
                    "Divide" => $"{Group(a)} / {Group(b)}",
                    "Modulo" => $"{Group(a)} Mod {Group(b)}",
                    _ => $"Math.{Operation}({a}, {b})"
                };
            }
        }

        // brackets keep the order of calculation: (P2.X + 1) * 2
        private static string Group(string text) => text.Contains(' ') ? $"({text})" : text;

        private void Refresh()
        {
            OnPropertyChanged(nameof(OutputText));
            OnPropertyChanged(nameof(Summary));
        }
    }
}