using System.Windows;
using System.Windows.Controls;
using Subassembly_Editor.Nodes.Vm;

namespace Subassembly_Editor.Controls
{
    public partial class OutputRow : UserControl
    {
        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.Register(nameof(Label), typeof(string), typeof(OutputRow),
                new PropertyMetadata("Output"));

        public static readonly DependencyProperty PinProperty =
            DependencyProperty.Register(nameof(Pin), typeof(PinVm), typeof(OutputRow));

        public string Label { get => (string)GetValue(LabelProperty); set => SetValue(LabelProperty, value); }
        public PinVm? Pin { get => (PinVm?)GetValue(PinProperty); set => SetValue(PinProperty, value); }

        public OutputRow() => InitializeComponent();
    }
}