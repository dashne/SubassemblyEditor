namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>
    /// Sin, Cos... of C# Math. Like Math, it only makes an expression for the field it is wired to.
    /// C# works in radians, so with Degrees the expression converts.
    /// </summary>
    public class TrigNodeVm : NodeVm
    {
        private const string Pi = "3.14159265358979";
        private string _function = "Sin", _unit = "Degrees", _a = "0", _b = "0";

        public TrigNodeVm()
        {
            Title = "Trigonometry";
            APin = new(this);
            BPin = new(this);
            Output = new(this, isOutput: true);
            APin.PropertyChanged += (_, _) => Refresh();
            BPin.PropertyChanged += (_, _) => Refresh();
        }

        public PinVm APin { get; }
        public PinVm BPin { get; }
        public PinVm Output { get; }

        public IReadOnlyList<string> Functions { get; } =
            ["Sin", "Cos", "Tan", "Asin", "Acos", "Atan", "Atan2", "Sinh", "Cosh", "Tanh"];
        public IReadOnlyList<string> Units { get; } = ["Degrees", "Radians"];

        public string Function { get => _function; set { SetProperty(ref _function, value); Refresh(); } }
        public string Unit { get => _unit; set { SetProperty(ref _unit, value); Refresh(); } }
        [Formula] public string A { get => _a; set { SetProperty(ref _a, value); Refresh(); } }
        [Formula] public string B { get => _b; set { SetProperty(ref _b, value); Refresh(); } }

        public bool HasTwo => Function == "Atan2";                         // Atan2(y, x)
        public bool HasUnit => !Function.EndsWith('h');                    // not for Sinh, Cosh, Tanh
        private bool GivesAngle => Function is "Asin" or "Acos" or "Atan" or "Atan2";
        public string ALabel => HasTwo ? "Y" : GivesAngle || !HasUnit ? "Value" : "Angle";

        public override bool HasFlow => false;
        public override string Summary => OutputText;

        public override string OutputText
        {
            get
            {
                string a = APin.IsConnected ? APin.Source : A;
                string b = BPin.IsConnected ? BPin.Source : B;
                string name = Function.ToLowerInvariant();   // Core writes sin(x)
                bool degrees = Unit == "Degrees" && HasUnit;

                if (HasTwo) name = $"{name}({a}, {b})";
                else if (degrees && !GivesAngle) return $"{name}({Bracket(a)} * {Pi} / 180)";
                else name = $"{name}({a})";

                return degrees ? $"{name} * 180 / {Pi}" : name;
            }
        }

        // brackets around everything that is not one name or number
        private static string Bracket(string text) =>
            text.All(c => char.IsLetterOrDigit(c) || c is '.' or '_') ? text : $"({text})";

        private void Refresh()
        {
            foreach (var name in new[] { nameof(HasTwo), nameof(HasUnit), nameof(ALabel), nameof(OutputText), nameof(Summary) })
                OnPropertyChanged(name);
        }
    }
}