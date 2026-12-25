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
            //Nodes.Add(new NodeVm { X = 60, Y = 60 });
            //Nodes.Add(new NodeVm { X = 320, Y = 160 });
            Nodes.Add(new NodeVm(){Location = new Point(60, 60)});
            Nodes.Add(new NodeVm(){Location = new Point(320, 160)});
        }

        
    }
}
