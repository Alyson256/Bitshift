using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Bitshift.Services.Native;

namespace Bitshift.Services.Optimization
{
    internal interface IRecycleBinService
    {
        bool TryMoveToRecycleBin(string filePath);
        long QuerySizeBytes();
        (long FreedBytes, int DeletedItems) EmptySafe();
    }

    [SupportedOSPlatform("windows")]
    internal sealed class RecycleBinService : IRecycleBinService
    {
        public bool TryMoveToRecycleBin(string filePath)
        {
            var op = new SHFILEOPSTRUCTW
            {
                hwnd = IntPtr.Zero,
                wFunc = NativeMethods.FoDelete,
                pFrom = filePath + "\0\0",
                fFlags = (ushort)(NativeMethods.FofAllowUndo |
                                  NativeMethods.FofNoConfirmation |
                                  NativeMethods.FofNoErrorUi |
                                  NativeMethods.FofSilent)
            };

            return NativeMethods.SHFileOperationW(ref op) == 0 && !op.fAnyOperationsAborted;
        }

        public long QuerySizeBytes()
        {
            try
            {
                var info = new SHQUERYRBINFO { cbSize = (uint)Marshal.SizeOf<SHQUERYRBINFO>() };
                int hr = NativeMethods.SHQueryRecycleBinW(null, ref info);
                return hr == 0 && info.i64Size > 0 ? info.i64Size : 0L;
            }
            catch
            {
                return 0L;
            }
        }

        public (long FreedBytes, int DeletedItems) EmptySafe()
        {
            try
            {
                var info = new SHQUERYRBINFO { cbSize = (uint)Marshal.SizeOf<SHQUERYRBINFO>() };
                long sizeBefore = 0;
                int itemsBefore = 0;
                if (NativeMethods.SHQueryRecycleBinW(null, ref info) == 0)
                {
                    sizeBefore = Math.Max(0, info.i64Size);
                    itemsBefore = (int)Math.Clamp(info.i64NumItems, 0, int.MaxValue);
                }

                if (itemsBefore == 0 && sizeBefore == 0)
                {
                    return (0, 0);
                }

                int hr = NativeMethods.SHEmptyRecycleBinW(
                    IntPtr.Zero,
                    null,
                    NativeMethods.SherbNoConfirmation | NativeMethods.SherbNoProgressUi | NativeMethods.SherbNoSound);

                return hr == 0 ? (sizeBefore, itemsBefore) : (0, 0);
            }
            catch
            {
                return (0, 0);
            }
        }
    }
}
