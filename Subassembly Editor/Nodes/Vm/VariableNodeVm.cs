using System.Globalization;
using SEdit.Core;
using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>Creates a variable, or gives one a new value. The output is the variable.</summary>
    public class VariableNodeVm : SubassemblyNodeVm
    {
        public const string Create = "New variable", Change = "Set variable";

        //private static readonly (string Text, ParamType Type)[] Kinds =
        //[
        //    ("Double", ParamType.Double), ("Integer", ParamType.Integer), ("Grade", ParamType.Grade),
        //    ("Slope", ParamType.Slope), ("Bool", ParamType.Boolean), ("String", ParamType.String),
        //    ("Side", ParamType.Enum), ("Superelevation", ParamType.Superelevation),
        //    ("Superelevation Axis of Rotation", ParamType.SuperelevationAxisOfRotation),
        //    ("Slope Direction", ParamType.SlopeDirection), ("Potential Pivot", ParamType.PotentialPivot)
        //];

        private static readonly (string Text, ParamType Type)[] Kinds =
        [
            ("Double", ParamType.Double), ("Integer", ParamType.Integer),
            ("Bool", ParamType.Boolean), ("String", ParamType.String),
            ("Side", ParamType.Enum), ("Superelevation", ParamType.Superelevation),
            ("Superelevation Axis of Rotation", ParamType.SuperelevationAxisOfRotation),
            ("Slope Direction", ParamType.SlopeDirection), ("Potential Pivot", ParamType.PotentialPivot)
        ];

        private string _mode = Create, _name = "", _typeName = "Double", _value = "0";
        private IReadOnlyList<VariableInfo> _earlier = [];

        public VariableNodeVm()
        {
            Title = "Variable V1";
            ValuePin = new(this);
            Output = new(this, isOutput: true);
        }

        public PinVm ValuePin { get; }
        public PinVm Output { get; }

        public IReadOnlyList<string> Modes { get; } = [Create, Change];
        public IReadOnlyList<string> Types { get; } = [.. Kinds.Select(k => k.Text)];
        public IReadOnlyList<string> Variables => [.. _earlier.Select(v => v.Name).Distinct()];

        public string Mode
        {
            get => _mode;
            set
            {
                if (value is null || value == _mode) return;
                SetProperty(ref _mode, value);
                TakeType();
                Refresh();
            }
        }

        // the new name, or the chosen variable
        public string Name
        {
            get => _name;
            set
            {
                if (value is null || value.Trim() == _name) return;
                SetProperty(ref _name, value.Trim());
                TakeType();
                Refresh();
            }
        }

        public string TypeName
        {
            get => _typeName;
            set
            {
                if (value is null || value == _typeName) return;
                SetProperty(ref _typeName, value);
                _choices = ChoicesOf(Kind);
                ValuePin.Type = Output.Type = PinOf(Kind);
                Refresh();
            }
        }

        [Formula]
        public string Value
        {
            get => _value;
            set
            {
                // WPF writes the same value back after every change: without this check it never stops
                if (value is null || value == _value) return;
                SetProperty(ref _value, value);
                Refresh();
            }
        }

        public bool IsNew => Mode == Create;
        public bool IsSet => !IsNew;
        private ParamType Kind => Kinds.FirstOrDefault(k => k.Text == TypeName).Type;

        // Bool and the choice types pick from a list; the others are typed
        // kept in a field: a new list on each read makes the ComboBox select again and again
        private IReadOnlyList<string> _choices = [];
        public IReadOnlyList<string> Choices => _choices;
        private static IReadOnlyList<string> ChoicesOf(ParamType type) =>
            type == ParamType.Boolean ? ["True", "False"] : type.CreateChoices()?.Select(c => c.Name).ToList() ?? [];
        public bool HasChoices => Choices.Count > 0;
        public bool IsTyped => !HasChoices;

        private static PinType PinOf(ParamType type) =>
            type == ParamType.Boolean ? PinType.Boolean : type == ParamType.String ? PinType.Text : PinType.Number;

        // "Set" takes the type of the variable; without one it keeps the last type, so wires stay
        private void TakeType()
        {
            if (IsSet && _earlier.FirstOrDefault(v => v.Name == Name) is { } found) TypeName = found.Type;
        }

        public override VariableInfo? Defines => IsNew && IsName(Name) ? new(Name, TypeName) : null;

        public override void ShowVariables(IReadOnlyList<VariableInfo> variables)
        {
            if (_earlier.SequenceEqual(variables)) return;
            _earlier = [.. variables];
            OnPropertyChanged(nameof(Variables));
            OnPropertyChanged(nameof(Name));
            TakeType();
            Refresh();
        }

        private void Refresh()
        {
            // OutputText first: wires take the new name before the preview runs again
            foreach (var property in (string[])[nameof(OutputText), nameof(IsNew), nameof(IsSet), nameof(Choices), nameof(HasChoices),
                         nameof(IsTyped), nameof(Value), nameof(Defines), nameof(Summary), nameof(Warning), nameof(HasWarning)])
                OnPropertyChanged(property);
        }

        private static bool IsName(string name) =>
            name.Length > 0 && (char.IsAsciiLetter(name[0]) || name[0] == '_')
            && name.All(c => char.IsAsciiLetterOrDigit(c) || c == '_');

        public override string OutputText => Name;
        public override string Summary => $"{Name} = {(ValuePin.IsConnected ? ValuePin.Source : Value)}";

        public override string Warning
        {
            get
            {
                if (IsSet)
                {
                    if (Name.Length == 0) return "Choose a variable";
                    if (_earlier.All(v => v.Name != Name)) return $"Not before this node: {Name}";
                }
                else
                {
                    if (!IsName(Name)) return "Type a name: letters, digits and _";
                    if (Core.PktWriter.WhyReserved(Name) is { Length: > 0 } why) return $"{Name} cannot be a name: {why}";
                    if (_earlier.Any(v => v.Name == Name)) return $"Variable already exists: {Name}";
                }
                return HasChoices && !ValuePin.IsConnected && !Choices.Contains(Value) ? "Choose a value" : "";
            }
        }

        // what Core gets: numbers for Bool and choices
        private string CoreValue()
        {
            if (ValuePin.IsConnected) return ValuePin.Source;
            if (Kind == ParamType.String) return Value;
            if (Kind == ParamType.Boolean) return Value == "True" ? "1" : "0";
            if (Kind.CreateChoices()?.FirstOrDefault(c => c.Name == Value) is { } choice)
                return choice.Value.ToString(CultureInfo.InvariantCulture);
            var text = Value.Trim();
            if (Kind != ParamType.Slope) return Percent(text);

            // a slope is typed as x:1; the variable holds the rise for 1 across (2 -> 0.5)
            if (text.EndsWith(":1")) text = text[..^2];
            if (!double.TryParse(text, CultureInfo.InvariantCulture, out double run)) return $"1 / ({text})";
            return run == 0 ? "0" : (1 / run).ToString(CultureInfo.InvariantCulture);
        }

        // SAC's names: Grade and Slope are Double variables there
        private string SacType => Kind switch
        {
            ParamType.Grade or ParamType.Slope => "Double",
            ParamType.Boolean => "Yes\\No",
            ParamType.Enum => "Side",
            _ => Kind.ToString()
        };

        public override Core.Node? ToCore(string? next, string? nextNo) => new Core.SetNode
        {
            Id = Id,
            Next = next,
            Variable = Name,
            Value = CoreValue(),
            VariableType = SacType,
            Define = IsNew
        };

        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline)
        {
            var after = result.Trace.SkipWhile(t => t.NodeId != Id).Skip(1).FirstOrDefault();
            return Kind != ParamType.String && after != null && after.Variables.TryGetValue(Name, out double number)
                ? $"{Name} = {number.ToString("0.###", CultureInfo.InvariantCulture)}"
                : Summary;
        }
    }
}