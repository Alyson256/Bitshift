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
    }
}
