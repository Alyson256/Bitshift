using System;
using System.Runtime.Versioning;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services.Optimization
{
    internal interface IPowerPlanService
    {
        Task<PowerProfileExecutionResult> ApplyProfileAsync(string profileId, string? requestedGuid = null, CancellationToken cancellationToken = default);
        Task<string> DetectActiveProfileAsync(CancellationToken cancellationToken = default);
    }

    [SupportedOSPlatform("windows")]
    internal sealed class PowerPlanService : IPowerPlanService
    {
        private static readonly Regex GuidRegex = new(
            @"[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}",
            RegexOptions.Compiled);

        private readonly IBatchExecutionService _batchService;
        private readonly ILocalizationService? _localizationService;

        public PowerPlanService(IBatchExecutionService batchService, ILocalizationService? localizationService = null)
        {
            _batchService = batchService;
            _localizationService = localizationService;
        }

        public async Task<PowerProfileExecutionResult> ApplyProfileAsync(
            string profileId,
            string? requestedGuid = null,
            CancellationToken cancellationToken = default)
        {
            PowerProfile profile = PowerProfileMapper.Parse(profileId);
            string targetGuid = !string.IsNullOrWhiteSpace(requestedGuid) && Guid.TryParse(requestedGuid, out Guid parsed)
                ? parsed.ToString("D")
                : PowerProfileMapper.ToGuid(profile);

            var res = await TryActivateOrRestoreSchemeAsync(targetGuid, cancellationToken);

            if (!res.Success && profile == PowerProfile.Performance)
            {
                var ultRes = await TryActivateOrRestoreSchemeAsync(PowerPlanGuids.UltimatePerformance, cancellationToken);
                if (ultRes.Success)
                {
                    targetGuid = PowerPlanGuids.UltimatePerformance;
                    res = ultRes;
                }
            }

            return new PowerProfileExecutionResult
            {
                Success = res.Success,
                Profile = PowerProfileMapper.ToKey(profile),
                ActiveGuid = targetGuid,
                Message = res.Success
                    ? (_localizationService?.Format("boostPowerAppliedFormat", targetGuid) ?? $"Power plan applied ({targetGuid}).")
                    : (string.IsNullOrWhiteSpace(res.Error) ? res.Output : res.Error)
            };
        }

        public async Task<string> DetectActiveProfileAsync(CancellationToken cancellationToken = default)
        {
            var res = await _batchService.ExecuteCommandAsync(
                "powercfg",
                "/getactivescheme",
                broadcastOutput: false,
                cancellationToken: cancellationToken);

            if (!res.Success || string.IsNullOrWhiteSpace(res.Output))
            {
                return PowerProfileMapper.ToKey(PowerProfile.Balanced);
            }

            Match match = GuidRegex.Match(res.Output);
            PowerProfile detected = match.Success
                ? PowerProfileMapper.FromGuid(match.Value)
                : PowerProfile.Balanced;

            return PowerProfileMapper.ToKey(detected);
        }

        private async Task<ScriptExecutionResult> TryActivateOrRestoreSchemeAsync(string schemeGuid, CancellationToken ct)
        {
            var res = await _batchService.ExecuteCommandAsync(
                "powercfg",
                $"/setactive {schemeGuid}",
                broadcastOutput: false,
                cancellationToken: ct);

            if (res.Success) return res;

            // Duplicate using the exact destination GUID so repeated activations never create orphan plans
            await _batchService.ExecuteCommandAsync(
                "powercfg",
                $"-duplicatescheme {schemeGuid} {schemeGuid}",
                broadcastOutput: false,
                cancellationToken: ct);

            return await _batchService.ExecuteCommandAsync(
                "powercfg",
                $"/setactive {schemeGuid}",
                broadcastOutput: false,
                cancellationToken: ct);
        }
    }
}
