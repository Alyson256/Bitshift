using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Bitshift.Models
{
    public sealed class CleanerExecutionResult
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("freedMb")]
        public double FreedMb { get; set; }

        [JsonPropertyName("deletedFilesCount")]
        public int DeletedFilesCount { get; set; }

        [JsonPropertyName("scannedSizesMb")]
        public Dictionary<string, double> ScannedSizesMb { get; set; } = new();

        [JsonPropertyName("requiresAdminSkipped")]
        public bool RequiresAdminSkipped { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("timestamp")]
        public string Timestamp { get; set; } = DateTime.Now.ToString("HH:mm:ss");
    }

    public sealed class PowerProfileExecutionResult
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("profile")]
        public string Profile { get; set; } = "balanced";

        [JsonPropertyName("activeGuid")]
        public string ActiveGuid { get; set; } = string.Empty;

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;
    }

    public sealed class RamOptimizationResult
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("freedMb")]
        public double FreedMb { get; set; }

        [JsonPropertyName("trimmedProcesses")]
        public int TrimmedProcesses { get; set; }

        [JsonPropertyName("systemCacheCleared")]
        public bool SystemCacheCleared { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("timestamp")]
        public string Timestamp { get; set; } = DateTime.Now.ToString("HH:mm:ss");
    }
}
