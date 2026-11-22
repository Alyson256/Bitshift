using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;

namespace Bitshift.Services
{
    public interface ITweakService
    {
        IReadOnlyList<TweakItem> GetAllTweaks();
        Task<ScriptExecutionResult> ExecuteTweakAsync(TweakItem tweak, CancellationToken cancellationToken = default);
        Task<ScriptExecutionResult> UndoAllAsync(CancellationToken cancellationToken = default);
    }
}
