using System.Collections.Generic;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services.Abstractions;
using Bitshift.Services.Optimization;

namespace Bitshift.Services
{
    /// <summary>
    /// Thin facade coordinating RAM optimization, safe disk cleanup, and Windows power profiles
    /// while preserving the IOptimizationService contract.
    /// </summary>
    [SupportedOSPlatform("windows")]
    public sealed class OptimizationService : IOptimizationService
    {
        private readonly IRamOptimizer _ramOptimizer;
        private readonly IDiskCleaner _diskCleaner;
        private readonly IPowerPlanService _powerPlanService;

        public OptimizationService(
            IBatchExecutionService batchService,
            ILocalizationService? localizationService = null)
            : this(
                new RamOptimizer(localizationService),
                new DiskCleaner(batchService, new RecycleBinService(), new WindowsServiceController(batchService)),
                new PowerPlanService(batchService, localizationService))
        {
        }

        internal OptimizationService(
            IRamOptimizer ramOptimizer,
            IDiskCleaner diskCleaner,
            IPowerPlanService powerPlanService)
        {
            _ramOptimizer = ramOptimizer;
            _diskCleaner = diskCleaner;
            _powerPlanService = powerPlanService;
        }

        public async Task<bool> OptimizeRamAsync() => (await OptimizeRamDetailedAsync()).Success;

        public Task<RamOptimizationResult> OptimizeRamDetailedAsync() => _ramOptimizer.OptimizeDetailedAsync();

        public Task<Dictionary<string, double>> ScanCleanerCategoriesAsync(
            int unusedDaysThreshold = 30,
            CancellationToken cancellationToken = default)
        {
            return _diskCleaner.ScanCategoriesAsync(unusedDaysThreshold, cancellationToken);
        }

        public Task<CleanerExecutionResult> CleanSelectedCategoriesAsync(
            IReadOnlyCollection<string> categories,
            int unusedDaysThreshold = 30,
            CancellationToken cancellationToken = default)
        {
            return _diskCleaner.CleanSelectedCategoriesAsync(categories, unusedDaysThreshold, cancellationToken);
        }

        public Task<PowerProfileExecutionResult> ApplyPowerProfileAsync(
            string profileId,
            string? requestedGuid = null,
            CancellationToken cancellationToken = default)
        {
            return _powerPlanService.ApplyProfileAsync(profileId, requestedGuid, cancellationToken);
        }

        public Task<string> DetectActivePowerProfileAsync(CancellationToken cancellationToken = default)
        {
            return _powerPlanService.DetectActiveProfileAsync(cancellationToken);
        }
    }
}
