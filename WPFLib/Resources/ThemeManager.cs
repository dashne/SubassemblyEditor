using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace WPFLib.Resources
{
    public static class ThemeManager
    {
        public static event EventHandler? ThemeChanged;
        public enum Mode { Dark, Light }

        private static readonly Uri DarkUri =
            new Uri("pack://application:,,,/WPFLib;component/Resources/Palette.Dark.xaml", UriKind.Absolute);
        private static readonly Uri LightUri =
            new Uri("pack://application:,,,/WPFLib;component/Resources/Palette.Light.xaml", UriKind.Absolute);

        private static Mode _current = Mode.Dark;
        private static readonly List<WeakReference> _windows = [];

        public static Mode Current => _current;

        public static void Register(Window window)
        {
            if (window == null) return;
            _windows.RemoveAll(r => !r.IsAlive);
            if (!_windows.Any(r => ReferenceEquals(r.Target, window)))
                _windows.Add(new WeakReference(window));
            ApplyToSlot(window.Resources);
        }

        public static void Set(Mode mode)
        {
            if (_current == mode) return;
            _current = mode;

            ApplyToSlot(Application.Current?.Resources);

            _windows.RemoveAll(r => !r.IsAlive);
            foreach (var w in _windows)
                if (w.Target is Window win) ApplyToSlot(win.Resources);
            ThemeChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void Toggle() =>
            Set(_current == Mode.Dark ? Mode.Light : Mode.Dark);

        private static void ApplyToSlot(ResourceDictionary? slot)
        {
            if (slot == null) return;

            for (int i = slot.MergedDictionaries.Count - 1; i >= 0; i--)
            {
                var src = slot.MergedDictionaries[i].Source?.ToString();
                if (src == null) continue;
                if (src.IndexOf("Palette.Dark.xaml", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    src.IndexOf("Palette.Light.xaml", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    slot.MergedDictionaries.RemoveAt(i);
                }
            }

            slot.MergedDictionaries.Insert(0, new ResourceDictionary
            {
                Source = _current == Mode.Dark ? DarkUri : LightUri
            });
        }
    }
}