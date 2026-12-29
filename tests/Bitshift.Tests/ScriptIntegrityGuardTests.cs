using System;
using System.IO;
using System.Text;
using Bitshift.Services;
using Xunit;

namespace Bitshift.Tests
{
    public sealed class ScriptIntegrityGuardTests
    {
        private static string GetRepoScriptsDir()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            for (int i = 0; i < 8 && dir != null; i++)
            {
                string candidate = Path.Combine(dir.FullName, "src", "Bitshift", "Scripts");
                if (Directory.Exists(candidate)) return candidate;
                dir = dir.Parent;
            }

            throw new DirectoryNotFoundException("Could not locate src/Bitshift/Scripts from test output directory.");
        }

        [Fact]
        public void VerifyAllScripts_MatchesAllBundledScripts()
        {
            string scriptsDir = GetRepoScriptsDir();
            ScriptIntegrityReport report = ScriptIntegrityGuard.VerifyAllScripts(scriptsDir);

            Assert.True(report.IsValid, $"Failed script: {report.FailedScript} ({report.Reason})");
            Assert.Equal(ScriptIntegrityGuard.ExpectedHashes.Count, report.VerifiedCount);
            Assert.Equal(24, report.TotalCount);
        }

        [Fact]
        public void VerifyAndLockScriptBeforeExecution_HoldsReadLockToBlockTampering()
        {
            string scriptsDir = GetRepoScriptsDir();
            using ScriptIntegrityLease lease = ScriptIntegrityGuard.VerifyAndLockScriptBeforeExecution(scriptsDir, "08_privacy_tweaks.bat");

            Assert.True(lease.Report.IsValid);

            string targetPath = Path.Combine(scriptsDir, "08_privacy_tweaks.bat");
            // While the integrity lease is active, attempting to open for write must fail (anti-TOCTOU)
            Assert.Throws<IOException>(() =>
            {
                using var writeAttempt = new FileStream(targetPath, FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
            });
        }

        [Fact]
        public void VerifyScriptBeforeExecution_BlocksPathTraversal()
        {
            string scriptsDir = GetRepoScriptsDir();
            ScriptIntegrityReport report = ScriptIntegrityGuard.VerifyScriptBeforeExecution(scriptsDir, "..\\Bitshift.csproj");

            Assert.False(report.IsValid);
            Assert.Equal(ScriptIntegrityFailureReason.PathTraversalBlocked, report.Reason);
        }

        [Fact]
        public void VerifyScriptBeforeExecution_BlocksUnregisteredScript()
        {
            string scriptsDir = GetRepoScriptsDir();
            ScriptIntegrityReport report = ScriptIntegrityGuard.VerifyScriptBeforeExecution(scriptsDir, "99_rogue.bat");

            Assert.False(report.IsValid);
            Assert.Equal(ScriptIntegrityFailureReason.UnregisteredScript, report.Reason);
        }

        [Fact]
        public void ComputeCanonicalScriptSha256_NormalizesBomAndCrlfIdentically()
        {
            byte[] lf = Encoding.UTF8.GetBytes("@echo off\necho hello\n");
            byte[] crlfWithBom = new byte[] { 0xEF, 0xBB, 0xBF };
            byte[] crlfBody = Encoding.UTF8.GetBytes("@echo off\r\necho hello\r\n");
            byte[] combined = new byte[crlfWithBom.Length + crlfBody.Length];
            Buffer.BlockCopy(crlfWithBom, 0, combined, 0, crlfWithBom.Length);
            Buffer.BlockCopy(crlfBody, 0, combined, crlfWithBom.Length, crlfBody.Length);

            string hashLf = ScriptIntegrityGuard.ComputeCanonicalScriptSha256(lf);
            string hashCrlfBom = ScriptIntegrityGuard.ComputeCanonicalScriptSha256(combined);

            Assert.Equal(hashLf, hashCrlfBom);
        }
    }
}
