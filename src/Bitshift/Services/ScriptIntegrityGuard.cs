using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Bitshift.Services
{
    public enum ScriptIntegrityFailureReason
    {
        None = 0,
        PathTraversalBlocked,
        UnregisteredScript,
        ScriptMissing,
        HashMismatch,
        ReadError
    }

    public sealed record ScriptIntegrityReport(
        bool IsValid,
        int VerifiedCount,
        int TotalCount,
        string? FailedScript = null,
        ScriptIntegrityFailureReason Reason = ScriptIntegrityFailureReason.None,
        string? ExpectedSha256 = null,
        string? ActualSha256 = null);

    public sealed record BinaryFingerprint(string Sha256Hex, string FileName);

    public sealed class ScriptIntegrityLease : IDisposable
    {
        private readonly List<FileStream> _locks;
        private bool _disposed;

        public ScriptIntegrityReport Report { get; }

        internal ScriptIntegrityLease(ScriptIntegrityReport report, List<FileStream> locks)
        {
            Report = report;
            _locks = locks;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            foreach (FileStream stream in _locks)
            {
                try { stream.Dispose(); } catch { }
            }
            _locks.Clear();
        }
    }

    /// <summary>
    /// Cryptographic SHA-256 integrity verifier for bundled .bat scripts and the running BitShift binary.
    /// Prevents tampering, path traversal, and TOCTOU swaps by holding shared read locks during execution.
    /// </summary>
    public static class ScriptIntegrityGuard
    {
        private static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

        private static readonly string[] SharedLibraryScripts =
        [
            "_lib/backup_reg.bat",
            "_lib/colors.bat",
            "_lib/logger.bat",
            "_lib/require_admin.bat"
        ];

        private static readonly Dictionary<string, string> OfficialScriptHashes = new(StringComparer.OrdinalIgnoreCase)
        {
            ["_lib/backup_reg.bat"] = "bf738615cee4943d21a2d24fdd5da86dc18c6ba1ca641796c37b0cc216aeabc0",
            ["_lib/colors.bat"] = "0f1de244549dfc707b1f14045283d36529a66e360db74b3b9ee1a9f649b19c53",
            ["_lib/logger.bat"] = "959df80c287c8e16097bef23cae525d8904d6f94d647bc13357d098c59fcccfc",
            ["_lib/require_admin.bat"] = "485e95bc1000dd24787b17c79b2131437c185874409a4039ca67e33edf017892",
            ["00_run_all.bat"] = "816c1538be3b9bd1436336f991ab0679c3932c2369b0d97ee55036951e8006f3",
            ["01_restore_point.bat"] = "88dab179a5ef0e4806e5e4b947407789903049aca4c4d807404cb5d4e6798b3e",
            ["02_services_manual.bat"] = "76286a7be7f739637ed26c594ed8e4de08960693efbe1e2fc95269c58c528b11",
            ["03_disable_recall.bat"] = "3443cdc470c76d243ef90505afd2cc03fda0fc57415a8a0d3b37deae4ec2c8e2",
            ["04_disable_telemetry.bat"] = "c10aed7f2b64d26a17abda81c51d8d2d8ec476163155afdd09766636d42747ab",
            ["05_power_plan.bat"] = "d10b4e00b24ea590a293cb7d3a3d8e3600396d502786930ccf70fd3244958f67",
            ["06_visual_tweaks.bat"] = "3dcb0db0be3f9e5eb7d7eb530175b9f4f75742715b6fbfda44177e33cb950ad7",
            ["07_network_tweaks.bat"] = "d9047e323ccd332e2f065e622b48aceade9fe427c0cecc38db6a9972b3ac9031",
            ["08_privacy_tweaks.bat"] = "48027398252eead356602ffc5376bf0c81c3e69fc70683e44234a2377fbab678",
            ["09_startup_cleanup.bat"] = "9e721c5bc85459888e2fc1029671437f0b17cc955498e70d981e0dba7d2305b2",
            ["10_undo_all.bat"] = "b1388981acd1049b684a9fde6d759071579feb2e9f407181a3112ed819963378",
            ["11_remove_bloatware.bat"] = "e7ab56ae4762dca3508836fe34e6a527e4ced86a8b3e4c6f589650859b53bc24",
            ["12_system_cleanup.bat"] = "845104722d2556774416fa074ef28189814b66c704bdeb5e4863d9f1eaea892e",
            ["13_win11_debloat.bat"] = "2865fd1e55a4e1a7ff22cd8621b48e8ea0bead10613d9deea8cb00b6b7721f19",
            ["14_repair_sfc.bat"] = "4d91416b1b5e4c73d08ff55f6ae4d8b1e381a7f1d5dd11702e5f4e1c0ac3d28b",
            ["15_repair_dism.bat"] = "61369ece4f4ce0a962c36cd15f172bbc66b3acaa93d87ccd000040f3deecabfc",
            ["16_repair_chkdsk.bat"] = "442316facc367bd0b1d9d9b9e29947ac7e06b11c74b2f102b9929fcf924695b3",
            ["17_repair_wu_reset.bat"] = "fdc3a80c5dfc8349612b77e56c4fc975265568882eb979ab2127c990d6de0c61",
            ["18_network_flush_dns.bat"] = "ce1c8941e2e39b5677b15434011f083a4a13d53f24875f5cd58842a5d818a0ae",
            ["19_network_disable_eee.bat"] = "a8456106b438f911adc7ec74a3246331b64c25829bd294c416979e213c00b08b"
        };

        private static readonly Lazy<BinaryFingerprint> CachedBinaryFingerprint = new(ComputeBinaryFingerprintCore);

        public static IReadOnlyDictionary<string, string> ExpectedHashes => OfficialScriptHashes;

        public static BinaryFingerprint GetCurrentBinaryFingerprint() => CachedBinaryFingerprint.Value;

        public static string ResolveScriptsDirectory(string? candidateDir = null)
        {
            if (!string.IsNullOrWhiteSpace(candidateDir) && Directory.Exists(candidateDir))
            {
                return candidateDir;
            }

            string? processDir = !string.IsNullOrWhiteSpace(Environment.ProcessPath)
                ? Path.GetDirectoryName(Environment.ProcessPath)
                : null;

            string[] trustedRoots =
            [
                processDir ?? string.Empty,
                AppContext.BaseDirectory
            ];

            foreach (string root in trustedRoots)
            {
                if (string.IsNullOrWhiteSpace(root)) continue;
                string direct = Path.Combine(root, "Scripts");
                if (Directory.Exists(direct)) return direct;
            }

#if DEBUG
            // In local development, allow walking up to repository root to locate src/Bitshift/Scripts
            string[] debugRoots =
            [
                AppContext.BaseDirectory,
                Directory.GetCurrentDirectory()
            ];

            foreach (string root in debugRoots)
            {
                if (string.IsNullOrWhiteSpace(root)) continue;

                var dir = new DirectoryInfo(root);
                for (int i = 0; i < 5 && dir != null; i++)
                {
                    string candidate = Path.Combine(dir.FullName, "Scripts");
                    if (Directory.Exists(candidate)) return candidate;

                    string candidateSrc = Path.Combine(dir.FullName, "src", "Bitshift", "Scripts");
                    if (Directory.Exists(candidateSrc)) return candidateSrc;

                    dir = dir.Parent;
                }
            }
#endif

            string fallbackBase = !string.IsNullOrWhiteSpace(processDir) ? processDir : AppContext.BaseDirectory;
            return Path.Combine(fallbackBase, "Scripts");
        }

        /// <summary>
        /// Verifies the target script and all required dependencies without retaining file handles.
        /// </summary>
        public static ScriptIntegrityReport VerifyScriptBeforeExecution(string scriptsRootDir, string scriptRelativeName)
        {
            using ScriptIntegrityLease lease = VerifyAndLockScriptBeforeExecution(scriptsRootDir, scriptRelativeName);
            return lease.Report;
        }

        /// <summary>
        /// Verifies SHA-256 hashes and holds FileShare.Read locks on the verified scripts so no other
        /// process can modify them between verification and cmd.exe execution (prevents TOCTOU swaps).
        /// </summary>
        public static ScriptIntegrityLease VerifyAndLockScriptBeforeExecution(string scriptsRootDir, string scriptRelativeName)
        {
            var locks = new List<FileStream>();
            if (string.IsNullOrWhiteSpace(scriptsRootDir) || string.IsNullOrWhiteSpace(scriptRelativeName))
            {
                return new ScriptIntegrityLease(
                    new ScriptIntegrityReport(false, 0, OfficialScriptHashes.Count, scriptRelativeName, ScriptIntegrityFailureReason.UnregisteredScript),
                    locks);
            }

            string normalizedRel = NormalizeRelativeKey(scriptRelativeName);
            if (!IsInsideDirectory(scriptsRootDir, normalizedRel))
            {
                return new ScriptIntegrityLease(
                    new ScriptIntegrityReport(false, 0, OfficialScriptHashes.Count, normalizedRel, ScriptIntegrityFailureReason.PathTraversalBlocked),
                    locks);
            }

            if (!OfficialScriptHashes.TryGetValue(normalizedRel, out string? expectedTargetHash))
            {
                return new ScriptIntegrityLease(
                    new ScriptIntegrityReport(false, 0, OfficialScriptHashes.Count, normalizedRel, ScriptIntegrityFailureReason.UnregisteredScript),
                    locks);
            }

            var filesToVerify = new List<string>();
            if (string.Equals(normalizedRel, "00_run_all.bat", StringComparison.OrdinalIgnoreCase))
            {
                filesToVerify.AddRange(OfficialScriptHashes.Keys);
            }
            else
            {
                filesToVerify.AddRange(SharedLibraryScripts);
                if (!normalizedRel.StartsWith("_lib/", StringComparison.OrdinalIgnoreCase))
                {
                    filesToVerify.Add(normalizedRel);
                }
            }

            int verified = 0;
            foreach (string rel in filesToVerify)
            {
                string expectedHash = OfficialScriptHashes[rel];
                ScriptIntegrityReport check = VerifySingleFileAndLock(scriptsRootDir, rel, expectedHash, locks);
                if (!check.IsValid)
                {
                    foreach (FileStream s in locks)
                    {
                        try { s.Dispose(); } catch { }
                    }
                    locks.Clear();
                    return new ScriptIntegrityLease(check with { VerifiedCount = verified, TotalCount = filesToVerify.Count }, locks);
                }

                verified++;
            }

            return new ScriptIntegrityLease(new ScriptIntegrityReport(true, verified, verified), locks);
        }

        /// <summary>
        /// Audits every official .bat file in the Scripts folder for display in About &amp; Support.
        /// </summary>
        public static ScriptIntegrityReport VerifyAllScripts(string scriptsRootDir)
        {
            int total = OfficialScriptHashes.Count;
            if (string.IsNullOrWhiteSpace(scriptsRootDir) || !Directory.Exists(scriptsRootDir))
            {
                return new ScriptIntegrityReport(
                    false,
                    0,
                    total,
                    "Scripts/",
                    ScriptIntegrityFailureReason.ScriptMissing);
            }

            int verified = 0;
            foreach (var pair in OfficialScriptHashes)
            {
                ScriptIntegrityReport check = VerifySingleFile(scriptsRootDir, pair.Key, pair.Value);
                if (!check.IsValid)
                {
                    return check with { VerifiedCount = verified, TotalCount = total };
                }

                verified++;
            }

            return new ScriptIntegrityReport(true, verified, total);
        }

        /// <summary>
        /// Computes canonical SHA-256 of a UTF-8 text script with UTF-8 BOM stripped and CRLF normalized to LF.
        /// </summary>
        public static string ComputeCanonicalScriptSha256(string filePath)
        {
            byte[] rawBytes = File.ReadAllBytes(filePath);
            return ComputeCanonicalScriptSha256(rawBytes);
        }

        public static string ComputeCanonicalScriptSha256(byte[] rawBytes)
        {
            string text = StrictUtf8.GetString(rawBytes);
            if (text.Length > 0 && text[0] == '\uFEFF')
            {
                text = text[1..];
            }

            string normalized = text.Replace("\r\n", "\n", StringComparison.Ordinal);
            byte[] hash = SHA256.HashData(StrictUtf8.GetBytes(normalized));
            return Convert.ToHexStringLower(hash);
        }

        private static ScriptIntegrityReport VerifySingleFile(string scriptsRootDir, string relativeKey, string expectedSha256)
        {
            var tempLocks = new List<FileStream>(1);
            try
            {
                return VerifySingleFileAndLock(scriptsRootDir, relativeKey, expectedSha256, tempLocks);
            }
            finally
            {
                foreach (FileStream s in tempLocks)
                {
                    try { s.Dispose(); } catch { }
                }
            }
        }

        private static ScriptIntegrityReport VerifySingleFileAndLock(
            string scriptsRootDir,
            string relativeKey,
            string expectedSha256,
            List<FileStream> heldLocks)
        {
            string fullPath = Path.Combine(scriptsRootDir, relativeKey.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(fullPath))
            {
                return new ScriptIntegrityReport(
                    false,
                    0,
                    OfficialScriptHashes.Count,
                    relativeKey,
                    ScriptIntegrityFailureReason.ScriptMissing,
                    expectedSha256);
            }

            FileStream? stream = null;
            try
            {
                // Hold FileShare.Read so cmd.exe can read the script while preventing writes/deletes mid-execution
                stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                using var ms = new MemoryStream((int)Math.Min(stream.Length, 1024 * 1024));
                stream.CopyTo(ms);
                string actualSha256 = ComputeCanonicalScriptSha256(ms.ToArray());

                bool matches = FixedTimeHexEquals(actualSha256, expectedSha256);
                if (!matches)
                {
                    stream.Dispose();
                    return new ScriptIntegrityReport(
                        false,
                        0,
                        OfficialScriptHashes.Count,
                        relativeKey,
                        ScriptIntegrityFailureReason.HashMismatch,
                        expectedSha256,
                        actualSha256);
                }

                heldLocks.Add(stream);
                return new ScriptIntegrityReport(true, 1, 1);
            }
            catch
            {
                stream?.Dispose();
                return new ScriptIntegrityReport(
                    false,
                    0,
                    OfficialScriptHashes.Count,
                    relativeKey,
                    ScriptIntegrityFailureReason.ReadError,
                    expectedSha256);
            }
        }

        private static bool FixedTimeHexEquals(string leftHex, string rightHex)
        {
            byte[] left = Encoding.ASCII.GetBytes(leftHex.ToLowerInvariant());
            byte[] right = Encoding.ASCII.GetBytes(rightHex.ToLowerInvariant());
            return CryptographicOperations.FixedTimeEquals(left, right);
        }

        private static string NormalizeRelativeKey(string relativePath)
        {
            string normalized = relativePath.Trim().Replace('\\', '/');
            while (normalized.StartsWith("./", StringComparison.Ordinal))
            {
                normalized = normalized[2..];
            }

            return normalized.TrimStart('/');
        }

        private static bool IsInsideDirectory(string rootDir, string relativePath)
        {
            try
            {
                string fullRoot = Path.GetFullPath(rootDir)
                    .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    + Path.DirectorySeparatorChar;
                string candidate = Path.GetFullPath(Path.Combine(fullRoot, relativePath.Replace('/', Path.DirectorySeparatorChar)));
                return candidate.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private static BinaryFingerprint ComputeBinaryFingerprintCore()
        {
            try
            {
                string? targetPath = ResolveRunningBinaryPath();
                if (!string.IsNullOrWhiteSpace(targetPath) && File.Exists(targetPath))
                {
                    using FileStream stream = File.OpenRead(targetPath);
                    byte[] hash = SHA256.HashData(stream);
                    return new BinaryFingerprint(Convert.ToHexStringLower(hash), Path.GetFileName(targetPath));
                }
            }
            catch
            {
                // Fall through safely if host binary is inaccessible
            }

            return new BinaryFingerprint(string.Empty, "Bitshift.exe");
        }

        private static string? ResolveRunningBinaryPath()
        {
            string? processPath = Environment.ProcessPath;
            if (!string.IsNullOrWhiteSpace(processPath) && File.Exists(processPath))
            {
                if (!string.Equals(Path.GetFileNameWithoutExtension(processPath), "dotnet", StringComparison.OrdinalIgnoreCase))
                {
                    return processPath;
                }

                string dllCandidate = Path.Combine(AppContext.BaseDirectory, "Bitshift.dll");
                if (File.Exists(dllCandidate))
                {
                    return dllCandidate;
                }
            }

            string baseExe = Path.Combine(AppContext.BaseDirectory, "Bitshift.exe");
            return File.Exists(baseExe) ? baseExe : processPath;
        }
    }
}
