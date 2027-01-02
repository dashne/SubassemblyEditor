using NodeGraph.Editor;
using Subassembly_Editor.Debugging;
using System.Windows;
using WPFLib.Common;

namespace Subassembly_Editor.Vm
{
    // the Event Viewer: the messages of the Report Message nodes on the path that runs
    public partial class SubassemblyEditorViewModel
    {
        private IReadOnlyList<EventVm> _events = [];
        private bool _isEventsOpen = true;

        public IReadOnlyList<EventVm> Events
        {
            get => _events;
            private set
            {
                if (_events.SequenceEqual(value)) return;   // nothing new: keep the list as it is on screen
                SetProperty(ref _events, value);
                OnPropertyChanged(nameof(EventsTitle));
            }
        }

        private GridLength _eventsHeight = new(200);   // the height you dragged it to

        public bool IsEventsOpen
        {
            get => _isEventsOpen;
            set
            {
                SetProperty(ref _isEventsOpen, value);
                OnPropertyChanged(nameof(EventsHeight));
            }
        }

        /// <summary>The row of the Event Viewer. While it is closed only the title takes room.</summary>
        public GridLength EventsHeight
        {
            get => IsEventsOpen ? _eventsHeight : GridLength.Auto;
            set { if (IsEventsOpen) SetProperty(ref _eventsHeight, value); }
        }

        public string EventsTitle => Events.Count == 0 ? "Event Viewer" : $"Event Viewer ({Events.Count}) Click on a message to Zoom to node.";

        // click on a message: go to its node
        public RelayCommand<EventVm> GoToEventCommand => new(message =>
        {
            if (message?.Node is { } node) GoToProblemCommand.Execute(new ProblemVm(node, message.Text));
        });

        // called with the run that draws the preview; while debugging only up to the current step
        private void UpdateEvents(DebugRun? run)
        {
            int last = _run != null && _step >= 0 ? _step : int.MaxValue;

            Events = run?.Result is not { } result ? [] :
            [
                .. result.Messages
                    .Where(m => m.Step <= last && m.Step < run.Steps.Count)
                    .Select(m => new EventVm(run.Steps[m.Step].Node, m.Level, run.Steps[m.Step].Node.Title, m.Text, m.Step == last))
            ];
        }
    }
}