using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services;
using Xunit;

namespace Bitshift.Tests
{
    public sealed class CoreServicesTests
    {
        [Theory]
        [InlineData("4.5.1", "4.5.0", 1)]
        [InlineData("4.5.0", "4.5.0", 0)]
        [InlineData("4.5.0", "4.5.1", -1)]
        [InlineData("4.6.0-beta.1", "4.6.0", -1)]
        [InlineData("4.6.0", "4.6.0-beta.1", 1)]
        [InlineData("4.6.0-beta.2", "4.6.0-beta.1", 1)]
        [InlineData("4.6.0-alpha.1", "4.6.0-beta.1", -1)]
        [InlineData("v4.5.0+build123", "4.5.0", 0)]
        public void UpdateCheckService_CompareSemver_FollowsSemVer2(string a, string b, int expectedSign)
        {
            int actual = Math.Sign(UpdateCheckService.CompareSemver(a, b));
            Assert.Equal(expectedSign, actual);
        }

        [Fact]
        public void UpdateCheckService_IsTrustedReleaseUrl_RejectsExternalDomains()
        {
            Assert.True(UpdateCheckService.IsTrustedReleaseUrl("https://github.com/Alyson256/Bitshift/releases/tag/v4.5.0"));
            Assert.False(UpdateCheckService.IsTrustedReleaseUrl("https://evil.example.com/Bitshift/releases"));
            Assert.False(UpdateCheckService.IsTrustedReleaseUrl("https://github.com/OtherUser/Bitshift/releases"));
        }

        [Fact]
        public void FeedbackSanitizer_AllowsNormalProseWithDoubleDash()
        {
            var result = FeedbackSanitizer.SanitizeAndValidate("Excelente app -- melhorou muito meu FPS!");
            Assert.True(result.IsValid);
            Assert.Equal("Excelente app -- melhorou muito meu FPS!", result.SanitizedComment);
        }

        [Theory]
        [InlineData("<script>alert(1)</script>")]
        [InlineData("javascript:void(0)")]
        [InlineData("nice; DROP TABLE feedback_entries")]
        [InlineData("aaaaaaaaaaaaaaaaaaaa")]
        public void FeedbackSanitizer_BlocksMaliciousOrSpamInput(string input)
        {
            var result = FeedbackSanitizer.SanitizeAndValidate(input);
            Assert.False(result.IsValid);
        }

        [Fact]
        public void ConsoleLogEntry_StripsAnsiAndNullBytes_AndAvoidsFalseErrorOnZeroFailed()
        {
            var ansiSuccess = ConsoleLogEntry.FromRawLine("\x1B[92m  [OK] Completed: 12   Failed: 0\x1B[0m");
            Assert.Equal("[OK] Completed: 12   Failed: 0", ansiSuccess.Message);
            Assert.Equal(LogStatusLevel.Success, ansiSuccess.Level);

            var utf16Sfc = ConsoleLogEntry.FromRawLine("B\0e\0g\0i\0n\0n\0i\0n\0g\0");
            Assert.Equal("Beginning", utf16Sfc.Message);

            var securityErr = ConsoleLogEntry.FromRawLine("[SECURITY] Execution blocked: SHA-256 hash mismatch");
            Assert.Equal(LogStatusLevel.Error, securityErr.Level);
        }

        [Fact]
        public void TweakCatalog_AllEntriesHaveValidUniqueIdsAndRegisteredScripts()
        {
            var catalog = TweakCatalog.Create();
            Assert.Equal(18, catalog.Count);
            Assert.Equal(catalog.Count, catalog.Select(t => t.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count());
            Assert.Contains(catalog, t => t.Id == "sys_restore_point");

            foreach (var tweak in catalog)
            {
                Assert.True(
                    ScriptIntegrityGuard.ExpectedHashes.ContainsKey(tweak.ScriptFile),
                    $"Script '{tweak.ScriptFile}' for tweak '{tweak.Id}' is missing from ScriptIntegrityGuard.");
            }
        }

        [Fact]
        public void LocalizationService_AllKeysHaveBothPortugueseAndEnglish()
        {
            var loc = new LocalizationService();
            Assert.True(loc.AllTranslations.Count > 200);

            foreach (var pair in loc.AllTranslations)
            {
                Assert.True(pair.Value.TryGetValue("pt", out string? pt) && !string.IsNullOrWhiteSpace(pt),
                    $"Missing PT translation for key '{pair.Key}'");
                Assert.True(pair.Value.TryGetValue("en", out string? en) && !string.IsNullOrWhiteSpace(en),
                    $"Missing EN translation for key '{pair.Key}'");
            }
        }

        [Fact]
        public async Task SystemOperationCoordinator_EnforcesMutualExclusion()
        {
            using var coordinator = new SystemOperationCoordinator();
            Assert.False(coordinator.IsBusy);

            using IDisposable? firstLease = await coordinator.TryAcquireAsync("Tweaks");
            Assert.NotNull(firstLease);
            Assert.True(coordinator.IsBusy);

            IDisposable? secondLease = await coordinator.TryAcquireAsync("Cleaner");
            Assert.Null(secondLease);

            firstLease!.Dispose();
            Assert.False(coordinator.IsBusy);

            using IDisposable? thirdLease = await coordinator.TryAcquireAsync("Cleaner");
            Assert.NotNull(thirdLease);
        }

        [Theory]
        [InlineData("cmd.exe", "cmd.exe")]
        [InlineData("net", "net.exe")]
        [InlineData("powercfg", "powercfg.exe")]
        [InlineData("powershell.exe", "powershell.exe")]
        public void BatchExecutionService_ResolveSystemBinary_ResolvesAbsoluteSystem32Paths(string input, string expectedFile)
        {
            string resolved = BatchExecutionService.ResolveSystemBinary(input);
            Assert.True(System.IO.Path.IsPathRooted(resolved), $"Expected rooted path, got '{resolved}'");
            Assert.StartsWith(Environment.SystemDirectory, resolved, StringComparison.OrdinalIgnoreCase);
            Assert.EndsWith(expectedFile, resolved, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void Assembly_EnforcesSystem32DefaultDllImportSearchPaths()
        {
            var attr = typeof(BatchExecutionService).Assembly
                .GetCustomAttributes(typeof(System.Runtime.InteropServices.DefaultDllImportSearchPathsAttribute), false)
                .OfType<System.Runtime.InteropServices.DefaultDllImportSearchPathsAttribute>()
                .FirstOrDefault();

            Assert.NotNull(attr);
            Assert.Equal(System.Runtime.InteropServices.DllImportSearchPath.System32, attr!.Paths);
        }

        [Fact]
        public void UserStorageSecurity_RedactSensitiveUserPaths_RemovesProfileAndUsername()
        {
            string profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string sample = $"System.IO.IOException: Access denied to '{profile}\\Documents\\secret.txt'";

            string redacted = UserStorageSecurity.RedactSensitiveUserPaths(sample);

            Assert.DoesNotContain(profile, redacted, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("%USERPROFILE%", redacted);
        }

        [Fact]
        public void UserStorageSecurity_EnsurePrivateUserDirectory_EnforcesPerUserAclAndBlocksJunctions()
        {
            string baseTemp = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"BitshiftSecTest_{Guid.NewGuid():N}");
            string privateDir = System.IO.Path.Combine(baseTemp, "Private");
            string realTarget = System.IO.Path.Combine(baseTemp, "Target");
            string junctionPath = System.IO.Path.Combine(baseTemp, "Junction");

            try
            {
                System.IO.Directory.CreateDirectory(realTarget);
                Assert.True(UserStorageSecurity.EnsurePrivateUserDirectory(privateDir));
                Assert.True(System.IO.Directory.Exists(privateDir));

                using var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
                Assert.NotNull(identity.User);
                var acl = UserStorageSecurity.BuildPrivateDirectorySecurity(identity.User!);
                Assert.True(acl.AreAccessRulesProtected);

                var rules = acl.GetAccessRules(includeExplicit: true, includeInherited: false, typeof(System.Security.Principal.SecurityIdentifier))
                    .Cast<System.Security.AccessControl.FileSystemAccessRule>()
                    .ToList();

                var everyoneSid = new System.Security.Principal.SecurityIdentifier(System.Security.Principal.WellKnownSidType.WorldSid, null);
                var usersSid = new System.Security.Principal.SecurityIdentifier(System.Security.Principal.WellKnownSidType.BuiltinUsersSid, null);
                var authUsersSid = new System.Security.Principal.SecurityIdentifier(System.Security.Principal.WellKnownSidType.AuthenticatedUserSid, null);
                Assert.Contains(rules, r => r.IdentityReference == identity.User);
                Assert.DoesNotContain(rules, r => r.IdentityReference == everyoneSid || r.IdentityReference == usersSid || r.IdentityReference == authUsersSid);

                // Create a real NTFS Junction (does not require Admin privileges on Windows) and verify it is blocked
                using var proc = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = System.IO.Path.Combine(Environment.SystemDirectory, "cmd.exe"),
                    Arguments = $"/c mklink /J \"{junctionPath}\" \"{realTarget}\"",
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
                proc?.WaitForExit(5000);

                if (System.IO.Directory.Exists(junctionPath))
                {
                    Assert.True(UserStorageSecurity.IsReparsePoint(junctionPath));
                    Assert.True(UserStorageSecurity.IsPathOrAncestorReparsePoint(System.IO.Path.Combine(junctionPath, "nested.txt")));
                    Assert.False(UserStorageSecurity.EnsurePrivateUserDirectory(junctionPath));
                }
            }
            finally
            {
                try { if (System.IO.Directory.Exists(junctionPath)) System.IO.Directory.Delete(junctionPath, false); } catch { }
                try { if (System.IO.Directory.Exists(baseTemp)) System.IO.Directory.Delete(baseTemp, true); } catch { }
            }
        }
    }
}
