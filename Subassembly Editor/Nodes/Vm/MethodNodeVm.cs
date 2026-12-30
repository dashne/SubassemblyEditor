namespace Subassembly_Editor.Nodes.Vm
{
    public class MethodNodeVm : NodeVm
    {
        private string _method = "DistanceTo";

        public MethodNodeVm()
        {
            Title = "Method";
            SourcePin = new(this, type: PinTypes.Point);
            ArgumentPin = new(this, type: PinTypes.PointOrText);
            Output = new(this, isOutput: true);
            SourcePin.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(PinVm.SourceType))
                {
                    OnPropertyChanged(nameof(Methods));
                    OnPropertyChanged(nameof(Method));
                }
                Refresh();
            };
            ArgumentPin.PropertyChanged += (_, _) => Refresh();
        }

        public PinVm SourcePin { get; }
        public PinVm ArgumentPin { get; }
        public PinVm Output { get; }
        private static readonly string[] PointMethods = ["DistanceTo", "SlopeTo"];
        public IReadOnlyList<string> Methods => SourcePin.SourceType == PinTypes.Point ? PointMethods : [];

        public string Method
        {
            get => _method;
            set
            {
                if (value is null) return;
                SetProperty(ref _method, value);
                Refresh();
            }
        }

        public override bool HasFlow => false;
        public override string Summary => OutputText;
        public override string OutputText => $"{Name(SourcePin)}.{Method}({Argument})";

        private string Argument => !ArgumentPin.IsConnected ? $"\"{OtherId}\""
            : ArgumentPin.IsLiteral ? $"\"{ArgumentPin.Source}\""
            : ArgumentPin.Source;

        private static string Name(PinVm pin) => pin.Source.Length > 0 ? pin.Source : "?";

        private void Refresh()
        {
            OnPropertyChanged(nameof(OutputText));
            OnPropertyChanged(nameof(Summary));
        }

        private string _otherId = "P1";
        public string OtherId
        {
            get => _otherId;
            set { SetProperty(ref _otherId, value); Refresh(); }
        }
    }
}