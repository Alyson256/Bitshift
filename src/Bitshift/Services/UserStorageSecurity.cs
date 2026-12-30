using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;

namespace Bitshift.Services
{
    /// <summary>
    /// Enforces per-user data isolation (strict NTFS ACLs on %LocalAppData%\Bitshift),
    /// blocks NTFS Junction / Symlink (ReparsePoint) traversal (CWE-59), and redacts
    /// local profile paths / usernames from diagnostic crash logs.
    /// </summary>
    internal static class UserStorageSecurity
    {
        public static bool IsReparsePoint(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return false;

            try
            {
                if (!File.Exists(path) && !Directory.Exists(path)) return false;
                FileAttributes attrs = File.GetAttributes(path);
                return (attrs & FileAttributes.ReparsePoint) != 0;
            }
            catch
            {
                // Fail-closed: treat inaccessible attributes as unsafe to traverse/delete
                return true;
            }
        }

        /// <summary>
        /// Returns true if the target path itself or any existing ancestor directory is an NTFS
        /// junction/symlink (ReparsePoint), preventing elevated arbitrary file delete/write (CWE-59).
        /// </summary>
        public static bool IsPathOrAncestorReparsePoint(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return true;

            try
            {
                string fullPath = Path.GetFullPath(path)
                    .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

                string? current = fullPath;
                while (!string.IsNullOrEmpty(current))
                {
                    // Stop at volume root (e.g., "C:")
                    string? root = Path.GetPathRoot(current)?.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                    if (string.Equals(current, root, StringComparison.OrdinalIgnoreCase))
                    {
                        break;
                    }

                    if ((File.Exists(current) || Directory.Exists(current)) &&
                        (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                    {
                        return true;
                    }

                    current = Path.GetDirectoryName(current);
                }

                return false;
            }
            catch
            {
                return true;
            }
        }

        /// <summary>
        /// Creates a private directory for the current Windows user and locks its NTFS ACL so
        /// other non-admin users on the same machine cannot read or tamper with its contents.
        /// </summary>
        public static bool EnsurePrivateUserDirectory(string dirPath)
        {
            if (string.IsNullOrWhiteSpace(dirPath)) return false;
            if (IsPathOrAncestorReparsePoint(dirPath)) return false;

            try
            {
                DirectoryInfo dirInfo = Directory.CreateDirectory(dirPath);
                if ((dirInfo.Attributes & FileAttributes.ReparsePoint) != 0)
                {
                    return false;
                }

                using WindowsIdentity identity = WindowsIdentity.GetCurrent();
                SecurityIdentifier? currentUserSid = identity.User;
                if (currentUserSid == null) return true;

                DirectorySecurity security = BuildPrivateDirectorySecurity(currentUserSid);
                dirInfo.SetAccessControl(security);
                return true;
            }
            catch
            {
                // Still allow operation if ACL hardening is blocked by restricted policy, provided directory is not a symlink
                return Directory.Exists(dirPath) && !IsReparsePoint(dirPath);
            }
        }

        internal static DirectorySecurity BuildPrivateDirectorySecurity(SecurityIdentifier currentUserSid)
        {
            var security = new DirectorySecurity();
            // Disable inherited permissions so no broad Users / AuthenticatedUsers / Everyone ACEs remain
            security.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);

            const InheritanceFlags inherit = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;
            security.AddAccessRule(new FileSystemAccessRule(
                currentUserSid,
                FileSystemRights.FullControl,
                inherit,
                PropagationFlags.None,
                AccessControlType.Allow));
            security.AddAccessRule(new FileSystemAccessRule(
                new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null),
                FileSystemRights.FullControl,
                inherit,
                PropagationFlags.None,
                AccessControlType.Allow));
            security.AddAccessRule(new FileSystemAccessRule(
                new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null),
                FileSystemRights.FullControl,
                inherit,
                PropagationFlags.None,
                AccessControlType.Allow));

            return security;
        }

        /// <summary>
        /// Redacts local user profile paths and usernames from diagnostic logs so personal
        /// Windows account identifiers are not unnecessarily persisted in crash.log.
        /// </summary>
        public static string RedactSensitiveUserPaths(string? text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;

            string result = text;
            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (!string.IsNullOrWhiteSpace(userProfile))
            {
                result = result.Replace(userProfile, "%USERPROFILE%", StringComparison.OrdinalIgnoreCase);
            }

            string userName = Environment.UserName;
            if (!string.IsNullOrWhiteSpace(userName) && userName.Length >= 2)
            {
                result = result.Replace($"\\Users\\{userName}\\", "\\Users\\[USER]\\", StringComparison.OrdinalIgnoreCase);
                result = result.Replace($"/Users/{userName}/", "/Users/[USER]/", StringComparison.OrdinalIgnoreCase);
            }

            return result;
        }
    }
}
