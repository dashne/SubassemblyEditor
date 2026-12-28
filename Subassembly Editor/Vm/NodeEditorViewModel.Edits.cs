using SEdit.Core;
using Subassembly_Editor.Nodes.Vm;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Subassembly_Editor.Vm
{
    // undo for what you type or choose: node fields, Side and parameters
    public partial class NodeEditorViewModel
    {
        // one changed field of one node
        private sealed class ValueEdit
        {
            public required NodeVm Node { get; init; }
            public required string Name { get; init; }
            public object? Old { get; init; }
            public object? New { get; set; }

            // some values remove wires ("Add link" off), so the wires are kept too
            public required List<LinkVm> Flow { get; init; }
            public required List<DataLinkVm> Data { get; init; }
            public List<LinkVm> FlowAfter { get; set; } = [];
            public List<DataLinkVm> DataAfter { get; set; } = [];
        }

        // one field that a parameter rename rewrote
        private sealed record FieldChange(NodeVm Node, PropertyInfo Field, string Old, string New);
        private List<FieldChange> _renamed = [];

        // keys closer than this belong to the same undo step
        private static readonly TimeSpan TypingPause = TimeSpan.FromSeconds(1);

        // the values as they are now; a change event does not tell the old one
        private readonly Dictionary<NodeVm, Dictionary<string, object?>> _values = [];
        private SASide _side;
        private List<Parameter> _parameters = [];
        private List<TargetParameter> _targets = [];

        private bool _replaying;   // undo or redo is running
        private int _system;       // the editor itself is changing values

        private ValueEdit? _typing;      // the step that may still grow
        private int _typingVersion;
        private DateTime _typingTime;

        private void RememberValues(NodeVm node) => _values[node] = node.SavedProperties()
            .Where(p => p.Name is not ("Location" or "IsExpanded"))   // moving has its own undo
            .ToDictionary(p => p.Name, p => p.GetValue(node));

        // 'name' is empty when the node says "everything changed"
        private void ValueChanged(NodeVm node, string? name)
        {
            if (!_values.TryGetValue(node, out var known)) return;

            string[] names = string.IsNullOrEmpty(name) ? [.. known.Keys]
                : known.ContainsKey(name) ? [name] : [];

            foreach (var property in names)
            {
                var old = known[property];
                var now = node.GetType().GetProperty(property)!.GetValue(node);
                if (Equals(old, now)) continue;

                known[property] = now;
                if (!_replaying && _system == 0) RecordValue(node, property, old, now);
            }
        }

        private void RecordValue(NodeVm node, string name, object? old, object? now)
        {
            // still typing in the same field: make the last step bigger
            if (_typing is { } last && last.Node == node && last.Name == name
                && _history.Version == _typingVersion && DateTime.UtcNow - _typingTime < TypingPause)
            {
                last.New = now;
                _typingTime = DateTime.UtcNow;

                // typed and erased again: there is nothing to undo
                if (Equals(last.Old, now) && Links.SequenceEqual(last.Flow) && DataLinks.SequenceEqual(last.Data))
                {
                    _history.DropLast();
                    _typing = null;
                }
                return;
            }

            var edit = new ValueEdit
            {
                Node = node,
                Name = name,
                Old = old,
                New = now,
                Flow = [.. Links],
                Data = [.. DataLinks]
            };

            _history.Add(
                redo: () => Apply(edit, edit.New, edit.FlowAfter, edit.DataAfter),
                undo: () =>
                {
                    edit.FlowAfter = [.. Links];
                    edit.DataAfter = [.. DataLinks];
                    Apply(edit, edit.Old, edit.Flow, edit.Data);
                });

            _typing = edit;
            _typingVersion = _history.Version;
            _typingTime = DateTime.UtcNow;
        }

        private void Apply(ValueEdit edit, object? value, List<LinkVm> flow, List<DataLinkVm> data)
        {
            edit.Node.GetType().GetProperty(edit.Name)!.SetValue(edit.Node, value);

            if (!Links.SequenceEqual(flow) || !DataLinks.SequenceEqual(data))
                LoadWires(flow, data);
        }

        // run an undo or redo step without recording it again
        private void Replay(Action step)
        {
            _replaying = true;
            try { step(); }
            finally { _replaying = false; }
        }

        private void WatchEdits()
        {
            Side.PropertyChanged += (_, _) =>
            {
                var before = _side;
                var after = Side.Value;
                if (before == after) return;

                _side = after;
                if (!_replaying) _history.Add(redo: () => Side.Value = after, undo: () => Side.Value = before);
            };

            // a new name is written into the fields that use the old one
            Parameters.Renamed += (oldName, newName) => _renamed = RenameInNodes(oldName, newName);

            // add, delete, edit and move a row all come here
            Parameters.Changed += () =>
            {
                var before = _parameters;
                List<Parameter> after = [.. Parameters.Models];
                _parameters = after;

                var fields = _renamed;   // empty, unless this change is a rename
                _renamed = [];

                // the name and the fields are ONE undo step
                if (!_replaying && !before.SequenceEqual(after))
                    _history.Add(
                        redo: () => { LoadParameters(after); foreach (var f in fields) f.Field.SetValue(f.Node, f.New); },
                        undo: () => { LoadParameters(before); foreach (var f in fields) f.Field.SetValue(f.Node, f.Old); });
            };

            // the same for the Targets table
            TargetParameters.Renamed += (oldName, newName) => _renamed = RenameTargetInNodes(oldName, newName);

            TargetParameters.Changed += () =>
            {
                var before = _targets;
                List<TargetParameter> after = [.. TargetParameters.Models];
                _targets = after;

                var fields = _renamed;
                _renamed = [];

                if (!_replaying && _beforeDrag == null && !before.SequenceEqual(after))
                    _history.Add(
                        redo: () => { LoadTargets(after); foreach (var f in fields) f.Field.SetValue(f.Node, f.New); },
                        undo: () => { LoadTargets(before); foreach (var f in fields) f.Field.SetValue(f.Node, f.Old); });
            };
        }

        private List<FieldChange> RenameInNodes(string oldName, string newName)
        {
            string old = Regex.Escape(oldName);

            // in an expression: the old name as a whole word: not "Width2", not "P1.Width",
            // and not inside "quotes"
            var inFormula = new Regex($@"""[^""]*""|(?<![\w.]){old}(?![\w.(])", RegexOptions.IgnoreCase);

            // in a list of codes: a whole item between commas
            var inCodes = new Regex($@"(?<=(^|,)\s*){old}(?=\s*(,|$))", RegexOptions.IgnoreCase);

            // codes can only name a String parameter
            bool isText = Parameters.Models.Any(p => p.Name == newName && p.Type == ParamType.String);

            var changes = new List<FieldChange>();
            _system++;   // not typed by the user: no undo step of its own
            foreach (var node in Nodes)
                foreach (var field in node.GetType().GetProperties())
                {
                    var pattern = field.IsDefined(typeof(FormulaAttribute)) ? inFormula
                        : isText && field.IsDefined(typeof(CodeListAttribute)) ? inCodes
                        : null;
                    if (pattern == null) continue;

                    var before = (string)field.GetValue(node)!;
                    var after = pattern.Replace(before, m => m.Value.StartsWith('"') ? m.Value : newName);
                    if (after == before) continue;

                    field.SetValue(node, after);
                    changes.Add(new FieldChange(node, field, before, after));
                }
            _system--;
            return changes;
        }

        private void LoadParameters(List<Parameter> parameters)
        {
            _parameters = parameters;
            Parameters.Reset(parameters);
            GraphChanged();   // Reset is silent, so ask for a new preview
        }

        private void LoadTargets(List<TargetParameter> targets)
        {
            _targets = targets;
            TargetParameters.Reset(targets);
            RefreshTargets();   // the drop-down lists of the points
            GraphChanged();
        }

        // empty the undo list and start from the values of now
        private void ForgetEdits()
        {
            _history.Clear();
            _typing = null;

            _values.Clear();
            foreach (var node in Nodes) RememberValues(node);
            _side = Side.Value;
            _parameters = [.. Parameters.Models];
            _targets = [.. TargetParameters.Models];
        }
    }
}