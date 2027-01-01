using NodeGraph.Nodes;
using System.Windows;
using WPFLib.Common;

namespace NodeGraph.Editor
{
    /// <summary>Drop a node on a wire to put it between two nodes: flow nodes on white wires,
    /// value nodes (Math...) on data wires.</summary>
    public partial class NodeEditorViewModel
    {
        private LinkVm? _dropWire;       // the lit flow wire under the dragged node
        private DataLinkVm? _dropData;   // the lit data wire under it

        // called while you drag; 'area' is the dragged node on the canvas
        public RelayCommand<Rect> DraggingCommand => new(area =>
        {
            SetDropWire(FindDropWire(area));
            SetDropData(FindDropData(area));
        });

        private void SetDropWire(LinkVm? wire)
        {
            if (wire == _dropWire) return;
            if (_dropWire != null) _dropWire.IsDropTarget = false;
            _dropWire = wire;
            if (wire != null) wire.IsDropTarget = true;
        }

        private void SetDropData(DataLinkVm? wire)
        {
            if (wire == _dropData) return;
            if (_dropData != null) _dropData.IsDropTarget = false;
            _dropData = wire;
            if (wire != null) wire.IsDropTarget = true;
        }

        // only ONE node at a time can be inserted
        private NodeVm? Dragged() => Nodes.Where(n => n.IsSelected).ToList() is [var node] ? node : null;

        // a flow node without any flow wire
        private NodeVm? NodeToInsert() =>
            Dragged() is { HasFlow: true } node && !Links.Any(l => l.From == node || l.To == node) ? node : null;

        // a value node (Math, Method...) without any data wire
        private NodeVm? ValueToInsert() =>
            Dragged() is { HasFlow: false } node && !DataLinks.Any(l => l.From.Node == node || l.To.Node == node)
                ? node : null;

        // the pins that would take this wire: the first input and output that fit
        private static (PinVm In, PinVm Out)? PinsFor(NodeVm node, DataLinkVm wire)
        {
            var input = node.Pins.FirstOrDefault(p => !p.IsOutput && !p.IsHidden && p.Accepts(wire.From.Type));
            var output = node.Pins.FirstOrDefault(p => p.IsOutput && !p.IsHidden && wire.To.Accepts(p.Type));
            return input != null && output != null ? (input, output) : null;
        }

        private LinkVm? FindDropWire(Rect area) => NodeToInsert() == null ? null
            : Nearest(area, Links.Where(l => !l.IsInFold), link => Curve(
                link.IsNo ? link.From.FlowNoPoint : link.From.FlowOutPoint, link.To.FlowInPoint));

        private DataLinkVm? FindDropData(Rect area) => ValueToInsert() is not { } node ? null
            : Nearest(area, DataLinks.Where(w => !w.To.IsHidden && !w.IsInFold && PinsFor(node, w) != null),
                wire => Curve(wire.From.Anchor, wire.To.Anchor));

        // the wire that passes under the node, nearest to its title
        private static T? Nearest<T>(Rect area, IEnumerable<T> wires, Func<T, IEnumerable<Point>> curve)
            where T : class
        {
            var title = new Point(area.X + area.Width / 2, area.Y + 18);
            T? best = null;
            double bestDistance = double.MaxValue;

            foreach (var wire in wires)
                foreach (var point in curve(wire))
                {
                    if (!area.Contains(point)) continue;

                    double dx = point.X - title.X, dy = point.Y - title.Y;
                    double distance = dx * dx + dy * dy;
                    if (distance < bestDistance) (best, bestDistance) = (wire, distance);
                }

            return best;
        }

        // the drag ended; true if the node was inserted into a lit wire
        private bool TryDrop(Vector delta)
        {
            var flow = _dropWire;
            var data = _dropData;
            SetDropWire(null);
            SetDropData(null);

            if (flow != null && Links.Contains(flow) && NodeToInsert() is { } node)
            {
                InsertIntoWire(flow, node, delta);
                return true;
            }
            return data != null && DataLinks.Contains(data) && ValueToInsert() is { } value
                   && InsertIntoData(data, value, delta);
        }

        // old: A -> B.  new: A -> node -> B
        private bool InsertIntoData(DataLinkVm wire, NodeVm node, Vector delta)
        {
            if (PinsFor(node, wire) is not var (input, output)) return false;

            var flow = Links.ToList();
            var before = DataLinks.ToList();
            int place = DataLinks.IndexOf(wire);   // a text field joins its wires in this order

            RemoveData(wire);
            ConnectData(wire.From, input);
            ConnectData(output, wire.To);

            var first = DataLinks.FirstOrDefault(l => l.To == input);
            var second = DataLinks.FirstOrDefault(l => l.From == output);
            if (first == null || second == null)   // refused (wrong order): put everything back
            {
                LoadWires(flow, before);
                return false;
            }

            DataLinks.Move(DataLinks.IndexOf(second), Math.Min(place, DataLinks.Count - 1));
            RefreshSource(wire.To);

            var after = DataLinks.ToList();
            List<NodeVm> moved = [node];

            _history.Add(
                redo: () => { Move(moved, delta); LoadWires(flow, after); },
                undo: () => { Move(moved, -delta); LoadWires(flow, before); });
            return true;
        }

        // points along a wire, the same curve that the Wire control draws
        private static IEnumerable<Point> Curve(Point a, Point d)
        {
            double bend = Math.Max(50, Math.Abs(d.X - a.X) / 2);

            const int steps = 60;
            for (int i = 0; i <= steps; i++)
            {
                double t = (double)i / steps, u = 1 - t;
                double x = u * u * u * a.X + 3 * u * u * t * (a.X + bend)
                         + 3 * u * t * t * (d.X - bend) + t * t * t * d.X;
                double y = u * u * u * a.Y + 3 * u * u * t * a.Y
                         + 3 * u * t * t * d.Y + t * t * t * d.Y;
                yield return new Point(x, y);
            }
        }

        // the drag ended on a lit wire: move and insert are ONE undo step
        private void InsertIntoWire(LinkVm wire, NodeVm node, Vector delta)
        {
            var flowBefore = Links.ToList();
            var data = DataLinks.ToList();

            Links.Remove(wire);
            Links.Add(new LinkVm(wire.From, node, wire.IsNo));
            Links.Add(new LinkVm(node, wire.To));   // a Decision continues from True
            RefreshFlowPins();

            var flowAfter = Links.ToList();
            List<NodeVm> moved = [node];

            _history.Add(
                redo: () => { Move(moved, delta); LoadWires(flowAfter, data); },
                undo: () => { Move(moved, -delta); LoadWires(flowBefore, data); });
        }
    }
}