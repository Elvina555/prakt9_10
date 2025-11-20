using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace prakt8
{
    static class ThemeHelper
    {
        private static readonly string[] _themePaths = {
            "Styles/Theme/LightTheme.xaml",
            "Styles/Theme/DarkTheme.xaml"
        };

        public static string Current
        {
            get => Properties.Settings.Default.ThemePath == ""
                ? _themePaths[0]
                : Properties.Settings.Default.ThemePath;
            set
            {
                Properties.Settings.Default.ThemePath = value;
                Properties.Settings.Default.Save();
            }
        }

        public static void Apply(string themePath)
        {
            var newTheme = new ResourceDictionary
            {
                Source = new Uri(themePath, UriKind.Relative)
            };

            var oldTheme = Application.Current.Resources.MergedDictionaries
                .FirstOrDefault(d => _themePaths.Any(path =>
                    d.Source != null && d.Source.OriginalString.EndsWith(path)));

            if (oldTheme != null)
            {
                int index = Application.Current.Resources.MergedDictionaries.IndexOf(oldTheme);
                Application.Current.Resources.MergedDictionaries[index] = newTheme;
            }
            else
            {
                Application.Current.Resources.MergedDictionaries.Add(newTheme);
            }

            Current = themePath;
        }

        public static void ApplySaved()
        {
            var theme = Current;
            Apply(theme);
        }

        public static void ApplySavedTheme()
        {
            Apply(Current);
        }

        public static void Toggle()
        {
            var newTheme = Current == _themePaths[0]
                ? _themePaths[1]
                : _themePaths[0];
            Apply(newTheme);
        }
    }
}
