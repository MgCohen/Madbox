using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GameModuleDTO.ModuleRequests;

namespace Madbox.Levels
{
    /// <summary>
    /// Presentation-facing level list: Addressables definitions joined with LiveOps level game data states.
    /// </summary>
    public interface ILevelService
    {
        IReadOnlyList<AvailableLevel> GetAvailableLevels();

        Task<CompleteLevelResponse> CompleteLevelAsync(AvailableLevel level, CancellationToken cancellationToken = default);
    }
}
