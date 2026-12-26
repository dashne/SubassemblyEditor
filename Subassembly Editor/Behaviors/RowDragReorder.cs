using Microsoft.Xaml.Behaviors;
using Subassembly_Editor.Parameters;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Subassembly_Editor.Behaviors
{
    /// <summary>Drag a DataGrid row by its handle (an element with Tag="DragHandle").</summary>
    public class RowDragReorder : Behavior<DataGrid>
    {
        public static readonly DependencyProperty MoveCommandProperty = DependencyProperty.Register(
            nameof(MoveCommand), typeof(ICommand), typeof(RowDragReorder));

        public ICommand? MoveCommand
        {
            get => (ICommand?)GetValue(MoveCommandProperty);
            set => SetValue(MoveCommandProperty, value);
        }

        private object? _dragged;

        protected override void OnAttached()
        {
            AssociatedObject.AllowDrop = true;
            AssociatedObject.PreviewMouseLeftButtonDown += OnDown;
            AssociatedObject.PreviewMouseMove += OnMove;
            AssociatedObject.DragOver += OnDragOver;
            AssociatedObject.Drop += OnDrop;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.PreviewMouseLeftButtonDown -= OnDown;
            AssociatedObject.PreviewMouseMove -= OnMove;
            AssociatedObject.DragOver -= OnDragOver;
            AssociatedObject.Drop -= OnDrop;
        }

        // only the handle starts a drag, so text boxes still select text
        private void OnDown(object sender, MouseButtonEventArgs e) =>
            _dragged = e.OriginalSource is FrameworkElement { Tag: "DragHandle" } handle ? handle.DataContext : null;

        private void OnMove(object sender, MouseEventArgs e)
        {
            if (_dragged == null || e.LeftButton != MouseButtonState.Pressed) return;

            var data = new DataObject("row", _dragged);
            _dragged = null;
            DragDrop.DoDragDrop(AssociatedObject, data, DragDropEffects.Move);
        }

        private void OnDragOver(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent("row") ? DragDropEffects.Move : DragDropEffects.None;
            e.Handled = true;
        }

        private void OnDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent("row")) return;

            // dropped on a row: take its place; below the rows: go last
            var row = ItemsControl.ContainerFromElement(AssociatedObject, (DependencyObject)e.OriginalSource) as DataGridRow;
            int index = row?.GetIndex() ?? AssociatedObject.Items.Count - 1;
            MoveCommand?.Execute(new RowMove(e.Data.GetData("row"), index));
            e.Handled = true;
        }
    }
}