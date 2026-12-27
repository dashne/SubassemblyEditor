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
        [Formula] public string A { get => _a; set { SetProperty(ref _a, value); Refresh(); } }
        [Formula] public string B { get => _b; set { SetProperty(ref _b, value); Refresh(); } }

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
                    "Modulo" => $"{Group(a)} % {Group(b)}",
                    _ => $"{Operation.ToLowerInvariant()}({a}, {b})"   // Core writes min(a, b)
                };
            }
        }

        // brackets keep the order of calculation: (P1.X+1) * 2
        private static string Group(string text) => HasOperator(text) ? $"({text})" : text;

        // true if there is a math sign or a space outside brackets
        private static bool HasOperator(string text)
        {
            int depth = 0;   // how many brackets we are inside
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '(') depth++;
                else if (c == ')') depth--;
                else if (depth == 0 && ("+*/^<>=& ".Contains(c) || (c == '-' && i > 0)))
                    return true;
            }
            return false;
        }
        private void Refresh()
        {
            OnPropertyChanged(nameof(OutputText));
            OnPropertyChanged(nameof(Summary));
        }
    }
}