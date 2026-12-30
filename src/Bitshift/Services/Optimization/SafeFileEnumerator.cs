using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace Bitshift.Services.Optimization
{
    /// <summary>
    /// Security-hardened directory traversal helper for disk cleanup.
    /// Blocks NTFS junctions/symlinks (ReparsePoint) on root, ancestors, subdirectories,
    /// and individual files (CWE-59), and protects .NET self-extract and BitShift temp folders.
    /// </summary>
    internal static class SafeFileEnumerator
    {
        internal static readonly HashSet<string> ProtectedTempFolderNames = new(StringComparer.OrdinalIgnoreCase)
        {
            ".net", "Bitshift"
        };

        public static IEnumerable<FileInfo> EnumerateFiles(string rootDir, bool recursive, CancellationToken ct)
        {
            if (UserStorageSecurity.IsPathOrAncestorReparsePoint(rootDir))
            {
                yield break;
            }

            string normalizedTempRoot = NormalizeDirectoryPath(Path.GetTempPath());
            string normalizedRoot = NormalizeDirectoryPath(rootDir);
            bool isTempRoot = string.Equals(normalizedRoot, normalizedTempRoot, StringComparison.OrdinalIgnoreCase);

            var stack = new Stack<string>();
            stack.Push(rootDir);

            while (stack.Count > 0)
            {
                if (ct.IsCancellationRequested) yield break;
                string current = stack.Pop();

                if (UserStorageSecurity.IsReparsePoint(current)) continue;

                FileInfo[] files;
                try
                {
                    files = new DirectoryInfo(current).GetFiles();
                }
                catch
                {
                    continue;
                }

                foreach (var file in files)
                {
                    if ((file.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                    yield return file;
                }

                if (!recursive) continue;

                try
                {
                    bool atTempRoot = isTempRoot && string.Equals(
                        NormalizeDirectoryPath(current),
                        normalizedTempRoot,
                        StringComparison.OrdinalIgnoreCase);

                    foreach (var subDir in new DirectoryInfo(current).GetDirectories())
                    {
                        if ((subDir.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                        if (atTempRoot && ProtectedTempFolderNames.Contains(subDir.Name)) continue;
                        stack.Push(subDir.FullName);
                    }
                }
                catch
                {
                    // Access denied on protected subdirectory
                }
            }
        }

        public static void DeleteEmptySubdirectories(string rootDir)
        {
            if (UserStorageSecurity.IsPathOrAncestorReparsePoint(rootDir)) return;

            string normalizedTempRoot = NormalizeDirectoryPath(Path.GetTempPath());
            bool isTempRoot = string.Equals(
                NormalizeDirectoryPath(rootDir),
                normalizedTempRoot,
                StringComparison.OrdinalIgnoreCase);

            try
            {
                foreach (var sub in Directory.GetDirectories(rootDir))
                {
                    string name = Path.GetFileName(sub);
                    if (isTempRoot && ProtectedTempFolderNames.Contains(name)) continue;
                    if (UserStorageSecurity.IsReparsePoint(sub)) continue;

                    try
                    {
                        if (!Directory.EnumerateFileSystemEntries(sub).Any())
                        {
                            Directory.Delete(sub, false);
                        }
                    }
                    catch
                    {
                        // Directory non-empty or locked
                    }
                }
            }
            catch
            {
                // Ignore root enumeration restrictions
            }
        }

        private static string NormalizeDirectoryPath(string path)
        {
            return Path.GetFullPath(path)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }
    }
}
