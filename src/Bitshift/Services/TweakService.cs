using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services
{
    public sealed class TweakService : ITweakService
    {
        private readonly IBatchExecutionService _batchService;
        private readonly object _tweaksLock = new();
        private readonly List<TweakSummary> _tweaks = TweakCatalog.Create()
            .Select(definition => new TweakSummary(definition, false))
            .ToList();

        public TweakService(IBatchExecutionService batchService)
        {
            _batchService = batchService;
        }

        public IReadOnlyList<TweakSummary> GetAllTweaks()
        {
            lock (_tweaksLock)
            {
                return _tweaks.ToArray();
            }
        }

        public async Task<ScriptExecutionResult> ExecuteTweakAsync(
            string tweakId,
            CancellationToken cancellationToken = default)
        {
            TweakSummary tweak;
            lock (_tweaksLock)
            {
                int index = _tweaks.FindIndex(item => item.Definition.Id == tweakId);
                if (index < 0)
                {
                    throw new ArgumentException($"Unknown tweak ID: {tweakId}", nameof(tweakId));
                }

                tweak = _tweaks[index];
            }

            var result = await _batchService.ExecuteScriptAsync(
                tweak.Definition.ScriptFile,
                cancellationToken: cancellationToken);

            if (result.Success)
            {
                lock (_tweaksLock)
                {
                    int index = _tweaks.FindIndex(item => item.Definition.Id == tweakId);
                    if (index >= 0)
                    {
                        _tweaks[index] = _tweaks[index] with { IsApplied = true };
                    }
                }
            }

            return result;
        }

        public async Task<ScriptExecutionResult> UndoAllAsync(CancellationToken cancellationToken = default)
        {
            var result = await _batchService.ExecuteScriptAsync(
                "10_undo_all.bat",
                arguments: "Y",
                cancellationToken: cancellationToken);

            if (result.Success)
            {
                lock (_tweaksLock)
                {
                    for (int i = 0; i < _tweaks.Count; i++)
                    {
                        _tweaks[i] = _tweaks[i] with { IsApplied = false };
                    }
                }
            }

            return result;
        }
    }
}
