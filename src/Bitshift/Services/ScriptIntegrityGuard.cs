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

    /// <summary>
    /// Cryptographic SHA-256 integrity verifier for bundled .bat scripts and the running BitShift binary.
    /// Prevents tampering or unauthorized script injection in the Scripts directory prior to elevated execution.
    /// </summary>
    public static class ScriptIntegrityGuard
    {
        private static readonly string[] SharedLibraryScripts =
        [
            "_lib/backup_reg.bat",
            "_lib/colors.bat",
            "_lib/logger.bat",
            "_lib/require_admin.bat"
        ];

        private static readonly Dictionary<string, string> OfficialScriptHashes = new(StringComparer.OrdinalIgnoreCase)
        {
            ["_lib/backup_reg.bat"] = "3157af3bf5668d292f06e4d8904300f169510471f71c27b0499fb9fa1ee2fde4",
            ["_lib/colors.bat"] = "c0b93c4db98d0cd98041f568ee8fe8e1311d17e14e5621e5a5c89132557447f5",
            ["_lib/logger.bat"] = "a6bc70600118792561ea84a30d5746712c961a140033111549d73ea5dd756494",
            ["_lib/require_admin.bat"] = "0992b30d44a9ecc118e5669a6aac031a4ee144608226f58ccea97ae2d0af1906",
            ["00_run_all.bat"] = "756adebd26c25c02357824f7e82dbfe78bd4b650b2f761fd058bcf00ace96230",
            ["01_restore_point.bat"] = "0b093a2ee8254c3250bd3b2bc01b2835935197c4a8676af1c69998ed6fde573a",
            ["02_services_manual.bat"] = "77b5398ce72ea224b49bf297638f470790dfbbf4432d266abe820942dd548c76",
            ["03_disable_recall.bat"] = "65e8c999d640870ab5b4513228d60cf466a75412a2ef635430c4ee99c7357d5b",
            ["04_disable_telemetry.bat"] = "66261e78136b30215b2c75967f2f7ea759184ae951c3f971dbfa1c330d1a2c0a",
            ["05_power_plan.bat"] = "8cc7faf43880cd283b28bfd24312ac3608dca5445afbc8e294b8fd91302206e4",
            ["06_visual_tweaks.bat"] = "ac39e1c2a7a75a6e3307df1e9564f30994058a759fdc779379f347c8b03ec4dc",
            ["07_network_tweaks.bat"] = "a19cff6b30d5c3c101dcabf59abcb80d67c2db6dc6327ffc47cfa955d169fbcf",
            ["08_privacy_tweaks.bat"] = "ddfef9bc8db4696f0336b5dc09d9d81e6dd154fe672de77e177cbc7b88284ae7",
            ["09_startup_cleanup.bat"] = "2ca9f29228cb1b8d23d4bb6cb696d48e001616d12198aab8b22c8fa6f331d806",
            ["10_undo_all.bat"] = "decaf428b6ae8cdab1b4e16a34dc51694acc8be58838b047fd3bcc35b4be1ecd",
            ["11_remove_bloatware.bat"] = "bcd2395e37584a5ae01beb2a546d46fd9e7afb6deeae80440f13bd710f83c960",
            ["12_system_cleanup.bat"] = "ae89339a87e65fae47505a4f6ca8e57633f0cafbaba6d8d67cf83bc051e0b879",
            ["13_win11_debloat.bat"] = "0f05f273c29861bac2fed70eb91919c98b311e3d983d178c56eae9bc7d84ca54",
            ["14_repair_sfc.bat"] = "e972ec244390c3026a8dc0c64bccff3452bbeba835da17af75d90420509bac41",
            ["15_repair_dism.bat"] = "2f705199539c6eb8fcfd798c22638222cc62185eea6da6e302ff7311592f4886",
            ["16_repair_chkdsk.bat"] = "f8d379c7d0c55be4a7ae3fdbafbaf5353aafbcb744bc95297b27c3ba6c03cd2e",
            ["17_repair_wu_reset.bat"] = "d7acf4aa0abf5698a15249011688ed345c6a43b4c8fd769c2d7463d7a4c7a203",
            ["18_network_flush_dns.bat"] = "72276fdbacfc635cac3e7b32f4be850c8fbcf38aa4b2c16eb5e52d657f9e8001",
            ["19_network_disable_eee.bat"] = "39fec9ef1eff856323ed7364a2cc471c2f7f0fa7c3af54e2181eddd40996ab20"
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

            string?[] roots =
            [
                AppDomain.CurrentDomain.BaseDirectory,
                Path.GetDirectoryName(typeof(ScriptIntegrityGuard).Assembly.Location),
                Directory.GetCurrentDirectory()
            ];

            foreach (string? root in roots)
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

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Scripts");
        }

        /// <summary>
        /// Verifies the target script and all shared _lib/*.bat dependencies before cmd.exe execution.
        /// </summary>
        public static ScriptIntegrityReport VerifyScriptBeforeExecution(string scriptsRootDir, string scriptRelativeName)
        {
            if (string.IsNullOrWhiteSpace(scriptsRootDir) || string.IsNullOrWhiteSpace(scriptRelativeName))
            {
                return new ScriptIntegrityReport(
                    false,
                    0,
                    OfficialScriptHashes.Count,
                    scriptRelativeName,
                    ScriptIntegrityFailureReason.UnregisteredScript);
            }

            string normalizedRel = NormalizeRelativeKey(scriptRelativeName);
            if (!IsInsideDirectory(scriptsRootDir, normalizedRel))
            {
                return new ScriptIntegrityReport(
                    false,
                    0,
                    OfficialScriptHashes.Count,
                    normalizedRel,
                    ScriptIntegrityFailureReason.PathTraversalBlocked);
            }

            if (!OfficialScriptHashes.TryGetValue(normalizedRel, out string? expectedTargetHash))
            {
                return new ScriptIntegrityReport(
                    false,
                    0,
                    OfficialScriptHashes.Count,
                    normalizedRel,
                    ScriptIntegrityFailureReason.UnregisteredScript);
            }

            int verified = 0;

            // 1. Always verify shared _lib/*.bat scripts called by individual tweaks
            foreach (string libRel in SharedLibraryScripts)
            {
                string expectedLibHash = OfficialScriptHashes[libRel];
                ScriptIntegrityReport libCheck = VerifySingleFile(scriptsRootDir, libRel, expectedLibHash);
                if (!libCheck.IsValid)
                {
                    return libCheck with { VerifiedCount = verified, TotalCount = SharedLibraryScripts.Length + 1 };
                }

                verified++;
            }

            // 2. Verify the target script itself (unless it was already one of the _lib scripts)
            if (!normalizedRel.StartsWith("_lib/", StringComparison.OrdinalIgnoreCase))
            {
                ScriptIntegrityReport targetCheck = VerifySingleFile(scriptsRootDir, normalizedRel, expectedTargetHash);
                if (!targetCheck.IsValid)
                {
                    return targetCheck with { VerifiedCount = verified, TotalCount = SharedLibraryScripts.Length + 1 };
                }

                verified++;
            }

            return new ScriptIntegrityReport(true, verified, verified);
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
        /// Computes canonical SHA-256 of a text script with UTF-8 BOM stripped and CRLF/CR normalized to LF,
        /// avoiding false positives across Git core.autocrlf settings while detecting any single-byte edit.
        /// </summary>
        public static string ComputeCanonicalScriptSha256(string filePath)
        {
            byte[] rawBytes = File.ReadAllBytes(filePath);
            string text = Encoding.UTF8.GetString(rawBytes);
            if (text.Length > 0 && text[0] == '\uFEFF')
            {
                text = text[1..];
            }

            string normalized = text
                .Replace("\r\n", "\n", StringComparison.Ordinal)
                .Replace("\r", "\n", StringComparison.Ordinal);

            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
            return Convert.ToHexStringLower(hash);
        }

        private static ScriptIntegrityReport VerifySingleFile(string scriptsRootDir, string relativeKey, string expectedSha256)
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

            try
            {
                string actualSha256 = ComputeCanonicalScriptSha256(fullPath);
                bool matches = FixedTimeHexEquals(actualSha256, expectedSha256);
                if (!matches)
                {
                    return new ScriptIntegrityReport(
                        false,
                        0,
                        OfficialScriptHashes.Count,
                        relativeKey,
                        ScriptIntegrityFailureReason.HashMismatch,
                        expectedSha256,
                        actualSha256);
                }

                return new ScriptIntegrityReport(true, 1, 1);
            }
            catch
            {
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
            if (!string.IsNullOrWhiteSpace(processPath) &&
                File.Exists(processPath) &&
                !string.Equals(Path.GetFileNameWithoutExtension(processPath), "dotnet", StringComparison.OrdinalIgnoreCase))
            {
                return processPath;
            }

            string assemblyLocation = typeof(ScriptIntegrityGuard).Assembly.Location;
            if (!string.IsNullOrWhiteSpace(assemblyLocation) && File.Exists(assemblyLocation))
            {
                string exeCandidate = Path.ChangeExtension(assemblyLocation, ".exe");
                return File.Exists(exeCandidate) ? exeCandidate : assemblyLocation;
            }

            return processPath;
        }
    }
}
