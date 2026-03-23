using System;
using System.Collections.Generic;
using GameModuleDTO.GameModule;
using Newtonsoft.Json;

namespace GameModuleDTO.Modules.Level
{
    /// <summary>
    /// Remote configuration: ordered level IDs (order matches config array order).
    /// </summary>
    public sealed class LevelConfig : IGameModuleData
    {
        /// <inheritdoc />
        public string Key => typeof(LevelConfig).Name;

        [JsonProperty]
        private List<int> _levels = new List<int>();

        /// <summary>Optional gold reward per level by index (same order as <see cref="Levels"/>; missing entries default to 0).</summary>
        [JsonProperty]
        private List<long> _levelGoldRewards = new List<long>();

        /// <summary>Level IDs in remote-config order (index defines progression, not numeric id).</summary>
        [JsonIgnore]
        public IReadOnlyList<int> Levels => _levels ?? (IReadOnlyList<int>)Array.Empty<int>();

        /// <summary>Gold granted on successful completion for each level index in <see cref="Levels"/>.</summary>
        [JsonIgnore]
        public IReadOnlyList<long> LevelGoldRewards => _levelGoldRewards ?? (IReadOnlyList<long>)Array.Empty<long>();

        /// <summary>Gold reward for the level at <paramref name="levelIndex"/> in config order, or 0 if unset.</summary>
        public long GetGoldRewardForLevelIndex(int levelIndex)
        {
            if (levelIndex < 0 || _levelGoldRewards == null || levelIndex >= _levelGoldRewards.Count)
            {
                return 0;
            }

            return _levelGoldRewards[levelIndex];
        }
    }
}
