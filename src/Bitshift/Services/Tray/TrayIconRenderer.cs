using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services.Tray
{
    /// <summary>
    /// Renders theme- and accent-aware vector HICONs at exact system DPI dimensions,
    /// with safe fallback to LoadImageW and embedded .ico resources.
    /// </summary>
    internal static class TrayIconRenderer
    {
        public static uint GetWindowDpi(IntPtr hwnd)
        {
            try
            {
                if (hwnd != IntPtr.Zero)
                {
                    uint dpi = TrayIconNative.GetDpiForWindow(hwnd);
                    if (dpi > 0) return dpi;
                }

                uint sysDpi = TrayIconNative.GetDpiForSystem();
                return sysDpi > 0 ? sysDpi : 96;
            }
            catch
            {
                return 96;
            }
        }

        public static (int Width, int Height) GetSmallIconDimensionsForDpi(uint dpi)
        {
            try
            {
                int cx = TrayIconNative.GetSystemMetricsForDpi(TrayIconNative.SmCxSmIcon, dpi);
                int cy = TrayIconNative.GetSystemMetricsForDpi(TrayIconNative.SmCySmIcon, dpi);
                if (cx > 0 && cy > 0) return (cx, cy);
            }
            catch
            {
                // Fallback if GetSystemMetricsForDpi is unavailable
            }

            int fallbackX = TrayIconNative.GetSystemMetrics(TrayIconNative.SmCxSmIcon);
            int fallbackY = TrayIconNative.GetSystemMetrics(TrayIconNative.SmCySmIcon);
            return (fallbackX > 0 ? fallbackX : 16, fallbackY > 0 ? fallbackY : 16);
        }

        public static (IntPtr Handle, bool OwnsHandle, int Size) LoadIconForDpi(uint dpi, IWindowsThemeService? themeService)
        {
            (int cx, int cy) = GetSmallIconDimensionsForDpi(dpi);
            (IntPtr handle, bool owns) = CreateDynamicVectorIcon(cx, cy, themeService);
            if (handle == IntPtr.Zero)
            {
                (handle, owns) = LoadIconFromResource(cx, cy);
            }

            return (handle, owns, cx);
        }

        private static (IntPtr Handle, bool OwnsHandle) CreateDynamicVectorIcon(
            int cx,
            int cy,
            IWindowsThemeService? themeService)
        {
            try
            {
                bool taskbarIsDark = IsWindowsTaskbarDark(themeService?.IsDarkMode ?? true);
                Color barColor = taskbarIsDark ? Color.FromRgb(0xFA, 0xFA, 0xFA) : Color.FromRgb(0x1F, 0x23, 0x28);
                Color accentColor = themeService?.CurrentAccentColor ?? Color.FromRgb(0x00, 0x78, 0xD4);
                Color accentTop = Color.FromArgb(0xE0, accentColor.R, accentColor.G, accentColor.B);

                var barBrush = new SolidColorBrush(barColor);
                barBrush.Freeze();
                var topChevronBrush = new SolidColorBrush(accentTop);
                topChevronBrush.Freeze();
                var bottomChevronBrush = new SolidColorBrush(accentColor);
                bottomChevronBrush.Freeze();

                var visual = new DrawingVisual();
                using (DrawingContext dc = visual.RenderOpen())
                {
                    dc.PushTransform(new ScaleTransform(cx / 32.0, cy / 32.0));
                    dc.DrawRoundedRectangle(barBrush, null, new Rect(4, 2, 6, 28), 2, 2);
                    dc.DrawGeometry(topChevronBrush, null, Geometry.Parse("M12,2 H20 L28,8 L20,14 H12 L20,8 Z"));
                    dc.DrawGeometry(bottomChevronBrush, null, Geometry.Parse("M12,18 H20 L28,24 L20,30 H12 L20,24 Z"));
                    dc.Pop();
                }

                var rtb = new RenderTargetBitmap(cx, cy, 96, 96, PixelFormats.Pbgra32);
                rtb.Render(visual);

                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(rtb));
                using var ms = new MemoryStream();
                encoder.Save(ms);
                byte[] pngBytes = ms.ToArray();

                IntPtr hIcon = TrayIconNative.CreateIconFromResourceEx(
                    pngBytes,
                    (uint)pngBytes.Length,
                    fIcon: true,
                    dwVer: 0x00030000,
                    cxDesired: cx,
                    cyDesired: cy,
                    flags: TrayIconNative.LrDefaultColor);

                if (hIcon != IntPtr.Zero)
                {
                    return (hIcon, true);
                }
            }
            catch
            {
                // Fall back to embedded .ico resource if vector rendering fails
            }

            return (IntPtr.Zero, false);
        }

        private static bool IsWindowsTaskbarDark(bool fallbackIsDark)
        {
            try
            {
                using RegistryKey? key = Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
                object? value = key?.GetValue("SystemUsesLightTheme");
                if (value is int lightTheme)
                {
                    return lightTheme == 0;
                }
            }
            catch
            {
                // Ignore registry read failures
            }

            return fallbackIsDark;
        }

        private static (IntPtr Handle, bool OwnsHandle) LoadIconFromResource(int cx, int cy)
        {
            try
            {
                // Prefer native LoadImageW with explicit SM_CXSMICON / SM_CYSMICON so Windows picks
                // the exact 16x16 / 20x20 / 24x24 layer embedded in the executable's ApplicationIcon.
                IntPtr hModule = TrayIconNative.GetModuleHandleW(null);
                if (hModule != IntPtr.Zero)
                {
                    IntPtr loaded = TrayIconNative.LoadImageW(
                        hModule,
                        TrayIconNative.IdiApplication,
                        TrayIconNative.ImageIcon,
                        cx,
                        cy,
                        TrayIconNative.LrDefaultColor);
                    if (loaded != IntPtr.Zero)
                    {
                        return (loaded, true);
                    }
                }

                var resourceStream = Application.GetResourceStream(
                    new Uri("pack://application:,,,/Bitshift;component/Assets/bitshift.ico"));
                if (resourceStream?.Stream != null)
                {
                    using var stream = resourceStream.Stream;
                    using var ms = new MemoryStream();
                    stream.CopyTo(ms);
                    IntPtr created = CreateIconFromIcoBytes(ms.ToArray(), cx);
                    if (created != IntPtr.Zero)
                    {
                        return (created, true);
                    }
                }
            }
            catch
            {
                // Fallback safely if native or resource stream load fails
            }

            return (TrayIconNative.LoadIconW(IntPtr.Zero, TrayIconNative.IdiApplication), false);
        }

        private static IntPtr CreateIconFromIcoBytes(byte[] icoBytes, int targetSize)
        {
            if (icoBytes.Length < 6) return IntPtr.Zero;

            ushort type = BitConverter.ToUInt16(icoBytes, 2);
            ushort count = BitConverter.ToUInt16(icoBytes, 4);
            if (type != 1 || count == 0 || icoBytes.Length < 6 + count * 16) return IntPtr.Zero;

            int bestIndex = -1;
            int bestDelta = int.MaxValue;
            int largestSize = -1;
            int largestIndex = 0;

            for (int i = 0; i < count; i++)
            {
                int entryOffset = 6 + i * 16;
                int w = icoBytes[entryOffset];
                if (w == 0) w = 256;

                if (w > largestSize)
                {
                    largestSize = w;
                    largestIndex = i;
                }

                if (w >= targetSize)
                {
                    int delta = w - targetSize;
                    if (delta < bestDelta)
                    {
                        bestDelta = delta;
                        bestIndex = i;
                    }
                }
            }

            int chosenIndex = bestIndex >= 0 ? bestIndex : largestIndex;
            int chosenOffset = 6 + chosenIndex * 16;
            uint bytesInRes = BitConverter.ToUInt32(icoBytes, chosenOffset + 8);
            uint imageOffset = BitConverter.ToUInt32(icoBytes, chosenOffset + 12);

            if (bytesInRes == 0 || imageOffset + bytesInRes > (uint)icoBytes.Length)
            {
                return IntPtr.Zero;
            }

            byte[] imageBytes = new byte[bytesInRes];
            Buffer.BlockCopy(icoBytes, (int)imageOffset, imageBytes, 0, (int)bytesInRes);

            return TrayIconNative.CreateIconFromResourceEx(
                imageBytes,
                bytesInRes,
                fIcon: true,
                dwVer: 0x00030000,
                cxDesired: targetSize,
                cyDesired: targetSize,
                flags: TrayIconNative.LrDefaultColor);
        }
    }
}
