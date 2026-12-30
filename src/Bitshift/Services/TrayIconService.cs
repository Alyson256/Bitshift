using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using Bitshift.Services.Abstractions;
using Bitshift.Services.Tray;

namespace Bitshift.Services
{
    /// <summary>
    /// Native Win32 system tray service powered by Shell_NotifyIconW and HwndSource,
    /// with zero dependency on System.Windows.Forms or System.Drawing.
    /// </summary>
    public sealed class TrayIconService : ITrayIconService
    {
        private const uint CmdOpen = 1001;
        private const uint CmdCleanRam = 1002;
        private const uint CmdExit = 1003;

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
                ExtendedWindowStyle = TrayIconNative.WsExToolWindow,
                ParentWindow = IntPtr.Zero
            };

            _hwndSource = new HwndSource(parameters);
            _hwnd = _hwndSource.Handle;
            _hwndSource.AddHook(WndProc);

            _taskbarCreatedMessage = TrayIconNative.RegisterWindowMessageW("TaskbarCreated");

            ReloadIconForDpi(TrayIconRenderer.GetWindowDpi(_hwnd));
            RefreshLocalizedLabels();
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
                nid.uFlags = TrayIconNative.NifInfo | TrayIconNative.NifShowTip;
                nid.szInfoTitle = Truncate(title, 63);
                nid.szInfo = Truncate(message, 255);
                nid.dwInfoFlags = isError ? TrayIconNative.NiifError : TrayIconNative.NiifInfo;

                TrayIconNative.Shell_NotifyIconW(TrayIconNative.NimModify, ref nid);
            }
        }

        private void OnLanguageChanged() => DispatchToUi(RefreshLocalizedLabels);

        private void OnThemeChanged()
        {
            DispatchToUi(() =>
            {
                if (_hwnd != IntPtr.Zero && Volatile.Read(ref _disposedFlag) == 0)
                {
                    UpdateIconForDpi(TrayIconRenderer.GetWindowDpi(_hwnd), forceReload: true);
                }
            });
        }

        private void RefreshLocalizedLabels()
        {
            if (Volatile.Read(ref _disposedFlag) != 0) return;

            lock (_syncLock)
            {
                if (_iconAdded && _hwnd != IntPtr.Zero)
                {
                    var nid = CreateBaseNotifyIconData();
                    nid.uFlags = TrayIconNative.NifTip | TrayIconNative.NifShowTip;
                    nid.szTip = Truncate(_localizationService.Get("trayTooltip"), 127);
                    TrayIconNative.Shell_NotifyIconW(TrayIconNative.NimModify, ref nid);
                }
            }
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

            if (msg == TrayIconNative.WmDpiChanged)
            {
                uint newDpi = (uint)(wParam.ToInt64() & 0xFFFF);
                if (newDpi > 0)
                {
                    UpdateIconForDpi(newDpi);
                }
                return IntPtr.Zero;
            }

            if (msg == TrayIconNative.WmSettingChange)
            {
                if (_hwnd != IntPtr.Zero && lParam != IntPtr.Zero)
                {
                    string? area = Marshal.PtrToStringUni(lParam);
                    if (string.Equals(area, "ImmersiveColorSet", StringComparison.OrdinalIgnoreCase))
                    {
                        UpdateIconForDpi(TrayIconRenderer.GetWindowDpi(_hwnd), forceReload: true);
                    }
                }
                return IntPtr.Zero;
            }

            if (msg == TrayIconNative.WmActivate)
            {
                return IntPtr.Zero;
            }

            if (msg == TrayIconNative.WmTrayIcon)
            {
                int notifyEvent = unchecked((int)(lParam.ToInt64() & 0xFFFF));
                switch (notifyEvent)
                {
                    case TrayIconNative.WmLButtonUp:
                    case TrayIconNative.WmLButtonDblClk:
                    case TrayIconNative.NinSelect:
                    case TrayIconNative.NinKeySelect:
                        DispatchToUi(() => _onOpenRequested?.Invoke());
                        handled = true;
                        break;

                    case TrayIconNative.WmContextMenu:
                        ShowContextMenuAtCursor(wParam);
                        handled = true;
                        break;

                    case TrayIconNative.WmRButtonUp:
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
            if (_hwnd == IntPtr.Zero || Volatile.Read(ref _disposedFlag) != 0) return;

            int px;
            int py;
            if (wParamAnchor != IntPtr.Zero)
            {
                long raw = wParamAnchor.ToInt64();
                px = unchecked((short)(raw & 0xFFFF));
                py = unchecked((short)((raw >> 16) & 0xFFFF));
            }
            else if (TrayIconNative.GetCursorPos(out var pt))
            {
                px = pt.X;
                py = pt.Y;
            }
            else
            {
                return;
            }

            IntPtr hMenu = TrayIconNative.CreatePopupMenu();
            if (hMenu == IntPtr.Zero) return;

            uint selectedCmd = 0;
            try
            {
                TrayIconNative.AppendMenuW(hMenu, TrayIconNative.MfString, new UIntPtr(CmdOpen), _localizationService.Get("trayOpen"));
                TrayIconNative.AppendMenuW(
                    hMenu,
                    _isCleaningRam ? TrayIconNative.MfString | TrayIconNative.MfGrayed : TrayIconNative.MfString,
                    new UIntPtr(CmdCleanRam),
                    _localizationService.Get("trayCleanRam"));
                TrayIconNative.AppendMenuW(hMenu, TrayIconNative.MfSeparator, UIntPtr.Zero, null);
                TrayIconNative.AppendMenuW(hMenu, TrayIconNative.MfString, new UIntPtr(CmdExit), _localizationService.Get("trayExit"));
                TrayIconNative.SetMenuDefaultItem(hMenu, 0, true);

                // Win32 requirement: foreground window + WM_NULL so menu dismisses cleanly on outside click
                TrayIconNative.SetForegroundWindow(_hwnd);
                selectedCmd = TrayIconNative.TrackPopupMenuEx(
                    hMenu,
                    TrayIconNative.TpmLeftAlign | TrayIconNative.TpmBottomAlign | TrayIconNative.TpmRightButton | TrayIconNative.TpmReturnCmd,
                    px,
                    py,
                    _hwnd,
                    IntPtr.Zero);
                TrayIconNative.PostMessageW(_hwnd, TrayIconNative.WmNull, IntPtr.Zero, IntPtr.Zero);
            }
            finally
            {
                TrayIconNative.DestroyMenu(hMenu);
            }

            switch (selectedCmd)
            {
                case CmdOpen:
                    DispatchToUi(() => _onOpenRequested?.Invoke());
                    break;
                case CmdCleanRam:
                    DispatchToUi(async () => await HandleCleanRamClickAsync());
                    break;
                case CmdExit:
                    DispatchToUi(() => _onExitRequested?.Invoke());
                    break;
            }
        }

        private void EnsureTrayIconAddedLocked()
        {
            if (_iconAdded || _hwnd == IntPtr.Zero) return;

            var nid = CreateBaseNotifyIconData();
            nid.uFlags = TrayIconNative.NifMessage | TrayIconNative.NifIcon | TrayIconNative.NifTip | TrayIconNative.NifShowTip;
            nid.uCallbackMessage = TrayIconNative.WmTrayIcon;
            nid.hIcon = _hIcon;
            nid.szTip = Truncate(_localizationService.Get("trayTooltip"), 127);

            if (TrayIconNative.Shell_NotifyIconW(TrayIconNative.NimAdd, ref nid))
            {
                _iconAdded = true;

                var versionData = CreateBaseNotifyIconData();
                versionData.uTimeoutOrVersion = TrayIconNative.NotifyIconVersion4;
                _usingVersion4 = TrayIconNative.Shell_NotifyIconW(TrayIconNative.NimSetVersion, ref versionData);
            }
        }

        private void RemoveTrayIconLocked()
        {
            if (!_iconAdded || _hwnd == IntPtr.Zero) return;

            var nid = CreateBaseNotifyIconData();
            TrayIconNative.Shell_NotifyIconW(TrayIconNative.NimDelete, ref nid);
            _iconAdded = false;
        }

        private TrayIconNative.NOTIFYICONDATAW CreateBaseNotifyIconData()
        {
            return new TrayIconNative.NOTIFYICONDATAW
            {
                cbSize = (uint)Marshal.SizeOf<TrayIconNative.NOTIFYICONDATAW>(),
                hWnd = _hwnd,
                uID = TrayIconNative.TrayIconId,
                szTip = string.Empty,
                szInfo = string.Empty,
                szInfoTitle = string.Empty
            };
        }

        private void UpdateIconForDpi(uint dpi, bool forceReload = false)
        {
            lock (_syncLock)
            {
                int targetSize = TrayIconRenderer.GetSmallIconDimensionsForDpi(dpi).Width;
                if (!forceReload && targetSize == _loadedIconSize && _hIcon != IntPtr.Zero) return;

                ReloadIconForDpi(dpi);

                if (_iconAdded && _hwnd != IntPtr.Zero)
                {
                    var nid = CreateBaseNotifyIconData();
                    nid.uFlags = TrayIconNative.NifIcon | TrayIconNative.NifShowTip;
                    nid.hIcon = _hIcon;
                    TrayIconNative.Shell_NotifyIconW(TrayIconNative.NimModify, ref nid);
                }
            }
        }

        private void ReloadIconForDpi(uint dpi)
        {
            (IntPtr newIcon, bool ownsNewIcon, int size) = TrayIconRenderer.LoadIconForDpi(dpi, _themeService);

            if (_ownsIcon && _hIcon != IntPtr.Zero)
            {
                TrayIconNative.DestroyIcon(_hIcon);
            }

            _hIcon = newIcon;
            _ownsIcon = ownsNewIcon;
            _loadedIconSize = size;
        }

        private async Task HandleCleanRamClickAsync()
        {
            if (_isCleaningRam || _onCleanRamRequested == null) return;
            _isCleaningRam = true;

            try
            {
                await _onCleanRamRequested();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[TrayIconService] RAM cleanup error: {ex.Message}");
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
                    TrayIconNative.DestroyIcon(_hIcon);
                    _hIcon = IntPtr.Zero;
                    _ownsIcon = false;
                }

                sourceToDispose = _hwndSource;
                _hwndSource = null;
                _hwnd = IntPtr.Zero;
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
    }
}
