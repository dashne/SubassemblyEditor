using Subassembly_Editor.Debugging;

namespace Subassembly_Editor.Vm
{
    // the problems that only a run of the graph can find
    public partial class SubassemblyEditorViewModel
    {
        // called after every change, with the run that draws the preview
        private void UpdateProblems(DebugRun? run) =>
            UpdateProblems(RunProblems(run), run?.Steps.FirstOrDefault()?.Node ?? FindStart());

        // what Core says while running
        private static IEnumerable<ProblemVm> RunProblems(DebugRun? run)
        {
            if (run == null) yield break;

            if (run.Error.Length > 0)
            {
                var node = run.Steps.LastOrDefault()?.Node;   // the step that failed
                yield return new(node, node == null ? run.Error : $"{node.Title}: {run.Error}");
            }
            foreach (var issue in run.Result?.ExecutionIssues ?? [])
            {
                var node = run.Steps.FirstOrDefault(s => s.Node.Title.EndsWith(" " + issue.NodeId))?.Node;
                yield return new(node, $"{node?.Title ?? issue.NodeId}: {issue.Message}");
            }
        }
    }
}