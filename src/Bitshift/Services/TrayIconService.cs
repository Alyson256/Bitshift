using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Media;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services
{
    /// <summary>
    /// Native Win32 system tray service powered by Shell_NotifyIconW and HwndSource,
    /// with zero dependency on System.Windows.Forms or System.Drawing.
    /// </summary>
    public sealed class TrayIconService : ITrayIconService
    {
        private const uint TrayIconId = 1;
        private const int WmNull = 0x0000;
        private const int WmActivate = 0x0006;
        private const int WaInactive = 0;
        private const int WmSettingChange = 0x001A;
        private const int WmContextMenu = 0x007B;
        private const int WmLButtonUp = 0x0202;
        private const int WmLButtonDblClk = 0x0203;
        private const int WmRButtonUp = 0x0205;
        private const int WmDpiChanged = 0x02E0;
        private const int WmTrayIcon = 0x8001; // WM_APP + 1
        private const int NinSelect = 0x0400;
        private const int NinKeySelect = 0x0401;

        private const uint NimAdd = 0x00000000;
        private const uint NimModify = 0x00000001;
        private const uint NimDelete = 0x00000002;
        private const uint NimSetVersion = 0x00000004;
        private const uint NotifyIconVersion4 = 4;

        private const uint NifMessage = 0x00000001;
        private const uint NifIcon = 0x00000002;
        private const uint NifTip = 0x00000004;
        private const uint NifInfo = 0x00000010;
        private const uint NifShowTip = 0x00000080;

        private const uint NiifInfo = 0x00000001;
        private const uint NiifError = 0x00000003;

        private const int WsExToolWindow = 0x00000080;
        private const int SmCxSmIcon = 49;
        private const uint LrDefaultColor = 0x00000000;
        private const uint SwpNoZOrder = 0x0004;
        private const uint SwpNoActivate = 0x0010;
        private const uint SwpNoSize = 0x0001;
        private const uint MonitorDefaultToNearest = 2;
        private const int MdtEffectiveDpi = 0;
        private static readonly IntPtr IdiApplication = new(32512);

        private readonly ILocalizationService _localizationService;
        private readonly IWindowsThemeService? _themeService;
        private readonly object _syncLock = new();

        private HwndSource? _hwndSource;
        private IntPtr _hwnd;
        private IntPtr _hIcon;
        private bool _ownsIcon;
        private int _loadedIconSize;
        private uint _taskbarCreatedMessage;
        private bool _usingVersion4;
        private bool _iconAdded;
        private bool _isVisible;
        private int _disposedFlag;

        private ContextMenu? _contextMenu;
        private MenuItem? _openItem;
        private MenuItem? _cleanRamItem;
        private MenuItem? _exitItem;
        private Separator? _separatorItem;

        private Action? _onOpenRequested;
        private Func<Task>? _onCleanRamRequested;
        private Action? _onExitRequested;
        private bool _isCleaningRam;

        public bool IsVisible => _isVisible;

        public TrayIconService(
            ILocalizationService localizationService,
            IWindowsThemeService? themeService = null)
        {
            _localizationService = localizationService;
            _themeService = themeService;
            _localizationService.LanguageChanged += OnLanguageChanged;
            if (_themeService != null)
            {
                _themeService.ThemeChanged += OnThemeChanged;
            }
        }

        public void Initialize(Action onOpenRequested, Func<Task> onCleanRamRequested, Action onExitRequested)
        {
            if (_hwndSource != null || Volatile.Read(ref _disposedFlag) != 0) return;

            _onOpenRequested = onOpenRequested;
            _onCleanRamRequested = onCleanRamRequested;
            _onExitRequested = onExitRequested;

            var parameters = new HwndSourceParameters("BitshiftTraySink")
            {
                Width = 0,
                Height = 0,
                PositionX = 0,
                PositionY = 0,
                WindowStyle = 0,
                ExtendedWindowStyle = WsExToolWindow,
                ParentWindow = IntPtr.Zero
            };

            _hwndSource = new HwndSource(parameters);
            _hwnd = _hwndSource.Handle;
            _hwndSource.AddHook(WndProc);

            _taskbarCreatedMessage = RegisterWindowMessageW("TaskbarCreated");

            BuildContextMenu();
            ReloadIconForDpi(GetWindowDpi(_hwnd));
            RefreshLocalizedLabels();
            ApplyThemeToContextMenu();
        }

        public void SetVisible(bool visible)
        {
            if (Volatile.Read(ref _disposedFlag) != 0 || _hwnd == IntPtr.Zero) return;

            lock (_syncLock)
            {
                if (visible)
                {
                    _isVisible = true;
                    EnsureTrayIconAddedLocked();
                }
                else
                {
                    _isVisible = false;
                    RemoveTrayIconLocked();
                }
            }
        }

        public void ShowNotification(string title, string message, bool isError = false)
        {
            if (Volatile.Read(ref _disposedFlag) != 0 || _hwnd == IntPtr.Zero) return;

            lock (_syncLock)
            {
                if (!_isVisible || !_iconAdded) return;

                var nid = CreateBaseNotifyIconData();
                nid.uFlags = NifInfo | NifShowTip;
                nid.szInfoTitle = Truncate(title, 63);
                nid.szInfo = Truncate(message, 255);
                nid.dwInfoFlags = isError ? NiifError : NiifInfo;

                Shell_NotifyIconW(NimModify, ref nid);
            }
        }

        private void BuildContextMenu()
        {
            var menu = new ContextMenu
            {
                StaysOpen = false,
                Placement = PlacementMode.AbsolutePoint,
                HasDropShadow = false
            };
            menu.Opened += (_, _) =>
            {
                if (menu.Parent is Popup popup)
                {
                    popup.PopupAnimation = PopupAnimation.None;
                    popup.AllowsTransparency = false;
                }
            };
            menu.Closed += (_, _) => menu.PlacementTarget = null;
            _contextMenu = menu;

            _openItem = new MenuItem { FontWeight = FontWeights.SemiBold };
            _openItem.Click += (_, _) => DispatchToUi(() => _onOpenRequested?.Invoke());

            _cleanRamItem = new MenuItem();
            _cleanRamItem.Click += async (_, _) => await HandleCleanRamClickAsync();

            _separatorItem = new Separator();

            _exitItem = new MenuItem();
            _exitItem.Click += (_, _) => DispatchToUi(() => _onExitRequested?.Invoke());

            _contextMenu.Items.Add(_openItem);
            _contextMenu.Items.Add(_cleanRamItem);
            _contextMenu.Items.Add(_separatorItem);
            _contextMenu.Items.Add(_exitItem);
        }

        private void OnLanguageChanged()
        {
            DispatchToUi(RefreshLocalizedLabels);
        }

        private void OnThemeChanged()
        {
            DispatchToUi(ApplyThemeToContextMenu);
        }

        private void RefreshLocalizedLabels()
        {
            if (Volatile.Read(ref _disposedFlag) != 0) return;

            if (_openItem != null) _openItem.Header = _localizationService.Get("trayOpen");
            if (_cleanRamItem != null) _cleanRamItem.Header = _localizationService.Get("trayCleanRam");
            if (_exitItem != null) _exitItem.Header = _localizationService.Get("trayExit");

            lock (_syncLock)
            {
                if (_iconAdded && _hwnd != IntPtr.Zero)
                {
                    var nid = CreateBaseNotifyIconData();
                    nid.uFlags = NifTip | NifShowTip;
                    nid.szTip = Truncate(_localizationService.Get("trayTooltip"), 127);
                    Shell_NotifyIconW(NimModify, ref nid);
                }
            }
        }

        private void ApplyThemeToContextMenu()
        {
            if (_contextMenu == null || Volatile.Read(ref _disposedFlag) != 0) return;

            bool isDark = _themeService?.IsDarkMode ?? true;

            Brush bg = ResolveThemeBrush("SurfaceElevatedBrush", isDark ? Color.FromRgb(0x0F, 0x0F, 0x15) : Color.FromRgb(0xF8, 0xFA, 0xFC));
            Brush border = ResolveThemeBrush("CardBorderBrush", isDark ? Color.FromRgb(0x5F, 0x5F, 0x6B) : Color.FromRgb(0x82, 0x82, 0x8D));
            Brush fgPrimary = ResolveThemeBrush("ForegroundBrush", isDark ? Color.FromRgb(0xFA, 0xFA, 0xFA) : Color.FromRgb(0x09, 0x09, 0x0B));
            Brush fgSecondary = ResolveThemeBrush("TextSecondaryBrush", isDark ? Color.FromRgb(0xD4, 0xD4, 0xD8) : Color.FromRgb(0x27, 0x27, 0x2A));
            Brush fgDanger = ResolveThemeBrush("StatusDangerBrush", isDark ? Color.FromRgb(0xFB, 0x71, 0x85) : Color.FromRgb(0xBE, 0x12, 0x3C));
            Brush sepBrush = ResolveThemeBrush("DividerBrush", isDark ? Color.FromRgb(0x3E, 0x3E, 0x4A) : Color.FromRgb(0xA1, 0xA1, 0xAA));

            _contextMenu.Background = bg;
            _contextMenu.BorderBrush = border;
            _contextMenu.BorderThickness = new Thickness(1);
            _contextMenu.Padding = new Thickness(4);

            if (_openItem != null) _openItem.Foreground = fgPrimary;
            if (_cleanRamItem != null) _cleanRamItem.Foreground = fgSecondary;
            if (_exitItem != null) _exitItem.Foreground = fgDanger;
            if (_separatorItem != null) _separatorItem.Background = sepBrush;
        }

        private static Brush ResolveThemeBrush(string key, Color fallbackColor)
        {
            if (Application.Current?.TryFindResource(key) is Brush resourceBrush)
            {
                return resourceBrush;
            }

            var fallback = new SolidColorBrush(fallbackColor);
            fallback.Freeze();
            return fallback;
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (Volatile.Read(ref _disposedFlag) != 0) return IntPtr.Zero;

            if (_taskbarCreatedMessage != 0 && (uint)msg == _taskbarCreatedMessage)
            {
                lock (_syncLock)
                {
                    _iconAdded = false;
                    if (_isVisible)
                    {
                        EnsureTrayIconAddedLocked();
                    }
                }
                handled = true;
                return IntPtr.Zero;
            }

            if (msg == WmDpiChanged)
            {
                uint newDpi = (uint)(wParam.ToInt64() & 0xFFFF);
                if (newDpi > 0)
                {
                    UpdateIconForDpi(newDpi);
                }
                return IntPtr.Zero;
            }

            if (msg == WmSettingChange)
            {
                ApplyThemeToContextMenu();
                return IntPtr.Zero;
            }

            if (msg == WmActivate && (wParam.ToInt64() & 0xFFFF) == WaInactive)
            {
                if (_contextMenu != null && _contextMenu.IsOpen)
                {
                    _contextMenu.IsOpen = false;
                }
                return IntPtr.Zero;
            }

            if (msg == WmTrayIcon)
            {
                int notifyEvent = unchecked((int)(lParam.ToInt64() & 0xFFFF));
                switch (notifyEvent)
                {
                    case WmLButtonUp:
                    case WmLButtonDblClk:
                    case NinSelect:
                    case NinKeySelect:
                        if (_contextMenu != null && _contextMenu.IsOpen)
                        {
                            _contextMenu.IsOpen = false;
                        }
                        DispatchToUi(() => _onOpenRequested?.Invoke());
                        handled = true;
                        break;

                    case WmContextMenu:
                        ShowContextMenuAtCursor(wParam);
                        handled = true;
                        break;

                    case WmRButtonUp:
                        if (!_usingVersion4)
                        {
                            ShowContextMenuAtCursor(IntPtr.Zero);
                            handled = true;
                        }
                        break;
                }
            }

            return IntPtr.Zero;
        }

        private void ShowContextMenuAtCursor(IntPtr wParamAnchor)
        {
            if (_contextMenu == null || _hwnd == IntPtr.Zero || Volatile.Read(ref _disposedFlag) != 0) return;

            int px;
            int py;
            if (wParamAnchor != IntPtr.Zero)
            {
                long raw = wParamAnchor.ToInt64();
                px = unchecked((short)(raw & 0xFFFF));
                py = unchecked((short)((raw >> 16) & 0xFFFF));
            }
            else if (GetCursorPos(out var pt))
            {
                px = pt.X;
                py = pt.Y;
            }
            else
            {
                return;
            }

            // Move the zero-size sink window onto the target monitor so WPF popup DPI matches that monitor.
            SetWindowPos(_hwnd, IntPtr.Zero, px, py, 0, 0, SwpNoSize | SwpNoZOrder | SwpNoActivate);

            uint monitorDpi = GetDpiForPoint(px, py);
            double scale = monitorDpi / 96.0;
            double dipX = px / scale;
            double dipY = py / scale;

            ApplyThemeToContextMenu();
            RefreshLocalizedLabels();

            // Win32 tray menu requirement: bring sink window to foreground before opening,
            // and post WM_NULL so the menu dismisses reliably when clicking outside.
            SetForegroundWindow(_hwnd);

            _contextMenu.HorizontalOffset = dipX;
            _contextMenu.VerticalOffset = dipY;
            _contextMenu.IsOpen = true;

            PostMessageW(_hwnd, WmNull, IntPtr.Zero, IntPtr.Zero);
        }

        private void EnsureTrayIconAddedLocked()
        {
            if (_iconAdded || _hwnd == IntPtr.Zero) return;

            var nid = CreateBaseNotifyIconData();
            nid.uFlags = NifMessage | NifIcon | NifTip | NifShowTip;
            nid.uCallbackMessage = WmTrayIcon;
            nid.hIcon = _hIcon;
            nid.szTip = Truncate(_localizationService.Get("trayTooltip"), 127);

            if (Shell_NotifyIconW(NimAdd, ref nid))
            {
                _iconAdded = true;

                var versionData = CreateBaseNotifyIconData();
                versionData.uTimeoutOrVersion = NotifyIconVersion4;
                _usingVersion4 = Shell_NotifyIconW(NimSetVersion, ref versionData);
            }
        }

        private void RemoveTrayIconLocked()
        {
            if (!_iconAdded || _hwnd == IntPtr.Zero) return;

            var nid = CreateBaseNotifyIconData();
            Shell_NotifyIconW(NimDelete, ref nid);
            _iconAdded = false;
        }

        private NOTIFYICONDATAW CreateBaseNotifyIconData()
        {
            return new NOTIFYICONDATAW
            {
                cbSize = (uint)Marshal.SizeOf<NOTIFYICONDATAW>(),
                hWnd = _hwnd,
                uID = TrayIconId,
                szTip = string.Empty,
                szInfo = string.Empty,
                szInfoTitle = string.Empty
            };
        }

        private void UpdateIconForDpi(uint dpi)
        {
            lock (_syncLock)
            {
                int targetSize = GetSmallIconSizeForDpi(dpi);
                if (targetSize == _loadedIconSize && _hIcon != IntPtr.Zero) return;

                ReloadIconForDpi(dpi);

                if (_iconAdded && _hwnd != IntPtr.Zero)
                {
                    var nid = CreateBaseNotifyIconData();
                    nid.uFlags = NifIcon;
                    nid.hIcon = _hIcon;
                    Shell_NotifyIconW(NimModify, ref nid);
                }
            }
        }

        private void ReloadIconForDpi(uint dpi)
        {
            int targetSize = GetSmallIconSizeForDpi(dpi);
            (IntPtr newIcon, bool ownsNewIcon) = LoadIconFromResource(targetSize);

            if (_ownsIcon && _hIcon != IntPtr.Zero)
            {
                DestroyIcon(_hIcon);
            }

            _hIcon = newIcon;
            _ownsIcon = ownsNewIcon;
            _loadedIconSize = targetSize;
        }

        private static (IntPtr Handle, bool OwnsHandle) LoadIconFromResource(int targetSize)
        {
            try
            {
                var resourceStream = Application.GetResourceStream(
                    new Uri("pack://application:,,,/Bitshift;component/Assets/bitshift.ico"));
                if (resourceStream?.Stream != null)
                {
                    using var stream = resourceStream.Stream;
                    using var ms = new MemoryStream();
                    stream.CopyTo(ms);
                    byte[] icoBytes = ms.ToArray();

                    IntPtr created = CreateIconFromIcoBytes(icoBytes, targetSize);
                    if (created != IntPtr.Zero)
                    {
                        return (created, true);
                    }
                }
            }
            catch
            {
                // Fallback safely if resource stream fails
            }

            return (LoadIconW(IntPtr.Zero, IdiApplication), false);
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

            return CreateIconFromResourceEx(
                imageBytes,
                bytesInRes,
                fIcon: true,
                dwVer: 0x00030000,
                cxDesired: targetSize,
                cyDesired: targetSize,
                flags: LrDefaultColor);
        }

        private async Task HandleCleanRamClickAsync()
        {
            if (_isCleaningRam || _onCleanRamRequested == null) return;
            _isCleaningRam = true;

            try
            {
                await _onCleanRamRequested();
            }
            finally
            {
                _isCleaningRam = false;
            }
        }

        private static void DispatchToUi(Action action)
        {
            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher == null || dispatcher.HasShutdownStarted || dispatcher.HasShutdownFinished)
            {
                return;
            }

            if (dispatcher.CheckAccess())
            {
                action();
            }
            else
            {
                dispatcher.BeginInvoke(action);
            }
        }

        private static uint GetWindowDpi(IntPtr hwnd)
        {
            try
            {
                if (hwnd != IntPtr.Zero)
                {
                    uint dpi = GetDpiForWindow(hwnd);
                    if (dpi > 0) return dpi;
                }
                uint sysDpi = GetDpiForSystem();
                return sysDpi > 0 ? sysDpi : 96;
            }
            catch
            {
                return 96;
            }
        }

        private static uint GetDpiForPoint(int x, int y)
        {
            try
            {
                IntPtr monitor = MonitorFromPoint(new POINT { X = x, Y = y }, MonitorDefaultToNearest);
                if (monitor != IntPtr.Zero && GetDpiForMonitor(monitor, MdtEffectiveDpi, out uint dpiX, out _) == 0 && dpiX > 0)
                {
                    return dpiX;
                }
            }
            catch
            {
                // Fallback on older systems
            }

            return GetWindowDpi(IntPtr.Zero);
        }

        private static int GetSmallIconSizeForDpi(uint dpi)
        {
            try
            {
                int size = GetSystemMetricsForDpi(SmCxSmIcon, dpi);
                if (size > 0) return size;
            }
            catch
            {
                // Fallback if GetSystemMetricsForDpi unavailable
            }

            int fallback = GetSystemMetrics(SmCxSmIcon);
            return fallback > 0 ? fallback : 16;
        }

        private static string Truncate(string? value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= maxLength ? value : value[..maxLength];
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposedFlag, 1) != 0) return;

            _localizationService.LanguageChanged -= OnLanguageChanged;
            if (_themeService != null)
            {
                _themeService.ThemeChanged -= OnThemeChanged;
            }

            HwndSource? sourceToDispose;
            lock (_syncLock)
            {
                _isVisible = false;
                RemoveTrayIconLocked();

                if (_ownsIcon && _hIcon != IntPtr.Zero)
                {
                    DestroyIcon(_hIcon);
                    _hIcon = IntPtr.Zero;
                    _ownsIcon = false;
                }

                sourceToDispose = _hwndSource;
                _hwndSource = null;
                _hwnd = IntPtr.Zero;
            }

            if (_contextMenu != null)
            {
                var menu = _contextMenu;
                _contextMenu = null;
                _openItem = null;
                _cleanRamItem = null;
                _exitItem = null;
                _separatorItem = null;

                var dispatcher = menu.Dispatcher;
                if (dispatcher.CheckAccess())
                {
                    menu.IsOpen = false;
                }
                else if (!dispatcher.HasShutdownStarted && !dispatcher.HasShutdownFinished)
                {
                    dispatcher.BeginInvoke(() => menu.IsOpen = false);
                }
            }

            if (sourceToDispose != null)
            {
                var dispatcher = sourceToDispose.Dispatcher;
                if (dispatcher.CheckAccess())
                {
                    sourceToDispose.RemoveHook(WndProc);
                    sourceToDispose.Dispose();
                }
                else if (!dispatcher.HasShutdownStarted && !dispatcher.HasShutdownFinished)
                {
                    dispatcher.BeginInvoke(() =>
                    {
                        sourceToDispose.RemoveHook(WndProc);
                        sourceToDispose.Dispose();
                    });
                }
            }

            GC.SuppressFinalize(this);
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct NOTIFYICONDATAW
        {
            public uint cbSize;
            public IntPtr hWnd;
            public uint uID;
            public uint uFlags;
            public uint uCallbackMessage;
            public IntPtr hIcon;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string szTip;
            public uint dwState;
            public uint dwStateMask;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
            public string szInfo;
            public uint uTimeoutOrVersion;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
            public string szInfoTitle;
            public uint dwInfoFlags;
            public Guid guidItem;
            public IntPtr hBalloonIcon;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool Shell_NotifyIconW(uint dwMessage, ref NOTIFYICONDATAW lpData);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern uint RegisterWindowMessageW(string lpString);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool PostMessageW(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr CreateIconFromResourceEx(
            byte[] pbIconBits,
            uint cbIconBits,
            [MarshalAs(UnmanagedType.Bool)] bool fIcon,
            uint dwVer,
            int cxDesired,
            int cyDesired,
            uint flags);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr LoadIconW(IntPtr hInstance, IntPtr lpIconName);

        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr hwnd);

        [DllImport("user32.dll")]
        private static extern uint GetDpiForSystem();

        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int nIndex);

        [DllImport("user32.dll")]
        private static extern int GetSystemMetricsForDpi(int nIndex, uint dpi);

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromPoint(POINT pt, uint dwFlags);

        [DllImport("shcore.dll")]
        private static extern int GetDpiForMonitor(IntPtr hmonitor, int dpiType, out uint dpiX, out uint dpiY);
    }
}
