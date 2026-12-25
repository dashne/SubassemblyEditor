using Subassembly_Editor.Nodes.Vm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Media;
using WPFLib.Common;
using WPFLib.CustomClasses;

namespace Subassembly_Editor.Vm
{
    public class NodeEditorViewModel : ViewModelBase
    {
        private Matrix _viewMatrix;

        public Matrix ViewMatrix
        {
            get => _viewMatrix;
            set => SetProperty(ref _viewMatrix, value);
        }

        private Rect _selectionBox;
        private bool _isBoxSelecting;

        public Rect SelectionBox { get => _selectionBox; set => SetProperty(ref _selectionBox, value); }
        public bool IsBoxSelecting { get => _isBoxSelecting; set => SetProperty(ref _isBoxSelecting, value); }

        public ObservableCollection<DataLinkVm> DataLinks { get; } = [];

        public RelayCommand ClearSelectionCommand => new(() =>
        {
            foreach (var node in Nodes) node.IsSelected = false;
        });

        public RelayCommand DeleteSelectedCommand => new(() =>
        {


            var doomed = Nodes.Where(n => n.IsSelected).ToList();

            // first their wires, then the nodes
            foreach (var wire in Links.Where(l => doomed.Contains(l.From) || doomed.Contains(l.To)).ToList())
                Links.Remove(wire);
            foreach (var wire in DataLinks.Where(l => doomed.Contains(l.From.Node) || doomed.Contains(l.To.Node)).ToList())
            {
                DataLinks.Remove(wire);
                wire.To.IsConnected = false;
                wire.From.IsConnected = DataLinks.Any(l => l.From == wire.From);
            }


            foreach (var node in doomed)
                Nodes.Remove(node);

            RefreshFlowPins();
        });

        public ObservableCollection<NodeVm> Nodes { get; } = [];


        public ObservableCollection<LinkVm> Links { get; } = [];

        private NodeVm? _pendingFrom;
        private Point _pendingEnd;

        public NodeEditorViewModel()
        {
            var p2 = new PointNodeVm { Location = new Point(360, 60) };
            var p3 = new PointNodeVm { Title = "Point P3", Type = "Angle and Distance", Location = new Point(700, 140) };
            var number = new NumberNodeVm { Location = new Point(40, 220) };
            Nodes.Add(p2);
            Nodes.Add(p3);
            Nodes.Add(new PointNodeVm { Title = "Point P4", Location = new Point(1040, 60) });
            Nodes.Add(number);

            Connect(p2, p3);
            DataLinks.Add(new DataLinkVm(number.Output, p2.DxPin));
            number.Output.IsConnected = p2.DxPin.IsConnected = true;
        }



        public NodeVm? PendingFrom
        {
            get => _pendingFrom;
            set { SetProperty(ref _pendingFrom, value); OnPropertyChanged(nameof(IsWiring)); }
        }
        public Point PendingEnd { get => _pendingEnd; set => SetProperty(ref _pendingEnd, value); }
        public bool IsWiring => PendingFrom != null;

        public void Connect(NodeVm from, NodeVm to)
        {
            // refuse loops: follow the flow from 'to'; it must not reach 'from'
            for (NodeVm? n = to; n != null; n = Links.FirstOrDefault(l => l.From == n)?.To)
                if (n == from) return;

            // a flow output has one wire: replace the old one
            foreach (var old in Links.Where(l => l.From == from).ToList()) Links.Remove(old);
            Links.Add(new LinkVm(from, to));

            RefreshFlowPins();
        }

        public void Disconnect(NodeVm node, bool isOutput)
        {
            var wires = Links.Where(l => isOutput ? l.From == node : l.To == node).ToList();
            foreach (var wire in wires) Links.Remove(wire);
            RefreshFlowPins();
        }

        private void RefreshFlowPins()
        {
            foreach (var node in Nodes)
            {
                node.IsFlowOutConnected = Links.Any(l => l.From == node);
                node.IsFlowInConnected = Links.Any(l => l.To == node);
            }
        }
    }
}
