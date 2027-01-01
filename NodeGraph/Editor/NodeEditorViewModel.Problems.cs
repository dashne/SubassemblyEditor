using NodeGraph.Nodes;
using System.Windows;
using WPFLib.Common;

namespace NodeGraph.Editor
{
    /// <summary>All errors and warnings of the graph in one list.</summary>
    public abstract partial class NodeEditorViewModel
    {
        private IReadOnlyList<ProblemVm> _problems = [];
        private bool _isProblemsOpen;

        public IReadOnlyList<ProblemVm> Problems
        {
            get => _problems;
            private set
            {
                SetProperty(ref _problems, value);
                OnPropertyChanged(nameof(HasErrors));
                OnPropertyChanged(nameof(ProblemsTitle));
            }
        }

        public bool HasErrors => Problems.Any(p => p.IsError);   // export will be blocked by this

        public string ProblemsTitle
        {
            get
            {
                int errors = Problems.Count(p => p.IsError), warnings = Problems.Count - errors;
                if (errors + warnings == 0) return "No problems";

                var parts = new List<string>();
                if (errors > 0) parts.Add(errors == 1 ? "1 error" : $"{errors} errors");
                if (warnings > 0) parts.Add(warnings == 1 ? "1 warning" : $"{warnings} warnings");
                return string.Join(", ", parts);
            }
        }

        public bool IsProblemsOpen { get => _isProblemsOpen; set => SetProperty(ref _isProblemsOpen, value); }

        // the size of the editor on screen; the view reports it
        public Size ViewportSize { get; set; }

        // click on a problem: select its node and bring it into view
        public RelayCommand<ProblemVm> GoToProblemCommand => new(problem =>
        {
            if (problem?.Node is not { } node || !Nodes.Contains(node)) return;
            if (node.IsFolded) OpenGroups(node);   // to show it

            foreach (var other in Nodes) other.IsSelected = other == node;

            var view = ViewMatrix;   // keep the zoom, only move
            view.OffsetX = ViewportSize.Width / 2 - (node.Location.X + 120) * view.M11;
            view.OffsetY = ViewportSize.Height / 4 - node.Location.Y * view.M22;
            ViewMatrix = view;
        });

        /// <summary>
        /// Rebuilds the list: node warnings, red wires, "more" from the derived class,
        /// and the nodes that the flow from "start" never reaches.
        /// </summary>
        protected void UpdateProblems(IEnumerable<ProblemVm> more, NodeVm? start)
        {
            var found = new List<ProblemVm>();

            // 1. what the nodes themselves know, such as a missing point
            foreach (var node in Nodes)
            {
                string warning = node.Warning;
                if (warning.Length > 0) found.Add(new(node, $"{node.Title}: {warning}"));
            }

            // 2. red data wires
            foreach (var wire in DataLinks.Where(w => !w.IsValid && !w.To.IsHidden))
                found.Add(new(wire.To.Node,
                    $"{wire.To.Node.Title}: the value of {wire.From.Node.Title} is not ready before this node"));

            // 3. what the derived class found, such as errors of a run
            found.AddRange(more);

            // 4. nodes that the flow never reaches
            if (start != null)
            {
                var reached = new HashSet<NodeVm> { start };
                var todo = new Queue<NodeVm>([start]);
                while (todo.TryDequeue(out var node))
                    foreach (var link in Links.Where(l => l.From == node))
                        if (reached.Add(link.To)) todo.Enqueue(link.To);

                foreach (var node in Nodes.Where(n => n.HasFlow && !reached.Contains(n)))
                    found.Add(new(node, $"{node.Title} is not connected to the flow", IsError: false));
            }



            // errors first; a new list only when something is different
            var sorted = found.OrderByDescending(p => p.IsError).ToList();
            if (!sorted.SequenceEqual(Problems)) Problems = sorted;
        }
    }
}