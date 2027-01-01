using Core = SEdit.Core;

namespace Subassembly_Editor.Nodes.Vm
{
    /// <summary>Shows a message in Civil 3D: information, warning or error.</summary>
    public class ReportMessageNodeVm : SubassemblyNodeVm
    {
        private string _messageType = "Information", _message = "";

        public ReportMessageNodeVm()
        {
            Title = "Report Message RM1";
            MessagePin = new(this, type: PinTypes.Message);
            MessagePin.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName is nameof(PinVm.Source) or nameof(PinVm.IsConnected)) Refresh();
            };
        }

        public PinVm MessagePin { get; }

        public IReadOnlyList<string> MessageTypes { get; } = ["Information", "Warning", "Error"];

        public string MessageType
        {
            get => _messageType;
            set
            {
                if (value is null || value == _messageType) return;
                SetProperty(ref _messageType, value);
                Refresh();
            }
        }

        [Formula]
        public string Message
        {
            get => _message;
            set
            {
                if (value is null || value == _message) return;
                SetProperty(ref _message, value);
                Refresh();
            }
        }

        private string Said => Value(MessagePin, Message);

        public override string Summary => $"{MessageType}: {Said}";

        public override string Warning => string.IsNullOrWhiteSpace(Said) ? "Type the message" : "";

        private void Refresh()
        {
            OnPropertyChanged(nameof(Summary));
            OnPropertyChanged(nameof(Warning));
            OnPropertyChanged(nameof(HasWarning));
        }

        public override Core.Node ToCore(string? next, string? nextNo) => new Core.ReportMessageNode
        {
            Id = Id,
            Next = next,
            Level = MessageType == "Information" ? "Informational" : MessageType,   // SAC's word
            Message = Said
        };

        // the text as typed: an expression is worked out by Civil 3D, not here
        public override string StepText(Core.Node made, Core.Result result, string? next, Core.BaselineValues baseline) =>
            Summary;
    }
}