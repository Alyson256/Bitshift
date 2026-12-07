using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using Bitshift.Services.Abstractions;

using Wpf.Ui.Appearance;

namespace Bitshift.Services
{
    public class WindowsThemeService : IWindowsThemeService, IDisposable
    {
        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmGetColorizationColor(
            out uint pcrColorization,
            [MarshalAs(UnmanagedType.Bool)] out bool pfOpaqueBlend);

        private const string DarkThemePath = "Themes/Theme.Dark.xaml";
        private const string LightThemePath = "Themes/Theme.Light.xaml";
        private const string DarkThemePackUri = "pack://application:,,,/Bitshift;component/Themes/Theme.Dark.xaml";
        private const string LightThemePackUri = "pack://application:,,,/Bitshift;component/Themes/Theme.Light.xaml";

        private static readonly Color DefaultAccent = Color.FromRgb(0x00, 0x78, 0xD4);
        private static readonly Color DarkSurfaceReference = Color.FromRgb(0x15, 0x17, 0x1F);
        private static readonly Color LightSurfaceReference = Color.FromRgb(0xFF, 0xFF, 0xFF);

        private bool _subscribedToSystemEvents;
        private bool _disposed;

        public Color CurrentAccentColor { get; private set; } = DefaultAccent;
        public string AccentColorHex => $"#{CurrentAccentColor.R:X2}{CurrentAccentColor.G:X2}{CurrentAccentColor.B:X2}";
        public bool IsDetectedFromWindows { get; private set; }
        public bool IsUsingWindowsAccent { get; private set; } = true;
        public bool IsDarkMode { get; private set; } = true;
        public event Action? ThemeChanged;

        public void ApplySystemAccentColor()
        {
            IsUsingWindowsAccent = true;
            EnsureSystemPreferenceSubscription();

            var detectedColor = ReadWindowsAccentColor();
            if (detectedColor.HasValue)
            {
                CurrentAccentColor = detectedColor.Value;
                IsDetectedFromWindows = true;
            }
            else
            {
                CurrentAccentColor = DefaultAccent;
                IsDetectedFromWindows = false;
            }

            UpdateApplicationBrushes(CurrentAccentColor);
            ThemeChanged?.Invoke();
        }

        public void SetCustomAccentColor(Color color)
        {
            IsUsingWindowsAccent = false;
            IsDetectedFromWindows = false;
            CurrentAccentColor = color;
            UpdateApplicationBrushes(color);
            ThemeChanged?.Invoke();
        }

        public bool TrySetCustomAccentHex(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex)) return false;

            try
            {
                string normalized = hex.Trim();
                if (!normalized.StartsWith('#')) normalized = $"#{normalized}";

                if (ColorConverter.ConvertFromString(normalized) is Color parsed)
                {
                    SetCustomAccentColor(Color.FromRgb(parsed.R, parsed.G, parsed.B));
                    return true;
                }
            }
            catch (FormatException)
            {
            }

            return false;
        }

        private void EnsureSystemPreferenceSubscription()
        {
            if (_subscribedToSystemEvents || _disposed) return;

            try
            {
                SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
                _subscribedToSystemEvents = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[WindowsThemeService] Failed to subscribe to UserPreferenceChanged: {ex.Message}");
            }
        }

        private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (_disposed || !IsUsingWindowsAccent) return;
            if (e.Category is not (UserPreferenceCategory.General or UserPreferenceCategory.Color or UserPreferenceCategory.Desktop))
            {
                return;
            }

            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher == null || dispatcher.HasShutdownStarted) return;

            _ = dispatcher.BeginInvoke(() =>
            {
                if (!_disposed && IsUsingWindowsAccent)
                {
                    ApplySystemAccentColor();
                }
            });
        }

        public void SetTheme(bool isDarkMode)
        {
            IsDarkMode = isDarkMode;
            if (Application.Current != null)
            {
                try
                {
                    ApplicationThemeManager.Apply(isDarkMode ? ApplicationTheme.Dark : ApplicationTheme.Light);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[WindowsThemeService] Failed to apply WPF-UI theme: {ex.Message}");
                }

                ApplyThemeDictionary(isDarkMode);
                UpdateApplicationBrushes(CurrentAccentColor);
            }
            ThemeChanged?.Invoke();
        }

        public void ToggleTheme()
        {
            SetTheme(!IsDarkMode);
        }

        private static void ApplyThemeDictionary(bool isDarkMode)
        {
            var dictionaries = Application.Current?.Resources.MergedDictionaries;
            if (dictionaries == null) return;

            string targetUri = isDarkMode ? DarkThemePackUri : LightThemePackUri;
            var newDictionary = new ResourceDictionary
            {
                Source = new Uri(targetUri, UriKind.Absolute)
            };

            for (int i = 0; i < dictionaries.Count; i++)
            {
                string? source = dictionaries[i].Source?.OriginalString;
                if (source != null &&
                    (source.EndsWith(DarkThemePath, StringComparison.OrdinalIgnoreCase) ||
                     source.EndsWith(LightThemePath, StringComparison.OrdinalIgnoreCase)))
                {
                    dictionaries[i] = newDictionary;
                    return;
                }
            }

            dictionaries.Add(newDictionary);
        }

        private Color? ReadWindowsAccentColor()
        {
            try
            {
                using var dwmKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\DWM");
                if (dwmKey != null)
                {
                    if (dwmKey.GetValue("AccentColor") is int intVal)
                    {
                        return Color.FromRgb(
                            (byte)(intVal & 0xFF),
                            (byte)((intVal >> 8) & 0xFF),
                            (byte)((intVal >> 16) & 0xFF));
                    }

                    if (dwmKey.GetValue("ColorizationColor") is int colVal)
                    {
                        return Color.FromRgb(
                            (byte)((colVal >> 16) & 0xFF),
                            (byte)((colVal >> 8) & 0xFF),
                            (byte)(colVal & 0xFF));
                    }
                }

                using var accentKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Accent");
                if (accentKey?.GetValue("AccentPalette") is byte[] palette && palette.Length >= 16)
                {
                    return Color.FromRgb(palette[12], palette[13], palette[14]);
                }

                if (accentKey?.GetValue("AccentColorMenu") is int menuVal)
                {
                    return Color.FromRgb(
                        (byte)(menuVal & 0xFF),
                        (byte)((menuVal >> 8) & 0xFF),
                        (byte)((menuVal >> 16) & 0xFF));
                }

                if (DwmGetColorizationColor(out uint dwmColor, out _) == 0 && (dwmColor & 0x00FFFFFF) != 0)
                {
                    return Color.FromRgb(
                        (byte)((dwmColor >> 16) & 0xFF),
                        (byte)((dwmColor >> 8) & 0xFF),
                        (byte)(dwmColor & 0xFF));
                }

                Color glass = SystemParameters.WindowGlassColor;
                if (glass.A > 0 && (glass.R != 0 || glass.G != 0 || glass.B != 0))
                {
                    return Color.FromRgb(glass.R, glass.G, glass.B);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[WindowsThemeService] DWM registry/API read failed: {ex.Message}");
            }

            return null;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            if (_subscribedToSystemEvents)
            {
                try
                {
                    SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
                }
                catch
                {
                }
                _subscribedToSystemEvents = false;
            }
            GC.SuppressFinalize(this);
        }

        private void UpdateApplicationBrushes(Color accent)
        {
            if (Application.Current == null) return;

            Color solidColor = EnsureContrast(accent, Colors.White, 4.5, darkenToMeet: true);
            Color hoverColor = Darken(solidColor, 0.16);

            Color subtleColor = IsDarkMode
                ? Color.FromArgb(48, accent.R, accent.G, accent.B)
                : Color.FromArgb(32, accent.R, accent.G, accent.B);

            Color borderColor = IsDarkMode
                ? Color.FromArgb(145, accent.R, accent.G, accent.B)
                : EnsureContrast(accent, LightSurfaceReference, 3.1, darkenToMeet: true);

            Color textColor = IsDarkMode
                ? EnsureContrast(Blend(accent, Colors.White, 0.42), DarkSurfaceReference, 4.5, darkenToMeet: false)
                : EnsureContrast(accent, LightSurfaceReference, 4.5, darkenToMeet: true);

            try
            {
                ApplicationAccentColorManager.Apply(solidColor, IsDarkMode ? ApplicationTheme.Dark : ApplicationTheme.Light);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[WindowsThemeService] ApplicationAccentColorManager.Apply skipped: {ex.Message}");
            }

            Application.Current.Resources["SystemAccentBrush"] = CreateFrozenBrush(solidColor);
            Application.Current.Resources["AccentBrush"] = CreateFrozenBrush(solidColor);
            Application.Current.Resources["AccentSolidBrush"] = CreateFrozenBrush(solidColor);
            Application.Current.Resources["AccentHoverBrush"] = CreateFrozenBrush(hoverColor);
            Application.Current.Resources["AccentSubtleBrush"] = CreateFrozenBrush(subtleColor);
            Application.Current.Resources["AccentBorderBrush"] = CreateFrozenBrush(borderColor);
            Application.Current.Resources["AccentTextBrush"] = CreateFrozenBrush(textColor);
        }

        private static SolidColorBrush CreateFrozenBrush(Color color)
        {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }

        private static Color Blend(Color a, Color b, double bWeight)
        {
            double aWeight = 1.0 - bWeight;
            return Color.FromRgb(
                (byte)Math.Clamp(Math.Round(a.R * aWeight + b.R * bWeight), 0, 255),
                (byte)Math.Clamp(Math.Round(a.G * aWeight + b.G * bWeight), 0, 255),
                (byte)Math.Clamp(Math.Round(a.B * aWeight + b.B * bWeight), 0, 255));
        }

        private static Color Darken(Color c, double factor) => Blend(c, Colors.Black, factor);

        private static Color EnsureContrast(Color fg, Color bg, double minRatio, bool darkenToMeet)
        {
            if (ContrastRatio(fg, bg) >= minRatio) return fg;

            Color target = darkenToMeet ? Colors.Black : Colors.White;
            Color current = fg;
            for (int step = 1; step <= 20; step++)
            {
                current = Blend(fg, target, step * 0.05);
                if (ContrastRatio(current, bg) >= minRatio) return current;
            }

            return current;
        }

        private static double ContrastRatio(Color a, Color b)
        {
            double l1 = RelativeLuminance(a);
            double l2 = RelativeLuminance(b);
            if (l1 < l2) (l1, l2) = (l2, l1);
            return (l1 + 0.05) / (l2 + 0.05);
        }

        private static double RelativeLuminance(Color c)
        {
            static double Channel(byte v)
            {
                double s = v / 255.0;
                return s <= 0.03928 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4);
            }

            return 0.2126 * Channel(c.R) + 0.7152 * Channel(c.G) + 0.0722 * Channel(c.B);
        }
    }
}
