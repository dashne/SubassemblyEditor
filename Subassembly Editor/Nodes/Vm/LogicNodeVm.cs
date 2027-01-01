using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>Compares two values or joins two conditions. The output is True or False.</summary>
    public class LogicNodeVm : NodeVm
    {
        private string _operation = "Greater", _a = "0", _b = "0";

        public LogicNodeVm()
        {
            Title = "Logic";
            APin = new(this, type: PinTypes.NumberOrBool);
            BPin = new(this, type: PinTypes.NumberOrBool);
            Output = new(this, isOutput: true, PinType.Boolean);
            APin.PropertyChanged += (_, _) => Refresh();
            BPin.PropertyChanged += (_, _) => Refresh();
        }

        public PinVm APin { get; }
        public PinVm BPin { get; }
        public PinVm Output { get; }

        public IReadOnlyList<string> Operations => Core.LogicNode.Operations;

        public string Operation
        {
            get => _operation;
            set
            {
                if (value is null || value == _operation) return;
                SetProperty(ref _operation, value);
                OnPropertyChanged(nameof(HasB));
                Refresh();
            }
        }

        [Formula] public string A { get => _a; set { SetProperty(ref _a, value); Refresh(); } }
        [Formula] public string B { get => _b; set { SetProperty(ref _b, value); Refresh(); } }

        public bool HasB => Operation != "Not";   // Not takes one value

        public override bool HasFlow => false;
        public override string Summary => OutputText;

        public override string OutputText
        {
            get
            {
                string a = APin.IsConnected ? APin.Source : A;
                string b = BPin.IsConnected ? BPin.Source : B;
                if (Operation == "Not") return $"!({a})";

                string sign = Operation switch
                {
                    "Greater" => ">",
                    "GreaterOrEqual" => ">=",
                    "Equal" => "==",
                    "NotEqual" => "!=",
                    "LessOrEqual" => "<=",
                    "Less" => "<",
                    "And" => "&&",
                    _ => "||"
                };
                return $"{Group(a)} {sign} {Group(b)}";
            }
        }

        // brackets keep the order: (P1.X > 0) && (P2.X > 0)
        private static string Group(string text)
        {
            int depth = 0;   // how many brackets we are inside
            foreach (char c in text)
            {
                if (c == '(') depth++;
                else if (c == ')') depth--;
                else if (depth == 0 && "+-*/%<>=&| ".Contains(c)) return $"({text})";
            }
            return text;
        }

        private void Refresh()
        {
            OnPropertyChanged(nameof(OutputText));
            OnPropertyChanged(nameof(Summary));
        }
    }
}