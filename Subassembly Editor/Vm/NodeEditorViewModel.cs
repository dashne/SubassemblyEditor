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

        public RelayCommand ClearSelectionCommand => new(() =>
        {
            foreach (var node in Nodes) node.IsSelected = false;
        });

        public ObservableCollection<NodeVm> Nodes { get; } = [];

        
        public NodeEditorViewModel()
        {
            Nodes.Add(new PointNodeVm { Location = new Point(60, 60) });
            Nodes.Add(new PointNodeVm { Title = "Point P3", Type = "Angle and Distance", Location = new Point(360, 100) });
        }
        
    }
}
