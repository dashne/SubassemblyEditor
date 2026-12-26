using SEdit.Core;
using System.Globalization;
using WPFLib.Common;

namespace Subassembly_Editor.Parameters
{
    public sealed record TypeOption(ParamType Value, string Text)
    {
        public override string ToString() => Text;   // what the drop-down shows
    }

    /// <summary>One card. It holds no values of its own: it reads and changes a Core Parameter.</summary>
    public class ParameterVm : ViewModelBase
    {
        private readonly ParametersVm _owner;
        private string _error = "";

        // used only by the Visual Studio designer
        public ParameterVm() : this(new ParametersVm(), new Parameter("LaneWidth", 3.6)) { }

        public ParameterVm(ParametersVm owner, Parameter model)
        {
            _owner = owner;
            Model = model;
        }

        public Parameter Model { get; private set; }

        public IReadOnlyList<TypeOption> Types { get; } =
        [
            new(ParamType.Double, "Double"),
            new(ParamType.Integer, "Integer"),
            new(ParamType.Grade, "Grade (%)"),
            new(ParamType.Slope, "Slope (x:1)"),
            new(ParamType.Boolean, "Bool"),
            new(ParamType.String, "String"),
            new(ParamType.Enum, "Side"),
            new(ParamType.Superelevation, "Superelevation"),
            new(ParamType.SuperelevationAxisOfRotation, "Superelevation Axis of Rotation"),
            new(ParamType.SlopeDirection, "Slope Direction"),
            new(ParamType.PotentialPivot, "Potential Pivot")
        ];
        public IReadOnlyList<ParamDirection> Directions { get; } = [ParamDirection.In, ParamDirection.Out];

        public string Name
        {
            get => Model.Name;
            set => Change(p => p with { Name = value.Trim() });
        }

        // empty, or the same as the name, means "use the name"
        public string DisplayName
        {
            get => Model.Display ?? Model.Name;
            set => Change(p => p with { Display = value.Trim() is var t && (t.Length == 0 || t == p.Name) ? null : t });
        }

        public ParamType Type
        {
            get => Model.Type;
            set
            {
                if (value == Model.Type) return;
                // a new type starts with a value that is valid for it
                var choices = value.CreateChoices();
                Change(p => p with
                {
                    Type = value,
                    Choices = choices,
                    Default = choices?[0].Value ?? 0,
                    Text = value == ParamType.String ? "" : null
                });
            }
        }

        public ParamDirection Direction
        {
            get => Model.Direction;
            set => Change(p => p with { Direction = value });
        }

        // the text box: numbers, grade, slope and string
        public string ValueText
        {
            get => Model.Type switch
            {
                ParamType.String => Model.Text ?? "",
                ParamType.Grade => Format(Model.Default * 100) + "%",
                ParamType.Slope => Format(Model.Default) + ":1",
                _ => Format(Model.Default)
            };
            set
            {
                if (Model.Type == ParamType.String) { Change(p => p with { Text = value }); return; }

                string number = value.Trim();
                if (Model.Type == ParamType.Grade) number = number.TrimEnd('%').Trim();
                if (Model.Type == ParamType.Slope && number.EndsWith(":1")) number = number[..^2].Trim();

                if (!double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed))
                {
                    Fail($"'{value}' is not a number");
                    return;
                }
                if (Model.Type == ParamType.Grade) parsed /= 100;
                Change(p => p with { Default = parsed });
            }
        }
        private static string Format(double number) => number.ToString("0.######", CultureInfo.InvariantCulture);

        public bool BoolValue
        {
            get => Model.Default == 1;
            set => Change(p => p with { Default = value ? 1 : 0 });
        }

        public IReadOnlyList<string> Choices => Model.Choices?.Select(c => c.Name).ToList() ?? [];
        public string? Choice
        {
            get => Model.Choices?.FirstOrDefault(c => c.Value == Model.Default)?.Name;
            set
            {
                if (Model.Choices?.FirstOrDefault(c => c.Name == value) is { } choice)
                    Change(p => p with { Default = choice.Value });
            }
        }

        // which value control the card shows
        public bool IsBool => Model.Type == ParamType.Boolean;
        public bool IsChoice => Model.Type.IsEnum();
        public bool IsText => !IsBool && !IsChoice;
        public bool IsInput => Model.Direction == ParamDirection.In;   // an Out value is set in the graph

        public string Error
        {
            get => _error;
            private set { SetProperty(ref _error, value); _owner.LastError = value; }   // also shown under the table
        }
        public bool HasError => Error.Length > 0;

        // rows shown only in the Visual Studio designer
        public static IReadOnlyList<ParameterVm> Samples { get; } =
        [
            new(new ParametersVm(), new Parameter("LaneWidth", 3.6) { Display = "Lane Width" }),
            new(new ParametersVm(), new Parameter("LaneSlope", -0.02) { Type = ParamType.Grade }),
            new(new ParametersVm(), new Parameter("HasShoulder", 1) { Type = ParamType.Boolean })
        ];

        public RelayCommand DeleteCommand => new(() => _owner.Remove(this));

        private void Change(Func<Parameter, Parameter> change)
        {
            var problem = _owner.TryEdit(Model.Name, change, out var updated);
            if (updated != null) Model = updated;
            Error = problem;
            OnPropertyChanged("");   // refresh the card; a refused value jumps back
        }

        private void Fail(string message)
        {
            Error = message;
            OnPropertyChanged("");
        }
    }
}