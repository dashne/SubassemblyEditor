using Subassembly_Editor.Nodes.Vm;
using System.Windows;
using WPFLib.Common;

namespace Subassembly_Editor.Vm
{
    /// <summary>Drop a node on a flow wire to put it between two nodes.</summary>
    public partial class NodeEditorViewModel
    {
        private LinkVm? _dropWire;   // the lit wire under the dragged node

        // called while you drag; 'area' is the dragged node on the canvas
        public RelayCommand<Rect> DraggingCommand => new(area => SetDropWire(FindDropWire(area)));

        private void SetDropWire(LinkVm? wire)
        {
            if (wire == _dropWire) return;
            if (_dropWire != null) _dropWire.IsDropTarget = false;
            _dropWire = wire;
            if (wire != null) wire.IsDropTarget = true;
        }

        // only ONE flow node without any flow wire can be inserted
        private NodeVm? NodeToInsert() =>
            Nodes.Where(n => n.IsSelected).ToList() is [var node]
            && node.HasFlow && !Links.Any(l => l.From == node || l.To == node) ? node : null;

        // the wire that passes under the node, nearest to its title
        private LinkVm? FindDropWire(Rect area)
        {
            if (NodeToInsert() == null) return null;

            var title = new Point(area.X + area.Width / 2, area.Y + 18);
            LinkVm? best = null;
            double bestDistance = double.MaxValue;

            foreach (var link in Links)
                foreach (var point in Curve(link))
                {
                    if (!area.Contains(point)) continue;

                    double dx = point.X - title.X, dy = point.Y - title.Y;
                    double distance = dx * dx + dy * dy;
                    if (distance < bestDistance) (best, bestDistance) = (link, distance);
                }

            return best;
        }

        // points along the wire, the same curve that the Wire control draws
        private static IEnumerable<Point> Curve(LinkVm link)
        {
            Point a = link.IsNo ? link.From.FlowNoPoint : link.From.FlowOutPoint;
            Point d = link.To.FlowInPoint;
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