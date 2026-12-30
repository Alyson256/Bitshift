using System.Runtime.InteropServices;
using System.Windows;

// Restrict all P/Invoke DLL loads to C:\Windows\System32 to prevent DLL Search Order Hijacking (CWE-427)
// when running portable Bitshift.exe from user-writable directories such as Downloads.
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

[assembly: ThemeInfo(
    ResourceDictionaryLocation.None,            // where theme specific resource dictionaries are located
                                                // (used if a resource is not found in the page,
                                                // or application resource dictionaries)
    ResourceDictionaryLocation.SourceAssembly   // where the generic resource dictionary is located
                                                // (used if a resource is not found in the page,
                                                // app, or any theme specific resource dictionaries)
)]
