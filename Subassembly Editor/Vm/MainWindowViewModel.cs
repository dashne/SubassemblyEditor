using System;
using System.Collections.Generic;
using System.Text;
using WPFLib.Common;
using WPFLib.CustomClasses;

namespace Subassembly_Editor.Vm
{
    public class MainWindowViewModel : ViewModelBase
    {
        private NodeEditorViewModel _nodeEditor = new();

        public NodeEditorViewModel NodeEditor
        {
            get => _nodeEditor;
            set => SetProperty(ref _nodeEditor, value);
        }    
               
        
               
        

        public MainWindowViewModel()
        {
            
        }
    }
}
