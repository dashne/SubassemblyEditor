using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Windows;
using WPFLib.Common;

namespace Subassembly_Editor.Vm
{
    public class NodeVm : ViewModelBase
    {
        private string _title = "Node";

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        //private double _x;

        //public double X
        //{
        //    get => _x;
        //    set => SetProperty(ref _x, value);
        //}

        //private double _y;

        //public double Y
        //{
        //    get => _y;
        //    set => SetProperty(ref _y, value);
        //}    

        private Point _location;

        public Point Location
        {
            get => _location;
            set => SetProperty(ref _location, value);
        }    
               
               
        
    }
}
