namespace Subassembly_Editor.Nodes.Vm
{
    public class PropertyNodeVm : NodeVm
    {
        private static readonly string[] PointProperties = ["Id", "IsValid", "X", "Y", "Offset", "Elevation"];
        private static readonly string[] LinkProperties = ["Id", "IsValid", "Slope", "Length", "XLength", "YLength", "MaxY", "MinY"];

        private string _property = "X";
        

        public PropertyNodeVm()
        {
            Title = "Property";
            SourcePin = new(this, type: PinType.Element);
            Output = new(this, isOutput: true);
            SourcePin.PropertyChanged += OnSourceChanged;
        }

        public PinVm SourcePin { get; }
        public PinVm Output { get; }

        public IReadOnlyList<string> Properties => SourcePin.SourceType switch
        {
            PinType.Point => PointProperties,
            PinType.Link => LinkProperties,
            _ => []
        };
        public string Property
        {
            get => _property;
            set
            {
                if (value is null) return;
                _property = value;
                Output.Type = value switch { "Id" => PinType.Text, "IsValid" => PinType.Boolean, _ => PinType.Number };
                OnPropertyChanged(nameof(Property));
                Refresh();
            }
        }

        public override bool HasFlow => false;
        public override string Summary => OutputText;
        public override string OutputText =>
            $"{(SourcePin.Source.Length > 0 ? SourcePin.Source : "?")}.{Property}";

        private void OnSourceChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(PinVm.SourceType))
            {
                OnPropertyChanged(nameof(Properties));
                if (Properties.Count > 0 && !Properties.Contains(Property))
                    Property = SourcePin.SourceType == PinType.Link ? "Slope" : "X";
                OnPropertyChanged(nameof(Property));   // reselect it in the combobox
            }
            Refresh();
        }

        private void Refresh()
        {
            OnPropertyChanged(nameof(OutputText));
            OnPropertyChanged(nameof(Summary));
        }
    }
}