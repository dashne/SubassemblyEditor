using Microsoft.Xaml.Behaviors;
using Subassembly_Editor.Nodes.Vm;
using Subassembly_Editor.View;
using System.Windows;
using System.Windows.Controls;

namespace Subassembly_Editor.Behaviors
{
    /// <summary>A click on the button opens the links window of this shape (only one of it).</summary>
    public class OpenShapeLinks : Behavior<Button>
    {
        private ShapeLinksWindow? _window;

        protected override void OnAttached()
        {
            AssociatedObject.Click += OnClick;
            AssociatedObject.Unloaded += OnUnloaded;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.Click -= OnClick;
            AssociatedObject.Unloaded -= OnUnloaded;
        }

        private void OnClick(object sender, RoutedEventArgs e)
        {
            if (_window != null) { _window.Activate(); return; }
            if (AssociatedObject.DataContext is not ShapeNodeVm shape) return;

            _window = new ShapeLinksWindow
            {
                DataContext = shape,
                Owner = Window.GetWindow(AssociatedObject)   // stays in front of the main window
            };
            _window.Closed += (_, _) =>
            {
                if (shape.Pick != Preview.PickMode.None) shape.DonePickingCommand.Execute(null);
                _window = null;
            };
            _window.Show();   // not modal: you can click in the preview
        }

        // the node was deleted, or another graph was opened
        private void OnUnloaded(object sender, RoutedEventArgs e) => _window?.Close();
    }
}