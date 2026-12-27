using Microsoft.Xaml.Behaviors;
using Subassembly_Editor.Options;
using Subassembly_Editor.View;
using System.Windows;
using System.Windows.Controls;

namespace Subassembly_Editor.Behaviors
{
    /// <summary>A click on the button opens the preview settings window (only one of it).</summary>
    public class OpenPreviewSettings : Behavior<Button>
    {
        public static readonly DependencyProperty SettingsProperty = DependencyProperty.Register(
            nameof(Settings), typeof(PreviewSettings), typeof(OpenPreviewSettings));

        public PreviewSettings? Settings
        {
            get => (PreviewSettings?)GetValue(SettingsProperty);
            set => SetValue(SettingsProperty, value);
        }

        private PreviewSettingsWindow? _window;

        protected override void OnAttached() => AssociatedObject.Click += OnClick;
        protected override void OnDetaching() => AssociatedObject.Click -= OnClick;

        private void OnClick(object sender, RoutedEventArgs e)
        {
            if (_window != null) { _window.Activate(); return; }

            _window = new PreviewSettingsWindow
            {
                DataContext = Settings,
                Owner = Window.GetWindow(AssociatedObject)   // stays in front of the main window
            };
            _window.Closed += (_, _) => _window = null;
            _window.Show();   // not modal: you see the preview change while you work
        }
    }
}