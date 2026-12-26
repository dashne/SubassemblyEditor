namespace Subassembly_Editor.Vm
{
    public class History
    {
        private readonly Stack<(Action Undo, Action Redo)> _undo = new();
        private readonly Stack<(Action Undo, Action Redo)> _redo = new();

        // do the action now, and remember it
        public void Do(Action redo, Action undo)
        {
            redo();
            _undo.Push((undo, redo));
            _redo.Clear();   // a new action removes the old redo list
        }

        public void Undo()
        {
            if (!_undo.TryPop(out var step)) return;
            step.Undo();
            _redo.Push(step);
        }

        public void Redo()
        {
            if (!_redo.TryPop(out var step)) return;
            step.Redo();
            _undo.Push(step);
        }
    }
}